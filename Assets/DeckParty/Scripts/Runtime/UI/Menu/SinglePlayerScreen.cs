using System.Collections.Generic;
using System.Text;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// The character set screen: pick a set (its viewers show on the right as the shop's cards, hover one for its details),
    /// then Start. The streamers are picked after Start. Used by Puzzles, Endless, Versus the AI and Couch Competitive (the
    /// mode line says which).
    /// <para>The last entry is the Custom Set (2026-11-29): clicking it (or Edit Set) opens <see cref="CustomSetView"/>, the
    /// grid of every viewer card where the player clicks cards in or out. The set is saved between runs.</para>
    /// </summary>
    public sealed class SinglePlayerScreen : UIScreen
    {
        [SerializeField] internal RectTransform scenarioList;
        [SerializeField] internal ScenarioItemView scenarioItemPrefab;
        [SerializeField] internal TMP_Text titleLabel;
        [SerializeField] internal TMP_Text taglineLabel;
        [SerializeField] internal TMP_Text descriptionLabel;
        [SerializeField] internal TMP_Text progressLabel;
        [SerializeField] internal TMP_Text shopHeader;
        [Tooltip("The set's viewers: a grid of the shop's cards (2026-11-29). Scenes built before had a list of rows here; it " +
                 "becomes a grid at runtime.")]
        [SerializeField] internal RectTransform shopList;
        [Tooltip("Rows for the set's viewers, only used when no card prefab is known (a scene from before the menu knew the built-in card).")]
        [SerializeField] internal GuestRowView guestRowPrefab;
        [Tooltip("Custom Set only: opens the Custom Set pop-up. Optional (scenes built before 2026-11-29 get a copy of Back).")]
        [SerializeField] internal Button editSetButton;
        [Tooltip("Stream setups are no longer picked (2026-11-17): scenes built before still have these, hidden.")]
        [SerializeField] internal OptionSelector venueSelector;
        [SerializeField] internal Image venuePreview;
        [SerializeField] internal TMP_Text venueDescription;
        [SerializeField] internal Button startButton;
        [Tooltip("Restart (2026-12-05): shown beside Start while the set has a season in progress (Start then says Continue). " +
                 "Scenes built before get a copy of Back.")]
        [SerializeField] internal Button restartButton;
        [SerializeField] internal Button backButton;

        MainMenuController m_Menu;
        readonly List<ScenarioItemView> m_Items = new List<ScenarioItemView>();
        readonly List<GuestRowView> m_Rows = new List<GuestRowView>();
        readonly List<CollectionCard> m_Cards = new List<CollectionCard>();
        int m_Selected = -1;
        /// <summary>The custom set's viewers (the saved set, loaded as the screen opens).</summary>
        List<GuestType> m_Custom;

        public void Init(MainMenuController menu) => m_Menu = menu;

        /// <summary>Puzzles (the usual character sets), Endless, Versus the AI or Couch Competitive (picked on a mode screen).</summary>
        public SinglePlayerMode Mode { get; set; }

        /// <summary>
        /// The puzzle map's Free Play (2026-12-05): Back goes back to the map, and so does the season when it ends.
        /// </summary>
        public bool FreePlay { get; set; }

        /// <summary>
        /// Free Play, Endless, Versus the AI and Couch Competitive only play the sets reached on the Puzzles map (2026-12-08,
        /// <see cref="SetUnlocks"/>). Every set is listed; the others show locked, with how to open them.
        /// </summary>
        bool Gated => FreePlay || Mode != SinglePlayerMode.Puzzles;

        bool Locked(int scenarioId) => Gated && !SetUnlocks.IsUnlocked(scenarioId);

        /// <summary>The first set that isn't locked (Going Live once the tutorial is done), for a screen opening on a locked one.</summary>
        int FirstOpen(int wanted)
        {
            if (!Locked(wanted)) return wanted;
            foreach (var scenario in ScenarioCatalog.All)
                if (!Locked(scenario.Id)) return scenario.Id;
            return wanted;
        }

        void Awake()
        {
            startButton.onClick.AddListener(StartOrContinue);
            backButton.onClick.AddListener(() => m_Menu.ShowCharacterSetsBack());
            HideStreamSetup();
            EnsureEditButton();
            EnsureRestartButton();
            PadDefaultFocus.Mark(startButton, 1);
            Loc.Changed += () =>
            {
                if (IsVisible) OnShow();
            };
            UISkin.SkinChanged += OnSkinChanged;
        }

        protected override void OnDestroy()
        {
            UISkin.SkinChanged -= OnSkinChanged;
            base.OnDestroy();
        }

        void OnSkinChanged()
        {
            if (IsVisible && m_Selected >= 0) Select(m_Selected);
        }

        /// <summary>The stream setup picker of older scenes (its preview and description) stays hidden.</summary>
        void HideStreamSetup()
        {
            if (venueSelector != null) venueSelector.gameObject.SetActive(false);
            if (venuePreview != null) venuePreview.gameObject.SetActive(false);
            if (venueDescription != null) venueDescription.gameObject.SetActive(false);
        }

        protected override void OnShow()
        {
            m_Custom = CustomSetStore.Load();
            BuildScenarioList();
            HideStreamSetup();
            // The screen opens on a set it can play (a locked one can still be clicked to see how to open it).
            Select(FirstOpen(m_Selected >= 0 ? m_Selected : AppSettings.LastScenario));
        }

        protected override void OnHide() => CustomSetView.Cancel();

        void BuildScenarioList()
        {
            if (m_Items.Count == 0)
            {
                foreach (var scenario in ScenarioCatalog.All)
                {
                    var item = Instantiate(scenarioItemPrefab, scenarioList);
                    item.gameObject.SetActive(true);
                    item.Clicked += view => OnScenarioClicked(view.ScenarioId);
                    m_Items.Add(item);
                }
            }

            for (int i = 0; i < m_Items.Count; i++)
            {
                var scenario = ScenarioCatalog.All[i];
                m_Items[i].gameObject.SetActive(true);
                // The buttons show each set's name and tagline only (2026-11-21: no "streak" note); the streak is in the
                // details. The custom set says how many viewers it has, and is never "cleared" (it doesn't count).
                string extra = scenario.IsCustom && m_Custom != null ? Loc.Get("single.custom_count", "count", m_Custom.Count) : null;
                m_Items[i].Bind(scenario, !scenario.IsCustom && ProgressStore.IsCleared(scenario.Id), extra);
                int id = scenario.Id;
                m_Items[i].SetLocked(Locked(id), () => SetUnlocks.HowToUnlock(id));
            }
        }

        /// <summary>A set in the list was clicked: shown on the right. The Custom Set also opens its pop-up (once it's open).</summary>
        void OnScenarioClicked(int scenarioId)
        {
            Select(scenarioId);
            if (scenarioId == ScenarioCatalog.CustomScenarioId && !Locked(scenarioId)) EditCustomSet();
        }

        void EditCustomSet()
        {
            CustomSetView.Edit(m_Custom, set =>
            {
                m_Custom = set;
                BuildScenarioList();
                Select(ScenarioCatalog.CustomScenarioId);
            });
        }

        void Select(int scenarioId)
        {
            var scenario = ScenarioCatalog.Get(scenarioId);
            m_Selected = scenario.Id;
            bool locked = Locked(scenario.Id);
            foreach (var item in m_Items) item.SetSelected(item.ScenarioId == m_Selected);

            titleLabel.text = ContentText.ScenarioName(scenario.Id);
            taglineLabel.text = ContentText.ScenarioTagline(scenario.Id);
            descriptionLabel.text = ContentText.ScenarioDescription(scenario.Id);

            var progress = new StringBuilder();
            if (Mode == SinglePlayerMode.Endless)
            {
                // Endless: no win, so no cleared marks or streaks; the longest run instead.
                progress.Append($"<color=#3DDBD9>{Loc.Get("single.endless_mode")}</color>    ");
                progress.Append(ProgressStore.BestEndlessRun > 0 ? Loc.Get("modes.endless_best", "count", ProgressStore.BestEndlessRun) : Loc.Get("modes.endless_none"));
            }
            else if (Mode == SinglePlayerMode.VersusAi)
            {
                // The rival's streamer is picked after Start, with yours.
                progress.Append($"<color=#FF4F8B>{Loc.Get("modes.versus")}</color>    ");
                progress.Append(Loc.Get("single.versus_record", "wins", ProgressStore.VersusWins, "losses", ProgressStore.VersusLosses));
            }
            else if (Mode == SinglePlayerMode.Couch)
            {
                // Two players on this computer: both streamers are picked after Start.
                progress.Append($"<color=#6BE38B>{Loc.Get("modes.couch")}</color>    ");
                progress.Append(Loc.Get("single.couch_line"));
            }
            // Streaks are gone (2026-12-05): Random Mix is cleared or not, like the preset sets.
            else if (scenario.IsPreset || scenario.IsRandom) progress.Append(ProgressStore.IsCleared(scenario.Id) ? $"<color=#6BE38B>{Loc.Get("single.cleared")}</color>" : $"<color=#B9AED6>{Loc.Get("single.not_cleared")}</color>");
            else if (scenario.IsCustom) progress.Append($"<color=#B9AED6>{Loc.Get("single.custom_progress")}</color>");
            else progress.Append($"<color=#B9AED6>{Loc.Get("single.sandbox")}</color>");
            progress.Append("    ").Append(Loc.Get(Mode == SinglePlayerMode.Endless ? "single.endless_streams" : "single.nights", "count",
                Mode == SinglePlayerMode.Couch ? GameRules.CompetitiveStreams : GameRules.DefaultNights));
            // The streamer is picked last, after Start (like a fighting game), so it isn't shown here.
            // A season in progress for this choice (its own save, 2026-12-05): Start says Continue, and Restart shows.
            string saved = locked ? null : SaveSystem.Describe(SlotFor(scenario.Id));
            if (saved != null) progress.Append('\n').Append($"<color=#6BE38B>{Loc.Get("single.in_progress", "save", saved)}</color>");
            // Not reached on the Puzzles map yet (2026-12-08): how to open it, and no Start.
            if (locked) progress.Append('\n').Append($"<color=#FFA24A>{Loc.Get("sets.locked_line", "how", SetUnlocks.HowToUnlock(scenario.Id) ?? string.Empty)}</color>");
            progressLabel.text = progress.ToString();
            ShowSaveButtons(saved != null);
            startButton.interactable = !locked;

            if (editSetButton != null) editSetButton.gameObject.SetActive(scenario.IsCustom && !locked);
            if (scenario.IsRandom)
            {
                // A fresh random set each time: nothing to show yet.
                shopHeader.text = Loc.Get("single.random_set");
                ShowViewers(null);
                return;
            }

            var shop = scenario.IsCustom ? CustomSets.Sanitise(m_Custom) : ScenarioCatalog.BuildShop(scenario.Id, 1);
            shopHeader.text = Loc.Get("single.set_header", "count", shop.Count);
            ShowViewers(shop);
        }

        // ------------------------------------------------------------------ the set's viewers (2026-11-29: cards)

        /// <summary>
        /// The set's viewers as the shop's cards (UI Skin > Shop > Card prefab, or the built-in one) in a scrolling grid,
        /// with the 3D hover tilt and the hover pop-up. With no card prefab known, the old rows.
        /// </summary>
        void ShowViewers(List<GuestType> shop)
        {
            int count = shop != null ? shop.Count : 0;
            bool cards = OwnedCards.Available;
            foreach (var row in m_Rows) row.gameObject.SetActive(false);
            if (!cards)
            {
                foreach (var card in m_Cards) if (card != null) card.gameObject.SetActive(false);
                for (int i = 0; i < count; i++)
                {
                    if (i >= m_Rows.Count) m_Rows.Add(Instantiate(guestRowPrefab, shopList));
                    var row = m_Rows[i];
                    row.gameObject.SetActive(true);
                    row.Bind(shop[i], false);
                }
                return;
            }

            PrepareGrid();
            OwnedCards.DropStale(m_Cards);
            for (int i = 0; i < count; i++)
            {
                if (i >= m_Cards.Count)
                {
                    var made = CollectionCard.Create(shopList);
                    if (made == null) break;
                    m_Cards.Add(made);
                }
                var card = m_Cards[i];
                card.transform.SetSiblingIndex(i);
                card.ShowType(shop[i], false);
            }
            for (int i = count; i < m_Cards.Count; i++) m_Cards[i].gameObject.SetActive(false);

            var scroll = shopList.GetComponentInParent<ScrollRect>();
            if (scroll != null) scroll.verticalNormalizedPosition = 1f;
        }

        /// <summary>The grid's cell size and spacing from UI Skin > Custom set pop-up (scenes built before had a list here).</summary>
        void PrepareGrid()
        {
            if (shopList == null) return;
            // A list of rows in a scene built before 2026-11-29: a grid now (only one layout group fits on an object).
            if (shopList.TryGetComponent<VerticalLayoutGroup>(out var rows)) DestroyImmediate(rows);
            if (!shopList.TryGetComponent<GridLayoutGroup>(out var grid)) grid = shopList.gameObject.AddComponent<GridLayoutGroup>();
            var look = CustomSetLook.OrDefault;
            float spacing = Mathf.Max(8f, look.previewSpacing);
            grid.cellSize = OwnedCards.Size(Mathf.Max(60f, look.previewCardWidth));
            grid.spacing = new Vector2(spacing, spacing);
            int pad = Mathf.RoundToInt(spacing * 0.6f);
            grid.padding = new RectOffset(pad, pad, pad, pad);
            grid.childAlignment = TextAnchor.UpperCenter;
            grid.constraint = GridLayoutGroup.Constraint.Flexible;
            if (!shopList.TryGetComponent<ContentSizeFitter>(out var fit)) fit = shopList.gameObject.AddComponent<ContentSizeFitter>();
            fit.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        /// <summary>
        /// Edit Set (Custom Set only), beside the viewers' header. Scenes built before 2026-11-29 have none: it's a copy of
        /// the Back button, put there.
        /// </summary>
        void EnsureEditButton()
        {
            if (editSetButton == null && backButton != null && shopHeader != null)
            {
                var copy = Instantiate(backButton.gameObject, shopHeader.transform.parent, false);
                copy.name = "EditSet";
                foreach (var label in copy.GetComponentsInChildren<LocalizedLabel>(true)) DestroyImmediate(label);
                foreach (var shortcut in copy.GetComponentsInChildren<PadShortcut>(true)) DestroyImmediate(shortcut);
                editSetButton = copy.GetComponent<Button>();
                editSetButton.onClick = new Button.ButtonClickedEvent();
                var rect = (RectTransform)copy.transform;
                var header = shopHeader.rectTransform;
                rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
                rect.pivot = new Vector2(1f, 0.5f);
                rect.sizeDelta = new Vector2(220f, 50f);
                rect.anchoredPosition = new Vector2(header.offsetMax.x, header.offsetMax.y - header.rect.height * 0.5f);
                var text = copy.GetComponentInChildren<TMP_Text>(true);
                if (text != null)
                {
                    text.enableAutoSizing = true;
                    text.fontSizeMin = 14f;
                    text.fontSizeMax = 24f;
                    text.gameObject.AddComponent<LocalizedLabel>().SetKey("single.edit_set");
                }
                // Room for the button: the header text stops before it.
                header.offsetMax = new Vector2(header.offsetMax.x - 236f, header.offsetMax.y);
            }
            if (editSetButton == null) return;
            editSetButton.onClick.AddListener(EditCustomSet);
            editSetButton.gameObject.SetActive(false);
        }

        // ------------------------------------------------------------------ saves (2026-12-05: one per set in Free Play)

        /// <summary>
        /// The save a set carries on with here: its Free Play save. Endless has one run (continued straight from the mode
        /// screen, so this screen only starts new ones); Versus the AI and couch play aren't saved.
        /// </summary>
        string SlotFor(int scenarioId) => Mode == SinglePlayerMode.Puzzles ? SaveSlots.FreePlay(scenarioId) : null;

        /// <summary>Start says Continue while the set has a season in progress, with Restart beside it.</summary>
        void ShowSaveButtons(bool inProgress)
        {
            var label = startButton.GetComponentInChildren<LocalizedLabel>(true);
            if (label != null) label.SetKey(inProgress ? "single.continue" : "single.start");
            else
            {
                var text = startButton.GetComponentInChildren<TMP_Text>(true);
                if (text != null) text.text = Loc.Get(inProgress ? "single.continue" : "single.start");
            }
            if (restartButton != null) restartButton.gameObject.SetActive(inProgress);
        }

        /// <summary>Restart beside Start. Scenes built before 2026-12-05 have none: it's a copy of Back, put there.</summary>
        void EnsureRestartButton()
        {
            if (restartButton == null && backButton != null && startButton != null)
            {
                var copy = Instantiate(backButton.gameObject, startButton.transform.parent, false);
                copy.name = "Restart";
                foreach (var label in copy.GetComponentsInChildren<LocalizedLabel>(true)) DestroyImmediate(label);
                foreach (var shortcut in copy.GetComponentsInChildren<PadShortcut>(true)) DestroyImmediate(shortcut);
                restartButton = copy.GetComponent<Button>();
                restartButton.onClick = new Button.ButtonClickedEvent();
                var rect = (RectTransform)copy.transform;
                var start = (RectTransform)startButton.transform;
                rect.anchorMin = rect.anchorMax = start.anchorMin;
                rect.pivot = start.pivot;
                rect.sizeDelta = new Vector2(260f, start.sizeDelta.y);
                rect.anchoredPosition = start.anchoredPosition - new Vector2(start.sizeDelta.x * start.pivot.x + 16f + rect.sizeDelta.x * (1f - rect.pivot.x), 0f);
                var text = copy.GetComponentInChildren<TMP_Text>(true);
                if (text != null) text.gameObject.AddComponent<LocalizedLabel>().SetKey("single.restart");
            }
            if (restartButton == null) return;
            restartButton.onClick.AddListener(AskRestart);
            restartButton.gameObject.SetActive(false);
        }

        /// <summary>Start, or Continue the set's season in progress.</summary>
        void StartOrContinue()
        {
            if (RefuseLocked()) return;
            string slot = SlotFor(m_Selected);
            if (slot != null && SaveSystem.HasSave(slot))
            {
                AppSettings.LastScenario = m_Selected;
                var level = PuzzleLibrary.Current.At(PuzzleLibrary.Current.IndexOfScenario(m_Selected));
                SceneFlow.StartSinglePlayer(new SinglePlayerLaunch
                {
                    ContinueSave = true,
                    SaveSlot = slot,
                    ScenarioId = m_Selected,
                    Mode = GameMode.Classic,
                    // Free Play ends back on the map, counting for its level if it is one.
                    PuzzleLevel = !FreePlay ? null : level != null ? level.id : PuzzleLibrary.FreePlayId,
                });
                return;
            }
            StartSeason();
        }

        /// <summary>Restart: a new season of the set, in place of the one in progress (replaced once the new one starts).</summary>
        void AskRestart()
        {
            if (ModalDialog.IsOpen) return;
            // Random Mix (2026-12-09): starting over ends a win streak, and the dialog says so.
            ModalDialog.Show(Loc.Get("single.restart_title"),
                Loc.Get("single.restart_body", "set", $"<b>{ContentText.ScenarioName(m_Selected)}</b>") + ProgressStore.RestartStreakWarning(m_Selected),
                StartSeason, Loc.Get("single.restart"), Loc.Get("common.cancel"));
        }

        /// <summary>A locked set can't start (a pad press or a key can reach Start even while it's greyed out): says why.</summary>
        bool RefuseLocked()
        {
            if (!Locked(m_Selected)) return false;
            ToastView.Show(Loc.Get("sets.locked_line", "how", SetUnlocks.HowToUnlock(m_Selected) ?? string.Empty), ToastKind.Warning);
            AudioService.Play(Sfx.Error);
            return true;
        }

        void StartSeason()
        {
            if (RefuseLocked()) return;
            bool custom = m_Selected == ScenarioCatalog.CustomScenarioId;
            var launch = new SinglePlayerLaunch
            {
                ScenarioId = m_Selected,
                Seed = (uint)Random.Range(1, int.MaxValue),
                // Stream setups aren't picked any more: the game uses the streamer's own setup, or the default.
                VenueChoice = AppSettings.VenueAuto,
                // The streamers are picked next (after Start), last thing before the season.
                Mode = Mode == SinglePlayerMode.Endless ? GameMode.Endless : GameMode.Classic,
                VersusAi = Mode == SinglePlayerMode.VersusAi,
                Couch = Mode == SinglePlayerMode.Couch,
                CustomSet = custom ? CustomSets.Sanitise(m_Custom) : null,
            };
            // Free Play: the season counts for its level on the map (if it is one), and ends back on the map.
            if (FreePlay && Mode == SinglePlayerMode.Puzzles)
            {
                var level = PuzzleLibrary.Current.At(PuzzleLibrary.Current.IndexOfScenario(m_Selected));
                launch.PuzzleLevel = level != null ? level.id : PuzzleLibrary.FreePlayId;
            }
            AppSettings.LastScenario = m_Selected;
            // The custom set played is the one the pop-up opens on next time.
            if (custom) CustomSetStore.Save(launch.CustomSet);

            // Versus the AI and couch play aren't saved, so every season in progress stays where it is.
            if (launch.VersusAi || launch.Couch)
            {
                m_Menu.PickStreamersAndStart(launch);
                return;
            }

            // Each choice saves into its own slot (2026-12-05): Free Play per set, Endless one run.
            launch.SaveSlot = launch.Mode == GameMode.Endless ? SaveSlots.Endless : SlotFor(m_Selected);
            // A new Endless run replaces the one in progress: ask first.
            if (launch.Mode == GameMode.Endless && SaveSystem.HasSave(SaveSlots.Endless))
            {
                ModalDialog.Show(Loc.Get("single.replace_endless_title"), Loc.Get("single.replace_endless_body", "save", SaveSystem.Describe(SaveSlots.Endless)),
                    () => m_Menu.PickStreamersAndStart(launch), Loc.Get("single.start_new"));
                return;
            }
            m_Menu.PickStreamersAndStart(launch);
        }
    }
}
