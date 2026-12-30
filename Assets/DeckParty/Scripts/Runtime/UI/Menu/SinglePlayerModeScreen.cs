using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>What a single-player season is (picked on <see cref="SinglePlayerModeScreen"/>).</summary>
    public enum SinglePlayerMode
    {
        /// <summary>
        /// The Campaign (the map of character-set levels; called "Puzzles" in code, shown as "Campaign" since 2026-12-30): win
        /// with 3 Trophies in one stream within 20 streams (2026-12-30; 4 in 25 before).
        /// </summary>
        Puzzles = 0,
        /// <summary>Last as many streams as you can; Trophies buy more streams and more shop viewers.</summary>
        Endless = 1,
        /// <summary>A season against a simple AI streamer: the first to win (3 Trophies within 20 streams since 2026-12-30) wins.</summary>
        VersusAi = 2,
        /// <summary>
        /// Couch Competitive (2026-11-17, picked on the multiplayer mode screen): two players on this computer, 1v1, taking
        /// turns. It shares the character set screen; the first to win wins.
        /// </summary>
        Couch = 3,
    }

    /// <summary>
    /// Single Player's first screen (2026-11-16): three big buttons, Puzzles (the character sets), Endless and Versus the
    /// AI. Each button's background and icon come from the UI Skin (Mode Button, Puzzles / Endless / Versus the AI icons).
    /// </summary>
    public sealed class SinglePlayerModeScreen : UIScreen
    {
        [SerializeField] internal Button puzzlesButton;
        [SerializeField] internal Button endlessButton;
        [SerializeField] internal Button versusButton;
        [SerializeField] internal Button backButton;
        [Tooltip("Optional: a line under the Endless button with your longest run.")]
        [SerializeField] internal TMP_Text endlessBestLabel;
        [Tooltip("Optional: a line under the Puzzles button with the character sets cleared.")]
        [SerializeField] internal TMP_Text puzzlesProgressLabel;
        [Tooltip("Retired 2026-12-30: the New Run button under the Endless card. Endless asks Continue or New Run in a pop-up " +
                 "instead; a button set here is hidden.")]
        [HideInInspector, SerializeField] internal Button endlessNewButton;

        MainMenuController m_Menu;

        public void Init(MainMenuController menu) => m_Menu = menu;

        void Awake()
        {
            puzzlesButton.onClick.AddListener(() => m_Menu.StartSinglePlayerMode(SinglePlayerMode.Puzzles));
            endlessButton.onClick.AddListener(EndlessPressed);
            versusButton.onClick.AddListener(() => m_Menu.StartSinglePlayerMode(SinglePlayerMode.VersusAi));
            // The New Run button under the Endless card is gone (2026-12-30): a scene that still has one hides it.
            if (endlessNewButton != null) endlessNewButton.gameObject.SetActive(false);
            PadDefaultFocus.Mark(puzzlesButton, 1);
            backButton.onClick.AddListener(() => m_Menu.ShowMain());
            Loc.Changed += () =>
            {
                if (IsVisible) OnShow();
            };
        }

        protected override void OnShow()
        {
            // An Endless run in progress (its own save, 2026-12-05): Endless asks whether to carry on with it or start another.
            bool inProgress = SaveSystem.TryLoad(SaveSlots.Endless, out var run, out _);
            if (endlessBestLabel != null)
                endlessBestLabel.text = inProgress
                    ? $"<color=#6BE38B>{Loc.Get("modes.endless_in_progress", ("night", run.Night), ("total", run.TotalNights))}</color>"
                    : ProgressStore.BestEndlessRun > 0
                        ? Loc.Get("modes.endless_best", "count", ProgressStore.BestEndlessRun)
                        : Loc.Get("modes.endless_none");
            if (puzzlesProgressLabel != null)
                // The puzzle map's progress (2026-12-05): levels done and stars.
                puzzlesProgressLabel.text = Loc.Get("modes.puzzles_map_progress", ("done", PuzzleProgress.CompletedCount), ("count", PuzzleProgress.Count),
                    ("stars", PuzzleProgress.TotalStars), ("max", PuzzleProgress.MaxTotalStars));
        }

        /// <summary>
        /// Endless: with a run in progress, a pop-up asks whether to carry on with it or start a new one (2026-12-30, replacing
        /// the New Run button under the card); with none, the character sets for a new run.
        /// </summary>
        void EndlessPressed()
        {
            if (ModalDialog.IsOpen) return;
            if (!SaveSystem.TryLoad(SaveSlots.Endless, out var run, out _))
            {
                m_Menu.StartSinglePlayerMode(SinglePlayerMode.Endless);
                return;
            }
            // Continue first, so Enter / the pad's confirm carries on; Cancel (Esc, Back) stays on this screen.
            ModalDialog.ShowChoice(Loc.Get("modes.endless_choice_title"),
                Loc.Get("modes.endless_choice_body", ("night", run.Night), ("total", run.TotalNights)),
                new[] { Loc.Get("menu.continue"), Loc.Get("modes.endless_new") },
                choice =>
                {
                    if (choice == 0) ContinueEndless();
                    else m_Menu.StartSinglePlayerMode(SinglePlayerMode.Endless);
                });
        }

        /// <summary>Carries on with the saved Endless run (if it vanished meanwhile, starts a new one instead).</summary>
        void ContinueEndless()
        {
            if (!SaveSystem.HasSave(SaveSlots.Endless))
            {
                m_Menu.StartSinglePlayerMode(SinglePlayerMode.Endless);
                return;
            }
            SceneFlow.StartSinglePlayer(new SinglePlayerLaunch { ContinueSave = true, SaveSlot = SaveSlots.Endless, Mode = GameMode.Endless });
        }

        void Update()
        {
            if (!IsVisible || InputHelper.IsTyping || ModalDialog.IsOpen) return;
            if (InputHelper.MenuPressed(HotKey.Escape)) m_Menu.ShowMain();
        }
    }
}
