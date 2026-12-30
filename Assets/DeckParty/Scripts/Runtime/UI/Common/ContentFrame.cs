using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// The game screen's content root. Since 2026-11-29 it is the 16:9 design frame (<see cref="DesignFrame"/>): the
    /// largest 16:9 rectangle in the middle of the screen, always 1920 x 1080 canvas units, so the stream, the shop and the
    /// side panel lay out exactly as designed on any screen shape (ultrawide, 16:10, a resized window). The screen beyond it
    /// is padding (the page background; the menu bar's strip stretches across it). Inside, the optional side panel sits
    /// beside the main area; while it shows nothing (single player with the Activity log off) the main area takes the whole
    /// width.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public sealed class ContentFrame : MonoBehaviour
    {
        [Tooltip("Unused since 2026-11-29: the content is always the 16:9 design frame (DesignFrame).")]
        [HideInInspector] public float maxAspect = DesignFrame.Aspect;
        [Tooltip("Optional side panel (anchored to the right edge, or the left with Side On Left) that widens with the screen.")]
        public RectTransform sidePanel;
        [Tooltip("The side panel sits at the left edge, before the main area (the players in multiplayer, left of the Stream Chat).")]
        public bool sideOnLeft;
        [Tooltip("Optional main area that ends where the side panel starts.")]
        public RectTransform mainArea;
        [Tooltip("The side panel's width on narrow (16:9) screens. 2026-11-18: 315, three quarters of the old 420, so the stream gets more room.")]
        public float minSideWidth = 315f;
        [Tooltip("The side panel's width on wide (21:9) screens. 2026-11-18: 390, three quarters of the old 520.")]
        public float maxSideWidth = 390f;
        /// <summary>Scenes saved with the old widths (420 / 520) take three quarters of them once (2026-11-18), with no Rebuild.</summary>
        [SerializeField, HideInInspector] int widthRevision;
        const int WidthRevision = 1;
        const float NarrowerSide = 0.75f;
        [Tooltip("Gap between the main area and the side panel, and the screen edge margin.")]
        public float gap = 16f;

        RectTransform m_Rect;
        Vector2 m_LastParentSize;
        bool m_LastSideUsed;

        /// <summary>
        /// The width the side panel takes from the main area while it shows (its width and one gap), as last laid out. With
        /// no side panel the main area is this much wider (2026-12-30: <see cref="MainButtonsFit"/> keeps the stream's main
        /// buttons in proportion with it).
        /// </summary>
        public float SideSpace { get; private set; }

        /// <summary>Whether the side panel was showing (and the main area narrower by <see cref="SideSpace"/>) when last laid out.</summary>
        public bool SideShown => m_LastSideUsed;

        void OnEnable()
        {
            m_Rect = (RectTransform)transform;
            Apply();
        }

        void Update()
        {
            var parent = m_Rect != null ? m_Rect.parent as RectTransform : null;
            if (parent != null && (parent.rect.size != m_LastParentSize || SideUsed() != m_LastSideUsed)) Apply();
        }

        void OnRectTransformDimensionsChange()
        {
            if (isActiveAndEnabled) Apply();
        }

        /// <summary>
        /// True while <see cref="Apply"/> runs. Resizing this rect fires <see cref="OnRectTransformDimensionsChange"/> at once,
        /// in the middle of the change: without this guard Apply ran again from inside itself, read a half-set rect and set it
        /// again, forever, until the stack overflowed (2026-11-29). That was the ultrawide / window-resize crash: it happened
        /// whenever the frame had a margin, which before the 16:9 frame meant only screens wider than 21:9.
        /// </summary>
        bool m_Applying;

        public void Apply()
        {
            if (m_Applying) return;
            m_Applying = true;
            try
            {
                ApplyNow();
            }
            finally
            {
                m_Applying = false;
            }
        }

        void ApplyNow()
        {
            if (m_Rect == null) m_Rect = (RectTransform)transform;
            var parent = m_Rect.parent as RectTransform;
            if (parent == null) return;
            var size = parent.rect.size;
            m_LastParentSize = size;
            // A window resized to nothing (zero or NaN sizes): keep the last good layout.
            if (!DesignFrame.IsUsable(size)) return;

            // The 16:9 frame in the middle; the rest of the screen is padding on the long side.
            var frame = DesignFrame.FrameSize(size);
            float width = frame.x;
            var margin = new Vector2(Mathf.Max(0f, (size.x - frame.x) * 0.5f), Mathf.Max(0f, (size.y - frame.y) * 0.5f));
            // Set as one consistent rect (offsets Min = margin, Max = -margin): the position first (it doesn't resize), the size
            // last, so the rect is never read half-changed.
            if (m_Rect.anchorMin != Vector2.zero) m_Rect.anchorMin = Vector2.zero;
            if (m_Rect.anchorMax != Vector2.one) m_Rect.anchorMax = Vector2.one;
            var sizeDelta = -2f * margin;
            var pivot = m_Rect.pivot;
            var position = new Vector2(margin.x + sizeDelta.x * pivot.x, margin.y + sizeDelta.y * pivot.y);
            if (m_Rect.anchoredPosition != position) m_Rect.anchoredPosition = position;
            if (m_Rect.sizeDelta != sizeDelta) m_Rect.sizeDelta = sizeDelta;

            if (sidePanel == null) return;
            if (widthRevision < WidthRevision)
            {
                widthRevision = WidthRevision;
                if (Mathf.Approximately(minSideWidth, 420f) && Mathf.Approximately(maxSideWidth, 520f))
                {
                    minSideWidth *= NarrowerSide;
                    maxSideWidth *= NarrowerSide;
                }
            }
            float side = Mathf.Lerp(minSideWidth, maxSideWidth, Mathf.InverseLerp(1700f, 2520f, width));
            SideSpace = side + gap;
            m_LastSideUsed = SideUsed();
            if (sideOnLeft)
            {
                sidePanel.offsetMin = new Vector2(gap, sidePanel.offsetMin.y);
                sidePanel.offsetMax = new Vector2(gap + side, sidePanel.offsetMax.y);
                if (mainArea != null) mainArea.offsetMin = new Vector2(m_LastSideUsed ? side + gap * 2f : gap, mainArea.offsetMin.y);
                return;
            }
            sidePanel.offsetMin = new Vector2(-side - gap, sidePanel.offsetMin.y);
            sidePanel.offsetMax = new Vector2(-gap, sidePanel.offsetMax.y);
            if (mainArea != null) mainArea.offsetMax = new Vector2(m_LastSideUsed ? -side - gap * 2f : -gap, mainArea.offsetMax.y);
        }

        /// <summary>Whether the side panel shows anything (a visible child other than its layout spacer).</summary>
        bool SideUsed()
        {
            if (sidePanel == null || !sidePanel.gameObject.activeSelf) return false;
            foreach (Transform child in sidePanel)
                if (child.gameObject.activeSelf && child.name != "Spacer") return true;
            return false;
        }
    }
}
