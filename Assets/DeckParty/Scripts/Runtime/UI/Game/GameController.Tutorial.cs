using System.Collections.Generic;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// Puzzles (2026-12-05): the interactive tutorial, the puzzle map's first level, and the way back to the map.
    /// <para>The tutorial is a normal season on the hidden tutorial set (<see cref="ScenarioCatalog.TutorialScenarioId"/>,
    /// fixed seed, not saved) streamed by The Student (<see cref="StreamerType.TheStudent"/>, a tutorial-only streamer), with
    /// <see cref="TutorialOverlay"/> on top. Its first stream's queue is fixed (<see cref="PartyEngine.TutorialOpening"/>:
    /// Loyal Fan, Fish, Ineffective Troll, Fish, Ineffective Troll, Loyal Fan), so the steps can promise what happens next:
    /// the Fish after the Loyal Fan gives Core Fanbase its first point, and the six fill the chat with 2 Risk.</para>
    /// <para>Each step explains one thing and either waits for Next or for the player to do it (add a viewer, end the stream,
    /// use the active, buy, go live); the game's own events move it on, so it follows whatever really happens (a stream that
    /// ends Deplatformed or Server Down gets its own step). Skip (any step but the last) asks first, then counts the tutorial
    /// as skipped and goes back to the map, where the next level is open. The next stream pop-up waits for Keep Playing.</para>
    /// <para>Text: CSV tutorial.*. Look: UI Skin > Tutorial.</para>
    /// </summary>
    public sealed partial class GameController
    {
        enum TutorialStep
        {
            Off,
            Welcome,
            AddViewer,
            YourChat,
            Risk,
            SubCap,
            AddMore,
            /// <summary>What communities are, and the rule: different viewers from one raise its bonus.</summary>
            Communities,
            /// <summary>Loyal Fan + Fish: Core Fanbase's first point, highlighted.</summary>
            CoreFanbase,
            /// <summary>Free play until the chat is full (or "I'm Done Adding").</summary>
            FillChat,
            EndStream,
            EndedBadly,
            Ban,
            Shop,
            /// <summary>
            /// 2026-12-06: the Hype Men in the shop, ringed: they bring viewers who score straight away, their points are
            /// spare seats (insurance against Server Down), and some bring more than one.
            /// </summary>
            HypeMen,
            /// <summary>The Student's active: the next viewer bought is free.</summary>
            StudentDiscount,
            Buy,
            Influence,
            Trophies,
            GoLive,
            Done,
        }

        /// <summary>The steps counted in "3 / 17" (the branch for a stream that went wrong isn't counted).</summary>
        static readonly TutorialStep[] s_CountedSteps =
        {
            TutorialStep.Welcome, TutorialStep.AddViewer, TutorialStep.YourChat, TutorialStep.Risk, TutorialStep.SubCap,
            TutorialStep.AddMore, TutorialStep.Communities, TutorialStep.CoreFanbase, TutorialStep.FillChat, TutorialStep.EndStream,
            TutorialStep.Shop, TutorialStep.HypeMen, TutorialStep.StudentDiscount, TutorialStep.Buy, TutorialStep.Influence,
            TutorialStep.Trophies, TutorialStep.GoLive,
        };

        /// <summary>AddMore moves on after this many arrivals even if Core Fanbase has no point yet (a different queue).</summary>
        const int AddMoreFallbackArrivals = 3;

        /// <summary>This season was started from the puzzle map (a level, the tutorial or Free Play): its menus lead back there.</summary>
        string m_PuzzleLevel;
        bool m_PuzzleRun;
        bool m_TutorialRun;
        TutorialStep m_Tutorial;
        bool m_TutorialDirty;
        TutorialOverlay m_TutorialOverlay;
        /// <summary>Viewers that had joined the chat when the current step began (AddMore waits for one more).</summary>
        int m_TutorialArrivals;
        int m_TutorialArrivalsAtStep;
        /// <summary>
        /// The next stream pop-up held back while the tutorial's last panel is up (it used to cover it): shown on Keep Playing,
        /// dropped on Back to the Map. 0 = none.
        /// </summary>
        int m_TutorialHeldNight;
        string m_TutorialHeldWhose;

        /// <summary>The tutorial is guiding the player (its panel may be hidden for a moment by a pop-up).</summary>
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

        void EnterTutorial(TutorialStep step)
        {
            m_Tutorial = step;
            m_TutorialArrivalsAtStep = m_TutorialArrivals;
            m_TutorialDirty = true;
            if (step == TutorialStep.Done) PuzzleProgress.CompleteTutorial();
            if (step == TutorialStep.Off && m_TutorialOverlay != null) m_TutorialOverlay.Close();
        }

        /// <summary>
        /// The next stream pop-up, while the tutorial is up: held until the last panel's Keep Playing (true = held, the
        /// caller shows nothing now).
        /// </summary>
        bool HoldStreamCountForTutorial(int night, string whose)
        {
            if (!TutorialActive) return false;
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
            if (!TutorialActive || s == null) return;
            if (events != null)
                foreach (var e in events)
                    if (e.Type == GameEventType.GuestArrived) m_TutorialArrivals++;

            // The season ended (unlikely in a tutorial): it's done.
            if (s.IsGameOver)
            {
                if (m_Tutorial != TutorialStep.Done) PuzzleProgress.CompleteTutorial();
                EnterTutorial(TutorialStep.Off);
                return;
            }

            bool streamEnded = HasEvent(events, GameEventType.PartyEnded) || HasEvent(events, GameEventType.PoliceRaid) || HasEvent(events, GameEventType.FireMarshal);
            bool wentBadly = HasEvent(events, GameEventType.PoliceRaid) || HasEvent(events, GameEventType.FireMarshal);
            bool newStream = HasEvent(events, GameEventType.NightStarted);

            switch (m_Tutorial)
            {
                case TutorialStep.Welcome:
                case TutorialStep.AddViewer:
                case TutorialStep.YourChat:
                case TutorialStep.Risk:
                case TutorialStep.SubCap:
                case TutorialStep.AddMore:
                case TutorialStep.Communities:
                case TutorialStep.CoreFanbase:
                case TutorialStep.FillChat:
                case TutorialStep.EndStream:
                    if (streamEnded || s.Phase != GamePhase.Party)
                    {
                        EnterTutorial(wentBadly || s.Phase == GamePhase.RaidBlame ? TutorialStep.EndedBadly : TutorialStep.Shop);
                        return;
                    }
                    if (m_Tutorial == TutorialStep.AddViewer && HasEvent(events, GameEventType.GuestArrived)) EnterTutorial(TutorialStep.YourChat);
                    // The Fish after the Loyal Fan: Core Fanbase's first point.
                    else if (m_Tutorial == TutorialStep.AddMore && HasEvent(events, GameEventType.GuestArrived) &&
                             (CoreFanbaseScored(s) || m_TutorialArrivals - m_TutorialArrivalsAtStep >= AddMoreFallbackArrivals))
                        EnterTutorial(TutorialStep.Communities);
                    // A full chat: one more would crash the server, so end the stream.
                    else if (m_Tutorial == TutorialStep.FillChat && s.SideFull(m_Member)) EnterTutorial(TutorialStep.EndStream);
                    break;

                case TutorialStep.EndedBadly:
                case TutorialStep.Ban:
                    // The Temporary Ban was picked (or there was none): on to the shop.
                    if (newStream || s.Phase == GamePhase.Party) EnterTutorial(TutorialStep.Done);
                    else if (m_Tutorial == TutorialStep.Ban && s.Phase == GamePhase.Planning) EnterTutorial(TutorialStep.Shop);
                    break;

                case TutorialStep.Shop:
                case TutorialStep.HypeMen:
                case TutorialStep.StudentDiscount:
                case TutorialStep.Buy:
                case TutorialStep.Influence:
                case TutorialStep.Trophies:
                case TutorialStep.GoLive:
                    if (newStream || s.Phase == GamePhase.Party)
                    {
                        EnterTutorial(TutorialStep.Done);
                        return;
                    }
                    // Student Discount used: the next viewer is free, so buy one.
                    if (m_Tutorial == TutorialStep.StudentDiscount && HasEvent(events, GameEventType.FreeBuyArmed)) EnterTutorial(TutorialStep.Buy);
                    else if (m_Tutorial == TutorialStep.Buy && HasEvent(events, GameEventType.GuestPurchased)) EnterTutorial(TutorialStep.Influence);
                    // A purchase while the active step is up still counts as the buy.
                    else if (m_Tutorial == TutorialStep.StudentDiscount && HasEvent(events, GameEventType.GuestPurchased)) EnterTutorial(TutorialStep.Influence);
                    break;
            }
        }

        bool CoreFanbaseScored(PlayerState s) => s != null && PartyEngine.CommunityScore(s, Community.CoreFanbase) >= 1;

        void OnTutorialNext()
        {
            var s = State;
            switch (m_Tutorial)
            {
                case TutorialStep.Welcome: EnterTutorial(s != null && s.House.Count > 0 ? TutorialStep.YourChat : TutorialStep.AddViewer); break;
                case TutorialStep.YourChat: EnterTutorial(TutorialStep.Risk); break;
                case TutorialStep.Risk: EnterTutorial(TutorialStep.SubCap); break;
                // Already past the first community point (a different queue): straight to the communities.
                case TutorialStep.SubCap: EnterTutorial(CoreFanbaseScored(s) ? TutorialStep.Communities : TutorialStep.AddMore); break;
                case TutorialStep.Communities: EnterTutorial(CoreFanbaseScored(s) ? TutorialStep.CoreFanbase : TutorialStep.FillChat); break;
                case TutorialStep.CoreFanbase: EnterTutorial(s != null && s.SideFull(m_Member) ? TutorialStep.EndStream : TutorialStep.FillChat); break;
                case TutorialStep.EndedBadly:
                    EnterTutorial(s != null && s.Phase == GamePhase.RaidBlame ? TutorialStep.Ban : TutorialStep.Shop);
                    break;
                // The Hype Men in the shop next (the tutorial set has two; skipped if none are on sale).
                case TutorialStep.Shop: EnterTutorial(HypeMenOnSale(s).Count > 0 ? TutorialStep.HypeMen : AfterShop(s)); break;
                case TutorialStep.HypeMen: EnterTutorial(AfterShop(s)); break;
                // Buy shows Next only when nothing is affordable.
                case TutorialStep.Buy: EnterTutorial(TutorialStep.Influence); break;
                case TutorialStep.Influence: EnterTutorial(TutorialStep.Trophies); break;
                case TutorialStep.Trophies: EnterTutorial(TutorialStep.GoLive); break;
                // Done: Keep Playing, then the next stream pop-up that waited for it.
                case TutorialStep.Done:
                    EnterTutorial(TutorialStep.Off);
                    ReleaseHeldStreamCount();
                    break;
            }
        }

        void OnTutorialExtra()
        {
            switch (m_Tutorial)
            {
                // Buy / Student Discount: Not Now.
                case TutorialStep.Buy: EnterTutorial(TutorialStep.Influence); break;
                case TutorialStep.StudentDiscount: EnterTutorial(AnyAffordable(State) ? TutorialStep.Buy : TutorialStep.Influence); break;
                // AddMore / FillChat: I'm Done Adding (skip ahead to ending the stream).
                case TutorialStep.AddMore:
                case TutorialStep.FillChat:
                    EnterTutorial(TutorialStep.EndStream);
                    break;
                // Done: Back to the Map, or to How to Play (the held pop-up is dropped with the scene).
                case TutorialStep.Done:
                    m_TutorialHeldNight = 0;
                    EnterTutorial(TutorialStep.Off);
                    GoHome();
                    break;
            }
        }

        /// <summary>After the shop step: The Student's active if it can be used, else buying.</summary>
        TutorialStep AfterShop(PlayerState s)
        {
            if (StudentDiscountReady(s)) return TutorialStep.StudentDiscount;
            return AnyAffordable(s) ? TutorialStep.Buy : TutorialStep.Influence;
        }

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

        bool AnyAffordable(PlayerState s)
        {
            if (s == null) return false;
            foreach (var type in s.Shop)
                if (PartyEngine.GetBuyBlocker(s, type, m_Member) == null) return true;
            return false;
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
            // The Deplatformed / Server Down splash too: the tutorial explains it once it has gone.
            bool covered = m_Scoring || m_GameOverShown || ModalDialog.IsOpen || pauseMenu.IsOpen || RecapOpen || AuctionViewOpen ||
                           (outcomeSplash != null && outcomeSplash.IsShowing);
            m_TutorialOverlay.SetHidden(covered);
            if (covered || !m_TutorialDirty) return;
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
            var step = new TutorialOverlay.Step
            {
                Index = System.Array.IndexOf(s_CountedSteps, m_Tutorial) + 1,
                Count = s_CountedSteps.Length,
            };
            if (step.Index <= 0) step.Count = 0;
            string key = TutorialKey(m_Tutorial);
            step.Title = Loc.Get($"tutorial.{key}.title");
            int capacity = s.CapacityOf(m_Member);
            step.Body = Loc.Get($"tutorial.{key}.body", ("cap", capacity), ("trophies", PartyEngine.TrophiesToWin(s)), ("risk", PartyEngine.RiskLimit(s)),
                ("streams", s.TotalNights), ("first", Communities.MembersForFirstPoint));
            string next = Loc.Get("tutorial.next");

            switch (m_Tutorial)
            {
                case TutorialStep.Welcome:
                    step.Dim = true;
                    step.Next = Loc.Get("tutorial.start");
                    break;
                case TutorialStep.AddViewer:
                    step.Target = Rect(partyControls != null && partyControls.doorButton != null ? partyControls.doorButton.transform : null);
                    step.Dim = true;
                    step.Hint = Loc.Get("tutorial.add_viewer.hint");
                    break;
                case TutorialStep.YourChat:
                    step.Target = Rect(house != null ? house.transform : null);
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.Risk:
                    step.Target = Rect(hud != null ? hud.RiskAnchor : null);
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.SubCap:
                    step.Target = Rect(house != null ? house.transform : null);
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.AddMore:
                    // One more viewer (the Fish): the spotlight stays on Add Viewer.
                    step.Target = Rect(partyControls != null && partyControls.doorButton != null ? partyControls.doorButton.transform : null);
                    step.Dim = true;
                    step.Hint = Loc.Get("tutorial.add_more.hint");
                    break;
                case TutorialStep.Communities:
                    // The whole Communities panel: each icon is a community, hover one for its bonus.
                    step.Target = Rect(communityBeats != null ? communityBeats.transform : null);
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.CoreFanbase:
                {
                    // Core Fanbase's chip (its first point), else the panel.
                    var chip = communityBeats != null ? communityBeats.ChipRect(Community.CoreFanbase) : null;
                    step.Target = chip != null ? chip : Rect(communityBeats != null ? communityBeats.transform : null);
                    step.Dim = true;
                    step.Next = next;
                    break;
                }
                case TutorialStep.FillChat:
                    // Free to play: no dim (viewers' actions, Approve / Deny...).
                    step.Target = Rect(partyControls != null && partyControls.doorButton != null ? partyControls.doorButton.transform : null);
                    step.Hint = Loc.Get("tutorial.fill_chat.hint");
                    step.Extra = Loc.Get("tutorial.fill_chat.enough");
                    break;
                case TutorialStep.EndStream:
                    step.Target = Rect(partyControls != null && partyControls.endButton != null ? partyControls.endButton.transform : null);
                    // A full chat: one more viewer would crash the server.
                    if (s.SideFull(m_Member)) step.Body = Loc.Get("tutorial.end_stream.body_full", "cap", capacity);
                    step.Hint = Loc.Get("tutorial.end_stream.hint");
                    break;
                case TutorialStep.EndedBadly:
                    step.Title = Loc.Get(s.LastOutcome == PartyOutcome.FireMarshal ? "tutorial.server_down.title" : "tutorial.deplatformed.title");
                    step.Body = Loc.Get(s.LastOutcome == PartyOutcome.FireMarshal ? "tutorial.server_down.body" : "tutorial.deplatformed.body",
                        ("cap", capacity), ("risk", PartyEngine.RiskLimit(s)), ("first", Communities.MembersForFirstPoint));
                    step.Next = next;
                    // The Temporary Ban picker may be open in the middle: out of its way.
                    step.Corner = true;
                    break;
                case TutorialStep.Ban:
                    // The Temporary Ban picker is up: no dim, no Next (picking moves on), out of its way.
                    step.Hint = Loc.Get("tutorial.ban.hint");
                    step.Corner = true;
                    break;
                case TutorialStep.Shop:
                    step.Target = ShopTarget();
                    step.Dim = true;
                    step.Next = next;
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
                    // {two}: the Online Journalist, who brings two at once (the tutorial set's warning example).
                    step.Body = Loc.Get("tutorial.hype_men.body", ("first", Communities.MembersForFirstPoint),
                        ("seats", Communities.HypeSeats(Communities.MaxPoints(Community.HypeMen))), ("cap", capacity),
                        ("two", $"<b>{GuestVisuals.DisplayName(GuestType.OnlineJournalist)}</b>"));
                    step.Hint = Loc.Get("tutorial.hype_men.hint");
                    break;
                }
                case TutorialStep.StudentDiscount:
                    step.Target = planning != null ? planning.PowerButtonRect : null;
                    step.Dim = true;
                    step.Hint = Loc.Get("tutorial.student_discount.hint");
                    step.Extra = Loc.Get("tutorial.not_now");
                    break;
                case TutorialStep.Buy:
                    step.Target = ShopTarget();
                    step.Dim = true;
                    if (AnyAffordable(s))
                    {
                        // Student Discount waiting: any card is free.
                        if (s.FreeBuys > 0) step.Body = Loc.Get("tutorial.buy.body_free");
                        step.Hint = Loc.Get("tutorial.buy.hint");
                        step.Extra = Loc.Get("tutorial.not_now");
                    }
                    else
                    {
                        step.Body = Loc.Get("tutorial.buy.body_broke");
                        step.Next = next;
                    }
                    break;
                case TutorialStep.Influence:
                    step.Target = Rect(planning != null && planning.expandButton != null ? planning.expandButton.transform : null);
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.Trophies:
                    step.Target = Rect(hud != null ? hud.PlaysAnchor : null);
                    step.Dim = true;
                    step.Next = next;
                    break;
                case TutorialStep.GoLive:
                    step.Target = Rect(planning != null && planning.nextNightButton != null ? planning.nextNightButton.transform : null);
                    step.Dim = true;
                    step.Hint = Loc.Get("tutorial.go_live.hint");
                    break;
                case TutorialStep.Done:
                    // The last panel: Keep Playing or Back to the Map, no Skip (both fit inside the panel).
                    step.Dim = true;
                    step.HideSkip = true;
                    step.Next = Loc.Get("tutorial.keep_playing");
                    step.Extra = BackHomeCaption;
                    AudioService.Play(Sfx.Victory);
                    break;
            }
            m_TutorialOverlay.Show(step, StreamerVisuals.Portrait(s.StreamerOf(m_Member)));
        }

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
                case TutorialStep.SubCap: return "sub_cap";
                case TutorialStep.AddMore: return "add_more";
                case TutorialStep.Communities: return "communities";
                case TutorialStep.CoreFanbase: return "core_fanbase";
                case TutorialStep.FillChat: return "fill_chat";
                case TutorialStep.EndStream: return "end_stream";
                case TutorialStep.EndedBadly: return "deplatformed";
                case TutorialStep.Ban: return "ban";
                case TutorialStep.Shop: return "shop";
                case TutorialStep.HypeMen: return "hype_men";
                case TutorialStep.StudentDiscount: return "student_discount";
                case TutorialStep.Buy: return "buy";
                case TutorialStep.Influence: return "influence";
                case TutorialStep.Trophies: return "trophies";
                case TutorialStep.GoLive: return "go_live";
                default: return "done";
            }
        }
    }
}
