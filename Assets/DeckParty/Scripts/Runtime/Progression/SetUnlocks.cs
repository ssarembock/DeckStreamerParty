using DeckParty.Core;

namespace DeckParty
{
    /// <summary>
    /// Which character sets Free Play, Endless, Versus the AI and Couch Competitive can use (2026-12-08, user request): the
    /// sets reached on the Puzzles map. A set that is a Puzzles level is open once its level is unlocked; Random Mix likewise
    /// (once the map reaches its level); the Custom Set and Open Lobby once Random Mix's level is won. Sets that aren't on the
    /// map at all, a Puzzle Library with Lock Progression off, and the testing switch "unlock every level" open everything.
    /// Online multiplayer has no locks (it never asks).
    /// </summary>
    public static class SetUnlocks
    {
        /// <summary>The set can be picked outside Puzzles.</summary>
        public static bool IsUnlocked(int scenarioId)
        {
            var library = PuzzleLibrary.Current;
            if (library == null || !library.lockProgression || PuzzleProgress.DebugUnlockAll) return true;
            if (AfterRandom(scenarioId))
            {
                int random = library.IndexOfScenario(ScenarioCatalog.RandomScenarioId);
                return random < 0 || PuzzleProgress.IsComplete(random);
            }
            int level = library.IndexOfScenario(scenarioId);
            return level < 0 || PuzzleProgress.IsUnlocked(level);
        }

        /// <summary>How to open a locked set ("Win Going Live in Puzzles."), or null when there's nothing to say.</summary>
        public static string HowToUnlock(int scenarioId)
        {
            var library = PuzzleLibrary.Current;
            if (library == null) return null;
            if (AfterRandom(scenarioId))
                return Loc.Get("sets.unlock_random", "set", "<b>" + ContentText.ScenarioName(ScenarioCatalog.RandomScenarioId) + "</b>");
            int level = library.IndexOfScenario(scenarioId);
            var previous = library.At(level - 1);
            if (level < 0 || previous == null) return null;
            if (previous.tutorial) return Loc.Get("sets.unlock_tutorial");
            return Loc.Get("sets.unlock_level", "set", "<b>" + ContentText.ScenarioName(previous.scenarioId) + "</b>");
        }

        /// <summary>The Custom Set and Open Lobby (not levels on the map) open after Random Mix is won.</summary>
        static bool AfterRandom(int scenarioId) =>
            scenarioId == ScenarioCatalog.CustomScenarioId || scenarioId == ScenarioCatalog.SandboxScenarioId;
    }
}
