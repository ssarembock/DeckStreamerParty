using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Keeps this RectTransform centred just above another one (2026-11-28: the shop timer over the Go Live / Ready
    /// button). It follows the target's layout position and size, so it stays put when UI Skin > Shop resizes the button,
    /// and it ignores the target's hover growth (it reads the target's own rect, not its scaled corners). Put it on a sibling
    /// of the target that a layout group ignores (<see cref="LayoutElement.ignoreLayout"/>).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class PinAbove : MonoBehaviour
    {
        [Tooltip("What this sits above.")]
        public RectTransform target;
        [Tooltip("Space between the target's top edge and this one's bottom edge.")]
        public float gap = 6f;

        RectTransform m_Rect;

        /// <summary>Pins <paramref name="rect"/> above <paramref name="target"/> (adds the component and a layout opt-out).</summary>
        public static PinAbove Attach(RectTransform rect, RectTransform target, float gap)
        {
            if (rect == null) return null;
            if (!rect.TryGetComponent<LayoutElement>(out var element)) element = rect.gameObject.AddComponent<LayoutElement>();
            element.ignoreLayout = true;
            if (!rect.TryGetComponent<PinAbove>(out var pin)) pin = rect.gameObject.AddComponent<PinAbove>();
            pin.target = target;
            pin.gap = gap;
            pin.Apply();
            return pin;
        }

        void OnEnable() => Apply();

        void LateUpdate() => Apply();

        void Apply()
        {
            if (target == null) return;
            if (m_Rect == null) m_Rect = (RectTransform)transform;
            m_Rect.pivot = new Vector2(0.5f, 0f);
            var parent = m_Rect.parent;
            Vector3 top;
            if (target.parent == parent)
            {
                // Siblings: the target's laid-out top centre in the shared parent's space (its scale ignored).
                var rect = target.rect;
                var local = target.localPosition;
                top = new Vector3(local.x + rect.center.x, local.y + rect.yMax, 0f);
            }
            else
            {
                var corners = new Vector3[4];
                target.GetWorldCorners(corners);
                top = parent != null ? parent.InverseTransformPoint((corners[1] + corners[2]) * 0.5f) : (corners[1] + corners[2]) * 0.5f;
            }
            var position = new Vector3(top.x, top.y + gap, 0f);
            if ((m_Rect.localPosition - position).sqrMagnitude > 0.01f) m_Rect.localPosition = position;
        }
    }
}
