using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// In-game menu: audio and motion, display and language, Resume and Quit. Since 2026-11-21 there are no quick rules
    /// (they're in How to Play), the Activity Log option only shows in online games (the log is multiplayer-only), and the
    /// quit button only says "Save &amp; Quit" when the game is actually saved (single player and Endless).
    /// </summary>
    public sealed class PauseMenuView : MonoBehaviour
    {
        [SerializeField] internal GameObject root;
        [SerializeField] internal TMP_Text titleLabel;
        [SerializeField] internal Button resumeButton;
        [SerializeField] internal OptionSelector venueSelector;
        [SerializeField] internal Slider masterSlider;
        [SerializeField] internal Slider musicSlider;
        [SerializeField] internal Slider sfxSlider;
        [SerializeField] internal ToggleSwitch fastAnimationsToggle;
        [SerializeField] internal DisplaySettingsView display;
        [Tooltip("Scenes built before 2026-11-21 only: the Quick Rules column (hidden now).")]
        [SerializeField] internal TMP_Text rulesText;
        [SerializeField] internal Button quitButton;
        [SerializeField] internal TMP_Text quitLabel;

        public event Action QuitClicked;
        public event Action<string> VenueChosen;
        public event Action<bool> OpenChanged;

        string m_VenueChoice;
        bool m_Multiplayer;
        bool m_Saved;

        public bool IsOpen => root.activeSelf;

        void Awake()
        {
            resumeButton.onClick.AddListener(Close);
            PadDefaultFocus.Mark(resumeButton, 50);
            quitButton.onClick.AddListener(() => QuitClicked?.Invoke());
            masterSlider.onValueChanged.AddListener(v => AppSettings.MasterVolume = v);
            musicSlider.onValueChanged.AddListener(v => AppSettings.MusicVolume = v);
            sfxSlider.onValueChanged.AddListener(v => AppSettings.SfxVolume = v);
            fastAnimationsToggle.Changed += v => AppSettings.FastAnimations = v;
            // Stream setups are no longer picked (2026-11-17): scenes built before still have the selector, hidden.
            if (venueSelector != null) venueSelector.gameObject.SetActive(false);
            // The Quick Rules column is gone (2026-11-21): scenes built before hide it until the next Rebuild.
            if (rulesText != null && rulesText.transform.parent != null) rulesText.transform.parent.gameObject.SetActive(false);
            Loc.Changed += OnLanguageChanged;
            root.SetActive(false);
        }

        void OnDestroy() => Loc.Changed -= OnLanguageChanged;

        void OnLanguageChanged()
        {
            if (IsOpen) Fill();
        }

        /// <param name="multiplayer">An online game (the menu says the game keeps running, and Quit leaves the match).</param>
        /// <param name="saved">The game is autosaved (single player and Endless), so quitting keeps it to continue later.</param>
        public void Open(string venueChoice, bool multiplayer, bool saved)
        {
            m_VenueChoice = venueChoice;
            m_Multiplayer = multiplayer;
            m_Saved = saved && !multiplayer;
            Fill();

            masterSlider.SetValueWithoutNotify(AppSettings.MasterVolume);
            musicSlider.SetValueWithoutNotify(AppSettings.MusicVolume);
            sfxSlider.SetValueWithoutNotify(AppSettings.SfxVolume);
            fastAnimationsToggle.Value = AppSettings.FastAnimations;

            root.SetActive(true);
            root.transform.SetAsLastSibling();
            if (display != null)
            {
                display.Refresh();
                // The Activity log is a multiplayer panel: no option for it in single player.
                display.SetActivityLogShown(multiplayer);
            }
            UITween.PopIn(this, root.transform, 0.2f, 0f, 0.9f);
            OpenChanged?.Invoke(true);
        }

        void Fill()
        {
            titleLabel.text = m_Multiplayer ? Loc.Get("pause.title_mp") + $"  <size=60%><color=#B9AED6>{Loc.Get("pause.keeps_running")}</color></size>" : Loc.Get("pause.title");
            // Online: Leave Game. Saved games (single player, Endless): Save & Quit. Everything else (Couch Competitive,
            // Versus the AI) isn't saved, so just Quit.
            quitLabel.text = Loc.Get(m_Multiplayer ? "pause.leave" : m_Saved ? "pause.save_quit" : "pause.quit");
        }

        public void Close()
        {
            if (!root.activeSelf) return;
            root.SetActive(false);
            AppSettings.Save();
            OpenChanged?.Invoke(false);
        }
    }
}
