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
    /// The shop filter (2026-11-21), in the band above the viewer cards. A single button shows the filter in use; clicking it
    /// slides a tray out to its right with one button per filter: All, every community in the game, then Risk, Shield,
    /// Trophies and Has Active (2026-12-09: viewers with an action, shown with the UI Skin's action icon). Each shows how many viewers in this shop match, and is greyed out when none do. Picking one filters the shop
    /// and the tray slides back into the button. Clicking anywhere else (or the button again) closes it too.
    /// <para>
    /// Everything is built in code on this object's RectTransform, so it follows the UI Skin: the button's funnel is the Shop
    /// Filter slot, the community icons come from the Game Database, Risk / Trophies use the resource icons, Shield the Cancels
    /// Risk badge, and the colours are the shop panel's Site Colours. Move or resize the band in the Game scene.
    /// </para>
    /// </summary>
    public sealed class ShopFilterView : MonoBehaviour
    {
        /// <summary>Height of the band the builder (and older scenes, at runtime) makes for the filter above the shop grid.</summary>
        public const float BandHeight = 74f;

        [Tooltip("Height of the button and the tray (at least tall enough for a filter, its count and the tray's border).")]
        public float height = 64f;

        /// <summary>
        /// The button's and the tray's height: the set height, raised so a full-size filter and its count fit inside the tray's
        /// border with room above and below (2026-11-29), never taller than the band it sits in.
        /// </summary>
        float BarHeight
        {
            get
            {
                float wanted = Mathf.Max(height, optionSize + 2f * VerticalMargin);
                float band = m_Root != null && m_Root.rect.height > 1f ? m_Root.rect.height : BandHeight;
                return Mathf.Min(wanted, band);
            }
        }
        [Tooltip("Width of the button (icon, the filter's name and the arrow).")]
        public float buttonWidth = 210f;
        [Tooltip("Size of each filter in the tray (it shrinks when the shop is too narrow for them all).")]
        public float optionSize = 46f;
        public float optionSpacing = 8f;
        [Tooltip("Seconds the tray takes to slide out, and back in (the Fast Animations setting shortens both).")]
        public float openSeconds = 0.24f;
        public float closeSeconds = 0.16f;

        /// <summary>Sorting order of the open tray: above the game screen, below the overlays (tooltips, dialogs: 100).</summary>
        const int OpenSortingOrder = 50;
        const float TrayGap = 10f;
        // Room inside the tray (2026-11-29): the frame's line is about 4.6 px thick (RuntimeSprites.RoundedFrame at
        // BorderPixelsPerUnit) with rounded corners, so the filters keep clear of it on every side, counts included.
        const float TrayPadding = 14f;
        /// <summary>The frame's line: the tray's mask stops inside it, so nothing ever draws over the border.</summary>
        const float BorderInset = 5f;
        /// <summary>Space between a filter and the tray's top and bottom edges (the line plus a little air).</summary>
        const float VerticalMargin = 9f;
        const float SeparatorWidth = 18f;
        const float BorderPixelsPerUnit = 1.4f;

        /// <summary>The filter changed (the shop draws itself again).</summary>
        public event Action<ShopFilter> Changed;

        public ShopFilter Current { get; private set; } = ShopFilter.All;
        public bool IsOpen { get; private set; }

        sealed class Option
        {
            public ShopFilter Filter;
            public RectTransform Rect;
            public Button Button;
            public CanvasGroup Group;
            public Image Selected;
            public Image Icon;
            public TMP_Text Count;
            public TooltipTrigger Tooltip;
            public float X;
            public int Matches;
        }

        readonly List<Option> m_Options = new List<Option>();
        readonly List<RectTransform> m_Separators = new List<RectTransform>();

        bool m_Built;
        RectTransform m_Root;
        Button m_Button;
        Image m_ButtonFill;
        Image m_ButtonBorder;
        Image m_ButtonIcon;
        TMP_Text m_ButtonLabel;
        RectTransform m_Chevron;
        TooltipTrigger m_ButtonTooltip;
        RectTransform m_Tray;
        Image m_TrayFill;
        Image m_TrayBorder;
        RectTransform m_TrayContent;
        Canvas m_Canvas;
        GameObject m_Blocker;
        Coroutine m_Motion;
        float m_TrayWidth;
        /// <summary>The viewers the counts were last made from (the shop's, or the roster in How to Play).</summary>
        IReadOnlyList<GuestType> m_Types;
        RectTransform m_ButtonRect;

        void Awake()
        {
            Build();
            UISkin.SkinChanged += OnSkinChanged;
            Loc.Changed += OnLanguageChanged;
        }

        void OnDestroy()
        {
            UISkin.SkinChanged -= OnSkinChanged;
            Loc.Changed -= OnLanguageChanged;
            DestroyBlocker();
        }

        /// <summary>The shop was hidden (a stream started): the tray closes at once.</summary>
        void OnDisable() => CloseNow();

        void OnSkinChanged()
        {
            if (this == null || !m_Built) return;
            Paint();
            if (m_Types != null) Refresh(m_Types);
        }

        void OnLanguageChanged()
        {
            if (m_Types != null) Refresh(m_Types);
        }

        /// <summary>Whether the shop keeps this viewer on show.</summary>
        public bool Matches(GuestType type) => Current.Matches(type);

        // The texts that name what is being filtered (2026-12-06: How to Play's Viewers tab uses the same filter over every
        // viewer in the game, so it sets its own: "Filter the viewers", "12 in the game"...). Not serialized: set in code.

        /// <summary>The button's tooltip title.</summary>
        public string TitleKey { get; set; } = "shop.filter_title";
        /// <summary>Each filter's count line ({count}).</summary>
        public string CountKey { get; set; } = "shop.filter_count";
        /// <summary>The All filter's description.</summary>
        public string AllTipKey { get; set; } = "shop.filter_all_tip";

        /// <summary>
        /// Counts what each filter would keep in this shop (and greys out the ones that keep nothing), and writes the button's
        /// name and tooltips. Call on every shop render.
        /// </summary>
        public void Refresh(PlayerState s)
        {
            Refresh(s != null ? (IReadOnlyList<GuestType>)s.Shop : Array.Empty<GuestType>());
        }

        /// <summary>
        /// The same for any list of viewers (2026-12-06: How to Play's Viewers tab counts the whole roster): each filter's count,
        /// the ones that keep nothing greyed out, the button's name and the tooltips.
        /// </summary>
        public void Refresh(IReadOnlyList<GuestType> types)
        {
            Build();
            m_Types = types;
            foreach (var option in m_Options)
            {
                int matches = 0;
                if (types != null)
                    foreach (var type in types)
                        if (option.Filter.Matches(type)) matches++;
                option.Matches = matches;
                bool usable = matches > 0 || option.Filter.IsAll;
                option.Button.interactable = usable;
                option.Group.alpha = usable ? 1f : 0.32f;
                option.Count.text = option.Filter.IsAll || matches == 0 ? string.Empty : matches.ToString();
                option.Selected.enabled = option.Filter == Current;
                option.Tooltip.Text = TipText.Titled(NameOf(option.Filter), Loc.Get(CountKey, "count", matches)).Line(DescriptionOf(option.Filter, AllTipKey));
            }
            PaintButton();
        }

        /// <summary>Paints the colours and icons again (after its Site Colours panel changed).</summary>
        public void Repaint()
        {
            if (m_Built) Paint();
        }

        /// <summary>
        /// New sizes for the button and the tray (How to Play takes them from UI Skin > How to Play viewer filter). Built
        /// already: the button and the tray move to fit.
        /// </summary>
        public void ApplySizes(float barHeight, float width, float filterSize)
        {
            height = barHeight;
            buttonWidth = width;
            optionSize = filterSize;
            if (!m_Built) return;
            PlaceButton();
            Layout();
            SetOpenness(m_Openness);
        }

        // ------------------------------------------------------------------ open and close

        void Toggle()
        {
            if (IsOpen) Close();
            else Open();
        }

        public void Open()
        {
            if (IsOpen || !isActiveAndEnabled) return;
            IsOpen = true;
            Layout();
            // Above everything on the game screen while open, with a click catcher just under it that closes it.
            m_Canvas.overrideSorting = true;
            m_Canvas.sortingOrder = OpenSortingOrder;
            CreateBlocker();
            m_Tray.gameObject.SetActive(true);
            Animate(1f, openSeconds);
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            DestroyBlocker();
            Animate(0f, closeSeconds);
        }

        void CloseNow()
        {
            IsOpen = false;
            DestroyBlocker();
            if (m_Motion != null) StopCoroutine(m_Motion);
            m_Motion = null;
            if (!m_Built) return;
            SetOpenness(0f);
            m_Tray.gameObject.SetActive(false);
            m_Canvas.overrideSorting = false;
        }

        void Animate(float to, float seconds)
        {
            if (m_Motion != null) StopCoroutine(m_Motion);
            m_Motion = isActiveAndEnabled ? StartCoroutine(Slide(to, seconds)) : null;
            if (m_Motion == null) CloseNow();
        }

        float m_Openness;

        IEnumerator Slide(float to, float seconds)
        {
            float from = m_Openness;
            float duration = Mathf.Max(0.01f, UITween.Scaled(seconds) * Mathf.Abs(to - from));
            for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
            {
                float k = t / duration;
                // Out: quick start, soft landing. In: gathers speed as it tucks away.
                float eased = to > from ? UITween.EaseOutCubic(k) : k * k;
                SetOpenness(Mathf.Lerp(from, to, eased));
                yield return null;
            }
            SetOpenness(to);
            m_Motion = null;
            if (to <= 0f)
            {
                m_Tray.gameObject.SetActive(false);
                m_Canvas.overrideSorting = false;
            }
        }

        /// <summary>0 = tucked into the button, 1 = fully out. The tray's mask reveals the filters left to right as it grows.</summary>
        void SetOpenness(float openness)
        {
            m_Openness = Mathf.Clamp01(openness);
            float width = m_TrayWidth * m_Openness;
            m_Tray.sizeDelta = new Vector2(width, BarHeight);
            m_Tray.gameObject.SetActive(width > 0.5f || IsOpen);
            // Each filter pops in as the edge passes it.
            foreach (var option in m_Options)
            {
                float reveal = Mathf.Clamp01((width - option.X) / (optionSize * 0.9f));
                // The icon pops, not the button (ButtonFeedback scales the button on hover and press).
                option.Icon.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.4f, 1f, UITween.EaseOutBack(reveal));
            }
            // The arrow turns round to point back at the button while the tray is out.
            if (m_Chevron != null) m_Chevron.localEulerAngles = new Vector3(0f, 0f, 180f * m_Openness);
        }

        /// <summary>A filter was picked in the tray: it's used at once, and the tray slides back into the button.</summary>
        void Choose(ShopFilter filter)
        {
            bool changed = filter != Current;
            Current = filter;
            foreach (var option in m_Options) option.Selected.enabled = option.Filter == Current;
            PaintButton();
            Close();
            if (changed) Changed?.Invoke(Current);
        }

        void CreateBlocker()
        {
            DestroyBlocker();
            var root = m_Canvas.rootCanvas != null ? m_Canvas.rootCanvas.transform : null;
            if (root == null) return;
            var rect = UiFactory.Rect("ShopFilterBlocker", root);
            UiFactory.Stretch(rect);
            var canvas = rect.gameObject.AddComponent<Canvas>();
            canvas.overrideSorting = true;
            canvas.sortingOrder = OpenSortingOrder - 1;
            rect.gameObject.AddComponent<GraphicRaycaster>();
            rect.gameObject.AddComponent<CanvasRenderer>();
            var catcher = rect.gameObject.AddComponent<Image>();
            catcher.color = Color.clear;
            catcher.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            var navigation = button.navigation;
            navigation.mode = Navigation.Mode.None;
            button.navigation = navigation;
            // Not a target for the gamepad selector (it only closes the tray).
            PadSelectorSkip.Add(button);
            button.onClick.AddListener(Close);
            m_Blocker = rect.gameObject;
        }

        void DestroyBlocker()
        {
            if (m_Blocker != null) Destroy(m_Blocker);
            m_Blocker = null;
        }

        // ------------------------------------------------------------------ building

        void Build()
        {
            if (m_Built) return;
            m_Built = true;
            m_Root = (RectTransform)transform;

            // Its own canvas, so the open tray can draw above the shop cards and take clicks before the blocker.
            m_Canvas = gameObject.GetComponent<Canvas>();
            if (m_Canvas == null) m_Canvas = gameObject.AddComponent<Canvas>();
            if (gameObject.GetComponent<GraphicRaycaster>() == null) gameObject.AddComponent<GraphicRaycaster>();

            // The button: [funnel or the chosen filter's icon] [its name] [>]
            var buttonRect = UiFactory.Rect("FilterButton", m_Root);
            m_ButtonRect = buttonRect;
            m_ButtonFill = UiFactory.Image("Fill", buttonRect, Color.white, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(m_ButtonFill.rectTransform);
            m_ButtonFill.raycastTarget = true;
            m_ButtonBorder = UiFactory.Image("Border", buttonRect, Color.black, RuntimeSprites.RoundedFrame, true);
            m_ButtonBorder.pixelsPerUnitMultiplier = BorderPixelsPerUnit;
            UiFactory.Stretch(m_ButtonBorder.rectTransform);
            m_ButtonIcon = UiFactory.Image("Icon", buttonRect, Color.black);
            m_ButtonIcon.preserveAspect = true;
            m_ButtonLabel = UiFactory.Text("Label", buttonRect, 24f, Color.black, TextAlignmentOptions.MidlineLeft);
            m_ButtonLabel.fontStyle = FontStyles.Bold;
            m_ButtonLabel.overflowMode = TextOverflowModes.Ellipsis;
            var chevron = UiFactory.Image("Arrow", buttonRect, Color.black, RuntimeSprites.Chevron);
            m_Chevron = chevron.rectTransform;
            UiFactory.Place(m_Chevron, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-34f, -10f), new Vector2(-14f, 10f));
            m_Button = buttonRect.gameObject.AddComponent<Button>();
            m_Button.targetGraphic = m_ButtonFill;
            m_Button.transition = Selectable.Transition.None;
            m_Button.onClick.AddListener(Toggle);
            buttonRect.gameObject.AddComponent<ButtonFeedback>();
            m_ButtonTooltip = buttonRect.gameObject.AddComponent<TooltipTrigger>();

            // The tray: grows out of the button's right edge; its mask shows the filters as they're uncovered.
            m_Tray = UiFactory.Rect("Tray", m_Root);
            m_Tray.anchorMin = m_Tray.anchorMax = new Vector2(0f, 0.5f);
            m_Tray.pivot = new Vector2(0f, 0.5f);
            m_TrayFill = UiFactory.Image("Fill", m_Tray, Color.white, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(m_TrayFill.rectTransform);
            m_TrayFill.raycastTarget = true;
            var mask = UiFactory.Rect("Mask", m_Tray);
            UiFactory.Stretch(mask, BorderInset);
            mask.gameObject.AddComponent<RectMask2D>();
            m_TrayContent = UiFactory.Rect("Filters", mask);
            m_TrayContent.anchorMin = m_TrayContent.anchorMax = new Vector2(0f, 0.5f);
            m_TrayContent.pivot = new Vector2(0f, 0.5f);
            m_TrayBorder = UiFactory.Image("Border", m_Tray, Color.black, RuntimeSprites.RoundedFrame, true);
            m_TrayBorder.pixelsPerUnitMultiplier = BorderPixelsPerUnit;
            UiFactory.Stretch(m_TrayBorder.rectTransform);

            AddOption(ShopFilter.All);
            AddSeparator();
            foreach (var community in Communities.All) AddOption(ShopFilter.Of(community));
            AddSeparator();
            AddOption(new ShopFilter(ShopFilterKind.Risk));
            AddOption(new ShopFilter(ShopFilterKind.Shield));
            AddOption(new ShopFilter(ShopFilterKind.Trophies));
            AddOption(new ShopFilter(ShopFilterKind.Active));

            PlaceButton();
            Paint();
            m_Tray.gameObject.SetActive(false);
            m_Canvas.overrideSorting = false;
        }

        /// <summary>The button's size and parts, and where the tray starts (from the sizes above).</summary>
        void PlaceButton()
        {
            float bar = BarHeight;
            UiFactory.Place(m_ButtonRect, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, -bar * 0.5f), new Vector2(buttonWidth, bar * 0.5f));
            float icon = bar * 0.56f;
            UiFactory.Place(m_ButtonIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(16f, -icon * 0.5f), new Vector2(16f + icon, icon * 0.5f));
            UiFactory.Place(m_ButtonLabel.rectTransform, Vector2.zero, Vector2.one, new Vector2(16f + icon + 10f, 4f), new Vector2(-40f, -4f));
            m_Tray.anchoredPosition = new Vector2(buttonWidth + TrayGap, 0f);
        }

        void AddOption(ShopFilter filter)
        {
            var rect = UiFactory.Rect("Filter_" + (filter.Kind == ShopFilterKind.Community ? filter.Community.ToString() : filter.Kind.ToString()), m_TrayContent);
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            var group = rect.gameObject.AddComponent<CanvasGroup>();
            // The highlight behind the filter in use.
            var selected = UiFactory.Image("Selected", rect, SiteTheme.AccentSoft, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(selected.rectTransform);
            var hit = UiFactory.Image("Hit", rect, Color.clear);
            UiFactory.Stretch(hit.rectTransform);
            hit.raycastTarget = true;
            var iconImage = UiFactory.Image("Icon", rect, Color.white);
            iconImage.preserveAspect = true;
            // The icon sits a little high, so its count (bottom right) reads under it.
            UiFactory.Place(iconImage.rectTransform, Vector2.zero, Vector2.one, new Vector2(7f, 10f), new Vector2(-7f, -4f));
            var count = UiFactory.Text("Count", rect, 15f, Color.black, TextAlignmentOptions.BottomRight);
            count.fontStyle = FontStyles.Bold;
            // Inside the filter's own square (it used to hang 6 px below and 5 px right of it, into the tray's line and past its mask).
            UiFactory.Place(count.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, 0f), new Vector2(-2f, 0f));
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = hit;
            button.transition = Selectable.Transition.None;
            rect.gameObject.AddComponent<ButtonFeedback>();
            var tooltip = rect.gameObject.AddComponent<TooltipTrigger>();
            var option = new Option
            {
                Filter = filter, Rect = rect, Button = button, Group = group, Selected = selected, Icon = iconImage, Count = count, Tooltip = tooltip,
            };
            button.onClick.AddListener(() => Choose(option.Filter));
            m_Options.Add(option);
        }

        void AddSeparator()
        {
            var line = UiFactory.Image("Separator", m_TrayContent, Color.black, RuntimeSprites.Square);
            line.rectTransform.anchorMin = line.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            line.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            m_Separators.Add(line.rectTransform);
            // Placed in Layout, between the options either side.
            line.gameObject.name = "Separator" + m_Separators.Count;
            m_SeparatorAfter.Add(m_Options.Count);
        }

        readonly List<int> m_SeparatorAfter = new List<int>();

        /// <summary>Places the filters in a row (shrinking them if the band is too narrow) and works out the tray's full width.</summary>
        void Layout()
        {
            float available = m_Root.rect.width - buttonWidth - TrayGap;
            int count = m_Options.Count;
            float separators = m_Separators.Count * SeparatorWidth;
            float needed = TrayPadding * 2f + count * optionSize + (count - 1) * optionSpacing + separators;
            float size = optionSize;
            if (available > 1f && needed > available)
                size = Mathf.Max(24f, (available - TrayPadding * 2f - separators - (count - 1) * optionSpacing) / count);
            // The filter and its count fit inside the tray's line, top and bottom.
            size = Mathf.Min(size, BarHeight - 2f * VerticalMargin);

            float x = TrayPadding;
            int separator = 0;
            for (int i = 0; i < count; i++)
            {
                if (separator < m_SeparatorAfter.Count && m_SeparatorAfter[separator] == i)
                {
                    var line = m_Separators[separator];
                    line.sizeDelta = new Vector2(3f, BarHeight * 0.56f);
                    line.anchoredPosition = new Vector2(x - optionSpacing * 0.5f + SeparatorWidth * 0.5f, 0f);
                    x += SeparatorWidth;
                    separator++;
                }
                var option = m_Options[i];
                option.Rect.sizeDelta = new Vector2(size, size);
                option.Rect.anchoredPosition = new Vector2(x + size * 0.5f, 0f);
                option.X = x;
                x += size + optionSpacing;
            }
            m_TrayWidth = x - optionSpacing + TrayPadding;
            m_TrayContent.sizeDelta = new Vector2(m_TrayWidth, BarHeight);
            // The mask starts inside the line: the filters keep the tray's own coordinates.
            m_TrayContent.anchoredPosition = new Vector2(-BorderInset, 0f);
        }

        // ------------------------------------------------------------------ looks

        /// <summary>Colours (the shop panel's Site Colours) and icons (the UI Skin and Game Database).</summary>
        void Paint()
        {
            var fill = SiteColours.Get(SiteColourRole.PanelFill, transform);
            var border = SiteColours.Get(SiteColourRole.PanelBorder, transform);
            var text = SiteColours.Get(SiteColourRole.Text, transform);
            m_ButtonFill.color = fill;
            m_TrayFill.color = fill;
            m_TrayBorder.color = border;
            m_ButtonLabel.color = text;
            m_Chevron.GetComponent<Image>().color = text;
            foreach (var line in m_Separators) line.GetComponent<Image>().color = SiteColours.Get(SiteColourRole.Divider, transform);
            foreach (var option in m_Options)
            {
                SetIcon(option.Icon, option.Filter, text);
                option.Count.color = text;
                option.Selected.color = SiteTheme.AccentSoft;
            }
            PaintButton();
        }

        void PaintButton()
        {
            if (!m_Built) return;
            var text = SiteColours.Get(SiteColourRole.Text, transform);
            // A filter in use: the button takes the site accent and names it.
            m_ButtonBorder.color = Current.IsAll ? SiteColours.Get(SiteColourRole.PanelBorder, transform) : SiteTheme.Accent;
            SetIcon(m_ButtonIcon, Current, text);
            m_ButtonLabel.text = NameOf(Current);
            m_ButtonTooltip.Text = TipText.Titled(Loc.Get(TitleKey), Current.IsAll ? null : NameOf(Current)).Line(Loc.Get("shop.filter_tip"));
        }

        static void SetIcon(Image image, ShopFilter filter, Color textColour)
        {
            var skin = GameDatabase.Instance.skin;
            switch (filter.Kind)
            {
                case ShopFilterKind.Community:
                    image.sprite = GameIcons.Sprite(filter.Community);
                    image.color = Color.white;
                    break;
                case ShopFilterKind.Risk:
                    image.sprite = GameIcons.Sprite(ResourceIcon.Risk);
                    image.color = GameIcons.Tint(ResourceIcon.Risk);
                    break;
                case ShopFilterKind.Trophies:
                    image.sprite = GameIcons.Sprite(ResourceIcon.Plays);
                    image.color = GameIcons.Tint(ResourceIcon.Plays);
                    break;
                case ShopFilterKind.Shield:
                {
                    var shield = skin != null ? skin.GetSprite(SkinSlot.IconCancel) : null;
                    image.sprite = shield != null ? shield : RuntimeSprites.Circle;
                    image.color = GameIcons.SlotTint(SkinSlot.IconCancel, UIPalette.Teal);
                    break;
                }
                case ShopFilterKind.Active:
                    // The active icon (UI Skin > Action button icon), the same one the Players panel's active badge uses.
                    image.sprite = PlayerRowView.ActiveIcon();
                    image.color = PlayerRowView.ActiveIconTint(UIPalette.Pink);
                    break;
                default:
                {
                    var funnel = skin != null ? skin.GetSprite(SkinSlot.IconFilter) : null;
                    image.sprite = funnel != null ? funnel : RuntimeSprites.Funnel;
                    image.color = funnel != null ? GameIcons.SlotTint(SkinSlot.IconFilter, textColour) : textColour;
                    break;
                }
            }
        }

        public static string NameOf(ShopFilter filter)
        {
            switch (filter.Kind)
            {
                case ShopFilterKind.Community: return CommunityVisuals.Name(filter.Community);
                case ShopFilterKind.Risk: return Loc.Get("shop.filter_risk");
                case ShopFilterKind.Shield: return Loc.Get("shop.filter_shield");
                case ShopFilterKind.Trophies: return Loc.Get("shop.filter_trophies");
                case ShopFilterKind.Active: return Loc.Get("shop.filter_active");
                default: return Loc.Get("shop.filter_all");
            }
        }

        static string DescriptionOf(ShopFilter filter, string allTipKey)
        {
            switch (filter.Kind)
            {
                case ShopFilterKind.Community: return Loc.Get("shop.filter_community_tip", "community", CommunityVisuals.Name(filter.Community));
                case ShopFilterKind.Risk: return Loc.Get("shop.filter_risk_tip");
                case ShopFilterKind.Shield: return Loc.Get("shop.filter_shield_tip");
                case ShopFilterKind.Trophies: return Loc.Get("shop.filter_trophies_tip");
                case ShopFilterKind.Active: return Loc.Get("shop.filter_active_tip");
                default: return Loc.Get(allTipKey);
            }
        }
    }
}
