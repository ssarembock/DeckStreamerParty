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
        /// The Campaign (the map of character-set levels; called "Puzzles" in code, shown as "Campaign" since 2026-12-31): win
        /// with 3 Trophies in one stream within 20 streams (2026-12-30; 4 in 25 before).
        /// </summary>
        Puzzles = 0,
        /// <summary>Last as many streams as you can; Trophies buy more streams and more shop viewers.</summary>
        Endless = 1,
        /// <summary>A season against a simple AI streamer: the first to win (3 Trophies within 20 streams since 2026-12-31) wins.</summary>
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
        [Tooltip("New Run (2026-12-05), under the Endless card while a run is in progress (Endless then carries on with it). " +
                 "Optional: made at runtime from a copy of Back when empty.")]
        [SerializeField] internal Button endlessNewButton;

        MainMenuController m_Menu;

        public void Init(MainMenuController menu) => m_Menu = menu;

        void Awake()
        {
            puzzlesButton.onClick.AddListener(() => m_Menu.StartSinglePlayerMode(SinglePlayerMode.Puzzles));
            endlessButton.onClick.AddListener(EndlessPressed);
            versusButton.onClick.AddListener(() => m_Menu.StartSinglePlayerMode(SinglePlayerMode.VersusAi));
            EnsureNewRunButton();
            PadDefaultFocus.Mark(puzzlesButton, 1);
            backButton.onClick.AddListener(() => m_Menu.ShowMain());
            Loc.Changed += () =>
            {
                if (IsVisible) OnShow();
            };
        }

        protected override void OnShow()
        {
            // An Endless run in progress (its own save, 2026-12-05): Endless carries on with it, New Run starts another.
            bool inProgress = SaveSystem.TryLoad(SaveSlots.Endless, out var run, out _);
            if (endlessBestLabel != null)
                endlessBestLabel.text = inProgress
                    ? $"<color=#6BE38B>{Loc.Get("modes.endless_in_progress", ("night", run.Night), ("total", run.TotalNights))}</color>"
                    : ProgressStore.BestEndlessRun > 0
                        ? Loc.Get("modes.endless_best", "count", ProgressStore.BestEndlessRun)
                        : Loc.Get("modes.endless_none");
            if (endlessNewButton != null) endlessNewButton.gameObject.SetActive(inProgress);
            if (puzzlesProgressLabel != null)
                // The puzzle map's progress (2026-12-05): levels done and stars.
                puzzlesProgressLabel.text = Loc.Get("modes.puzzles_map_progress", ("done", PuzzleProgress.CompletedCount), ("count", PuzzleProgress.Count),
                    ("stars", PuzzleProgress.TotalStars), ("max", PuzzleProgress.MaxTotalStars));
        }

        /// <summary>Endless: carries on with the run in progress, else the character sets for a new one.</summary>
        void EndlessPressed()
        {
            if (SaveSystem.HasSave(SaveSlots.Endless))
            {
                SceneFlow.StartSinglePlayer(new SinglePlayerLaunch { ContinueSave = true, SaveSlot = SaveSlots.Endless, Mode = GameMode.Endless });
                return;
            }
            m_Menu.StartSinglePlayerMode(SinglePlayerMode.Endless);
        }

        /// <summary>
        /// New Run under the Endless card (a child of it, so it follows the card's layout). Scenes built before 2026-12-05 have
        /// none: it's a copy of Back.
        /// </summary>
        void EnsureNewRunButton()
        {
            if (endlessNewButton == null && backButton != null && endlessButton != null)
            {
                var copy = Instantiate(backButton.gameObject, endlessButton.transform, false);
                copy.name = "NewRun";
                foreach (var label in copy.GetComponentsInChildren<LocalizedLabel>(true)) DestroyImmediate(label);
                foreach (var shortcut in copy.GetComponentsInChildren<PadShortcut>(true)) DestroyImmediate(shortcut);
                foreach (var focus in copy.GetComponentsInChildren<PadDefaultFocus>(true)) DestroyImmediate(focus);
                var layout = copy.GetComponent<LayoutElement>();
                if (layout != null) layout.ignoreLayout = true;
                endlessNewButton = copy.GetComponent<Button>();
                endlessNewButton.onClick = new Button.ButtonClickedEvent();
                var rect = (RectTransform)copy.transform;
                rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
                rect.pivot = new Vector2(0.5f, 1f);
                rect.sizeDelta = new Vector2(260f, 70f);
                rect.anchoredPosition = new Vector2(0f, -18f);
                rect.localScale = Vector3.one;
                var text = copy.GetComponentInChildren<TMP_Text>(true);
                if (text != null)
                {
                    text.enableAutoSizing = true;
                    text.fontSizeMin = 16f;
                    text.fontSizeMax = 26f;
                    text.gameObject.AddComponent<LocalizedLabel>().SetKey("modes.endless_new");
                }
            }
            if (endlessNewButton == null) return;
            endlessNewButton.onClick.AddListener(() => m_Menu.StartSinglePlayerMode(SinglePlayerMode.Endless));
            endlessNewButton.gameObject.SetActive(false);
        }

        void Update()
        {
            if (!IsVisible || InputHelper.IsTyping || ModalDialog.IsOpen) return;
            if (InputHelper.MenuPressed(HotKey.Escape)) m_Menu.ShowMain();
        }
    }
}
