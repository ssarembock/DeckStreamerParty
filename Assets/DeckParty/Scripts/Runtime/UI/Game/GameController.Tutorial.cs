using System.Collections.Generic;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// Puzzles (2026-12-05): the interactive tutorial, the puzzle map's first level, and the way back to the map.
    /// <para>The tutorial is a normal season on the hidden tutorial set (<see cref="ScenarioCatalog.TutorialScenarioId"/>,
    /// fixed seed, not saved) streamed by The Student (<see cref="StreamerType.TheStudent"/>, a tutorial-only streamer), with
    /// <see cref="TutorialOverlay"/> on top.</para>
    /// <para>2026-12-07 (second batch): it is spread over several streams and shops, and every step that asks for something
    /// only lets that one move through (<see cref="TutorialBlocks"/>; anything else gets a "follow the tutorial" notice).
    /// Since the fourth batch (2026-12-07) a Deplatform lesson is stream 2 and shop 2, and the parts after it moved up one:</para>
    /// <list type="bullet">
    /// <item>Stream 1 (<see cref="PartyEngine.TutorialOpening"/>): adding viewers, the chat, Risk, fill the chat (End the
    /// Stream waits until it's full), the Cash / Influence under each viewer, then End the Stream (and a word on ending early).</item>
    /// <item>Shop 1: what the shop is, buy the Chat Admin, raise the Sub Cap, Trophy viewers, Go Live.</item>
    /// <item>Stream 2 (<see cref="PartyEngine.TutorialDeplatformStream"/>): add viewers (ending early is locked); at 2 Risk a
    /// warning, then the third Ineffective Troll gets the stream Deplatformed; what that means, then the Temporary Ban (only a
    /// viewer carrying Risk can be picked, the trolls ringed in the picker).</item>
    /// <item>Shop 2: nothing is affordable (the shop spotlit, Cash and Influence ringed), Go Live. The money is fixed:
    /// <see cref="PartyEngine.SteadyTutorialStream"/> and stream 1's queue pay exactly 5 Cash, so 1 Cash is left after the
    /// Chat Admin (a Loyal Fan costs 2).</item>
    /// <item>Stream 3 (<see cref="PartyEngine.TutorialAdminStream"/>): the Chat Admin's action, two Ineffective Trolls, the
    /// Chat Admin kicks one back into the queue (it may join again later), fill the chat, end it.</item>
    /// <item>Shop 3: communities (a gentle start, their icons on the cards ringed), the Hype Men, buy the Marketing Manager,
    /// The Student's active (every price 0, the old ones struck through), buy the Online Journalist, Go Live.</item>
    /// <item>Stream 4 (<see cref="PartyEngine.TutorialHypeStream"/>): bring in the Marketing Manager, who brings a viewer
    /// that scores at once; then the Sub Cap (the seats spotlit) and the last panel: Keep Playing or Back to the Map.</item>
    /// </list>
    /// <para>After Keep Playing the controls are free, and five things get one pop-up each, the first time they happen
    /// (queued when two come at once): Core Fanbase's first point, the first Trophy viewer in chat, the Trophy goal reached in
    /// chat (you can end the stream and win now; skipped if it's no longer true by its turn), Remove a Viewer (hovered,
    /// focused or pressed) and the first Server Down. (The Deplatform pop-up went with the fourth batch: stream 2 teaches it.)</para>
    /// <para>2026-12-07 (third batch): the tutorial is won with <see cref="GameRules.TutorialTrophiesToWin"/> (3) Trophies,
    /// set in <see cref="PartyEngine.CreateGame"/>. Each stream's count pop-up plays first; no tutorial panel shows (or
    /// stays) while it's on screen (<see cref="BannerView.IsShowingStreamCount"/>, <see cref="BannerView.IsBusy"/>).</para>
    /// <para>Skip (any guided step) asks first, then counts the tutorial as skipped and goes back to the map.
    /// Text: CSV tutorial.*. Look: UI Skin > Tutorial.</para>
    /// </summary>
    public sealed partial class GameController
    {
        enum TutorialStep
        {
            Off,
            // --- stream 1 ---
            Welcome,
            AddViewer,
            YourChat,
            Risk,
            /// <summary>Add viewers until the chat is full (End the Stream is locked until then).</summary>
            FillChat,
            /// <summary>The Cash / Influence under each viewer, ringed: what they earn when the stream is scored.</summary>
            ScoreValues,
            /// <summary>End the Stream, and you don't have to wait for a full chat to do it.</summary>
            EndStream,
            // --- a guided stream that went wrong anyway (a fallback: the fixed queues can't) ---
            EndedBadly,
            Ban,
            // --- shop 1 ---
            Shop,
            /// <summary>Buy the Chat Admin (the only card that can be bought).</summary>
            BuyChatAdmin,
            /// <summary>Raise the Sub Cap with Influence.</summary>
            RaiseSubCap,
            Trophies,
            GoLive,
            // --- stream 2: the Deplatform lesson (2026-12-07, fourth batch) ---
            /// <summary>Add viewers (End the Stream is locked): Ineffective Troll, Loyal Fan, Ineffective Troll.</summary>
            RiskyStream,
            /// <summary>2 Risk, spotlit: one more and you're Deplatformed. Normally you'd end it now; this time add one more.</summary>
            RiskWarning,
            /// <summary>Deplatformed: what it means (nothing scores, the viewers stay). The ban picker is open under it.</summary>
            DeplatformLesson,
            /// <summary>The Temporary Ban: pick a viewer carrying Risk (the trolls are ringed in the picker).</summary>
            TempBan,
            // --- shop 2 ---
            /// <summary>The stream paid nothing, so nothing is affordable: the shop spotlit, Cash and Influence ringed.</summary>
            NothingToBuy,
            GoLiveBroke,
            // --- stream 3 ---
            /// <summary>The Chat Admin is first in the queue: add it.</summary>
            AdminStream,
            /// <summary>The Chat Admin in chat, spotlit: viewers with actions.</summary>
            ChatAdmin,
            /// <summary>Two more viewers: two Ineffective Trolls, 2 Risk.</summary>
            AddTrolls,
            /// <summary>The Chat Admin removes one Ineffective Troll (the only action allowed).</summary>
            RemoveTroll,
            /// <summary>Fill the chat to the new Sub Cap.</summary>
            FillAgain,
            EndAdminStream,
            // --- shop 3 ---
            /// <summary>What communities are (a gentle start): every card's community icons ringed.</summary>
            Communities,
            /// <summary>The Hype Men in the shop, ringed: they bring viewers in and score them at once.</summary>
            HypeMen,
            /// <summary>Buy the Marketing Manager.</summary>
            BuyMarketing,
            /// <summary>The Student's active (first mention of streamer actives): the next viewer is free.</summary>
            StudentDiscount,
            /// <summary>Every price is 0: buy the Online Journalist.</summary>
            BuyFree,
            GoLiveAgain,
            // --- stream 4 ---
            /// <summary>The Marketing Manager is first in the queue: add it and watch who it brings.</summary>
            HypeStream,
            /// <summary>The Sub Cap, the seats spotlit: a Hype Man's guests can push a full chat past it.</summary>
            SubCap,
            Done,
            // --- after Keep Playing: once each per run (no Deplatform pop-up since the fourth batch: stream 2 teaches it) ---
            InfoCoreFanbase,
            InfoTrophy,
            /// <summary>The chat holds enough Trophy viewers to win (3 in the tutorial): end the stream now and win.</summary>
            InfoTrophyGoal,
            InfoRemoveViewer,
            InfoServerDown,
        }

        /// <summary>The guided steps in their seven parts: "Step 3 of 7" counts within the part (the fallbacks aren't counted).</summary>
        static readonly TutorialStep[][] s_TutorialParts =
        {
            new[]
            {
                TutorialStep.Welcome, TutorialStep.AddViewer, TutorialStep.YourChat, TutorialStep.Risk, TutorialStep.FillChat,
                TutorialStep.ScoreValues, TutorialStep.EndStream,
            },
            new[] { TutorialStep.Shop, TutorialStep.BuyChatAdmin, TutorialStep.RaiseSubCap, TutorialStep.Trophies, TutorialStep.GoLive },
            new[] { TutorialStep.RiskyStream, TutorialStep.RiskWarning, TutorialStep.DeplatformLesson, TutorialStep.TempBan },
            new[] { TutorialStep.NothingToBuy, TutorialStep.GoLiveBroke },
            new[]
            {
                TutorialStep.AdminStream, TutorialStep.ChatAdmin, TutorialStep.AddTrolls, TutorialStep.RemoveTroll, TutorialStep.FillAgain,
                TutorialStep.EndAdminStream,
            },
            new[]
            {
                TutorialStep.Communities, TutorialStep.HypeMen, TutorialStep.BuyMarketing, TutorialStep.StudentDiscount, TutorialStep.BuyFree,
                TutorialStep.GoLiveAgain,
            },
            new[] { TutorialStep.HypeStream, TutorialStep.SubCap },
        };

        /// <summary>AddTrolls: viewers to add before the Chat Admin's turn.</summary>
        const int TutorialTrollArrivals = 2;
        /// <summary>HypeStream moves on after this many arrivals even without a Hype Man's guest (a different queue).</summary>
        const int HypeStreamFallbackArrivals = 3;
        /// <summary>The "follow the tutorial" notice at most this often (seconds).</summary>
        const float TutorialNudgeGap = 1.5f;
        /// <summary>The Sub Cap waits this long after the Hype Man's guest arrives, so its arrival score can be seen first.</summary>
        const float SubCapDelay = 1.6f;
        /// <summary>A pop-up about a viewer who just joined (Core Fanbase, Trophy) waits for the arrival to play.</summary>
        const float ArrivalPopUpDelay = 0.9f;

        /// <summary>This season was started from the puzzle map (a level, the tutorial or Free Play): its menus lead back there.</summary>
        string m_PuzzleLevel;
        bool m_PuzzleRun;
        bool m_TutorialRun;
        TutorialStep m_Tutorial;
        bool m_TutorialDirty;
        TutorialOverlay m_TutorialOverlay;
        /// <summary>Viewers that had joined the chat when the current step began (AddTrolls / ThirdStream count from it).</summary>
        int m_TutorialArrivals;
        int m_TutorialArrivalsAtStep;
        /// <summary>
        /// The next stream pop-up held back while the tutorial's last panel is up (it used to cover it): shown on Keep Playing,
        /// dropped on Back to the Map. 0 = none.
        /// </summary>
        int m_TutorialHeldNight;
        string m_TutorialHeldWhose;
        /// <summary>Keep Playing was pressed: the controls are free, only the one-time information pop-ups are left.</summary>
        bool m_TutorialFree;
        /// <summary>The one-time pop-ups this run has shown or queued (each shows once), and the ones waiting their turn.</summary>
        readonly HashSet<TutorialStep> m_TutorialInfoSeen = new HashSet<TutorialStep>();
        readonly List<TutorialStep> m_TutorialInfoQueue = new List<TutorialStep>();
        /// <summary>The Trophy viewer the Trophy pop-up points at (-1 = none).</summary>
        int m_TutorialTrophyId = -1;
        /// <summary>The current step shows from this time on (a short pause after the event that started it).</summary>
        float m_TutorialShowAt;
        float m_TutorialNudgeAt = -10f;

        /// <summary>The tutorial is showing a step (its panel may be hidden for a moment by a pop-up).</summary>
        bool TutorialActive => m_TutorialRun && m_Tutorial != TutorialStep.Off;

        /// <summary>
        /// Puzzle map seasons: classic solo seasons (Puzzles is the only way to start one), the tutorial included. Finishing
        /// or quitting goes back to the map.
        /// </summary>
        bool IsPuzzleRun => m_PuzzleRun && m_Net == null && !IsCouch && !m_LaunchVersus;

        /// <summary>Remembers where this season came from (StartLocal, before the session exists).</summary>
        void NotePuzzleLaunch(SinglePlayerLaunch launch, PlayerState state)
        {
            m_TutorialRun = launch != null && launch.Tutorial;
            m_TutorialFromHowToPlay = m_TutorialRun && launch.FromHowToPlay;
            m_PuzzleLevel = launch != null ? launch.PuzzleLevel : null;
            // A season continued from a Puzzles level's save goes back to the map too (its launch names the level and its slot).
            m_PuzzleRun = m_TutorialRun || !string.IsNullOrEmpty(m_PuzzleLevel) || (launch != null && SaveSlots.IsPuzzle(launch.SaveSlot));
            // The map's marker shows who last played each level (2026-12-06); the tutorial is always The Student's.
            if (!m_TutorialRun && !string.IsNullOrEmpty(m_PuzzleLevel) && m_PuzzleLevel != PuzzleLibrary.FreePlayId && state != null)
                PuzzleProgress.NoteStreamer(m_PuzzleLevel, state.StreamerOf(0));
        }

        /// <summary>The tutorial was started from How to Play (2026-12-06): its exits lead back there, not to the Puzzles map.</summary>
        bool m_TutorialFromHowToPlay;

        /// <summary>Back to the menus: How to Play after the tutorial started there, the puzzle map after a puzzle season, else the main menu.</summary>
        void GoHome()
        {
            if (IsPuzzleRun && m_TutorialFromHowToPlay) SceneFlow.GoToHowToPlay();
            else if (IsPuzzleRun) SceneFlow.GoToPuzzleMap();
            else SceneFlow.GoToMainMenu();
        }

        /// <summary>The caption of the button that leaves a puzzle season: Back to How to Play or Back to the Map.</summary>
        string BackHomeCaption => m_TutorialFromHowToPlay ? Loc.Get("tutorial.back_to_howto") : Loc.Get("tutorial.back_to_map");

        // ================================================================== starting

        /// <summary>Called once the session exists (Start): the tutorial opens on its first step.</summary>
        void SetupTutorial()
        {
            if (!m_TutorialRun || State == null) return;
            m_TutorialOverlay = TutorialOverlay.Create();
            m_TutorialOverlay.NextClicked += OnTutorialNext;
            m_TutorialOverlay.ExtraClicked += OnTutorialExtra;
            m_TutorialOverlay.SkipClicked += AskSkipTutorial;
            m_TutorialArrivals = State.House.Count;
            EnterTutorial(TutorialStep.Welcome);
        }

        void TeardownTutorial()
        {
            if (m_TutorialOverlay != null) Destroy(m_TutorialOverlay.gameObject);
            m_TutorialOverlay = null;
        }

        // ================================================================== moving on

        void EnterTutorial(TutorialStep step, float delay = 0f)
        {
            m_Tutorial = step;
            m_TutorialArrivalsAtStep = m_TutorialArrivals;
            m_TutorialDirty = true;
            m_TutorialShowAt = Time.unscaledTime + Mathf.Max(0f, delay);
            if (step == TutorialStep.Done) PuzzleProgress.CompleteTutorial();
            if (step == TutorialStep.Off && m_TutorialOverlay != null) m_TutorialOverlay.Close();
        }

        static bool IsTutorialInfo(TutorialStep step) => step >= TutorialStep.InfoCoreFanbase;

        /// <summary>
        /// The next stream pop-up while the tutorial's last panel is up: held until its Keep Playing (true = held, the caller
        /// shows nothing now). Other steps let it show; a step that starts with a stream waits for it to go (UpdateTutorial).
        /// </summary>
        bool HoldStreamCountForTutorial(int night, string whose)
        {
            if (!m_TutorialRun || m_Tutorial != TutorialStep.Done) return false;
            m_TutorialHeldNight = night;
            m_TutorialHeldWhose = whose;
            return true;
        }

        /// <summary>Keep Playing: the next stream pop-up that waited for the tutorial's last panel.</summary>
        void ReleaseHeldStreamCount()
        {
            int night = m_TutorialHeldNight;
            m_TutorialHeldNight = 0;
            var s = State;
            if (night <= 0 || s == null || s.Night != night || s.IsGameOver) return;
            AnnounceStream(s, night, m_TutorialHeldWhose);
        }

        /// <summary>Every snapshot of your own season: the game's events move the steps on.</summary>
        void TutorialOnState(PlayerState s, IReadOnlyList<GameEvent> events)
        {
            if (!m_TutorialRun || s == null) return;
            if (!TutorialActive && !m_TutorialFree) return;
            if (events != null)
                foreach (var e in events)
                    if (e.Type == GameEventType.GuestArrived) m_TutorialArrivals++;

            // The season ended (unlikely in a tutorial): it's done.
            if (s.IsGameOver)
            {
                if (!m_TutorialFree && m_Tutorial != TutorialStep.Done) PuzzleProgress.CompleteTutorial();
                m_TutorialFree = false;
                m_TutorialInfoQueue.Clear();
                EnterTutorial(TutorialStep.Off);
                return;
            }

            bool deplatformed = HasEvent(events, GameEventType.PoliceRaid);
            bool serverDown = HasEvent(events, GameEventType.FireMarshal);
            bool wentBadly = deplatformed || serverDown;
            bool streamEnded = wentBadly || HasEvent(events, GameEventType.PartyEnded);
            bool newStream = HasEvent(events, GameEventType.NightStarted);

            // After Keep Playing: the one-time pop-ups, each the first time its moment comes.
            if (m_TutorialFree)
            {
                QueueTutorialInfos(s, events, serverDown);
                if (!TutorialActive) ShowNextTutorialInfo();
                return;
            }

            switch (m_Tutorial)
            {
                case TutorialStep.Welcome:
                case TutorialStep.AddViewer:
                case TutorialStep.YourChat:
                case TutorialStep.Risk:
                case TutorialStep.FillChat:
                case TutorialStep.ScoreValues:
                case TutorialStep.EndStream:
                case TutorialStep.RiskyStream:
                case TutorialStep.RiskWarning:
                case TutorialStep.AdminStream:
                case TutorialStep.ChatAdmin:
                case TutorialStep.AddTrolls:
                case TutorialStep.RemoveTroll:
                case TutorialStep.FillAgain:
                case TutorialStep.EndAdminStream:
                case TutorialStep.HypeStream:
                case TutorialStep.SubCap:
                    if (streamEnded || s.Phase != GamePhase.Party)
                    {
                        // Stream 2 is meant to be Deplatformed: its lesson. Anywhere else it's the fallback.
                        bool lesson = deplatformed && (m_Tutorial == TutorialStep.RiskyStream || m_Tutorial == TutorialStep.RiskWarning);
                        EnterTutorial(lesson ? TutorialStep.DeplatformLesson
                            : wentBadly || s.Phase == GamePhase.RaidBlame ? TutorialStep.EndedBadly : ShopStepFor(s));
                        NoteTutorialOutcomes(serverDown);
                        return;
                    }
                    TutorialStreamProgress(s, events);
                    break;

                case TutorialStep.EndedBadly:
                case TutorialStep.Ban:
                case TutorialStep.DeplatformLesson:
                case TutorialStep.TempBan:
                    if (newStream || s.Phase == GamePhase.Party) EnterTutorial(StreamStepFor(s));
                    // The ban is picked: the shop. (The panels with Next move on with it.)
                    else if ((m_Tutorial == TutorialStep.Ban || m_Tutorial == TutorialStep.TempBan) && s.Phase == GamePhase.Planning)
                        EnterTutorial(ShopStepFor(s));
                    break;

                case TutorialStep.Shop:
                case TutorialStep.BuyChatAdmin:
                case TutorialStep.RaiseSubCap:
                case TutorialStep.Trophies:
                case TutorialStep.GoLive:
                case TutorialStep.NothingToBuy:
                case TutorialStep.GoLiveBroke:
                    if (newStream || s.Phase == GamePhase.Party)
                    {
                        EnterTutorial(StreamStepFor(s));
                        return;
                    }
                    if (m_Tutorial == TutorialStep.BuyChatAdmin && HasEvent(events, GameEventType.GuestPurchased)) EnterTutorial(AfterChatAdmin(s));
                    else if (m_Tutorial == TutorialStep.RaiseSubCap && HasEvent(events, GameEventType.HouseExpanded)) EnterTutorial(TutorialStep.Trophies);
                    break;

                case TutorialStep.Communities:
                case TutorialStep.HypeMen:
                case TutorialStep.BuyMarketing:
                case TutorialStep.StudentDiscount:
                case TutorialStep.BuyFree:
                case TutorialStep.GoLiveAgain:
                    if (newStream || s.Phase == GamePhase.Party)
                    {
                        EnterTutorial(StreamStepFor(s));
                        return;
                    }
                    if (m_Tutorial == TutorialStep.BuyMarketing && HasEvent(events, GameEventType.GuestPurchased)) EnterTutorial(AfterMarketing(s));
                    // Student Discount used: every price is 0, so buy the Online Journalist.
                    else if (m_Tutorial == TutorialStep.StudentDiscount && HasEvent(events, GameEventType.FreeBuyArmed)) EnterTutorial(AfterDiscount(s));
                    else if (m_Tutorial == TutorialStep.BuyFree && HasEvent(events, GameEventType.GuestPurchased)) EnterTutorial(TutorialStep.GoLiveAgain);
                    break;
            }
        }

        /// <summary>The stream steps that move on by themselves (arrivals, a full chat, the Chat Admin's action, a Hype Man's guest).</summary>
        void TutorialStreamProgress(PlayerState s, IReadOnlyList<GameEvent> events)
        {
            bool arrived = HasEvent(events, GameEventType.GuestArrived);
            bool full = s.SideFull(m_Member);
            switch (m_Tutorial)
            {
                case TutorialStep.AddViewer:
                    if (arrived) EnterTutorial(TutorialStep.YourChat);
                    break;
                case TutorialStep.FillChat:
                    if (full) EnterTutorial(TutorialStep.ScoreValues);
                    break;
                case TutorialStep.RiskyStream:
                    // One Risk short of a Deplatform: the warning (the next viewer is the third Ineffective Troll).
                    if (PartyEngine.NetTrouble(s) >= PartyEngine.RiskLimit(s) - 1) EnterTutorial(TutorialStep.RiskWarning);
                    break;
                case TutorialStep.AdminStream:
                    // The Chat Admin came in first: its action. (Without one, just fill the chat.)
                    if (arrived) EnterTutorial(TutorialChatAdmin(s) != null ? TutorialStep.ChatAdmin : TutorialStep.FillAgain);
                    break;
                case TutorialStep.AddTrolls:
                    if (full) EnterTutorial(TutorialStep.EndAdminStream);
                    else if (m_TutorialArrivals - m_TutorialArrivalsAtStep >= TutorialTrollArrivals)
                        EnterTutorial(ChatAdminReady(s) && TutorialTrolls(s).Count > 0 ? TutorialStep.RemoveTroll : TutorialStep.FillAgain);
                    break;
                case TutorialStep.RemoveTroll:
                    // The Chat Admin's action is used (or it's gone): fill the chat.
                    if (!ChatAdminReady(s)) EnterTutorial(full ? TutorialStep.EndAdminStream : TutorialStep.FillAgain);
                    break;
                case TutorialStep.FillAgain:
                    if (full) EnterTutorial(TutorialStep.EndAdminStream);
                    break;
                case TutorialStep.HypeStream:
                    // The Marketing Manager brought its friend in (who scored on arrival): now the Sub Cap, once that has played.
                    if (HypeGuestArrived(s, events) || full || m_TutorialArrivals - m_TutorialArrivalsAtStep >= HypeStreamFallbackArrivals)
                        EnterTutorial(TutorialStep.SubCap, SubCapDelay);
                    break;
            }
        }

        /// <summary>Remembers a Server Down this run has seen in the guided part (so its pop-up doesn't come later).</summary>
        void NoteTutorialOutcomes(bool serverDown)
        {
            if (serverDown) m_TutorialInfoSeen.Add(TutorialStep.InfoServerDown);
        }

        // ================================================================== the one-time pop-ups (after Keep Playing)

        /// <summary>
        /// Queues each pop-up whose moment came in this snapshot (once per run). A Deplatform gets none since the fourth
        /// batch (2026-12-07): stream 2 of the guided part taught it.
        /// </summary>
        void QueueTutorialInfos(PlayerState s, IReadOnlyList<GameEvent> events, bool serverDown)
        {
            if (serverDown) QueueTutorialInfo(TutorialStep.InfoServerDown);
            if (s.Phase != GamePhase.Party || events == null) return;

            bool arrived = false;
            foreach (var e in events)
            {
                if (e.Type != GameEventType.GuestArrived) continue;
                arrived = true;
                // The first Trophy viewer to join the chat.
                var g = s.Find(e.GuestId);
                if (g != null && g.Info.IsDiamond && s.House.Contains(g.Id) && !m_TutorialInfoSeen.Contains(TutorialStep.InfoTrophy))
                {
                    m_TutorialTrophyId = g.Id;
                    QueueTutorialInfo(TutorialStep.InfoTrophy);
                }
            }
            // Core Fanbase's first point (two different members in chat), noticed when someone joins.
            if (arrived && CoreFanbaseScored(s)) QueueTutorialInfo(TutorialStep.InfoCoreFanbase);
            // The Trophy goal reached in chat (2026-12-07): any move can do it (an arrival, a Copy Paste), so it's checked on each.
            if (TrophyGoalInChat(s)) QueueTutorialInfo(TutorialStep.InfoTrophyGoal);
        }

        /// <summary>The stream is on and the chat holds the Trophy viewers that win the season: ending it now wins.</summary>
        static bool TrophyGoalInChat(PlayerState s) =>
            s != null && s.Phase == GamePhase.Party && PartyEngine.DiamondsPresent(s) >= PartyEngine.TrophiesToWin(s);

        void QueueTutorialInfo(TutorialStep step)
        {
            if (!m_TutorialInfoSeen.Add(step)) return;
            m_TutorialInfoQueue.Add(step);
        }

        /// <summary>The next queued pop-up, or the overlay off. A viewer's arrival pop-up waits a moment for it to play.</summary>
        void ShowNextTutorialInfo()
        {
            if (m_TutorialInfoQueue.Count == 0)
            {
                if (TutorialActive) EnterTutorial(TutorialStep.Off);
                return;
            }
            var next = m_TutorialInfoQueue[0];
            m_TutorialInfoQueue.RemoveAt(0);
            // Too late for "you can win now" (the stream ended or a Trophy viewer left while it waited): it can come again.
            if (next == TutorialStep.InfoTrophyGoal && !TrophyGoalInChat(State))
            {
                m_TutorialInfoSeen.Remove(next);
                ShowNextTutorialInfo();
                return;
            }
            bool arrival = next == TutorialStep.InfoCoreFanbase || next == TutorialStep.InfoTrophy || next == TutorialStep.InfoTrophyGoal;
            EnterTutorial(next, arrival ? ArrivalPopUpDelay : 0.15f);
        }

        /// <summary>Remove a Viewer was hovered, focused with the pad or pressed: its pop-up, the first time after the guided part.</summary>
        void TutorialRemoveViewerTouched()
        {
            if (!m_TutorialRun || !m_TutorialFree || State == null || State.Phase != GamePhase.Planning) return;
            QueueTutorialInfo(TutorialStep.InfoRemoveViewer);
            if (!TutorialActive) ShowNextTutorialInfo();
        }

        // ================================================================== where each part leads

        /// <summary>
        /// The shop after each guided stream: shop 1 (the Chat Admin), shop 2 (nothing affordable after the Deplatform), shop 3
        /// (communities, the Hype Men); later, the end.
        /// </summary>
        static TutorialStep ShopStepFor(PlayerState s)
        {
            if (s == null || s.Night <= 1) return TutorialStep.Shop;
            if (s.Night == 2) return TutorialStep.NothingToBuy;
            if (s.Night == 3) return TutorialStep.Communities;
            return TutorialStep.Done;
        }

        /// <summary>
        /// A new stream began during the guided part: the second (the Deplatform) and third (the Chat Admin) are guided; so is
        /// the fourth (straight to the Sub Cap when no Hype Man is in the Audience to bring a friend); a later one ends the guide.
        /// </summary>
        static TutorialStep StreamStepFor(PlayerState s)
        {
            if (s == null) return TutorialStep.Done;
            if (s.Night == 2) return TutorialStep.RiskyStream;
            if (s.Night == 3) return TutorialStep.AdminStream;
            if (s.Night == 4) return HypeManInAudience(s) ? TutorialStep.HypeStream : TutorialStep.SubCap;
            return TutorialStep.Done;
        }

        static bool HypeManInAudience(PlayerState s)
        {
            foreach (var g in s.Rolodex)
                if (g != null && GuestCatalog.InCommunity(g.Kind, Community.HypeMen)) return true;
            return false;
        }

        /// <summary>A viewer joined, brought in by a Hype Man (the event's source).</summary>
        static bool HypeGuestArrived(PlayerState s, IReadOnlyList<GameEvent> events)
        {
            if (events == null) return false;
            foreach (var e in events)
            {
                if (e.Type != GameEventType.GuestArrived || e.A < 0) continue;
                var bringer = s.Find(e.A);
                if (bringer != null && GuestCatalog.InCommunity(bringer.Kind, Community.HypeMen)) return true;
            }
            return false;
        }

        bool CoreFanbaseScored(PlayerState s) => s != null && PartyEngine.CommunityScore(s, Community.CoreFanbase) >= 1;

        void OnTutorialNext()
        {
            var s = State;
            if (IsTutorialInfo(m_Tutorial))
            {
                // Got It: the next pop-up waiting, if any.
                ShowNextTutorialInfo();
                return;
            }
            switch (m_Tutorial)
            {
                case TutorialStep.Welcome: EnterTutorial(s != null && s.House.Count > 0 ? TutorialStep.YourChat : TutorialStep.AddViewer); break;
                case TutorialStep.YourChat: EnterTutorial(TutorialStep.Risk); break;
                case TutorialStep.Risk: EnterTutorial(s != null && s.SideFull(m_Member) ? TutorialStep.ScoreValues : TutorialStep.FillChat); break;
                case TutorialStep.ScoreValues: EnterTutorial(TutorialStep.EndStream); break;
                case TutorialStep.EndedBadly:
                    EnterTutorial(s != null && s.Phase == GamePhase.RaidBlame ? TutorialStep.Ban : ShopStepFor(s));
                    break;

                // Shop 1. The buy and raise steps only show Next when they can't be done (a safety net).
                case TutorialStep.Shop: EnterTutorial(CanBuyNow(s, GuestType.ChatAdmin) ? TutorialStep.BuyChatAdmin : AfterChatAdmin(s)); break;
                case TutorialStep.BuyChatAdmin: EnterTutorial(AfterChatAdmin(s)); break;
                case TutorialStep.RaiseSubCap: EnterTutorial(TutorialStep.Trophies); break;
                case TutorialStep.Trophies: EnterTutorial(TutorialStep.GoLive); break;

                // Stream 2: Deplatformed, then the Temporary Ban (its picker is already open).
                case TutorialStep.DeplatformLesson:
                    EnterTutorial(s != null && s.Phase == GamePhase.RaidBlame ? TutorialStep.TempBan : ShopStepFor(s));
                    break;

                // Shop 2: nothing to buy, so Go Live.
                case TutorialStep.NothingToBuy: EnterTutorial(TutorialStep.GoLiveBroke); break;

                // Stream 3.
                case TutorialStep.ChatAdmin: EnterTutorial(TutorialStep.AddTrolls); break;

                // Shop 3.
                case TutorialStep.Communities: EnterTutorial(AfterCommunities(s)); break;
                case TutorialStep.HypeMen: EnterTutorial(CanBuyNow(s, GuestType.MarketingManager) ? TutorialStep.BuyMarketing : AfterMarketing(s)); break;
                case TutorialStep.BuyMarketing: EnterTutorial(AfterMarketing(s)); break;
                case TutorialStep.StudentDiscount: EnterTutorial(AfterDiscount(s)); break;
                case TutorialStep.BuyFree: EnterTutorial(TutorialStep.GoLiveAgain); break;

                // Stream 4.
                case TutorialStep.SubCap: EnterTutorial(TutorialStep.Done); break;

                // Done: Keep Playing (the controls are free from now on), then the next stream pop-up that waited for it.
                case TutorialStep.Done:
                    m_TutorialFree = true;
                    EnterTutorial(TutorialStep.Off);
                    ReleaseHeldStreamCount();
                    break;
            }
        }

        void OnTutorialExtra()
        {
            // Done: Back to the Map, or to How to Play (the held pop-up is dropped with the scene).
            if (m_Tutorial != TutorialStep.Done) return;
            m_TutorialHeldNight = 0;
            EnterTutorial(TutorialStep.Off);
            GoHome();
        }

        /// <summary>After the Chat Admin: the Sub Cap if it can be raised, else the Trophy viewers.</summary>
        TutorialStep AfterChatAdmin(PlayerState s) =>
            s != null && PartyEngine.GetExpandBlocker(s, m_Member) == null ? TutorialStep.RaiseSubCap : TutorialStep.Trophies;

        /// <summary>After communities: the Hype Men on sale, else straight to buying (or past it).</summary>
        TutorialStep AfterCommunities(PlayerState s) =>
            HypeMenOnSale(s).Count > 0 ? TutorialStep.HypeMen : CanBuyNow(s, GuestType.MarketingManager) ? TutorialStep.BuyMarketing : AfterMarketing(s);

        /// <summary>After the Marketing Manager: The Student's active if it can be used, else the free buy or Go Live.</summary>
        TutorialStep AfterMarketing(PlayerState s) => StudentDiscountReady(s) ? TutorialStep.StudentDiscount : AfterDiscount(s);

        /// <summary>After Student Discount: the free Online Journalist if it's there to buy, else Go Live.</summary>
        TutorialStep AfterDiscount(PlayerState s) => CanBuyNow(s, GuestType.OnlineJournalist) ? TutorialStep.BuyFree : TutorialStep.GoLiveAgain;

        /// <summary>The card is in the shop, on screen and can be bought right now.</summary>
        bool CanBuyNow(PlayerState s, GuestType type) =>
            s != null && planning != null && planning.FindItem(type) != null && PartyEngine.GetBuyBlocker(s, type, m_Member) == null;

        /// <summary>The Hype Men on sale in the shop (shop order, still in stock), for the Hype Men step.</summary>
        List<GuestType> HypeMenOnSale(PlayerState s)
        {
            var list = new List<GuestType>();
            if (s == null) return list;
            foreach (var type in s.Shop)
                if (GuestCatalog.InCommunity(type, Community.HypeMen) && PartyEngine.ShopLeft(s, type) > 0 && !list.Contains(type)) list.Add(type);
            return list;
        }

        bool StudentDiscountReady(PlayerState s) =>
            s != null && s.StreamerOf(m_Member) == StreamerType.TheStudent && planning != null && planning.PowerButtonRect != null &&
            PartyEngine.GetPowerBlocker(s, false, m_Member) == null;

        /// <summary>The Chat Admin in chat, or null.</summary>
        GuestInstance TutorialChatAdmin(PlayerState s)
        {
            if (s == null) return null;
            foreach (var id in s.House)
            {
                var g = s.Find(id);
                if (g != null && g.Kind == GuestType.ChatAdmin) return g;
            }
            return null;
        }

        /// <summary>The Chat Admin is in chat with its action unused.</summary>
        bool ChatAdminReady(PlayerState s)
        {
            var admin = TutorialChatAdmin(s);
            return admin != null && !s.UsedAbilities.Contains(admin.Id);
        }

        /// <summary>The Ineffective Trolls in chat.</summary>
        static List<GuestInstance> TutorialTrolls(PlayerState s)
        {
            var list = new List<GuestInstance>();
            if (s == null) return list;
            foreach (var id in s.House)
            {
                var g = s.Find(id);
                if (g != null && g.Kind == GuestType.IneffectiveTroll) list.Add(g);
            }
            return list;
        }

        void AskSkipTutorial()
        {
            if (ModalDialog.IsOpen) return;
            ModalDialog.Show(Loc.Get("tutorial.skip_title"), Loc.Get("tutorial.skip_body"), () =>
            {
                PuzzleProgress.SkipTutorial();
                m_TutorialHeldNight = 0;
                EnterTutorial(TutorialStep.Off);
                GoHome();
            }, Loc.Get("tutorial.skip_confirm"), Loc.Get("tutorial.skip_cancel"));
        }

        // ================================================================== the guided moves

        /// <summary>
        /// While a guided step is up, only the move it asks for goes through (Submit asks here first). Decisions the game is
        /// waiting on (a peek, a Temporary Ban) always do, except the guided Deplatform's ban (<see cref="TutorialBlocksBan"/>).
        /// After the last panel nothing is blocked.
        /// </summary>
        bool TutorialBlocks(GameCommand command)
        {
            if (!TutorialActive) return false;
            switch (command.Type)
            {
                case CommandType.AdmitPeeked:
                case CommandType.RejectPeeked:
                case CommandType.ResolveAttraction:
                    return false;
                case CommandType.BlameGuest:
                    return TutorialBlocksBan(command);
            }

            var s = State;
            switch (m_Tutorial)
            {
                case TutorialStep.AddViewer:
                case TutorialStep.FillChat:
                case TutorialStep.RiskyStream:
                case TutorialStep.RiskWarning:
                case TutorialStep.AdminStream:
                case TutorialStep.AddTrolls:
                case TutorialStep.FillAgain:
                case TutorialStep.HypeStream:
                    return command.Type != CommandType.OpenDoor;
                case TutorialStep.EndStream:
                case TutorialStep.EndAdminStream:
                    return command.Type != CommandType.EndParty;
                case TutorialStep.RemoveTroll:
                {
                    if (command.Type != CommandType.UseAbility) return true;
                    var admin = TutorialChatAdmin(s);
                    var target = s != null ? s.Find(command.TargetA) : null;
                    return admin == null || command.Actor != admin.Id || target == null || target.Kind != GuestType.IneffectiveTroll;
                }
                case TutorialStep.BuyChatAdmin:
                    return !(command.Type == CommandType.BuyGuest && command.Guest == GuestType.ChatAdmin);
                case TutorialStep.RaiseSubCap:
                    return command.Type != CommandType.ExpandHouse;
                case TutorialStep.GoLive:
                case TutorialStep.GoLiveBroke:
                case TutorialStep.GoLiveAgain:
                    return command.Type != CommandType.StartNextNight;
                case TutorialStep.BuyMarketing:
                    return !(command.Type == CommandType.BuyGuest && command.Guest == GuestType.MarketingManager);
                case TutorialStep.StudentDiscount:
                    return command.Type != CommandType.UseStreamerPower;
                case TutorialStep.BuyFree:
                    return !(command.Type == CommandType.BuyGuest && command.Guest == GuestType.OnlineJournalist);

                // Free again: the fallback for a stream that went wrong, the last panel and the pop-ups.
                case TutorialStep.EndedBadly:
                case TutorialStep.Ban:
                case TutorialStep.Done:
                case TutorialStep.InfoCoreFanbase:
                case TutorialStep.InfoTrophy:
                case TutorialStep.InfoRemoveViewer:
                case TutorialStep.InfoServerDown:
                    return false;

                // Steps with Next: read first.
                default:
                    return true;
            }
        }

        /// <summary>
        /// The guided Deplatform (stream 2): read its panel first, then ban a viewer who carries Risk. The Chat Admin, the Loyal
        /// Fans and the Fish are needed for stream 3's fixed queue. Any other time a ban always goes through.
        /// </summary>
        bool TutorialBlocksBan(GameCommand command)
        {
            if (m_Tutorial == TutorialStep.DeplatformLesson) return true;
            if (m_Tutorial != TutorialStep.TempBan) return false;
            var s = State;
            if (s == null || RiskyBanSuspects(s).Count == 0) return false;
            var target = s.Find(command.TargetA);
            return target == null || !target.Info.Trouble;
        }

        /// <summary>The ban picker's viewers who carry Risk (the Ineffective Trolls in the tutorial).</summary>
        static List<int> RiskyBanSuspects(PlayerState s)
        {
            var list = new List<int>();
            if (s == null) return list;
            foreach (var id in s.RaidSuspects)
            {
                var g = s.Find(id);
                if (g != null && g.Info.Trouble) list.Add(id);
            }
            return list;
        }

        /// <summary>A blocked move: a short notice (not every frame of a held key, nor while the next panel is on its way).</summary>
        void NudgeTutorial()
        {
            if (Time.unscaledTime < m_TutorialShowAt) return;
            if (Time.unscaledTime - m_TutorialNudgeAt < TutorialNudgeGap) return;
            m_TutorialNudgeAt = Time.unscaledTime;
            ToastView.Show(Loc.Get("tutorial.locked"), ToastKind.Info);
            AudioService.Play(Sfx.Error);
        }

        // ================================================================== every frame

        /// <summary>Shows the current step when nothing covers it (scoring, a dialog, the pause menu, a summary).</summary>
        void UpdateTutorial()
        {
            if (m_TutorialOverlay == null) return;
            if (!TutorialActive)
            {
                if (m_TutorialOverlay.IsShowing) m_TutorialOverlay.Close();
                return;
            }
            // The Deplatformed / Server Down splash too: the tutorial explains it once it has gone. A step that waits a moment
            // after its event (the Sub Cap after the Hype Man's guest) stays hidden until then. The next stream pop-up comes
            // first (2026-12-07): any panel steps aside while it plays, from its first (still transparent) frame to its fade-out.
            bool covered = m_Scoring || m_GameOverShown || ModalDialog.IsOpen || pauseMenu.IsOpen || RecapOpen || AuctionViewOpen ||
                           (outcomeSplash != null && outcomeSplash.IsShowing) || Time.unscaledTime < m_TutorialShowAt ||
                           (banner != null && banner.IsShowingStreamCount);
            m_TutorialOverlay.SetHidden(covered);
            if (covered || !m_TutorialDirty) return;
            // A new step waits for any other banner to finish ("Great stream!"); one already up stays.
            if (banner != null && banner.IsBusy) return;
            m_TutorialDirty = false;
            ShowTutorialStep();
        }

        /// <summary>Enter / Space on a step with Next (before the game's own keys: Space would add a viewer).</summary>
        bool TutorialInput()
        {
            if (!TutorialActive || m_TutorialOverlay == null) return false;
            if (!(InputHelper.Pressed(HotKey.Enter) || InputHelper.Pressed(HotKey.Space))) return false;
            return m_TutorialOverlay.TryKeyboardNext();
        }

        void ShowTutorialStep()
        {
            var s = State;
            if (s == null || m_TutorialOverlay == null) return;
            var step = new TutorialOverlay.Step();
            foreach (var part in s_TutorialParts)
            {
                int index = System.Array.IndexOf(part, m_Tutorial);
                if (index < 0) continue;
                step.Index = index + 1;
                step.Count = part.Length;
            }

            string key = TutorialKey(m_Tutorial);
            int capacity = s.CapacityOf(m_Member);
            var admin = TutorialChatAdmin(s);
            var trophy = m_Tutorial == TutorialStep.InfoTrophy ? s.Find(m_TutorialTrophyId) : null;
            var args = new (string, object)[]
            {
                ("cap", capacity), ("trophies", PartyEngine.TrophiesToWin(s)), ("risk", PartyEngine.RiskLimit(s)), ("streams", s.TotalNights),
                ("first", Communities.MembersForFirstPoint), ("now", PartyEngine.TroubleTotal(s)),
                ("max", Communities.HypeExtraScorings(Communities.MaxPoints(Community.HypeMen))),
                ("admin", Bold(GuestType.ChatAdmin)), ("troll", Bold(GuestType.IneffectiveTroll)),
                ("manager", Bold(GuestType.MarketingManager)), ("journalist", Bold(GuestType.OnlineJournalist)),
                ("two", Bold(GuestType.OnlineJournalist)), ("action", GuestVisuals.ActionName(GuestType.ChatAdmin)),
                ("cost", TutorialCost(s)), ("trophy", trophy != null ? Bold(trophy.Kind) : string.Empty),
                ("step", GameRules.RemovalCostStep), ("min", GameRules.MinAudience),
                ("cash", GameIcons.Amount(ResourceIcon.Cash, s.Cash)), ("influence", GameIcons.Amount(ResourceIcon.Influence, s.Influence)),
            };
            step.Title = Loc.Get($"tutorial.{key}.title", args);
            step.Body = Loc.Get($"tutorial.{key}.body", args);
            string next = Loc.Get("tutorial.next");
            var door = Rect(partyControls != null && partyControls.doorButton != null ? partyControls.doorButton.transform : null);

            switch (m_Tutorial)
            {
                case TutorialStep.Welcome:
                    step.Dim = true;
                    step.Next = Loc.Get("tutorial.start");
                    break;
                case TutorialStep.AddViewer:
                case TutorialStep.AdminStream:
                case TutorialStep.HypeStream:
                    step.Target = door;
                    step.Dim = true;
                    step.Hint = Loc.Get("tutorial.add_viewer.hint");
                    break;
                case TutorialStep.YourChat:
                    step.Target = Rect(house != null ? house.transform : null);
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.SubCap:
                    // Just the seats (the Sub Cap's spots, filled or empty), not the whole chat panel.
                    step.Targets = TutorialSeats();
                    if (step.Targets.Length == 0) step.Target = Rect(house != null ? house.transform : null);
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.Risk:
                    step.Target = Rect(hud != null ? hud.RiskAnchor : null);
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.FillChat:
                case TutorialStep.FillAgain:
                    // No dim: viewers can be hovered while the chat fills (only Add Viewer works, End the Stream waits).
                    step.Target = door;
                    step.Hint = Loc.Get("tutorial.fill_chat.hint");
                    break;
                case TutorialStep.ScoreValues:
                    // The seats spotlit, the Cash / Influence under each viewer ringed.
                    step.Targets = TutorialSeats();
                    if (step.Targets.Length == 0) step.Target = Rect(house != null ? house.transform : null);
                    step.Marks = TutorialValueMarks(s);
                    step.MarkColour = UIPalette.Gold;
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.EndStream:
                case TutorialStep.EndAdminStream:
                    step.Target = Rect(partyControls != null && partyControls.endButton != null ? partyControls.endButton.transform : null);
                    // A full chat: nobody else can come in.
                    if (s.SideFull(m_Member)) step.Body = Loc.Get("tutorial.end_stream.body_full", args);
                    // The first time: a full chat isn't required, ending early is often the smart move.
                    if (m_Tutorial == TutorialStep.EndStream) step.Body += "\n\n" + Loc.Get("tutorial.end_stream.early");
                    step.Hint = Loc.Get("tutorial.end_stream.hint");
                    break;
                case TutorialStep.EndedBadly:
                    step.Title = Loc.Get(s.LastOutcome == PartyOutcome.FireMarshal ? "tutorial.server_down.title" : "tutorial.deplatformed.title");
                    step.Body = Loc.Get(s.LastOutcome == PartyOutcome.FireMarshal ? "tutorial.server_down.body" : "tutorial.deplatformed.body", args);
                    step.Next = next;
                    // The Temporary Ban picker may be open in the middle: out of its way.
                    step.Corner = true;
                    break;
                case TutorialStep.Ban:
                    // The Temporary Ban picker is up: no dim, no Next (picking moves on), out of its way.
                    step.Hint = Loc.Get("tutorial.ban.hint");
                    step.Corner = true;
                    break;

                // --- stream 2: the Deplatform lesson ---
                case TutorialStep.RiskyStream:
                    // No dim: the viewers can be hovered as they come in (only Add Viewer works; ending early is locked).
                    step.Target = door;
                    step.Hint = Loc.Get("tutorial.risky_stream.hint");
                    break;
                case TutorialStep.RiskWarning:
                    // The Risk icons spotlit, Add Viewer ringed beside them (no dim: it's clicked next).
                    step.Target = Rect(hud != null ? hud.RiskAnchor : null) ?? door;
                    if (door != null)
                    {
                        step.Marks = new[] { door };
                        step.MarksOutsideTarget = true;
                        step.MarkColour = UIPalette.Gold;
                    }
                    step.Hint = Loc.Get("tutorial.one_more_risk.hint");
                    break;
                case TutorialStep.DeplatformLesson:
                    // The Temporary Ban picker opens under it: out of its way.
                    step.Next = next;
                    step.Corner = true;
                    break;
                case TutorialStep.TempBan:
                    // The picker is up: the viewers carrying Risk ringed in it, picking one moves on.
                    step.Corner = true;
                    step.Marks = raidBlame != null ? raidBlame.FindCards(RiskyBanSuspects(s).Contains).ToArray() : null;
                    step.MarksOutsideTarget = true;
                    step.MarkColour = UIPalette.Gold;
                    step.Hint = Loc.Get("tutorial.temp_ban.hint", args);
                    break;

                // --- shop 2: nothing affordable ---
                case TutorialStep.NothingToBuy:
                    // The shop (every card greyed out) spotlit, the Cash and Influence in the menu bar ringed.
                    step.Target = ShopTarget();
                    step.Dim = true;
                    step.Next = next;
                    step.Marks = WalletMarks();
                    step.MarksOutsideTarget = true;
                    step.MarkColour = UIPalette.Gold;
                    // A safety net: if something can be bought after all, don't claim otherwise.
                    if (CanAffordSomething(s)) step.Body = Loc.Get("tutorial.nothing_to_buy.body_some", args);
                    break;

                // --- shop 1 ---
                case TutorialStep.Shop:
                    step.Target = ShopTarget();
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.BuyChatAdmin:
                    ShowBuyStep(ref step, s, GuestType.ChatAdmin, "tutorial.buy_chat_admin.hint", args, next);
                    break;
                case TutorialStep.RaiseSubCap:
                    step.Target = Rect(planning != null && planning.expandButton != null ? planning.expandButton.transform : null);
                    step.Dim = true;
                    if (PartyEngine.GetExpandBlocker(s, m_Member) == null) step.Hint = Loc.Get("tutorial.raise_sub_cap.hint");
                    else step.Next = next;
                    break;
                case TutorialStep.Trophies:
                    step.Target = Rect(hud != null ? hud.PlaysAnchor : null);
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.GoLive:
                case TutorialStep.GoLiveBroke:
                case TutorialStep.GoLiveAgain:
                    step.Target = Rect(planning != null && planning.nextNightButton != null ? planning.nextNightButton.transform : null);
                    step.Dim = true;
                    step.Hint = Loc.Get("tutorial.go_live.hint");
                    break;

                // --- stream 3 ---
                case TutorialStep.ChatAdmin:
                {
                    // The Chat Admin in chat: the viewer with an action.
                    var card = admin != null && house != null ? house.FindCard(admin.Id) : null;
                    step.Target = card != null ? card.transform as RectTransform : Rect(house != null ? house.transform : null);
                    step.Dim = true;
                    step.Next = next;
                    break;
                }
                case TutorialStep.AddTrolls:
                    step.Target = door;
                    step.Dim = true;
                    step.Hint = Loc.Get("tutorial.add_trolls.hint");
                    break;
                case TutorialStep.RemoveTroll:
                {
                    // The Risk icons are spotlit (what's at stake); the Chat Admin and the trolls are ringed in the chat. No dim:
                    // they're clicked next, and the panel keeps off them.
                    step.Target = Rect(hud != null ? hud.RiskAnchor : null) ?? Rect(house != null ? house.transform : null);
                    step.MarksOutsideTarget = true;
                    var marks = new List<RectTransform>();
                    if (admin != null && house != null)
                    {
                        var card = house.FindCard(admin.Id);
                        if (card != null) marks.Add(card.transform as RectTransform);
                    }
                    foreach (var troll in TutorialTrolls(s))
                    {
                        var card = house != null ? house.FindCard(troll.Id) : null;
                        if (card != null) marks.Add(card.transform as RectTransform);
                    }
                    step.Marks = marks.ToArray();
                    step.MarkColour = UIPalette.Gold;
                    step.Hint = Loc.Get("tutorial.remove_troll.hint", args);
                    break;
                }

                // --- shop 3 ---
                case TutorialStep.Communities:
                    // The shop, with every card's community icons ringed.
                    step.Target = ShopTarget();
                    step.Dim = true;
                    step.Next = next;
                    step.Marks = CommunityIconMarks(s);
                    step.MarkColour = UIPalette.Gold;
                    break;
                case TutorialStep.HypeMen:
                {
                    // The shop, with a ring and the Hype Men icon on every Hype Man for sale.
                    step.Target = ShopTarget();
                    step.Dim = true;
                    step.Next = next;
                    var marks = new List<RectTransform>();
                    foreach (var type in HypeMenOnSale(s))
                    {
                        var item = planning != null ? planning.FindItem(type) : null;
                        if (item != null) marks.Add(item.transform as RectTransform);
                    }
                    step.Marks = marks.ToArray();
                    step.MarkColour = GameIcons.CommunityColor(Community.HypeMen);
                    step.MarkIcon = GameIcons.Sprite(Community.HypeMen);
                    break;
                }
                case TutorialStep.BuyMarketing:
                    ShowBuyStep(ref step, s, GuestType.MarketingManager, "tutorial.buy_marketing.hint", args, next);
                    break;
                case TutorialStep.StudentDiscount:
                    step.Target = planning != null ? planning.PowerButtonRect : null;
                    step.Dim = true;
                    if (StudentDiscountReady(s)) step.Hint = Loc.Get("tutorial.student_discount.hint");
                    else step.Next = next;
                    break;
                case TutorialStep.BuyFree:
                    ShowBuyStep(ref step, s, GuestType.OnlineJournalist, "tutorial.buy_free.hint", args, next);
                    break;

                case TutorialStep.Done:
                    // The last panel: Keep Playing or Back to the Map, no Skip (both fit inside the panel).
                    step.Dim = true;
                    step.HideSkip = true;
                    step.Next = Loc.Get("tutorial.keep_playing");
                    step.Extra = BackHomeCaption;
                    AudioService.Play(Sfx.Victory);
                    break;

                // --- after Keep Playing: one pop-up each, beside what it's about, never in the way ---
                case TutorialStep.InfoCoreFanbase:
                {
                    var chip = communityBeats != null ? communityBeats.ChipRect(Community.CoreFanbase) : null;
                    step.Target = chip != null ? chip : Rect(communityBeats != null ? communityBeats.transform : null);
                    InfoButtons(ref step);
                    break;
                }
                case TutorialStep.InfoTrophy:
                {
                    var card = trophy != null && house != null ? house.FindCard(trophy.Id) : null;
                    step.Target = card != null ? card.transform as RectTransform : null;
                    InfoButtons(ref step);
                    break;
                }
                case TutorialStep.InfoTrophyGoal:
                    // End the Stream, ringed: one click wins.
                    step.Target = Rect(partyControls != null && partyControls.endButton != null ? partyControls.endButton.transform : null);
                    step.Hint = Loc.Get("tutorial.end_stream.hint");
                    InfoButtons(ref step);
                    break;
                case TutorialStep.InfoRemoveViewer:
                    step.Target = planning != null ? planning.RemoveButtonRect : null;
                    InfoButtons(ref step);
                    break;
                case TutorialStep.InfoServerDown:
                    step.Corner = true;
                    InfoButtons(ref step);
                    break;
            }
            m_TutorialOverlay.Show(step, StreamerVisuals.Portrait(s.StreamerOf(m_Member)));
        }

        /// <summary>A one-time pop-up: just Got It (no Skip), and the game stays playable round it.</summary>
        static void InfoButtons(ref TutorialOverlay.Step step)
        {
            step.HideSkip = true;
            step.Next = Loc.Get("tutorial.got_it");
        }

        /// <summary>A step that buys one card: the spotlight on it, or Next when it can't be bought (a safety net).</summary>
        void ShowBuyStep(ref TutorialOverlay.Step step, PlayerState s, GuestType type, string hintKey, (string, object)[] args, string next)
        {
            var item = planning != null ? planning.FindItem(type) : null;
            step.Target = item != null ? item.transform as RectTransform : ShopTarget();
            step.Dim = true;
            if (CanBuyNow(s, type)) step.Hint = Loc.Get(hintKey, args);
            else
            {
                step.Body = Loc.Get("tutorial.buy.body_broke");
                step.Next = next;
            }
        }

        /// <summary>The chat's seats (your Sub Cap's spots, filled or empty) on screen.</summary>
        RectTransform[] TutorialSeats()
        {
            var list = new List<RectTransform>();
            if (house == null) return list.ToArray();
            foreach (var card in house.Cards)
                if (card != null && card.gameObject.activeInHierarchy) list.Add(card.transform as RectTransform);
            return list.ToArray();
        }

        /// <summary>The Cash and Influence in the menu bar (each stat's frame round its icon and number, else the number).</summary>
        RectTransform[] WalletMarks()
        {
            var list = new List<RectTransform>();
            if (hud == null) return list.ToArray();
            foreach (var label in new[] { hud.cashLabel, hud.influenceLabel })
            {
                if (label == null || !label.gameObject.activeInHierarchy) continue;
                var frame = label.transform.parent != null ? label.transform.parent.Find("Frame") as RectTransform : null;
                list.Add(frame != null && frame.gameObject.activeInHierarchy ? frame : label.rectTransform);
            }
            return list.ToArray();
        }

        /// <summary>Something in the shop can be bought right now: a card, a Sub Cap raise or Remove a Viewer (not the streamer's active).</summary>
        bool CanAffordSomething(PlayerState s)
        {
            if (s == null || s.Phase != GamePhase.Planning) return false;
            foreach (var type in s.Shop)
                if (PartyEngine.GetBuyBlocker(s, type, m_Member) == null) return true;
            return PartyEngine.GetExpandBlocker(s, m_Member) == null || PartyEngine.GetRemoveBlocker(s, m_Member) == null;
        }

        /// <summary>The Cash / Influence under every viewer in chat.</summary>
        RectTransform[] TutorialValueMarks(PlayerState s)
        {
            var list = new List<RectTransform>();
            if (house == null || s == null) return list.ToArray();
            foreach (var id in s.House)
            {
                var card = house.FindCard(id);
                var stats = card != null ? card.StatsRect : null;
                if (stats != null) list.Add(stats);
            }
            return list.ToArray();
        }

        /// <summary>The community icons on every shop card that has some.</summary>
        RectTransform[] CommunityIconMarks(PlayerState s)
        {
            var list = new List<RectTransform>();
            if (planning == null || s == null) return list.ToArray();
            var seen = new HashSet<GuestType>();
            foreach (var type in s.Shop)
            {
                if (!seen.Add(type) || GuestCatalog.CommunitiesOf(type) == CommunityMask.None) continue;
                var item = planning.FindItem(type);
                if (item != null && item.communities != null && item.communities.gameObject.activeInHierarchy)
                    list.Add(item.communities.transform as RectTransform);
            }
            return list.ToArray();
        }

        /// <summary>The price the current step talks about ({cost}): the Chat Admin's, the Sub Cap raise's, the Marketing Manager's, a removal's.</summary>
        string TutorialCost(PlayerState s)
        {
            switch (m_Tutorial)
            {
                case TutorialStep.BuyChatAdmin: return GameIcons.Amount(ResourceIcon.Cash, PartyEngine.RecruitCost(s, GuestType.ChatAdmin));
                case TutorialStep.BuyMarketing: return GameIcons.Amount(ResourceIcon.Cash, PartyEngine.RecruitCost(s, GuestType.MarketingManager));
                case TutorialStep.RaiseSubCap: return GameIcons.Amount(ResourceIcon.Influence, PartyEngine.ExpansionCost(s, m_Member));
                case TutorialStep.InfoRemoveViewer: return GameIcons.Amount(ResourceIcon.Influence, PartyEngine.RemovalCost(s, m_Member));
                default: return string.Empty;
            }
        }

        static string Bold(GuestType type) => $"<b>{GuestVisuals.DisplayName(type)}</b>";

        RectTransform ShopTarget()
        {
            if (planning == null) return null;
            if (planning.shopViewport != null) return planning.shopViewport;
            return planning.transform as RectTransform;
        }

        static RectTransform Rect(Transform transform) => transform as RectTransform;

        static string TutorialKey(TutorialStep step)
        {
            switch (step)
            {
                case TutorialStep.Welcome: return "welcome";
                case TutorialStep.AddViewer: return "add_viewer";
                case TutorialStep.YourChat: return "your_chat";
                case TutorialStep.Risk: return "risk";
                case TutorialStep.FillChat: return "fill_chat";
                case TutorialStep.ScoreValues: return "score_values";
                case TutorialStep.EndStream:
                case TutorialStep.EndAdminStream: return "end_stream";
                case TutorialStep.EndedBadly: return "deplatformed";
                case TutorialStep.Ban: return "ban";
                case TutorialStep.Shop: return "shop";
                case TutorialStep.BuyChatAdmin: return "buy_chat_admin";
                case TutorialStep.RaiseSubCap: return "raise_sub_cap";
                case TutorialStep.Trophies: return "trophies";
                case TutorialStep.GoLive:
                case TutorialStep.GoLiveAgain: return "go_live";
                case TutorialStep.RiskyStream: return "risky_stream";
                case TutorialStep.RiskWarning: return "one_more_risk";
                case TutorialStep.DeplatformLesson: return "deplatform_lesson";
                case TutorialStep.TempBan: return "temp_ban";
                case TutorialStep.NothingToBuy: return "nothing_to_buy";
                case TutorialStep.GoLiveBroke: return "go_live_broke";
                case TutorialStep.AdminStream: return "second_stream";
                case TutorialStep.ChatAdmin: return "chat_admin";
                case TutorialStep.AddTrolls: return "add_trolls";
                case TutorialStep.RemoveTroll: return "remove_troll";
                case TutorialStep.FillAgain: return "fill_again";
                case TutorialStep.Communities: return "communities";
                case TutorialStep.HypeMen: return "hype_men";
                case TutorialStep.BuyMarketing: return "buy_marketing";
                case TutorialStep.StudentDiscount: return "student_discount";
                case TutorialStep.BuyFree: return "buy_free";
                case TutorialStep.HypeStream: return "third_stream";
                case TutorialStep.SubCap: return "sub_cap";
                case TutorialStep.InfoCoreFanbase: return "core_fanbase";
                case TutorialStep.InfoTrophy: return "info_trophy";
                case TutorialStep.InfoTrophyGoal: return "info_trophy_goal";
                case TutorialStep.InfoRemoveViewer: return "info_remove_viewer";
                case TutorialStep.InfoServerDown: return "info_server_down";
                default: return "done";
            }
        }
    }
}
