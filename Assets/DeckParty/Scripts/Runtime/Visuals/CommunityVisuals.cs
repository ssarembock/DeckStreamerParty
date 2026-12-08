using System.Text;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// Presentation for viewer communities: names, what they do and how they scale (keys "community.&lt;Community&gt;.*"),
    /// tooltips and the short effect shown on the Community Beats chips.
    /// </summary>
    public static class CommunityVisuals
    {
        /// <summary>The stream on screen, so icon tooltips can show live scores (set by the game screen; null elsewhere).</summary>
        public static PlayerState LiveState;

        public static string Name(Community community) => Loc.Get($"community.{community}.name");

        /// <summary>What the community does and how it scales, with the numbers from <see cref="Communities"/>.</summary>
        public static string Description(Community community)
        {
            int max = Communities.MaxPoints(community);
            int per;
            switch (community)
            {
                case Community.CoreFanbase: per = Communities.CoreFanbasePercentPerPoint; break;
                case Community.Staff: per = Communities.StaffInfluencePerPoint; break;
                case Community.Trolls: per = Communities.TrollArmyPerRiskPerPoint; break;
                case Community.Content: per = Communities.ContentPercentPerPoint; break;
                case Community.HypeMen: per = Communities.HypeMenScoringsPerPoint; break;
                case Community.Lurkers: per = Communities.LurkersCashPerSpace; break;
                case Community.Millennial: per = Communities.InheritanceCashPerPoint; break;
                // Retired.
                case Community.FinanceBros: per = Communities.FinancePercentPerPoint; break;
                case Community.Doomsdayers: per = Communities.DoomPercentPerPoint; break;
                case Community.ArmchairActivists: per = Communities.ArmchairPercentPerPoint; break;
                case Community.Clout: per = Communities.CloutPercentPerPoint; break;
                case Community.MemeticsDivision: per = Communities.MemeticsPercentPerPoint; break;
                case Community.Bots: per = Communities.BotsPercentPerPoint; break;
                case Community.Zoomer: per = Communities.ZoomerPercentPerPoint; break;
                default: per = 1; break;
            }
            return Loc.Get($"community.{community}.desc",
                ("every", Communities.CoreFanbasePointsPerCancel),
                ("per", per),
                ("max", max),
                // Different viewers in chat for the top bonus (the descriptions count viewers, as the chips do).
                ("maxv", MembersForMax(community)),
                ("first", Communities.MembersForFirstPoint),
                ("top", Communities.Effect(community, max)),
                ("retire", Communities.BoomerRetirePercent),
                // Millennials (2026-12-08): the Influence an heir also gets per point.
                ("inf", Communities.InheritanceInfluencePerPoint),
                // Staff (2026-11-18): the Cash it also pays per point and at the top.
                ("cashper", Communities.StaffCashPerPoint),
                ("topcash", Communities.StaffCash(max)),
                ("base", Communities.InheritanceCash),
                ("t1", Communities.TechspertiseChance(1)),
                ("t2", Communities.TechspertiseChance(2)),
                ("t3", Communities.TechspertiseChance(3)),
                ("cash", community == Community.Zoomer ? Communities.ZoomerCash : Communities.CloutCash),
                ("influence", Communities.ZoomerInfluenceCost),
                // Boomers: different Boomers for level 1 and level 2. Gatekeepers: viewers sent back at 0 and 1 points.
                ("l1", Communities.MembersForPoint(community, 1)),
                ("l2", Communities.MembersForPoint(community, 2)),
                ("g0", Communities.GatekeeperSendBack(0)),
                ("g1", Communities.GatekeeperSendBack(1)));
        }

        public static Color Color(Community community) => GameIcons.CommunityColor(community);

        /// <summary>What the community does and how it scales, plus its score and current effect during a stream.</summary>
        public static string Tooltip(Community community, PlayerState state = null)
        {
            // During a stream the title shows how many different viewers from it are in chat (out of what its top bonus
            // needs), and the body ends with what it gives right now.
            bool live = state != null && state.Phase == GamePhase.Party;
            int members = live ? PartyEngine.CommunityMembers(state)[(int)community] : 0;
            int points = Communities.PointsFromMembers(community, members);
            var tip = TipText.Titled(GameIcons.Tag(community) + " " + Name(community), live ? MembersText(community, members) : null);
            tip.Line(Description(community));
            if (!live) return tip;

            string now = null;
            // Gatekeepers act from 0 points (3 viewers); the others need a point first.
            if (community == Community.Gatekeepers)
            {
                int sent = Communities.GatekeeperSendBack(points);
                now = sent == int.MaxValue ? Loc.Get("community.Gatekeepers.now_all") : Loc.Get("community.Gatekeepers.now", ("value", sent));
            }
            else if (points > 0)
            {
                int value = Communities.Effect(community, points);
                int influence = 0;
                // Extra action uses: how many are left right now.
                if (community == Community.Mods || community == Community.Marketers || community == Community.Voyeurs)
                    value = PartyEngine.ExtraUsesLeft(state, community);
                // Troll Army: the Cash and Influence this stream's Risk would bring right now (both since 2026-12-08).
                else if (community == Community.Trolls)
                {
                    value = PartyEngine.TrollArmyCash(state);
                    influence = PartyEngine.TrollArmyInfluence(state);
                }
                // Lurkers: the Cash and Influence this stream's empty spaces would bring right now.
                else if (community == Community.Lurkers)
                {
                    value = PartyEngine.LurkersCash(state);
                    influence = PartyEngine.LurkersInfluence(state);
                }
                // Hype Men (2026-12-07): how many times a viewer they bring in scores on arrival right now.
                else if (community == Community.HypeMen)
                    value = Communities.HypeArrivalScorings(points);
                // Millennials (2026-12-08): what an heir gets now, Cash and Influence.
                else if (community == Community.Millennial)
                    influence = Communities.InheritanceInfluence(points);
                // Copy Pasta: the next Copy Paste is for good ({value} unused). Boomers: the seat stays ({value} unused).
                // Staff also pays Cash ({cash}; 2026-11-18).
                now = Loc.Get($"community.{community}.now", ("value", value), ("influence", influence),
                    ("cash", community == Community.Staff ? Communities.StaffCash(points) : 0));
            }
            return tip.Section().Good(now);
        }

        /// <summary>
        /// Different viewers needed in chat for a community's top bonus (its last point or Boomers level), or 0 for a
        /// community with no cap. One more than the top point: 2 viewers make the first point.
        /// </summary>
        public static int MembersForMax(Community community)
        {
            int max = Communities.MaxPoints(community);
            return max > 0 ? Communities.MembersForPoint(community, max) : 0;
        }

        /// <summary>
        /// A community's progress as different viewers in chat: "2/4 in chat" (out of what its top bonus needs), or "3 in chat"
        /// with no cap. The bonus starts at 2 different viewers, so the first step already reads 2.
        /// </summary>
        public static string MembersText(Community community, int members)
        {
            int needed = MembersForMax(community);
            return needed > 0 ? Loc.Get("community.members_max", "count", members, "max", needed) : Loc.Get("community.members", "count", members);
        }

        /// <summary>
        /// The compact effect under a Community Beats chip: "30%", "+2", "+1 [cash]"... Boomers show the chance that Early
        /// Retirement retires the Boomer (100% / 50% / 25%).
        /// </summary>
        public static string ChipEffect(Community community, int points)
        {
            int effect = Communities.Effect(community, points);
            if (Communities.IsChance(community)) return effect + "%";
            string cash = GameIcons.Tag(ResourceIcon.Cash);
            string influence = GameIcons.Tag(ResourceIcon.Influence);
            switch (community)
            {
                // Per point while nobody's here, the stream's total once there are points.
                case Community.Staff:
                    return $"+{Communities.StaffInfluence(Mathf.Max(1, points))}{influence} +{Communities.StaffCash(Mathf.Max(1, points))}{cash}";
                // Cash and Influence per point of Risk (2026-12-08: X each, X = points; per point while nobody's here).
                case Community.Trolls:
                {
                    int per = Communities.TrollArmyPerRisk(Mathf.Max(1, points));
                    return $"+{per}{cash}+{per}{influence}/{GameIcons.Tag(ResourceIcon.Risk)}";
                }
                // Cash and Influence per empty space (2026-12-08; per point while nobody's here).
                case Community.Lurkers:
                {
                    int per = Communities.LurkersPerSpace(Mathf.Max(1, points));
                    return $"+{per}{cash}+{per}{influence}" + Loc.Get("beats.per_space");
                }
                // Boomers (2026-12-08): on or off. With the point, Early Retirement keeps the seat.
                case Community.Boomer: return Loc.Get(Communities.BoomerKeepsSeat(points) ? "beats.boomer_seat_kept" : "beats.boomer_seat_lost");
                case Community.ShopControl: return $"-{Communities.ShopControlDiscount(Mathf.Max(1, points))}{cash}";
                case Community.Saboteurs: return $"+{Communities.SabotageAmount(Mathf.Max(1, points))}{cash}";
                // What a retiring Boomer leaves a Millennial (+1 Cash, then +1 Cash and +1 Influence more per point; 2026-12-08).
                case Community.Millennial:
                {
                    int extra = Communities.InheritanceInfluence(points);
                    return $"+{Communities.InheritanceAmount(points)}{cash}" + (extra > 0 ? $"+{extra}{influence}" : "");
                }
                // Viewers a Gatekeeper sends back now: 3, 6 or everyone.
                case Community.Gatekeepers:
                {
                    int sent = Communities.GatekeeperSendBack(points);
                    return sent == int.MaxValue ? Loc.Get("beats.gatekeepers_all") : "x" + sent;
                }
                // Hype Men (2026-12-07): times a brought-in viewer scores on arrival (x2 at the first point, up to x4).
                case Community.HypeMen: return "x" + Communities.HypeArrivalScorings(Mathf.Max(1, points));
                // Copy Pasta (2026-12-06): a copy lasts this stream, or is for good at the point.
                case Community.CopyPasta: return Loc.Get(Communities.CopiesForGood(points) ? "beats.copy_good" : "beats.copy_stream");
                case Community.FullStream: return $"-{effect}";
                default: return "+" + effect;
            }
        }

        /// <summary>A viewer's communities as icons with names (for tooltips), or "No community".</summary>
        public static string Inline(GuestType type)
        {
            var mask = GuestCatalog.CommunitiesOf(type);
            if (mask == CommunityMask.None) return GuestVisuals.Colored(Loc.Get("card.no_community"), UIPalette.TextDim);
            var sb = new StringBuilder();
            foreach (var community in Communities.All)
            {
                if (!Communities.Has(mask, community)) continue;
                if (sb.Length > 0) sb.Append("   ");
                sb.Append(GameIcons.Tag(community)).Append(' ').Append(GuestVisuals.Colored(Name(community), Color(community)));
            }
            return sb.ToString();
        }

        /// <summary>Just the icons, for tight spaces (Audience rows).</summary>
        public static string Icons(GuestType type)
        {
            var mask = GuestCatalog.CommunitiesOf(type);
            var sb = new StringBuilder();
            foreach (var community in Communities.All)
                if (Communities.Has(mask, community)) sb.Append(GameIcons.Tag(community));
            return sb.ToString();
        }
    }
}
