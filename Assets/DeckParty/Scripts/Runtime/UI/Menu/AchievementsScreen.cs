using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Main menu > Achievements (2026-12-18): every achievement in the Achievement Library as a card (icon, name, what to do,
    /// progress "12 / 25" or the date it was unlocked), grouped by section with a section list down the left, and the overall
    /// count at the top. Secret ones show a question mark and no description until they're unlocked. Built at runtime (no
    /// Rebuild); colours and icons are UI Skin > Achievements.
    /// </summary>
    [AddComponentMenu("")]
    public sealed class AchievementsScreen : UIScreen
    {
        const float Top = 210f;
        const float Bottom = 44f;
        const float Side = 60f;
        const float ColumnWidth = 320f;
        const float ColumnGap = 30f;
        const float TabHeight = 58f;
        const float TabGap = 10f;
        const float CardGap = 16f;
        const float HeaderHeight = 58f;
        const int AllSections = -1;

        sealed class Card
        {
            public RectTransform Root;
            public Image Fill;
            public Image Edge;
            public Image Plate;
            public Image Icon;
            public TextMeshProUGUI Name;
            public TextMeshProUGUI Description;
            public TextMeshProUGUI Corner;
            public Image Track;
            public Image Bar;
            public AchievementDefinition Definition;
        }

        sealed class Header
        {
            public RectTransform Root;
            public TextMeshProUGUI Label;
            public Image Line;
        }

        MainMenuController m_Menu;
        bool m_Built;
        RectTransform m_Root;
        Image m_Backdrop;
        TextMeshProUGUI m_Title;
        TextMeshProUGUI m_Summary;
        Image m_SummaryTrack;
        Image m_SummaryBar;
        RectTransform m_Column;
        readonly List<PopUpButton> m_Tabs = new List<PopUpButton>();
        readonly List<int> m_TabSections = new List<int>();
        ScrollRect m_Scroll;
        RectTransform m_Viewport;
        RectTransform m_Content;
        PopUpButton m_Back;
        readonly List<Card> m_Cards = new List<Card>();
        readonly List<Header> m_Headers = new List<Header>();
        int m_Section = AllSections;
        float m_LaidOutWidth = -1f;
        bool m_Dirty;

        public void Init(MainMenuController menu) => m_Menu = menu;

        public static AchievementsScreen Create(Transform screens)
        {
            var rect = UiFactory.Rect("AchievementsScreen", screens);
            UiFactory.Stretch(rect);
            rect.gameObject.AddComponent<CanvasGroup>();
            var screen = rect.gameObject.AddComponent<AchievementsScreen>();
            screen.Build();
            rect.gameObject.SetActive(false);
            return screen;
        }

        void Awake()
        {
            Build();
            Loc.Changed += OnChanged;
            UISkin.SkinChanged += OnChanged;
        }

        protected override void OnDestroy()
        {
            Loc.Changed -= OnChanged;
            UISkin.SkinChanged -= OnChanged;
            Achievements.Changed -= OnChanged;
            base.OnDestroy();
        }

        void OnChanged()
        {
            if (IsVisible) m_Dirty = true;
        }

        protected override void OnShow()
        {
            Achievements.Changed -= OnChanged;
            Achievements.Changed += OnChanged;
            m_Scroll.verticalNormalizedPosition = 1f;
            Refresh();
        }

        protected override void OnHide() => Achievements.Changed -= OnChanged;

        protected override void OnUnloaded() => Achievements.Changed -= OnChanged;

        void Update()
        {
            if (!IsVisible) return;
            if (m_Dirty)
            {
                m_Dirty = false;
                Refresh();
            }
            else if (!Mathf.Approximately(m_Viewport.rect.width, m_LaidOutWidth)) Layout();
        }

        // ================================================================== building

        void Build()
        {
            if (m_Built) return;
            m_Built = true;
            m_Root = (RectTransform)transform;

            m_Backdrop = UiFactory.Image("Backdrop", m_Root, new Color(0f, 0f, 0f, 0.45f), RuntimeSprites.Square);
            UiFactory.Stretch(m_Backdrop.rectTransform);

            m_Title = UiFactory.Text("Title", m_Root, 60f, Color.white, TextAlignmentOptions.Center, true);
            UiFactory.Place(m_Title.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(Side, -112f), new Vector2(-Side, -30f));
            m_Summary = UiFactory.Text("Summary", m_Root, 26f, Color.white, TextAlignmentOptions.Center);
            UiFactory.Place(m_Summary.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(Side, -152f), new Vector2(-Side, -112f));
            m_SummaryTrack = UiFactory.Image("Track", m_Root, Color.white, RuntimeSprites.Rounded, true);
            var track = m_SummaryTrack.rectTransform;
            track.anchorMin = track.anchorMax = new Vector2(0.5f, 1f);
            track.pivot = new Vector2(0.5f, 1f);
            track.sizeDelta = new Vector2(640f, 14f);
            track.anchoredPosition = new Vector2(0f, -164f);
            m_SummaryTrack.pixelsPerUnitMultiplier = 3f;
            m_SummaryBar = UiFactory.Image("Bar", track, Color.white, RuntimeSprites.Rounded, true);
            m_SummaryBar.pixelsPerUnitMultiplier = 3f;
            var bar = m_SummaryBar.rectTransform;
            bar.anchorMin = Vector2.zero;
            bar.anchorMax = new Vector2(0f, 1f);
            bar.pivot = new Vector2(0f, 0.5f);
            bar.offsetMin = bar.offsetMax = Vector2.zero;

            m_Column = UiFactory.Rect("Sections", m_Root);
            m_Column.anchorMin = m_Column.anchorMax = new Vector2(0f, 1f);
            m_Column.pivot = new Vector2(0f, 1f);
            m_Column.anchoredPosition = new Vector2(Side, -Top);
            m_Column.sizeDelta = new Vector2(ColumnWidth, 0f);

            // The list: a scroll view right of the sections.
            var scrollRect = UiFactory.Rect("List", m_Root);
            UiFactory.Place(scrollRect, Vector2.zero, Vector2.one, new Vector2(Side + ColumnWidth + ColumnGap, Bottom), new Vector2(-Side, -Top));
            m_Scroll = scrollRect.gameObject.AddComponent<ScrollRect>();
            m_Scroll.horizontal = false;
            m_Scroll.movementType = ScrollRect.MovementType.Clamped;
            m_Scroll.scrollSensitivity = 40f;
            m_Viewport = UiFactory.Rect("Viewport", scrollRect);
            UiFactory.Stretch(m_Viewport);
            m_Viewport.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 24);
            // Something to scroll with the wheel over the gaps between cards.
            var hit = m_Viewport.gameObject.AddComponent<HitArea>();
            hit.raycastTarget = true;
            m_Content = UiFactory.Rect("Content", m_Viewport);
            m_Content.anchorMin = new Vector2(0f, 1f);
            m_Content.anchorMax = new Vector2(1f, 1f);
            m_Content.pivot = new Vector2(0.5f, 1f);
            m_Content.offsetMin = m_Content.offsetMax = Vector2.zero;
            m_Scroll.viewport = m_Viewport;
            m_Scroll.content = m_Content;

            m_Back = PopUpButton.Create(m_Root, "Back", Loc.Get("common.back"), 220f, 64f, GoBack, 24f, false);
            var back = m_Back.Rect;
            back.anchorMin = back.anchorMax = Vector2.zero;
            back.pivot = Vector2.zero;
            back.anchoredPosition = new Vector2(Side, Bottom);
        }

        void GoBack()
        {
            if (m_Menu != null) m_Menu.ShowMain();
        }

        PopUpButton Tab(int index)
        {
            while (m_Tabs.Count <= index)
            {
                int i = m_Tabs.Count;
                var tab = PopUpButton.Create(m_Column, "Section" + i, string.Empty, ColumnWidth, TabHeight, () => SelectSection(i), 22f, false);
                var rect = tab.Rect;
                rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
                rect.pivot = new Vector2(0f, 1f);
                rect.anchoredPosition = new Vector2(0f, -i * (TabHeight + TabGap));
                tab.Label.alignment = TextAlignmentOptions.Left;
                tab.Label.rectTransform.offsetMin = new Vector2(20f, 6f);
                tab.Label.rectTransform.offsetMax = new Vector2(-16f, -6f);
                if (i == 0) PadDefaultFocus.Mark(tab.Button, 1);
                m_Tabs.Add(tab);
            }
            return m_Tabs[index];
        }

        void SelectSection(int tabIndex)
        {
            if (tabIndex < 0 || tabIndex >= m_TabSections.Count) return;
            m_Section = m_TabSections[tabIndex];
            m_Scroll.verticalNormalizedPosition = 1f;
            Refresh();
        }

        Card MakeCard(int index)
        {
            var card = new Card();
            card.Root = UiFactory.Rect("Achievement" + index, m_Content);
            card.Root.anchorMin = card.Root.anchorMax = new Vector2(0f, 1f);
            card.Root.pivot = new Vector2(0f, 1f);
            card.Fill = UiFactory.Image("Fill", card.Root, Color.white, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(card.Fill.rectTransform);
            card.Fill.raycastTarget = true;
            card.Edge = UiFactory.Image("Edge", card.Root, Color.white, RuntimeSprites.RoundedFrame, true);
            card.Edge.pixelsPerUnitMultiplier = 1.8f;
            UiFactory.Stretch(card.Edge.rectTransform);
            var holder = UiFactory.Rect("IconHolder", card.Root);
            holder.anchorMin = holder.anchorMax = new Vector2(0f, 0.5f);
            holder.pivot = new Vector2(0f, 0.5f);
            card.Plate = UiFactory.Image("Plate", holder, Color.white, RuntimeSprites.Circle);
            UiFactory.Stretch(card.Plate.rectTransform);
            card.Icon = UiFactory.Image("Icon", holder, Color.white);
            UiFactory.Stretch(card.Icon.rectTransform, 8f);
            card.Name = UiFactory.Text("Name", card.Root, 25f, Color.white, TextAlignmentOptions.TopLeft);
            card.Name.fontStyle = FontStyles.Bold;
            card.Name.fontSizeMin = 16f;
            card.Description = UiFactory.Text("Description", card.Root, 19f, Color.white, TextAlignmentOptions.TopLeft);
            card.Description.fontSizeMin = 13f;
            card.Corner = UiFactory.Text("Progress", card.Root, 17f, Color.white, TextAlignmentOptions.BottomRight);
            card.Corner.fontSizeMin = 12f;
            card.Track = UiFactory.Image("Track", card.Root, Color.white, RuntimeSprites.Rounded, true);
            card.Track.pixelsPerUnitMultiplier = 4f;
            card.Bar = UiFactory.Image("Bar", card.Track.rectTransform, Color.white, RuntimeSprites.Rounded, true);
            card.Bar.pixelsPerUnitMultiplier = 4f;
            var bar = card.Bar.rectTransform;
            bar.anchorMin = Vector2.zero;
            bar.anchorMax = new Vector2(0f, 1f);
            bar.pivot = new Vector2(0f, 0.5f);
            bar.offsetMin = bar.offsetMax = Vector2.zero;
            // A selectable card, so the gamepad selector can walk the list (and scroll it).
            var button = card.Root.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = card.Fill;
            var navigation = button.navigation;
            navigation.mode = Navigation.Mode.None;
            button.navigation = navigation;
            return card;
        }

        Header MakeHeader(int index)
        {
            var header = new Header();
            header.Root = UiFactory.Rect("Section" + index, m_Content);
            header.Root.anchorMin = new Vector2(0f, 1f);
            header.Root.anchorMax = new Vector2(1f, 1f);
            header.Root.pivot = new Vector2(0.5f, 1f);
            header.Label = UiFactory.Text("Label", header.Root, 28f, Color.white, TextAlignmentOptions.BottomLeft, true);
            UiFactory.Place(header.Label.rectTransform, Vector2.zero, Vector2.one, new Vector2(4f, 10f), new Vector2(0f, 0f));
            header.Line = UiFactory.Image("Line", header.Root, Color.white, RuntimeSprites.Square);
            UiFactory.Place(header.Line.rectTransform, Vector2.zero, new Vector2(1f, 0f), new Vector2(0f, 2f), new Vector2(0f, 4f));
            return header;
        }

        // ================================================================== painting

        void Refresh()
        {
            var look = AchievementLook.OrDefault;
            var all = Achievements.All;
            m_Backdrop.color = look.screenBackdrop;
            m_Backdrop.gameObject.SetActive(look.screenBackdrop.a > 0.001f);

            int unlocked = 0, total = 0;
            foreach (var definition in all)
            {
                if (definition == null) continue;
                total++;
                if (Achievements.IsUnlocked(definition.id)) unlocked++;
            }
            m_Title.text = Loc.Get("achievements.title");
            m_Title.color = look.Title;
            int percent = total > 0 ? Mathf.RoundToInt(unlocked * 100f / total) : 0;
            m_Summary.text = Loc.Get("achievements.summary", ("count", unlocked), ("total", total), ("percent", percent));
            m_Summary.color = look.Text;
            m_SummaryTrack.color = look.progressTrack;
            m_SummaryBar.color = look.accent;
            m_SummaryBar.rectTransform.anchorMax = new Vector2(total > 0 ? unlocked / (float)total : 0f, 1f);

            // Sections: All, then every section that has achievements.
            m_TabSections.Clear();
            m_TabSections.Add(AllSections);
            foreach (AchievementCategory category in System.Enum.GetValues(typeof(AchievementCategory)))
                if (CountIn((int)category, out _) > 0) m_TabSections.Add((int)category);
            if (m_Section != AllSections && !m_TabSections.Contains(m_Section)) m_Section = AllSections;
            for (int i = 0; i < m_TabSections.Count; i++)
            {
                var tab = Tab(i);
                tab.gameObject.SetActive(true);
                int section = m_TabSections[i];
                int count = CountIn(section, out int done);
                string name = section == AllSections ? Loc.Get("achievements.all") : SectionName(section);
                tab.SetCaption($"{name}  <alpha=#99><size=85%>{done}/{count}</size>");
                look.ButtonColours(section == m_Section, out var fill, out var border, out var text);
                tab.Paint(look.buttons, fill, border, text);
            }
            for (int i = m_TabSections.Count; i < m_Tabs.Count; i++) m_Tabs[i].gameObject.SetActive(false);

            look.ButtonColours(false, out var backFill, out var backBorder, out var backText);
            m_Back.SetCaption(Loc.Get("common.back"));
            m_Back.Paint(look.buttons, backFill, backBorder, backText);

            // Cards (and section headers when showing them all).
            int cardCount = 0, headerCount = 0;
            for (int s = 0; s < m_TabSections.Count; s++)
            {
                int section = m_TabSections[s];
                if (section == AllSections) continue;
                if (m_Section != AllSections && m_Section != section) continue;
                if (m_Section == AllSections)
                {
                    if (m_Headers.Count <= headerCount) m_Headers.Add(MakeHeader(headerCount));
                    var header = m_Headers[headerCount++];
                    int count = CountIn(section, out int done);
                    header.Label.text = $"{SectionName(section)}  <alpha=#88><size=75%>{done}/{count}</size>";
                    header.Label.color = look.Title;
                    header.Line.color = new Color(look.Title.r, look.Title.g, look.Title.b, 0.18f);
                    header.Root.gameObject.SetActive(true);
                }
                foreach (var definition in all)
                {
                    if (definition == null || (int)definition.category != section) continue;
                    if (m_Cards.Count <= cardCount) m_Cards.Add(MakeCard(cardCount));
                    var card = m_Cards[cardCount++];
                    card.Definition = definition;
                    card.Root.gameObject.SetActive(true);
                    PaintCard(card, look);
                }
            }
            // Achievements whose section no longer exists in the enum (shouldn't happen) are skipped.
            for (int i = cardCount; i < m_Cards.Count; i++) m_Cards[i].Root.gameObject.SetActive(false);
            for (int i = headerCount; i < m_Headers.Count; i++) m_Headers[i].Root.gameObject.SetActive(false);
            Layout();
        }

        int CountIn(int section, out int done)
        {
            int count = 0;
            done = 0;
            foreach (var definition in Achievements.All)
            {
                if (definition == null || (section != AllSections && (int)definition.category != section)) continue;
                count++;
                if (Achievements.IsUnlocked(definition.id)) done++;
            }
            return count;
        }

        static string SectionName(int section)
        {
            string key = "achievements.section." + (AchievementCategory)section;
            return Loc.Has(key) ? Loc.Get(key) : ((AchievementCategory)section).ToString();
        }

        void PaintCard(Card card, AchievementLook look)
        {
            var definition = card.Definition;
            bool unlocked = Achievements.IsUnlocked(definition.id);
            bool secret = definition.hidden && !unlocked;
            card.Fill.color = unlocked ? look.Fill : look.LockedFill;
            card.Edge.color = unlocked ? look.accent : new Color(look.Border.r, look.Border.g, look.Border.b, look.Border.a * 0.45f);
            AchievementVisuals.PaintIcon(card.Plate, card.Icon, definition, unlocked, look);

            card.Name.text = secret ? Loc.Get("achievements.secret_name") : Achievements.Name(definition);
            card.Name.color = unlocked ? look.Title : Color.Lerp(look.Title, look.LockedFill, 0.25f);
            card.Description.text = Achievements.Description(definition);
            card.Description.color = look.Text;

            string progress = !unlocked && !secret && look.showProgress ? AchievementVisuals.ProgressText(definition) : string.Empty;
            bool showBar = progress.Length > 0;
            card.Track.gameObject.SetActive(showBar);
            if (showBar)
            {
                card.Track.color = look.progressTrack;
                card.Bar.color = look.accent;
                card.Bar.rectTransform.anchorMax = new Vector2(Achievements.Progress(definition), 1f);
            }
            card.Corner.text = unlocked ? (look.showDate ? AchievementVisuals.DateText(definition.id) : string.Empty) : progress;
            card.Corner.color = unlocked ? look.accent : look.Text;
        }

        // ================================================================== layout

        void Layout()
        {
            var look = AchievementLook.OrDefault;
            float width = m_Viewport.rect.width;
            m_LaidOutWidth = width;
            if (!(width > 1f)) return;
            int columns = Mathf.Max(1, Mathf.FloorToInt((width + CardGap) / (look.cardWidth + CardGap)));
            float cardWidth = (width - (columns - 1) * CardGap) / columns;
            float cardHeight = look.cardHeight;
            float icon = Mathf.Min(look.cardIconSize, cardHeight - 24f);

            float y = 0f;
            int column = 0;
            int cardIndex = 0, headerIndex = 0;
            // Walk the content in the order Refresh filled it: a header starts a new block of cards.
            for (int s = 0; s < m_TabSections.Count; s++)
            {
                int section = m_TabSections[s];
                if (section == AllSections) continue;
                if (m_Section != AllSections && m_Section != section) continue;
                if (m_Section == AllSections && headerIndex < m_Headers.Count)
                {
                    var header = m_Headers[headerIndex++];
                    header.Root.anchoredPosition = new Vector2(0f, -y);
                    header.Root.sizeDelta = new Vector2(0f, HeaderHeight);
                    y += HeaderHeight + 14f;
                }
                while (cardIndex < m_Cards.Count && m_Cards[cardIndex].Root.gameObject.activeSelf && (int)m_Cards[cardIndex].Definition.category == section)
                {
                    var card = m_Cards[cardIndex++];
                    card.Root.anchoredPosition = new Vector2(column * (cardWidth + CardGap), -y);
                    card.Root.sizeDelta = new Vector2(cardWidth, cardHeight);
                    PlaceCardParts(card, icon, cardWidth, cardHeight);
                    column++;
                    if (column >= columns)
                    {
                        column = 0;
                        y += cardHeight + CardGap;
                    }
                }
                // A part row ends the section; the next section starts on a new row.
                if (column > 0)
                {
                    column = 0;
                    y += cardHeight + CardGap;
                }
                if (m_Section == AllSections) y += 12f;
            }
            m_Content.sizeDelta = new Vector2(0f, y + 12f);
        }

        static void PlaceCardParts(Card card, float icon, float width, float height)
        {
            const float pad = 16f;
            var holder = (RectTransform)card.Icon.transform.parent;
            holder.sizeDelta = new Vector2(icon, icon);
            holder.anchoredPosition = new Vector2(pad + 2f, 0f);
            float left = pad + 2f + icon + 18f;
            UiFactory.Place(card.Name.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(left, -48f), new Vector2(-pad, -12f));
            UiFactory.Place(card.Description.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(left, 34f), new Vector2(-pad, -48f));
            UiFactory.Place(card.Corner.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(left, 8f), new Vector2(-pad, 32f));
            var track = card.Track.rectTransform;
            track.anchorMin = new Vector2(0f, 0f);
            track.anchorMax = new Vector2(1f, 0f);
            track.pivot = new Vector2(0f, 0f);
            // The bar runs along the bottom, left of the count.
            track.offsetMin = new Vector2(left, 15f);
            track.offsetMax = new Vector2(-pad - 96f, 25f);
        }
    }
}
