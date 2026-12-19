using System;
using System.Collections.Generic;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty
{
    /// <summary>The stars a puzzle level can give (one bit each).</summary>
    [Flags]
    public enum PuzzleStars
    {
        None = 0,
        /// <summary>Won the level's set (the tutorial: finished it).</summary>
        Cleared = 1,
        /// <summary>Won and met the level's <see cref="PuzzleLevel.secondStar"/> goal (it was "won fast" before 2026-12-09).</summary>
        Second = 2,
        /// <summary>Won and met the level's <see cref="PuzzleLevel.thirdStar"/> goal (it was "a clean run" before 2026-12-09).</summary>
        Third = 4,
        All = Cleared | Second | Third,
    }

    /// <summary>
    /// Puzzles progression (2026-12-05): which levels are done and unlocked, their stars, and which unlocks and stars the map
    /// has already celebrated (it plays each one once, the next time the map opens). Saved in PlayerPrefs "dp.puzzles.v1".
    /// <para>A preset level counts as done when its set is cleared in <see cref="ProgressStore"/> too, so sets won before the
    /// map existed stay won. The tutorial is done when its steps finish, or when it's skipped.</para>
    /// <para>Testing (Editor and development builds only): <see cref="DebugUnlockAll"/> opens every level without changing the
    /// saved progress; the Progression Tester window (Deck Party > Progression Tester) drives everything here.</para>
    /// </summary>
    public static class PuzzleProgress
    {
        const string Key = "dp.puzzles.v1";
        const string DebugKey = "dp.debug.puzzles";

        [Serializable]
        sealed class LevelRecord
        {
            public string id;
            public int stars;
            /// <summary>The stars the map has already shown popping in.</summary>
            public int shownStars;
            /// <summary>The earliest stream this level was won on (0 = never won).</summary>
            public int bestWin;
            public int plays;
            public int wins;
            /// <summary>The map has played this level's unlock (the path filling in, the lock breaking).</summary>
            public bool revealed;
            /// <summary>The tutorial was skipped rather than finished.</summary>
            public bool skipped;
            /// <summary>
            /// The streamer who last played this level, as StreamerType + 1 (0 = never played; 2026-12-06). The map's marker
            /// shows them while the level is selected.
            /// </summary>
            public int streamer;
        }

        [Serializable]
        sealed class Data
        {
            public List<LevelRecord> levels = new List<LevelRecord>();
            public string lastSelected;
            /// <summary>
            /// 2: the 2026-12-09 star goals. Random Mix's third star changed meaning (a clean run -> no risky viewer left), so
            /// one earned before is taken back once.
            /// </summary>
            public int revision;
        }

        const int DataRevision = 2;

        static Data s_Data;

        /// <summary>Anything changed (the map and the tester refresh).</summary>
        public static event Action Changed;

        static Data Store
        {
            get
            {
                if (s_Data != null) return s_Data;
                try
                {
                    var json = PlayerPrefs.GetString(Key, string.Empty);
                    s_Data = string.IsNullOrEmpty(json) ? new Data() : JsonUtility.FromJson<Data>(json);
                }
                catch (Exception)
                {
                    s_Data = null;
                }
                if (s_Data == null) s_Data = new Data();
                if (s_Data.revision < DataRevision) Migrate(s_Data);
                return s_Data;
            }
        }

        static void Migrate(Data data)
        {
            if (data.revision < 2)
            {
                foreach (var record in data.levels)
                {
                    if (record == null || record.id != "random_mix") continue;
                    record.stars &= ~(int)PuzzleStars.Third;
                    record.shownStars &= ~(int)PuzzleStars.Third;
                }
            }
            data.revision = DataRevision;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            s_Data = null;
            Changed = null;
        }

        /// <summary>Reads the saved progress again (the tester, after Play Mode wrote it).</summary>
        public static void Reload()
        {
            s_Data = null;
            Changed?.Invoke();
        }

        static PuzzleLibrary Library => PuzzleLibrary.Current;

        public static int Count => Library.Count;

        public static PuzzleLevel At(int index) => Library.At(index);

        static LevelRecord Find(string id, bool create)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (var record in Store.levels)
                if (record != null && record.id == id) return record;
            if (!create) return null;
            var made = new LevelRecord { id = id };
            Store.levels.Add(made);
            return made;
        }

        static LevelRecord Record(int index, bool create = false)
        {
            var level = At(index);
            return level != null ? Find(level.id, create) : null;
        }

        // ================================================================== reading

        /// <summary>The level is done: its set won (here or on the character set screen), or the tutorial finished or skipped.</summary>
        public static bool IsComplete(int index)
        {
            var level = At(index);
            if (level == null) return false;
            var record = Find(level.id, false);
            if (record != null && (record.stars & (int)PuzzleStars.Cleared) != 0) return true;
            if (level.tutorial) return record != null && record.skipped;
            return ProgressStore.IsCleared(level.scenarioId);
        }

        /// <summary>
        /// The level can be played: the first one always; the others once the one before is done. A level you've already
        /// beaten stays open even when a new level is put in before it (2026-12-09, second batch: Corporate Synergy went in
        /// before Copy That).
        /// </summary>
        public static bool IsUnlocked(int index)
        {
            if (index < 0 || index >= Count) return false;
            if (index == 0 || !Library.lockProgression || DebugUnlockAll) return true;
            return IsComplete(index - 1) || IsComplete(index);
        }

        /// <summary>Unlocked by the progression itself (not just by the testing switch).</summary>
        public static bool IsEarned(int index) =>
            index == 0 || !Library.lockProgression || (index > 0 && index < Count && (IsComplete(index - 1) || IsComplete(index)));

        public static PuzzleStars Stars(int index)
        {
            var record = Record(index);
            var stars = record != null ? (PuzzleStars)record.stars : PuzzleStars.None;
            // A set cleared before the map existed (or on the character set screen) has at least its first star.
            if (stars == PuzzleStars.None && IsComplete(index) && !IsSkipped(index)) stars = PuzzleStars.Cleared;
            return stars;
        }

        public static int StarCount(int index) => CountBits((int)Stars(index));

        /// <summary>Stars this level can give (the tutorial and the Custom Game have none; one for the win, one per star goal it has).</summary>
        public static int MaxStars(int index)
        {
            var level = At(index);
            if (level == null || level.tutorial || level.custom) return 0;
            return 1 + (level.secondStar != null && level.secondStar.IsSet ? 1 : 0) + (level.thirdStar != null && level.thirdStar.IsSet ? 1 : 0);
        }

        /// <summary>
        /// The star bit shown in a star slot (0 the win, then one per goal the level has): a level with only a third-star goal
        /// shows it in slot 1.
        /// </summary>
        public static PuzzleStars StarInSlot(int index, int slot)
        {
            if (slot <= 0) return PuzzleStars.Cleared;
            var level = At(index);
            bool second = level != null && level.secondStar != null && level.secondStar.IsSet;
            if (slot == 1) return second ? PuzzleStars.Second : PuzzleStars.Third;
            return PuzzleStars.Third;
        }

        /// <summary>The goal behind a star slot (null for slot 0, the win).</summary>
        public static PuzzleGoal GoalInSlot(int index, int slot)
        {
            var level = At(index);
            if (level == null || slot <= 0) return null;
            return StarInSlot(index, slot) == PuzzleStars.Second ? level.secondStar : level.thirdStar;
        }

        /// <summary>The level that plays this season's set (-1 when none), as <see cref="RecordSeason"/> finds it.</summary>
        public static int LevelOf(PlayerState s) => s == null ? -1 : Library.IndexOfScenario(s.ScenarioId);

        public static bool IsSkipped(int index)
        {
            var record = Record(index);
            return record != null && record.skipped && (record.stars & (int)PuzzleStars.Cleared) == 0;
        }

        public static int BestWin(int index) => Record(index)?.bestWin ?? 0;
        public static int Plays(int index) => Record(index)?.plays ?? 0;

        /// <summary>The streamer who last played this level, or false when nobody has yet (2026-12-06).</summary>
        public static bool TryLastStreamer(int index, out StreamerType streamer)
        {
            var record = Record(index);
            int stored = record != null ? record.streamer - 1 : -1;
            streamer = stored >= 0 ? (StreamerType)stored : StreamerType.None;
            return stored > 0 && StreamerCatalog.IsValid(streamer);
        }

        public static int TotalStars
        {
            get
            {
                int total = 0;
                for (int i = 0; i < Count; i++) total += StarCount(i);
                return total;
            }
        }

        public static int MaxTotalStars
        {
            get
            {
                int total = 0;
                for (int i = 0; i < Count; i++) total += MaxStars(i);
                return total;
            }
        }

        /// <summary>
        /// A level that counts toward "levels done" (the header's count, the Content Machine achievement): every level but the
        /// tutorial and the Custom Game (2026-12-18).
        /// </summary>
        public static bool CountsAsLevel(int index)
        {
            var level = At(index);
            return level != null && !level.tutorial && !level.custom;
        }

        /// <summary>Every level of an area is done (2026-12-18; the Custom Game doesn't count). False for an area with no levels.</summary>
        public static bool IsSectionComplete(int sectionIndex)
        {
            int levels = 0;
            for (int i = 0; i < Count; i++)
            {
                if (Library.SectionOfLevel(i) != sectionIndex || (At(i) != null && At(i).custom)) continue;
                levels++;
                if (!IsComplete(i)) return false;
            }
            return levels > 0;
        }

        /// <summary>Levels done (the tutorial included).</summary>
        public static int CompletedCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < Count; i++)
                    if (IsComplete(i)) count++;
                return count;
            }
        }

        /// <summary>The furthest level unlocked (where the map opens the first time).</summary>
        public static int FurthestUnlocked
        {
            get
            {
                int furthest = 0;
                for (int i = 0; i < Count; i++)
                    if (IsUnlocked(i)) furthest = i;
                return furthest;
            }
        }

        /// <summary>The level the map was last on (-1 when none).</summary>
        public static int LastSelected
        {
            get => Library.IndexOf(Store.lastSelected);
            set
            {
                var level = At(value);
                string id = level != null ? level.id : null;
                if (Store.lastSelected == id) return;
                Store.lastSelected = id;
                Persist(false);
            }
        }

        // ================================================================== map celebrations

        /// <summary>The map still has to play this level's unlock (it's unlocked by the progression and the map hasn't shown it).</summary>
        public static bool NeedsReveal(int index)
        {
            if (index <= 0 || !IsEarned(index)) return false;
            var record = Record(index);
            return record == null || !record.revealed;
        }

        public static void MarkRevealed(int index)
        {
            var record = Record(index, true);
            if (record == null || record.revealed) return;
            record.revealed = true;
            Persist(false);
        }

        /// <summary>Stars earned that the map hasn't shown popping in yet.</summary>
        public static PuzzleStars UnshownStars(int index)
        {
            var record = Record(index);
            int stars = (int)Stars(index);
            int shown = record != null ? record.shownStars : 0;
            return (PuzzleStars)(stars & ~shown);
        }

        public static void MarkStarsShown(int index)
        {
            var record = Record(index, true);
            if (record == null) return;
            int stars = (int)Stars(index);
            if (record.shownStars == stars) return;
            record.shownStars = stars;
            Persist(false);
        }

        /// <summary>
        /// First run of the map: levels already unlocked by older progress (sets cleared before the map existed) don't replay
        /// their unlock, and their stars count as shown.
        /// </summary>
        public static void AcknowledgeExisting()
        {
            bool changed = false;
            for (int i = 0; i < Count; i++)
            {
                var record = Record(i);
                if (record != null) continue;
                bool hadProgress = IsComplete(i) || (i > 0 && IsComplete(i - 1));
                if (!hadProgress) continue;
                record = Record(i, true);
                record.revealed = true;
                record.shownStars = (int)Stars(i);
                changed = true;
            }
            if (changed) Persist(false);
        }

        // ================================================================== recording

        /// <summary>
        /// A classic solo season ended (LocalGameSession records it): the level playing that set gets its stars. Wins on the
        /// character set screen count too (the same set, the same rules).
        /// </summary>
        public static void RecordSeason(PlayerState s)
        {
            if (s == null || s.IsEndless) return;
            int index = Library.IndexOfScenario(s.ScenarioId);
            var level = At(index);
            if (level == null) return;
            var record = Record(index, true);
            record.plays++;
            if (s.Phase == GamePhase.Victory)
            {
                record.wins++;
                // Growth since the last stream ended counts too (the feats are read straight from the season).
                SeasonFeats.NoteGrowth(s);
                // The Custom Game gives no stars (2026-12-18): a win still counts (its set is cleared in ProgressStore).
                if (level.custom)
                {
                    if (s.WinNight > 0 && (record.bestWin == 0 || s.WinNight < record.bestWin)) record.bestWin = s.WinNight;
                    Persist(true);
                    return;
                }
                int stars = (int)PuzzleStars.Cleared;
                if (level.secondStar != null && level.secondStar.IsSet && level.secondStar.MetBy(s)) stars |= (int)PuzzleStars.Second;
                if (level.thirdStar != null && level.thirdStar.IsSet && level.thirdStar.MetBy(s)) stars |= (int)PuzzleStars.Third;
                record.stars |= stars;
                if (s.WinNight > 0 && (record.bestWin == 0 || s.WinNight < record.bestWin)) record.bestWin = s.WinNight;
            }
            Persist(true);
        }

        /// <summary>
        /// A season of this level started (or carried on) with this streamer: the map's marker shows them on the level from now
        /// on (2026-12-06). The tutorial isn't noted (it's always The Student).
        /// </summary>
        public static void NoteStreamer(string levelId, StreamerType streamer)
        {
            if (string.IsNullOrEmpty(levelId) || streamer == StreamerType.None || !StreamerCatalog.IsValid(streamer)) return;
            var record = Find(levelId, true);
            int stored = (int)streamer + 1;
            if (record.streamer == stored) return;
            record.streamer = stored;
            Persist(false);
        }

        /// <summary>The tutorial's last step was reached: the level is done (and the next one opens).</summary>
        public static void CompleteTutorial()
        {
            int index = Library.IndexOf(PuzzleLibrary.TutorialId);
            if (index < 0) index = FirstTutorial();
            var record = Record(index, true);
            if (record == null) return;
            record.stars |= (int)PuzzleStars.Cleared;
            record.skipped = false;
            record.plays = Math.Max(1, record.plays);
            Persist(true);
            Achievements.SetStat(AchievementStat.TutorialsCompleted, Math.Max(1, Achievements.GetStat(AchievementStat.TutorialsCompleted)));
        }

        /// <summary>The tutorial was skipped (from the map or mid-tutorial): the next level opens, without the tutorial's star.</summary>
        public static void SkipTutorial()
        {
            int index = FirstTutorial();
            var record = Record(index, true);
            if (record == null || (record.stars & (int)PuzzleStars.Cleared) != 0) return;
            record.skipped = true;
            Persist(true);
        }

        public static int FirstTutorial()
        {
            for (int i = 0; i < Count; i++)
                if (At(i) != null && At(i).tutorial) return i;
            return -1;
        }

        // ================================================================== testing (the Progression Tester)

        /// <summary>
        /// Testing switch (Editor and development builds only, never in a release): every level unlocked, without touching the
        /// saved progress. Saved in PlayerPrefs "dp.debug.puzzles".
        /// </summary>
        public static bool DebugUnlockAll
        {
            get => TestingAllowed && PlayerPrefs.GetInt(DebugKey, 0) == 1;
            set
            {
                if (!TestingAllowed) return;
                PlayerPrefs.SetInt(DebugKey, value ? 1 : 0);
                PlayerPrefs.Save();
                Changed?.Invoke();
            }
        }

        public static bool TestingAllowed => Application.isEditor || Debug.isDebugBuild;

        /// <summary>Marks a level done or not (sets: also the character set's cleared mark), keeping or clearing its stars.</summary>
        public static void SetComplete(int index, bool complete)
        {
            var level = At(index);
            if (level == null) return;
            var record = Record(index, true);
            if (complete)
            {
                record.stars |= (int)PuzzleStars.Cleared;
                record.skipped = false;
            }
            else
            {
                record.stars = 0;
                record.shownStars = 0;
                record.skipped = false;
                record.bestWin = 0;
            }
            if (!level.tutorial) ProgressStore.SetCleared(level.scenarioId, complete);
            Persist(true);
        }

        public static void SetStars(int index, PuzzleStars stars)
        {
            var level = At(index);
            if (level == null) return;
            var record = Record(index, true);
            record.stars = (int)stars;
            if (stars != PuzzleStars.None) record.skipped = false;
            if (!level.tutorial) ProgressStore.SetCleared(level.scenarioId, (stars & PuzzleStars.Cleared) != 0);
            Persist(true);
        }

        /// <summary>The map plays this level's unlock (and its stars) again next time it opens.</summary>
        public static void ReplayCelebration(int index)
        {
            var record = Record(index, true);
            if (record == null) return;
            record.revealed = false;
            record.shownStars = 0;
            Persist(false);
        }

        /// <summary>Clears every level's record (and the preset sets' cleared marks).</summary>
        public static void ResetAll()
        {
            for (int i = 0; i < Count; i++)
            {
                var level = At(i);
                if (level != null && !level.tutorial) ProgressStore.SetCleared(level.scenarioId, false);
            }
            s_Data = new Data();
            Persist(true);
        }

        static void Persist(bool countAchievements)
        {
            try
            {
                PlayerPrefs.SetString(Key, JsonUtility.ToJson(Store));
                PlayerPrefs.Save();
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[DeckParty] Couldn't save the puzzle progress: " + exception.Message);
            }
            if (countAchievements) UpdateAchievementCounter();
            Changed?.Invoke();
        }

        /// <summary>
        /// Achievements: the number of puzzle levels done (the tutorial and the Custom Game not counted), and since 2026-12-18
        /// the stars earned, the levels with every star, and each area cleared (their counters only ever go up).
        /// </summary>
        static void UpdateAchievementCounter()
        {
            int cleared = 0, perfect = 0;
            for (int i = 0; i < Count; i++)
            {
                if (!CountsAsLevel(i)) continue;
                if (IsComplete(i)) cleared++;
                int max = MaxStars(i);
                if (max > 0 && StarCount(i) >= max) perfect++;
            }
            Achievements.ReportBest(AchievementStat.PuzzleLevelsCleared, cleared);
            Achievements.ReportBest(AchievementStat.PuzzleStars, TotalStars);
            Achievements.ReportBest(AchievementStat.PerfectPuzzleLevels, perfect);
            // Every star on the map (however many the Puzzle Library's levels give).
            int allStars = MaxTotalStars;
            if (allStars > 0 && TotalStars >= allStars) Achievements.ReportBest(AchievementStat.AllPuzzleStars, 1);
            for (int section = 0; section < Library.SectionCount; section++)
                if (IsSectionComplete(section)) Achievements.ReportBest(AchievementStat.PuzzleAreaCleared, 1, Library.Section(section).id);
            Achievements.Evaluate();
        }

        /// <summary>Counts what's already done once (achievements added after the progress was made; the runner calls it at start-up).</summary>
        public static void SyncAchievements() => UpdateAchievementCounter();

        static int CountBits(int value)
        {
            int count = 0;
            for (; value != 0; value &= value - 1) count++;
            return count;
        }
    }
}
