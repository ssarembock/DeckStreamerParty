using System;
using System.Collections.Generic;

namespace DeckParty.Core
{
    // Special events (the hidden auction) and the shared shop between seasons (2026-11-26).
    public static partial class PartyEngine
    {
        // ================================================================== the hidden auction

        /// <summary>Why this season can't bid <paramref name="bid"/> (null when it can; 0 is a pass and always allowed).</summary>
        public static string GetBidBlocker(PlayerState s, int bid)
        {
            if (s == null || s.IsGameOver) return Err.Of("err.season_over");
            if (bid < 0) return Err.Of("err.bid_invalid");
            if (bid > SpecialEvents.MaxBid(s)) return Err.Of("err.needs_cash_banked", bid);
            return null;
        }

        /// <summary>
        /// The winner of the hidden auction pays its bid (Cash) and gets the reward: a card joins the bidding member's
        /// Audience, or the Shield waits for its next two streams. "+2 Risk for everyone else" is handed to each rival with
        /// <see cref="HitByAuction"/>. Returns the card won, or null.
        /// </summary>
        public static GuestInstance AwardAuction(PlayerState winner, int member, AuctionReward reward, int bid, List<GameEvent> ev)
        {
            if (winner == null || !SpecialEvents.IsValid(reward)) return null;
            bid = Math.Max(0, Math.Min(bid, SpecialEvents.MaxBid(winner)));
            winner.Cash -= bid;
            GuestInstance card = null;
            if (SpecialEvents.TryGetCard(reward, out var type)) card = AddGuest(winner, type, false, member);
            else if (reward == AuctionReward.ShieldForWinner) winner.AuctionShieldStreams = SpecialEvents.EffectStreams;
            Emit(ev, GameEventType.AuctionWon, card, bid, (int)reward, winner.IsTeam ? member : 0);
            return card;
        }

        /// <summary>A rival won "+2 Risk for everyone else": this season's next two streams start with the extra Risk.</summary>
        public static void HitByAuction(PlayerState rival, List<GameEvent> ev)
        {
            if (rival == null || rival.IsGameOver) return;
            rival.AuctionRiskStreams = SpecialEvents.EffectStreams;
            Emit(ev, GameEventType.AuctionRiskReceived, null, SpecialEvents.RivalRisk, SpecialEvents.EffectStreams);
        }

        /// <summary>
        /// As a stream starts: the auction's Risk (never so much that the stream starts at the limit; with rivals' raids it
        /// stops one under it) and Shield, each for its two streams.
        /// </summary>
        static void ApplyAuctionEffects(PlayerState s, List<GameEvent> ev)
        {
            if (s.AuctionRiskStreams > 0)
            {
                s.AuctionRiskStreams--;
                int room = Math.Max(0, RiskLimit(s) - 1 - s.PartyHeat);
                s.PartyAuctionRisk = Math.Min(SpecialEvents.RivalRisk, room);
                if (s.PartyAuctionRisk > 0) Emit(ev, GameEventType.AuctionRiskApplied, null, s.PartyAuctionRisk, s.AuctionRiskStreams);
            }
            if (s.AuctionShieldStreams > 0)
            {
                s.AuctionShieldStreams--;
                s.PartyAuctionShield = SpecialEvents.WinnerShield;
                Emit(ev, GameEventType.AuctionShieldApplied, null, s.PartyAuctionShield, s.AuctionShieldStreams);
            }
        }

        // ================================================================== the shared shop between seasons

        /// <summary>
        /// The shop is shared by every season in a match: each one learns how many copies of each viewer the others have taken
        /// (<see cref="PlayerState.RivalTaken"/>), so a stack that runs out for one runs out for all. Call it after anything
        /// that can change a collection (the online host, couch play and Versus the AI all do). Teammates share one season:
        /// pass it once. Returns the seasons whose numbers changed (to send again), or an empty list.
        /// </summary>
        public static List<PlayerState> SyncSharedShop(IReadOnlyList<PlayerState> seasons)
        {
            var changed = new List<PlayerState>();
            if (seasons == null || seasons.Count < 2) return changed;
            int types = GuestCatalog.Count;
            var taken = new int[seasons.Count][];
            var total = new int[types];
            for (int i = 0; i < seasons.Count; i++)
            {
                var counts = new int[types];
                if (seasons[i] != null)
                    for (int t = 0; t < types; t++)
                    {
                        counts[t] = TakenFromShop(seasons[i], (GuestType)t);
                        total[t] += counts[t];
                    }
                taken[i] = counts;
            }

            for (int i = 0; i < seasons.Count; i++)
            {
                var s = seasons[i];
                if (s == null) continue;
                bool dirty = false;
                for (int t = 0; t < types && t < s.RivalTaken.Length; t++)
                {
                    int value = total[t] - taken[i][t];
                    if (s.RivalTaken[t] == value) continue;
                    s.RivalTaken[t] = value;
                    dirty = true;
                }
                if (dirty) changed.Add(s);
            }
            return changed;
        }

        /// <summary>
        /// Seasons sharing one shop (couch play, Versus the AI): sizes the stacks for the match and shares what was taken
        /// so far. Every season must sell the same viewers.
        /// </summary>
        public static void ShareShop(IReadOnlyList<PlayerState> seasons)
        {
            if (seasons == null) return;
            foreach (var s in seasons)
                if (s != null) s.MatchPlayers = Math.Max(1, seasons.Count);
            SyncSharedShop(seasons);
        }
    }
}
