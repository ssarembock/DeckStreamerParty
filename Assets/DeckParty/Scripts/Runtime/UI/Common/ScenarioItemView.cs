using System;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>Selectable scenario entry in the single-player list.</summary>
    public sealed class ScenarioItemView : MonoBehaviour
    {
        [SerializeField] internal Button button;
        [SerializeField] internal Image background;
        [SerializeField] internal TMP_Text titleLabel;
        [SerializeField] internal TMP_Text subtitleLabel;
        [SerializeField] internal GameObject clearedIcon;
        [SerializeField] internal GameObject selectedOutline;

        public int ScenarioId { get; private set; }
        public event Action<ScenarioItemView> Clicked;

        bool m_Hooked;

        void Awake() => Hook();

        void Hook()
        {
            if (m_Hooked) return;
            m_Hooked = true;
            button.onClick.AddListener(() => Clicked?.Invoke(this));
        }

        public void Bind(ScenarioDefinition scenario, bool cleared, string extra)
        {
            Hook();
            ScenarioId = scenario.Id;
            string tagline = ContentText.ScenarioTagline(scenario.Id);
            titleLabel.text = ContentText.ScenarioName(scenario.Id);
            subtitleLabel.text = string.IsNullOrEmpty(extra) ? tagline : tagline + "  -  " + extra;
            clearedIcon.SetActive(cleared);
        }

        public void SetSelected(bool selected)
        {
            selectedOutline.SetActive(selected);
            if (background != null) background.color = selected ? UIPalette.PanelAlt : UIPalette.Panel;
        }

        CanvasGroup m_Group;
        Image m_Padlock;
        TooltipTrigger m_Tooltip;

        /// <summary>
        /// A set not opened yet on the Puzzles map (2026-12-08, outside Puzzles): faded, a padlock on the right, "Locked" before
        /// its tagline, and a hover pop-up saying how to open it. It can still be clicked (the details say the same). Call after
        /// <see cref="Bind"/>.
        /// </summary>
        public void SetLocked(bool locked, Func<string> howToUnlock)
        {
            // TryGetComponent, not GetComponent ?? AddComponent: in the editor a missing component comes back as a fake null.
            if (m_Group == null && !TryGetComponent(out m_Group)) m_Group = gameObject.AddComponent<CanvasGroup>();
            m_Group.alpha = locked ? 0.55f : 1f;

            if (locked && m_Padlock == null)
            {
                m_Padlock = UiFactory.Image("Padlock", transform, Color.white, RuntimeSprites.Padlock);
                m_Padlock.raycastTarget = false;
                m_Padlock.preserveAspect = true;
                var rect = m_Padlock.rectTransform;
                rect.anchorMin = rect.anchorMax = new Vector2(1f, 0.5f);
                rect.pivot = new Vector2(1f, 0.5f);
                rect.sizeDelta = new Vector2(40f, 40f);
                rect.anchoredPosition = new Vector2(-18f, 0f);
            }
            if (m_Padlock != null)
            {
                m_Padlock.gameObject.SetActive(locked);
                if (titleLabel != null) m_Padlock.color = titleLabel.color;
            }
            if (locked)
            {
                // The cleared tick and the padlock would share the corner: a locked set can't have been cleared here anyway.
                clearedIcon.SetActive(false);
                subtitleLabel.text = GuestVisuals.Colored(Loc.Get("sets.locked"), UIPalette.Orange) + "  -  " + subtitleLabel.text;
            }

            if (m_Tooltip == null && locked && !TryGetComponent(out m_Tooltip)) m_Tooltip = gameObject.AddComponent<TooltipTrigger>();
            if (m_Tooltip != null)
            {
                m_Tooltip.enabled = locked;
                int id = ScenarioId;
                m_Tooltip.Provider = locked
                    ? () => TipText.Titled(ContentText.ScenarioName(id), Loc.Get("sets.locked")).Line(howToUnlock != null ? howToUnlock() : null)
                    : null;
            }
        }
    }
}
