using System;
using System.Collections.Generic;

namespace DeckParty.Core
{
    /// <summary>What the hidden auction offers (one of the four, picked at random when it opens). Sent over the network: only append.</summary>
    public enum AuctionReward : byte
    {
        None = 0,
        /// <summary>The Angel Investor card (+6 Cash, +1 Influence, cancels 1 Risk) joins the winner's Audience.</summary>
        AngelInvestor = 1,
        /// <summary>The Internet Darling card (+1 Cash, +8 Influence) joins the winner's Audience.</summary>
        InternetDarling = 2,
        /// <summary>Every other player's next 2 streams start with +2 Deplatform Risk.</summary>
        RiskForRivals = 3,
        /// <summary>The winner's next 2 streams start with a Shield: 2 Deplatform Risk cancelled.</summary>
        ShieldForWinner = 4,
    }

    /// <summary>
    /// Special events (experimental, 2026-11-26): once per competitive multiplayer match (online Take Turns, Free For All and
    /// 2v2, and Couch Competitive; never single player or co-op), after the first Trophy viewer has been bought, each shop has
    /// a <see cref="AuctionChancePercent"/>% chance to open a hidden auction. Every player sees the reward and secretly bids
    /// Cash for it; the highest bid wins and pays, everyone else keeps their Cash, and a tie goes to a coin toss. A bid of 0
    /// is a pass: if nobody bids, nobody wins. The host (or the couch session) runs it; these are its rules.
    /// </summary>
    public static class SpecialEvents
    {
        /// <summary>Chance (in %) that a shop opens the hidden auction, once it can happen.</summary>
        // TESTING (2026-11-27, user request): 100 so the first shop after someone owns a Trophy viewer always opens it.
        // Put back to 10 once the auction has been tested.
        public const int AuctionChancePercent = 100;

        /// <summary>Players (seasons) an online match needs for the hidden auction to open.</summary>
        // TESTING (2026-11-27, user request): 1 so a host alone in an online competitive match gets it. Put back to 2 once a
        // single player can no longer start an online match by themselves.
        public const int AuctionMinPlayers = 1;

        /// <summary>
        /// Seconds every player has to bid online (a player who hasn't bid by then passes). The clock starts as the shop opens,
        /// while the stream's scoring may still be playing on screen, so it leaves room for that.
        /// </summary>
        public const int AuctionSeconds = 45;

        /// <summary>"+2 Risk for everyone else": Deplatform Risk added to each rival stream.</summary>
        public const int RivalRisk = 2;

        /// <summary>"+2 Shield": Deplatform Risk cancelled in each of the winner's streams.</summary>
        public const int WinnerShield = 2;

        /// <summary>How many streams the Risk and the Shield last.</summary>
        public const int EffectStreams = 2;

        /// <summary>The rewards the auction picks from (equally likely).</summary>
        public static readonly AuctionReward[] Rewards =
        {
            AuctionReward.AngelInvestor, AuctionReward.InternetDarling, AuctionReward.RiskForRivals, AuctionReward.ShieldForWinner,
        };

        /// <summary>Whether the reward is a viewer card (it joins the winner's Audience).</summary>
        public static bool IsCard(AuctionReward reward) => reward == AuctionReward.AngelInvestor || reward == AuctionReward.InternetDarling;

        /// <summary>The card a card reward gives (or false for the Risk and Shield rewards).</summary>
        public static bool TryGetCard(AuctionReward reward, out GuestType card)
        {
            switch (reward)
            {
                case AuctionReward.AngelInvestor: card = GuestType.AngelInvestor; return true;
                case AuctionReward.InternetDarling: card = GuestType.InternetDarling; return true;
                default: card = default; return false;
            }
        }

        public static bool IsValid(AuctionReward reward) => Array.IndexOf(Rewards, reward) >= 0;

        // ------------------------------------------------------------------ testing (editor menu Deck Party > Testing)

        /// <summary>
        /// Testing aid: the next shop opens the hidden auction whatever the chance, the Trophy condition or an earlier auction
        /// this match. Set by the editor menu Deck Party > Testing > Hidden Auction (on the host, or in couch play), used once.
        /// </summary>
        public static bool ForceNextAuction;

        /// <summary>Testing aid: the forced auction offers this reward (None = one at random).</summary>
        public static AuctionReward ForcedReward;

        /// <summary>Takes the forced auction (true once after <see cref="ForceNextAuction"/> was set).</summary>
        public static bool TakeForced()
        {
            if (!ForceNextAuction) return false;
            ForceNextAuction = false;
            return true;
        }

        /// <summary>The reward for this auction: the forced one while testing, else one at random.</summary>
        public static AuctionReward PickReward(int random, bool forced)
        {
            var reward = forced && IsValid(ForcedReward) ? ForcedReward : PickReward(random);
            if (forced) ForcedReward = AuctionReward.None;
            return reward;
        }

        /// <summary>The auction can open: it hasn't happened this match and someone in it owns a Trophy viewer.</summary>
        public static bool CanOpen(bool alreadyHappened, IEnumerable<PlayerState> seasons)
        {
            if (alreadyHappened || seasons == null) return false;
            foreach (var s in seasons)
                if (s != null && s.DiamondsOwned() > 0) return true;
            return false;
        }

        /// <summary>A shop's roll: <paramref name="roll"/> is 0-99.</summary>
        public static bool RollOpens(int roll) => roll >= 0 && roll < AuctionChancePercent;

        /// <summary>The reward for a random number (any non-negative int).</summary>
        public static AuctionReward PickReward(int random) => Rewards[Math.Abs(random % Rewards.Length)];

        /// <summary>The most a season can bid: the Cash it has banked.</summary>
        public static int MaxBid(PlayerState s) => s == null || s.IsGameOver ? 0 : Math.Max(0, s.Cash);

        /// <summary>
        /// The winning bidder's index in <paramref name="bids"/>: the highest bid above 0, ties broken by
        /// <paramref name="randomBelow"/> (a function giving a random number below its argument). -1 when nobody bid.
        /// </summary>
        public static int Winner(IReadOnlyList<int> bids, Func<int, int> randomBelow)
        {
            if (bids == null) return -1;
            int best = 0;
            var tied = new List<int>();
            for (int i = 0; i < bids.Count; i++)
            {
                if (bids[i] <= 0 || bids[i] < best) continue;
                if (bids[i] > best)
                {
                    best = bids[i];
                    tied.Clear();
                }
                tied.Add(i);
            }
            if (tied.Count == 0) return -1;
            if (tied.Count == 1 || randomBelow == null) return tied[0];
            return tied[Math.Max(0, Math.Min(tied.Count - 1, randomBelow(tied.Count)))];
        }
    }
}
