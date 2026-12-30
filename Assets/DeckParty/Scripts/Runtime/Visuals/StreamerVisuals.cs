using System.Collections.Generic;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// Presentation helpers for streamers (the characters players pick on the Select Your Streamer screen).
    /// Text keys: streamer.&lt;StreamerType&gt;.name / .title / .power / .desc. Art and quotes live in the Game Database.
    /// </summary>
    public static class StreamerVisuals
    {
        static readonly List<string> s_QuoteChoices = new List<string>();

        public static string Name(StreamerType type) => type == StreamerType.None ? Loc.Get("streamer.None.name") : Loc.Get($"streamer.{type}.name");

        public static string Title(StreamerType type) => Loc.Get($"streamer.{type}.title");

        public static string PowerName(StreamerType type) => Loc.Get($"streamer.{type}.power");

        public static string PowerDescription(StreamerType type) => Loc.Get($"streamer.{type}.desc");

        /// <summary>The CSV key of the catchphrase each streamer shipped with (copied into the Game Database as their first quote).</summary>
        public static string OriginalQuoteKey(StreamerType type) => $"streamer.{type}.quote";

        /// <summary>
        /// A random quote from the streamer's list in the Game Database, as stored (null when the list is empty). Avoids
        /// <paramref name="previous"/> when there's another to choose from. Show the result with <see cref="QuoteText"/>.
        /// </summary>
        public static string PickQuote(StreamerType type, string previous = null)
        {
            var quotes = GameDatabase.Instance.GetStreamerArt(type)?.quotes;
            if (quotes == null) return null;
            s_QuoteChoices.Clear();
            foreach (var quote in quotes)
                if (!string.IsNullOrWhiteSpace(quote)) s_QuoteChoices.Add(quote);
            if (s_QuoteChoices.Count > 1) s_QuoteChoices.Remove(previous);
            return s_QuoteChoices.Count > 0 ? s_QuoteChoices[Random.Range(0, s_QuoteChoices.Count)] : null;
        }

        /// <summary>
        /// The text to show for a stored quote: as typed, except the original catchphrase, which is translated for as long
        /// as its English text is unchanged. No Character has no database entry and always uses its built-in line.
        /// </summary>
        public static string QuoteText(StreamerType type, string quote)
        {
            string key = OriginalQuoteKey(type);
            if (type == StreamerType.None) return Loc.Get(key);
            if (string.IsNullOrEmpty(quote)) return string.Empty;
            return Loc.EnglishRaw(key) == quote ? Loc.Get(key) : quote;
        }

        public static string NameTag(StreamerType type) => GuestVisuals.Colored(Name(type), Color(type));

        public static Sprite Portrait(StreamerType type) => GameDatabase.Instance.GetStreamerArt(type)?.portrait;

        public static Color Color(StreamerType type)
        {
            var art = GameDatabase.Instance.GetStreamerArt(type);
            if (art != null && art.color.a > 0.01f) return art.color;
            return DefaultColor(type);
        }

        public static Color DefaultColor(StreamerType type)
        {
            switch (type)
            {
                case StreamerType.Fate: return new Color32(124, 108, 255, 255);
                case StreamerType.BroJogan: return new Color32(224, 122, 47, 255);
                case StreamerType.AlcoholArms: return new Color32(240, 146, 40, 255); // amber ale
                case StreamerType.IRunFast: return new Color32(255, 70, 70, 255);
                case StreamerType.MrShark: return new Color32(63, 169, 245, 255);
                case StreamerType.EthicalFboi: return new Color32(232, 54, 79, 255);
                case StreamerType.BlackKnight: return new Color32(132, 146, 196, 255); // knight's steel
                case StreamerType.StrategicAbomination: return new Color32(61, 190, 107, 255);
                case StreamerType.Palmane: return new Color32(255, 122, 198, 255);
                case StreamerType.ManimMakethMan: return new Color32(76, 142, 234, 255);
                case StreamerType.LipstickEmperor: return new Color32(232, 36, 96, 255); // lipstick rose-red
                case StreamerType.KaiSonnet: return new Color32(255, 176, 32, 255);
                case StreamerType.TrainWrex: return new Color32(46, 204, 113, 255);
                case StreamerType.TheStudent: return new Color32(255, 140, 90, 255);
                case StreamerType.XQueue: return new Color32(0, 200, 220, 255);
                case StreamerType.SovietSoftball: return new Color32(212, 225, 87, 255); // softball optic yellow
                case StreamerType.AsmonPyrite: return new Color32(132, 156, 58, 255); // fool's-gold olive
                case StreamerType.JinnyTea: return new Color32(96, 206, 178, 255); // jasmine-tea mint
                default: return UIPalette.TextDim;
            }
        }

        /// <summary>Two-letter placeholder shown when no portrait is assigned.</summary>
        public static string Initials(StreamerType type)
        {
            switch (type)
            {
                case StreamerType.None: return "--";
                case StreamerType.Fate: return "F";
                case StreamerType.BroJogan: return "BJ";
                case StreamerType.AlcoholArms: return "AA";
                case StreamerType.IRunFast: return "IR";
                case StreamerType.MrShark: return "MS";
                case StreamerType.EthicalFboi: return "EF";
                case StreamerType.BlackKnight: return "BK";
                case StreamerType.StrategicAbomination: return "SA";
                case StreamerType.Palmane: return "PM";
                case StreamerType.ManimMakethMan: return "MM";
                case StreamerType.LipstickEmperor: return "LE";
                case StreamerType.KaiSonnet: return "KS";
                case StreamerType.TrainWrex: return "TW";
                case StreamerType.TheStudent: return "ST";
                case StreamerType.XQueue: return "XQ";
                case StreamerType.SovietSoftball: return "SB";
                case StreamerType.AsmonPyrite: return "AP";
                case StreamerType.JinnyTea: return "JT";
                default: return "?";
            }
        }

        /// <summary>"Passive", "Active", "Rival (multiplayer)"...</summary>
        public static string KindLabel(StreamerType type)
        {
            switch (StreamerCatalog.Get(type).Kind)
            {
                case PowerKind.Passive: return Loc.Get("streamer.kind.passive");
                case PowerKind.Instant: return Loc.Get("streamer.kind.instant");
                case PowerKind.NextStream: return Loc.Get("streamer.kind.next_stream");
                case PowerKind.Rival: return Loc.Get("streamer.kind.rival");
                default: return string.Empty;
            }
        }

        /// <summary>The first-use cost and how it grows, e.g. "1 $ (+1 $ per use) - 2-turn cooldown". Actives are always paid in Influence.</summary>
        public static string CostRules(StreamerType type)
        {
            var info = StreamerCatalog.Get(type);
            if (!info.IsActive) return string.Empty;
            // A first use that costs nothing (The Student's Student Discount) says so.
            string cost = info.InfluenceCost > 0 ? CostText(info.InfluenceCost) : Loc.Get("streamer.cost_free_first");
            string step = CostText(info.InfluenceStep);
            string text = step.Length > 0 ? Loc.Get("streamer.cost_growing", "cost", cost, "step", step) : Loc.Get("streamer.cost_flat", "cost", cost);
            text += "   " + (info.Cooldown > 0 ? Loc.Get("streamer.cooldown", "count", info.Cooldown) : Loc.Get("streamer.once_per_turn"));
            return text;
        }

        public static string CostText(int influence) => influence > 0 ? GameIcons.Amount(ResourceIcon.Influence, influence) : string.Empty;

        /// <summary>
        /// A price to pay now: the Influence amount. A use that costs nothing (The Student's first Student Discount) shows 0,
        /// like any other price (2026-12-07; it said "Free" before).
        /// </summary>
        public static string PriceText(int influence) => GameIcons.Amount(ResourceIcon.Influence, System.Math.Max(0, influence));

        /// <summary>The background (stream setup) used while this streamer is live, or null for the player's own choice.</summary>
        public static VenueDefinition Venue(StreamerType type) => GameDatabase.Instance.GetStreamerArt(type)?.venue;

        /// <summary>The satirical platform the streamer broadcasts on (Game Database > Streamers > Platform).</summary>
        public static StreamPlatform Platform(StreamerType type)
        {
            var db = GameDatabase.Instance;
            if (type == StreamerType.None) return db.noStreamerPlatform;
            var art = db.GetStreamerArt(type);
            return art != null && art.platformSeeded ? art.platform : DefaultPlatform(type);
        }

        /// <summary>Each streamer's starting platform (change it in the Game Database).</summary>
        public static StreamPlatform DefaultPlatform(StreamerType type)
        {
            switch (type)
            {
                case StreamerType.MrShark:
                case StreamerType.IRunFast:
                case StreamerType.SovietSoftball:
                case StreamerType.AlcoholArms:
                case StreamerType.BlackKnight:
                    return StreamPlatform.Cough;
                case StreamerType.BroJogan:
                    return StreamPlatform.Tunes;
                case StreamerType.EthicalFboi:
                case StreamerType.TrainWrex:
                case StreamerType.XQueue:
                    return StreamPlatform.Stomp;
                case StreamerType.ManimMakethMan:
                case StreamerType.StrategicAbomination:
                    return StreamPlatform.Post;
                case StreamerType.LipstickEmperor:
                case StreamerType.Palmane:
                    return StreamPlatform.Swipe;
                default:
                    return StreamPlatform.Lookout;
            }
        }
    }
}
