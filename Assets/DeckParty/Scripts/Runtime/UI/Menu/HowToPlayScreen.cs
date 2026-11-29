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

        /// <summary>Width of the tab row with three tabs.</summary>
        public const float TabsWidth = 960f;

        enum Tab { Rules, Viewers, Communities }

        MainMenuController m_Menu;
        readonly List<GuestRowView> m_Rows = new List<GuestRowView>();
        TMP_Text m_GuestsTabLabel;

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
            Loc.Changed += () =>
            {
                if (IsVisible) Refresh();
            };
        }

        protected override void OnShow()
        {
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
