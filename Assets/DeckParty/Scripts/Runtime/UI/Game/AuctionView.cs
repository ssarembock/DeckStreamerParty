using System;
using System.Collections;
using System.Collections.Generic;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// The hidden auction pop-up (special event, experimental, 2026-11-26). A white card in the middle of the screen over a
    /// dimmed backdrop: the reward (the special card as a chat avatar, or the Risk / Shield picture from Game Database >
    /// Special Event), a Cash stepper with Pass and Place Bid, the time left, who is still bidding, and at the end every bid
    /// and the winner. Couch play gets a hand-over screen between the two bids, so the second player never sees the first
    /// bid. Everything is built in code on this object's RectTransform (stretched over the overlay, above the stream recaps
    /// and below the dialogs). Keyboard: Up / Down change the bid by 1, Enter places it.
    /// </summary>
    public sealed class AuctionView : MonoBehaviour
    {
        /// <summary>One line of the result: a bidder and their bid (-1 = didn't bid, 0 = passed).</summary>
        public struct ResultRow
        {
            public string Name;
            public int Bid;
            public Color Colour;
            public bool Winner;
        }

        enum Mode
        {
            Hidden,
            Bidding,
            Waiting,
            Handover,
            Result,
        }

        [Tooltip("Seconds the result stays before closing by itself (click Close to go on sooner). 0 = until closed.")]
        public float resultSeconds = 8f;

        const float CardWidth = 900f;
        const float Padding = 36f;
        const float PictureSize = 220f;
        const float BannerHeight = 120f;
        const float StepperHeight = 76f;
        const float ActionHeight = 70f;

        bool m_Built;
        Mode m_Mode;
        CanvasGroup m_Group;
        RectTransform m_Card;
        Image m_Banner;
        TMP_Text m_Title;
        TMP_Text m_Timer;
        TMP_Text m_Rule;

        RectTransform m_Reward;
        Image m_RewardImage;
        GuestCardView m_RewardAvatar;
        CollectionCard m_RewardCard;
        GuestCardView m_AvatarPrefab;
        TMP_Text m_RewardName;
        TMP_Text m_RewardDescription;

        RectTransform m_BidArea;
        TMP_Text m_Wallet;
        TMP_Text m_Amount;
        Button m_Minus5, m_Minus1, m_Plus1, m_Plus5, m_MaxButton, m_PassButton, m_BidButton;

        RectTransform m_InfoArea;
        TMP_Text m_InfoTitle;
        TMP_Text m_InfoBody;
        Button m_InfoButton;

        TMP_Text m_Status;

        int m_Value;
        int m_MaxBid;
        Action<int> m_OnBid;
        Action m_OnInfoButton;
        Func<float> m_SecondsLeft;
        Func<string> m_StatusText;
        Coroutine m_AutoClose;

        public bool IsOpen => m_Mode != Mode.Hidden;

        /// <summary>The bid buttons are up (the player still has to bid).</summary>
        public bool IsBidding => m_Mode == Mode.Bidding;

        // ================================================================== showing

        /// <summary>
        /// Your turn to bid: the reward, the stepper (0 to <paramref name="maxBid"/>), Pass and Place Bid.
        /// <paramref name="bidder"/> names who bids in couch play (null online).
        /// </summary>
        public void ShowBidding(AuctionReward reward, PlayerState viewerState, int maxBid, string bidder, Func<float> secondsLeft, Func<string> status, Action<int> onBid)
        {
            Open(reward, viewerState, Mode.Bidding);
            m_MaxBid = Mathf.Max(0, maxBid);
            m_Value = Mathf.Min(m_MaxBid, Mathf.Max(0, m_Value));
            m_OnBid = onBid;
            m_SecondsLeft = secondsLeft;
            m_StatusText = status;
            m_Title.text = bidder != null ? Loc.Get("auction.title_couch", "player", bidder) : Loc.Get("auction.title");
            m_Wallet.text = Loc.Get("auction.wallet", "cash", GameIcons.Amount(ResourceIcon.Cash, m_MaxBid));
            RefreshAmount();
            PadDefaultFocus.Mark(m_BidButton, 60);
            PadNavigator.Wake();
            PadNavigator.RequestRefocus();
        }

        /// <summary>You've bid (or can't): the reward and who's still bidding, with the time left.</summary>
        public void ShowWaiting(AuctionReward reward, PlayerState viewerState, string title, Func<float> secondsLeft, Func<string> status)
        {
            Open(reward, viewerState, Mode.Waiting);
            m_SecondsLeft = secondsLeft;
            m_StatusText = status;
            m_Title.text = title ?? Loc.Get("auction.title");
            ShowInfo(null, null, null, null);
        }

        /// <summary>Couch play, between the two bids: the next bidder takes the controls (the first bid stays hidden).</summary>
        public void ShowHandover(AuctionReward reward, PlayerState viewerState, string title, string body, string button, Action onReady)
        {
            Open(reward, viewerState, Mode.Handover);
            m_SecondsLeft = null;
            m_StatusText = null;
            m_Title.text = Loc.Get("auction.title");
            ShowInfo(title, body, button, onReady);
            PadDefaultFocus.Mark(m_InfoButton, 60);
            PadNavigator.Wake();
            PadNavigator.RequestRefocus();
        }

        /// <summary>The auction is over: the winner (or nobody) and every bid. Closes by itself after <see cref="resultSeconds"/>.</summary>
        public void ShowResult(AuctionReward reward, PlayerState viewerState, string headline, IList<ResultRow> rows, Action onClose)
        {
            Open(reward, viewerState, Mode.Result);
            m_SecondsLeft = null;
            m_StatusText = null;
            m_Title.text = Loc.Get("auction.result_title");
            var lines = new List<string>();
            if (rows != null)
                foreach (var row in rows)
                {
                    string bid = row.Bid > 0 ? GameIcons.Amount(ResourceIcon.Cash, row.Bid) : Loc.Get(row.Bid == 0 ? "auction.passed" : "auction.no_bid");
                    string line = GuestVisuals.Colored(row.Name, row.Colour) + "  " + bid;
                    lines.Add(row.Winner ? "<b>" + line + "  " + Loc.Get("auction.winner_tag") + "</b>" : line);
                }
            string body = string.Join("\n", lines);
            if (rows != null && rows.Count > 0) body += "\n<size=80%>" + Loc.Get("auction.cash_back") + "</size>";
            ShowInfo(headline, body, Loc.Get("auction.close"), () =>
            {
                Hide();
                onClose?.Invoke();
            });
            PadDefaultFocus.Mark(m_InfoButton, 60);
            PadNavigator.Wake();
            PadNavigator.RequestRefocus();
            if (m_AutoClose != null) StopCoroutine(m_AutoClose);
            if (resultSeconds > 0f) m_AutoClose = StartCoroutine(CloseAfter(resultSeconds, onClose));
        }

        public void Hide()
        {
            if (m_AutoClose != null) StopCoroutine(m_AutoClose);
            m_AutoClose = null;
            m_Mode = Mode.Hidden;
            m_OnBid = null;
            m_OnInfoButton = null;
            if (m_Built) m_Card.parent.gameObject.SetActive(false);
        }

        IEnumerator CloseAfter(float seconds, Action onClose)
        {
            yield return new WaitForSecondsRealtime(seconds);
            m_AutoClose = null;
            if (m_Mode != Mode.Result) yield break;
            Hide();
            onClose?.Invoke();
        }

        void Open(AuctionReward reward, PlayerState viewerState, Mode mode)
        {
            Build();
            bool wasHidden = m_Mode == Mode.Hidden;
            if (m_AutoClose != null && mode != Mode.Result) StopCoroutine(m_AutoClose);
            m_Mode = mode;
            m_Card.parent.gameObject.SetActive(true);
            m_Card.parent.SetAsLastSibling();
            ShowReward(reward, viewerState);

            bool bidding = mode == Mode.Bidding;
            m_BidArea.gameObject.SetActive(bidding);
            // Waiting has nothing but the status line under the reward.
            m_InfoArea.gameObject.SetActive(!bidding && mode != Mode.Waiting);
            m_Rule.text = Loc.Get("auction.rule");
            SetCaption(m_PassButton, Loc.Get("auction.pass"));
            SetCaption(m_MaxButton, Loc.Get("auction.max"));
            if (bidding) m_Value = 0;
            Layout();
            Update();
            if (wasHidden)
            {
                m_Group.alpha = 0f;
                UITween.Fade(this, m_Group, 1f, 0.2f);
                UITween.PopIn(this, m_Card, 0.3f, 0f, 0.85f);
            }
        }

        void ShowInfo(string title, string body, string button, Action onClick)
        {
            m_InfoTitle.gameObject.SetActive(!string.IsNullOrEmpty(title));
            m_InfoTitle.text = title ?? string.Empty;
            m_InfoBody.gameObject.SetActive(!string.IsNullOrEmpty(body));
            m_InfoBody.text = body ?? string.Empty;
            m_OnInfoButton = onClick;
            m_InfoButton.gameObject.SetActive(!string.IsNullOrEmpty(button));
            var label = m_InfoButton.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = button ?? string.Empty;
            Layout();
        }

        static void SetCaption(Button button, string text)
        {
            var label = button != null ? button.GetComponentInChildren<TMP_Text>() : null;
            if (label != null) label.text = text;
        }

        /// <summary>The prize: a special card as a chat avatar (the stream's own prefab), or the Risk / Shield picture.</summary>
        void ShowReward(AuctionReward reward, PlayerState viewerState)
        {
            m_RewardName.text = AuctionVisuals.RewardName(reward);
            m_RewardDescription.text = AuctionVisuals.RewardDescription(reward);
            bool card = SpecialEvents.TryGetCard(reward, out var type);
            // A card prize shows as the shop's card (2026-11-27), as tall as the picture box; the chat avatar is the fallback.
            if (m_RewardCard != null && (!card || m_RewardCard.Source != OwnedCards.Source))
            {
                if (m_RewardCard.Source != OwnedCards.Source)
                {
                    Destroy(m_RewardCard.gameObject);
                    m_RewardCard = null;
                }
                else m_RewardCard.gameObject.SetActive(false);
            }
            if (card && OwnedCards.Available)
            {
                if (m_RewardCard == null)
                {
                    m_RewardCard = CollectionCard.Create(m_Reward, "RewardCard");
                    if (m_RewardCard != null)
                    {
                        var rect = m_RewardCard.Rect;
                        rect.anchorMin = rect.anchorMax = new Vector2(0f, 0.5f);
                        rect.pivot = new Vector2(0.5f, 0.5f);
                        rect.anchoredPosition = new Vector2(PictureSize * 0.5f, 0f);
                        rect.sizeDelta = OwnedCards.Size(PictureSize / Mathf.Max(0.1f, OwnedCards.Aspect));
                    }
                }
                if (m_RewardCard != null)
                {
                    m_RewardCard.Show(new GuestInstance { Id = -1, Type = type }, viewerState, false, false);
                    if (m_RewardAvatar != null) m_RewardAvatar.gameObject.SetActive(false);
                    m_RewardImage.gameObject.SetActive(false);
                    return;
                }
            }
            if (m_RewardAvatar == null && m_AvatarPrefab != null)
            {
                m_RewardAvatar = Instantiate(m_AvatarPrefab, m_Reward);
                m_RewardAvatar.name = "RewardAvatar";
                var rect = (RectTransform)m_RewardAvatar.transform;
                rect.anchorMin = rect.anchorMax = new Vector2(0f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                var design = m_RewardAvatar.DesignSize;
                float scale = Mathf.Min(PictureSize / design.x, PictureSize / design.y);
                rect.sizeDelta = design * scale;
                rect.anchoredPosition = new Vector2(PictureSize * 0.5f, 0f);
                rect.localScale = Vector3.one;
                m_RewardAvatar.SetScale(scale);
            }
            if (m_RewardAvatar != null)
            {
                m_RewardAvatar.gameObject.SetActive(card);
                if (card)
                {
                    m_RewardAvatar.ShowGuest(new GuestInstance { Id = -1, Type = type }, viewerState, false);
                    m_RewardAvatar.SetClickable(false);
                    m_RewardAvatar.SetHighlight(CardHighlight.None);
                }
            }

            var sprite = AuctionVisuals.RewardImage(reward);
            bool picture = !card || m_RewardAvatar == null;
            m_RewardImage.gameObject.SetActive(picture);
            if (!picture) return;
            if (card)
            {
                // No chat avatar prefab: the card's portrait.
                sprite = GuestVisuals.Portrait(type);
            }
            if (sprite != null)
            {
                m_RewardImage.sprite = sprite;
                m_RewardImage.color = Color.white;
            }
            else
            {
                // No art yet: the Deplatform Risk or Shield icon from the UI Skin.
                var slot = AuctionVisuals.PlaceholderIcon(reward);
                var skin = GameDatabase.Instance.skin;
                var icon = skin != null ? skin.GetSprite(slot) : null;
                m_RewardImage.sprite = icon != null ? icon : RuntimeSprites.Circle;
                m_RewardImage.color = icon != null ? GameIcons.SlotTint(slot, SitePalette.Text) : SitePalette.Danger;
            }
        }

        /// <param name="avatarPrefab">The stream's chat avatar (special cards show as they will in chat). Optional.</param>
        public void SetAvatarPrefab(GuestCardView avatarPrefab) => m_AvatarPrefab = avatarPrefab;

        // ================================================================== input

        void Update()
        {
            if (!m_Built || m_Mode == Mode.Hidden) return;
            if (m_Timer != null)
            {
                float left = m_SecondsLeft != null ? m_SecondsLeft() : -1f;
                m_Timer.gameObject.SetActive(left >= 0f);
                if (left >= 0f) m_Timer.text = Loc.Get("auction.seconds_left", "seconds", Mathf.CeilToInt(left));
            }
            if (m_Status != null)
            {
                string status = m_StatusText != null ? m_StatusText() : null;
                m_Status.text = status ?? string.Empty;
            }
            if (m_Mode != Mode.Bidding) return;
            if (InputHelper.IsTyping) return;
            if (InputHelper.Pressed(HotKey.Up)) Step(1);
            if (InputHelper.Pressed(HotKey.Down)) Step(-1);
            if (InputHelper.Pressed(HotKey.Enter)) Submit(m_Value);
        }

        void Step(int delta)
        {
            m_Value = Mathf.Clamp(m_Value + delta, 0, m_MaxBid);
            RefreshAmount();
            UITween.Punch(this, m_Amount.transform, 0.08f, 0.18f);
        }

        void RefreshAmount()
        {
            m_Amount.text = GameIcons.Amount(ResourceIcon.Cash, m_Value);
            m_Minus1.interactable = m_Minus5.interactable = m_Value > 0;
            m_Plus1.interactable = m_Plus5.interactable = m_MaxButton.interactable = m_Value < m_MaxBid;
            var label = m_BidButton.GetComponentInChildren<TMP_Text>();
            if (label != null) label.text = m_Value > 0 ? Loc.Get("auction.place_bid", "cash", m_Value) : Loc.Get("auction.place_bid_zero");
        }

        void Submit(int bid)
        {
            if (m_Mode != Mode.Bidding) return;
            var callback = m_OnBid;
            m_OnBid = null;
            callback?.Invoke(Mathf.Clamp(bid, 0, m_MaxBid));
        }

        // ================================================================== building

        void Build()
        {
            if (m_Built) return;
            m_Built = true;
            var root = (RectTransform)transform;

            var layer = UiFactory.Rect("Auction", root);
            UiFactory.Stretch(layer);
            m_Group = layer.gameObject.AddComponent<CanvasGroup>();
            // The dim backdrop catches every click: nothing under the auction can be used while it's up.
            var backdrop = UiFactory.Image("Backdrop", layer, new Color(0f, 0f, 0f, 0.55f), RuntimeSprites.Square);
            UiFactory.Stretch(backdrop.rectTransform);
            backdrop.raycastTarget = true;

            m_Card = UiFactory.Rect("Card", layer);
            m_Card.anchorMin = m_Card.anchorMax = new Vector2(0.5f, 0.5f);
            m_Card.pivot = new Vector2(0.5f, 0.5f);
            // The website look: a white card with a black border (every pop-up on the stream is light).
            var fill = UiFactory.Image("Fill", m_Card, SitePalette.Surface, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(fill.rectTransform);
            fill.raycastTarget = true;
            var border = UiFactory.Image("Border", m_Card, SitePalette.Outline, RuntimeSprites.RoundedFrame, true);
            border.pixelsPerUnitMultiplier = 1.4f;
            UiFactory.Stretch(border.rectTransform);

            m_Banner = UiFactory.Image("Banner", m_Card, Color.white);
            m_Banner.preserveAspect = true;
            m_Title = UiFactory.Text("Title", m_Card, 36f, SitePalette.Text, TextAlignmentOptions.Center, true);
            m_Timer = UiFactory.Text("Timer", m_Card, 26f, SitePalette.Danger, TextAlignmentOptions.MidlineRight, true);
            m_Rule = UiFactory.Text("Rule", m_Card, 21f, SitePalette.TextDim, TextAlignmentOptions.Center);
            m_Rule.textWrappingMode = TextWrappingModes.Normal;

            // The prize: picture on the left, its name and what it does on the right.
            m_Reward = UiFactory.Rect("Reward", m_Card);
            var pictureBack = UiFactory.Image("PictureBack", m_Reward, SitePalette.SurfaceAlt, RuntimeSprites.Rounded, true);
            pictureBack.rectTransform.anchorMin = pictureBack.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            pictureBack.rectTransform.pivot = new Vector2(0f, 0.5f);
            pictureBack.rectTransform.sizeDelta = new Vector2(PictureSize, PictureSize);
            m_RewardImage = UiFactory.Image("Picture", m_Reward, Color.white);
            m_RewardImage.preserveAspect = true;
            m_RewardImage.rectTransform.anchorMin = m_RewardImage.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            m_RewardImage.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            m_RewardImage.rectTransform.sizeDelta = new Vector2(PictureSize - 30f, PictureSize - 30f);
            m_RewardImage.rectTransform.anchoredPosition = new Vector2(PictureSize * 0.5f, 0f);
            m_RewardName = UiFactory.Text("Name", m_Reward, 34f, SitePalette.Text, TextAlignmentOptions.BottomLeft, true);
            UiFactory.Place(m_RewardName.rectTransform, new Vector2(0f, 0.55f), new Vector2(1f, 1f), new Vector2(PictureSize + 30f, 0f), Vector2.zero);
            m_RewardDescription = UiFactory.Text("Description", m_Reward, 24f, SitePalette.Text, TextAlignmentOptions.TopLeft);
            m_RewardDescription.textWrappingMode = TextWrappingModes.Normal;
            UiFactory.Place(m_RewardDescription.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0.55f), new Vector2(PictureSize + 30f, 0f), new Vector2(0f, -8f));
            m_RewardDescription.gameObject.AddComponent<ReadableOnLight>();

            BuildBidArea();
            BuildInfoArea();

            m_Status = UiFactory.Text("Status", m_Card, 22f, SitePalette.TextDim, TextAlignmentOptions.Center);
            m_Status.textWrappingMode = TextWrappingModes.Normal;
            m_Status.gameObject.AddComponent<ReadableOnLight>();

            layer.gameObject.SetActive(false);
        }

        void BuildBidArea()
        {
            m_BidArea = UiFactory.Rect("Bid", m_Card);
            m_Wallet = UiFactory.Text("Wallet", m_BidArea, 22f, SitePalette.TextDim, TextAlignmentOptions.Center);
            UiFactory.Place(m_Wallet.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -34f), Vector2.zero);

            // -5, -1, the amount, +1, +5, Max: one centred row.
            const float step = 88f, gap = 10f, amountWidth = 180f, maxWidth = 100f;
            float y = -(34f + 10f);
            // The row is wider on the right (Max), so it all shifts left to stay centred.
            float shift = -(maxWidth + gap) * 0.5f;
            float near = amountWidth * 0.5f + gap + step * 0.5f;
            float far = near + step + gap;
            m_Minus5 = MakeButton(m_BidArea, "Minus5", "-5", SitePalette.Surface, SitePalette.Text, step, StepperHeight, () => Step(-5));
            Put(m_Minus5, shift - far, y, step, StepperHeight);
            m_Minus1 = MakeButton(m_BidArea, "Minus1", "-1", SitePalette.Surface, SitePalette.Text, step, StepperHeight, () => Step(-1));
            Put(m_Minus1, shift - near, y, step, StepperHeight);
            var amountBack = UiFactory.Image("AmountBack", m_BidArea, SitePalette.SurfaceAlt, RuntimeSprites.Rounded, true);
            amountBack.rectTransform.anchorMin = amountBack.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            amountBack.rectTransform.pivot = new Vector2(0.5f, 1f);
            amountBack.rectTransform.sizeDelta = new Vector2(amountWidth, StepperHeight);
            amountBack.rectTransform.anchoredPosition = new Vector2(shift, y);
            m_Amount = UiFactory.Text("Amount", amountBack.rectTransform, 40f, SitePalette.Text, TextAlignmentOptions.Center, true);
            UiFactory.Stretch(m_Amount.rectTransform, 6f);
            m_Plus1 = MakeButton(m_BidArea, "Plus1", "+1", SitePalette.Surface, SitePalette.Text, step, StepperHeight, () => Step(1));
            Put(m_Plus1, shift + near, y, step, StepperHeight);
            m_Plus5 = MakeButton(m_BidArea, "Plus5", "+5", SitePalette.Surface, SitePalette.Text, step, StepperHeight, () => Step(5));
            Put(m_Plus5, shift + far, y, step, StepperHeight);
            m_MaxButton = MakeButton(m_BidArea, "Max", Loc.Get("auction.max"), SitePalette.Surface, SitePalette.Text, maxWidth, StepperHeight, () =>
            {
                m_Value = m_MaxBid;
                RefreshAmount();
            });
            Put(m_MaxButton, shift + far + step * 0.5f + gap + maxWidth * 0.5f, y, maxWidth, StepperHeight);

            float actionY = y - StepperHeight - 18f;
            m_PassButton = MakeButton(m_BidArea, "Pass", Loc.Get("auction.pass"), SitePalette.Surface, SitePalette.Text, 230f, ActionHeight, () => Submit(0));
            Put(m_PassButton, -150f, actionY, 230f, ActionHeight);
            m_BidButton = MakeButton(m_BidArea, "PlaceBid", Loc.Get("auction.place_bid_zero"), SitePalette.Go, Color.white, 330f, ActionHeight, () => Submit(m_Value));
            Put(m_BidButton, 140f, actionY, 330f, ActionHeight);
        }

        void BuildInfoArea()
        {
            m_InfoArea = UiFactory.Rect("Info", m_Card);
            m_InfoTitle = UiFactory.Text("InfoTitle", m_InfoArea, 30f, SitePalette.Text, TextAlignmentOptions.Center, true);
            UiFactory.Place(m_InfoTitle.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -44f), Vector2.zero);
            m_InfoTitle.textWrappingMode = TextWrappingModes.Normal;
            m_InfoTitle.gameObject.AddComponent<ReadableOnLight>();
            m_InfoBody = UiFactory.Text("InfoBody", m_InfoArea, 24f, SitePalette.Text, TextAlignmentOptions.Top);
            UiFactory.Place(m_InfoBody.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(0f, ActionHeight + 14f), new Vector2(0f, -52f));
            m_InfoBody.textWrappingMode = TextWrappingModes.Normal;
            m_InfoBody.gameObject.AddComponent<ReadableOnLight>();
            m_InfoButton = MakeButton(m_InfoArea, "InfoButton", string.Empty, SitePalette.Go, Color.white, 330f, ActionHeight, () => m_OnInfoButton?.Invoke());
            var rect = (RectTransform)m_InfoButton.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(330f, ActionHeight);
        }

        /// <summary>The card's sections, top to bottom (the banner only with art in Game Database > Special Event).</summary>
        void Layout()
        {
            var db = GameDatabase.Instance;
            var bannerSprite = db != null ? db.auctionBanner : null;
            m_Banner.gameObject.SetActive(bannerSprite != null);
            float y = Padding * 0.6f;
            if (bannerSprite != null)
            {
                m_Banner.sprite = bannerSprite;
                Band(m_Banner.rectTransform, y, BannerHeight);
                y += BannerHeight + 6f;
            }
            Band(m_Title.rectTransform, y, 52f);
            Band(m_Timer.rectTransform, y, 52f);
            y += 54f;
            Band(m_Rule.rectTransform, y, 54f);
            y += 60f;
            Band(m_Reward, y, PictureSize);
            y += PictureSize + 22f;

            float areaHeight = m_Mode == Mode.Bidding ? 34f + 10f + StepperHeight + 18f + ActionHeight : m_Mode == Mode.Waiting ? 0f : InfoHeight();
            Band(m_BidArea, y, 34f + 10f + StepperHeight + 18f + ActionHeight);
            Band(m_InfoArea, y, InfoHeight());
            y += areaHeight + 14f;
            Band(m_Status.rectTransform, y, 34f);
            y += 34f + Padding * 0.8f;
            m_Card.sizeDelta = new Vector2(CardWidth, y);
        }

        float InfoHeight()
        {
            int lines = string.IsNullOrEmpty(m_InfoBody.text) ? 0 : m_InfoBody.text.Split('\n').Length;
            return 52f + Mathf.Max(1, lines) * 32f + ActionHeight + 18f;
        }

        /// <summary>A full-width band of the card, <paramref name="top"/> px down from its top.</summary>
        static void Band(RectTransform rect, float top, float height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.offsetMin = new Vector2(Padding, -top - height);
            rect.offsetMax = new Vector2(-Padding, -top);
        }

        static void Put(Button button, float centreX, float top, float width, float height)
        {
            var rect = (RectTransform)button.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(centreX, top);
        }

        /// <summary>A rounded button with a black border (the site's look) and a caption.</summary>
        static Button MakeButton(Transform parent, string name, string caption, Color fillColour, Color textColour, float width, float height, Action onClick)
        {
            var rect = UiFactory.Rect(name, parent);
            rect.sizeDelta = new Vector2(width, height);
            var fill = UiFactory.Image("Fill", rect, fillColour, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(fill.rectTransform);
            fill.raycastTarget = true;
            var border = UiFactory.Image("Border", rect, SitePalette.Outline, RuntimeSprites.RoundedFrame, true);
            border.pixelsPerUnitMultiplier = 1.8f;
            UiFactory.Stretch(border.rectTransform);
            var label = UiFactory.Text("Label", rect, 26f, textColour, TextAlignmentOptions.Center, true);
            UiFactory.Stretch(label.rectTransform, 8f);
            label.text = caption;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = fill;
            var colours = button.colors;
            colours.normalColor = Color.white;
            colours.highlightedColor = new Color(0.9f, 0.9f, 0.93f, 1f);
            colours.pressedColor = new Color(0.75f, 0.75f, 0.8f, 1f);
            colours.selectedColor = Color.white;
            colours.disabledColor = new Color(0.8f, 0.8f, 0.84f, 0.45f);
            colours.fadeDuration = 0.08f;
            button.colors = colours;
            var navigation = button.navigation;
            navigation.mode = Navigation.Mode.None;
            button.navigation = navigation;
            button.onClick.AddListener(() => onClick?.Invoke());
            rect.gameObject.AddComponent<ButtonFeedback>();
            return button;
        }
    }
}
