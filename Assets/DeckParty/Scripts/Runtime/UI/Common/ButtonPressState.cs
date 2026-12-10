using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Whether a button is being pressed right now, for the skins that swap its background to a pressed sprite
    /// (<see cref="MainButtonSkin"/> on Add Viewer / End the Stream, <see cref="ShopButtonSkin"/> on the shop's toolbar). With
    /// the mouse or a touch it is pressed while the pointer is held down on it and still over it (sliding off lets go, sliding
    /// back on presses again, like Unity's own button tint). A key, a pad shortcut or the pad selector's Confirm has no "held"
    /// moment, so those show the pressed look for a short flash (<see cref="Flash()"/>). Only the background changes; the
    /// skins leave the icon alone.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ButtonPressState : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler,
        ISubmitHandler
    {
        /// <summary>How long a key or pad press shows the pressed look.</summary>
        public const float FlashSeconds = 0.14f;

        Selectable m_Selectable;
        bool m_Down;
        bool m_Inside;
        float m_FlashUntil;
        bool m_Shown;

        /// <summary>Raised when <see cref="IsPressed"/> changes.</summary>
        public event Action Changed;

        /// <summary>True while the button should show its pressed look.</summary>
        public bool IsPressed => m_Shown;

        /// <summary>The press state on this button, added if it has none yet.</summary>
        public static ButtonPressState On(Component button)
        {
            if (button == null) return null;
            return button.TryGetComponent<ButtonPressState>(out var state) ? state : button.gameObject.AddComponent<ButtonPressState>();
        }

        /// <summary>A key or pad press on <paramref name="button"/>: a short flash of its pressed look (nothing when it has no skin).</summary>
        public static void Flash(Component button)
        {
            if (button != null && button.TryGetComponent<ButtonPressState>(out var state)) state.Flash();
        }

        /// <summary>Shows the pressed look for <see cref="FlashSeconds"/>.</summary>
        public void Flash()
        {
            if (!isActiveAndEnabled) return;
            m_FlashUntil = Time.unscaledTime + FlashSeconds;
            Refresh();
        }

        void Awake() => m_Selectable = GetComponent<Selectable>();

        void OnDisable()
        {
            m_Down = false;
            m_Inside = false;
            m_FlashUntil = 0f;
            Refresh();
        }

        bool Interactable => m_Selectable == null || m_Selectable.IsInteractable();

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            m_Down = true;
            m_Inside = true;
            Refresh();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            m_Down = false;
            Refresh();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            m_Inside = true;
            Refresh();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            m_Inside = false;
            Refresh();
        }

        public void OnSubmit(BaseEventData eventData) => Flash();

        void Update()
        {
            // A flash runs out, and a held press lets go when the button stops being pressable (a click that blocks it).
            if (m_Shown || m_FlashUntil > 0f) Refresh();
        }

        void Refresh()
        {
            bool flashing = m_FlashUntil > 0f && Time.unscaledTime < m_FlashUntil;
            if (!flashing) m_FlashUntil = 0f;
            // A key press already did its work, so its flash shows even if that made the button unpressable.
            bool pressed = flashing || (m_Down && m_Inside && Interactable && isActiveAndEnabled);
            if (pressed == m_Shown) return;
            m_Shown = pressed;
            Changed?.Invoke();
        }
    }
}
