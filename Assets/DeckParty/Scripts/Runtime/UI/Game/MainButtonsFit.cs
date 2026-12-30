using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// Keeps the stream's two main buttons, Add Viewer and End the Stream, in proportion with the Stream Chat window
    /// (2026-12-30, user request). They're built for the window as wide as it is next to multiplayer's side panel (the
    /// Players / emotes column): there their size and the gap between them are as designed. In single player that column is
    /// gone and the window is about 350 px wider, so their width and how far they sit from the middle grow by the same
    /// factor as the window, and they keep the same share of it. Their height and the band they sit in stay as built.
    /// <para>Added at runtime by <see cref="PartyControlsView"/> (no Rebuild needed). Whenever the side panel shows (online,
    /// couch play, Versus the AI) the factor is exactly 1 and the buttons keep their built size and place.</para>
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public sealed class MainButtonsFit : MonoBehaviour
    {
        /// <summary>
        /// Never more than this much wider than built (a safety cap). The single-player factor is about 1.3: the chat window
        /// is about 1,150 px wide next to the side panel and about 1,500 px without it.
        /// </summary>
        const float MaxFactor = 1.6f;

        RectTransform m_Row;
        ContentFrame m_Frame;
        RectTransform[] m_Buttons;
        Vector2[] m_BuiltPosition;
        Vector2[] m_BuiltSize;
        float m_Factor = 1f;

        /// <summary>How much wider than built the buttons are drawn right now (1 = as built).</summary>
        public float Factor => m_Factor;

        /// <summary>
        /// The fit on <paramref name="row"/> (the band holding the buttons), added if it has none. The buttons' places and sizes
        /// right now are taken as the built ones, so call it before anything moves them.
        /// </summary>
        public static MainButtonsFit Ensure(RectTransform row, params RectTransform[] buttons)
        {
            if (row == null || buttons == null) return null;
            if (!row.TryGetComponent<MainButtonsFit>(out var fit)) fit = row.gameObject.AddComponent<MainButtonsFit>();
            fit.Capture(buttons);
            return fit;
        }

        void Capture(RectTransform[] buttons)
        {
            if (m_Buttons != null) return;
            m_Row = (RectTransform)transform;
            m_Buttons = buttons;
            m_BuiltPosition = new Vector2[buttons.Length];
            m_BuiltSize = new Vector2[buttons.Length];
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i] == null) continue;
                m_BuiltPosition[i] = buttons[i].anchoredPosition;
                m_BuiltSize[i] = buttons[i].sizeDelta;
            }
        }

        void OnEnable() => m_Frame = GetComponentInParent<ContentFrame>(true);

        void OnDisable() => Place(1f);

        /// <summary>
        /// After every layout change of the frame (it moves the side panel in its Update), so the buttons follow in the same
        /// frame.
        /// </summary>
        void LateUpdate()
        {
            if (m_Buttons == null || m_Row == null) return;
            float factor = WantedFactor();
            if (Mathf.Abs(factor - m_Factor) < 0.0005f) return;
            Place(factor);
        }

        /// <summary>
        /// The window's width over the width it has next to the side panel: 1 while the panel shows, more while it's gone.
        /// </summary>
        float WantedFactor()
        {
            if (m_Frame == null || m_Frame.SideShown) return 1f;
            float width = m_Row.rect.width;
            float extra = m_Frame.SideSpace;
            // A window resized to nothing (zero or NaN sizes): keep the built layout.
            if (!(width > 1f) || !(extra > 0f) || !(width - extra > 1f)) return 1f;
            return Mathf.Clamp(width / (width - extra), 1f, MaxFactor);
        }

        void Place(float factor)
        {
            m_Factor = factor;
            if (m_Buttons == null) return;
            for (int i = 0; i < m_Buttons.Length; i++)
            {
                var button = m_Buttons[i];
                if (button == null) continue;
                // Horizontal only: the width and the distance from the middle (so the gap between the buttons grows too).
                var position = new Vector2(m_BuiltPosition[i].x * factor, m_BuiltPosition[i].y);
                var size = new Vector2(m_BuiltSize[i].x * factor, m_BuiltSize[i].y);
                if (button.anchoredPosition != position) button.anchoredPosition = position;
                if (button.sizeDelta != size) button.sizeDelta = size;
            }
        }
    }
}
