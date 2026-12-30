using System;
using System.IO;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// The names of the single-player save slots (2026-12-05). Each way into a single-player season has its own save, so
    /// picking it again picks up where you left off: every Puzzles level, every Free Play set and the Endless run.
    /// Versus the AI, couch play and the tutorial aren't saved.
    /// </summary>
    public static class SaveSlots
    {
        public const string Endless = "endless";
        const string PuzzlePrefix = "puzzle_";
        const string FreePlayPrefix = "free_";

        /// <summary>A Puzzles level's save (by its <see cref="PuzzleLevel.id"/>).</summary>
        public static string Puzzle(string levelId) => PuzzlePrefix + Clean(levelId);

        /// <summary>A Free Play set's save (by its scenario id).</summary>
        public static string FreePlay(int scenarioId) => FreePlayPrefix + scenarioId;

        public static bool IsPuzzle(string slot) => slot != null && slot.StartsWith(PuzzlePrefix, StringComparison.Ordinal);

        /// <summary>The Puzzles level id a puzzle save belongs to (level ids are plain letters, digits and underscores), else null.</summary>
        public static string PuzzleLevelOf(string slot) => IsPuzzle(slot) ? slot.Substring(PuzzlePrefix.Length) : null;

        /// <summary>The save a launch plays into, or null when the season isn't saved (tutorial, Versus the AI, couch play).</summary>
        public static string ForLaunch(SinglePlayerLaunch launch, PlayerState state)
        {
            if (launch != null && (launch.Tutorial || launch.VersusAi || launch.Couch)) return null;
            if (state != null && ScenarioCatalog.IsTutorial(state.ScenarioId)) return null;
            if (launch != null && !string.IsNullOrEmpty(launch.SaveSlot)) return launch.SaveSlot;
            if (state != null && state.Mode == GameMode.Endless) return Endless;
            if (launch != null && !string.IsNullOrEmpty(launch.PuzzleLevel)) return Puzzle(launch.PuzzleLevel);
            return FreePlay(state != null ? state.ScenarioId : launch != null ? launch.ScenarioId : 0);
        }

        /// <summary>The slot an old single save (before 2026-12-05) moves into: its Endless run, its Puzzles level, else Free Play.</summary>
        internal static string ForLegacy(PlayerState state)
        {
            if (state.Mode == GameMode.Endless) return Endless;
            int level = PuzzleLibrary.Current.IndexOfScenario(state.ScenarioId);
            var entry = PuzzleLibrary.Current.At(level);
            return entry != null && !entry.tutorial ? Puzzle(entry.id) : FreePlay(state.ScenarioId);
        }

        static string Clean(string id)
        {
            if (string.IsNullOrEmpty(id)) return "none";
            var chars = id.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
                if (!char.IsLetterOrDigit(chars[i]) && chars[i] != '_' && chars[i] != '-') chars[i] = '_';
            return new string(chars);
        }
    }

    /// <summary>
    /// Single-player autosave, written after every action. One save per slot (<see cref="SaveSlots"/>): a Puzzles level, a
    /// Free Play set or the Endless run. The old single save (deckparty_save.json) moves into its slot the first time saves
    /// are read (2026-12-05).
    /// </summary>
    public static class SaveSystem
    {
        [Serializable]
        sealed class SaveEnvelope
        {
            public int version = 2;
            public string slot;
            public string venueChoice;
            public string state;
            public string savedAt;
        }

        static string LegacyPath => Path.Combine(Application.persistentDataPath, "deckparty_save.json");
        static string Folder => Path.Combine(Application.persistentDataPath, "saves");
        static string PathOf(string slot) => Path.Combine(Folder, slot + ".json");

        static bool s_Migrated;

        /// <summary>A save, not finished, is waiting in this slot.</summary>
        public static bool HasSave(string slot)
        {
            if (string.IsNullOrEmpty(slot)) return false;
            Migrate();
            return File.Exists(PathOf(slot)) && TryLoad(slot, out _, out _);
        }

        /// <summary>Any slot has a save (Settings > Delete saves).</summary>
        public static bool HasAnySave
        {
            get
            {
                Migrate();
                try
                {
                    return Directory.Exists(Folder) && Directory.GetFiles(Folder, "*.json").Length > 0;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        public static void Save(string slot, PlayerState state, string venueChoice)
        {
            if (string.IsNullOrEmpty(slot) || state == null) return;
            try
            {
                Migrate();
                Directory.CreateDirectory(Folder);
                var envelope = new SaveEnvelope
                {
                    slot = slot,
                    venueChoice = venueChoice,
                    state = Convert.ToBase64String(StateSerializer.Serialize(state)),
                    savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                };
                File.WriteAllText(PathOf(slot), JsonUtility.ToJson(envelope));
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[DeckParty] Could not write save '{slot}': {e.Message}");
            }
        }

        public static bool TryLoad(string slot, out PlayerState state, out string venueChoice)
        {
            state = null;
            venueChoice = AppSettings.VenueAuto;
            if (string.IsNullOrEmpty(slot)) return false;
            Migrate();
            if (!TryRead(PathOf(slot), out state, out venueChoice)) return false;
            if (SaveSlots.IsPuzzle(slot)) UpdatePuzzleRules(state);
            return true;
        }

        /// <summary>
        /// A Puzzles level saved before 2026-12-30 carries on with the new rules: 3 Trophies to win and 20 streams (or the
        /// stream it's on, if that's later, so it isn't over at once). Saved again with them at the next save.
        /// </summary>
        static void UpdatePuzzleRules(PlayerState state)
        {
            if (state == null || state.IsEndless) return;
            if (state.TrophiesToWin == GameRules.DiamondsToWin) state.TrophiesToWin = GameRules.PuzzleTrophiesToWin;
            if (state.TotalNights == GameRules.DefaultNights) state.TotalNights = Math.Max(GameRules.PuzzleStreams, state.Night);
        }

        static bool TryRead(string path, out PlayerState state, out string venueChoice)
        {
            state = null;
            venueChoice = AppSettings.VenueAuto;
            if (!File.Exists(path)) return false;
            try
            {
                var envelope = JsonUtility.FromJson<SaveEnvelope>(File.ReadAllText(path));
                if (envelope == null || string.IsNullOrEmpty(envelope.state)) return false;
                state = StateSerializer.Deserialize(Convert.FromBase64String(envelope.state));
                venueChoice = string.IsNullOrEmpty(envelope.venueChoice) ? AppSettings.VenueAuto : envelope.venueChoice;
                return !state.IsGameOver;
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[DeckParty] Save file unreadable, ignoring it: {e.Message}");
                return false;
            }
        }

        /// <summary>Short description of a slot's save ("Fate - Going Live - Stream 3/25"), or null.</summary>
        public static string Describe(string slot)
        {
            if (!TryLoad(slot, out var state, out _)) return null;
            string text = Loc.Get("menu.save_desc", ("set", ContentText.ScenarioName(state.ScenarioId)), ("night", state.Night), ("total", state.TotalNights));
            // An Endless run says so.
            if (state.IsEndless) text = Loc.Get("modes.endless") + " - " + text;
            return state.Streamer != StreamerType.None ? StreamerVisuals.Name(state.Streamer) + " - " + text : text;
        }

        /// <summary>When the slot was last saved (DateTime.MinValue without a save).</summary>
        public static DateTime LastSaved(string slot)
        {
            if (string.IsNullOrEmpty(slot)) return DateTime.MinValue;
            Migrate();
            try
            {
                string path = PathOf(slot);
                return File.Exists(path) ? File.GetLastWriteTime(path) : DateTime.MinValue;
            }
            catch (Exception)
            {
                return DateTime.MinValue;
            }
        }

        public static void Delete(string slot)
        {
            if (string.IsNullOrEmpty(slot)) return;
            try
            {
                Migrate();
                string path = PathOf(slot);
                if (File.Exists(path)) File.Delete(path);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[DeckParty] Could not delete save '{slot}': {e.Message}");
            }
        }

        /// <summary>Every slot's save (Settings > Delete saves), the old single save too.</summary>
        public static void DeleteAll()
        {
            try
            {
                if (File.Exists(LegacyPath)) File.Delete(LegacyPath);
                if (!Directory.Exists(Folder)) return;
                foreach (var file in Directory.GetFiles(Folder, "*.json")) File.Delete(file);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[DeckParty] Could not delete the saves: {e.Message}");
            }
        }

        /// <summary>The old single save moves into the slot it belongs to (once; a slot that already has a save keeps it).</summary>
        static void Migrate()
        {
            if (s_Migrated) return;
            s_Migrated = true;
            try
            {
                if (!File.Exists(LegacyPath)) return;
                if (TryRead(LegacyPath, out var state, out var venue))
                {
                    string slot = SaveSlots.ForLegacy(state);
                    if (!File.Exists(PathOf(slot))) Save(slot, state, venue);
                }
                File.Delete(LegacyPath);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[DeckParty] Could not move the old save: {e.Message}");
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_Migrated = false;
    }
}
