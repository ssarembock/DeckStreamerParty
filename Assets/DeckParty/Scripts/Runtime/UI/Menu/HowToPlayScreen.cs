using System.Collections.Generic;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// How to Play (main menu): three tabs. Rules (the full rules text), Viewers (every roster card) and, since 2026-11-29,
    /// Communities (how they score, then each community's rule and the viewers in it). Scenes built before the Communities
    /// tab get it at start: a copy of the Viewers tab button and of the Rules panel.
    /// </summary>
    public sealed class HowToPlayScreen : UIScreen
    {
        [SerializeField] internal Button rulesTab;
        [SerializeField] internal Button guestsTab;
        [SerializeField] internal Image rulesTabImage;
        [SerializeField] internal Image guestsTabImage;
        [SerializeField] internal GameObject rulesPanel;
        [SerializeField] internal GameObject guestsPanel;
        [SerializeField] internal TMP_Text rulesText;
        [SerializeField] internal RectTransform guestList;
        [SerializeField] internal GuestRowView guestRowPrefab;
        [SerializeField] internal Button backButton;

        [Header("Communities tab (2026-11-29)")]
        [SerializeField] internal Button communitiesTab;
        [SerializeField] internal Image communitiesTabImage;
        [SerializeField] internal GameObject communitiesPanel;
        [SerializeField] internal TMP_Text communitiesText;

        [Tooltip("Play the Tutorial (2026-12-05): starts the Puzzles map's interactive tutorial. Scenes built before get a copy " +
                 "of Back, bottom right.")]
        [SerializeField] internal Button tutorialButton;

        [Tooltip("The shop's filter above the Viewers list (2026-12-06; look: UI Skin > How to Play viewer filter). Scenes built " +
                 "before get one at start.")]
        [SerializeField] internal ShopFilterView filter;

        /// <summary>Width of the tab row with three tabs.</summary>
        public const float TabsWidth = 960f;
        /// <summary>Width of the Play the Tutorial button.</summary>
        public const float TutorialButtonWidth = 340f;

        enum Tab { Rules, Viewers, Communities }

        MainMenuController m_Menu;
        readonly List<GuestRowView> m_Rows = new List<GuestRowView>();
        TMP_Text m_GuestsTabLabel;
        /// <summary>Every viewer in the list, for the filter's counts.</summary>
        readonly List<GuestType> m_RosterTypes = new List<GuestType>();
        /// <summary>The Viewers list's scroll view (it starts under the filter's band).</summary>
        RectTransform m_GuestScroll;
        SiteAreaTag m_FilterArea;
        /// <summary>The price sorter, top right of the Viewers tab (2026-12-08).</summary>
        ViewerSortButton m_Sort;

        public void Init(MainMenuController menu) => m_Menu = menu;

        void Awake()
        {
            EnsureCommunitiesTab();
            // The Viewers tab names how many cards the roster has (it used to be a fixed number in the strings).
            m_GuestsTabLabel = guestsTab != null ? guestsTab.GetComponentInChildren<TMP_Text>(true) : null;
            if (m_GuestsTabLabel != null && m_GuestsTabLabel.TryGetComponent<LocalizedLabel>(out var fixedLabel)) Destroy(fixedLabel);

            rulesTab.onClick.AddListener(() => ShowTab(Tab.Rules));
            guestsTab.onClick.AddListener(() => ShowTab(Tab.Viewers));
            if (communitiesTab != null) communitiesTab.onClick.AddListener(() => ShowTab(Tab.Communities));
            backButton.onClick.AddListener(() => m_Menu.ShowMain());
            EnsureTutorialButton();
            if (tutorialButton != null) tutorialButton.onClick.AddListener(PlayTutorial);
            EnsureFilter();
            Loc.Changed += () =>
            {
                if (IsVisible) Refresh();
            };
        }

        protected override void OnHide() => UISkin.SkinChanged -= OnSkinChanged;

        protected override void OnUnloaded() => UISkin.SkinChanged -= OnSkinChanged;

        void OnSkinChanged()
        {
            if (this == null || !IsVisible) return;
            ApplyFilterLook();
            ApplyFilter();
        }

        // ------------------------------------------------------------------ the Viewers filter (2026-12-06)

        /// <summary>
        /// The shop's filter at the top of the Viewers tab: scenes built before 2026-12-06 get the band here (the list moves
        /// down under it). Its texts name the whole game ("12 in the game") rather than a shop.
        /// </summary>
        void EnsureFilter()
        {
            if (guestsPanel == null) return;
            var scroll = guestsPanel.GetComponentInChildren<ScrollRect>(true);
            m_GuestScroll = scroll != null ? (RectTransform)scroll.transform : null;
            if (filter == null)
            {
                var band = new GameObject("Filter", typeof(RectTransform));
                // Built inactive so the sizes below are in place before the filter builds itself.
                band.SetActive(false);
                var rect = (RectTransform)band.transform;
                rect.SetParent(guestsPanel.transform, false);
                rect.anchorMin = new Vector2(0f, 1f);
                rect.anchorMax = new Vector2(1f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
                rect.anchoredPosition = Vector2.zero;
                rect.sizeDelta = new Vector2(0f, ViewerFilterLook.BandHeight);
                band.AddComponent<SiteAreaTag>();
                filter = band.AddComponent<ShopFilterView>();
                var look = ViewerFilterLook.OrDefault;
                filter.ApplySizes(look.height, look.buttonWidth, look.optionSize);
                band.SetActive(true);
            }
            m_FilterArea = filter.GetComponent<SiteAreaTag>();
            if (m_FilterArea == null) m_FilterArea = filter.gameObject.AddComponent<SiteAreaTag>();
            filter.TitleKey = "howto.filter_title";
            filter.CountKey = "howto.filter_count";
            filter.AllTipKey = "howto.filter_all_tip";
            filter.Changed += _ => ApplyFilter();

            // The price sorter (2026-12-08): top right, level with the filter, built at runtime in every scene.
            if (m_Sort == null)
            {
                m_Sort = ViewerSortButton.Create((RectTransform)guestsPanel.transform, SortSize(ViewerFilterLook.OrDefault), ViewerFilterLook.BandHeight);
                m_Sort.Changed += _ => ApplySort();
            }
        }

        /// <summary>The sorter is as tall as the filter's button (the filter's own rule: tall enough for a filter and its count).</summary>
        static float SortSize(ViewerFilterLook look) => Mathf.Min(Mathf.Max(look.height, look.optionSize + 18f), ViewerFilterLook.BandHeight);

        /// <summary>
        /// The list in the sorter's order: price high to low or low to high (same price: the game's own order), or the game's
        /// own order. Rows keep their filter visibility.
        /// </summary>
        void ApplySort()
        {
            if (guestList == null || m_Rows.Count == 0) return;
            var order = m_Sort != null ? m_Sort.Current : ViewerSortButton.Order.Default;
            var rows = new List<GuestRowView>(m_Rows);
            if (order != ViewerSortButton.Order.Default)
            {
                int sign = order == ViewerSortButton.Order.PriceHighToLow ? -1 : 1;
                rows.Sort((a, b) =>
                {
                    int byPrice = sign * GuestCatalog.Get(a.Type).Cost.CompareTo(GuestCatalog.Get(b.Type).Cost);
                    return byPrice != 0 ? byPrice : m_Rows.IndexOf(a).CompareTo(m_Rows.IndexOf(b));
                });
            }
            // After whatever else the list holds (a hidden row template, say), in the new order.
            int first = int.MaxValue;
            foreach (var row in m_Rows)
                if (row != null) first = Mathf.Min(first, row.transform.GetSiblingIndex());
            if (first == int.MaxValue) return;
            for (int i = 0; i < rows.Count; i++)
                if (rows[i] != null) rows[i].transform.SetSiblingIndex(first + i);
        }

        /// <summary>UI Skin > How to Play viewer filter: shown or not, its Site Colours panel, its sizes, and the list under it.</summary>
        void ApplyFilterLook()
        {
            if (filter == null) return;
            var look = ViewerFilterLook.OrDefault;
            if (filter.gameObject.activeSelf != look.show) filter.gameObject.SetActive(look.show);
            if (m_FilterArea != null && m_FilterArea.Area != look.coloursFrom)
            {
                m_FilterArea.Area = look.coloursFrom;
                filter.Repaint();
            }
            filter.ApplySizes(look.height, look.buttonWidth, look.optionSize);
            if (m_Sort != null)
            {
                // The sorter takes the filter's panel colours and height (it stays when the filter is switched off).
                var sortArea = m_Sort.GetComponent<SiteAreaTag>();
                if (sortArea != null && sortArea.Area != look.coloursFrom)
                {
                    sortArea.Area = look.coloursFrom;
                    m_Sort.Paint();
                }
                m_Sort.Fit(SortSize(look), ViewerFilterLook.BandHeight);
                m_Sort.transform.SetAsLastSibling();
            }
            if (m_GuestScroll != null)
            {
                // The band stays for the sorter even without the filter.
                float top = look.show || m_Sort != null ? ViewerFilterLook.BandHeight + look.gap : 0f;
                m_GuestScroll.offsetMax = new Vector2(m_GuestScroll.offsetMax.x, -top);
            }
        }

        /// <summary>Shows the viewers the filter keeps (all of them with the filter hidden).</summary>
        void ApplyFilter()
        {
            bool filtering = filter != null && filter.gameObject.activeSelf;
            foreach (var row in m_Rows)
                if (row != null) row.gameObject.SetActive(!filtering || filter.Matches(row.Type));
        }

        /// <summary>
        /// The interactive tutorial (the Puzzles map's first level; finishing it opens the next level there too). Since
        /// 2026-12-06 quitting or finishing it comes back here, not to the Puzzles map.
        /// </summary>
        static void PlayTutorial()
        {
            if (ModalDialog.IsOpen) return;
            var launch = PuzzleMapScreen.TutorialLaunch();
            launch.FromHowToPlay = true;
            SceneFlow.StartSinglePlayer(launch);
        }

        /// <summary>Scenes built before 2026-12-05: Play the Tutorial is a copy of Back, bottom right.</summary>
        void EnsureTutorialButton()
        {
            if (tutorialButton != null || backButton == null) return;
            var copy = Instantiate(backButton.gameObject, backButton.transform.parent, false);
            copy.name = "PlayTutorial";
            foreach (var label in copy.GetComponentsInChildren<LocalizedLabel>(true)) DestroyImmediate(label);
            foreach (var shortcut in copy.GetComponentsInChildren<PadShortcut>(true)) DestroyImmediate(shortcut);
            tutorialButton = copy.GetComponent<Button>();
            tutorialButton.onClick = new Button.ButtonClickedEvent();
            var rect = (RectTransform)copy.transform;
            var back = (RectTransform)backButton.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0f);
            rect.sizeDelta = new Vector2(TutorialButtonWidth, back.sizeDelta.y);
            rect.anchoredPosition = new Vector2(-back.anchoredPosition.x, back.anchoredPosition.y);
            var text = copy.GetComponentInChildren<TMP_Text>(true);
            if (text != null)
            {
                text.enableAutoSizing = true;
                text.fontSizeMin = 16f;
                text.fontSizeMax = 28f;
                text.gameObject.AddComponent<LocalizedLabel>().SetKey("howto.play_tutorial");
            }
        }

        protected override void OnShow()
        {
            UISkin.SkinChanged -= OnSkinChanged;
            UISkin.SkinChanged += OnSkinChanged;
            ApplyFilterLook();
            Refresh();
            ShowTab(Tab.Rules);
        }

        /// <summary>Every tab's text in the current language (the tab on show stays).</summary>
        void Refresh()
        {
            rulesText.text = RulesText.Full;
            if (communitiesText != null) communitiesText.text = RulesText.Communities;
            if (m_GuestsTabLabel != null) m_GuestsTabLabel.text = Loc.Get("howto.viewers_tab", "count", GuestCatalog.Roster.Count);
            if (m_Rows.Count == 0)
            {
                // The current roster only (put-aside viewers and the Bot token aren't in this build's guide).
                foreach (var info in GuestCatalog.Roster)
                {
                    var row = Instantiate(guestRowPrefab, guestList);
                    row.gameObject.SetActive(true);
                    row.Bind(info.Type, false);
                    m_Rows.Add(row);
                }
            }
            else
            {
                foreach (var row in m_Rows) row.Bind(row.Type, false);
            }
            // The filter counts every viewer in the list.
            m_RosterTypes.Clear();
            foreach (var row in m_Rows)
                if (row != null) m_RosterTypes.Add(row.Type);
            if (filter != null) filter.Refresh(m_RosterTypes);
            ApplyFilter();
            ApplySort();
        }

        void ShowTab(Tab tab)
        {
            rulesPanel.SetActive(tab == Tab.Rules);
            guestsPanel.SetActive(tab == Tab.Viewers);
            if (communitiesPanel != null) communitiesPanel.SetActive(tab == Tab.Communities);
            Paint(rulesTabImage, tab == Tab.Rules);
            Paint(guestsTabImage, tab == Tab.Viewers);
            Paint(communitiesTabImage, tab == Tab.Communities);
        }

        static void Paint(Image tab, bool on)
        {
            if (tab != null) tab.color = on ? UIPalette.Pink : UIPalette.PanelAlt;
        }

        /// <summary>Scenes built before 2026-11-29: the Communities tab is a copy of the Viewers tab, its page a copy of the Rules page.</summary>
        void EnsureCommunitiesTab()
        {
            if (communitiesTab != null || guestsTab == null || rulesPanel == null || rulesText == null) return;

            var tabRow = guestsTab.transform.parent as RectTransform;
            var tab = Instantiate(guestsTab.gameObject, guestsTab.transform.parent);
            tab.name = "CommunitiesTab";
            communitiesTab = tab.GetComponent<Button>();
            communitiesTab.onClick = new Button.ButtonClickedEvent();
            communitiesTabImage = tab.GetComponent<Image>();
            var label = tab.GetComponentInChildren<TMP_Text>(true);
            if (label != null)
            {
                if (label.TryGetComponent<LocalizedLabel>(out var localized)) localized.SetKey("howto.communities_tab");
                else label.text = Loc.Get("howto.communities_tab");
            }
            // Room for three tabs.
            if (tabRow != null && tabRow.sizeDelta.x < TabsWidth) tabRow.sizeDelta = new Vector2(TabsWidth, tabRow.sizeDelta.y);

            var page = Instantiate(rulesPanel, rulesPanel.transform.parent);
            page.name = "Communities";
            communitiesPanel = page;
            // The copy's text sits at the same place in the hierarchy as the rules text.
            communitiesText = FindCopy(rulesPanel.transform, rulesText.transform, page.transform) as TMP_Text;
            if (communitiesText == null) communitiesText = page.GetComponentInChildren<TMP_Text>(true);
            page.SetActive(false);
        }

        /// <summary>The object in <paramref name="copyRoot"/> at the same path as <paramref name="original"/> under <paramref name="originalRoot"/>.</summary>
        static Component FindCopy(Transform originalRoot, Transform original, Transform copyRoot)
        {
            var path = new List<int>();
            for (var t = original; t != null && t != originalRoot; t = t.parent) path.Add(t.GetSiblingIndex());
            var copy = copyRoot;
            for (int i = path.Count - 1; i >= 0 && copy != null; i--) copy = path[i] < copy.childCount ? copy.GetChild(path[i]) : null;
            return copy != null ? copy.GetComponent<TMP_Text>() : null;
        }
    }
}
