using System;
using System.Collections.Generic;
using DeckParty.Core;
using DeckParty.Networking;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>Multiplayer context shown on the planning screen.</summary>
    public struct PlanningContext
    {
        public bool Multiplayer;
        public bool SyncNights;
        public bool LocalReady;
        public string WaitingFor;

        /// <summary>Take Turns mode: players shop on their own turn, one after another.</summary>
        public bool Turns;
        public bool MyTurn;
        /// <summary>Whose turn it is (Take Turns), or null.</summary>
        public string ActiveName;
        /// <summary>Who plays after the current turn this night (Take Turns), or null when the night ends with it.</summary>
        public string NextName;
        /// <summary>Set while watching another player's planning: their name. Null on your own board.</summary>
        public string Owner;
        /// <summary>Whether there's a rival to hit with a rival power (multiplayer with another player still in the season).</summary>
        public bool RivalsAvailable;

        /// <summary>Free For All: every stream runs at once, then the shop opens for everyone together.</summary>
        public bool FreeForAll;
        /// <summary>Free For All: where the round is.</summary>
        public RoundStage Stage;
        /// <summary>Free For All: the shop hasn't opened yet (the gate covers it).</summary>
        public bool ShopGated;
        /// <summary>Free For All: you clicked Go to the Shop.</summary>
        public bool LocalReadyForShop;
        /// <summary>Free For All: rivals still streaming, and rivals done but not yet ready for the shop (comma lists).</summary>
        public string StillStreaming;
        public string NotReadyForShop;
        /// <summary>Free For All: every stream of this round is over (only then can you click Ready for the Shop).</summary>
        public bool AllStreamsOver;
        /// <summary>Free For All: every player's stream summary for this round, shown on the gate once all streams are over.</summary>
        public IList<RecapEntry> StreamRecap;

        /// <summary>Teams (2v2, co-op): the team member on this screen (their Sub Cap, Audience and copy limits). 0 otherwise.</summary>
        public int Member;
    }

    /// <summary>
    /// Between streams: one shop panel. The row under the title holds the player's streamer (with its active, when it has one),
    /// Raise Sub Cap, Remove a Viewer,
    /// the Audience button and the next-night button; under it is the grid of viewers to recruit.
    /// Everything shown belongs to the player whose board is on screen (yours, or the one you're watching); only the shop's
    /// stock is shared between players.
    /// </summary>
    public sealed class PlanningView : MonoBehaviour
    {
        [SerializeField] internal TMP_Text headerLabel;
        [SerializeField] internal Button expandButton;
        [SerializeField] internal TMP_Text expandLabel;
        [SerializeField] internal TooltipTrigger expandTooltip;
        [Tooltip("The price above Raise Sub Cap (scenes built since 2026-11-11; older scenes show it on the button).")]
        [SerializeField] internal TMP_Text expandCost;
        [Tooltip("Remove a Viewer: pay Influence to take one card out of your Audience for good (the price rises with each use).")]
        [SerializeField] internal Button removeButton;
        [SerializeField] internal TMP_Text removeLabel;
        [SerializeField] internal TooltipTrigger removeTooltip;
        [Tooltip("The price above Remove a Viewer.")]
        [SerializeField] internal TMP_Text removeCost;
        [Tooltip("Optional: scenes built since 2026-11-15 have no Audience button in the shop (the menu bar has one).")]
        [SerializeField] internal Button rolodexButton;
        [SerializeField] internal TMP_Text rolodexLabel;
        [SerializeField] internal Button nextNightButton;
        [SerializeField] internal TMP_Text nextNightLabel;
        [SerializeField] internal TMP_Text waitingLabel;
        [Tooltip("The scroll view's viewport (the grid fits as many columns as this width allows).")]
        [SerializeField] internal RectTransform shopViewport;
        [SerializeField] internal GridLayoutGroup shopGrid;
        [SerializeField] internal ShopItemView shopItemPrefab;
        [SerializeField] internal StreamerPowerView power;
        [Tooltip("Free For All: covers the shop until it opens for everyone (Go to the Shop, then the 3-2-1).")]
        [SerializeField] internal ShopGateView gate;
        [Tooltip("The filter above the viewer cards (All, a community, Risk, Shield, Trophies). Scenes built before 2026-11-21 get one at runtime.")]
        [SerializeField] internal ShopFilterView filter;

        [Header("Endless (2026-11-16)")]
        [Tooltip("Endless only: buy one more stream with Trophies (hidden in the other modes).")]
        [SerializeField] internal Button addStreamButton;
        [Tooltip("The Trophy price above Add a Stream.")]
        [SerializeField] internal TMP_Text addStreamCost;
        [SerializeField] internal TooltipTrigger addStreamTooltip;
        [Tooltip("Endless only: add a viewer the shop doesn't sell yet, for Trophies (hidden in the other modes).")]
        [SerializeField] internal Button addViewerButton;
        [Tooltip("The Trophy price above Add a Viewer to the Shop.")]
        [SerializeField] internal TMP_Text addViewerCost;
        [SerializeField] internal TooltipTrigger addViewerTooltip;

        [Header("Icon buttons (website look)")]
        [SerializeField] internal TooltipTrigger rolodexTooltip;
        [SerializeField] internal TooltipTrigger nextNightTooltip;
        [Tooltip("Shown on the next-night button normally (Go Live).")]
        [SerializeField] internal GameObject nextNightIcon;
        [Tooltip("Shown instead while you're marked ready (press again to cancel).")]
        [SerializeField] internal GameObject nextReadyIcon;
        [Tooltip("The shop timer (multiplayer, when the host set one): just above the Go Live / Ready button (2026-11-28).")]
        [SerializeField] internal TurnTimerView shopTimer;

        [Header("Shop grid")]
        [Tooltip("Tiles never get narrower than this (more columns fit on wider screens).")]
        [SerializeField] internal float minTileWidth = 190f;
        [SerializeField] internal float maxTileWidth = 250f;
        [Tooltip("Tile height = width x this.")]
        [SerializeField] internal float tileAspect = 1.36f;

        public event Action<GuestType> BuyClicked;
        public event Action ExpandClicked;
        /// <summary>Remove a Viewer was pressed (the game screen opens the viewer picker).</summary>
        public event Action RemoveClicked;
        /// <summary>The pointer or the gamepad selector went over Remove a Viewer (the tutorial's one-time pop-up).</summary>
        public event Action RemoveHovered;
        public event Action RolodexClicked;
        public event Action NextNightClicked;
        public event Action PowerClicked;
        /// <summary>Free For All: Go to the Shop (or take it back) on the gate.</summary>
        public event Action ShopReadyClicked;
        /// <summary>A shop tile was hovered (type) or left (null). Used for multiplayer presence signals.</summary>
        public event Action<GuestType?> ShopHovered;
        /// <summary>Endless: Add a Stream was pressed.</summary>
        public event Action AddStreamClicked;
        /// <summary>Endless: Add a Viewer to the Shop was pressed (the game screen opens the choice).</summary>
        public event Action AddShopViewerClicked;

        readonly List<ShopItemView> m_Items = new List<ShopItemView>();

        /// <summary>The first viewer card on show (the gamepad selector starts here in the shop), or null.</summary>
        public Selectable FirstTile
        {
            get
            {
                foreach (var item in m_Items)
                    if (item != null && item.isActiveAndEnabled && item.button != null && item.button.isActiveAndEnabled) return item.button;
                return null;
            }
        }
        PlayerState m_State;
        PlanningContext m_Context;
        float m_LastWidth = -1f;
        /// <summary>What the current tiles were made from (the built-in prefab or your own from UI Skin > Shop).</summary>
        GameObject m_ItemSource;
        /// <summary>The grid's children: the tile itself, or the holder around one of your own cards.</summary>
        readonly List<GameObject> m_Holders = new List<GameObject>();
        Vector2 m_DefaultSpacing = new Vector2(38f, 36f);
        int m_DefaultTopPadding = 30;

        public RectTransform ExpandButtonRect => (RectTransform)expandButton.transform;
        public RectTransform RemoveButtonRect => removeButton != null ? (RectTransform)removeButton.transform : null;
        public RectTransform NextNightButtonRect => (RectTransform)nextNightButton.transform;
        /// <summary>The shop's own Audience button, or null (scenes built since 2026-11-15 use the menu bar's).</summary>
        public RectTransform RolodexButtonRect => rolodexButton != null ? (RectTransform)rolodexButton.transform : null;
        public RectTransform PowerButtonRect => power != null ? power.UseButtonRect : null;

        /// <summary>Height of the shop timer above Go Live (it fits the price band over the toolbar's buttons).</summary>
        public const float ShopTimerHeight = 42f;
        public const float ShopTimerWidth = 128f;
        /// <summary>Space between Go Live's top edge and the timer.</summary>
        public const float ShopTimerGap = 2f;

        /// <summary>
        /// Scenes built before 2026-11-28 have the timer over the Stream Chat: it moves into the shop's toolbar, just above
        /// the Go Live / Ready button (a Rebuild builds it there).
        /// </summary>
        public TurnTimerView AdoptShopTimer(TurnTimerView timer)
        {
            if (shopTimer != null || timer == null || nextNightButton == null) return shopTimer;
            var rect = (RectTransform)timer.transform;
            var buttonRect = (RectTransform)nextNightButton.transform;
            rect.SetParent(buttonRect.parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.localScale = Vector3.one;
            rect.sizeDelta = new Vector2(ShopTimerWidth, ShopTimerHeight);
            PinAbove.Attach(rect, buttonRect, ShopTimerGap);
            shopTimer = timer;
            return shopTimer;
        }

        void Awake()
        {
            expandButton.onClick.AddListener(() => ExpandClicked?.Invoke());
            if (removeButton != null)
            {
                removeButton.onClick.AddListener(() => RemoveClicked?.Invoke());
                PointerEnterSignal.On(removeButton.gameObject).Entered += () => RemoveHovered?.Invoke();
            }
            if (rolodexButton != null) rolodexButton.onClick.AddListener(() => RolodexClicked?.Invoke());
            nextNightButton.onClick.AddListener(() => NextNightClicked?.Invoke());
            // Gamepad: each shop button has its own pad button (Settings > Controller).
            PadShortcut.Bind(expandButton, PadAction.RaiseSubCap);
            PadShortcut.Bind(removeButton, PadAction.RemoveViewer);
            PadShortcut.Bind(nextNightButton, PadAction.GoLive);
            PadShortcut.Bind(addStreamButton, PadAction.AddStream);
            PadShortcut.Bind(addViewerButton, PadAction.AddShopViewer);
            PadShortcut.Bind(rolodexButton, PadAction.Audience);
            if (power != null) power.UseClicked += () => PowerClicked?.Invoke();
            if (gate != null) gate.ReadyClicked += () => ShopReadyClicked?.Invoke();
            if (addStreamButton != null) addStreamButton.onClick.AddListener(() => AddStreamClicked?.Invoke());
            if (addViewerButton != null) addViewerButton.onClick.AddListener(() => AddShopViewerClicked?.Invoke());
            if (shopGrid != null)
            {
                m_DefaultSpacing = shopGrid.spacing;
                m_DefaultTopPadding = shopGrid.padding.top;
            }
            EnsureFilter();
            if (filter != null) filter.Changed += _ => OnSkinChanged();
            UISkin.SkinChanged += OnSkinChanged;
            Loc.Changed += OnLanguageChanged;
        }

        /// <summary>
        /// Scenes built before the shop filter (2026-11-21): makes its band between the toolbar and the grid, moving the grid
        /// down to make room. Rebuilt scenes have it already.
        /// </summary>
        void EnsureFilter()
        {
            if (filter != null || shopViewport == null) return;
            var scroll = shopViewport.GetComponentInParent<ScrollRect>();
            var grid = scroll != null ? (RectTransform)scroll.transform : shopViewport;
            // Only for the layout the builder makes: the grid stretched to the panel's top, under the toolbar.
            if (grid.parent == null || !Mathf.Approximately(grid.anchorMax.y, 1f)) return;
            float top = grid.offsetMax.y;
            var band = UiFactory.Rect("Filter", grid.parent);
            band.anchorMin = new Vector2(0f, 1f);
            band.anchorMax = new Vector2(1f, 1f);
            band.pivot = new Vector2(0.5f, 1f);
            band.offsetMin = new Vector2(24f, top - ShopFilterView.BandHeight);
            band.offsetMax = new Vector2(-24f, top);
            grid.offsetMax = new Vector2(grid.offsetMax.x, top - ShopFilterView.BandHeight);
            filter = band.gameObject.AddComponent<ShopFilterView>();
        }

        TMPro.TMP_Text m_EmptyLabel;

        /// <summary>"No viewers match this filter", in the middle of the grid while the filter hides every card.</summary>
        void ShowEmpty(bool show)
        {
            if (m_EmptyLabel == null)
            {
                if (!show || shopViewport == null) return;
                m_EmptyLabel = UiFactory.Text("FilterEmpty", shopViewport, 26f, SitePalette.TextDim);
                UiFactory.Stretch(m_EmptyLabel.rectTransform, 40f);
            }
            m_EmptyLabel.gameObject.SetActive(show);
            if (!show) return;
            m_EmptyLabel.color = SiteColours.Get(SiteColourRole.SecondaryText, m_EmptyLabel.transform);
            m_EmptyLabel.text = Loc.Get("shop.filter_empty", "filter", ShopFilterView.NameOf(filter.Current));
        }

        void OnDestroy()
        {
            Loc.Changed -= OnLanguageChanged;
            UISkin.SkinChanged -= OnSkinChanged;
        }

        /// <summary>UI Skin > Shop changed (while playing): draw the shop again with the new cards and sizes.</summary>
        void OnSkinChanged()
        {
            if (this != null && m_State != null && isActiveAndEnabled) Render(m_State, m_Context);
        }

        void OnLanguageChanged()
        {
            if (m_State != null) Render(m_State, m_Context);
        }

        void Update()
        {
            if (shopViewport != null && !Mathf.Approximately(shopViewport.rect.width, m_LastWidth)) LayoutGrid();
        }

        /// <summary>The tile selling this viewer (for the purchase flourish and presence highlights), or null.</summary>
        public ShopItemView FindItem(GuestType type)
        {
            for (int i = 0; i < m_Items.Count && i < m_Holders.Count; i++)
                if (m_Holders[i] != null && m_Holders[i].activeSelf && m_Items[i].Type == type) return m_Items[i];
            return null;
        }

        public void Render(PlayerState s, PlanningContext ctx)
        {
            m_State = s;
            m_Context = ctx;
            bool watching = ctx.Owner != null;
            bool waitingForTurn = ctx.Turns && !ctx.MyTurn && !watching;

            // Free For All: the gate covers the shop until it opens, on a board you're watching too (2026-11-28): a player whose
            // stream is over sees their waiting panel, so that's what you see of them, not their shop.
            bool gated = ctx.ShopGated;
            // The shop's rules (shared stock, everyone shopping at once in Free For All) are in the rules, not on screen.
            if (headerLabel != null)
                headerLabel.text = watching ? Loc.Get("shop.header_other", "player", ctx.Owner) : Loc.Get("shop.header");

            bool readyLocked = ctx.Multiplayer && ctx.SyncNights && ctx.LocalReady;
            bool locked = readyLocked || watching || waitingForTurn || gated;
            string lockReason = watching ? Loc.Get("shop.lock_watching", "player", ctx.Owner)
                : waitingForTurn ? Loc.Get("shop.lock_turn")
                : gated ? Loc.Get("shop.lock_gate")
                : Loc.Get("shop.lock_ready");
            RenderGate(ctx, gated);

            int member = ctx.Member;
            var expandBlocker = PartyEngine.GetExpandBlocker(s, member);
            expandButton.interactable = expandBlocker == null && !locked;
            int capacity = s.CapacityOf(member);
            bool maxed = capacity >= PartyEngine.MaxCapacity(s);
            string expandWords = maxed ? Loc.Get("shop.cap_maxed")
                : Loc.Get("shop.raise_cap", ("from", capacity), ("to", capacity + 1), ("cost", GameIcons.Amount(ResourceIcon.Influence, PartyEngine.ExpansionCost(s, member))));
            // Boomers made upgrades cheaper for this shop.
            if (!maxed && s.ExpansionDiscount > 0)
                expandWords += "\n" + GameIcons.Tag(Community.Boomer) + " " + Loc.Get("log.perk_boomer", "value", s.ExpansionDiscount);
            // Icon buttons (the website look): numbers on the buttons, words in the tooltips.
            bool expandSkinned = expandButton.TryGetComponent<ShopButtonSkin>(out var expandSkin);
            bool iconLook = expandSkinned || rolodexTooltip != null;
            if (expandSkinned)
            {
                // The button says +1 (or the maxed Sub Cap) unless UI Skin > Shop says otherwise; the price sits above it.
                expandSkin.SetCaption(maxed ? capacity.ToString() : "+1");
                int cost = PartyEngine.ExpansionCost(s, member);
                SetCost(expandCost, maxed ? string.Empty : GameIcons.Amount(ResourceIcon.Influence, cost), s.Influence >= cost);
            }
            else if (expandLabel != null)
            {
                // Older scenes: icon buttons carry numbers only (Sub Cap now -> next, and the price); the words are in the tooltip.
                expandLabel.text = iconLook
                    ? (maxed ? capacity.ToString() : $"+1   {GameIcons.Amount(ResourceIcon.Influence, PartyEngine.ExpansionCost(s, member))}")
                    : expandWords;
            }
            if (expandTooltip != null)
            {
                string why = watching || waitingForTurn ? lockReason : expandBlocker != null ? Loc.Error(expandBlocker) : null;
                if (iconLook)
                {
                    var tip = maxed
                        ? TipText.Titled(Loc.Get("shop.cap_maxed"))
                        : TipText.Titled(Loc.Get("shop.raise_cap_title", "from", capacity, "to", capacity + 1),
                            GameIcons.Amount(ResourceIcon.Influence, PartyEngine.ExpansionCost(s, member)));
                    tip.Line(Loc.Get("shop.raise_cap_tip"));
                    if (!maxed && s.ExpansionDiscount > 0)
                        tip.Good(GameIcons.Tag(Community.Boomer) + " " + Loc.Get("log.perk_boomer", "value", s.ExpansionDiscount));
                    expandTooltip.Text = tip.Warn(why);
                }
                else expandTooltip.Text = why ?? Loc.Get("shop.raise_cap_tip");
            }

            RenderRemove(s, member, locked, watching || waitingForTurn ? lockReason : null);
            RenderEndless(s, locked, watching || waitingForTurn || gated ? lockReason : null);

            // Older scenes only: the shop's own Audience button (it's in the menu bar now).
            if (rolodexButton != null)
            {
                string audienceWords = watching
                    ? Loc.Get("shop.view_audience_other", "player", ctx.Owner, "count", s.PermanentCount)
                    : Loc.Get("shop.view_audience", "count", s.PermanentCount);
                if (rolodexTooltip != null)
                {
                    if (rolodexButton.TryGetComponent<ShopButtonSkin>(out var rolodexSkin)) rolodexSkin.SetCaption(s.PermanentCount.ToString());
                    else if (rolodexLabel != null) rolodexLabel.text = s.PermanentCount.ToString();
                    rolodexTooltip.Text = audienceWords + "  <color=#B9AED6>[A]</color>";
                }
                else if (rolodexLabel != null) rolodexLabel.text = audienceWords + "  <color=#B9AED6>[A]</color>";
            }

            if (power != null) power.Render(s, ctx.RivalsAvailable, locked ? lockReason : null, ctx.Owner, ctx.Member);

            RenderNextButton(s, ctx, watching);

            // Your own card prefab (UI Skin > Shop) replaces the built-in tiles; changing it while playing rebuilds them.
            var source = CardSource();
            if (source != m_ItemSource) ClearItems(source);
            // The filter above the cards (2026-11-21) keeps only the viewers it matches; the rest wait, hidden, in their places.
            if (filter != null) filter.Refresh(s);
            int shown = 0;
            for (int i = 0; i < s.Shop.Count; i++)
            {
                if (i >= m_Items.Count) AddItem(source);
                var tile = m_Items[i];
                var type = s.Shop[i];
                bool match = filter == null || filter.Matches(type);
                m_Holders[i].SetActive(match);
                if (!match) continue;
                shown++;
                var blocker = PartyEngine.GetBuyBlocker(s, type, member);
                tile.Bind(type, s, locked ? lockReason : blocker != null ? Loc.Error(blocker) : null, member);
            }
            for (int i = s.Shop.Count; i < m_Holders.Count; i++) m_Holders[i].SetActive(false);
            ShowEmpty(shown == 0 && s.Shop.Count > 0 && filter != null && !filter.Current.IsAll);
            LayoutGrid();
        }

        /// <summary>The price above a shop button: the Influence icon and amount, red when you can't afford it.</summary>
        static void SetCost(TMP_Text label, string text, bool affordable)
        {
            if (label == null) return;
            label.text = text;
            label.color = ShopLook.CostColour(affordable, SiteColours.Get(SiteColourRole.Text, label.transform));
        }

        /// <summary>The card prefab in use: yours from UI Skin > Shop, or the built-in tile.</summary>
        GameObject CardSource()
        {
            var look = ShopLook.Current;
            var custom = look != null ? look.cardPrefab : null;
            return custom != null ? custom : shopItemPrefab != null ? shopItemPrefab.gameObject : null;
        }

        bool UsingOwnCards => m_ItemSource != null && shopItemPrefab != null && m_ItemSource != shopItemPrefab.gameObject;

        void ClearItems(GameObject source)
        {
            foreach (var holder in m_Holders)
                if (holder != null) Destroy(holder);
            m_Holders.Clear();
            m_Items.Clear();
            m_ItemSource = source;
        }

        void AddItem(GameObject source)
        {
            ShopItemView item;
            GameObject holder;
            if (shopItemPrefab != null && source == shopItemPrefab.gameObject)
            {
                item = Instantiate(shopItemPrefab, shopGrid.transform);
                holder = item.gameObject;
            }
            else
            {
                // Your own card: kept at the size you designed it at, scaled to fit the grid's cell.
                holder = new GameObject(source.name, typeof(RectTransform));
                holder.transform.SetParent(shopGrid.transform, false);
                item = holder.AddComponent<ShopCardFit>().Spawn(source);
            }
            item.BuyClicked += type => BuyClicked?.Invoke(type);
            item.Hovered += (view, on) => ShopHovered?.Invoke(on ? view.Type : (GuestType?)null);
            m_Items.Add(item);
            m_Holders.Add(holder);
        }

        /// <summary>Remove a Viewer: the price on the button (a minus and the Influence), the words and any reason in its tooltip.</summary>
        void RenderRemove(PlayerState s, int member, bool locked, string lockReason)
        {
            if (removeButton == null) return;
            var blocker = PartyEngine.GetRemoveBlocker(s, member);
            removeButton.interactable = blocker == null && !locked;
            string price = GameIcons.Amount(ResourceIcon.Influence, PartyEngine.RemovalCost(s, member));
            if (removeButton.TryGetComponent<ShopButtonSkin>(out var removeSkin))
            {
                removeSkin.SetCaption("-1");
                SetCost(removeCost, price, s.Influence >= PartyEngine.RemovalCost(s, member));
            }
            else if (removeLabel != null) removeLabel.text = "-1   " + price;
            if (removeTooltip != null)
            {
                string why = lockReason ?? (blocker != null ? Loc.Error(blocker) : null);
                removeTooltip.Text = TipText.Titled(Loc.Get("shop.remove_viewer_title"), price)
                    .Line(Loc.Get("shop.remove_viewer_tip"))
                    .Detail(Loc.Get("shop.remove_viewer_rule", "min", GameRules.MinAudience, "step", GameRules.RemovalCostStep))
                    .Warn(why);
            }
        }

        /// <summary>
        /// Endless: Add a Stream and Add a Viewer to the Shop, each with its Trophy price above it (red when you can't afford
        /// it). Hidden in the other modes. Their look (icon, text, shape, size) is in UI Skin > Shop like the other buttons.
        /// </summary>
        void RenderEndless(PlayerState s, bool locked, string lockReason)
        {
            bool endless = s.IsEndless;
            // Single player has nothing to wait for: the (empty) waiting line makes room for the two Endless buttons.
            if (waitingLabel != null) waitingLabel.gameObject.SetActive(!(endless && !m_Context.Multiplayer));
            RenderEndlessButton(addStreamButton, addStreamCost, addStreamTooltip, endless, locked, lockReason, PartyEngine.GetExtraStreamBlocker(s),
                PartyEngine.ExtraStreamCost(s), s.Trophies, Loc.Get("shop.add_stream"),
                Loc.Get("shop.add_stream_tip"), Loc.Get("shop.add_stream_detail", "streams", s.TotalNights, "left", s.NightsRemaining));
            RenderEndlessButton(addViewerButton, addViewerCost, addViewerTooltip, endless, locked, lockReason, PartyEngine.GetShopViewerBlocker(s),
                PartyEngine.ShopViewerCost(s), s.Trophies, Loc.Get("shop.add_viewer"), Loc.Get("shop.add_viewer_tip", "count", GameRules.EndlessViewerChoices));
        }

        static void RenderEndlessButton(Button button, TMP_Text costLabel, TooltipTrigger tooltip, bool shown, bool locked, string lockReason, string blocker,
            int cost, int trophies, string title, string tip, string detail = null)
        {
            if (button == null) return;
            button.gameObject.SetActive(shown);
            if (costLabel != null) costLabel.gameObject.SetActive(shown);
            if (!shown) return;
            button.interactable = blocker == null && !locked;
            if (button.TryGetComponent<ShopButtonSkin>(out var skin)) skin.SetCaption("+1");
            SetCost(costLabel, GameIcons.Amount(ResourceIcon.Plays, cost), trophies >= cost);
            if (tooltip != null)
            {
                string why = lockReason ?? (blocker != null ? Loc.Error(blocker) : null);
                tooltip.Text = TipText.Titled(title, GameIcons.Amount(ResourceIcon.Plays, cost)).Line(tip).Detail(detail).Warn(why);
            }
        }

        /// <summary>Free For All: the gate over the shop until it opens for everyone.</summary>
        void RenderGate(PlanningContext ctx, bool gated)
        {
            if (gate == null) return;
            if (!gated)
            {
                gate.Hide();
                return;
            }

            // No footer notice any more (it said the shop was first come, first served; that's in the rules now).
            const string notice = null;
            if (ctx.Stage == RoundStage.Countdown)
            {
                gate.Show(Loc.Get("gate.countdown_title"), Loc.Get("gate.countdown_body"), notice, null, ctx.StreamRecap);
                return;
            }

            // Watching another player (2026-11-28): their gate as they see it, read-only (no button; it's theirs to press).
            bool watching = ctx.Owner != null;
            string watchingLine = watching ? "\n" + Loc.Get("gate.watching", "player", ctx.Owner) : string.Empty;

            // Others still streaming: just "Waiting for other streamers" (no summary yet, no button).
            if (!ctx.AllStreamsOver)
            {
                gate.Show(Loc.Get("gate.waiting_streamers_title"), Loc.Get("gate.still_streaming", "players", ctx.StillStreaming) + watchingLine, notice, null,
                    ctx.StreamRecap);
                return;
            }

            // Every stream is over: the round's stream summary (a column per player) and Ready for the Shop.
            string waiting = !string.IsNullOrEmpty(ctx.NotReadyForShop) ? Loc.Get("gate.not_ready_yet", "players", ctx.NotReadyForShop)
                : Loc.Get("gate.everyone_ready");
            if (watching)
                gate.Show(Loc.Get(ctx.LocalReadyForShop ? "gate.waiting_title" : "gate.streams_over_title"), waiting + watchingLine, notice, null, ctx.StreamRecap);
            else if (ctx.LocalReadyForShop)
                gate.Show(Loc.Get("gate.waiting_title"), waiting, notice, Loc.Get("gate.cancel_ready"), ctx.StreamRecap);
            else
                gate.Show(Loc.Get("gate.streams_over_title"), Loc.Get("gate.ready_body") + "  " + waiting, notice,
                    Loc.Get("gate.go_to_shop") + "  <size=70%>[Space]</size>", ctx.StreamRecap);
        }

        void RenderNextButton(PlayerState s, PlanningContext ctx, bool watching)
        {
            bool nextInteractable = true;
            bool ready = false;
            string words;
            string waiting;
            if (ctx.ShopGated && !watching)
            {
                // Free For All: the next night waits until everyone has shopped.
                nextInteractable = false;
                words = Loc.Get("shop.ready_for", "night", s.Night + 1);
                waiting = Loc.Get("shop.gate_hint");
            }
            else if (watching)
            {
                nextInteractable = false;
                words = ctx.Turns ? Loc.Get("shop.other_shopping", "player", ctx.Owner) : Loc.Get("shop.watching", "player", ctx.Owner);
                waiting = Loc.Get(ctx.Turns ? "shop.turn_ends_hint" : "shop.go_back_hint");
            }
            else if (ctx.Turns)
            {
                if (ctx.MyTurn)
                {
                    words = Loc.Get("shop.end_turn") + "  <size=70%>[Space]</size>";
                    waiting = string.IsNullOrEmpty(ctx.NextName)
                        ? Loc.Get("shop.next_night_after", "night", s.Night + 1)
                        : Loc.Get("shop.next_player", "player", ctx.NextName);
                }
                else
                {
                    nextInteractable = false;
                    words = Loc.Get("shop.waiting_turn");
                    waiting = string.IsNullOrEmpty(ctx.ActiveName) ? string.Empty : Loc.Get("shop.their_turn", "player", ctx.ActiveName);
                }
            }
            else if (ctx.Multiplayer && ctx.SyncNights)
            {
                // Ready toggles (2026-12-30, user request; it was final from 2026-11-26): the button shows its Ready look while
                // you're ready, and pressing it again takes that back so you can keep shopping.
                ready = ctx.LocalReady;
                words = ctx.LocalReady ? Loc.Get("shop.ready_cancel") + "  <size=70%>[Space]</size>"
                    : Loc.Get("shop.ready_for", "night", s.Night + 1) + "  <size=70%>[Space]</size>";
                waiting = ctx.LocalReady
                    ? (string.IsNullOrEmpty(ctx.WaitingFor) ? Loc.Get("shop.starting") : Loc.Get("shop.waiting_for", "players", ctx.WaitingFor))
                    : Loc.Get("shop.everyone_ready_hint");
            }
            else
            {
                words = Loc.Get("shop.start_night", "night", s.Night + 1) + "  <size=70%>[Space]</size>";
                waiting = string.Empty;
            }

            // Icon button: the words go to the tooltip, the icon shows Go Live (or the Ready icon while you're ready).
            if (nextNightTooltip != null) nextNightTooltip.Text = words;
            bool skinned = nextNightButton.TryGetComponent<ShopButtonSkin>(out var goLiveSkin);
            if (skinned) goLiveSkin.SetCaption(string.Empty);
            if (nextNightLabel != null) nextNightLabel.text = nextNightTooltip != null ? (s.Night + 1).ToString() : words;
            if (nextNightIcon != null) nextNightIcon.SetActive(!ready);
            if (nextReadyIcon != null) nextReadyIcon.SetActive(ready);
            // In single player the waiting line has nothing to say; in multiplayer it names who you're waiting for.
            if (waitingLabel != null) waitingLabel.text = nextNightTooltip != null && !ctx.Multiplayer ? string.Empty : waiting;
            nextNightButton.interactable = nextInteractable;
            // The Ready look from UI Skin > Shop > Go Live (the Ready icon, art, fill and icon colours). Only where Ready means
            // waiting for other players (online Free For All, 2v2, co-op): in single player and Versus the AI Go Live just goes
            // live, and in Take Turns (online or couch) it ends your turn, so its pressed art never shows there, not even while
            // held down (2026-12-30, user request).
            if (skinned)
            {
                goLiveSkin.UsesReadyLook = ctx.Multiplayer && ctx.SyncNights;
                goLiveSkin.SetPressed(ready, nextReadyIcon != null ? nextReadyIcon.GetComponent<Image>() : null);
            }
        }

        /// <summary>As many columns as fit, tiles between the minimum and maximum width.</summary>
        void LayoutGrid()
        {
            if (shopGrid == null || shopViewport == null) return;
            // UI Skin > Shop can change the card sizes, proportions and spacing (zero keeps the built-in values).
            var look = ShopLook.Current;
            var spacingXY = m_DefaultSpacing;
            if (look != null && look.cardSpacing.x > 0f) spacingXY.x = look.cardSpacing.x;
            if (look != null && look.cardSpacing.y > 0f) spacingXY.y = look.cardSpacing.y;
            // Extra room between rows (the card piles peek out above each card and eat into the space down).
            float rowGap = look != null ? look.RowGap : ShopLook.BuiltInRowGap;
            spacingXY.y += rowGap;
            if (shopGrid.spacing != spacingXY) shopGrid.spacing = spacingXY;
            // The space above the first row is the grid's top padding: the skin's value, or the built-in padding plus the
            // same extra row gap, so the first row gets as much room above its piles as the others.
            int top = Mathf.RoundToInt(look != null && look.firstRowSpace >= 0f ? look.firstRowSpace : m_DefaultTopPadding + rowGap);
            var padding = shopGrid.padding;
            if (padding.top != top) shopGrid.padding = new RectOffset(padding.left, padding.right, top, padding.bottom);
            float minWidth = look != null && look.minCardWidth > 0f ? look.minCardWidth : minTileWidth;
            float maxWidth = Mathf.Max(minWidth, look != null && look.maxCardWidth > 0f ? look.maxCardWidth : maxTileWidth);
            float aspect = tileAspect;
            if (look != null && look.cardAspect > 0f) aspect = look.cardAspect;
            else if (UsingOwnCards)
            {
                // Your own cards keep the proportions you designed them at.
                var design = ShopCardFit.DesignSize(m_ItemSource);
                aspect = design.y / design.x;
            }

            m_LastWidth = shopViewport.rect.width;
            float width = m_LastWidth - shopGrid.padding.horizontal;
            // Also catches NaN and infinite widths (a window resized to nothing), which "<= 1" lets through.
            if (!(width > 1f) || float.IsInfinity(width)) return;
            float spacing = shopGrid.spacing.x;
            int columns = Mathf.Max(1, Mathf.FloorToInt((width + spacing) / (minWidth + spacing)));
            float tileWidth = Mathf.Min(maxWidth, (width - spacing * (columns - 1)) / columns);
            shopGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            shopGrid.constraintCount = columns;
            shopGrid.cellSize = new Vector2(tileWidth, tileWidth * aspect);
        }
    }
}
