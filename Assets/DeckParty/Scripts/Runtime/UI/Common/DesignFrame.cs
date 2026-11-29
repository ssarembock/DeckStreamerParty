using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// The game is designed at 16:9 (1920 x 1080 canvas units, 2026-11-29). Every canvas scales with Expand at that
    /// reference size, so the canvas is never smaller than 1920 x 1080 and one side always matches it exactly. A design
    /// frame is the largest 16:9 rectangle in the middle of the canvas, which is therefore always exactly 1920 x 1080:
    /// whatever the screen's shape (ultrawide, 16:10, a window dragged to any size), the UI inside lays out exactly as on a
    /// 16:9 screen. The rest of the screen is padding: backgrounds and bars stretch across it.
    /// <para>
    /// Per axis, this RectTransform either takes the frame's extent (<see cref="Fit.Frame"/>) or stretches over its whole
    /// parent (<see cref="Fit.Extend"/>). So the menu bar's strip extends across the full width while sitting at the frame's
    /// top, and its items stay inside the 16:9 width. The frame is always worked out from the root canvas, so it can sit
    /// anywhere in the hierarchy.
    /// </para>
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class DesignFrame : MonoBehaviour
    {
        public const float Width = 1920f;
        public const float Height = 1080f;
        public const float Aspect = Width / Height;

        public enum Fit
        {
            /// <summary>The 16:9 frame's extent on this axis, centred on the screen.</summary>
            Frame = 0,
            /// <summary>The whole parent on this axis (the padding beyond the frame included).</summary>
            Extend = 1,
        }

        [Tooltip("Across: the 16:9 frame's width, or the whole parent's.")]
        public Fit horizontal = Fit.Frame;
        [Tooltip("Down: the 16:9 frame's height, or the whole parent's.")]
        public Fit vertical = Fit.Frame;

        RectTransform m_Rect;
        RectTransform m_Canvas;
        Vector2 m_LastCanvasSize;
        Vector2 m_LastParentSize;

        /// <summary>
        /// The largest 16:9 rectangle inside a canvas of this size. A degenerate size (zero, negative or NaN: a window being
        /// resized to nothing) gives the design size, so nothing downstream ever lays out against it.
        /// </summary>
        public static Vector2 FrameSize(Vector2 canvas)
        {
            if (!(canvas.x > 1f) || !(canvas.y > 1f) || float.IsInfinity(canvas.x) || float.IsInfinity(canvas.y)) return new Vector2(Width, Height);
            float width = Mathf.Min(canvas.x, canvas.y * Aspect);
            return new Vector2(width, width / Aspect);
        }

        /// <summary>A usable size: positive and finite on both axes.</summary>
        public static bool IsUsable(Vector2 size) => size.x > 1f && size.y > 1f && !float.IsInfinity(size.x) && !float.IsInfinity(size.y);

        /// <summary>Adds a design frame to <paramref name="rect"/> (or sets the one it has) and applies it at once.</summary>
        public static DesignFrame Ensure(RectTransform rect, Fit across, Fit down)
        {
            if (rect == null) return null;
            if (!rect.TryGetComponent<DesignFrame>(out var frame)) frame = rect.gameObject.AddComponent<DesignFrame>();
            frame.horizontal = across;
            frame.vertical = down;
            frame.Apply();
            return frame;
        }

        void OnEnable()
        {
            m_Canvas = null;
            Apply();
        }

        void OnTransformParentChanged()
        {
            m_Canvas = null;
            if (isActiveAndEnabled) Apply();
        }

        void LateUpdate()
        {
            var canvas = CanvasRect();
            var parent = m_Rect != null ? m_Rect.parent as RectTransform : null;
            if (canvas == null || parent == null) return;
            if (canvas.rect.size != m_LastCanvasSize || parent.rect.size != m_LastParentSize) Apply();
        }

#if UNITY_EDITOR
        void OnValidate()
        {
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null && isActiveAndEnabled) Apply();
            };
        }
#endif

        RectTransform CanvasRect()
        {
            if (m_Rect == null) m_Rect = (RectTransform)transform;
            if (m_Canvas == null)
            {
                var canvas = GetComponentInParent<Canvas>();
                if (canvas != null) m_Canvas = canvas.rootCanvas.transform as RectTransform;
            }
            return m_Canvas;
        }

        public void Apply()
        {
            var canvas = CanvasRect();
            var parent = m_Rect != null ? m_Rect.parent as RectTransform : null;
            if (canvas == null || parent == null) return;
            var canvasSize = canvas.rect.size;
            m_LastCanvasSize = canvasSize;
            m_LastParentSize = parent.rect.size;
            // Nothing to lay out against (a window resized to nothing): keep the last good layout.
            if (!IsUsable(canvasSize) || !IsUsable(parent.rect.size)) return;

            var frame = FrameSize(canvasSize);
            // The frame's centre (the canvas centre) in the parent's space, measured from the parent's own centre.
            Vector2 centre = parent.InverseTransformPoint(canvas.TransformPoint(canvas.rect.center));
            centre -= parent.rect.center;
            // Canvas units to the parent's units (1 in a normal UI hierarchy).
            var canvasScale = canvas.lossyScale;
            var parentScale = parent.lossyScale;
            var ratio = new Vector2(parentScale.x != 0f ? canvasScale.x / parentScale.x : 1f, parentScale.y != 0f ? canvasScale.y / parentScale.y : 1f);

            var anchorMin = m_Rect.anchorMin;
            var anchorMax = m_Rect.anchorMax;
            var sizeDelta = m_Rect.sizeDelta;
            var position = m_Rect.anchoredPosition;
            var pivot = m_Rect.pivot;
            for (int axis = 0; axis < 2; axis++)
            {
                if ((axis == 0 ? horizontal : vertical) == Fit.Extend)
                {
                    anchorMin[axis] = 0f;
                    anchorMax[axis] = 1f;
                    sizeDelta[axis] = 0f;
                    position[axis] = 0f;
                    pivot[axis] = 0.5f;
                }
                else
                {
                    anchorMin[axis] = 0.5f;
                    anchorMax[axis] = 0.5f;
                    pivot[axis] = 0.5f;
                    sizeDelta[axis] = frame[axis] * ratio[axis];
                    position[axis] = centre[axis];
                }
            }
            if (m_Rect.anchorMin != anchorMin) m_Rect.anchorMin = anchorMin;
            if (m_Rect.anchorMax != anchorMax) m_Rect.anchorMax = anchorMax;
            if (m_Rect.pivot != pivot) m_Rect.pivot = pivot;
            // Position before size: only the size change tells the children, and the rect is whole by then.
            if (m_Rect.anchoredPosition != position) m_Rect.anchoredPosition = position;
            if (m_Rect.sizeDelta != sizeDelta) m_Rect.sizeDelta = sizeDelta;
        }

        // ------------------------------------------------------------------ the game screen's menu bar

        /// <summary>
        /// The menu bar (scenes built before 2026-11-29 get this at start; a Rebuild builds it): the bar sits at the 16:9
        /// frame's top and spans the whole width, its strip reaches up to the screen's top edge when the screen is taller than
        /// 16:9, and its items (logo, stream count, Cash, Influence, Trophies, Audience, Menu) stay inside the 16:9 width.
        /// </summary>
        /// <param name="fill">The bar's white fill (it holds the HUD and the item groups).</param>
        public static void FrameMenuBar(RectTransform fill)
        {
            if (fill == null) return;
            var bar = fill.parent as RectTransform;
            if (bar == null) return;

            // The bar's own row: the whole width, the frame's height (its top band is measured from the frame's top).
            var row = bar.parent as RectTransform;
            if (row != null && !row.TryGetComponent<DesignFrame>(out _))
            {
                var wrapper = new GameObject("BarFrame", typeof(RectTransform)).transform as RectTransform;
                wrapper.gameObject.layer = bar.gameObject.layer;
                wrapper.SetParent(row, false);
                wrapper.SetSiblingIndex(bar.GetSiblingIndex());
                Ensure(wrapper, Fit.Extend, Fit.Frame);
                bar.SetParent(wrapper, false);
            }

            // Above the bar (a screen taller than 16:9): the strip carries on up to the screen's edge.
            if (bar.Find(ExtendUpName) == null) AddExtendUp(bar, fill);

            // The items: inside the frame's width, the bar's full height.
            var content = fill.Find(ContentName) as RectTransform;
            if (content == null)
            {
                content = new GameObject(ContentName, typeof(RectTransform)).transform as RectTransform;
                content.gameObject.layer = fill.gameObject.layer;
                content.SetParent(fill, false);
                var items = new System.Collections.Generic.List<Transform>();
                foreach (Transform child in fill)
                    if (child != content) items.Add(child);
                foreach (var item in items) item.SetParent(content, false);
            }
            Ensure(content, Fit.Frame, Fit.Extend);
        }

        public const string ContentName = "Content";
        public const string ExtendUpName = "ExtendUp";

        /// <summary>A strip the bar's colour from its top edge up past the screen's top (it shows only above a 16:9 frame).</summary>
        public static void AddExtendUp(RectTransform bar, RectTransform fill)
        {
            var image = UiFactory.Image(ExtendUpName, bar, Color.white, null);
            image.raycastTarget = false;
            var rect = image.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = new Vector2(0f, ExtendUpHeight);
            if (fill != null && fill.TryGetComponent<UnityEngine.UI.Image>(out var source)) image.color = source.color;
            image.gameObject.AddComponent<SiteColour>().Role = SiteColourRole.PanelFill;
        }

        /// <summary>How far the bar's strip reaches up (more than any screen's padding above a 16:9 frame).</summary>
        public const float ExtendUpHeight = 2400f;
    }
}
