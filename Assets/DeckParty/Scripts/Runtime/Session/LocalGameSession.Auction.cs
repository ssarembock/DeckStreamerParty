using System;
using System.Collections.Generic;
using DeckParty.Core;

namespace DeckParty
{
    /// <summary>
    /// Couch Competitive's hidden auction (special event, experimental, 2026-11-26; rules in <see cref="SpecialEvents"/>). Once
    /// a match, after a Trophy viewer has been bought, a shop may open it. Both players bid in turn on the one screen (the
    /// game hands the controls over and hides the first bid), then it's resolved: the highest bid pays and wins, a tie is a
    /// coin toss, a bid of 0 is a pass. Nothing else can be done until both have bid.
    /// </summary>
    public sealed partial class LocalGameSession
    {
        /// <summary>The couch auction in progress (null when there is none).</summary>
        public sealed class CouchAuction
        {
            public AuctionReward Reward;
            /// <summary>Each seat's bid (-1 = not bid yet).</summary>
            public readonly int[] Bids = { -1, -1 };
            /// <summary>The seat that bids first (the player whose shop opened it).</summary>
            public int FirstSeat;
            /// <summary>Both have bid and the winner was paid (see <see cref="Winner"/>).</summary>
            public bool Resolved;
            /// <summary>The winning seat (-1 = nobody bid).</summary>
            public int Winner = -1;
            /// <summary>The seat whose turn it is to bid (-1 once both have).</summary>
            public int NextBidder => Bids[FirstSeat] < 0 ? FirstSeat : Bids[1 - FirstSeat] < 0 ? 1 - FirstSeat : -1;
        }

        bool m_AuctionHappened;
        readonly Random m_AuctionRandom = new Random();

        /// <summary>The hidden auction in progress, from its opening until the screen closes it (<see cref="CloseAuction"/>).</summary>
        public CouchAuction Auction { get; private set; }

        /// <summary>The auction is waiting for bids (commands are refused until both players have bid).</summary>
        public bool AuctionOpen => Auction != null && !Auction.Resolved;

        /// <summary>The auction opened, took a bid or was resolved.</summary>
        public event Action AuctionChanged;

        /// <summary>A shop just opened: once a match, after a Trophy viewer was bought, the auction may open (10%).</summary>
        void TryOpenAuction()
        {
            if (!IsCouch || Auction != null || CouchOver || TurnPending) return;
            // Testing (Deck Party > Testing > Hidden Auction): opens now, whatever the chance and the conditions.
            bool forced = SpecialEvents.TakeForced();
            if (!forced && (!SpecialEvents.CanOpen(m_AuctionHappened, m_Seats) || !SpecialEvents.RollOpens(m_AuctionRandom.Next(100)))) return;
            m_AuctionHappened = true;
            Auction = new CouchAuction
            {
                Reward = SpecialEvents.PickReward(m_AuctionRandom.Next(), forced),
                FirstSeat = ActiveSeat,
            };
            AuctionChanged?.Invoke();
        }

        /// <summary>A seat's sealed bid (0 = pass). Once both are in, the auction is resolved and both seasons update.</summary>
        public void SubmitAuctionBid(int seat, int bid)
        {
            var auction = Auction;
            if (auction == null || auction.Resolved || seat < 0 || seat > 1 || seat != auction.NextBidder) return;
            var s = m_Seats[seat];
            var blocker = PartyEngine.GetBidBlocker(s, bid);
            if (blocker != null)
            {
                CommandRejected?.Invoke(blocker);
                return;
            }
            auction.Bids[seat] = bid;
            if (auction.NextBidder < 0) ResolveAuction(auction);
            AuctionChanged?.Invoke();
        }

        void ResolveAuction(CouchAuction auction)
        {
            auction.Resolved = true;
            auction.Winner = SpecialEvents.Winner(auction.Bids, n => m_AuctionRandom.Next(n));
            if (auction.Winner < 0) return;

            var winner = m_Seats[auction.Winner];
            var loser = m_Seats[1 - auction.Winner];
            var winnerEvents = new List<GameEvent>();
            var loserEvents = new List<GameEvent>();
            PartyEngine.AwardAuction(winner, 0, auction.Reward, auction.Bids[auction.Winner], winnerEvents);
            if (auction.Reward == AuctionReward.RiskForRivals) PartyEngine.HitByAuction(loser, loserEvents);
            SyncSharedShop();

            // The board on screen is the active seat's; the other season goes out as the rival's.
            bool winnerOnScreen = auction.Winner == ActiveSeat;
            StateChanged?.Invoke(State, winnerOnScreen ? winnerEvents : loserEvents);
            var offScreenEvents = winnerOnScreen ? loserEvents : winnerEvents;
            if (offScreenEvents.Count > 0) RivalChanged?.Invoke(Rival, offScreenEvents);
        }

        /// <summary>The screen has shown the result: the auction is over and the shop carries on.</summary>
        public void CloseAuction()
        {
            if (Auction == null || !Auction.Resolved) return;
            Auction = null;
            AuctionChanged?.Invoke();
        }
    }
}
