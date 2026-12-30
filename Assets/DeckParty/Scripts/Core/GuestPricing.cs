using System;
using System.Collections.Generic;

namespace DeckParty.Core
{
    /// <summary>
    /// The card pricing model (2026-12-08, user request; explained in PricingModel.md in the repo root). Every viewer card in
    /// the shop is priced from what it prints and does, so prices stay consistent when a card changes: no hand-typed
    /// prices for roster cards any more (<see cref="GuestInfo.Cost"/> asks this class), except the few the user set by hand
    /// (<see cref="TryGetSetPrice"/>: Power User 8, 2026-12-10). Put-aside cards, the Bot token, the
    /// starting-only Ineffective Troll and the hidden auction's special cards keep the price typed in
    /// <see cref="GuestCatalog"/> (<see cref="GuestInfo.PrintedCost"/>).
    ///
    /// The user's rules: +2 per Cash, +3 per Influence (negatives take it off, and each negative reward -1 more), Risk -6,
    /// Shield +6, an action +3 to +5, Trophy +30, exactly 2 communities +2, exactly 3 communities +5, Boomer +2 on top.
    /// Claude's additions for everything else are the constants below. Prices round to the nearest whole Cash (halves up)
    /// and are never below <see cref="MinimumPrice"/>.
    ///
    /// Communities are read live (your Game Database edits count), so a community change moves the price on every peer
    /// alike. The table is cached and dropped whenever communities change (<see cref="Invalidate"/>).
    /// </summary>
    public static class GuestPricing
    {
        // ------------------------------------------------------------------ the user's rules

        public const int PerCash = 2;
        public const int PerInfluence = 3;
        /// <summary>Taken off once more for each reward printed below zero (Cash or Influence).</summary>
        public const int NegativeReward = 1;
        public const int Risk = 6;
        public const int Shield = 6;
        public const int Trophy = 30;
        public const int TwoCommunities = 2;
        public const int ThreeCommunities = 5;
        /// <summary>Being a Boomer, on top of the community count (the Boomers give Early Retirement and the inheritance).</summary>
        public const int Boomer = 2;

        // ------------------------------------------------------------------ Claude's additions

        /// <summary>Four or more communities (nobody has that yet): the step after 2 and 5.</summary>
        public const int FourCommunities = 9;
        /// <summary>Each viewer brought into chat on joining (they score on arrival and fill the chat faster).</summary>
        public const int PerBroughtViewer = 3;
        /// <summary>A "per X" reward (per empty space, per Risk, per risky viewer, per community) is priced as this many X.</summary>
        public const double PerUnitCount = 2;
        /// <summary>A bonus that needs the chat to be full counts this share of its value.</summary>
        public const double ConditionalShare = 0.5;
        /// <summary>A bonus that needs the whole chat to be Lurkers (Forever Alone, Terminally Online) counts this share.</summary>
        public const double WholeChatShare = 0.25;
        /// <summary>+1 for good every entrance (Binge Bunny, Gen Z with Job) or every scored stream (Checkout Code) = this many.</summary>
        public const double GrowthCount = 3;
        /// <summary>Group cards (Dancing Jen, Crypto Bro) are priced at their share with this many copies in chat.</summary>
        public const int GroupCopies = 4;
        /// <summary>Hate-Watcher: Risk on every other entrance = half a Risk.</summary>
        public const int HalfRisk = 3;
        /// <summary>Ban Speedrunner: removing it pays the removal back twice as Cash.</summary>
        public const int ViralClip = 4;
        /// <summary>Terminally Online can't be kicked, removed or banned: its Risk can never be taken out.</summary>
        public const int Unremovable = 2;
        /// <summary>
        /// Copy Paste can copy a Trophy viewer, so it's worth more than other actions. 10 since 2026-12-09 (it was 5): with Copy
        /// Pasta active the copy is kept for good, Trophies included, so the pair can make Trophy viewers.
        /// </summary>
        public const int TrophyCopy = 10;
        /// <summary>
        /// Burn It's one-off payout (2026-12-09: <see cref="GameRules.BurnerAccountInfluence"/> = 10 Influence, then the card is
        /// gone). A reward that comes once is worth far less than one printed for every stream: 7, which puts the Burner
        /// Account at the 10 the user set.
        /// </summary>
        public const int BurnPayout = 7;
        /// <summary>Keep the Peace clears every risky viewer's Risk: priced as an action plus a Shield.</summary>
        public const int ClearsEveryRisk = Shield;
        public const int MinimumPrice = 1;

        // ------------------------------------------------------------------ prices set by hand

        /// <summary>
        /// Cards whose price the user set by hand, with why (2026-12-10). The model still lists what the card would be worth;
        /// a last line takes it to the set price. Power User 8: buying one helps your rivals, because every copy anyone buys
        /// makes the next one stronger and they can still buy that next copy this shop while you can't (one per shop).
        /// </summary>
        static readonly Dictionary<GuestType, (int Price, string Reason)> s_SetPrices = new Dictionary<GuestType, (int, string)>
        {
            { GuestType.PowerUser, (8, "set by hand: buying one helps your rivals (they can still buy the next, stronger copy this shop; you can't)") },
        };

        /// <summary>The price the user set by hand for this card, if any (<see cref="s_SetPrices"/>).</summary>
        public static bool TryGetSetPrice(GuestType type, out int price)
        {
            bool set = s_SetPrices.TryGetValue(type, out var entry);
            price = set ? entry.Price : 0;
            return set;
        }

        /// <summary>
        /// What an action is worth (the user's +3 to +5): looking ahead 3, kicks and buffs 4, the strongest (picking from the
        /// queue, two-viewer kicks, clearing all Risk, copying) 5. Early Retirement 3: it scores the chat early, but the card
        /// leaves for good. Actions of put-aside cards 4.
        /// </summary>
        public static int ActionValue(AbilityKind kind)
        {
            switch (kind)
            {
                case AbilityKind.None: return 0;
                case AbilityKind.Peek:
                case AbilityKind.SendBack:
                case AbilityKind.EarlyRetirement: return 3;
                case AbilityKind.Boot:
                case AbilityKind.Style: return 4;
                case AbilityKind.Fetch:
                case AbilityKind.BootPair:
                case AbilityKind.Calm:
                case AbilityKind.CopyPaste:
                case AbilityKind.BurnAccount: return 5;
                default: return 4;
            }
        }

        // ------------------------------------------------------------------ the price

        static int[] s_Cache;

        /// <summary>Whether the model prices this card (roster cards you can buy); the rest keep their typed price.</summary>
        public static bool Priced(GuestType type)
        {
            if (!GuestCatalog.InRoster(type)) return false;
            return GuestCatalog.Get(type).Purchasable;
        }

        /// <summary>The card's price in Cash (the typed price for cards the model doesn't price).</summary>
        public static int Price(GuestType type)
        {
            int index = (int)type;
            if (index < 0 || index >= GuestCatalog.Count) return 0;
            var cache = s_Cache;
            if (cache != null && cache.Length == GuestCatalog.Count && cache[index] >= 0) return cache[index];
            // Computing may load the communities, which drops the cache (Invalidate): store into whatever cache is current after.
            int price = Compute(type);
            cache = s_Cache;
            if (cache == null || cache.Length != GuestCatalog.Count)
            {
                cache = new int[GuestCatalog.Count];
                for (int i = 0; i < cache.Length; i++) cache[i] = -1;
                s_Cache = cache;
            }
            cache[index] = price;
            return price;
        }

        /// <summary>Drops the cached prices (communities changed).</summary>
        public static void Invalidate() => s_Cache = null;

        static int Compute(GuestType type)
        {
            if (!Priced(type)) return GuestCatalog.Get(type).PrintedCost;
            double total = 0;
            foreach (var line in Breakdown(type)) total += line.Value;
            int price = (int)Math.Round(total, MidpointRounding.AwayFromZero);
            return Math.Max(MinimumPrice, price);
        }

        /// <summary>One line of a card's price: what it's for (English, for tools and the guide) and how much.</summary>
        public readonly struct Line
        {
            public readonly string Reason;
            public readonly double Value;
            public Line(string reason, double value) { Reason = reason; Value = value; }
            public override string ToString() => Reason + " " + (Value >= 0 ? "+" : "") + Value.ToString("0.##");
        }

        /// <summary>How the model reaches a card's price, line by line (before rounding and the minimum).</summary>
        public static List<Line> Breakdown(GuestType type)
        {
            var lines = new List<Line>();
            var info = GuestCatalog.Get(type);
            var rules = GuestCatalog.BehavesAs(type);

            // Printed rewards.
            if (info.Cash != 0) lines.Add(new Line($"{info.Cash} Cash", info.Cash * PerCash));
            if (info.Cash < 0) lines.Add(new Line("negative Cash", -NegativeReward));
            if (info.Influence != 0) lines.Add(new Line($"{info.Influence} Influence", info.Influence * PerInfluence));
            if (info.Influence < 0) lines.Add(new Line("negative Influence", -NegativeReward));

            if (info.Trouble) lines.Add(new Line("Risk", -Risk));
            if (info.CancelsTrouble) lines.Add(new Line("Shield", Shield));
            if (info.IsDiamond) lines.Add(new Line("Trophy", Trophy));

            // The action (the card's own, or the community's: Early Retirement, Copy Paste).
            var ability = info.Ability;
            if (ability != AbilityKind.None) lines.Add(new Line("action " + ability, ActionValue(ability)));
            if (ability == AbilityKind.CopyPaste) lines.Add(new Line("can copy a Trophy viewer for good", TrophyCopy));
            if (ability == AbilityKind.BurnAccount) lines.Add(new Line($"one-off +{GameRules.BurnerAccountInfluence} Influence", BurnPayout));
            if (ability == AbilityKind.Calm) lines.Add(new Line("clears every Risk", ClearsEveryRisk));

            int brings = info.Brings > 0 ? info.Brings : rules == GuestType.GenerousDonator ? 1 : 0;
            if (brings > 0) lines.Add(new Line($"brings {brings}", brings * PerBroughtViewer));

            // A Hype Man's fetch (the Evangelist; the Producer since 2026-12-09) scores the viewer on arrival too, with the
            // Hype Men's extra scorings: priced like a viewer brought in.
            var mask = GuestCatalog.CommunitiesOf(type);
            if (ability == AbilityKind.Fetch && Communities.Has(mask, Community.HypeMen))
                lines.Add(new Line("fetched viewer scores on arrival (Hype Men)", PerBroughtViewer));

            AddPassive(type, rules, lines);

            // Communities.
            int count = Communities.CountIn(mask);
            if (count == 2) lines.Add(new Line("2 communities", TwoCommunities));
            else if (count == 3) lines.Add(new Line("3 communities", ThreeCommunities));
            else if (count >= 4) lines.Add(new Line($"{count} communities", FourCommunities));
            if (Communities.Has(mask, Community.Boomer)) lines.Add(new Line("Boomer", Boomer));

            // A price set by hand: one more line takes the total to it.
            if (s_SetPrices.TryGetValue(type, out var set))
            {
                double total = 0;
                foreach (var line in lines) total += line.Value;
                lines.Add(new Line(set.Reason, set.Price - total));
            }
            return lines;
        }

        /// <summary>The rules printed on the card (by the rules it follows: a risky variant prices like its original).</summary>
        static void AddPassive(GuestType type, GuestType rules, List<Line> lines)
        {
            switch (rules)
            {
                case GuestType.InfluentialIsolationist:
                    lines.Add(new Line("+1 Influence per empty space", PerUnitCount * PerInfluence));
                    break;
                case GuestType.BillionaireIsolationist:
                    lines.Add(new Line("+1 Cash per empty space", PerUnitCount * PerCash));
                    break;
                case GuestType.ForeverAlone:
                {
                    bool terminally = type == GuestType.TerminallyOnline;
                    int solo = terminally ? GameRules.TerminallyOnlineSoloBonus : GameRules.ForeverAloneSoloBonus;
                    int perSpace = terminally ? GameRules.TerminallyOnlinePerSpace : GameRules.ForeverAlonePerSpace;
                    lines.Add(new Line($"+{solo} Cash with only Lurkers", solo * PerCash * WholeChatShare));
                    lines.Add(new Line($"+{perSpace} Cash per empty space", perSpace * PerUnitCount * PerCash));
                    break;
                }
                case GuestType.Doomer:
                    lines.Add(new Line("+2 Cash per Risk", 2 * PerUnitCount * PerCash));
                    break;
                case GuestType.MasterOfCurrency:
                    lines.Add(new Line($"+{GameRules.PerRiskyViewerBonus} Influence per risky viewer", GameRules.PerRiskyViewerBonus * PerUnitCount * PerInfluence));
                    break;
                case GuestType.ExecutivePr:
                    lines.Add(new Line($"+{GameRules.PerRiskyViewerBonus} Cash per risky viewer", GameRules.PerRiskyViewerBonus * PerUnitCount * PerCash));
                    break;
                case GuestType.DegenDog:
                    lines.Add(new Line("+1 Cash per community in chat", PerUnitCount * PerCash));
                    break;
                case GuestType.PromoCodeUser:
                    lines.Add(new Line($"+{GameRules.PromoCodeFullInfluence} Influence if chat is full", GameRules.PromoCodeFullInfluence * PerInfluence * ConditionalShare));
                    break;
                case GuestType.BingeBunny:
                    lines.Add(new Line("+1 Influence for good every entrance", GrowthCount * PerInfluence));
                    break;
                case GuestType.GenZWithJob:
                    lines.Add(new Line("+1 Cash for good every entrance", GrowthCount * PerCash));
                    break;
                case GuestType.Affiliate:
                    lines.Add(new Line("Checkout Code (+1 Influence for good)", GrowthCount * PerInfluence));
                    break;
                case GuestType.HateWatcher:
                    lines.Add(new Line("Risk every other entrance", -HalfRisk));
                    break;
                case GuestType.DistraughtCat:
                    // +1 Cash or +1 Influence (at random) permanently per viewer who leaves (2026-12-22; it lasted one stream):
                    // PerUnitCount leavers at the average, kept like every growth (GrowthCount).
                    lines.Add(new Line("+1 Cash or Influence permanently per viewer who leaves", PerUnitCount * GrowthCount * (PerCash + PerInfluence) / 2.0));
                    break;
                case GuestType.BanSpeedrunner:
                    lines.Add(new Line("viral ban clip", ViralClip));
                    break;
                // 2026-12-30: Dancing Jen's group total is Influence, the Crypto Bro's Cash (swapped).
                case GuestType.DancingJen:
                    lines.Add(new Line($"group share at {GroupCopies} copies (Influence)", (double)GameRules.DancingJenInfluence(GroupCopies) / GroupCopies * PerInfluence));
                    break;
                case GuestType.CryptoEnthusiast:
                    lines.Add(new Line($"group share at {GroupCopies} copies (Cash)", (double)GameRules.CryptoBroCash(GroupCopies) / GroupCopies * PerCash));
                    break;
            }
            if (GuestCatalog.CantBeRemoved(type)) lines.Add(new Line("can't be removed", -Unremovable));
        }
    }
}
