using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Greys out a whole card (2026-11-27): every picture and text in it (images, texts and their inline icons, animated
    /// portraits) is multiplied by one tint, each following its own shape. Icons that stick out past the card's border grey
    /// out with it, and nothing outside the card does, unlike a rectangular veil laid over the top.
    /// <para>It tints through each graphic's CanvasRenderer (the same channel a button's colour tint uses), so colours that
    /// scripts or the UI Skin set on the graphics are left alone and come back exactly when the card is available again.
    /// Parts that must keep their colour (the red price, the sold-out stamp) are skipped, and so is anything under a
    /// <see cref="GreyOutIgnore"/> marker.</para>
    /// <para>Every part stays fully solid (2026-12-30, user request): the tint's alpha darkens the colours instead of making
    /// them see-through, because a see-through icon on top of the card showed the card's art through it (each part fades
    /// on its own, so whatever lies under it shows). On the game's dark pages that looks the same as the faded tint did.</para>
    /// Added to shop cards at runtime by <see cref="ShopItemView"/>; you don't need to add it to your card prefab.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CardGreyOut : MonoBehaviour
    {
        /// <summary>The built-in grey: a soft cool grey, a little darker for its alpha (see <see cref="Solid"/>).</summary>
        public static readonly Color DefaultTint = new Color(0.58f, 0.58f, 0.62f, 0.9f);

        /// <summary>
        /// The tint as it's applied: fully opaque, its alpha turned into darkness (alpha 0.9 = 10% darker), so no part of the
        /// card turns see-through and the icons on top hide what's under them.
        /// </summary>
        public static Color Solid(Color tint)
        {
            float a = Mathf.Clamp01(tint.a);
            return new Color(tint.r * a, tint.g * a, tint.b * a, 1f);
        }

        [Tooltip("Seconds the tint takes to come and go.")]
        public float fadeSeconds = 0.12f;

        readonly List<Object> m_Skipped = new List<Object>();
        readonly List<Graphic> m_Graphics = new List<Graphic>();
        bool m_On;
        bool m_Applied;
        Color m_Tint = DefaultTint;

        /// <summary>The card's grey-out (added once), skipping <paramref name="keepColour"/> parts (and their children).</summary>
        public static CardGreyOut On(GameObject card, params Object[] keepColour)
        {
            if (!card.TryGetComponent<CardGreyOut>(out var greyOut)) greyOut = card.AddComponent<CardGreyOut>();
            greyOut.m_Skipped.Clear();
            foreach (var part in keepColour)
                if (part != null) greyOut.m_Skipped.Add(part);
            return greyOut;
        }

        public bool IsGreyedOut => m_On;

        /// <summary>Greys the card out (or back to normal). Collected again every time: texts make new icon meshes as they change.</summary>
        public void Set(bool on, Color tint)
        {
            bool changed = on != m_On || tint != m_Tint;
            m_On = on;
            m_Tint = tint;
            // Nothing to undo on a card that was never greyed out.
            if (!on && !m_Applied) return;
            Collect();
            var target = on ? Solid(tint) : Color.white;
            bool instant = !changed || !isActiveAndEnabled || fadeSeconds <= 0f;
            foreach (var graphic in m_Graphics)
                if (graphic != null) graphic.CrossFadeColor(target, instant ? 0f : fadeSeconds, true, true);
            m_Applied = on;
        }

        void OnEnable()
        {
            // A card switched back on keeps its look (CrossFadeColor tweens stop while it's off).
            if (m_Applied) Set(m_On, m_Tint);
        }

        void Collect()
        {
            m_Graphics.Clear();
            GetComponentsInChildren(true, m_Graphics);
            for (int i = m_Graphics.Count - 1; i >= 0; i--)
                if (Skipped(m_Graphics[i].transform)) m_Graphics.RemoveAt(i);
        }

        bool Skipped(Transform t)
        {
            for (var current = t; current != null; current = current.parent)
            {
                if (current.TryGetComponent<GreyOutIgnore>(out _)) return true;
                foreach (var part in m_Skipped)
                {
                    if (part == null) continue;
                    var go = part is GameObject g ? g : part is Component c ? c.gameObject : null;
                    if (go != null && go.transform == current) return true;
                }
                if (current == transform) break;
            }
            return false;
        }
    }
}
