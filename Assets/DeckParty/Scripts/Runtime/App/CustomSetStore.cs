using System.Collections.Generic;
using System.Text;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// The custom character set this player last used (2026-11-29), kept between runs so the Custom Set pop-up opens on it.
    /// Stored as the viewers' enum numbers ("3,7,12,..."), which never change when a card is renamed, and (2026-12-30) the
    /// viewers on discount the same way under a second key. Before a set has been saved, the pop-up starts from Going Live's
    /// viewers with nothing on discount (<see cref="CustomSets.DefaultChoice"/>).
    /// </summary>
    public static class CustomSetStore
    {
        const string Key = "dp.customSet.v1";
        const string DiscountKey = "dp.customSet.discounts.v1";

        /// <summary>True once the player has confirmed a custom set.</summary>
        public static bool HasSaved => PlayerPrefs.HasKey(Key);

        /// <summary>The saved set, made playable (Loyal Fan, Fish and a Trophy viewer always in), or the starting one.</summary>
        public static CustomSetChoice Load()
        {
            string text = PlayerPrefs.GetString(Key, string.Empty);
            if (string.IsNullOrEmpty(text)) return CustomSets.DefaultChoice();
            // A set saved before 2026-12-30 has no discounts.
            var choice = new CustomSetChoice(Parse(text), Parse(PlayerPrefs.GetString(DiscountKey, string.Empty)));
            return CustomSets.Sanitise(choice);
        }

        public static void Save(CustomSetChoice choice)
        {
            var playable = CustomSets.Sanitise(choice);
            PlayerPrefs.SetString(Key, Join(playable.Viewers));
            PlayerPrefs.SetString(DiscountKey, Join(playable.Discounted));
            PlayerPrefs.Save();
        }

        static List<GuestType> Parse(string text)
        {
            var types = new List<GuestType>();
            if (string.IsNullOrEmpty(text)) return types;
            foreach (var part in text.Split(','))
                if (int.TryParse(part, out int value) && value >= 0 && value <= byte.MaxValue) types.Add((GuestType)value);
            return types;
        }

        static string Join(IEnumerable<GuestType> types)
        {
            var sb = new StringBuilder();
            foreach (var type in types)
            {
                if (sb.Length > 0) sb.Append(',');
                sb.Append((int)type);
            }
            return sb.ToString();
        }
    }
}
