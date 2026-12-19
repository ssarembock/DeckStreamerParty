using System;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// How an achievement looks (2026-12-18): its icon on a round plate (UI Skin > Achievements, else the trophy / question
    /// mark the game draws), its progress text and its unlock date. Used by the pop-up and the Achievements screen.
    /// </summary>
    public static class AchievementVisuals
    {
        /// <summary>Paints an achievement's plate and icon. The plate is hidden when the look has none.</summary>
        public static void PaintIcon(Image plate, Image icon, AchievementDefinition definition, bool unlocked, AchievementLook look)
        {
            look = look ?? AchievementLook.OrDefault;
            var sprite = look.IconFor(definition, unlocked, out var tint, out bool secret);
            if (sprite == null) sprite = secret ? RuntimeSprites.Question : RuntimeSprites.Trophy;
            bool drawn = sprite == RuntimeSprites.Question || sprite == RuntimeSprites.Trophy;
            if (icon != null)
            {
                icon.sprite = sprite;
                icon.preserveAspect = true;
                icon.type = Image.Type.Simple;
                // The game's own drawings take the accent once unlocked (gold trophy), otherwise the locked grey.
                icon.color = drawn ? (unlocked ? look.accent : look.lockedTint) : tint;
            }
            if (plate != null)
            {
                plate.gameObject.SetActive(look.iconPlate);
                plate.sprite = RuntimeSprites.Circle;
                plate.color = unlocked ? look.unlockedPlate : look.lockedPlate;
            }
        }

        /// <summary>"12 / 25" for an achievement that counts up past 1, else empty.</summary>
        public static string ProgressText(AchievementDefinition definition)
        {
            if (definition == null || definition.stat == AchievementStat.None || definition.target <= 1) return string.Empty;
            return Loc.Get("achievements.progress", "count", Achievements.ProgressCount(definition), "target", definition.target);
        }

        /// <summary>"Unlocked 18 Dec 2026" in the current language's date format, or empty.</summary>
        public static string DateText(string id)
        {
            var when = Achievements.UnlockTime(id);
            if (!when.HasValue) return string.Empty;
            string date;
            try
            {
                date = when.Value.ToString("d", System.Globalization.CultureInfo.GetCultureInfo(Loc.LanguageCode));
            }
            catch (Exception)
            {
                date = when.Value.ToString("yyyy-MM-dd");
            }
            return Loc.Get("achievements.unlocked_on", "date", date);
        }
    }
}
