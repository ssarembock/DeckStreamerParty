using System.Collections.Generic;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// Puzzles (2026-12-05): the interactive tutorial, the puzzle map's first level, and the way back to the map.
    /// <para>The tutorial is a normal season on the hidden tutorial set (<see cref="ScenarioCatalog.TutorialScenarioId"/>,
    /// fixed seed, not saved) streamed by The Student (<see cref="StreamerType.TheStudent"/>, a tutorial-only streamer), with
    /// <see cref="TutorialOverlay"/> on top. Every step that asks for something only lets that one move through
    /// (<see cref="TutorialBlocks"/>; anything else gets a "follow the tutorial" notice).</para>
    /// <para>2026-12-09: no idea comes up before the game needs it. Four guided streams and four shops (the money is fixed,
    /// see <see cref="PartyEngine.TutorialOpening"/>):</para>
    /// <list type="bullet">
    /// <item>Stream 1: adding viewers, the chat, fill it (End the Stream waits until it's full), the Cash / Influence under
    /// each viewer, End the Stream. One Ineffective Troll comes in, but Risk isn't explained yet.</item>
    /// <item>Shop 1: what the shop is, buy the Chat Admin, Go Live.</item>
    /// <item>Stream 2: add viewers (ending early is locked); at 2 Risk, Deplatform Risk is explained and the player adds one
    /// more anyway; Deplatformed, then the Temporary Ban (only a viewer carrying Risk can be picked).</item>
    /// <item>Shop 2: nothing affordable, Go Live.</item>
    /// <item>Stream 3: the Chat Admin's action, two Ineffective Trolls, the Chat Admin kicks one (to the back of the queue:
    /// nothing else carrying Risk comes in), fill the chat, end it.</item>
    /// <item>Shop 3: communities, the Core Fanbase (its cards ringed), buy the Normie, its Shield, Go Live.</item>
    /// <item>Stream 4: two Ineffective Trolls (one away from a Deplatform), the Normie's Shield cancels 1, fill the chat
    /// safely, end it. Its Core Fanbase scores twice for certain (<see cref="PartyEngine.TutorialFanbasePayoff"/>).</item>
    /// <item>Shop 4: Remove a Viewer (an Ineffective Troll, for good), Trophy viewers and the win, The Student's active
    /// (Student Discount), the free Trophy viewer, Go Live. Stream 5 opens on the last panel: Keep Playing or back.</item>
    /// </list>
    /// <para>After Keep Playing the controls are free, and a few things get one pop-up each, the first time they happen
    /// (queued when two come at once): the first Trophy viewer in chat (the win again), the Trophy goal reached in chat, the
    /// first Server Down and the Sub Cap (the first shop after the guided part).</para>
    /// <para>The tutorial is won with <see cref="GameRules.TutorialTrophiesToWin"/> (3) Trophies. Each stream's count pop-up
    /// plays first; no tutorial panel shows while it's on screen (<see cref="BannerView.IsShowingStreamCount"/>). A step's move
    /// waits for its panel (<see cref="TutorialPanelSeen"/>). Skip is only on the first panel.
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
            /// <summary>Add viewers until the chat is full (End the Stream is locked until then).</summary>
            FillChat,
            /// <summary>The Cash / Influence under each viewer, ringed: what they earn when the stream is scored.</summary>
            ScoreValues,
            EndStream,
            // --- a guided stream that went wrong anyway (a fallback: the fixed queues can't) ---
            EndedBadly,
            Ban,
            // --- shop 1 ---
            Shop,
            /// <summary>Buy the Chat Admin (the only card that can be bought).</summary>
            BuyChatAdmin,
            GoLive,
            // --- stream 2: the Deplatform lesson ---
            /// <summary>Add viewers (End the Stream is locked): Ineffective Troll, Loyal Fan, Ineffective Troll.</summary>
            RiskyStream,
            /// <summary>2 Risk, spotlit: Deplatform Risk explained. Normally you'd end it now; this time add one more.</summary>
            RiskWarning,
            /// <summary>Deplatformed: what it means (nothing scores, the viewers stay). The ban picker is open under it.</summary>
            DeplatformLesson,
            /// <summary>The Temporary Ban: pick a viewer carrying Risk (the trolls are ringed in the picker).</summary>
            TempBan,
            // --- shop 2 ---
            /// <summary>The stream paid nothing, so no viewer is affordable: the shop spotlit, Cash and Influence ringed.</summary>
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
            FillAgain,
            EndAdminStream,
            // --- shop 3 (2026-12-09) ---
            /// <summary>What communities are: every card's community icons ringed.</summary>
            Communities,
            /// <summary>The Core Fanbase: its cards ringed in its colour, the double-score chance.</summary>
            CoreFanbase,
            /// <summary>Buy the Normie.</summary>
            BuyNormie,
            /// <summary>The Normie's Shield, its shop card's badge spotlit.</summary>
            ShieldInfo,
            GoLiveAgain,
            // --- stream 4 (2026-12-09) ---
            /// <summary>Add viewers: two Ineffective Trolls come in.</summary>
            FanbaseStream,
            /// <summary>2 Risk: one away from a Deplatform. The Normie is next: add it.</summary>
            OneAway,
            /// <summary>The Normie's Shield cancelled 1 Risk: safe to go on.</summary>
            NormieShield,
            FillFanbase,
            EndFanbaseStream,
            // --- shop 4 (2026-12-09) ---
            /// <summary>The Core Fanbase paid off; Remove a Viewer is the other way to cut Risk, for good.</summary>
            RemoveIntro,
            /// <summary>Remove an Ineffective Troll (the picker only lets one of them be picked).</summary>
            RemoveForGood,
            /// <summary>Trophy viewers and the win, the first time a Trophy is bought.</summary>
            Trophies,
            /// <summary>The Student's active (first mention of streamer actives): the next card is free.</summary>
            StudentDiscount,
            /// <summary>Every price is 0: buy the Trophy viewer.</summary>
            BuyFree,
            GoLiveFinal,
            Done,
            // --- after Keep Playing: once each per run ---
            InfoTrophy,
            /// <summary>The chat holds enough Trophy viewers to win (3 in the tutorial): end the stream now and win.</summary>
            InfoTrophyGoal,
            InfoServerDown,
            /// <summary>The Sub Cap and its raise (2026-12-09), the first shop after the guided part.</summary>
            InfoSubCap,
        }

        /// <summary>The guided steps in their eight parts: "Step 3 of 6" counts within the part (the fallbacks aren't counted).</summary>
        static readonly TutorialStep[][] s_TutorialParts =
        {
            new[]
            {
                TutorialStep.Welcome, TutorialStep.AddViewer, TutorialStep.YourChat, TutorialStep.FillChat, TutorialStep.ScoreValues,
                TutorialStep.EndStream,
            },
            new[] { TutorialStep.Shop, TutorialStep.BuyChatAdmin, TutorialStep.GoLive },
            new[] { TutorialStep.RiskyStream, TutorialStep.RiskWarning, TutorialStep.DeplatformLesson, TutorialStep.TempBan },
            new[] { TutorialStep.NothingToBuy, TutorialStep.GoLiveBroke },
            new[]
            {
                TutorialStep.AdminStream, TutorialStep.ChatAdmin, TutorialStep.AddTrolls, TutorialStep.RemoveTroll, TutorialStep.FillAgain,
                TutorialStep.EndAdminStream,
            },
            new[] { TutorialStep.Communities, TutorialStep.CoreFanbase, TutorialStep.BuyNormie, TutorialStep.ShieldInfo, TutorialStep.GoLiveAgain },
            new[]
            {
                TutorialStep.FanbaseStream, TutorialStep.OneAway, TutorialStep.NormieShield, TutorialStep.FillFanbase,
                TutorialStep.EndFanbaseStream,
            },
            new[]
            {
                TutorialStep.RemoveIntro, TutorialStep.RemoveForGood, TutorialStep.Trophies, TutorialStep.StudentDiscount,
                TutorialStep.BuyFree, TutorialStep.GoLiveFinal,
            },
        };

        /// <summary>AddTrolls: viewers to add before the Chat Admin's turn.</summary>
        const int TutorialTrollArrivals = 2;
        /// <summary>The "follow the tutorial" notice at most this often (seconds).</summary>
        const float TutorialNudgeGap = 1.5f;
        /// <summary>A guided step's move goes through only this long after its panel appeared (2026-12-08), so it's seen first.</summary>
        const float TutorialReadSeconds = 0.35f;
        /// <summary>A pop-up about a viewer who just joined (Trophy, the Normie's Shield) waits for the arrival to play.</summary>
        const float ArrivalPopUpDelay = 0.9f;
        /// <summary>The card Student Discount makes free in the tutorial (2026-12-09): its Trophy viewer.</summary>
        const GuestType TutorialTrophy = GuestType.PrecociousYouth;

        /// <summary>This season was started from the puzzle map (a level, the tutorial or Free Play): its menus lead back there.</summary>
        string m_PuzzleLevel;
        bool m_PuzzleRun;
        bool m_TutorialRun;
        TutorialStep m_Tutorial;
        bool m_TutorialDirty;
        TutorialOverlay m_TutorialOverlay;
        /// <summary>Viewers that had joined the chat when the current step began (AddTrolls counts from it).</summary>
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
        /// <summary>The step whose panel was last put on screen, and when. A step's move waits for it (<see cref="TutorialPanelSeen"/>).</summary>
        TutorialStep m_TutorialOnScreen;
        float m_TutorialOnScreenAt;
        /// <summary>The current step shows from this time on (a short pause after the event that started it).</summary>
        float m_TutorialShowAt;
        float m_TutorialNudgeAt = -10f;
        /// <summary>The Remove a Viewer picker was open when the step's panel last showed (it moves to a corner over the picker).</summary>
        bool m_TutorialPickerShown;

        /// <summary>The tutorial is showing a step (its panel may be hidden for a moment by a pop-up).</summary>
        bool TutorialActive => m_TutorialRun && m_Tutorial != TutorialStep.Off;

        /// <summary>
        /// The current step's panel is on screen, and has been for a moment (2026-12-08). Until then the move it asks for is
        /// locked: the player can't "jump the gun" while the next panel is still on its way (or hidden by a pop-up).
        /// </summary>
        bool TutorialPanelSeen =>
            m_TutorialOnScreen == m_Tutorial && !m_TutorialDirty && m_TutorialOverlay != null && m_TutorialOverlay.IsVisible &&
            Time.unscaledTime >= m_TutorialOnScreenAt + TutorialReadSeconds * AppSettings.AnimationTimeScale;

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
            if (string.IsNullOrEmpty(m_PuzzleLevel) && launch != null && SaveSlots.IsPuzzle(launch.SaveSlot))
                m_PuzzleLevel = SaveSlots.PuzzleLevelOf(launch.SaveSlot);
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
            m_TutorialPickerShown = false;
            // Its panel hasn't shown yet: the move it asks for waits for it (TutorialPanelSeen).
            m_TutorialOnScreen = TutorialStep.Off;
            m_TutorialShowAt = Time.unscaledTime + Mathf.Max(0f, delay);
            if (step == TutorialStep.Done) PuzzleProgress.CompleteTutorial();
            if (step == TutorialStep.Off && m_TutorialOverlay != null) m_TutorialOverlay.Close();
        }

        static bool IsTutorialInfo(TutorialStep step) => step >= TutorialStep.InfoTrophy;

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
                case TutorialStep.FanbaseStream:
                case TutorialStep.OneAway:
                case TutorialStep.NormieShield:
                case TutorialStep.FillFanbase:
                case TutorialStep.EndFanbaseStream:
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
                case TutorialStep.GoLive:
                case TutorialStep.NothingToBuy:
                case TutorialStep.GoLiveBroke:
                case TutorialStep.Communities:
                case TutorialStep.CoreFanbase:
                case TutorialStep.BuyNormie:
                case TutorialStep.ShieldInfo:
                case TutorialStep.GoLiveAgain:
                case TutorialStep.RemoveIntro:
                case TutorialStep.RemoveForGood:
                case TutorialStep.Trophies:
                case TutorialStep.StudentDiscount:
                case TutorialStep.BuyFree:
                case TutorialStep.GoLiveFinal:
                    if (newStream || s.Phase == GamePhase.Party)
                    {
                        EnterTutorial(StreamStepFor(s));
                        return;
                    }
                    if (m_Tutorial == TutorialStep.BuyChatAdmin && Bought(events, GuestType.ChatAdmin)) EnterTutorial(TutorialStep.GoLive);
                    else if (m_Tutorial == TutorialStep.BuyNormie && Bought(events, GuestType.Normie)) EnterTutorial(TutorialStep.ShieldInfo);
                    else if (m_Tutorial == TutorialStep.RemoveForGood && HasEvent(events, GameEventType.GuestDismissed)) EnterTutorial(TutorialStep.Trophies);
                    // Student Discount used: every price is 0, so buy the Trophy viewer.
                    else if (m_Tutorial == TutorialStep.StudentDiscount && HasEvent(events, GameEventType.FreeBuyArmed)) EnterTutorial(AfterDiscount(s));
                    else if (m_Tutorial == TutorialStep.BuyFree && Bought(events, TutorialTrophy)) EnterTutorial(TutorialStep.GoLiveFinal);
                    break;
            }
        }

        static bool Bought(IReadOnlyList<GameEvent> events, GuestType type)
        {
            if (events == null) return false;
            foreach (var e in events)
                if (e.Type == GameEventType.GuestPurchased && e.Guest == type) return true;
            return false;
        }

        /// <summary>The stream steps that move on by themselves (arrivals, a full chat, the Chat Admin's action, the Normie).</summary>
        void TutorialStreamProgress(PlayerState s, IReadOnlyList<GameEvent> events)
        {
            bool arrived = HasEvent(events, GameEventType.GuestArrived);
            bool full = s.SideFull(m_Member);
            bool oneAway = PartyEngine.NetTrouble(s) >= PartyEngine.RiskLimit(s) - 1;
            switch (m_Tutorial)
            {
                case TutorialStep.AddViewer:
                    if (arrived) EnterTutorial(TutorialStep.YourChat);
                    break;
                case TutorialStep.FillChat:
                    if (full) EnterTutorial(TutorialStep.ScoreValues);
                    break;
                case TutorialStep.RiskyStream:
                    // One Risk short of a Deplatform: Deplatform Risk, explained (the next viewer is the third Ineffective Troll).
                    if (oneAway) EnterTutorial(TutorialStep.RiskWarning);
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
                case TutorialStep.FanbaseStream:
                    // The two Ineffective Trolls are in: one away from a Deplatform.
                    if (oneAway) EnterTutorial(TutorialStep.OneAway);
                    else if (full) EnterTutorial(TutorialStep.EndFanbaseStream);
                    break;
                case TutorialStep.OneAway:
                    // The Normie came in: its Shield (once its arrival has played). Anything else: fill the chat.
                    if (arrived) EnterTutorial(TutorialNormie(s) != null ? TutorialStep.NormieShield : full ? TutorialStep.EndFanbaseStream : TutorialStep.FillFanbase,
                        ArrivalPopUpDelay);
                    break;
                case TutorialStep.FillFanbase:
                    if (full) EnterTutorial(TutorialStep.EndFanbaseStream);
                    break;
            }
        }

        /// <summary>Remembers a Server Down this run has seen in the guided part (so its pop-up doesn't come later).</summary>
        void NoteTutorialOutcomes(bool serverDown)
        {
            if (serverDown) m_TutorialInfoSeen.Add(TutorialStep.InfoServerDown);
        }

        // ================================================================== the one-time pop-ups (after Keep Playing)

        /// <summary>Queues each pop-up whose moment came in this snapshot (once per run).</summary>
        void QueueTutorialInfos(PlayerState s, IReadOnlyList<GameEvent> events, bool serverDown)
        {
            if (serverDown) QueueTutorialInfo(TutorialStep.InfoServerDown);
            // The first shop after the guided part (2026-12-09): the Sub Cap and its raise, which the guided part leaves out.
            if (s.Phase == GamePhase.Planning && planning != null && planning.expandButton != null) QueueTutorialInfo(TutorialStep.InfoSubCap);
            if (s.Phase != GamePhase.Party || events == null) return;

            foreach (var e in events)
            {
                if (e.Type != GameEventType.GuestArrived) continue;
                // The first Trophy viewer to join the chat: the win, again.
                var g = s.Find(e.GuestId);
                if (g != null && g.Info.IsDiamond && s.House.Contains(g.Id) && !m_TutorialInfoSeen.Contains(TutorialStep.InfoTrophy))
                {
                    m_TutorialTrophyId = g.Id;
                    QueueTutorialInfo(TutorialStep.InfoTrophy);
                }
            }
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
            // The Sub Cap pop-up belongs to a shop: one queued as the shop closed waits for the next.
            if (next == TutorialStep.InfoSubCap && (State == null || State.Phase != GamePhase.Planning))
            {
                m_TutorialInfoSeen.Remove(next);
                ShowNextTutorialInfo();
                return;
            }
            bool arrival = next == TutorialStep.InfoTrophy || next == TutorialStep.InfoTrophyGoal;
            EnterTutorial(next, arrival ? ArrivalPopUpDelay : 0.15f);
        }

        // ================================================================== where each part leads

        /// <summary>The shop after each guided stream: shops 1 to 4; later, the end.</summary>
        static TutorialStep ShopStepFor(PlayerState s)
        {
            if (s == null || s.Night <= 1) return TutorialStep.Shop;
            if (s.Night == 2) return TutorialStep.NothingToBuy;
            if (s.Night == 3) return TutorialStep.Communities;
            if (s.Night == 4) return TutorialStep.RemoveIntro;
            return TutorialStep.Done;
        }

        /// <summary>A new stream began during the guided part: streams 2 to 4 are guided; stream 5 opens on the last panel.</summary>
        static TutorialStep StreamStepFor(PlayerState s)
        {
            if (s == null) return TutorialStep.Done;
            if (s.Night == 2) return TutorialStep.RiskyStream;
            if (s.Night == 3) return TutorialStep.AdminStream;
            if (s.Night == 4) return TutorialStep.FanbaseStream;
            return TutorialStep.Done;
        }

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
                case TutorialStep.YourChat: EnterTutorial(s != null && s.SideFull(m_Member) ? TutorialStep.ScoreValues : TutorialStep.FillChat); break;
                case TutorialStep.ScoreValues: EnterTutorial(TutorialStep.EndStream); break;
                case TutorialStep.EndedBadly:
                    EnterTutorial(s != null && s.Phase == GamePhase.RaidBlame ? TutorialStep.Ban : ShopStepFor(s));
                    break;

                // Shop 1. The buy steps only show Next when they can't be done (a safety net).
                case TutorialStep.Shop: EnterTutorial(CanBuyNow(s, GuestType.ChatAdmin) ? TutorialStep.BuyChatAdmin : TutorialStep.GoLive); break;
                case TutorialStep.BuyChatAdmin: EnterTutorial(TutorialStep.GoLive); break;

                // Stream 2: Deplatformed, then the Temporary Ban (its picker is already open).
                case TutorialStep.DeplatformLesson:
                    EnterTutorial(s != null && s.Phase == GamePhase.RaidBlame ? TutorialStep.TempBan : ShopStepFor(s));
                    break;

                // Shop 2: nothing to buy, so Go Live.
                case TutorialStep.NothingToBuy: EnterTutorial(TutorialStep.GoLiveBroke); break;

                // Stream 3.
                case TutorialStep.ChatAdmin: EnterTutorial(TutorialStep.AddTrolls); break;

                // Shop 3.
                case TutorialStep.Communities: EnterTutorial(TutorialStep.CoreFanbase); break;
                case TutorialStep.CoreFanbase: EnterTutorial(CanBuyNow(s, GuestType.Normie) ? TutorialStep.BuyNormie : TutorialStep.ShieldInfo); break;
                case TutorialStep.BuyNormie: EnterTutorial(TutorialStep.ShieldInfo); break;
                case TutorialStep.ShieldInfo: EnterTutorial(TutorialStep.GoLiveAgain); break;

                // Stream 4.
                case TutorialStep.NormieShield:
                    EnterTutorial(s != null && s.SideFull(m_Member) ? TutorialStep.EndFanbaseStream : TutorialStep.FillFanbase);
                    break;

                // Shop 4.
                case TutorialStep.RemoveIntro: EnterTutorial(CanRemoveNow(s) ? TutorialStep.RemoveForGood : TutorialStep.Trophies); break;
                case TutorialStep.RemoveForGood: EnterTutorial(TutorialStep.Trophies); break;
                case TutorialStep.Trophies: EnterTutorial(StudentDiscountReady(s) ? TutorialStep.StudentDiscount : AfterDiscount(s)); break;
                case TutorialStep.StudentDiscount: EnterTutorial(AfterDiscount(s)); break;
                case TutorialStep.BuyFree: EnterTutorial(TutorialStep.GoLiveFinal); break;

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

        /// <summary>After Student Discount: the free Trophy viewer if it's there to buy, else Go Live.</summary>
        TutorialStep AfterDiscount(PlayerState s) => CanBuyNow(s, TutorialTrophy) ? TutorialStep.BuyFree : TutorialStep.GoLiveFinal;

        /// <summary>The card is in the shop, on screen and can be bought right now.</summary>
        bool CanBuyNow(PlayerState s, GuestType type) =>
            s != null && planning != null && planning.FindItem(type) != null && PartyEngine.GetBuyBlocker(s, type, m_Member) == null;

        /// <summary>Remove a Viewer can be bought now, and an Ineffective Troll is there to remove.</summary>
        bool CanRemoveNow(PlayerState s)
        {
            if (s == null || PartyEngine.GetRemoveBlocker(s, m_Member) != null) return false;
            foreach (var g in s.Rolodex)
                if (!g.Temporary && g.Kind == GuestType.IneffectiveTroll && s.Owns(g, m_Member)) return true;
            return false;
        }

        bool StudentDiscountReady(PlayerState s) =>
            s != null && s.StreamerOf(m_Member) == StreamerType.TheStudent && planning != null && planning.PowerButtonRect != null &&
            PartyEngine.GetPowerBlocker(s, false, m_Member) == null;

        /// <summary>The Chat Admin in chat, or null.</summary>
        GuestInstance TutorialChatAdmin(PlayerState s) => TutorialInChat(s, GuestType.ChatAdmin);

        /// <summary>The Normie in chat, or null.</summary>
        GuestInstance TutorialNormie(PlayerState s) => TutorialInChat(s, GuestType.Normie);

        static GuestInstance TutorialInChat(PlayerState s, GuestType type)
        {
            if (s == null) return null;
            foreach (var id in s.House)
            {
                var g = s.Find(id);
                if (g != null && g.Kind == type) return g;
            }
            return null;
        }

        /// <summary>A Normie is still in this stream's queue (stream 4's OneAway asks for it).</summary>
        static bool NormieQueued(PlayerState s)
        {
            if (s == null) return false;
            foreach (var id in s.Pool)
            {
                var g = s.Find(id);
                if (g != null && g.Kind == GuestType.Normie) return true;
            }
            return false;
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
        /// While a guided step is up, only the move it asks for goes through (Submit asks here first), and only once its panel
        /// is on screen (<see cref="TutorialPanelSeen"/>). Decisions the game is waiting on (a peek, a Temporary Ban) always do,
        /// except the guided Deplatform's ban (<see cref="TutorialBlocksBan"/>). After the last panel, and while a fallback or
        /// one-time pop-up is up, nothing is blocked.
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
            if (TutorialStepIsFree(m_Tutorial)) return false;
            // The guided removal goes through its picker and a confirm dialog (which hides the panel): the picker could only be
            // opened with the panel seen, and only lets an Ineffective Troll be picked.
            if (m_Tutorial == TutorialStep.RemoveForGood && command.Type == CommandType.RemoveGuest)
            {
                var picked = State != null ? State.Find(command.TargetA) : null;
                return picked == null || picked.Kind != GuestType.IneffectiveTroll;
            }
            // The move this step asks for waits for its panel: the next panel may still be on its way (a pause after an
            // arrival, the stream pop-up, a splash) or hidden for a moment.
            if (!TutorialPanelSeen) return true;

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
                case TutorialStep.FanbaseStream:
                case TutorialStep.FillFanbase:
                    return command.Type != CommandType.OpenDoor;
                case TutorialStep.OneAway:
                    // The Normie is next: add it. (No Normie to come: end the stream instead.)
                    return command.Type != (NormieQueued(s) ? CommandType.OpenDoor : CommandType.EndParty);
                case TutorialStep.EndStream:
                case TutorialStep.EndAdminStream:
                case TutorialStep.EndFanbaseStream:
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
                case TutorialStep.BuyNormie:
                    return !(command.Type == CommandType.BuyGuest && command.Guest == GuestType.Normie);
                case TutorialStep.GoLive:
                case TutorialStep.GoLiveBroke:
                case TutorialStep.GoLiveAgain:
                case TutorialStep.GoLiveFinal:
                    return command.Type != CommandType.StartNextNight;
                case TutorialStep.StudentDiscount:
                    return command.Type != CommandType.UseStreamerPower;
                case TutorialStep.BuyFree:
                    return !(command.Type == CommandType.BuyGuest && command.Guest == TutorialTrophy);

                // Steps with Next: read first.
                default:
                    return true;
            }
        }

        /// <summary>
        /// Remove a Viewer's picker during the guided part (2026-12-09): it only opens on the guided removal step, once its
        /// panel has been seen. After the guided part (and on a fallback or a pop-up) it always opens.
        /// </summary>
        bool TutorialBlocksRemovePicker()
        {
            if (!TutorialActive || TutorialStepIsFree(m_Tutorial)) return false;
            return m_Tutorial != TutorialStep.RemoveForGood || !TutorialPanelSeen;
        }

        /// <summary>The guided removal (2026-12-09): every card but the Ineffective Trolls shows locked in the picker.</summary>
        string TutorialRemovalNote(GuestInstance g)
        {
            if (!TutorialActive || m_Tutorial != TutorialStep.RemoveForGood || g == null) return null;
            return g.Kind == GuestType.IneffectiveTroll ? null : Loc.Get("tutorial.remove_note");
        }

        /// <summary>
        /// Free again: the fallback for a stream that went wrong, the last panel and the one-time pop-ups (each of them: the
        /// "you can win now" one used to block End the Stream until Got It).
        /// </summary>
        static bool TutorialStepIsFree(TutorialStep step) =>
            step == TutorialStep.EndedBadly || step == TutorialStep.Ban || step == TutorialStep.Done || IsTutorialInfo(step);

        /// <summary>
        /// The guided Deplatform (stream 2): read its panel first, then ban a viewer who carries Risk. The Chat Admin, the Loyal
        /// Fans and the Fish are needed for stream 3's fixed queue. Any other time a ban always goes through.
        /// </summary>
        bool TutorialBlocksBan(GameCommand command)
        {
            if (m_Tutorial == TutorialStep.DeplatformLesson) return true;
            if (m_Tutorial != TutorialStep.TempBan) return false;
            // Its panel (with the rings) first.
            if (!TutorialPanelSeen) return true;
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
            foreach (var id in PartyEngine.BannableSuspects(s))
            {
                var g = s.Find(id);
                if (g != null && g.Info.Trouble) list.Add(id);
            }
            return list;
        }

        /// <summary>A blocked move: a short notice (not every frame of a held key, nor while the next panel is on its way).</summary>
        void NudgeTutorial()
        {
            // Not while the step's panel is still on its way (or hidden): the click just waits for it.
            if (Time.unscaledTime < m_TutorialShowAt || !TutorialPanelSeen) return;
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
            // The guided removal: its panel moves to a corner (with the trolls ringed) while the picker is open, and back.
            if (m_Tutorial == TutorialStep.RemoveForGood && picker != null && picker.IsOpen != m_TutorialPickerShown)
            {
                m_TutorialPickerShown = picker.IsOpen;
                m_TutorialDirty = true;
            }
            // The Deplatformed / Server Down splash too: the tutorial explains it once it has gone. A step that waits a moment
            // after its event stays hidden until then. The next stream pop-up comes first (2026-12-07): any panel steps aside
            // while it plays, from its first (still transparent) frame to its fade-out.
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
            var normie = TutorialNormie(s);
            var trophy = m_Tutorial == TutorialStep.InfoTrophy ? s.Find(m_TutorialTrophyId) : null;
            var args = new (string, object)[]
            {
                ("cap", capacity), ("trophies", PartyEngine.TrophiesToWin(s)), ("risk", PartyEngine.RiskLimit(s)), ("streams", s.TotalNights),
                ("first", Communities.MembersForFirstPoint), ("now", PartyEngine.TroubleTotal(s)), ("net", PartyEngine.NetTrouble(s)),
                ("admin", Bold(GuestType.ChatAdmin)), ("troll", Bold(GuestType.IneffectiveTroll)),
                ("normie", Bold(GuestType.Normie)), ("youth", Bold(TutorialTrophy)),
                ("action", GuestVisuals.ActionName(GuestType.ChatAdmin)),
                ("cost", TutorialCost(s)), ("trophy", trophy != null ? Bold(trophy.Kind) : string.Empty),
                ("step", GameRules.RemovalCostStep), ("min", GameRules.MinAudience),
                ("chance", Communities.CoreFanbaseEncoreChance(1)), ("top", Communities.CoreFanbaseEncoreChance(Communities.MaxPoints(Community.CoreFanbase))),
                ("cash", GameIcons.Amount(ResourceIcon.Cash, s.Cash)), ("influence", GameIcons.Amount(ResourceIcon.Influence, s.Influence)),
            };
            step.Title = Loc.Get($"tutorial.{key}.title", args);
            step.Body = Loc.Get($"tutorial.{key}.body", args);
            // Skip the Tutorial is offered once, on the first panel (2026-12-08).
            step.HideSkip = m_Tutorial != TutorialStep.Welcome;
            string next = Loc.Get("tutorial.next");
            var door = Rect(partyControls != null && partyControls.doorButton != null ? partyControls.doorButton.transform : null);
            var endButton = Rect(partyControls != null && partyControls.endButton != null ? partyControls.endButton.transform : null);
            var risk = Rect(hud != null ? hud.RiskAnchor : null);

            switch (m_Tutorial)
            {
                case TutorialStep.Welcome:
                    step.Dim = true;
                    step.Next = Loc.Get("tutorial.start");
                    break;
                case TutorialStep.AddViewer:
                case TutorialStep.AdminStream:
                    step.Target = door;
                    step.Dim = true;
                    step.Hint = Loc.Get("tutorial.add_viewer.hint");
                    break;
                case TutorialStep.YourChat:
                    step.Target = Rect(house != null ? house.transform : null);
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.FillChat:
                case TutorialStep.FillAgain:
                case TutorialStep.FillFanbase:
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
                case TutorialStep.EndFanbaseStream:
                    step.Target = endButton;
                    // A full chat: nobody else can come in.
                    if (s.SideFull(m_Member)) step.Body = Loc.Get("tutorial.end_stream.body_full", args);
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
                case TutorialStep.FanbaseStream:
                    // No dim: the viewers can be hovered as they come in (only Add Viewer works; ending early is locked).
                    step.Target = door;
                    step.Hint = Loc.Get("tutorial.risky_stream.hint");
                    break;
                case TutorialStep.RiskWarning:
                    // The Risk icons spotlit, Add Viewer ringed beside them (no dim: it's clicked next).
                    RiskWithMark(ref step, risk ?? door, door);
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
                    // A safety net: if a viewer can be bought after all, don't claim otherwise.
                    if (CanAffordAViewer(s)) step.Body = Loc.Get("tutorial.nothing_to_buy.body_some", args);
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
                case TutorialStep.GoLive:
                case TutorialStep.GoLiveBroke:
                case TutorialStep.GoLiveAgain:
                case TutorialStep.GoLiveFinal:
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
                    step.Target = risk ?? Rect(house != null ? house.transform : null);
                    step.MarksOutsideTarget = true;
                    var marks = new List<RectTransform>();
                    AddChatMark(marks, admin);
                    foreach (var troll in TutorialTrolls(s)) AddChatMark(marks, troll);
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
                case TutorialStep.CoreFanbase:
                {
                    // The shop, with a ring and the Core Fanbase icon on every Core Fanbase card for sale.
                    step.Target = ShopTarget();
                    step.Dim = true;
                    step.Next = next;
                    var marks = new List<RectTransform>();
                    foreach (var type in s.Shop)
                    {
                        if (!GuestCatalog.InCommunity(type, Community.CoreFanbase)) continue;
                        var item = planning != null ? planning.FindItem(type) : null;
                        if (item != null && !marks.Contains(item.transform as RectTransform)) marks.Add(item.transform as RectTransform);
                    }
                    step.Marks = marks.ToArray();
                    step.MarkColour = GameIcons.CommunityColor(Community.CoreFanbase);
                    step.MarkIcon = GameIcons.Sprite(Community.CoreFanbase);
                    break;
                }
                case TutorialStep.BuyNormie:
                    ShowBuyStep(ref step, s, GuestType.Normie, "tutorial.buy_normie.hint", args, next);
                    break;
                case TutorialStep.ShieldInfo:
                    // The Shield badge on the Normie's shop card (else the card, else the shop).
                    step.Target = ShieldBadge(GuestType.Normie) ?? ShopTarget();
                    step.Dim = true;
                    step.Next = next;
                    break;

                // --- stream 4 ---
                case TutorialStep.OneAway:
                    if (NormieQueued(s))
                    {
                        // The Risk spotlit, Add Viewer ringed: the Normie is next.
                        RiskWithMark(ref step, risk ?? door, door);
                        step.Hint = Loc.Get("tutorial.one_away.hint");
                    }
                    else
                    {
                        // No Normie to come (it wasn't bought): bank the stream instead.
                        RiskWithMark(ref step, risk ?? endButton, endButton);
                        step.Body = Loc.Get("tutorial.one_away.body_end", args);
                        step.Hint = Loc.Get("tutorial.end_stream.hint");
                    }
                    break;
                case TutorialStep.NormieShield:
                {
                    // The Risk spotlit, the Normie ringed in the chat.
                    var marks = new List<RectTransform>();
                    AddChatMark(marks, normie);
                    step.Target = risk ?? (marks.Count > 0 ? marks[0] : null);
                    step.Marks = marks.ToArray();
                    step.MarksOutsideTarget = true;
                    step.MarkColour = UIPalette.Gold;
                    step.Dim = true;
                    step.Next = next;
                    break;
                }

                // --- shop 4 ---
                case TutorialStep.RemoveIntro:
                    step.Target = planning != null ? planning.RemoveButtonRect : null;
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.RemoveForGood:
                    if (picker != null && picker.IsOpen)
                    {
                        // The picker is up: the Ineffective Trolls ringed in it, out of its way.
                        step.Corner = true;
                        var marks = new List<RectTransform>();
                        foreach (var g in s.Rolodex)
                        {
                            if (g.Kind != GuestType.IneffectiveTroll) continue;
                            var card = picker.FindCard(g.Id);
                            if (card != null) marks.Add(card);
                        }
                        step.Marks = marks.ToArray();
                        step.MarksOutsideTarget = true;
                        step.MarkColour = UIPalette.Gold;
                        step.Hint = Loc.Get("tutorial.remove_for_good.pick_hint", args);
                    }
                    else
                    {
                        step.Target = planning != null ? planning.RemoveButtonRect : null;
                        step.Dim = true;
                        if (CanRemoveNow(s)) step.Hint = Loc.Get("tutorial.remove_for_good.hint");
                        else
                        {
                            step.Body = Loc.Get("tutorial.remove_for_good.body_broke", args);
                            step.Next = next;
                        }
                    }
                    break;
                case TutorialStep.Trophies:
                {
                    // The Trophies in the menu bar spotlit, the Trophy viewer in the shop ringed.
                    step.Target = Rect(hud != null ? hud.PlaysAnchor : null);
                    step.Dim = true;
                    step.Next = next;
                    var item = planning != null ? planning.FindItem(TutorialTrophy) : null;
                    if (item != null)
                    {
                        step.Marks = new[] { item.transform as RectTransform };
                        step.MarksOutsideTarget = true;
                        step.MarkColour = UIPalette.Gold;
                    }
                    break;
                }
                case TutorialStep.StudentDiscount:
                    step.Target = planning != null ? planning.PowerButtonRect : null;
                    step.Dim = true;
                    if (StudentDiscountReady(s)) step.Hint = Loc.Get("tutorial.student_discount.hint");
                    else step.Next = next;
                    break;
                case TutorialStep.BuyFree:
                    ShowBuyStep(ref step, s, TutorialTrophy, "tutorial.buy_free.hint", args, next);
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
                case TutorialStep.InfoTrophy:
                {
                    var card = trophy != null && house != null ? house.FindCard(trophy.Id) : null;
                    step.Target = card != null ? card.transform as RectTransform : null;
                    InfoButtons(ref step);
                    break;
                }
                case TutorialStep.InfoTrophyGoal:
                    // End the Stream, ringed: one click wins.
                    step.Target = endButton;
                    step.Hint = Loc.Get("tutorial.end_stream.hint");
                    InfoButtons(ref step);
                    break;
                case TutorialStep.InfoServerDown:
                    step.Corner = true;
                    InfoButtons(ref step);
                    break;
                case TutorialStep.InfoSubCap:
                    step.Target = planning != null && planning.expandButton != null ? planning.ExpandButtonRect : null;
                    if (step.Target == null) step.Corner = true;
                    InfoButtons(ref step);
                    break;
            }
            m_TutorialOverlay.Show(step, StreamerVisuals.Portrait(s.StreamerOf(m_Member)));
            // The step's move can be made from a moment after now (TutorialPanelSeen).
            m_TutorialOnScreen = m_Tutorial;
            m_TutorialOnScreenAt = Time.unscaledTime;
        }

        /// <summary>A spotlight (the Risk) with one gold ring beside it (the button clicked next); no dim.</summary>
        static void RiskWithMark(ref TutorialOverlay.Step step, RectTransform target, RectTransform mark)
        {
            step.Target = target;
            if (mark == null || mark == target) return;
            step.Marks = new[] { mark };
            step.MarksOutsideTarget = true;
            step.MarkColour = UIPalette.Gold;
        }

        /// <summary>Adds a viewer's chat card (if it's on screen) to a list of rings.</summary>
        void AddChatMark(List<RectTransform> marks, GuestInstance g)
        {
            if (g == null || house == null) return;
            var card = house.FindCard(g.Id);
            if (card != null) marks.Add(card.transform as RectTransform);
        }

        /// <summary>The Shield badge on a shop card (else the card), or null when it isn't in the shop.</summary>
        RectTransform ShieldBadge(GuestType type)
        {
            var item = planning != null ? planning.FindItem(type) : null;
            if (item == null) return null;
            if (item.shieldBadge != null && item.shieldBadge.activeInHierarchy) return item.shieldBadge.transform as RectTransform;
            return item.transform as RectTransform;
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

        /// <summary>The chat's seats (filled or empty) on screen.</summary>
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

        /// <summary>A viewer in the shop can be bought right now (the guided part hasn't shown the Sub Cap raise or removals yet).</summary>
        bool CanAffordAViewer(PlayerState s)
        {
            if (s == null || s.Phase != GamePhase.Planning) return false;
            foreach (var type in s.Shop)
                if (PartyEngine.GetBuyBlocker(s, type, m_Member) == null) return true;
            return false;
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

        /// <summary>The price the current step talks about ({cost}).</summary>
        string TutorialCost(PlayerState s)
        {
            switch (m_Tutorial)
            {
                case TutorialStep.BuyChatAdmin: return GameIcons.Amount(ResourceIcon.Cash, PartyEngine.RecruitCost(s, GuestType.ChatAdmin));
                case TutorialStep.BuyNormie: return GameIcons.Amount(ResourceIcon.Cash, PartyEngine.RecruitCost(s, GuestType.Normie));
                // What the Trophy viewer costs (and, once it's free, would have cost).
                case TutorialStep.Trophies:
                case TutorialStep.BuyFree: return GameIcons.Amount(ResourceIcon.Cash, PartyEngine.FullRecruitCost(s, TutorialTrophy));
                case TutorialStep.RemoveIntro:
                case TutorialStep.RemoveForGood: return GameIcons.Amount(ResourceIcon.Influence, PartyEngine.RemovalCost(s, m_Member));
                case TutorialStep.InfoSubCap: return GameIcons.Amount(ResourceIcon.Influence, PartyEngine.ExpansionCost(s, m_Member));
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
                case TutorialStep.FillChat: return "fill_chat";
                case TutorialStep.ScoreValues: return "score_values";
                case TutorialStep.EndStream:
                case TutorialStep.EndAdminStream:
                case TutorialStep.EndFanbaseStream: return "end_stream";
                case TutorialStep.EndedBadly: return "deplatformed";
                case TutorialStep.Ban: return "ban";
                case TutorialStep.Shop: return "shop";
                case TutorialStep.BuyChatAdmin: return "buy_chat_admin";
                case TutorialStep.GoLive:
                case TutorialStep.GoLiveAgain:
                case TutorialStep.GoLiveFinal: return "go_live";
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
                case TutorialStep.CoreFanbase: return "core_fanbase";
                case TutorialStep.BuyNormie: return "buy_normie";
                case TutorialStep.ShieldInfo: return "info_shield";
                case TutorialStep.FanbaseStream: return "fanbase_stream";
                case TutorialStep.OneAway: return "one_away";
                case TutorialStep.NormieShield: return "normie_shield";
                case TutorialStep.FillFanbase: return "fill_fanbase";
                case TutorialStep.RemoveIntro: return "remove_intro";
                case TutorialStep.RemoveForGood: return "remove_for_good";
                case TutorialStep.Trophies: return "trophies";
                case TutorialStep.StudentDiscount: return "student_discount";
                case TutorialStep.BuyFree: return "buy_free";
                case TutorialStep.InfoTrophy: return "info_trophy";
                case TutorialStep.InfoTrophyGoal: return "info_trophy_goal";
                case TutorialStep.InfoServerDown: return "info_server_down";
                case TutorialStep.InfoSubCap: return "info_sub_cap";
                default: return "done";
            }
        }
    }
}
