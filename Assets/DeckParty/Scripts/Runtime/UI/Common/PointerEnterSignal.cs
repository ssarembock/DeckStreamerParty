using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DeckParty.UI
{
    /// <summary>
    /// Tells listeners when the pointer goes over this object (2026-12-07: the tutorial's one-time Remove a Viewer pop-up).
    /// The gamepad selector counts too: <see cref="PadNavigator"/> sends a pointer enter to whatever it focuses. Only the
    /// enter handler is implemented, so scrolling and dragging still reach the parents.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PointerEnterSignal : MonoBehaviour, IPointerEnterHandler
    {
        public event Action Entered;

        public void OnPointerEnter(PointerEventData eventData) => Entered?.Invoke();

        /// <summary>The signal on <paramref name="target"/> (added once).</summary>
        public static PointerEnterSignal On(GameObject target)
        {
            if (target == null) return null;
            return target.TryGetComponent<PointerEnterSignal>(out var signal) ? signal : target.AddComponent<PointerEnterSignal>();
        }
    }
}
