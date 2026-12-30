using DeckParty.Core;
using DeckParty.UI;
using UnityEditor;
using UnityEngine;

namespace DeckParty.EditorTools
{
    /// <summary>
    /// The Progression Tester's Puzzles page (2026-12-05, Deck Party > Puzzle Progression Tester): the level progression of
    /// Single Player > Puzzles.
    /// <list type="bullet">
    /// <item><b>Unlock every level</b>: a testing switch (Editor / development builds) that opens every level without touching
    /// the saved progress. <b>Progression lock</b> is the Puzzle Library's own setting (off = every level open for everyone).</item>
    /// <item>Per level: its state, its stars (click one to toggle it), Complete / Not done, Replay unlock (the map plays its
    /// unlock and stars again next time), and Simulate win, which reports a won season through the same code as the game.</item>
    /// <item>Play Mode: open the map, start the tutorial.</item>
    /// </list>
    /// </summary>
    internal sealed partial class AchievementsTesterWindow
    {
        bool m_ShowPuzzleSwitches = true;
        bool m_ShowPuzzleLevels = true;
        bool m_ShowPuzzlePlay = true;
        bool m_ShowPuzzleStreak = true;
        int m_SimulateStream = 12;
        bool m_SimulateClean = true;
        bool m_SimulateFeats = true;

        void DrawPuzzlesPage()
        {
            string mode = Application.isPlaying
                ? "<b>Play Mode</b>: changes apply straight away (an open map shows them)."
                : "<b>Edit Mode</b>: changes are saved to this PC's progress and used the next time you press Play.";
            EditorGUILayout.LabelField(mode + " Puzzle progress is local (PlayerPrefs dp.puzzles.v1).", m_Wrap);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Select Puzzle Library"))
                {
                    var library = DeckPartyAssets.EnsurePuzzleLibrary();
                    AssetDatabase.SaveAssets();
                    Selection.activeObject = library;
                    EditorGUIUtility.PingObject(library);
                }
                if (GUILayout.Button("Select UI Skin (Puzzles map, Tutorial)"))
                {
                    var db = AssetDatabase.LoadAssetAtPath<GameDatabase>(DeckPartyPaths.Database);
                    if (db != null && db.skin != null)
                    {
                        Selection.activeObject = db.skin;
                        EditorGUIUtility.PingObject(db.skin);
                    }
                }
                if (GUILayout.Button("Refresh", GUILayout.Width(80))) ReloadFromDisk();
            }
            if (AssetDatabase.LoadAssetAtPath<PuzzleLibrary>(DeckPartyPaths.PuzzleLibrary) == null)
                EditorGUILayout.HelpBox("There's no Puzzle Library asset yet: the game uses the built-in levels (the tutorial, eight puzzle sets, " +
                                        "Random Mix). Select Puzzle Library (or run Build Everything) to create it and edit the levels.", MessageType.Info);

            Section(ref m_ShowPuzzleSwitches, "Unlocks", DrawPuzzleSwitches);
            Section(ref m_ShowPuzzleLevels, $"Levels ({PuzzleProgress.CompletedCount}/{PuzzleProgress.Count} done, " +
                                            $"{PuzzleProgress.TotalStars}/{PuzzleProgress.MaxTotalStars} stars)", DrawPuzzleLevels);
            Section(ref m_ShowPuzzleStreak, $"Random Mix win streak ({ProgressStore.RandomStreak}, best {ProgressStore.BestRandomStreak})", DrawPuzzleStreak);
            Section(ref m_ShowPuzzlePlay, "Play Mode", DrawPuzzlePlay);

            EditorGUILayout.Space(10);
            if (GUILayout.Button("Reset all puzzle progress on this PC") &&
                EditorUtility.DisplayDialog("Reset puzzle progress?",
                    "Clears every level's stars, plays and unlocks (and the puzzle sets' cleared marks) on this PC. Only the tutorial stays open.",
                    "Reset", "Cancel"))
            {
                PuzzleProgress.ResetAll();
            }
            if (GUILayout.Button(new GUIContent($"Show every puzzle tip again ({PuzzleTipsStore.HiddenCount} hidden with Never Show This Again)",
                    "Clears PlayerPrefs dp.tips.never.v1: every level's intro and context tips show again.")))
                PuzzleTipsStore.ResetAll();
        }

        void DrawPuzzleSwitches()
        {
            EditorGUI.BeginChangeCheck();
            bool all = EditorGUILayout.ToggleLeft(new GUIContent("Unlock every level (testing)",
                "Opens every level on the map without changing the saved progress. Editor and development builds only."), PuzzleProgress.DebugUnlockAll);
            if (EditorGUI.EndChangeCheck()) PuzzleProgress.DebugUnlockAll = all;

            var library = AssetDatabase.LoadAssetAtPath<PuzzleLibrary>(DeckPartyPaths.PuzzleLibrary);
            using (new EditorGUI.DisabledScope(library == null))
            {
                EditorGUI.BeginChangeCheck();
                bool locked = EditorGUILayout.ToggleLeft(new GUIContent("Progression lock (Puzzle Library: each level needs the one before it)",
                    "The game's real setting, saved in the Puzzle Library asset: untick to open every level for every player."),
                    library != null ? library.lockProgression : PuzzleLibrary.Current.lockProgression);
                if (EditorGUI.EndChangeCheck() && library != null)
                {
                    Undo.RecordObject(library, "Progression lock");
                    library.lockProgression = locked;
                    EditorUtility.SetDirty(library);
                    AssetDatabase.SaveAssets();
                    PuzzleLibrary.ClearCache();
                    PuzzleProgress.Reload();
                }
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(new GUIContent("Complete every level", "Every level done with all its stars (the map plays the new ones).")))
                    for (int i = 0; i < PuzzleProgress.Count; i++)
                    {
                        var level = PuzzleProgress.At(i);
                        if (level == null) continue;
                        if (level.tutorial) PuzzleProgress.CompleteTutorial();
                        else PuzzleProgress.SetStars(i, AllStarsOf(level));
                    }
                if (GUILayout.Button(new GUIContent("Mark everything as seen", "The map won't replay any unlock or star: it shows the progress as it is.")))
                    for (int i = 0; i < PuzzleProgress.Count; i++)
                    {
                        PuzzleProgress.MarkStarsShown(i);
                        PuzzleProgress.MarkRevealed(i);
                    }
            }
        }

        /// <summary>
        /// The Random Mix win streak (2026-12-09) shown on the map's Random Mix card: wins and losses without playing, and
        /// the roll the map plays for a change it hasn't shown yet.
        /// </summary>
        void DrawPuzzleStreak()
        {
            EditorGUILayout.LabelField("Random Mix seasons won in a row (Puzzles or Free Play), shown on the map's Random Mix card with " +
                                       "your best. A loss ends it, and so does starting over a Random Mix season still in progress. A " +
                                       "streak the map hasn't shown yet rolls (up one win at a time, or down to 0) the next time the card " +
                                       "shows. Simulate win on the Random Mix level above also counts.", m_Wrap);
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(new GUIContent("Win (+1)", "One more Random Mix win in a row: the card rolls the count up.")))
                    ProgressStore.SetRandomStreak(ProgressStore.RandomStreak + 1, false);
                if (GUILayout.Button(new GUIContent("Win 3 in a row", "Three more wins: the card rolls up three steps.")))
                    ProgressStore.SetRandomStreak(ProgressStore.RandomStreak + 3, false);
                if (GUILayout.Button(new GUIContent("Lose", "A loss: the streak ends (the card shivers and drops to 0).")))
                    ProgressStore.SetRandomStreak(0, false);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(new GUIContent("Replay the roll", "The card rolls from 0 up to the current streak again (the best shows its " +
                                                                       "old value until the count passes it).")))
                    ProgressStore.SetRandomStreakShown(0, ProgressStore.BestRandomStreak > ProgressStore.RandomStreak ? ProgressStore.BestRandomStreak : 0);
                if (GUILayout.Button(new GUIContent("Reset best", "The best streak back to the current one.")))
                    ProgressStore.ResetBestRandomStreak();
                EditorGUI.BeginChangeCheck();
                int set = EditorGUILayout.IntField(new GUIContent("Set streak", "Sets the streak at once (no roll)."), ProgressStore.RandomStreak);
                if (EditorGUI.EndChangeCheck()) ProgressStore.SetRandomStreak(set, true);
            }
        }

        static PuzzleStars AllStarsOf(PuzzleLevel level)
        {
            var stars = PuzzleStars.Cleared;
            if (level.secondStar != null && level.secondStar.IsSet) stars |= PuzzleStars.Second;
            if (level.thirdStar != null && level.thirdStar.IsSet) stars |= PuzzleStars.Third;
            return stars;
        }

        void DrawPuzzleLevels()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                m_SimulateStream = EditorGUILayout.IntSlider(new GUIContent("Simulated win on stream", "Simulate win reports a season won on this stream."), m_SimulateStream, 1, GameRules.PuzzleStreams);
                m_SimulateClean = EditorGUILayout.ToggleLeft(new GUIContent("never Deplatformed / Server Down", "Simulate win with a clean run."), m_SimulateClean, GUILayout.Width(220));
                m_SimulateFeats = EditorGUILayout.ToggleLeft(new GUIContent("level's feats done",
                    "Simulate win also meets the level's themed star goals (copies in a stream, kicks, inheritances...)."), m_SimulateFeats, GUILayout.Width(140));
            }
            EditorGUILayout.Space(4);

            for (int i = 0; i < PuzzleProgress.Count; i++)
            {
                var level = PuzzleProgress.At(i);
                if (level == null) continue;
                using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        bool open = PuzzleProgress.IsUnlocked(i);
                        bool earned = PuzzleProgress.IsEarned(i);
                        StateLabel(open);
                        string name = level.tutorial ? "Tutorial" : ScenarioCatalog.Get(level.scenarioId).Name;
                        string why = open && !earned ? "  (open by the testing switch / lock off)" : string.Empty;
                        EditorGUILayout.LabelField($"{i}. {name}  ({level.id}, set {level.scenarioId}){(level.bonus ? "  BONUS" : string.Empty)}{why}", EditorStyles.boldLabel);
                        bool complete = PuzzleProgress.IsComplete(i);
                        var previous = GUI.color;
                        GUI.color = complete ? new Color(0.55f, 1f, 0.6f) : Color.white;
                        GUILayout.Label(complete ? (PuzzleProgress.IsSkipped(i) && PuzzleProgress.StarCount(i) == 0 ? "SKIPPED" : "DONE") : "not done",
                            EditorStyles.miniButton, GUILayout.Width(70));
                        GUI.color = previous;
                    }

                    using (new EditorGUILayout.HorizontalScope())
                    {
                        if (level.tutorial)
                        {
                            if (GUILayout.Button("Complete")) PuzzleProgress.CompleteTutorial();
                            if (GUILayout.Button("Skip")) PuzzleProgress.SkipTutorial();
                            if (GUILayout.Button("Not done")) PuzzleProgress.SetComplete(i, false);
                        }
                        else
                        {
                            DrawStarToggle(i, PuzzleStars.Cleared, "Clear");
                            if (level.secondStar != null && level.secondStar.IsSet) DrawStarToggle(i, PuzzleStars.Second, level.secondStar.Summary());
                            if (level.thirdStar != null && level.thirdStar.IsSet) DrawStarToggle(i, PuzzleStars.Third, level.thirdStar.Summary());
                            if (GUILayout.Button(new GUIContent("All stars", "Done with every star."), GUILayout.Width(70))) PuzzleProgress.SetStars(i, AllStarsOf(level));
                            if (GUILayout.Button(new GUIContent("Not done", "No stars, not done (and the set's cleared mark goes)."), GUILayout.Width(70))) PuzzleProgress.SetComplete(i, false);
                            if (GUILayout.Button(new GUIContent("Simulate win", "Reports a won season on this level's set exactly as the game does (stars, best win, plays, achievements)."), GUILayout.Width(95)))
                                SimulateWin(level);
                        }
                        if (GUILayout.Button(new GUIContent("Replay unlock", "The map plays this level's unlock and stars again the next time it opens."), GUILayout.Width(95)))
                            PuzzleProgress.ReplayCelebration(i);
                    }

                    string info = $"Stars {PuzzleProgress.StarCount(i)}/{PuzzleProgress.MaxStars(i)}   Plays {PuzzleProgress.Plays(i)}";
                    if (PuzzleProgress.BestWin(i) > 0) info += $"   Best win: stream {PuzzleProgress.BestWin(i)}";
                    if (PuzzleProgress.NeedsReveal(i)) info += "   (unlock not shown on the map yet)";
                    if (PuzzleProgress.UnshownStars(i) != PuzzleStars.None) info += "   (new stars not shown yet)";
                    EditorGUILayout.LabelField(info, EditorStyles.miniLabel);
                }
            }
        }

        static void DrawStarToggle(int index, PuzzleStars star, string label)
        {
            var stars = PuzzleProgress.Stars(index);
            bool on = (stars & star) != 0;
            EditorGUI.BeginChangeCheck();
            bool now = GUILayout.Toggle(on, (on ? "★ " : "☆ ") + label, EditorStyles.miniButton, GUILayout.MinWidth(80));
            if (!EditorGUI.EndChangeCheck()) return;
            stars = now ? stars | star : stars & ~star;
            // A star needs the level cleared; un-clearing drops the others.
            if (now && star != PuzzleStars.Cleared) stars |= PuzzleStars.Cleared;
            if (!now && star == PuzzleStars.Cleared) stars = PuzzleStars.None;
            PuzzleProgress.SetStars(index, stars);
        }

        /// <summary>A won season on the level's set, through PuzzleProgress.RecordSeason like the game's own end of season.</summary>
        void SimulateWin(PuzzleLevel level)
        {
            var state = PartyEngine.CreateGame(level.scenarioId, 12345u, GameRules.PuzzleStreams, StreamerType.Fate, trophiesToWin: GameRules.PuzzleTrophiesToWin);
            state.Phase = GamePhase.Victory;
            state.Night = m_SimulateStream;
            state.WinNight = m_SimulateStream;
            state.Raids = m_SimulateClean ? 0 : 1;
            state.FireMarshals = m_SimulateClean ? 0 : 1;
            // Without the feats, the starting Audience's risky Ineffective Trolls stay (Random Mix's "no risky viewer" fails),
            // and the Influence ran short once (Corporate Synergy's "never miss payroll" fails).
            if (!m_SimulateFeats) SeasonFeats.Add(state, SeasonFeat.InfluenceShortfalls);
            if (m_SimulateFeats)
            {
                SimulateFeat(state, level.secondStar);
                SimulateFeat(state, level.thirdStar);
            }
            ProgressStore.RecordSeason(level.scenarioId, true);
            PuzzleProgress.RecordSeason(state);
            Achievements.ReportGameFinished(false, false);
        }

        /// <summary>Writes the feat a star goal reads into a simulated season, as if it had been pulled off.</summary>
        static void SimulateFeat(PlayerState state, PuzzleGoal goal)
        {
            if (goal == null) return;
            int need = Mathf.Max(1, goal.target);
            switch (goal.kind)
            {
                case PuzzleGoalKind.CopiesInStream: SeasonFeats.Raise(state, SeasonFeat.MostCopiesScored, need, (int)goal.viewer); break;
                case PuzzleGoalKind.CashReached: SeasonFeats.Raise(state, SeasonFeat.TopCash, need, (int)goal.viewer); break;
                case PuzzleGoalKind.InfluenceReached: SeasonFeats.Raise(state, SeasonFeat.TopInfluence, need, (int)goal.viewer); break;
                case PuzzleGoalKind.EarlyRetirements: SeasonFeats.Raise(state, SeasonFeat.EarlyRetirements, need); break;
                case PuzzleGoalKind.SameHeir: SeasonFeats.Raise(state, SeasonFeat.MostInheritances, need); break;
                case PuzzleGoalKind.LurkerStreams: SeasonFeats.Raise(state, SeasonFeat.LurkerStreams, need); break;
                case PuzzleGoalKind.KicksInStream: SeasonFeats.Raise(state, SeasonFeat.MostKicks, need); break;
                case PuzzleGoalKind.InfluenceHeld: SeasonFeats.Raise(state, SeasonFeat.MostInfluenceHeld, need); break;
                case PuzzleGoalKind.PermanentCopiesInStream: SeasonFeats.Raise(state, SeasonFeat.MostPermanentCopies, need); break;
                case PuzzleGoalKind.NoRiskyAudience: state.Rolodex.RemoveAll(g => g.BaseInfo.Trouble); break;
                case PuzzleGoalKind.NeverDeplatformed: state.Raids = 0; break;
                case PuzzleGoalKind.NeverServerDown: state.FireMarshals = 0; break;
                case PuzzleGoalKind.CleanRun: state.Raids = state.FireMarshals = 0; break;
                case PuzzleGoalKind.CommunityMaxed:
                {
                    int points = goal.target > 0 ? goal.target : Mathf.Max(1, Communities.MaxPoints(goal.community));
                    SeasonFeats.Raise(state, SeasonFeat.MostCommunityPoints, points, (int)goal.community);
                    break;
                }
                case PuzzleGoalKind.NeverShortOfInfluence: state.Feats.Remove(SeasonFeats.Key(SeasonFeat.InfluenceShortfalls)); break;
            }
        }

        void DrawPuzzlePlay()
        {
            if (!Application.isPlaying)
            {
                EditorGUILayout.LabelField("Enter Play Mode (the MainMenu scene) to open the map or start the tutorial from here.", m_Wrap);
                return;
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Open the Puzzles map"))
                {
                    var menu = Object.FindAnyObjectByType<MainMenuController>();
                    if (menu != null) menu.ShowPuzzleMap();
                    else SceneFlow.GoToPuzzleMap();
                }
                if (GUILayout.Button("Start the tutorial"))
                {
                    SceneFlow.StartSinglePlayer(new SinglePlayerLaunch
                    {
                        Tutorial = true,
                        PuzzleLevel = PuzzleLibrary.TutorialId,
                        ScenarioId = ScenarioCatalog.TutorialScenarioId,
                        Seed = ScenarioCatalog.TutorialSeed,
                        Streamer = (byte)StreamerType.Fate,
                        Mode = GameMode.Classic,
                    });
                }
            }
        }
    }
}
