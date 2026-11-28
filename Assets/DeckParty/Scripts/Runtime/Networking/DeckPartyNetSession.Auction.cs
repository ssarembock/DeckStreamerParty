using System;
using System.Collections.Generic;
using DeckParty.Core;
using Unity.Netcode;
using UnityEngine;

namespace DeckParty.Networking
{
    /// <summary>
    /// The hidden auction online (special event, experimental, 2026-11-26; rules in <see cref="SpecialEvents"/>). Competitive
    /// modes only (Take Turns, Free For All, 2v2). Once a match, after the first Trophy viewer has been bought, each shop that
    /// opens (Take Turns: the active player's, when their stream ends; Free For All: everyone's, when it opens) has a 10%
    /// chance to start it. Every player still in the season sees the reward and has <see cref="SpecialEvents.AuctionSeconds"/>
    /// to bid Cash in secret (a team bids once: the first of the two to bid speaks for both). Shop orders and the shop timer
    /// wait until bidding is over. Then the highest bid pays and wins (a tie is a coin toss), everyone else keeps their Cash,
    /// and the bids are shown to everyone.
    /// </summary>
    public partial class DeckPartyNetSession
    {
        /// <summary>Seconds the result stays public (the pop-up can be closed sooner).</summary>
        const float AuctionResultSeconds = 8f;

        readonly NetworkVariable<AuctionNet> m_Auction = new NetworkVariable<AuctionNet>(AuctionNet.Empty);

        // Host only.
        bool m_AuctionHappened;
        /// <summary>Each season's sealed bid and who placed it (teammates share a season, so a team bids once).</summary>
        readonly Dictionary<PlayerState, (ulong bidder, int bid)> m_Bids = new Dictionary<PlayerState, (ulong, int)>();
        /// <summary>The timer that was paused while everyone bid (restarted afterwards).</summary>
        MatchTimer m_AuctionPausedTimer;
        bool m_AuctionTimerPaused;

        /// <summary>The hidden auction (stage, reward, who has bid; the bids once it's over).</summary>
        public AuctionNet Auction => m_Auction.Value;

        /// <summary>Bidding is on: shop orders wait.</summary>
        public bool AuctionBidding => m_Auction.Value.Stage == AuctionStage.Bidding;

        /// <summary>The auction opened, someone bid, or it was resolved / went away.</summary>
        public event Action<AuctionNet> AuctionChanged;

        /// <summary>Seconds left to bid (or before the result goes away).</summary>
        public float AuctionSecondsLeft => NetworkManager == null || m_Auction.Value.Stage == AuctionStage.None
            ? 0f
            : Mathf.Max(0f, (float)(m_Auction.Value.Deadline - NetworkManager.ServerTime.Time));

        /// <summary>Your sealed bid (Cash; 0 passes). One bid per season: it can't be changed.</summary>
        public void PlaceBid(int cash) => PlaceBidRpc(Mathf.Max(0, cash));

        /// <summary>Whether this player's season has already bid (your teammate's bid counts as yours).</summary>
        public bool HasBid(ulong clientId) => m_Auction.Value.HasBid(IndexOfPlayer(clientId));

        void HookAuction() => m_Auction.OnValueChanged += OnAuctionValueChanged;

        void UnhookAuction() => m_Auction.OnValueChanged -= OnAuctionValueChanged;

        void OnAuctionValueChanged(AuctionNet previous, AuctionNet current) => Raise(AuctionChanged, current);

        // ------------------------------------------------------------------ host

        /// <summary>A new match: the auction can happen once again.</summary>
        void ServerResetAuction()
        {
            m_AuctionHappened = false;
            m_AuctionTimerPaused = false;
            m_Bids.Clear();
            if (IsServer) m_Auction.Value = AuctionNet.Empty;
        }

        /// <summary>A shop just opened (see the class summary): maybe the hidden auction starts.</summary>
        void ServerMaybeOpenAuction()
        {
            if (!IsServer || Phase != MatchPhase.InGame || m_Auction.Value.Stage != AuctionStage.None) return;
            if (!MatchModes.IsCompetitive(Settings.Mode)) return;
            var seasons = new List<PlayerState>();
            foreach (var kv in DistinctGames())
                if (IsConnectedPlayer(kv.Key)) seasons.Add(kv.Value);
            if (seasons.Count < SpecialEvents.AuctionMinPlayers) return;
            // Testing (Deck Party > Testing > Hidden Auction): opens now, whatever the chance and the conditions.
            bool forced = SpecialEvents.TakeForced();
            if (!forced && (!SpecialEvents.CanOpen(m_AuctionHappened, seasons) || !SpecialEvents.RollOpens(UnityEngine.Random.Range(0, 100)))) return;

            m_AuctionHappened = true;
            m_Bids.Clear();
            var auction = AuctionNet.Empty;
            auction.Stage = AuctionStage.Bidding;
            auction.Reward = SpecialEvents.PickReward(UnityEngine.Random.Range(0, int.MaxValue), forced);
            auction.Deadline = NetworkManager.ServerTime.Time + SpecialEvents.AuctionSeconds;
            m_Auction.Value = auction;

            // The shop timer waits while everyone bids (it starts again, in full, once the auction is over).
            m_AuctionPausedTimer = m_TimerStage;
            m_AuctionTimerPaused = m_TurnDeadline.Value > 0;
            m_TurnDeadline.Value = 0;
            m_TimerKind.Value = (byte)MatchTimer.None;
            ServerHeadline("mp.auction_open");
            ServerCheckBidsIn();
        }

        [Rpc(SendTo.Server)]
        void PlaceBidRpc(int cash, RpcParams rpcParams = default)
        {
            ulong sender = rpcParams.Receive.SenderClientId;
            if (!AuctionBidding || !IsConnectedPlayer(sender) || !m_Games.TryGetValue(sender, out var season) || season.IsGameOver) return;
            if (m_Bids.ContainsKey(season))
            {
                ServerReject(sender, "mp.auction_already_bid");
                return;
            }
            var blocker = PartyEngine.GetBidBlocker(season, cash);
            if (blocker != null)
            {
                ServerReject(sender, blocker);
                return;
            }
            m_Bids[season] = (sender, cash);

            // Everyone sees that this player (and their teammate) has bid, never how much.
            var auction = m_Auction.Value;
            auction.BidMask |= SeasonMask(season);
            m_Auction.Value = auction;
            ServerCheckBidsIn();
        }

        /// <summary>The player-list bits of everyone playing this season (a team: both players).</summary>
        ulong SeasonMask(PlayerState season)
        {
            ulong mask = 0;
            for (int i = 0; i < m_Players.Count && i < 64; i++)
                if (m_Games.TryGetValue(m_Players[i].ClientId, out var s) && s == season) mask |= 1UL << i;
            return mask;
        }

        /// <summary>The seasons still in the match that can bid (connected, not over), each once.</summary>
        List<KeyValuePair<ulong, PlayerState>> AuctionBidders()
        {
            var list = new List<KeyValuePair<ulong, PlayerState>>();
            foreach (var kv in DistinctGames())
            {
                if (kv.Value.IsGameOver) continue;
                bool anyConnected = false;
                for (int i = 0; i < m_Players.Count; i++)
                    if (m_Players[i].Connected && m_Games.TryGetValue(m_Players[i].ClientId, out var s) && s == kv.Value) anyConnected = true;
                if (anyConnected) list.Add(kv);
            }
            return list;
        }

        /// <summary>Everyone still in has bid: resolve now instead of waiting for the timer.</summary>
        void ServerCheckBidsIn()
        {
            if (!AuctionBidding) return;
            foreach (var kv in AuctionBidders())
                if (!m_Bids.ContainsKey(kv.Value)) return;
            ServerResolveAuction();
        }

        /// <summary>Bidding is over: the highest bid pays and wins, the rest keep their Cash, and the bids go public.</summary>
        void ServerResolveAuction()
        {
            if (!AuctionBidding) return;
            var bidders = AuctionBidders();
            var bids = new List<int>(bidders.Count);
            foreach (var kv in bidders) bids.Add(m_Bids.TryGetValue(kv.Value, out var entry) ? Mathf.Min(entry.bid, SpecialEvents.MaxBid(kv.Value)) : 0);
            int winnerIndex = SpecialEvents.Winner(bids, n => UnityEngine.Random.Range(0, n));

            var auction = m_Auction.Value;
            var reward = auction.Reward;
            auction.Stage = AuctionStage.Result;
            auction.Deadline = NetworkManager.ServerTime.Time + AuctionResultSeconds;
            auction.Winner = NoPlayer;
            auction.WinningBid = 0;
            // The bids go public, on every player of each season.
            for (int i = 0; i < m_Players.Count && i < AuctionNet.MaxBidders; i++)
            {
                if (!m_Games.TryGetValue(m_Players[i].ClientId, out var s)) continue;
                int index = bidders.FindIndex(kv => kv.Value == s);
                auction.SetBid(i, index >= 0 ? bids[index] : -1);
            }

            if (winnerIndex >= 0)
            {
                var winnerSeason = bidders[winnerIndex].Value;
                ulong winner = m_Bids.TryGetValue(winnerSeason, out var entry) ? entry.bidder : bidders[winnerIndex].Key;
                int bid = bids[winnerIndex];
                auction.Winner = winner;
                auction.WinningBid = bid;

                var events = new List<GameEvent>();
                var card = PartyEngine.AwardAuction(winnerSeason, MemberOf(winner), reward, bid, events);
                ServerBroadcastState(winner, events);
                ServerUpdateSummary(winner);
                if (reward == AuctionReward.RiskForRivals)
                {
                    foreach (var kv in DistinctGames())
                    {
                        if (kv.Value == winnerSeason || kv.Value.IsGameOver) continue;
                        var hit = new List<GameEvent>();
                        PartyEngine.HitByAuction(kv.Value, hit);
                        ServerBroadcastState(kv.Key, hit);
                    }
                }
                ServerSyncSharedShop();

                string name = IsTeamMode ? TeamName(TeamOf(winner)) : PlayerName(winner);
                ServerHeadline(card != null
                    ? Core.Err.Of("mp.auction_won_card", name, bid) + Core.Err.Separator + Core.Err.Guest(card.Type)
                    : reward == AuctionReward.RiskForRivals
                        ? Core.Err.Of("mp.auction_won_risk", name, bid) + Core.Err.Separator + SpecialEvents.RivalRisk + Core.Err.Separator + SpecialEvents.EffectStreams
                        : Core.Err.Of("mp.auction_won_shield", name, bid) + Core.Err.Separator + SpecialEvents.WinnerShield + Core.Err.Separator + SpecialEvents.EffectStreams);
            }
            else ServerHeadline("mp.auction_no_bids");

            m_Bids.Clear();
            m_Auction.Value = auction;

            // The shop carries on: its timer starts again (in full) if one was running, unless the turn moved on meanwhile (the
            // active player left, and the next one's stream has its own timer).
            if (m_AuctionTimerPaused && m_TurnDeadline.Value <= 0 && m_TimerStage == m_AuctionPausedTimer) ServerStartTimer(m_AuctionPausedTimer);
            m_AuctionTimerPaused = false;
            ServerEvaluateProgress();
        }

        /// <summary>Each frame on the host: bidding closes at its deadline, and the result goes away after a few seconds.</summary>
        void ServerUpdateAuction()
        {
            var auction = m_Auction.Value;
            if (auction.Stage == AuctionStage.None || NetworkManager.ServerTime.Time < auction.Deadline) return;
            if (auction.Stage == AuctionStage.Bidding)
            {
                ServerResolveAuction();
                return;
            }
            var cleared = AuctionNet.Empty;
            m_Auction.Value = cleared;
        }
    }
}
