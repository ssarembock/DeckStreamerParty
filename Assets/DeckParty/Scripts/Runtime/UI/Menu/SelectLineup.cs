using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// The figures around the detailed pick on Select Your Streamer (2026-12-20). Each side shows one big card (you, the AI,
    /// Player 2, The Algorithm or a lone online rival) or a column of up to <see cref="MaxGroup"/> online rivals that shrinks to
    /// fit. In the team modes the teammate gets their own card in the bottom-left corner, beside your pick. Built at runtime
    /// (scenes need no Rebuild), and rebuilt only when what it shows changes. Sizes are for the 1920x1080 design canvas.
    /// </summary>
    public sealed class SelectLineup
    {
        /// <summary>One person on the select screen.</summary>
        public struct Figure
        {
            public string Name;
            public string Sub;
            /// <summary>The streamer's portrait (or The Algorithm's picture). Null = a coloured circle with <see cref="Initials"/>.</summary>
            public Sprite Portrait;
            public string Initials;
            public Color Colour;
            public Color InitialsColour;
            public Color NameColour;

            public static Figure Make(string name, string sub, Sprite portrait, string initials, Color colour, Color nameColour) =>
                new Figure { Name = name, Sub = sub, Portrait = portrait, Initials = initials, Colour = colour, InitialsColour = Color.white, NameColour = nameColour };
        }

        /// <summary>The most rivals one side shows (6 players online: you and five others).</summary>
        public const int MaxGroup = 5;

        // The sides sit above the roster panel, in the same halves as the detailed pick (which moves to the side being picked).
        static readonly Vector2 s_LeftMin = new Vector2(0f, 0.4f), s_LeftMax = new Vector2(0.5f, 0.86f);
        static readonly Vector2 s_RightMin = new Vector2(0.5f, 0.4f), s_RightMax = new Vector2(1f, 0.86f);
        const float SideInner = 150f, SideOuter = 60f;
        const float FallbackHeight = 497f;

        // The big card: portrait, name, line under it.
        const float CardTop = 40f, CardPortrait = 300f, CardGap = 8f, CardName = 62f, CardSub = 34f;

        // A column of rivals: rows share the height, never taller than RowMax.
        const float RowMax = 120f, RowGap = 12f;

        // The teammate's corner card (left of the roster panel, above the Back button's spot).
        static readonly Vector2 s_PartnerMin = new Vector2(28f, 132f), s_PartnerMax = new Vector2(298f, 412f);
        const float PartnerHeader = 32f, PartnerPortrait = 150f;

        readonly RectTransform m_Left, m_Right, m_Partner;
        string m_LeftKey, m_RightKey, m_PartnerKey;
        readonly StringBuilder m_Key = new StringBuilder();

        public RectTransform Left => m_Left;
        public RectTransform Right => m_Right;

        /// <param name="parent">The select screen.</param>
        /// <param name="after">Built just after this child (the old opponent box), so the roster, the flash and the announcer stay on top.</param>
        public SelectLineup(RectTransform parent, Transform after)
        {
            int index = after != null && after.parent == parent ? after.GetSiblingIndex() + 1 : parent.childCount;
            m_Left = Root(parent, "LineupLeft", s_LeftMin, s_LeftMax, new Vector2(SideOuter, 0f), new Vector2(-SideInner, 0f), index);
            m_Right = Root(parent, "LineupRight", s_RightMin, s_RightMax, new Vector2(SideInner, 0f), new Vector2(-SideOuter, 0f), index + 1);
            m_Partner = Root(parent, "LineupTeammate", Vector2.zero, Vector2.zero, s_PartnerMin, s_PartnerMax, index + 2);
        }

        static RectTransform Root(RectTransform parent, string name, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax, int index)
        {
            var rect = UiFactory.Rect(name, parent);
            UiFactory.Place(rect, min, max, offsetMin, offsetMax);
            rect.SetSiblingIndex(Mathf.Min(index, parent.childCount - 1));
            return rect;
        }

        /// <summary>Shows these figures on one side: one = a big card, more = a column (at most <see cref="MaxGroup"/>); none = empty.</summary>
        public void Set(bool right, IReadOnlyList<Figure> figures)
        {
            string key = KeyOf(figures, null);
            if (key == (right ? m_RightKey : m_LeftKey)) return;
            if (right) m_RightKey = key;
            else m_LeftKey = key;

            var root = right ? m_Right : m_Left;
            Clear(root);
            if (figures == null || figures.Count == 0) return;
            if (figures.Count == 1) BuildCard(root, figures[0]);
            else BuildColumn(root, figures, right);
        }

        /// <summary>The teammate's corner card (null hides it). <paramref name="header"/> = the small line above it ("TEAMMATE").</summary>
        public void SetPartner(Figure? figure, string header)
        {
            string key = figure.HasValue ? KeyOf(new[] { figure.Value }, header) : string.Empty;
            if (key == m_PartnerKey) return;
            m_PartnerKey = key;
            Clear(m_Partner);
            if (figure.HasValue) BuildPartner(m_Partner, figure.Value, header);
        }

        string KeyOf(IReadOnlyList<Figure> figures, string extra)
        {
            m_Key.Clear();
            if (extra != null) m_Key.Append(extra).Append('\u001F');
            if (figures != null)
            {
                foreach (var f in figures)
                {
                    m_Key.Append(f.Name).Append('\u001F').Append(f.Sub).Append('\u001F').Append(f.Initials).Append('\u001F')
                        .Append(f.Portrait != null ? f.Portrait.GetInstanceID() : 0).Append('\u001F')
                        .Append(ColorUtility.ToHtmlStringRGBA(f.Colour)).Append(ColorUtility.ToHtmlStringRGBA(f.NameColour)).Append('\u001E');
                }
            }
            return m_Key.ToString();
        }

        static void Clear(RectTransform root)
        {
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                var child = root.GetChild(i).gameObject;
                child.SetActive(false);
                Object.Destroy(child);
            }
        }

        // ------------------------------------------------------------------ building

        static void BuildCard(RectTransform root, Figure f)
        {
            var card = UiFactory.Stretch(UiFactory.Rect("Card", root));

            var portrait = UiFactory.Rect("Portrait", card);
            portrait.anchorMin = portrait.anchorMax = new Vector2(0.5f, 1f);
            portrait.pivot = new Vector2(0.5f, 1f);
            portrait.sizeDelta = new Vector2(CardPortrait, CardPortrait);
            portrait.anchoredPosition = new Vector2(0f, -CardTop);
            Face(portrait, f, CardPortrait);

            float y = CardTop + CardPortrait + CardGap;
            var name = UiFactory.Text("Name", card, 46f, f.NameColour, TextAlignmentOptions.Center, true);
            name.fontStyle |= FontStyles.Italic;
            name.fontSizeMin = 24f;
            name.text = f.Name;
            TopBand(name.rectTransform, y, CardName);
            y += CardName;

            var sub = UiFactory.Text("Sub", card, 22f, UIPalette.TextDim, TextAlignmentOptions.Center);
            sub.fontSizeMin = 14f;
            sub.text = f.Sub;
            TopBand(sub.rectTransform, y, CardSub);
        }

        static void BuildColumn(RectTransform root, IReadOnlyList<Figure> figures, bool right)
        {
            int count = Mathf.Min(figures.Count, MaxGroup);
            float height = root.rect.height > 1f ? root.rect.height : FallbackHeight;
            float row = Mathf.Min(RowMax, (height - RowGap * (count - 1)) / count);
            float avatar = row - 10f;
            var align = right ? TextAlignmentOptions.MidlineRight : TextAlignmentOptions.MidlineLeft;

            for (int i = 0; i < count; i++)
            {
                var f = figures[i];
                var line = UiFactory.Rect("Rival " + (i + 1), root);
                TopBand(line, i * (row + RowGap), row);

                var backing = UiFactory.Image("Backing", line, UIPalette.Night.WithAlpha(0.55f), RuntimeSprites.Rounded, true);
                UiFactory.Stretch(backing.rectTransform);

                // The face sits on the outer edge; the name and status read towards the middle of the screen.
                var face = UiFactory.Rect("Face", line);
                face.anchorMin = face.anchorMax = new Vector2(right ? 1f : 0f, 0.5f);
                face.pivot = new Vector2(right ? 1f : 0f, 0.5f);
                face.sizeDelta = new Vector2(avatar, avatar);
                face.anchoredPosition = new Vector2(right ? -5f : 5f, 0f);
                Face(face, f, avatar);

                float textInset = avatar + 22f;
                var name = UiFactory.Text("Name", line, Mathf.Clamp(row * 0.34f, 20f, 40f), f.NameColour, align, true);
                name.fontSizeMin = 14f;
                name.text = f.Name;
                UiFactory.Place(name.rectTransform, new Vector2(0f, 0.44f), new Vector2(1f, 1f),
                    new Vector2(right ? 16f : textInset, 0f), new Vector2(right ? -textInset : -16f, -4f));

                var sub = UiFactory.Text("Sub", line, Mathf.Clamp(row * 0.22f, 14f, 24f), UIPalette.TextDim, align);
                sub.fontSizeMin = 12f;
                sub.text = f.Sub;
                UiFactory.Place(sub.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0.44f),
                    new Vector2(right ? 16f : textInset, 4f), new Vector2(right ? -textInset : -16f, 0f));
            }
        }

        static void BuildPartner(RectTransform root, Figure f, string header)
        {
            var backing = UiFactory.Image("Backing", root, UIPalette.Night.WithAlpha(0.72f), RuntimeSprites.Rounded, true);
            UiFactory.Stretch(backing.rectTransform);
            var outline = UiFactory.Image("Outline", root, f.NameColour.WithAlpha(0.85f), RuntimeSprites.RoundedFrame, true);
            UiFactory.Stretch(outline.rectTransform);

            var label = UiFactory.Text("Header", root, 18f, UIPalette.Teal, TextAlignmentOptions.Center, true);
            label.text = header ?? string.Empty;
            TopBand(label.rectTransform, 6f, PartnerHeader - 6f);

            var portrait = UiFactory.Rect("Portrait", root);
            portrait.anchorMin = portrait.anchorMax = new Vector2(0.5f, 1f);
            portrait.pivot = new Vector2(0.5f, 1f);
            portrait.sizeDelta = new Vector2(PartnerPortrait, PartnerPortrait);
            portrait.anchoredPosition = new Vector2(0f, -(PartnerHeader + 4f));
            Face(portrait, f, PartnerPortrait);

            float y = PartnerHeader + 4f + PartnerPortrait + 4f;
            var name = UiFactory.Text("Name", root, 26f, f.NameColour, TextAlignmentOptions.Center, true);
            name.fontSizeMin = 14f;
            name.text = f.Name;
            UiFactory.Place(name.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(10f, -(y + 38f)), new Vector2(-10f, -y));
            y += 38f;

            var sub = UiFactory.Text("Sub", root, 20f, UIPalette.TextDim, TextAlignmentOptions.Center);
            sub.fontSizeMin = 12f;
            sub.text = f.Sub;
            UiFactory.Place(sub.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(10f, -(y + 34f)), new Vector2(-10f, -y));
        }

        /// <summary>The portrait (aspect kept), or a coloured circle with the initials.</summary>
        static void Face(RectTransform holder, Figure f, float size)
        {
            if (f.Portrait != null)
            {
                var art = UiFactory.Image("Art", holder, Color.white, f.Portrait);
                art.preserveAspect = true;
                UiFactory.Stretch(art.rectTransform);
                return;
            }
            var circle = UiFactory.Image("Placeholder", holder, f.Colour, RuntimeSprites.Circle);
            UiFactory.Stretch(circle.rectTransform);
            var initials = UiFactory.Text("Initials", circle.transform, size * 0.4f, f.InitialsColour, TextAlignmentOptions.Center, true);
            initials.text = string.IsNullOrEmpty(f.Initials) ? "?" : f.Initials;
            UiFactory.Stretch(initials.rectTransform);
        }

        /// <summary>A full-width band <paramref name="height"/> tall, <paramref name="top"/> below the parent's top edge.</summary>
        static void TopBand(RectTransform rect, float top, float height) =>
            UiFactory.Place(rect, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -(top + height)), new Vector2(0f, -top));
    }
}
