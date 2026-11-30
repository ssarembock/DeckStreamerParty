using System.Collections.Generic;
using System.Text;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// The custom character set this player last used (2026-11-29), kept between runs so the Custom Set pop-up opens on it.
    /// Stored as the viewers' enum numbers ("3,7,12,..."), which never change when a card is renamed. Before a set has been
    /// saved, the pop-up starts from Going Live's viewers (<see cref="CustomSets.Default"/>).
    /// </summary>
    public static class CustomSetStore
    {
        const string Key = "dp.customSet.v1";

        /// <summary>True once the player has confirmed a custom set.</summary>
        public static bool HasSaved => PlayerPrefs.HasKey(Key);

        /// <summary>The saved set, made playable (Loyal Fan, Fish and a Trophy viewer always in), or the starting one.</summary>
        public static List<GuestType> Load()
        {
            string text = PlayerPrefs.GetString(Key, string.Empty);
            if (string.IsNullOrEmpty(text)) return CustomSets.Default();
            var types = new List<GuestType>();
            foreach (var part in text.Split(','))
                if (int.TryParse(part, out int value) && value >= 0 && value <= byte.MaxValue) types.Add((GuestType)value);
            return CustomSets.Sanitise(types);
        }

        public static void Save(IEnumerable<GuestType> types)
        {
            var sb = new StringBuilder();
            foreach (var type in CustomSets.Sanitise(types))
            {
                if (sb.Length > 0) sb.Append(',');
                sb.Append((int)type);
            }
            PlayerPrefs.SetString(Key, sb.ToString());
            PlayerPrefs.Save();
        }
    }
}
