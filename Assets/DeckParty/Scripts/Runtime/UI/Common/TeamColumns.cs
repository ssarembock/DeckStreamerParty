using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Teams (2v2, co-op): two columns of cards in a panel built for one scrolling grid, one per player of the team, with the
    /// player's name on top and a line between them. The second column is a copy of the panel's scroll view, made the first
    /// time it's needed, so scenes need no Rebuild. Used by the Audience (2026-11-18) and the Temporary Ban picker after a
    /// Deplatform (2026-11-30).
    /// </summary>
    public sealed class TeamColumns
    {
        /// <summary>Height of the band with a player's name above their column.</summary>
        public const float HeadBand = 46f;
        /// <summary>Space between the two columns (the line sits in the middle of it).</summary>
        public const float ColumnGap = 28f;

        readonly RectTransform m_Grid;
        readonly TMP_FontAsset m_Font;
        readonly Func<Transform, Color> m_HeadColour;
        readonly Func<Transform, Color> m_LineColour;
        readonly TMP_Text[] m_Heads = new TMP_Text[2];
        RectTransform m_Scroll;
        RectTransform m_Scroll2;
        RectTransform m_Grid2;
        Image m_Split;
        Vector2 m_ScrollMin, m_ScrollMax;
        bool m_Made;
        bool m_Team;

        /// <param name="grid">The panel's grid (inside a scroll view): the left column.</param>
        /// <param name="font">The names' font.</param>
        /// <param name="headColour">The names' colour, from the panel (given the panel).</param>
        /// <param name="lineColour">The line's colour, from the panel (given the panel).</param>
        public TeamColumns(RectTransform grid, TMP_FontAsset font, Func<Transform, Color> headColour, Func<Transform, Color> lineColour)
        {
            m_Grid = grid;
            m_Font = font;
            m_HeadColour = headColour;
            m_LineColour = lineColour;
        }

        /// <summary>The left column's grid (the panel's own): the team's first player, or everyone when not split.</summary>
        public RectTransform Left => m_Grid;

        /// <summary>The right column's grid (the team's second player); null before the first split.</summary>
        public RectTransform Right => m_Grid2;

        /// <summary>A column's name band (0 = left, 1 = right); null before the first split.</summary>
        public TMP_Text Head(int member) => m_Heads[member == 0 ? 0 : 1];

        /// <summary>
        /// Two columns (a team) or the panel's one grid. True when the two columns show; false when not a team, or when the
        /// panel's grid isn't in a scroll view (then everything stays in one grid).
        /// </summary>
        public bool SetTeam(bool team)
        {
            if (team == m_Team) return team && m_Made;
            if (team && !EnsureMade()) return false;
            m_Team = team;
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

        bool EnsureMade()
        {
            if (m_Made) return true;
            var scroll = m_Grid != null ? m_Grid.GetComponentInParent<ScrollRect>(true) : null;
            if (scroll == null) return false;
            m_Scroll = (RectTransform)scroll.transform;
            m_ScrollMin = m_Scroll.offsetMin;
            m_ScrollMax = m_Scroll.offsetMax;

            var copy = UnityEngine.Object.Instantiate(scroll.gameObject, m_Scroll.parent);
            copy.name = scroll.gameObject.name + "Right";
            m_Scroll2 = (RectTransform)copy.transform;
            m_Grid2 = copy.GetComponent<ScrollRect>().content;
            // The copy may hold copies of cards already shown: start it empty.
            if (m_Grid2 != null)
                for (int i = m_Grid2.childCount - 1; i >= 0; i--)
                {
                    var child = m_Grid2.GetChild(i).gameObject;
                    child.SetActive(false);
                    UnityEngine.Object.Destroy(child);
                }
            if (m_Grid2 == null) m_Grid2 = (RectTransform)copy.transform;

            var panel = m_Scroll.parent;
            for (int i = 0; i < 2; i++)
            {
                var go = new GameObject(i == 0 ? "LeftPlayer" : "RightPlayer", typeof(RectTransform));
                go.transform.SetParent(panel, false);
                var head = go.AddComponent<TextMeshProUGUI>();
                if (m_Font != null) head.font = m_Font;
                head.fontSize = 26f;
                head.enableAutoSizing = true;
                head.fontSizeMin = 16f;
                head.fontSizeMax = 26f;
                head.alignment = TextAlignmentOptions.MidlineLeft;
                head.color = m_HeadColour != null ? m_HeadColour(panel) : Color.white;
                head.raycastTarget = false;
                head.richText = true;
                m_Heads[i] = head;
            }

            var split = new GameObject("PlayersDivider", typeof(RectTransform));
            split.transform.SetParent(panel, false);
            m_Split = split.AddComponent<Image>();
            m_Split.color = m_LineColour != null ? m_LineColour(panel) : new Color(1f, 1f, 1f, 0.25f);
            m_Split.raycastTarget = false;
            m_Made = true;
            return true;
        }
    }
}
