using System.Collections.Generic;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Server Down's "last viewers in" (2026-11-28; it was a separate card after the crash screen, ServerDownView): inside the
    /// summary column of a stream that ended with Server Down, the last four viewers who came into chat as round chat avatars,
    /// in joining order. The one whose arrival crashed the server glows red; an arrow joins a Hype Man to the viewer it brought
    /// in; captions say how each one got there (from the queue, brought in by whom, how many it brought, which crashed it).
    /// In a wide column (one stream: single player, Take Turns) every avatar has its full caption; in a narrow one (the Free
    /// For All gate, a column per player) the avatars are smaller and only the key caption shows (hover an avatar for the
    /// viewer itself). Built at runtime as the column's last child, so no scene or prefab needs a Rebuild.
    /// </summary>
    public sealed class ServerDownStrip : MonoBehaviour
    {
        /// <summary>One avatar in the strip.</summary>
        public struct Entry
        {
            public GuestInstance Guest;
            /// <summary>The viewer who brought this one in (its id, -1 = it came from the queue).</summary>
            public int BroughtBy;
            public GuestType BroughtByType;
            /// <summary>How many of the viewers this stream it brought in.</summary>
            public int Brought;
            /// <summary>The arrival that crashed the server.</summary>
            public bool CrashedIt;
        }

        /// <summary>Most avatars in the strip.</summary>
        public const int MaxShown = 4;

        /// <summary>The chat avatar (the stream's own, so the viewers look as they did in chat). The game screen sets it.</summary>
        public static GuestCardView AvatarPrefab;

        const string ObjectName = "LastViewersIn";
        const float TopGap = 10f;
        const float TitleHeight = 28f;
        const float WideGap = 14f;
        const float CompactGap = 6f;
        const float MaxSlotWidth = 150f;
        const float MaxAvatarScale = 0.62f;
        /// <summary>Slots at least this wide get the full captions.</summary>
        const float WideSlot = 110f;
        const float WideCaption = 46f;
        const float CompactCaption = 30f;

        sealed class Slot
        {
            public RectTransform Root;
            public GuestCardView Avatar;
            public Image Glow;
            public TMP_Text Caption;
            public Image Arrow;
        }

        readonly List<Slot> m_Slots = new List<Slot>();
        bool m_Built;
        LayoutElement m_Layout;
        Image m_Line;
        TMP_Text m_Title;
        RectTransform m_Row;

        /// <summary>The strip inside <paramref name="column"/> (its last child), made the first time it's needed.</summary>
        public static ServerDownStrip Ensure(Transform column)
        {
            if (column == null) return null;
            var existing = column.Find(ObjectName);
            if (existing != null && existing.TryGetComponent<ServerDownStrip>(out var found)) return found;
            var rect = UiFactory.Rect(ObjectName, column);
            return rect.gameObject.AddComponent<ServerDownStrip>();
        }

        /// <summary>The strip's height for a column this wide inside (its padding taken off) and this many avatars.</summary>
        public static float HeightFor(float innerWidth, int count)
        {
            Measure(innerWidth, count, out _, out _, out var avatar, out bool wide);
            return TopGap + TitleHeight + avatar.y + (wide ? WideCaption : CompactCaption);
        }

        static void Measure(float innerWidth, int count, out float slotWidth, out float gap, out Vector2 avatar, out bool wide)
        {
            count = Mathf.Clamp(count, 1, MaxShown);
            var design = AvatarPrefab != null ? AvatarPrefab.DesignSize : new Vector2(180f, 206f);
            gap = innerWidth >= 400f ? WideGap : CompactGap;
            slotWidth = Mathf.Min(MaxSlotWidth, (innerWidth - (count - 1) * gap) / count);
            slotWidth = Mathf.Max(24f, slotWidth);
            float scale = Mathf.Min(MaxAvatarScale, slotWidth / Mathf.Max(1f, design.x));
            avatar = design * scale;
            wide = slotWidth >= WideSlot;
        }

        void Build()
        {
            if (m_Built) return;
            m_Built = true;
            var root = (RectTransform)transform;
            m_Layout = gameObject.AddComponent<LayoutElement>();
            m_Layout.flexibleHeight = 0f;

            // A grey line on top, like the one over the summary lines, then the title.
            m_Line = UiFactory.Image("Line", root, SiteColours.Get(SiteColourRole.Divider, root), null);
            var lineRect = m_Line.rectTransform;
            lineRect.anchorMin = new Vector2(0f, 1f);
            lineRect.anchorMax = new Vector2(1f, 1f);
            lineRect.pivot = new Vector2(0.5f, 1f);
            lineRect.offsetMin = new Vector2(10f, -2f);
            lineRect.offsetMax = new Vector2(-10f, 0f);

            m_Title = UiFactory.Text("Title", root, 18f, SiteColours.Get(SiteColourRole.Text, root), TextAlignmentOptions.Center, true);
            UiFactory.Place(m_Title.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -(TopGap + TitleHeight)), new Vector2(0f, -TopGap));
            m_Title.enableAutoSizing = true;
            m_Title.fontSizeMin = 12f;
            m_Title.fontSizeMax = 18f;

            m_Row = UiFactory.Rect("Viewers", root);
            m_Row.anchorMin = new Vector2(0f, 0f);
            m_Row.anchorMax = new Vector2(1f, 1f);
            m_Row.pivot = new Vector2(0.5f, 1f);
            m_Row.offsetMin = new Vector2(0f, 0f);
            m_Row.offsetMax = new Vector2(0f, -(TopGap + TitleHeight));
        }

        /// <param name="entries">The last viewers in, oldest first (at most <see cref="MaxShown"/> are shown).</param>
        /// <param name="state">The season they belong to (the avatars' community badges and owner).</param>
        /// <param name="innerWidth">The column's width inside its padding.</param>
        public void Show(IReadOnlyList<Entry> entries, PlayerState state, float innerWidth)
        {
            if (entries == null || entries.Count == 0 || AvatarPrefab == null)
            {
                Hide();
                return;
            }
            Build();
            gameObject.SetActive(true);
            transform.SetAsLastSibling();

            int count = Mathf.Min(entries.Count, MaxShown);
            int first = entries.Count - count;
            Measure(innerWidth, count, out float slotWidth, out float gap, out var avatarSize, out bool wide);
            float captionHeight = wide ? WideCaption : CompactCaption;
            float height = TopGap + TitleHeight + avatarSize.y + captionHeight;
            m_Layout.minHeight = height;
            m_Layout.preferredHeight = height;
            m_Title.text = Loc.Get("server_down.title");
            m_Line.color = SiteColours.Get(SiteColourRole.Divider, transform);
            m_Title.color = SiteColours.Get(SiteColourRole.Text, transform);

            EnsureSlots(count);
            float rowWidth = count * slotWidth + (count - 1) * gap;
            for (int i = 0; i < m_Slots.Count; i++)
            {
                var slot = m_Slots[i];
                bool used = i < count;
                slot.Root.gameObject.SetActive(used);
                if (!used) continue;
                var entry = entries[first + i];
                float x = -rowWidth * 0.5f + i * (slotWidth + gap) + slotWidth * 0.5f;
                slot.Root.anchoredPosition = new Vector2(x, 0f);
                slot.Root.sizeDelta = new Vector2(slotWidth, avatarSize.y + captionHeight);

                var avatarRect = (RectTransform)slot.Avatar.transform;
                avatarRect.sizeDelta = avatarSize;
                slot.Avatar.SetScale(avatarSize.x / Mathf.Max(1f, slot.Avatar.DesignSize.x));
                slot.Avatar.ShowGuest(entry.Guest, state, false);
                slot.Avatar.SetClickable(false);
                slot.Avatar.SetHighlight(CardHighlight.None);

                // The one that crashed the server glows red.
                slot.Glow.enabled = entry.CrashedIt;
                slot.Glow.rectTransform.sizeDelta = avatarSize * 1.45f;
                slot.Glow.rectTransform.anchoredPosition = new Vector2(0f, -avatarSize.y * 0.5f);

                slot.Caption.text = Caption(entry, wide);
                slot.Caption.fontSizeMax = wide ? 16f : 12f;
                slot.Caption.rectTransform.offsetMin = new Vector2(-gap * 0.5f, 0f);
                slot.Caption.rectTransform.offsetMax = new Vector2(gap * 0.5f, captionHeight);

                // An arrow from a Hype Man to the viewer it brought in, when they sit side by side.
                bool linked = i > 0 && entry.BroughtBy >= 0 && entries[first + i - 1].Guest != null && entries[first + i - 1].Guest.Id == entry.BroughtBy;
                slot.Arrow.enabled = linked;
                slot.Arrow.rectTransform.sizeDelta = new Vector2(gap + Mathf.Min(18f, slotWidth * 0.2f), wide ? 16f : 10f);
                slot.Arrow.rectTransform.anchoredPosition = new Vector2(-gap * 0.5f, -avatarSize.y * 0.5f);
            }
        }

        public void Hide()
        {
            if (m_Built) gameObject.SetActive(false);
            else if (gameObject.activeSelf) gameObject.SetActive(false);
        }

        /// <summary>How the viewer got into chat. A narrow strip keeps only the key fact (the crash, or how many it brought).</summary>
        static string Caption(Entry entry, bool wide)
        {
            var lines = new List<string>(2);
            if (entry.CrashedIt) lines.Add(TipText.Colour(Loc.Get("server_down.crashed"), SitePalette.Danger));
            if (entry.Brought > 0)
                lines.Add(entry.Brought == 1 ? Loc.Get("server_down.brought_one") : Loc.Get("server_down.brought_many", "count", entry.Brought));
            if (!wide) return lines.Count > 0 ? lines[0] : string.Empty;
            if (entry.BroughtBy >= 0) lines.Add(Loc.Get("server_down.brought_by", "viewer", GuestVisuals.NameTag(entry.BroughtByType)));
            if (lines.Count == 0) lines.Add(Loc.Get("server_down.from_queue"));
            if (lines.Count > 2) lines.RemoveRange(2, lines.Count - 2);
            return string.Join("\n", lines);
        }

        void EnsureSlots(int count)
        {
            while (m_Slots.Count < count)
            {
                var root = UiFactory.Rect("Viewer" + (m_Slots.Count + 1), m_Row);
                root.anchorMin = root.anchorMax = new Vector2(0.5f, 1f);
                root.pivot = new Vector2(0.5f, 1f);

                var glow = UiFactory.Image("CrashGlow", root, new Color(SitePalette.Danger.r, SitePalette.Danger.g, SitePalette.Danger.b, 0.55f), RuntimeSprites.Glow);
                glow.rectTransform.anchorMin = glow.rectTransform.anchorMax = new Vector2(0.5f, 1f);
                glow.raycastTarget = false;

                var avatar = Instantiate(AvatarPrefab, root);
                avatar.name = "Avatar";
                var avatarRect = (RectTransform)avatar.transform;
                avatarRect.anchorMin = avatarRect.anchorMax = new Vector2(0.5f, 1f);
                avatarRect.pivot = new Vector2(0.5f, 1f);
                avatarRect.anchoredPosition = Vector2.zero;
                avatarRect.localScale = Vector3.one;

                var caption = UiFactory.Text("Caption", root, 16f, SiteColours.Get(SiteColourRole.Text, root), TextAlignmentOptions.Top);
                caption.textWrappingMode = TextWrappingModes.Normal;
                caption.enableAutoSizing = true;
                caption.fontSizeMin = 9f;
                caption.fontSizeMax = 16f;
                caption.raycastTarget = false;
                var captionRect = caption.rectTransform;
                captionRect.anchorMin = new Vector2(0f, 0f);
                captionRect.anchorMax = new Vector2(1f, 0f);
                captionRect.pivot = new Vector2(0.5f, 0f);
                // Rich text on a white card: pale colours are darkened so they stay readable.
                caption.gameObject.AddComponent<ReadableOnLight>();

                var arrow = UiFactory.Image("BroughtArrow", root, SitePalette.TextDim, RuntimeSprites.Arrow);
                arrow.rectTransform.anchorMin = arrow.rectTransform.anchorMax = new Vector2(0f, 1f);
                arrow.raycastTarget = false;
                arrow.enabled = false;

                m_Slots.Add(new Slot { Root = root, Avatar = avatar, Glow = glow, Caption = caption, Arrow = arrow });
            }
        }
    }
}
