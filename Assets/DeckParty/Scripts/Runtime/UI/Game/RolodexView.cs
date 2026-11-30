using System;
using System.Collections.Generic;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// The Audience: every viewer you own, with permanent upgrades and tonight's availability. Since 2026-11-27 they show as the
    /// shop's cards (yours from UI Skin > Shop, or the built-in one) with no price or pile, tilting in 3D under the pointer
    /// (<see cref="OwnedCards"/>); viewers not available this stream are greyed out.
    /// </summary>
    public sealed class RolodexView : MonoBehaviour
    {
        [SerializeField] internal GameObject root;
        [SerializeField] internal TMP_Text titleLabel;
        [SerializeField] internal TMP_Text summaryLabel;
        [SerializeField] internal RectTransform grid;
        [SerializeField] internal GuestCardView cardPrefab;
        [SerializeField] internal Button closeButton;
        [Tooltip("Optional: the communities in this Audience (how many different viewers each has and what that can score).")]
        [SerializeField] internal TMP_Text communitiesLabel;
        [Tooltip("The Communities column's title, with the community icon on its left (UI Skin slot Community Beats icon, like the " +
                 "stream's Community Beats title). Optional: scenes built before 2026-11-29 get the icon at runtime.")]
        [SerializeField] internal TMP_Text communitiesTitle;
        [SerializeField] internal Image communitiesIcon;

        const float CardScale = 0.62f;
        /// <summary>The owned cards' width (their height follows the shop card's proportions).</summary>
        const float OwnedCardWidth = 168f;

        readonly List<GuestCardView> m_Cards = new List<GuestCardView>();
        readonly List<CollectionCard> m_Owned = new List<CollectionCard>();
        readonly List<CollectionCard> m_Owned2 = new List<CollectionCard>();

        public bool IsOpen => root.activeSelf;

        void Awake()
        {
            closeButton.onClick.AddListener(Close);
            EnsureCommunitiesIcon();
            root.SetActive(false);
        }

        /// <param name="owner">Whose Audience this is when watching another player; null for your own.</param>
        public void Toggle(PlayerState s, string owner = null)
        {
            if (IsOpen) Close();
            else Open(s, owner);
        }

        public void Open(PlayerState s, string owner = null)
        {
            bool wasOpen = IsOpen;
            Refresh(s, owner);
            root.SetActive(true);
            root.transform.SetAsLastSibling();
            if (!wasOpen) UITween.PopIn(this, root.transform, 0.2f, 0f, 0.9f);
        }

        public void Refresh(PlayerState s, string owner = null)
        {
            var guests = new List<GuestInstance>(s.Rolodex);
            guests.Sort((a, b) =>
            {
                if (a.BaseInfo.IsDiamond != b.BaseInfo.IsDiamond) return a.BaseInfo.IsDiamond ? -1 : 1;
                if (a.Temporary != b.Temporary) return a.Temporary ? 1 : -1;
                int c = string.CompareOrdinal(a.BaseInfo.Name, b.BaseInfo.Name);
                return c != 0 ? c : a.Id.CompareTo(b.Id);
            });

            bool party = s.Phase == GamePhase.Party;
            // Teams (2026-11-18): each player's own viewer cards in their own column, their name on top.
            bool split = s.IsTeam && SetTeamLayout(true);
            if (!s.IsTeam) SetTeamLayout(false);
            if (split)
            {
                var left = guests.FindAll(g => g.Owner == 0);
                var right = guests.FindAll(g => g.Owner != 0);
                FillGrid(grid, m_Cards, m_Owned, left, s, party);
                FillGrid(m_Grid2, m_Cards2, m_Owned2, right, s, party);
                for (int member = 0; member < 2; member++)
                {
                    string name = MemberName != null ? MemberName(member) : null;
                    if (string.IsNullOrEmpty(name)) name = Loc.Get("couch.player", "number", member + 1);
                    string owned = $"<size=75%><color=#53535F>{Loc.Get("audience.count", "count", s.PermanentCountOf(member))}</color></size>";
                    m_Heads[member].text = LightText.AdaptOn(m_Heads[member].transform, $"<b>{name}</b>  {owned}");
                }
            }
            else FillGrid(grid, m_Cards, m_Owned, guests, s, party);

            // The header (2026-11-29): just "Your Audience" and, under it, how many viewers. The cards show the rest (greyed out
            // = can't join this stream; hover a card for its details).
            titleLabel.text = owner == null ? Loc.Get("audience.title_you") : Loc.Get("audience.title_other", "player", owner);
            summaryLabel.text = $"<color=#53535F>{Loc.Get("audience.count", "count", s.PermanentCount)}</color>";
            RenderCommunities(s);
        }

        // ------------------------------------------------------------------ the communities column (2026-11-29)

        /// <summary>Size of a community's icon in the column; its count sits on the icon's bottom-right corner.</summary>
        const float CommunityIconSize = 52f;
        const float CommunityRowHeight = 64f;

        sealed class CommunityRow
        {
            public GameObject Root;
            public Image Icon;
            public TMP_Text Count;
            public TMP_Text Name;
            public TooltipTrigger Tooltip;
        }

        readonly List<CommunityRow> m_CommunityRows = new List<CommunityRow>();

        /// <summary>
        /// One row per community someone in the Audience belongs to: its icon (with how many different viewer cards you own
        /// from it on the icon's corner, like the shop filter's counts) and its name. Hover a row for what the community does,
        /// and (during a stream) how far it has got in chat. Built at runtime under the old text, which now only shows "no
        /// communities yet".
        /// </summary>
        void RenderCommunities(PlayerState s)
        {
            if (communitiesLabel == null) return;
            var types = CommunityCounts(s);
            int shown = 0;
            foreach (var community in Communities.All)
            {
                int count = types[(int)community];
                if (count == 0) continue;
                var row = CommunityRowAt(shown++);
                row.Root.SetActive(true);
                row.Icon.sprite = GameIcons.Sprite(community);
                row.Icon.color = Color.white;
                row.Count.text = count.ToString();
                row.Name.text = GuestVisuals.Colored(CommunityVisuals.Name(community), CommunityVisuals.Color(community));
                var forCommunity = community;
                int different = count;
                var state = s;
                row.Tooltip.Provider = () => CommunityVisuals.Tooltip(forCommunity, state) + "\n" +
                    TipText.Faint(Loc.Get("audience.community_types", "count", different));
            }
            for (int i = shown; i < m_CommunityRows.Count; i++) m_CommunityRows[i].Root.SetActive(false);

            // The old text block only says when there's nothing to list.
            communitiesLabel.gameObject.SetActive(shown == 0);
            if (shown == 0) communitiesLabel.text = $"<color=#53535F>{Loc.Get("audience.no_communities")}</color>";
            else communitiesLabel.text = string.Empty;
        }

        /// <summary>How many different (permanent) viewer cards the Audience has in each community.</summary>
        static int[] CommunityCounts(PlayerState s)
        {
            var seen = new HashSet<GuestType>();
            var types = new int[Communities.Count];
            foreach (var g in s.Rolodex)
            {
                if (g.Temporary || !seen.Add(g.Type)) continue;
                var mask = GuestCatalog.CommunitiesOf(g.Type);
                foreach (var community in Communities.All)
                    if (Communities.Has(mask, community)) types[(int)community]++;
            }
            return types;
        }

        /// <summary>Size of the community icon left of the column's title, and the gap to the title.</summary>
        const float TitleIconSize = 40f;
        const float TitleIconGap = 12f;

        /// <summary>
        /// The community icon left of "Communities" (2026-11-29, like the stream's Community Beats title). The builder makes it;
        /// a scene built before gets it here, from the UI Skin's Community Beats icon (none while that slot has no art).
        /// </summary>
        void EnsureCommunitiesIcon()
        {
            if (communitiesIcon != null) return;
            if (communitiesTitle == null && root != null)
                foreach (var text in root.GetComponentsInChildren<TMP_Text>(true))
                    if (text.name == "CommunitiesTitle")
                    {
                        communitiesTitle = text;
                        break;
                    }
            var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
            var art = skin != null ? skin.GetSprite(SkinSlot.IconCommunityBeats) : null;
            if (communitiesTitle == null || art == null) return;

            var title = communitiesTitle.rectTransform;
            communitiesIcon = UiFactory.Image("CommunitiesIcon", title.parent, Color.white, art);
            communitiesIcon.preserveAspect = true;
            communitiesIcon.raycastTarget = false;
            var icon = communitiesIcon.rectTransform;
            icon.SetSiblingIndex(title.GetSiblingIndex());
            icon.anchorMin = icon.anchorMax = title.anchorMin;
            icon.pivot = new Vector2(0f, 0.5f);
            float middle = (title.offsetMin.y + title.offsetMax.y) * 0.5f;
            icon.sizeDelta = new Vector2(TitleIconSize, TitleIconSize);
            icon.anchoredPosition = new Vector2(title.offsetMin.x, middle);
            title.offsetMin = new Vector2(title.offsetMin.x + TitleIconSize + TitleIconGap, title.offsetMin.y);
            var skinned = communitiesIcon.gameObject.AddComponent<SkinnedImage>();
            skinned.tintPlaceholderOnly = true;
            skinned.siteText = true;
            skinned.Slot = SkinSlot.IconCommunityBeats;
        }

        CommunityRow CommunityRowAt(int index)
        {
            while (m_CommunityRows.Count <= index)
            {
                var parent = communitiesLabel.transform.parent;
                var root = UiFactory.Rect("Community" + (m_CommunityRows.Count + 1), parent);
                var element = root.gameObject.AddComponent<LayoutElement>();
                element.minHeight = CommunityRowHeight;
                element.preferredHeight = CommunityRowHeight;
                // A see-through hit area across the row, so hovering anywhere on it shows the community's pop-up.
                var hit = UiFactory.Image("Hit", root, new Color(1f, 1f, 1f, 0f), null);
                UiFactory.Stretch(hit.rectTransform);
                hit.raycastTarget = true;

                var iconHolder = UiFactory.Rect("IconHolder", root);
                iconHolder.anchorMin = iconHolder.anchorMax = new Vector2(0f, 0.5f);
                iconHolder.pivot = new Vector2(0f, 0.5f);
                iconHolder.anchoredPosition = new Vector2(6f, 0f);
                iconHolder.sizeDelta = new Vector2(CommunityIconSize, CommunityIconSize);
                var icon = UiFactory.Image("Icon", iconHolder, Color.white, null);
                icon.preserveAspect = true;
                icon.raycastTarget = false;
                // The icon sits a little high and left, so the count reads in its bottom-right corner (as in the shop filter).
                UiFactory.Place(icon.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, 8f), new Vector2(-8f, 0f));
                var count = UiFactory.Text("Count", iconHolder, 17f, SiteColours.Get(SiteColourRole.Text, root), TextAlignmentOptions.BottomRight, true);
                count.raycastTarget = false;
                UiFactory.Place(count.rectTransform, Vector2.zero, Vector2.one, new Vector2(0f, -2f), new Vector2(4f, 0f));
                count.gameObject.AddComponent<ReadableOnLight>();

                var name = UiFactory.Text("Name", root, 24f, SiteColours.Get(SiteColourRole.Text, root), TextAlignmentOptions.MidlineLeft, true);
                // The header font, in the names' own case (2026-11-29: "Core Fanbase", not "CORE FANBASE").
                name.fontStyle = FontStyles.Bold;
                name.raycastTarget = false;
                name.enableAutoSizing = true;
                name.fontSizeMin = 16f;
                name.fontSizeMax = 24f;
                name.textWrappingMode = TextWrappingModes.NoWrap;
                name.overflowMode = TextOverflowModes.Ellipsis;
                UiFactory.Place(name.rectTransform, Vector2.zero, Vector2.one, new Vector2(6f + CommunityIconSize + 14f, 0f), new Vector2(-6f, 0f));
                // Community colours are pale on purpose; on the white card they're darkened so they stay readable.
                name.gameObject.AddComponent<ReadableOnLight>();

                var tooltip = hit.gameObject.AddComponent<TooltipTrigger>();
                m_CommunityRows.Add(new CommunityRow { Root = root.gameObject, Icon = icon, Count = count, Name = name, Tooltip = tooltip });
            }
            return m_CommunityRows[index];
        }

        public void Close() => root.SetActive(false);

        static void FillGrid(RectTransform target, List<GuestCardView> cards, List<CollectionCard> owned, List<GuestInstance> guests, PlayerState s, bool party)
        {
            if (OwnedCards.Available)
            {
                foreach (var old in cards) if (old != null) old.gameObject.SetActive(false);
                FillOwned(target, owned, guests, s, party);
                return;
            }
            GuestCardView.FitGrid(target, CardScale);
            for (int i = 0; i < guests.Count; i++)
            {
                if (i >= cards.Count) cards.Add(Instantiate(s_CardPrefab, target));
                var card = cards[i];
                var g = guests[i];
                card.gameObject.SetActive(true);
                card.ShowGuest(g, s, party && s.House.Contains(g.Id));
                card.SetClickable(false);
                card.SetScale(CardScale);

                bool unavailable = g.Id == s.BannedThisParty || (party && !s.Pool.Contains(g.Id) && !s.House.Contains(g.Id));
                card.SetHighlight(unavailable ? CardHighlight.Dimmed : CardHighlight.None);
            }
            for (int i = guests.Count; i < cards.Count; i++) cards[i].gameObject.SetActive(false);
        }

        /// <summary>The shop's cards, one per copy: greyed out when not available this stream (banned, or gone from it).</summary>
        static void FillOwned(RectTransform target, List<CollectionCard> owned, List<GuestInstance> guests, PlayerState s, bool party)
        {
            OwnedCards.DropStale(owned);
            OwnedCards.FitGrid(target, OwnedCardWidth);
            for (int i = 0; i < guests.Count; i++)
            {
                if (i >= owned.Count)
                {
                    var made = CollectionCard.Create(target);
                    if (made == null) return;
                    owned.Add(made);
                }
                var card = owned[i];
                var g = guests[i];
                card.transform.SetSiblingIndex(i);
                card.Show(g, s, party && s.House.Contains(g.Id), false);
                bool unavailable = g.Id == s.BannedThisParty || (party && !s.Pool.Contains(g.Id) && !s.House.Contains(g.Id));
                card.SetUnavailable(unavailable);
            }
            for (int i = guests.Count; i < owned.Count; i++) owned[i].gameObject.SetActive(false);
        }

        // ------------------------------------------------------------------ teams: one column per player (2026-11-18)

        /// <summary>Teams: a member's name for their column (0 = left, 1 = right), set by the game screen.</summary>
        public Func<int, string> MemberName;

        const float HeadBand = 46f;
        const float ColumnGap = 28f;

        static GuestCardView s_CardPrefab;
        readonly List<GuestCardView> m_Cards2 = new List<GuestCardView>();
        readonly TMP_Text[] m_Heads = new TMP_Text[2];
        RectTransform m_Scroll;
        RectTransform m_Scroll2;
        RectTransform m_Grid2;
        Image m_Split;
        Vector2 m_ScrollMin, m_ScrollMax;
        bool m_Split2Made;
        bool m_TeamLayout;

        /// <summary>
        /// Lays the cards out in two columns (teams) or one. The second column is a copy of the scroll view, made the first
        /// time a team's Audience opens, so older scenes need no Rebuild. False when the scene's grid isn't in a scroll view.
        /// </summary>
        bool SetTeamLayout(bool team)
        {
            s_CardPrefab = cardPrefab;
            if (team == m_TeamLayout) return team && m_Split2Made;
            if (team && !EnsureTeamColumns()) return false;
            m_TeamLayout = team;
            if (m_Scroll == null) return false;

            if (!team)
            {
                m_Scroll.offsetMin = m_ScrollMin;
                m_Scroll.offsetMax = m_ScrollMax;
                if (m_Scroll2 != null) m_Scroll2.gameObject.SetActive(false);
                foreach (var head in m_Heads) if (head != null) head.gameObject.SetActive(false);
                if (m_Split != null) m_Split.gameObject.SetActive(false);
                return false;
            }

            var parent = (RectTransform)m_Scroll.parent;
            float width = parent.rect.width;
            float leftInset = m_ScrollMin.x;
            float rightInset = -m_ScrollMax.x;
            float column = Mathf.Max(100f, (width - leftInset - rightInset - ColumnGap) * 0.5f);
            float top = m_ScrollMax.y - HeadBand;

            m_Scroll.offsetMin = new Vector2(leftInset, m_ScrollMin.y);
            m_Scroll.offsetMax = new Vector2(-(rightInset + column + ColumnGap), top);
            m_Scroll2.offsetMin = new Vector2(leftInset + column + ColumnGap, m_ScrollMin.y);
            m_Scroll2.offsetMax = new Vector2(m_ScrollMax.x, top);
            m_Scroll2.gameObject.SetActive(true);

            PlaceHead(m_Heads[0], leftInset, -(rightInset + column + ColumnGap), top);
            PlaceHead(m_Heads[1], leftInset + column + ColumnGap, m_ScrollMax.x, top);

            float middle = leftInset + column + ColumnGap * 0.5f;
            var line = m_Split.rectTransform;
            line.anchorMin = new Vector2(0f, 0f);
            line.anchorMax = new Vector2(0f, 1f);
            line.pivot = new Vector2(0.5f, 0.5f);
            line.offsetMin = new Vector2(middle - 1.5f, m_ScrollMin.y);
            line.offsetMax = new Vector2(middle + 1.5f, m_ScrollMax.y);
            m_Split.gameObject.SetActive(true);
            return true;
        }

        /// <summary>A column's name band: across the column, from <paramref name="bottom"/> up (offsets from the top edge).</summary>
        static void PlaceHead(TMP_Text head, float left, float right, float bottom)
        {
            var rect = head.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.offsetMin = new Vector2(left + 10f, bottom);
            rect.offsetMax = new Vector2(right - 10f, bottom + HeadBand);
            head.gameObject.SetActive(true);
        }

        bool EnsureTeamColumns()
        {
            if (m_Split2Made) return true;
            var scroll = grid != null ? grid.GetComponentInParent<ScrollRect>(true) : null;
            if (scroll == null) return false;
            m_Scroll = (RectTransform)scroll.transform;
            m_ScrollMin = m_Scroll.offsetMin;
            m_ScrollMax = m_Scroll.offsetMax;

            var copy = Instantiate(scroll.gameObject, m_Scroll.parent);
            copy.name = scroll.gameObject.name + "Right";
            m_Scroll2 = (RectTransform)copy.transform;
            m_Grid2 = copy.GetComponent<ScrollRect>().content;
            // The copy may hold copies of cards already shown: start it empty.
            if (m_Grid2 != null)
                for (int i = m_Grid2.childCount - 1; i >= 0; i--)
                {
                    var child = m_Grid2.GetChild(i).gameObject;
                    child.SetActive(false);
                    Destroy(child);
                }
            if (m_Grid2 == null) m_Grid2 = (RectTransform)copy.transform;

            for (int i = 0; i < 2; i++)
            {
                var go = new GameObject(i == 0 ? "LeftPlayer" : "RightPlayer", typeof(RectTransform));
                go.transform.SetParent(m_Scroll.parent, false);
                var head = go.AddComponent<TextMeshProUGUI>();
                head.font = titleLabel.font;
                head.fontSize = 26f;
                head.enableAutoSizing = true;
                head.fontSizeMin = 16f;
                head.fontSizeMax = 26f;
                head.alignment = TextAlignmentOptions.MidlineLeft;
                head.color = SiteColours.Get(SiteColourRole.Text, m_Scroll.parent);
                head.raycastTarget = false;
                head.richText = true;
                m_Heads[i] = head;
            }

            var split = new GameObject("PlayersDivider", typeof(RectTransform));
            split.transform.SetParent(m_Scroll.parent, false);
            m_Split = split.AddComponent<Image>();
            m_Split.color = SiteColours.Get(SiteColourRole.Divider, m_Scroll.parent);
            m_Split.raycastTarget = false;
            m_Split2Made = true;
            return true;
        }
    }
}
