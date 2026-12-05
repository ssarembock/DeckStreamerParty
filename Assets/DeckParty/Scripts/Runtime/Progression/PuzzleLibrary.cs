using System;
using System.Collections.Generic;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty
{
    /// <summary>One level on the Puzzles map (2026-12-05). The level's rules are its character set's; this adds where it sits on
    /// the map, its picture and its star goals.</summary>
    [Serializable]
    public sealed class PuzzleLevel
    {
        [Tooltip("Stable id (lower case, underscores). Saved in players' progress: never change it once players have it.")]
        public string id = "new_level";
        [Tooltip("The character set this level plays (0-4 the preset sets, 5 Random Mix, 8 the tutorial's own set).")]
        public int scenarioId;
        [Tooltip("The guided tutorial: the steps explain the game while you play, the level is done when they finish, and it can " +
                 "be skipped. No stars.")]
        public bool tutorial;
        [Tooltip("A bonus level: shown with a star badge on the map. It still unlocks in order like the others.")]
        public bool bonus;
        [Tooltip("Optional picture for the level's card on the map (empty: the set's Trophy viewers' pictures).")]
        public Sprite preview;
        [Tooltip("Optional colour for the level's node and card stripe (unticked: the map's accent colour, or gold for a bonus level).")]
        public OptionalColour colour = new OptionalColour(new Color(1f, 0.42f, 0.71f));
        [Tooltip("Where the level's node sits on the map, from (0, 0) bottom left to (1, 1) top right of the map area.")]
        public Vector2 mapPosition = new Vector2(0.5f, 0.5f);
        [Tooltip("The second star: win on or before this stream (0 = no such star).")]
        [Range(0, 25)] public int fastWinStream = 18;
        [Tooltip("The third star: win without ever being deplatformed or going Server Down.")]
        public bool cleanRunStar = true;
    }

    /// <summary>
    /// The Puzzles levels in order (Resources/PuzzleLibrary.asset, made by Deck Party > Setup > Build Everything, or the Progression
    /// Tester's Select Puzzle Library button). With no asset the built-in list below is used. Each level unlocks when the one before
    /// it is done (unless <see cref="lockProgression"/> is off); the Progression Tester can unlock everything for testing.
    /// </summary>
    public sealed class PuzzleLibrary : ScriptableObject
    {
        public const string ResourceName = "PuzzleLibrary";

        public const string TutorialId = "tutorial";

        /// <summary>A season started from the map's Free Play (a set that isn't a level): it still goes back to the map.</summary>
        public const string FreePlayId = "free_play";

        [Tooltip("Levels unlock one at a time: each needs the one before it done. Untick to open every level (the stars still count).")]
        public bool lockProgression = true;

        [Tooltip("The levels in the order they're played (the map's path runs through them in this order).")]
        public List<PuzzleLevel> levels = new List<PuzzleLevel>();

        static PuzzleLibrary s_Current;
        static PuzzleLibrary s_BuiltInOnly;

        /// <summary>The library asset, or the built-in levels while it doesn't exist.</summary>
        public static PuzzleLibrary Current
        {
            get
            {
                if (s_Current != null && s_Current.levels != null && s_Current.levels.Count > 0) return s_Current;
                var loaded = Resources.Load<PuzzleLibrary>(ResourceName);
                if (loaded != null && loaded.levels != null && loaded.levels.Count > 0) return s_Current = loaded;
                // No asset (or an empty one): the built-in levels, so the map always has something to show.
                if (s_BuiltInOnly == null)
                {
                    s_BuiltInOnly = CreateInstance<PuzzleLibrary>();
                    s_BuiltInOnly.hideFlags = HideFlags.DontSave;
                    s_BuiltInOnly.levels = Defaults();
                }
                if (loaded != null) s_BuiltInOnly.lockProgression = loaded.lockProgression;
                return s_BuiltInOnly;
            }
        }

        /// <summary>Forgets the cached asset (the editor calls this after creating or editing it).</summary>
        public static void ClearCache() => s_Current = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_Current = null;

        public int Count => levels.Count;

        public PuzzleLevel At(int index) => index >= 0 && index < levels.Count ? levels[index] : null;

        public int IndexOf(string id)
        {
            for (int i = 0; i < levels.Count; i++)
                if (levels[i] != null && levels[i].id == id) return i;
            return -1;
        }

        /// <summary>The first level that plays this character set, or -1.</summary>
        public int IndexOfScenario(int scenarioId)
        {
            for (int i = 0; i < levels.Count; i++)
                if (levels[i] != null && levels[i].scenarioId == scenarioId) return i;
            return -1;
        }

        /// <summary>
        /// The built-in levels: the tutorial, the five preset sets in order, then Random Mix as the bonus level. The map is a
        /// winding road from the bottom left to the top right.
        /// </summary>
        public static List<PuzzleLevel> Defaults() => new List<PuzzleLevel>
        {
            Level(TutorialId, ScenarioCatalog.TutorialScenarioId, new Vector2(0.08f, 0.24f), new Color(0.24f, 0.86f, 0.85f), 0, tutorial: true),
            Level("going_live", 0, new Vector2(0.22f, 0.58f), new Color(0.42f, 0.89f, 0.55f), 20),
            Level("clickbait_roulette", 1, new Vector2(0.37f, 0.30f), new Color(1f, 0.31f, 0.55f), 18),
            Level("brand_deal_wishlist", 2, new Vector2(0.52f, 0.66f), new Color(0.73f, 0.55f, 1f), 18),
            Level("monetization_meeting", 3, new Vector2(0.67f, 0.34f), new Color(1f, 0.6f, 0.2f), 17),
            Level("algorithm_magic", 4, new Vector2(0.80f, 0.70f), new Color(0.36f, 0.6f, 1f), 16),
            Level("random_mix", ScenarioCatalog.RandomScenarioId, new Vector2(0.93f, 0.36f), new Color(1f, 0.79f, 0.29f), 16, bonus: true),
        };

        static PuzzleLevel Level(string id, int scenario, Vector2 position, Color colour, int fastWin, bool tutorial = false, bool bonus = false) => new PuzzleLevel
        {
            id = id,
            scenarioId = scenario,
            tutorial = tutorial,
            bonus = bonus,
            mapPosition = position,
            colour = new OptionalColour(colour, true),
            fastWinStream = fastWin,
            cleanRunStar = !tutorial,
        };

        /// <summary>Puts the built-in levels back (the editor's reset button).</summary>
        public void ResetToDefaults()
        {
            lockProgression = true;
            levels = Defaults();
        }
    }
}
