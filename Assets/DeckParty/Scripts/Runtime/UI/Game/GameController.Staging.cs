using System.Collections;
using System.Collections.Generic;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// Pacing a move in a stream (2026-12-08, user request). The engine resolves a whole move at once (a Hype Man walks in,
    /// brings two guests, they score, the Risk hits 3, DEPLATFORMED), and the board used to show the end of it in one frame.
    /// When a move holds something worth watching, the chat is played back event by event from the last live state instead:
    /// <list type="bullet">
    /// <item>each guest a viewer brings in arrives a short beat after the one before (FX Library > Pacing > Brought In Pause);</item>
    /// <item>a viewer scoring mid-stream (a Hype Man's guest on arrival, Crypto Bro...) plays its Score animation and its take
    /// flies to the menu bar, which counts up as the chips land, as in the end-of-stream scoring sequence; a Hype Man's guests
    /// also turn the panel at the bottom of the chat into a donation pop-up (StreamerAnxietyView.ShowDonation);</item>
    /// <item>a move that pushes the Risk to the limit keeps the chat on screen, full meter and all, for a moment before
    /// DEPLATFORMED (Deplatform Pause).</item>
    /// </list>
    /// It runs as a scoring sequence (<see cref="m_Scoring"/>): moves wait, a click or Space skips to the end, and a board
    /// switch stops it (<see cref="StopScoring"/>). Everything the events do (banners, sounds, the log) still happens, a segment
    /// at a time, with the snapshot's own state; the board in between is drawn from a copy of the last live state with the
    /// arrivals and departures applied in order.
    /// </summary>
    public sealed partial class GameController
    {
        /// <summary>Seconds between two viewers coming in from the door in one move (no one brought them).</summary>
        const float DoorArrivalGap = 0.15f;

        /// <summary>A move is being paced (it also sets <see cref="m_Scoring"/>).</summary>
        bool m_Staging;
        PlayerState m_StagedFinal;
        IReadOnlyList<GameEvent> m_StagedEvents;
        /// <summary>The first event not played yet: the rest (the stream's end at least) plays when the pacing finishes.</summary>
        int m_StagedNext;
        string m_StagedWho;
        string m_StagedPartner;
        /// <summary>While a paced segment's events are processed: its mid-stream scorings, held back for the staged chips.</summary>
        List<GameEvent> m_StagedScores;
        /// <summary>The frame the pacing started (a skip pressed in that frame belongs to the move that started it).</summary>
        int m_StagingFrame = -1;
        /// <summary>The frame of the last skip (click, Space, Enter, Esc, the pad's Confirm / Back) during a sequence.</summary>
        int m_SkipFrame = -1;
        /// <summary>The last time the pacing coroutine was seen running (<see cref="CheckStagingAlive"/>).</summary>
        float m_StagingAlive;

        /// <summary>Longest the pacing may go without a sign of life before it's finished for it (an error stopped it).</summary>
        const float StagingStallSeconds = 3f;

        /// <summary>
        /// From Update while a sequence runs: a paced move whose coroutine stopped (an exception in an event handler) would
        /// leave the board frozen with every move blocked; this finishes it instead.
        /// </summary>
        void CheckStagingAlive()
        {
            if (!m_Staging || Time.unscaledTime - m_StagingAlive < StagingStallSeconds) return;
            Debug.LogWarning("[DeckParty] A paced move stopped playing; showing its end.");
            FinishStaging(true);
        }

        /// <summary>
        /// Starts pacing this snapshot's events when they hold brought-in guests, mid-stream scorings or a Deplatform after
        /// something came in; false (nothing started) otherwise, or when the last live state can't be the starting point.
        /// </summary>
        bool TryStageSnapshot(PlayerState s, IReadOnlyList<GameEvent> events, string who, string partner)
        {
            var before = m_LastLive;
            // Not on top of a scoring sequence that is still playing (its board catches up when it ends).
            if (m_Scoring || s == null || events == null || events.Count == 0 || before == null) return false;
            if (before.Phase != GamePhase.Party || before.Night != s.Night) return false;
            var fx = FxLibrary.Current;

            int arrivals = 0;
            bool broughtIn = false;
            bool scores = false;
            int raidAt = -1;
            int endAt = -1;
            for (int i = 0; i < events.Count; i++)
            {
                var e = events[i];
                switch (e.Type)
                {
                    // A new stream, or one that ended with a payout: the stream pop-up / scoring sequence handle those.
                    case GameEventType.NightStarted:
                    case GameEventType.PartyEnded:
                    case GameEventType.EarlyRetirement:
                        return false;
                    case GameEventType.GuestArrived:
                        if (endAt >= 0) break;
                        if (arrivals > 0 && e.A >= 0) broughtIn = true;
                        arrivals++;
                        // The board copy needs the newcomer's card: in the last live Audience, or in the new state.
                        if (before.Find(e.GuestId) == null && s.Find(e.GuestId) == null) return false;
                        break;
                    case GameEventType.ScoredNow:
                        if (endAt < 0) scores = true;
                        break;
                    case GameEventType.PoliceRaid:
                        if (endAt < 0) endAt = raidAt = i;
                        break;
                    case GameEventType.FireMarshal:
                        if (endAt < 0) endAt = i;
                        break;
                }
            }
            // What the stream's end sets off just before it (Soft Landing's banked half, Double or Nothing's loss) belongs to it.
            while (endAt > 0 && (events[endAt - 1].Type == GameEventType.SoftLanding || events[endAt - 1].Type == GameEventType.DoubleDownLost))
                endAt--;

            bool paced = broughtIn && fx.broughtInPause > 0f;
            bool scored = scores && fx.scoringSequence;
            // The Deplatform beat: something happened in this move before the Risk hit the limit (a viewer came in, a mood flipped).
            bool beat = raidAt >= 0 && endAt > 0 && fx.deplatformPause > 0f;
            if (!paced && !scored && !beat) return false;

            m_LastLive = null;
            m_ScoringBoard = m_ViewId;
            m_StagingFrame = Time.frameCount;
            m_ScoringRoutine = StartCoroutine(StagedSnapshot(before, s, events, endAt, raidAt, beat, who, partner));
            return true;
        }

        IEnumerator StagedSnapshot(PlayerState view, PlayerState final, IReadOnlyList<GameEvent> events, int endAt, int raidAt, bool beat,
            string who, string partner)
        {
            m_Scoring = true;
            m_Staging = true;
            m_SkipScoring = false;
            m_StagedFinal = final;
            m_StagedEvents = events;
            m_StagedNext = 0;
            m_StagedWho = who;
            m_StagedPartner = partner;
            m_ChipsInFlight = 0;
            m_StagingAlive = Time.unscaledTime;

            var fx = FxLibrary.Current;
            float scale = AppSettings.AnimationTimeScale;
            int member = ViewMember;
            int end = endAt >= 0 ? endAt : events.Count;
            // The menu bar counts up from the numbers it showed as each staged chip lands.
            int tally = hud.BeginTally(view);
            // Who brought each newcomer in (-1 = the door): a guest scoring for their bringer is a donation.
            var broughtBy = new Dictionary<int, int>();
            var donations = new List<StreamerAnxietyView.Donation>();
            var donationOf = new Dictionary<int, int>();
            int arrivalsSeen = 0;
            int scorer = 0;

            while (m_StagedNext < end)
            {
                // One segment: an arrival and everything it set off (or what came before the first arrival).
                int start = m_StagedNext;
                int stop = start + 1;
                while (stop < end && events[stop].Type != GameEventType.GuestArrived) stop++;
                var first = events[start];
                if (first.Type == GameEventType.GuestArrived)
                {
                    if (arrivalsSeen > 0)
                    {
                        yield return StagedWait((first.A >= 0 ? fx.broughtInPause : DoorArrivalGap) * scale);
                        if (StagingSkipped()) break;
                    }
                    arrivalsSeen++;
                    broughtBy[first.GuestId] = first.A;
                }

                var segment = Slice(events, start, stop);
                // A viewer that scores and then leaves in the same move (Burner Account's Burn It, 2026-12-09) stays on the
                // board until its take has flown.
                var leaving = ScoredThenLeaving(segment);
                ApplyToView(view, final, segment, leaving);
                DrawStaged(view, member);
                m_StagedScores = new List<GameEvent>();
                try { ProcessEvents(final, segment, who, partner); }
                catch (System.Exception e) { Debug.LogException(e); }
                finally { m_StagedNext = stop; }
                var staged = m_StagedScores;
                m_StagedScores = null;
                AnimateCards(view);

                if (staged.Count == 0)
                {
                    if (leaving.Count > 0) RemoveFromView(view, leaving, member);
                    continue;
                }
                // The newcomer pops in, then their take flies.
                yield return StagedWait(fx.arrivalScorePause * scale);
                if (StagingSkipped()) break;
                var repeats = new Dictionary<int, int>();
                bool donated = false;
                StreamerType thanks = view.StreamerOf(member);
                foreach (var e in staged)
                {
                    repeats.TryGetValue(e.GuestId, out int repeat);
                    repeats[e.GuestId] = repeat + 1;
                    PlayStagedScore(e, repeat, tally, scorer);
                    if (repeat == 0) scorer++;
                    if (!broughtBy.TryGetValue(e.GuestId, out int bringer) || bringer < 0 || bringer != e.C) continue;
                    // One entry per guest, their repeat scorings (Hype Men points) added up.
                    if (donationOf.TryGetValue(e.GuestId, out int index))
                        donations[index] = new StreamerAnxietyView.Donation(e.Guest, donations[index].Cash + e.A, donations[index].Influence + e.B);
                    else
                    {
                        donationOf[e.GuestId] = donations.Count;
                        donations.Add(new StreamerAnxietyView.Donation(e.Guest, e.A, e.B));
                    }
                    var guest = view.Find(e.GuestId);
                    if (guest != null) thanks = view.StreamerOf(guest.Owner);
                    donated = true;
                }
                // Only while the Deplatform warning isn't up (2026-12-08 follow-up): with it on screen the warning stays and the
                // take just flies to the menu bar.
                if (donated && anxiety != null && !anxiety.IsWarningUp) anxiety.ShowDonation(thanks, donations);
                // Its take is on the way: now the viewer that scored on its way out leaves the chat.
                if (leaving.Count > 0)
                {
                    yield return StagedWait(fx.arrivalScorePause * scale);
                    RemoveFromView(view, leaving, member);
                    if (StagingSkipped()) break;
                }
            }

            if (beat && !StagingSkipped())
            {
                // Full meter, the streamer sweating: a moment before DEPLATFORMED.
                int limit = raidAt >= 0 ? events[raidAt].A : 0;
                int shown = PartyEngine.NetTrouble(view);
                if (shown < limit)
                {
                    view.PartyHeat += limit - shown;
                    DrawStaged(view, member);
                }
                yield return StagedWait(fx.deplatformPause * scale);
            }

            // The last chips land (and count) before the real totals replace the running ones.
            for (float t = 0f; m_ChipsInFlight > 0 && !StagingSkipped() && t < ChipLandingWait; t += Time.unscaledDeltaTime)
            {
                m_StagingAlive = Time.unscaledTime;
                yield return null;
            }

            m_ScoringRoutine = null;
            FinishStaging(true);
        }

        /// <summary>Waits, cut short by a skip.</summary>
        IEnumerator StagedWait(float seconds)
        {
            m_StagingAlive = Time.unscaledTime;
            for (float t = 0f; t < seconds && !StagingSkipped(); t += Time.unscaledDeltaTime)
            {
                m_StagingAlive = Time.unscaledTime;
                yield return null;
            }
            m_StagingAlive = Time.unscaledTime;
        }

        /// <summary>A skip pressed after the pacing began (the press that made the move doesn't count).</summary>
        bool StagingSkipped() => m_SkipScoring && m_SkipFrame > m_StagingFrame;

        static List<GameEvent> Slice(IReadOnlyList<GameEvent> events, int start, int stop)
        {
            var list = new List<GameEvent>(Mathf.Max(0, stop - start));
            for (int i = start; i < stop && i < events.Count; i++) list.Add(events[i]);
            return list;
        }

        /// <summary>The viewers that score mid-stream and then leave the chat in this segment (in that order).</summary>
        static HashSet<int> ScoredThenLeaving(IReadOnlyList<GameEvent> segment)
        {
            var leaving = new HashSet<int>();
            var scored = new HashSet<int>();
            foreach (var e in segment)
            {
                if (e.Type == GameEventType.ScoredNow) scored.Add(e.GuestId);
                else if (e.Type == GameEventType.GuestRemoved && scored.Contains(e.GuestId)) leaving.Add(e.GuestId);
            }
            return leaving;
        }

        /// <summary>The held-back departures leave the board copy now.</summary>
        void RemoveFromView(PlayerState view, HashSet<int> leaving, int member)
        {
            foreach (int id in leaving) view.House.Remove(id);
            leaving.Clear();
            DrawStaged(view, member);
        }

        /// <summary>The segment's arrivals and departures, on the board copy (<paramref name="holdBack"/>: departures that wait).</summary>
        static void ApplyToView(PlayerState view, PlayerState final, IReadOnlyList<GameEvent> segment, HashSet<int> holdBack = null)
        {
            foreach (var e in segment)
            {
                switch (e.Type)
                {
                    case GameEventType.GuestArrived:
                    {
                        int id = e.GuestId;
                        var mine = view.Find(id);
                        // The newcomer as the move left them (their state this stream), while the stream goes on; after a
                        // Deplatform / Server Down the new state's per-stream details are cleared, so the copy's own card stays.
                        var theirs = final.Phase == GamePhase.Party || mine == null ? final.Find(id) : null;
                        if (theirs != null)
                        {
                            int index = mine != null ? view.Rolodex.IndexOf(mine) : -1;
                            if (index >= 0) view.Rolodex[index] = theirs;
                            else view.Rolodex.Add(theirs);
                        }
                        else if (mine == null) break;
                        view.Pool.Remove(id);
                        view.Excluded.Remove(id);
                        if (!view.House.Contains(id)) view.House.Insert(Mathf.Clamp(e.B, 0, view.House.Count), id);
                        break;
                    }
                    case GameEventType.GuestRemoved:
                        if (holdBack == null || !holdBack.Contains(e.GuestId)) view.House.Remove(e.GuestId);
                        break;
                }
            }
        }

        /// <summary>The chat, the controls, the Community Beats and the Risk from the board copy (what <see cref="RenderAll"/>
        /// draws in a stream, without touching the shop or the side panel).</summary>
        void DrawStaged(PlayerState view, int member)
        {
            CommunityVisuals.LiveState = view;
            hud.Render(view, member);
            SetTeamSideNames(view);
            house.Render(view);
            // The action buttons stay as they were (they're inert while the move plays: m_Scoring). Single player only has
            // its own board, which acts (ApplyCardStates needs the session to explain a board that can't).
            bool act = CanAct;
            if (act || m_Net != null) ApplyCardStates(view, act);
            partyControls.Render(view, Targeting, act, member);
            if (communityBeats != null) communityBeats.Render(view);
            RenderLinks(view);

            int trouble = PartyEngine.NetTrouble(view);
            int riskLimit = PartyEngine.RiskLimit(view);
            bool anxious = trouble >= riskLimit - 1;
            background.SetEnergy(view.Occupancy / (float)Mathf.Max(1, view.Capacity));
            background.SetRisk(trouble / (float)Mathf.Max(1, riskLimit - 1));
            effects.SetDanger(anxious ? 1f : 0f);
            if (anxiety != null) anxiety.Set(anxious, view.StreamerOf(member));
            if (overlay != null) overlay.Render(view);
        }

        /// <summary>One mid-stream scoring: the card plays Score and its take flies to the menu bar, counting it up as it lands.</summary>
        /// <param name="repeat">0 for the viewer's first scoring in this move; 1, 2... for a Hype Man guest's extra scorings
        /// (their chips follow a beat later, marked x2, x3...).</param>
        void PlayStagedScore(GameEvent e, int repeat, int tally, int order)
        {
            var card = house.FindCard(e.GuestId);
            if (card == null)
            {
                hud.Tally(tally, e.A, e.B, 0);
                return;
            }
            if (repeat == 0)
            {
                if (card.Portrait == null || !card.Portrait.Play(CharacterState.Score)) Fx.Play(FxCue.ScoreTick, card.AnimRoot);
                else Fx.Play(FxCue.ScoreTick, card.AnimRoot, 0.6f);
                AudioService.PlayPitched(Sfx.Coin, 1f + order * 0.06f, 0.8f);
            }
            if (card.Fx != null) card.Fx.Pulse(CardPulse.Shine, repeat == 0 ? 0.7f : 1f);
            string mark = repeat > 0 ? GameIcons.Tag(Community.HypeMen) + GuestVisuals.Colored("x" + (repeat + 1), CommunityVisuals.Color(Community.HypeMen)) : null;
            FlyResources(card.AnimRoot.position, e.A, e.B, false, mark, tally, repeat * ScoredNowRepeatGap);
        }

        /// <summary>
        /// The pacing is over (or cut short). <paramref name="play"/>: the events not played yet (the stream's end, or
        /// everything after a skip) play now with the real state, as an unpaced move would. <paramref name="superseded"/>: a newer
        /// snapshot of this board is about to be handled, so only the leftover events play (no render), and the move's end state
        /// becomes the last live state the new one starts from.
        /// </summary>
        void FinishStaging(bool play, bool superseded = false)
        {
            if (!m_Staging) return;
            if (m_ScoringRoutine != null) StopCoroutine(m_ScoringRoutine);
            m_ScoringRoutine = null;

            var final = m_StagedFinal;
            var rest = m_StagedEvents != null ? Slice(m_StagedEvents, m_StagedNext, m_StagedEvents.Count) : new List<GameEvent>();
            string who = m_StagedWho;
            string partner = m_StagedPartner;
            m_Staging = false;
            m_Scoring = false;
            m_SkipScoring = false;
            m_StagedScores = null;
            m_StagedFinal = null;
            m_StagedEvents = null;
            m_ChipsInFlight = 0;
            hud.EndTally();
            if (!play || final == null) return;

            // The board must come back whatever an event handler does.
            try { ProcessEvents(final, rest, who, partner); }
            catch (System.Exception e) { Debug.LogException(e); }
            if (superseded)
            {
                m_LastLive = final.Phase == GamePhase.Party ? final.Clone() : null;
                return;
            }
            RenderAll();
            PlayCardAnimations(View ?? final, rest);
        }
    }
}
