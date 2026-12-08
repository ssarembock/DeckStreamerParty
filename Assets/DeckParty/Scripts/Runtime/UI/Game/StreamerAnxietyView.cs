using System.Collections.Generic;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// When a stream is one Deplatform Risk from being deplatformed, the streamer drops in at the bottom of the Stream Chat looking
    /// anxious (their Anxious animation if they have one, otherwise a sweating, trembling portrait), with an
    /// intermittent Feel shake. The panel sits on this object's RectTransform (move or resize it in the Game scene).
    /// <see cref="FxRestPose"/> keeps the panel level between the shakes.
    /// <para>
    /// The same panel is the donation pop-up (2026-12-08, <see cref="ShowDonation"/>): when a Hype Man's guests score on arrival
    /// it shows their faces and what they donated, the streamer saying "Thanks for the Donation!", then fades away, or back to
    /// the warning when the stream is still one Risk from a Deplatform. Nothing shakes while the donation shows; the warning's
    /// shakes resume after it. Its look is UI Skin > Donation pop-up (<see cref="DonationLook"/>).
    /// </para>
    /// </summary>
    public sealed class StreamerAnxietyView : MonoBehaviour
    {
        /// <summary>One guest's donation: who, and the take that flew to the menu bar.</summary>
        public struct Donation
        {
            public GuestType Type;
            public int Cash;
            public int Influence;

            public Donation(GuestType type, int cash, int influence)
            {
                Type = type;
                Cash = cash;
                Influence = influence;
            }
        }

        [Tooltip("Seconds between the intermittent shakes.")]
        public float shakeInterval = 2.6f;
        [Tooltip("Screen shake strength in pixels for each jolt (the Screen Shake setting scales it).")]
        public float shakePixels = 2.5f;
        [Tooltip("Strength of the panel's own jolt (Feel cue Streamer Anxious) each time.")]
        public float panelJolt = 0.6f;
        [Tooltip("Widest the panel gets. It never gets wider than its parent (the Stream Chat window) minus Side Margin on each side.")]
        public float maxWidth = 1480f;
        [Tooltip("Space kept between the panel and the edges of its parent when the parent is narrower than Max Width.")]
        public float sideMargin = 20f;

        static readonly Color WarningFill = new Color(0.35f, 0.04f, 0.08f, 0.92f);

        RectTransform m_Root;
        RectTransform m_Panel;
        CanvasGroup m_PanelGroup;
        Image m_Background;
        Outline m_Outline;
        CharacterPortrait m_Portrait;
        Image m_Placeholder;
        TMP_Text m_Initials;
        TMP_Text m_Title;
        TMP_Text m_Sub;
        readonly List<RectTransform> m_Drops = new List<RectTransform>();
        bool m_Built;
        float m_PortraitScale = 1f;
        float m_TextLeft;
        /// <summary>The board is one Risk from a Deplatform (the warning is wanted, maybe behind a donation).</summary>
        bool m_Showing;
        float m_NextShake;
        StreamerType m_Streamer = (StreamerType)255;

        // The donation pop-up.
        RectTransform m_DonationRoot;
        RectTransform m_Faces;
        TMP_Text m_DonationTitle;
        TMP_Text m_Quote;
        TMP_Text m_MoreFaces;
        readonly List<Face> m_FaceViews = new List<Face>();
        readonly List<Donation> m_Donations = new List<Donation>();
        bool m_Donating;
        bool m_BackToWarning;
        float m_FadeAt;
        float m_PopAt;

        sealed class Face
        {
            public RectTransform Root;
            public Image Ring;
            public Image Mask;
            public Image Art;
            public TMP_Text Letter;
        }

        /// <summary>The donation pop-up is on screen (fading included).</summary>
        public bool IsDonating => m_Donating;

        /// <summary>
        /// The near-deplatform warning is up (or waiting behind a donation to come back). 2026-12-08: a donation doesn't
        /// replace it; the take only flies to the menu bar.
        /// </summary>
        public bool IsWarningUp => m_Showing;

        void Build()
        {
            if (m_Built) return;
            m_Built = true;
            m_Root = (RectTransform)transform;

            m_Panel = UiFactory.Rect("Panel", m_Root);
            UiFactory.Stretch(m_Panel);
            m_PanelGroup = m_Panel.gameObject.AddComponent<CanvasGroup>();
            // The slam-in and the shakes are Feel effects that start from whatever pose the panel has. One cut short (the
            // panel hidden mid-wobble when the Risk drops, then shown again) left the warning tilted for good: this puts it
            // back level and in place once the effects stop.
            FxRestPose.Ensure(m_Panel, position: true);
            m_Background = UiFactory.Image("Background", m_Panel, WarningFill, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(m_Background.rectTransform);
            m_Outline = m_Background.gameObject.AddComponent<Outline>();
            m_Outline.effectColor = UIPalette.Red;
            m_Outline.effectDistance = new Vector2(3f, -3f);

            var frame = UiFactory.Rect("Portrait", m_Panel);
            // The portrait is a square as tall as the panel allows (the panel's height is set in the Game scene), with the
            // words to its right.
            float height = m_Root.rect.height > 1f ? m_Root.rect.height : m_Root.sizeDelta.y;
            float size = Mathf.Clamp(height - 20f, 60f, 180f);
            m_PortraitScale = size / 180f;
            m_TextLeft = 20f + size + 28f;
            UiFactory.Place(frame, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(20f, -size * 0.5f), new Vector2(20f + size, size * 0.5f));
            m_Placeholder = UiFactory.Image("Placeholder", frame, UIPalette.Red, RuntimeSprites.Circle);
            UiFactory.Stretch(m_Placeholder.rectTransform);
            m_Initials = UiFactory.Text("Initials", m_Placeholder.transform, 64f * m_PortraitScale, Color.white, TextAlignmentOptions.Center, true);
            UiFactory.Stretch(m_Initials.rectTransform);
            var art = UiFactory.Image("Art", frame, Color.white);
            UiFactory.Stretch(art.rectTransform);
            art.preserveAspect = true;
            m_Portrait = art.gameObject.AddComponent<CharacterPortrait>();
            m_Portrait.image = art;

            for (int i = 0; i < 3; i++)
            {
                var drop = UiFactory.Image("Sweat" + i, frame, new Color(0.55f, 0.85f, 1f, 0.9f), RuntimeSprites.Circle);
                drop.rectTransform.sizeDelta = new Vector2(18f, 24f) * m_PortraitScale;
                m_Drops.Add(drop.rectTransform);
            }

            m_Title = UiFactory.Text("Title", m_Panel, 50f, UIPalette.Text, TextAlignmentOptions.MidlineLeft, true);
            SkinnedText.Attach(m_Title, TextColourIds.AnxietyTitle);
            UiFactory.Place(m_Title.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 1f), new Vector2(m_TextLeft, 0f), new Vector2(-28f, -10f));
            m_Sub = UiFactory.Text("Subtitle", m_Panel, 36f, new Color(1f, 0.8f, 0.8f), TextAlignmentOptions.MidlineLeft);
            SkinnedText.Attach(m_Sub, TextColourIds.AnxietySubtitle);
            UiFactory.Place(m_Sub.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0.5f), new Vector2(m_TextLeft, 10f), new Vector2(-28f, 0f));

            BuildDonation();

            m_Root.gameObject.SetActive(true);
            m_Panel.gameObject.SetActive(false);
            Loc.Changed += Relabel;
        }

        /// <summary>The donation's own words and faces, over the same panel (the portrait is shared with the warning).</summary>
        void BuildDonation()
        {
            m_DonationRoot = UiFactory.Rect("Donation", m_Panel);
            UiFactory.Stretch(m_DonationRoot);

            // Top half: the guests' faces, then "Loyal Fan donated +2 Cash!".
            m_Faces = UiFactory.Rect("Faces", m_DonationRoot);
            UiFactory.Place(m_Faces, new Vector2(0f, 0.5f), new Vector2(0f, 1f), new Vector2(m_TextLeft, 0f), new Vector2(m_TextLeft, -6f));
            m_MoreFaces = UiFactory.Text("More", m_Faces, 30f, Color.white, TextAlignmentOptions.MidlineLeft, true);
            m_MoreFaces.raycastTarget = false;

            m_DonationTitle = UiFactory.Text("Header", m_DonationRoot, 44f, Color.white, TextAlignmentOptions.MidlineLeft, true);
            m_DonationTitle.enableAutoSizing = true;
            m_DonationTitle.fontSizeMin = 20f;
            m_DonationTitle.fontSizeMax = 44f;
            m_DonationTitle.textWrappingMode = TextWrappingModes.NoWrap;
            m_DonationTitle.overflowMode = TextOverflowModes.Ellipsis;
            m_DonationTitle.raycastTarget = false;

            // Bottom half (where "... is sweating" goes): the streamer's thanks.
            m_Quote = UiFactory.Text("Quote", m_DonationRoot, 36f, new Color(0.8f, 1f, 0.88f), TextAlignmentOptions.MidlineLeft);
            UiFactory.Place(m_Quote.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0.5f), new Vector2(m_TextLeft, 10f), new Vector2(-28f, 0f));
            m_Quote.fontStyle = FontStyles.Italic;
            m_Quote.raycastTarget = false;

            m_DonationRoot.gameObject.SetActive(false);
        }

        void OnDestroy() => Loc.Changed -= Relabel;

        void OnDisable()
        {
            // Hidden with the chat (the stream ended): the donation is over; the next render decides about the warning.
            if (m_Donating) EndDonation();
        }

        /// <summary>Shows or hides the anxious streamer. Call on every render with the board being shown.</summary>
        public void Set(bool anxious, StreamerType streamer)
        {
            Build();
            if (!FxLibrary.Current.streamerAnxiety) anxious = false;
            // A donation is on screen: it keeps the panel; the warning comes back (or not) when it ends.
            if (m_Donating)
            {
                if (anxious && streamer != m_Streamer) m_Streamer = streamer;
                m_Showing = anxious;
                return;
            }
            if (anxious && (!m_Showing || streamer != m_Streamer))
            {
                m_Streamer = streamer;
                ApplyWarning();
                if (!m_Showing)
                {
                    FitWidth();
                    m_Panel.gameObject.SetActive(true);
                    Fx.Play(FxCue.BannerSlam, m_Panel, 0.7f);
                    AudioService.Play(Sfx.Error, 0.45f);
                    m_NextShake = Time.unscaledTime + 0.4f;
                }
            }
            if (!anxious && m_Showing) m_Panel.gameObject.SetActive(false);
            m_Showing = anxious;
        }

        /// <summary>The warning's colours, portrait (anxious) and words.</summary>
        void ApplyWarning()
        {
            RestoreWarningLayout();
            ShowStreamerFace(m_Streamer, CharacterState.Anxious);
            Relabel();
        }

        /// <summary>The warning's colours and words back in place of the donation's (the portrait is set by <see cref="ApplyWarning"/>).</summary>
        void RestoreWarningLayout()
        {
            m_Background.color = WarningFill;
            m_Outline.effectColor = UIPalette.Red;
            m_DonationRoot.localScale = Vector3.one;
            m_DonationRoot.gameObject.SetActive(false);
            m_Title.gameObject.SetActive(true);
            m_Sub.gameObject.SetActive(true);
            foreach (var drop in m_Drops) drop.gameObject.SetActive(true);
        }

        void ShowStreamerFace(StreamerType streamer, CharacterState idle)
        {
            bool none = streamer == StreamerType.None || streamer == (StreamerType)255;
            var sprite = none ? null : StreamerVisuals.Portrait(streamer);
            var art = none ? null : GameDatabase.Instance.GetStreamerArt(streamer);
            m_Portrait.ShowStreamer(streamer, idle);
            m_Placeholder.gameObject.SetActive(sprite == null && (art == null || !art.IsAnimated));
            m_Placeholder.color = none ? UIPalette.Red : StreamerVisuals.Color(streamer);
            m_Initials.text = none ? "!" : StreamerVisuals.Initials(streamer);
        }

        /// <summary>
        /// The donation pop-up: <paramref name="donations"/> are every guest who has scored on arrival so far in this move (call
        /// again as more come in; the pop-up refreshes and stays <see cref="DonationLook.holdSeconds"/> after the last call).
        /// </summary>
        public void ShowDonation(StreamerType streamer, IReadOnlyList<Donation> donations)
        {
            var look = DonationLook.OrDefault;
            if (!look.enabled || donations == null || donations.Count == 0) return;
            Build();
            bool appearing = !m_Panel.gameObject.activeSelf;
            bool fresh = !m_Donating || m_BackToWarning;

            m_Donating = true;
            m_BackToWarning = false;
            m_FadeAt = Time.unscaledTime + look.holdSeconds * Mathf.Max(0.5f, AppSettings.AnimationTimeScale);
            m_PanelGroup.alpha = 1f;
            m_Donations.Clear();
            m_Donations.AddRange(donations);

            // The warning's look and words step aside (it comes back after, if it's still wanted).
            m_Background.color = look.fill;
            m_Outline.effectColor = look.border.Or(CommunityVisuals.Color(Community.HypeMen));
            m_Title.gameObject.SetActive(false);
            m_Sub.gameObject.SetActive(false);
            foreach (var drop in m_Drops) drop.gameObject.SetActive(false);
            m_DonationRoot.gameObject.SetActive(true);
            // Level and still: no tremble while the donation shows.
            m_Portrait.transform.parent.localRotation = Quaternion.identity;
            if (fresh)
            {
                ShowStreamerFace(streamer, CharacterState.Idle);
                if (look.streamerCelebrates) m_Portrait.Play(CharacterState.Celebrate);
            }

            m_DonationTitle.color = look.headerColour;
            m_Quote.color = look.quoteColour;
            m_MoreFaces.color = look.headerColour;
            FillFaces(look);
            RelabelDonation();

            if (appearing)
            {
                FitWidth();
                m_Panel.gameObject.SetActive(true);
            }
            // A soft pop of the words and faces (not the panel: nothing shakes while the donation shows).
            m_PopAt = Time.unscaledTime;
            if (fresh) AudioService.Play(Sfx.Notify, 0.5f);
        }

        /// <summary>
        /// Ends the donation at once (a board switch, the chat hidden): back to the warning if it's wanted and the panel is on
        /// screen, else hidden (the next render shows the warning again, with its slam-in, if it's wanted).
        /// </summary>
        public void EndDonation()
        {
            if (!m_Donating) return;
            StopDonation();
            if (m_Showing && isActiveAndEnabled)
            {
                ApplyWarning();
                m_NextShake = Time.unscaledTime + 0.6f;
                return;
            }
            m_Panel.gameObject.SetActive(false);
            m_Showing = false;
        }

        void StopDonation()
        {
            m_Donating = false;
            m_BackToWarning = false;
            m_PanelGroup.alpha = 1f;
            RestoreWarningLayout();
        }

        void FillFaces(DonationLook look)
        {
            // One face per guest type (two Loyal Fans show one face), up to Max Faces, then "+N".
            var types = new List<GuestType>();
            foreach (var d in m_Donations)
                if (!types.Contains(d.Type)) types.Add(d.Type);
            int shown = Mathf.Min(types.Count, Mathf.Max(1, look.maxFaces));
            float size = look.faceSize;
            float half = m_Root.rect.height > 1f ? m_Root.rect.height * 0.5f - 8f : size;
            size = Mathf.Min(size, Mathf.Max(24f, half));
            const float gap = 8f;

            while (m_FaceViews.Count < shown) m_FaceViews.Add(MakeFace());
            for (int i = 0; i < m_FaceViews.Count; i++)
            {
                var face = m_FaceViews[i];
                bool on = i < shown;
                face.Root.gameObject.SetActive(on);
                if (!on) continue;
                face.Root.anchorMin = face.Root.anchorMax = new Vector2(0f, 0.5f);
                face.Root.pivot = new Vector2(0f, 0.5f);
                face.Root.sizeDelta = new Vector2(size, size);
                face.Root.anchoredPosition = new Vector2(i * (size + gap), 0f);
                face.Ring.color = look.faceRing.Or(CommunityVisuals.Color(Community.HypeMen));
                ShowFace(face, types[i], size - 6f);
            }

            float width = shown * size + (shown - 1) * gap;
            int more = types.Count - shown;
            m_MoreFaces.gameObject.SetActive(more > 0);
            if (more > 0)
            {
                m_MoreFaces.text = "+" + more;
                var rect = m_MoreFaces.rectTransform;
                rect.anchorMin = rect.anchorMax = new Vector2(0f, 0.5f);
                rect.pivot = new Vector2(0f, 0.5f);
                rect.sizeDelta = new Vector2(64f, size);
                rect.anchoredPosition = new Vector2(width + gap, 0f);
                width += gap + m_MoreFaces.GetPreferredValues("+" + more).x;
            }

            m_Faces.offsetMax = new Vector2(m_TextLeft + width, m_Faces.offsetMax.y);
            var header = m_DonationTitle.rectTransform;
            header.anchorMin = new Vector2(0f, 0.5f);
            header.anchorMax = new Vector2(1f, 1f);
            header.offsetMin = new Vector2(m_TextLeft + width + 16f, 0f);
            header.offsetMax = new Vector2(-28f, -6f);
        }

        Face MakeFace()
        {
            var face = new Face { Root = UiFactory.Rect("Face", m_Faces) };
            face.Ring = UiFactory.Image("Ring", face.Root, Color.white, RuntimeSprites.Circle);
            UiFactory.Stretch(face.Ring.rectTransform);
            face.Ring.raycastTarget = false;
            face.Mask = UiFactory.Image("Mask", face.Root, Color.white, RuntimeSprites.Circle);
            UiFactory.Stretch(face.Mask.rectTransform, 3f);
            face.Mask.raycastTarget = false;
            face.Mask.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            face.Art = UiFactory.Image("Art", face.Mask.transform, Color.white);
            face.Art.raycastTarget = false;
            face.Art.preserveAspect = true;
            face.Letter = UiFactory.Text("Letter", face.Mask.transform, 28f, Color.white, TextAlignmentOptions.Center, true);
            UiFactory.Stretch(face.Letter.rectTransform);
            face.Letter.raycastTarget = false;
            return face;
        }

        /// <summary>The guest's head: their avatar picture, else the portrait zoomed on the head (Avatar Zoom / Offset), else initials.</summary>
        static void ShowFace(Face face, GuestType type, float circle)
        {
            var art = GameDatabase.Instance != null ? GameDatabase.Instance.GetGuestArt(type) : null;
            var head = art != null ? art.avatar : null;
            var sprite = head != null ? head : art != null ? art.portrait : null;
            float zoom = head != null ? 1f : art != null && art.avatarZoom > 0.01f ? art.avatarZoom : 1.8f;
            var offset = head != null ? Vector2.zero : art != null ? art.avatarOffset : new Vector2(0f, -0.32f);

            face.Art.sprite = sprite;
            face.Art.enabled = sprite != null;
            face.Mask.color = sprite != null ? Color.white : GuestVisuals.Tint(type);
            face.Letter.gameObject.SetActive(sprite == null);
            if (sprite == null) face.Letter.text = GuestVisuals.Initials(type);
            var rect = face.Art.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(circle, circle) * zoom;
            rect.anchoredPosition = new Vector2(offset.x * circle, offset.y * circle);
        }

        void Relabel()
        {
            if (m_Title == null) return;
            m_Title.text = Loc.Get("anxious.title");
            m_Sub.text = m_Streamer == StreamerType.None || m_Streamer == (StreamerType)255
                ? Loc.Get("anxious.sub_none")
                : Loc.Get("anxious.sub", "streamer", StreamerVisuals.Name(m_Streamer));
            if (m_Donating) RelabelDonation();
        }

        void RelabelDonation()
        {
            if (m_DonationTitle == null || m_Donations.Count == 0) return;
            int cash = 0, influence = 0;
            var types = new List<GuestType>();
            foreach (var d in m_Donations)
            {
                cash += d.Cash;
                influence += d.Influence;
                if (!types.Contains(d.Type)) types.Add(d.Type);
            }
            string amounts = EventText.Amounts(cash, influence);
            m_DonationTitle.text = m_Donations.Count == 1
                ? Loc.Get("donation.one", "viewer", "<b>" + GuestVisuals.DisplayName(m_Donations[0].Type) + "</b>", "amounts", amounts)
                : Loc.Get("donation.many", "count", m_Donations.Count, "amounts", amounts);
            m_Quote.text = Loc.Get("donation.thanks");
        }

        /// <summary>Max Width, or less when the parent (the chat window) is narrower.</summary>
        void FitWidth()
        {
            if (m_Root == null || maxWidth <= 0f || !(m_Root.parent is RectTransform parent)) return;
            float width = Mathf.Min(maxWidth, parent.rect.width - sideMargin * 2f);
            if (width > 0f && !Mathf.Approximately(m_Root.sizeDelta.x, width)) m_Root.sizeDelta = new Vector2(width, m_Root.sizeDelta.y);
        }

        void Update()
        {
            if (m_Panel == null) return;
            if (m_Donating)
            {
                UpdateDonation();
                return;
            }
            if (!m_Showing) return;
            FitWidth();
            float t = Time.unscaledTime;

            // Nervous tremble of the portrait (on top of any Anxious animation).
            if (m_Portrait != null)
                m_Portrait.transform.parent.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 29f) * 1.4f + Mathf.Sin(t * 11f) * 0.7f);

            AnimateDrops(t);

            if (t >= m_NextShake)
            {
                m_NextShake = t + shakeInterval;
                Fx.Play(FxCue.StreamerAnxious, m_Panel, panelJolt);
                Fx.Shake(shakePixels, 0.2f);
            }
        }

        void AnimateDrops(float t)
        {
            // Sweat drops slide off the forehead.
            for (int i = 0; i < m_Drops.Count; i++)
            {
                float phase = Mathf.Repeat(t * 0.9f + i * 0.33f, 1f);
                float side = i % 2 == 0 ? 1f : -1f;
                m_Drops[i].anchoredPosition = new Vector2(side * (45f + i * 9f), 57f - phase * 105f) * m_PortraitScale;
                var image = m_Drops[i].GetComponent<Image>();
                image.color = image.color.WithAlpha(phase < 0.8f ? 0.9f : (1f - phase) * 4.5f);
            }
        }

        /// <summary>
        /// The donation's pop, hold and exit. With the warning still wanted it fades out, swaps back to the warning and fades
        /// that in (the shakes start again after); otherwise it fades away.
        /// </summary>
        void UpdateDonation()
        {
            FitWidth();
            var look = DonationLook.OrDefault;
            float t = Time.unscaledTime;

            // The words and faces pop in (scale only, from 85%).
            float pop = Mathf.Clamp01((t - m_PopAt) / 0.22f);
            float eased = 1f - (1f - pop) * (1f - pop) * (1f - pop);
            m_DonationRoot.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, eased);

            if (t < m_FadeAt) return;
            float fade = Mathf.Max(0.05f, look.fadeSeconds * Mathf.Max(0.5f, AppSettings.AnimationTimeScale));
            float p = (t - m_FadeAt) / fade;
            if (m_Showing)
            {
                // Half the time fading the donation out, half fading the warning back in.
                if (p < 0.5f)
                {
                    m_PanelGroup.alpha = 1f - p * 2f;
                    return;
                }
                if (!m_BackToWarning)
                {
                    m_BackToWarning = true;
                    ApplyWarning();
                }
                AnimateDrops(t);
                m_PanelGroup.alpha = Mathf.Clamp01(p * 2f - 1f);
                if (p < 1f) return;
                m_PanelGroup.alpha = 1f;
                m_Donating = false;
                m_BackToWarning = false;
                m_NextShake = t + 0.6f;
                return;
            }

            m_PanelGroup.alpha = Mathf.Clamp01(1f - p);
            if (p < 1f) return;
            StopDonation();
            m_Panel.gameObject.SetActive(false);
        }
    }
}
