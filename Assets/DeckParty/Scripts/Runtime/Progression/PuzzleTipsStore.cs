using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// The puzzle tips the player asked never to see again (2026-12-09): "Never Show This Again" on a tip hides it for good on
    /// that level only. Saved in PlayerPrefs "dp.tips.never.v1" as "level:tip" entries. "Got it!" saves nothing, so the tip comes
    /// back the next time the level is played.
    /// </summary>
    public static class PuzzleTipsStore
    {
        const string Key = "dp.tips.never.v1";
        const char Separator = '|';

        static HashSet<string> s_Never;

        static HashSet<string> Never
        {
            get
            {
                if (s_Never != null) return s_Never;
                s_Never = new HashSet<string>(StringComparer.Ordinal);
                foreach (var entry in PlayerPrefs.GetString(Key, string.Empty).Split(Separator))
                    if (!string.IsNullOrEmpty(entry)) s_Never.Add(entry);
                return s_Never;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_Never = null;

        static string Entry(string level, string tip) => (level ?? string.Empty) + ":" + (tip ?? string.Empty);

        /// <summary>The player hid this tip for good on this level.</summary>
        public static bool IsHidden(string level, string tip) => Never.Contains(Entry(level, tip));

        public static void Hide(string level, string tip)
        {
            if (string.IsNullOrEmpty(level) || string.IsNullOrEmpty(tip) || !Never.Add(Entry(level, tip))) return;
            Save();
        }

        /// <summary>Tips hidden so far (the Progression Tester shows the count).</summary>
        public static int HiddenCount => Never.Count;

        /// <summary>Every tip shows again (Settings > Reset progress, the Progression Tester).</summary>
        public static void ResetAll()
        {
            Never.Clear();
            Save();
        }

        static void Save()
        {
            PlayerPrefs.SetString(Key, string.Join(Separator.ToString(), Never));
            PlayerPrefs.Save();
        }
    }
}
