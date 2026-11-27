using System.Collections.Generic;
using DeckParty.Core;
using DeckParty.Networking;
using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// The hidden auction on the game screen (special event, experimental, 2026-11-26). Online, the host runs it
    /// (<see cref="DeckPartyNetSession.Auction"/>) and this shows the bid pop-up to every player still in the season, then
    /// the result. In couch play the session runs it (<see cref="LocalGameSession.Auction"/>) and this hands the controls
    /// over between the two sealed bids. The pop-up waits for the scoring sequence and the crash screens; online it closes
    /// a stream summary that's still up (the bidding clock is running), in couch play it waits for it.
    /// </summary>
    public sealed partial class GameController
    {
        [Tooltip("The hidden auction pop-up (special event). Scenes built before 2026-11-26 get one at runtime.")]
        [SerializeField] internal AuctionView auction;

        enum AuctionShown
        {
            None,
            Bidding,
            Waiting,
            Handover,
            Result,
        }

        AuctionShown m_AuctionShown;
        /// <summary>Couch: the seat the pop-up is showing (handover or bid).</summary>
        int m_AuctionSeat = -1;
        /// <summary>Couch: the hand-over to this seat has been confirmed (they're at the controls).</summary>
        int m_AuctionReadySeat = -1;
        /// <summary>Online: the bid sent while the host hasn't confirmed it yet (-1 = none).</summary>
        int m_PendingBid = -1;
        /// <summary>Online: the result already shown (the host keeps it public a few seconds).</summary>
        bool m_AuctionResultSeen;

        /// <summary>The auction pop-up is on screen (it takes the keyboard and the pad).</summary>
        bool AuctionViewOpen => auction != null && auction.IsOpen;

        void HookAuction()
        {
            if (m_Net != null) m_Net.AuctionChanged += OnNetAuctionChanged;
            if (m_Local != null) m_Local.AuctionChanged += OnCouchAuctionChanged;
        }

        void UnhookAuction()
        {
            if (m_Net != null) m_Net.AuctionChanged -= OnNetAuctionChanged;
            if (m_Local != null) m_Local.AuctionChanged -= OnCouchAuctionChanged;
        }

        void EnsureAuctionView()
        {
            if (auction != null) return;
            // Just above the stream summary (and the crash screens), below the pause menu and the dialogs.
            Transform anchor = recap != null ? recap.transform : serverDown != null ? serverDown.transform : outcomeSplash != null ? outcomeSplash.transform : null;
            if (anchor == null || anchor.parent == null) return;
            var rect = UiFactory.Rect("Auction", anchor.parent);
            UiFactory.Stretch(rect);
            rect.SetSiblingIndex(anchor.GetSiblingIndex() + 1);
            auction = rect.gameObject.AddComponent<AuctionView>();
        }

        /// <summary>Not before the stream's scoring and crash screens are over (the auction opens as the shop does).</summary>
        bool AuctionMustWait =>
            m_Scoring || (outcomeSplash != null && outcomeSplash.IsShowing) || (serverDown != null && serverDown.IsShowing) || m_GameOverShown;

        /// <summary>Each frame: opens, updates or closes the pop-up to match the auction.</summary>
        void UpdateAuction()
        {
            if (m_Net != null) UpdateNetAuction();
            else if (IsCouch) UpdateCouchAuction();
        }

        // ------------------------------------------------------------------ online

        /// <summary>The host changed the auction: a new one (or none) lets the next result show. The pop-up follows each frame.</summary>
        void OnNetAuctionChanged(AuctionNet value)
        {
            if (value.Stage != AuctionStage.Result) m_AuctionResultSeen = false;
            if (value.Stage == AuctionStage.None) m_PendingBid = -1;
        }

        void UpdateNetAuction()
        {
            if (m_Net == null || !m_Net.IsSpawned) return;
            var value = m_Net.Auction;
            if (value.Stage == AuctionStage.None || m_Net.Phase != MatchPhase.InGame)
            {
                m_PendingBid = -1;
                if (AuctionViewOpen && m_AuctionShown != AuctionShown.Result) auction.Hide();
                if (m_AuctionShown != AuctionShown.Result || !AuctionViewOpen) m_AuctionShown = AuctionShown.None;
                return;
            }
            if (AuctionMustWait) return;
            EnsureAuctionView();
            if (auction == null) return;
            if (house != null) auction.SetAvatarPrefab(house.cardPrefab);

            if (value.Stage == AuctionStage.Result)
            {
                m_PendingBid = -1;
                if (m_AuctionResultSeen) return;
                m_AuctionResultSeen = true;
                m_AuctionShown = AuctionShown.Result;
                auction.ShowResult(value.Reward, State, NetResultHeadline(value), NetResultRows(value), () => m_AuctionShown = AuctionShown.None);
                return;
            }

            // Bidding: the stream summary steps aside (the clock is running).
            if (RecapOpen) recap.Close();
            var me = State;
            bool canBid = me != null && !me.IsGameOver && m_PendingBid < 0 && !m_Net.HasBid(LocalId);
            if (canBid)
            {
                if (m_AuctionShown == AuctionShown.Bidding && auction.IsBidding) return;
                m_AuctionShown = AuctionShown.Bidding;
                auction.ShowBidding(value.Reward, me, SpecialEvents.MaxBid(me), null, () => m_Net.AuctionSecondsLeft, NetBiddingStatus, bid =>
                {
                    m_PendingBid = bid;
                    m_Net.PlaceBid(bid);
                    m_AuctionShown = AuctionShown.None;
                });
                return;
            }
            if (m_AuctionShown == AuctionShown.Waiting) return;
            m_AuctionShown = AuctionShown.Waiting;
            string title = me == null || me.IsGameOver ? Loc.Get("auction.title_watching") : Loc.Get("auction.title_bid_in");
            auction.ShowWaiting(value.Reward, me, title, () => m_Net.AuctionSecondsLeft, NetBiddingStatus);
        }

        /// <summary>"Your bid is in (6 Cash, hidden). Waiting for: Ana, Bo."</summary>
        string NetBiddingStatus()
        {
            if (m_Net == null) return null;
            var value = m_Net.Auction;
            var waiting = new List<string>();
            var teams = new HashSet<int>();
            var players = m_Net.PlayersSnapshot();
            for (int i = 0; i < players.Count; i++)
            {
                var p = players[i];
                if (!p.Connected || p.Finished || value.HasBid(i)) continue;
                if (m_Net.IsTeamMode && !teams.Add(p.Team)) continue;
                waiting.Add(m_Net.IsTeamMode ? m_Net.TeamName(p.Team) : p.DisplayName.ToString());
            }
            string mine = m_PendingBid >= 0 ? Loc.Get("auction.your_bid", "cash", GameIcons.Amount(ResourceIcon.Cash, m_PendingBid)) : null;
            string rest = waiting.Count > 0 ? Loc.Get("auction.waiting_for", "players", string.Join(", ", waiting)) : Loc.Get("auction.all_in");
            return mine != null ? mine + "   " + rest : rest;
        }

        string NetResultHeadline(AuctionNet value)
        {
            if (value.Winner == DeckPartyNetSession.NoPlayer) return Loc.Get("auction.nobody_won");
            string name = m_Net.IsTeamMode ? m_Net.TeamName(m_Net.TeamOf(value.Winner)) : m_Net.PlayerName(value.Winner);
            bool mine = value.Winner == LocalId || m_Net.SameTeam(value.Winner, LocalId);
            return Loc.Get(mine ? "auction.you_won" : "auction.they_won", ("player", GuestVisuals.Colored(name, ColorOf(value.Winner))),
                ("reward", AuctionVisuals.RewardName(value.Reward)), ("cash", GameIcons.Amount(ResourceIcon.Cash, value.WinningBid)));
        }

        List<AuctionView.ResultRow> NetResultRows(AuctionNet value)
        {
            var rows = new List<AuctionView.ResultRow>();
            var teams = new HashSet<int>();
            var players = m_Net.PlayersSnapshot();
            for (int i = 0; i < players.Count && i < AuctionNet.MaxBidders; i++)
            {
                var p = players[i];
                int bid = value.BidAt(i);
                if (bid < 0 && (!p.Connected || p.Finished)) continue;
                // A team bid once: one row for the team.
                if (m_Net.IsTeamMode && !teams.Add(p.Team)) continue;
                bool winner = value.Winner != DeckPartyNetSession.NoPlayer && (value.Winner == p.ClientId || m_Net.SameTeam(value.Winner, p.ClientId));
                rows.Add(new AuctionView.ResultRow
                {
                    Name = m_Net.IsTeamMode ? m_Net.TeamName(p.Team) : p.DisplayName.ToString(),
                    Bid = bid,
                    Colour = UIPalette.PlayerColor(p.ColorIndex),
                    Winner = winner,
                });
            }
            return rows;
        }

        // ------------------------------------------------------------------ couch play

        void OnCouchAuctionChanged()
        {
            // Redraw next frame (a new bidder, or the result).
            if (m_AuctionShown != AuctionShown.Result) m_AuctionShown = AuctionShown.None;
            if (m_Local == null || m_Local.Auction == null)
            {
                m_AuctionSeat = -1;
                m_AuctionReadySeat = -1;
            }
        }

        void UpdateCouchAuction()
        {
            var current = m_Local.Auction;
            if (current == null)
            {
                if (AuctionViewOpen && m_AuctionShown != AuctionShown.Result) auction.Hide();
                return;
            }
            // Couch play has no clock: the stream summary goes first.
            if (AuctionMustWait || RecapOpen || ModalDialog.IsOpen || pauseMenu.IsOpen) return;
            if (banner != null && banner.IsShowing) return;
            EnsureAuctionView();
            if (auction == null) return;
            if (house != null) auction.SetAvatarPrefab(house.cardPrefab);

            if (current.Resolved)
            {
                if (m_AuctionShown == AuctionShown.Result) return;
                m_AuctionShown = AuctionShown.Result;
                auction.ShowResult(current.Reward, State, CouchResultHeadline(current), CouchResultRows(current), () =>
                {
                    m_AuctionShown = AuctionShown.None;
                    m_Local.CloseAuction();
                    RenderAll();
                });
                return;
            }

            int seat = current.NextBidder;
            if (seat < 0) return;
            var bidderState = m_Local.Seat(seat);
            // First the hand-over (the other player looks away), then the sealed bid.
            if (m_AuctionReadySeat != seat)
            {
                if (m_AuctionShown == AuctionShown.Handover && m_AuctionSeat == seat) return;
                m_AuctionShown = AuctionShown.Handover;
                m_AuctionSeat = seat;
                string other = CouchName(1 - seat);
                auction.ShowHandover(current.Reward, bidderState, Loc.Get("auction.handover_title", "player", CouchName(seat)),
                    Loc.Get("auction.handover_body", "player", CouchName(seat), "other", other), Loc.Get("auction.handover_go", "player", CouchName(seat)),
                    () =>
                    {
                        m_AuctionReadySeat = seat;
                        m_AuctionShown = AuctionShown.None;
                    });
                return;
            }
            if (m_AuctionShown == AuctionShown.Bidding && m_AuctionSeat == seat) return;
            m_AuctionShown = AuctionShown.Bidding;
            m_AuctionSeat = seat;
            auction.ShowBidding(current.Reward, bidderState, SpecialEvents.MaxBid(bidderState), CouchName(seat), null,
                () => Loc.Get("auction.couch_hint"), bid =>
                {
                    m_AuctionShown = AuctionShown.None;
                    m_Local.SubmitAuctionBid(seat, bid);
                });
        }

        string CouchResultHeadline(LocalGameSession.CouchAuction current)
        {
            if (current.Winner < 0) return Loc.Get("auction.nobody_won");
            return Loc.Get("auction.they_won", ("player", CouchTag(current.Winner)), ("reward", AuctionVisuals.RewardName(current.Reward)),
                ("cash", GameIcons.Amount(ResourceIcon.Cash, current.Bids[current.Winner])));
        }

        static List<AuctionView.ResultRow> CouchResultRows(LocalGameSession.CouchAuction current)
        {
            var rows = new List<AuctionView.ResultRow>(2);
            for (int seat = 0; seat < 2; seat++)
                rows.Add(new AuctionView.ResultRow
                {
                    Name = CouchName(seat),
                    Bid = current.Bids[seat],
                    Colour = UIPalette.PlayerColor(seat),
                    Winner = current.Winner == seat,
                });
            return rows;
        }
    }
}
