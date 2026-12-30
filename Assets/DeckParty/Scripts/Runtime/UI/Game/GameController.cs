using System.Collections;
using System.Collections.Generic;
using DeckParty.Core;
using DeckParty.Networking;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Runs the Game scene. Picks a local or networked session, renders the state it publishes, turns engine events into
    /// feedback, and converts clicks / hotkeys into GameCommands.
    /// In multiplayer any player's board can be on screen (it's an open-information game): your own board is interactive
    /// when it's your move, everyone else's is shown live and read-only, with the active player's presence signals.
    /// Split into partial files: this one (flow, rendering, actions), .Presence (presence, emotes, turn timer) and
    /// .Juice (event effects, scoring sequence, link lines).
    /// </summary>
    public sealed partial class GameController : MonoBehaviour
    {
        [Header("Main views")]
        [SerializeField] internal HudView hud;
        [SerializeField] internal GameObject partyRoot;
        [SerializeField] internal HouseView house;
        [SerializeField] internal PartyControlsView partyControls;
        [SerializeField] internal PlanningView planning;
        [SerializeField] internal RaidBlameView raidBlame;
        [SerializeField] internal TargetingBannerView targetingBanner;

        [Header("Side panel")]
        [SerializeField] internal EventLogView log;
        [SerializeField] internal OpponentsView opponents;
        [Tooltip("Multiplayer text chat. Hidden while FX Library > Text Chat is off (players use emotes); kept for future modes.")]
        [SerializeField] internal ChatView chat;
        [Tooltip("The Activity / Chat tabs holding the log and the chat. Hidden unless the Activity log is on (menu) or text chat is.")]
        [SerializeField] internal SideTabsView feed;
        [SerializeField] internal FacecamView facecam;

        [Header("Stream chat")]
        [Tooltip("The chat bubble the viewers sit in, with its tail pointing at the scene above.")]
        [SerializeField] internal ChatBubbleView chatBubble;
        [Tooltip("Emojis floating up from the viewers in chat.")]
        [SerializeField] internal ViewerEmojiView viewerEmojis;
        [Tooltip("Community Beats: each community's live score and bonus, top-right of the chat bubble.")]
        [SerializeField] internal CommunityBeatsView communityBeats;

        [Header("Overlays")]
        [SerializeField] internal GuestPickerView picker;
        [SerializeField] internal RolodexView rolodex;
        [SerializeField] internal GameOverView gameOver;
        [SerializeField] internal PauseMenuView pauseMenu;
        [SerializeField] internal BannerView banner;
        [SerializeField] internal EffectsView effects;
        [SerializeField] internal VenueBackgroundView background;
        [Tooltip("Full-screen Deplatform / Server Down images (Game Database > Stream Endings).")]
        [SerializeField] internal OutcomeSplashView outcomeSplash;
        [Tooltip("Free For All: what every player did this round (opened from the bar above the board).")]
        [SerializeField] internal RoundSummaryView roundSummary;

        [Header("Polish (optional)")]
        [SerializeField] internal StreamerAnxietyView anxiety;
        [SerializeField] internal PresenceView presence;
        [SerializeField] internal EmoteView emotes;
        [SerializeField] internal StreamOverlayView overlay;
        [Tooltip("The shop timer (scenes built since 2026-11-28 have it in the shop, just above Go Live; older ones are moved there at start).")]
        [SerializeField] internal TurnTimerView turnTimer;
        [SerializeField] internal LinkLinesView links;

        const int HistoryLimit = 150;

        IGameSession m_Session;
        DeckPartyNetSession m_Net;
        ViewBarView m_ViewBar;
        string m_VenueChoice;
        string m_IntroLine;
        bool m_GameOverScheduled;
        bool m_GameOverShown;
        bool m_ResultsDismissed;
        readonly List<int> m_Arrivals = new List<int>();
        readonly List<int> m_Pulses = new List<int>();

        // Whose board is on screen (multiplayer), plus every player's log lines.
        ulong m_ViewId;
        readonly Dictionary<ulong, List<string>> m_History = new Dictionary<ulong, List<string>>();

        // Action targeting: the acting viewer, the option chosen in the choice dialog and the viewers picked so far.
        int m_TargetActor = -1;
        int m_Option;
        readonly List<int> m_Picks = new List<int>();

        // Distracted Boyfriend: the revealed viewer chosen, while the player picks who they replace.
        int m_AttractionChoice = -1;
        bool m_AttractionSubmitted;

        /// <summary>The local player's state.</summary>
        PlayerState State => m_Session != null ? m_Session.State : null;
        /// <summary>The state on screen: yours, or the player you're watching.</summary>
        PlayerState View => ViewingOwn ? State : m_Net.GetState(m_ViewId) ?? State;
        ulong LocalId => m_Net != null ? m_Net.LocalClientId : 0UL;
        bool ViewingOwn => m_Net == null || m_ViewId == LocalId;
        bool TakingTurns => m_Net != null && m_Net.TakingTurns;
        bool MyTurn => !TakingTurns || m_Net.ActivePlayer == LocalId;
        /// <summary>True when clicks and hotkeys may act: your own board, and (in Take Turns) your turn.</summary>
        bool CanAct => ViewingOwn && MyTurn;
        string ViewOwnerName => ViewingOwn ? null : NameOf(m_ViewId);
        bool Targeting => m_TargetActor >= 0 || m_AttractionChoice >= 0;

        // ================================================================== lifecycle

        void Start()
        {
            // The owned cards (Audience, pickers, waiting viewer, auction prize) are the shop's cards: hand them its built-in one.
            if (planning != null && planning.shopItemPrefab != null)
            {
                OwnedCards.BuiltInPrefab = planning.shopItemPrefab;
                OwnedCards.BuiltInAspect = planning.tileAspect;
            }
            // The 16:9 design frame (2026-11-29): scenes built before it get the menu bar's full-width row and 16:9 items here.
            if (hud != null) DesignFrame.FrameMenuBar(hud.transform as RectTransform);
            // Server Down's last viewers in (in the stream summary) look as they did in chat.
            if (house != null) ServerDownStrip.AvatarPrefab = house.cardPrefab;
            // The shop timer sits just above Go Live / Ready (2026-11-28); older scenes had it over the Stream Chat.
            if (planning != null) turnTimer = planning.shopTimer != null ? planning.shopTimer : planning.AdoptShopTimer(turnTimer);
            HookViews();
            SetupPad();

            bool networked = NetworkService.HasInstance && NetworkService.Instance.IsActive && DeckPartyNetSession.Instance != null;
            if (networked) StartNetwork(DeckPartyNetSession.Instance);
            else StartLocal();

            // Multiplayer listens to every player's snapshots instead (see StartNetwork).
            if (m_Net == null) m_Session.StateChanged += OnStateChanged;
            // Special event: the hidden auction (online and couch play).
            HookAuction();
            m_Session.CommandRejected += OnCommandRejected;
            Loc.Changed += OnLanguageChanged;
            AppSettings.Changed += UpdateFeedVisibility;
            UpdateFeedVisibility();

            // Re-read the platform each game (its logo may have been edited in the Game Database since the last one).
            SiteTheme.Apply(State != null ? StreamerVisuals.Platform(State.StreamerOf(m_Member)) : SiteTheme.Platform, true);

            if (State != null)
            {
                TrackRecap(LocalId, State, null);
                ApplyVenue(true);
                RenderAll();
                SetupTutorial();
                SetupPuzzleTips();
                IntroBanner();
            }
            else
            {
                banner.Show(Loc.Get("game.connecting"), Loc.Get("game.waiting_host"), UIPalette.Teal, 2f);
            }
        }

        void StartLocal()
        {
            var launch = SceneFlow.PendingLaunch;
            SceneFlow.PendingLaunch = null;

            PlayerState state = null;
            // Stream setups aren't picked any more (2026-11-17): the streamer's own setup, or the default.
            string venue = AppSettings.VenueAuto;

            // Each way into a season has its own save (2026-12-05): the launch names the slot it carries on with.
            if (launch != null && launch.ContinueSave && SaveSystem.TryLoad(launch.SaveSlot, out var saved, out var savedVenue))
            {
                state = saved;
                venue = savedVenue;
                log.Add(Loc.Get("game.welcome_back", "set", $"<b>{ContentText.ScenarioName(state.ScenarioId)}</b>", "night", state.Night));
            }

            // The puzzle map's tutorial (2026-12-05): its own small set, always dealt the same way.
            bool tutorial = launch != null && launch.Tutorial;
            if (state == null)
            {
                int scenarioId = tutorial ? ScenarioCatalog.TutorialScenarioId : launch != null ? launch.ScenarioId : AppSettings.LastScenario;
                uint seed = tutorial ? ScenarioCatalog.TutorialSeed : launch != null && launch.Seed != 0 ? launch.Seed : NewSeed();
                if (launch != null && !string.IsNullOrEmpty(launch.VenueChoice)) venue = launch.VenueChoice;
                byte pick = launch != null ? launch.Streamer : AppSettings.LastStreamer;
                // The tutorial is always played by The Student (2026-12-05), a streamer no one can pick. A Puzzles level not beaten
                // yet is played by its own streamer (2026-12-18), locked or not. Otherwise Random lands on a streamer this player
                // has unlocked (for single player; couch play is multiplayer).
                bool couchLaunch = launch != null && launch.Couch;
                var streamer = tutorial ? StreamerType.TheStudent
                    : launch != null && launch.FixedStreamer && StreamerCatalog.IsValid((StreamerType)pick) ? (StreamerType)pick
                    : StreamerCatalog.Resolve(pick, new System.Random((int)seed), Unlocks.StreamerMask(!couchLaunch));
                var mode = launch != null ? launch.Mode : GameMode.Classic;
                // Couch play is competitive multiplayer: 20 streams and 3 Trophies to win, like an online match (2026-11-18).
                // Campaign (Puzzles) levels too since 2026-12-30, and Versus the AI since 2026-12-31 (user requests; they
                // were 25 and 4): every classic season is 20 streams and 3 Trophies now.
                bool couchMatch = launch != null && launch.Couch;
                bool versusAi = launch != null && launch.VersusAi;
                bool puzzle = mode == GameMode.Classic && !couchMatch && !versusAi;
                int streams = mode == GameMode.Endless ? GameRules.EndlessStartingStreams
                    : couchMatch ? GameRules.CompetitiveStreams : versusAi ? GameRules.VersusAiStreams
                    : puzzle ? GameRules.PuzzleStreams : GameRules.DefaultNights;
                int goal = couchMatch ? GameRules.CompetitiveTrophiesToWin : versusAi ? GameRules.VersusAiTrophiesToWin
                    : puzzle ? GameRules.PuzzleTrophiesToWin : GameRules.DiamondsToWin;
                // The custom set: the viewers picked on the character set screen (or, for Play Again and a quick start, the saved set).
                var custom = scenarioId == ScenarioCatalog.CustomScenarioId ? launch?.CustomSet ?? CustomSetStore.Load() : null;
                state = PartyEngine.CreateGame(scenarioId, seed, streams, streamer, mode, trophiesToWin: goal, customSet: custom);
                log.Add(mode == GameMode.Endless
                    ? Loc.Get("game.endless_welcome", ("set", $"<b>{ContentText.ScenarioName(scenarioId)}</b>"), ("nights", state.TotalNights),
                        ("cost", GameRules.EndlessFirstTrophyCost))
                    : Loc.Get("game.welcome", ("set", $"<b>{ContentText.ScenarioName(scenarioId)}</b>"), ("count", PartyEngine.TrophiesToWin(state)), ("nights", state.TotalNights)));
                if (streamer != StreamerType.None)
                    log.Add(Loc.Get("game.streamer_intro", "streamer", StreamerVisuals.NameTag(streamer), "power", StreamerVisuals.PowerName(streamer)));
            }

            m_VenueChoice = venue;
            // Versus the AI and couch play aren't saved (the second season couldn't be resumed), so any saved season stays.
            bool versus = launch != null && launch.VersusAi && !launch.ContinueSave;
            bool couch = launch != null && launch.Couch && !launch.ContinueSave;
            // The tutorial isn't saved either. Everything else saves into its own slot: its Puzzles level, its Free Play set or
            // the Endless run (2026-12-05), so other seasons in progress stay where they are.
            string saveSlot = versus || couch || tutorial ? null : SaveSlots.ForLaunch(launch, state);
            EndAbandonedRandomStreak(state, saveSlot, launch);
            m_Local = new LocalGameSession(state, venue, saveSlot);
            NotePuzzleLaunch(launch, state);
            m_Session = m_Local;
            opponents.gameObject.SetActive(false);
            if (emotes != null) SetEmotesVisible(false);
            SetupRival(versus ? launch : null, state);
            SetupCouch(couch ? launch : null, state);
        }

        /// <summary>
        /// The Random Mix win streak (2026-12-09): a new Random Mix season starting over one still in progress in its slot
        /// (Restart on the Puzzles map or the character set screen) gives that run up, which ends the streak like a loss. Checked
        /// here, as the new season replaces the save, so backing out of the streamer select costs nothing.
        /// </summary>
        static void EndAbandonedRandomStreak(PlayerState state, string saveSlot, SinglePlayerLaunch launch)
        {
            if (state == null || saveSlot == null || (launch != null && launch.ContinueSave)) return;
            if (state.IsEndless || !ScenarioCatalog.Get(state.ScenarioId).IsRandom) return;
            if (!SaveSystem.TryLoad(saveSlot, out var previous, out _) || previous == null) return;
            if (previous.IsEndless || !ScenarioCatalog.Get(previous.ScenarioId).IsRandom) return;
            ProgressStore.AbandonRandomRun();
        }

        void StartNetwork(DeckPartyNetSession net)
        {
            m_Net = net;
            m_Session = new NetworkGameSession(net);
            m_VenueChoice = AppSettings.VenueAuto;
            m_ViewId = net.LocalClientId;
            // Teams (2v2, co-op): your place in your team's season (your queue, Sub Cap and Audience).
            m_Member = net.MemberOf(net.LocalClientId);
            m_RecapActive = net.ActivePlayer;
            if (net.TakingTurns && net.ActivePlayer != DeckPartyNetSession.NoPlayer) m_ViewId = net.ActivePlayer;

            opponents.gameObject.SetActive(true);
            DockNotices();
            // Text chat is switched off (players talk with emotes); it still works if FX Library > Text Chat is turned on.
            if (TextChatOn) chat.Bind(net);
            if (feed != null) feed.MarkRead(SideTabsView.Tab.Chat);
            opponents.PlayerClicked += ShowBoard;
            // Teams: the Audience shows each player's cards in their own column, named.
            rolodex.MemberName = TeamMemberName;
            opponents.IsMuted = id => m_Muted.Contains(id);
            opponents.MuteToggled += ToggleMute;
            opponents.PresenceLine = PresenceLine;
            EventText.PlayerName = index => ColoredName(net.ClientAtIndex(index));
            EventText.Multiplayer = true;

            // The strip of text above the stream (whose stream, whose turn, Watch / Back buttons) is gone (2026-11-18): the
            // Players panel switches boards (click a name; your own brings you back) and Free For All's stream recaps are on
            // the shop gate. m_ViewBar stays null, so UpdateViewBar does nothing.

            net.PlayersChanged += OnPlayersChanged;
            net.PhaseChanged += OnMatchPhaseChanged;
            net.HeadlineReceived += OnHeadline;
            net.PlayerStateReceived += OnPlayerState;
            net.ActivePlayerChanged += OnActivePlayerChanged;
            net.PresenceReceived += OnPresenceReceived;
            net.EmoteReceived += OnEmoteReceived;
            net.RivalPowerUsed += OnRivalPowerUsed;
            net.StageChanged += OnStageChanged;
            net.RequestState();
            net.ReportViewing(m_ViewId);

            if (emotes != null)
            {
                SetEmotesVisible(FxLibrary.Current.emotes);
                emotes.EmoteClicked += index => net.SendEmote(index);
            }

            m_IntroLine = MultiplayerIntro();
            log.Add(m_IntroLine);
            opponents.Render(net, m_ViewId);
            UpdateViewBar();
        }

        string MultiplayerIntro()
        {
            var settings = m_Net.Settings;
            return Loc.Get("game.mp_intro", ("set", $"<b>{ContentText.ScenarioName(settings.ScenarioId)}</b>"), ("nights", settings.Nights), ("mode", MatchModes.ShortName(settings.Mode)));
        }

        bool TextChatOn => m_Net != null && FxLibrary.Current.textChat;

        /// <summary>The side panel's Activity log is off unless switched on in the menu; the Chat tab only exists with text chat on.</summary>
        void UpdateFeedVisibility()
        {
            // The Activity log is a multiplayer panel (2026-11-21): never in single player or couch play.
            bool activity = AppSettings.ShowActivityLog && m_Net != null;
            bool chatOn = TextChatOn;
            if (feed != null) feed.SetAvailable(activity, chatOn);
            else
            {
                if (log != null) log.gameObject.SetActive(activity);
                if (chat != null) chat.gameObject.SetActive(chatOn);
            }
        }

        /// <summary>The emote buttons sit in their own panel in the side panel (multiplayer only).</summary>
        void SetEmotesVisible(bool visible)
        {
            emotes.gameObject.SetActive(visible);
            // The panel is the buttons' parent, or its parent when the panel has a border (bordered panels hold a "Fill").
            var panel = emotes.transform.parent;
            if (panel != null && panel.name != EmoteBarName) panel = panel.parent;
            if (panel != null && panel.name == EmoteBarName) panel.gameObject.SetActive(visible);
        }

        /// <summary>Name of the side panel's emote panel (GameSceneBuilder).</summary>
        public const string EmoteBarName = "EmoteBar";

        void OnDestroy()
        {
            UnhookAuction();
            TeardownTutorial();
            TeardownPuzzleTips();
            Loc.Changed -= OnLanguageChanged;
            AppSettings.Changed -= UpdateFeedVisibility;
            EventText.PlayerName = null;
            EventText.Multiplayer = false;
            CommunityVisuals.LiveState = null;
            if (m_Session != null)
            {
                m_Session.StateChanged -= OnStateChanged;
                m_Session.CommandRejected -= OnCommandRejected;
                m_Session.Dispose();
            }
            if (m_Net != null)
            {
                m_Net.PlayersChanged -= OnPlayersChanged;
                m_Net.PhaseChanged -= OnMatchPhaseChanged;
                m_Net.HeadlineReceived -= OnHeadline;
                m_Net.PlayerStateReceived -= OnPlayerState;
                m_Net.ActivePlayerChanged -= OnActivePlayerChanged;
                m_Net.PresenceReceived -= OnPresenceReceived;
                m_Net.EmoteReceived -= OnEmoteReceived;
                m_Net.RivalPowerUsed -= OnRivalPowerUsed;
                m_Net.StageChanged -= OnStageChanged;
            }
            AudioService.SetMuffled(false);
        }

        void HookViews()
        {
            hud.RolodexClicked += ToggleRolodex;
            hud.MenuClicked += OpenPause;

            house.AbilityClicked += card => BeginAbility(card.GuestId);
            house.CardClicked += OnHouseCardClicked;

            partyControls.DoorClicked += () => Submit(GameCommand.OpenDoor());
            partyControls.EndClicked += EndParty;
            partyControls.AdmitClicked += () => Submit(GameCommand.AdmitPeeked());
            partyControls.RejectClicked += () => Submit(GameCommand.RejectPeeked());

            planning.BuyClicked += type => Submit(GameCommand.Buy(type));
            planning.ExpandClicked += () => Submit(GameCommand.ExpandHouse());
            planning.RemoveClicked += OpenRemovePicker;
            planning.RolodexClicked += ToggleRolodex;
            planning.NextNightClicked += NextNight;
            planning.PowerClicked += UseStreamerPower;
            planning.ShopReadyClicked += ToggleShopReady;
            planning.AddStreamClicked += BuyExtraStream;
            planning.AddShopViewerClicked += OpenShopViewerChoice;

            raidBlame.GuestChosen += id => Submit(GameCommand.Blame(id));
            raidBlame.MemberName = TeamMemberName;
            targetingBanner.CancelClicked += () => CancelTargeting(true);
            targetingBanner.ConfirmClicked += ConfirmTargets;

            pauseMenu.QuitClicked += QuitGame;
            pauseMenu.VenueChosen += ChangeVenue;
            pauseMenu.OpenChanged += open => AudioService.SetMuffled(open);

            HookPresenceSources();
        }

        static uint NewSeed() => (uint)Random.Range(1, int.MaxValue);

        void IntroBanner()
        {
            if (TakingTurns)
            {
                AnnounceTurn(m_Net.ActivePlayer);
                return;
            }
            var s = State;
            if (s == null || s.Phase != GamePhase.Party || s.House.Count > 0) return;
            if (IsCouch)
            {
                // Couch play opens on Player 1's turn.
                banner.Show(Loc.Get("couch.turn_title", "player", CouchName(m_Local.ActiveSeat)),
                    Loc.Get("couch.turn_sub", "night", s.Night, "total", s.TotalNights), UIPalette.PlayerColor(m_Local.ActiveSeat), 1.4f);
                return;
            }
            // The tutorial too (2026-12-07): the count plays first, and its first panel waits for it to fade (UpdateTutorial).
            if (ShowStreamCount(s.Night, s.TotalNights, null)) return;
            banner.Show(Loc.Get("game.night_banner", "night", s.Night),
                Loc.Get("game.night_sub", "set", ContentText.ScenarioName(s.ScenarioId), "count", s.NightsRemaining), UIPalette.Purple, 1.2f);
        }

        void OnLanguageChanged()
        {
            if (m_Net != null)
            {
                m_IntroLine = MultiplayerIntro();
                RefillLog();
            }
            RenderAll();
            if (Targeting) UpdateTargetingBanner();
        }

        // ================================================================== state updates

        void OnStateChanged(PlayerState s, IReadOnlyList<GameEvent> events) => OnPlayerState(LocalId, s, events);

        void OnPlayerState(ulong owner, PlayerState s, IReadOnlyList<GameEvent> events)
        {
            // Whoever's command produced this snapshot (teams: maybe your teammate).
            ulong actor = owner;
            // Teams share a season and it comes in under whoever acted: your partner's moves are your board's, and a watched
            // team's board is the same whichever of them acted.
            if (m_Net != null && m_Net.IsTeamMode)
            {
                if (m_Net.SameTeam(owner, LocalId)) owner = LocalId;
                else if (m_Net.SameTeam(owner, m_ViewId)) owner = m_ViewId;
            }
            bool own = owner == LocalId;
            // Your teammate acted on your shared season (2026-11-18 fix): your board updates, but what you have open (the
            // Remove a Viewer picker, a target choice...) stays open, and their purchases and actives don't play your feedback.
            bool partner = own && actor != LocalId && m_Net != null && m_Net.SameTeam(actor, LocalId);
            // Recaps are kept per team (both players' names and streamers on one column), so key them by the team.
            ulong recapKey = RecapKey(owner);
            RecordRound(owner, s, events);
            TrackRecap(recapKey, s, events);
            // Couch play: the log names whose turn it is ("Player 1 earns..."). Teams: your teammate's moves name them.
            var lines = Describe(s, events, partner ? NameOf(actor) : own ? CouchWho : NameOf(owner));
            Remember(owner, lines);
            bool switched = false;

            if (own)
            {
                // Achievements (2026-12-18): what happened in your own season (your teammate's recruits and actions aren't yours).
                AchievementTracker.OwnState(s, events, m_Member, partner);
                // The Puzzles tutorial follows what happens in your stream.
                TutorialOnState(s, events);
                // The Puzzles levels' tips (2026-12-09).
                PuzzleTipsOnState(s, events);
                if (!partner) m_AttractionSubmitted = false;
                if (m_TargetActor >= 0 && (s.Phase != GamePhase.Party || PartyEngine.GetAbilityBlocker(s, m_TargetActor) != null)) CancelTargeting(false);
                if (m_AttractionChoice >= 0 && (!s.AttractionPending || !s.AttractionCandidates.Contains(m_AttractionChoice))) CancelTargeting(false);
                // Only a change of phase (the stream ended, the next one began) closes the picker; your teammate buying,
                // removing or using an active in the same shop doesn't.
                if (picker.IsOpen && s.Phase != picker.OpenedPhase) picker.Close();

                // Synchronized / Race: when your next night starts, come back from watching someone else.
                if (!ViewingOwn && !TakingTurns && HasEvent(events, GameEventType.NightStarted))
                {
                    ShowBoard(owner);
                    switched = true;
                }
            }

            if (owner != m_ViewId)
            {
                // Not on screen: the side panel updates from the player list. Your own changes can still end your season.
                if (own) RenderAll();
                return;
            }

            if (!switched)
                foreach (var line in lines) log.Add(line);

            // A newer move on this board while the last one is still playing out (multiplayer: a teammate, a watched player):
            // the rest of the last one plays at once, and its end is where this one starts from.
            if (m_Staging) FinishStaging(true, superseded: true);

            // A successful stream ends with the scoring sequence before the shop appears.
            if (TryStartScoring(s, events)) return;

            ApplyVenue(false);
            // A move worth watching (brought-in guests, mid-stream scorings, a Deplatform) plays out step by step (2026-12-08).
            if (TryStageSnapshot(s, events, own ? null : NameOf(owner), partner ? NameOf(actor) : null)) return;
            ProcessEvents(s, events, own ? null : NameOf(owner), partner ? NameOf(actor) : null);
            RenderAll();
            PlayCardAnimations(s, events);
        }

        void OnCommandRejected(string reason)
        {
            m_AttractionSubmitted = false;
            ToastView.Show(Loc.Error(reason), ToastKind.Warning);
            AudioService.Play(Sfx.Error);
        }

        static bool HasEvent(IReadOnlyList<GameEvent> events, GameEventType type)
        {
            if (events == null) return false;
            foreach (var e in events)
                if (e.Type == type) return true;
            return false;
        }

        static List<string> Describe(PlayerState s, IReadOnlyList<GameEvent> events, string owner)
        {
            var lines = new List<string>();
            if (events == null) return lines;
            foreach (var e in events)
            {
                var line = EventText.Describe(e, s, owner);
                if (line != null) lines.Add(line);
            }
            return lines;
        }

        void Remember(ulong owner, List<string> lines)
        {
            if (m_Net == null || lines.Count == 0) return;
            if (!m_History.TryGetValue(owner, out var history)) m_History[owner] = history = new List<string>();
            history.AddRange(lines);
            if (history.Count > HistoryLimit) history.RemoveRange(0, history.Count - HistoryLimit);
        }

        // ================================================================== watching other players

        string NameOf(ulong clientId) => m_Net != null ? m_Net.PlayerName(clientId) : Loc.Get("common.you");

        Color ColorOf(ulong clientId) =>
            m_Net != null && m_Net.TryGetPlayer(clientId, out var p) ? UIPalette.PlayerColor(p.ColorIndex) : UIPalette.Teal;

        string ColoredName(ulong clientId) => GuestVisuals.Colored(NameOf(clientId), ColorOf(clientId));

        /// <summary>Puts a player's board on screen (multiplayer). Your own board is interactive when it's your move.</summary>
        void ShowBoard(ulong clientId)
        {
            if (m_Net == null) return;
            // Your teammate's board is your own (you share the season).
            if (m_Net.SameTeam(clientId, LocalId)) clientId = LocalId;
            // Every mode (Free For All included) lets you watch another player's stream live and read-only; clicking your own
            // name brings you back and gives you your controls again.
            if (clientId != LocalId && m_Net.GetState(clientId) == null)
            {
                ToastView.Show(Loc.Get("game.board_loading", "player", NameOf(clientId)), ToastKind.Info);
                return;
            }

            if (clientId != m_ViewId)
            {
                // The previous board's scoring sequence and your own confirm dialogs belong to that board (2026-11-28).
                StopScoring();
                CloseStaleActionDialog(true);
                CancelTargeting(false);
                if (picker.IsOpen) picker.Close();
                m_ViewId = clientId;
                m_LastLive = null;
                m_Arrivals.Clear();
                m_Pulses.Clear();
                RefillLog();
                if (presence != null) presence.Clear();
                // Nothing visual from the previous board may carry over: these objects are shared by every board.
                if (viewerEmojis != null) viewerEmojis.Clear();
                if (planning.power != null) planning.power.ResetPose();
                if (outcomeSplash != null) outcomeSplash.Hide();
                m_Net.ReportViewing(clientId);
                Fx.Play(FxCue.BoardSwitch, partyRoot.transform);
                ApplyVenue(true);
            }
            RenderAll();
            if (m_Presence.TryGetValue(clientId, out var msg)) RenderPresence(clientId, msg);
        }

        void RefillLog()
        {
            log.Clear();
            if (!string.IsNullOrEmpty(m_IntroLine)) log.Add(m_IntroLine);
            if (m_History.TryGetValue(m_ViewId, out var history))
                foreach (var line in history) log.Add(line);
            // Another player's history isn't news.
            if (feed != null) feed.MarkRead(SideTabsView.Tab.Activity);
        }

        void OnActivePlayerChanged(ulong active)
        {
            if (!TakingTurns) return;
            TrackRecapTurn(active);
            m_Presence.Clear();
            if (presence != null) presence.Clear();
            if (active == DeckPartyNetSession.NoPlayer)
            {
                RenderAll();
                return;
            }
            // Everyone follows the player whose turn it is.
            ShowBoard(active);
            AnnounceTurn(active);
        }

        void AnnounceTurn(ulong active)
        {
            if (m_Net == null || active == DeckPartyNetSession.NoPlayer || m_Net.Phase != MatchPhase.InGame) return;
            var s = m_Net.GetState(active);
            string night = s != null ? Loc.Get("game.night_of", "night", s.Night, "total", s.TotalNights) : string.Empty;
            if (active == LocalId)
            {
                banner.Show(Loc.Get("game.your_turn"), night + "  -  " + Loc.Get("game.everyone_watching"), UIPalette.Gold, 1.4f);
                AudioService.Play(Sfx.Notify);
            }
            else
            {
                banner.Show(Loc.Get("game.their_turn", "player", NameOf(active)), night + "  -  " + Loc.Get("game.watching_live"), ColorOf(active), 1.2f);
            }
            Fx.Play(FxCue.TurnBanner, banner.transform);
        }

        void UpdateViewBar()
        {
            if (m_ViewBar == null || m_Net == null) return;
            if (UpdateFreeForAllBar()) return;
            ulong active = m_Net.ActivePlayer;
            string watchers = WatchersText();

            if (TakingTurns && m_Net.Phase == MatchPhase.InGame && active != DeckPartyNetSession.NoPlayer)
            {
                if (active == LocalId)
                {
                    if (ViewingOwn) m_ViewBar.Set(Loc.Get("bar.your_turn_watching") + watchers, UIPalette.Gold, null, null);
                    else m_ViewBar.Set(Loc.Get("bar.your_turn_looking", "player", ColoredName(m_ViewId)), UIPalette.Gold, Loc.Get("bar.back_to_turn"), () => ShowBoard(LocalId));
                }
                else if (m_ViewId == active)
                {
                    m_ViewBar.Set(Loc.Get("bar.their_turn", "player", ColoredName(active)), ColorOf(active), Loc.Get("bar.my_stream"), () => ShowBoard(LocalId));
                }
                else
                {
                    string whose = ViewingOwn ? Loc.Get("bar.your_stream") : Loc.Get("bar.players_stream", "player", ColoredName(m_ViewId));
                    m_ViewBar.Set(Loc.Get("bar.elsewhere", "whose", whose, "player", ColoredName(active)), ColorOf(m_ViewId), Loc.Get("bar.watch", "player", NameOf(active)), () => ShowBoard(active));
                }
                return;
            }

            if (ViewingOwn) m_ViewBar.Set(Loc.Get("bar.own") + watchers, UIPalette.Teal, null, null);
            else m_ViewBar.Set(Loc.Get("bar.watching", "player", ColoredName(m_ViewId)), ColorOf(m_ViewId), Loc.Get("bar.back_to_stream"), () => ShowBoard(LocalId));
        }

        /// <summary>"   👁 2 watching" for your own stream (presence P5).</summary>
        string WatchersText()
        {
            if (m_Net == null || !m_Net.TryGetLocalPlayer(out var me) || me.Watchers == 0) return string.Empty;
            return $"   <color=#FF9AD5>{Loc.Get("bar.watchers", "count", me.Watchers)}</color>";
        }

        // ================================================================== rendering

        void RenderAll()
        {
            if (m_Scoring) return;
            var s = View;
            if (s == null) return;
            bool act = CanAct;
            // Community icons show live scores for the stream on screen.
            CommunityVisuals.LiveState = s;
            // The menu bar shows the on-screen streamer's platform logo (the only thing that changes per platform).
            SiteTheme.Apply(StreamerVisuals.Platform(s.StreamerOf(ViewMember)));

            // Teams: your queue and Sub Cap on your own team's board (member 0's when watching another team).
            int member = ViewMember;
            // Outside a scoring sequence the menu bar always shows the real totals (a sequence cut short leaves no running count).
            hud.EndTally();
            hud.Render(s, member);

            bool party = s.Phase == GamePhase.Party;
            bool planningPhase = s.Phase == GamePhase.Planning;
            bool blame = s.Phase == GamePhase.RaidBlame;

            partyRoot.SetActive(party || s.IsGameOver);
            planning.gameObject.SetActive(planningPhase);
            raidBlame.gameObject.SetActive(blame);

            if (party || s.IsGameOver)
            {
                SetTeamSideNames(s);
                house.Render(s);
                ApplyCardStates(s, act);
                partyControls.Render(s, Targeting, act, member);
                if (communityBeats != null) communityBeats.Render(s);
                RenderLinks(s);
                if (party) m_LastLive = s.Clone();
            }
            // Older scenes: the risky-queue badge in the menu bar shows only during a stream.
            if (!party) partyControls.HideRisk();
            if (planningPhase) planning.Render(s, PlanningCtx());
            if (blame) raidBlame.Render(s, act ? null : Loc.Get("ban.watching", "player", ViewingOwn ? Loc.Get("common.you") : NameOf(m_ViewId)));

            int trouble = party ? PartyEngine.NetTrouble(s) : 0;
            int riskLimit = PartyEngine.RiskLimit(s);
            bool anxious = party && trouble >= riskLimit - 1;
            background.SetEnergy(party ? s.Occupancy / (float)Mathf.Max(1, s.Capacity) : 0.2f);
            background.SetRisk(party ? trouble / (float)(riskLimit - 1) : 0f);
            effects.SetDanger(anxious ? 1f : 0f);
            if (anxiety != null) anxiety.Set(anxious, s.StreamerOf(member));
            if (overlay != null) overlay.Render(s);
            if (facecam != null)
            {
                // Couch play: the facecam names whose turn it is.
                if (IsCouch) facecam.Render(s, CouchName(m_Local.ActiveSeat), UIPalette.PlayerColor(m_Local.ActiveSeat), anxious);
                else facecam.Render(s, m_Net != null ? NameOf(ViewingOwn ? LocalId : m_ViewId) : null, ColorOf(ViewingOwn ? LocalId : m_ViewId), anxious, member);
            }
            if (viewerEmojis != null) viewerEmojis.Render(s, party && !m_Scoring);

            if (rolodex.IsOpen) rolodex.Refresh(s, ViewOwnerName);
            if (m_Net != null)
            {
                opponents.Render(m_Net, m_ViewId);
                UpdateViewBar();
            }
            else if (IsCouch)
            {
                RenderCouchPanel();
            }
            else if (HasLocalRival)
            {
                RenderRivalPanel(State);
            }

            UpdateMusic(s);
            var own = State;
            if (own != null)
            {
                CheckGameOver(own);
                if (act) PromptAttraction(own);
            }
        }

        void ApplyCardStates(PlayerState s, bool act)
        {
            string watchHint = act ? null : ViewingOwn ? Loc.Get("game.wait_turn_hint", "player", NameOf(m_Net.ActivePlayer)) : Loc.Get("game.watching_hint", "player", NameOf(m_ViewId));
            foreach (var card in house.Cards)
            {
                if (!card.gameObject.activeSelf) continue;
                if (card.IsEmpty)
                {
                    card.SetHighlight(Targeting ? CardHighlight.Dimmed : CardHighlight.None);
                    continue;
                }

                var g = s.Find(card.GuestId);
                if (g == null) continue;

                if (Targeting && act)
                {
                    bool picked = m_Picks.Contains(g.Id);
                    bool valid = m_AttractionChoice >= 0
                        ? PartyEngine.IsValidAttractionTarget(s, g.Id)
                        : PartyEngine.IsValidTarget(s, m_TargetActor, g.Id, m_Picks);
                    card.SetHighlight(picked ? CardHighlight.Selected : valid ? CardHighlight.Selectable : CardHighlight.Dimmed);
                    card.SetClickable(valid || picked);
                    card.HideAbility();
                    if (card.Fx != null) card.Fx.SetStatus(s, g, true, valid && !picked, picked, false);
                }
                else
                {
                    card.SetHighlight(CardHighlight.None);
                    card.SetClickable(false);
                    if (g.Info.HasAbility && s.Phase == GamePhase.Party)
                    {
                        bool used = s.UsedAbilities.Contains(g.Id);
                        // Teams: you use your own viewers' actions (on anyone in chat).
                        var blocker = act ? PartyEngine.GetAbilityBlocker(s, g.Id, s.IsTeam ? m_Member : -1) : null;
                        string reason = act ? (blocker != null ? Loc.Error(blocker) : null) : watchHint;
                        bool usable = act && blocker == null && !used;
                        card.ShowAbility(GuestVisuals.ActionName(g.Kind), usable, reason, used);
                        // The whole avatar uses the action too, not just the small button on its ring.
                        card.SetClickable(usable);
                    }
                    else
                    {
                        card.HideAbility();
                    }
                }
            }
        }

        PlanningContext PlanningCtx()
        {
            var ctx = new PlanningContext { Member = ViewMember };
            if (m_Net == null)
            {
                // Versus the AI: rival powers hit the AI while its season is on.
                ctx.RivalsAvailable = RivalsAvailableFor(LocalId);
                // Couch play: Go Live ends your turn.
                if (IsCouch) FillCouchPlanning(ref ctx);
                return ctx;
            }

            ctx.Multiplayer = true;
            ctx.SyncNights = MatchModes.UsesRounds(m_Net.Settings.Mode);
            ctx.Turns = TakingTurns;
            ctx.MyTurn = MyTurn;
            ctx.Owner = ViewOwnerName;
            ctx.RivalsAvailable = m_Net.HasRival(ViewingOwn ? LocalId : m_ViewId);
            if (TakingTurns && m_Net.ActivePlayer != DeckPartyNetSession.NoPlayer)
            {
                ctx.ActiveName = NameOf(m_Net.ActivePlayer);
                ctx.NextName = m_Net.NextTurnName();
            }
            if (m_Net.TryGetLocalPlayer(out var me)) ctx.LocalReady = me.ReadyNextNight;
            FillShopGate(ref ctx);

            var waiting = new List<string>();
            foreach (var p in m_Net.PlayersSnapshot())
            {
                if (p.ClientId == m_Net.LocalClientId || !p.Connected || p.Finished) continue;
                if (!(p.GamePhase == GamePhase.Planning && p.ReadyNextNight)) waiting.Add(p.DisplayName);
            }
            ctx.WaitingFor = string.Join(", ", waiting);
            return ctx;
        }

        /// <summary>
        /// The background follows the board on screen: your own setup choice on your board (a streamer brings theirs on
        /// "Automatic"), and the other player's streamer setup when you watch them.
        /// </summary>
        void ApplyVenue(bool force)
        {
            var s = View;
            string choice = ViewingOwn ? m_VenueChoice : AppSettings.VenueAuto;
            var venue = GameDatabase.Instance.ResolveVenue(choice, s, ViewMember);
            if (venue != null) background.Apply(venue, force);
            if (chatBubble != null) chatBubble.Apply(venue);
        }

        void UpdateMusic(PlayerState s)
        {
            AudioClip clip = AudioService.PartyMusic(background.Current);
            if (s.Phase != GamePhase.Party)
            {
                var planningClip = AudioService.PlanningMusic();
                if (planningClip != null) clip = planningClip;
            }
            AudioService.PlayMusic(clip);
        }

        // ================================================================== game over

        void CheckGameOver(PlayerState s)
        {
            // Couch play: one player's season ending doesn't end the match (the other still has their turn).
            bool over = IsCouch ? m_Local.CouchOver : s.IsGameOver || (m_Net != null && m_Net.Phase == MatchPhase.Results);
            if (!over) return;

            if (m_GameOverShown)
            {
                if (m_Net != null) ShowMultiplayerResults();
                return;
            }
            if (m_GameOverScheduled) return;
            m_GameOverScheduled = true;
            ReportGameFinished(s);
            StartCoroutine(ShowGameOverAfter(s.IsGameOver ? 2.0f : 0.4f));
        }

        bool m_GameReported;

        /// <summary>
        /// Achievements: this game reached its end screen (once per game). Online matches and couch play count as
        /// multiplayer, everything else as single player; solo and co-op Endless runs also count as Endless.
        /// </summary>
        void ReportGameFinished(PlayerState s)
        {
            if (m_GameReported || s == null) return;
            m_GameReported = true;
            // 2026-12-18: what kind of game it was decides which achievements it counts toward.
            SeasonKind kind = m_Net != null ? (m_Net.Settings.Mode == MatchMode.CoopEndless ? SeasonKind.Coop : SeasonKind.Online)
                : IsCouch ? SeasonKind.Couch
                : m_LaunchVersus ? SeasonKind.Versus
                : s.IsEndless ? SeasonKind.Endless
                : ScenarioCatalog.IsTutorial(s.ScenarioId) ? SeasonKind.Tutorial
                : SeasonKind.Solo;
            AchievementTracker.SeasonFinished(s, kind);
            // Couch play: a win (rather than a draw) is a competitive win.
            if (kind == SeasonKind.Couch && m_Local != null && m_Local.CouchOver && m_Local.CouchWinner >= 0)
                AchievementTracker.MatchWon(m_Local.Seat(m_Local.CouchWinner), false);
        }

        bool m_MatchResultReported;

        /// <summary>Achievements: an online competitive match you (or your team) won, once the results are in.</summary>
        void ReportMatchResult()
        {
            if (m_MatchResultReported || m_Net == null || m_Net.Phase != MatchPhase.Results) return;
            m_MatchResultReported = true;
            if (m_Net.Settings.Mode == MatchMode.CoopEndless || !m_Net.TryGetLocalPlayer(out var me) || me.Rank != 1) return;
            AchievementTracker.MatchWon(State, m_Net.IsTeamMode);
        }

        IEnumerator ShowGameOverAfter(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            while (m_Scoring) yield return null;
            m_GameOverShown = true;
            CancelTargeting(false);
            picker.Close();
            rolodex.Close();
            pauseMenu.Close();
            if (roundSummary != null) roundSummary.Close();

            if (IsCouch) ShowCouchGameOver();
            // Puzzle seasons go back to the map (it plays the next level's unlock).
            else if (m_Net == null) gameOver.ShowSingle(State, PlayAgain, GoHome, LocalRival, m_RivalName, IsPuzzleRun ? BackHomeCaption : null);
            else ShowMultiplayerResults();
        }

        void ShowMultiplayerResults()
        {
            if (m_Net == null || !m_Net.IsSpawned) return;
            bool matchOver = m_Net.Phase == MatchPhase.Results;
            if (matchOver) ReportMatchResult();
            // Your season can end before everyone else's; you may close the scoreboard and keep watching.
            if (!matchOver && m_ResultsDismissed) return;

            if (matchOver && m_Net.IsServer)
                gameOver.ShowMultiplayer(m_Net, State, true, () => m_Net.ServerReturnToLobby(), Loc.Get("over.back_to_lobby"), LeaveGame, Loc.Get("over.close_lobby"), null);
            else if (matchOver)
                gameOver.ShowMultiplayer(m_Net, State, true, null, null, LeaveGame, Loc.Get("over.leave"), Loc.Get("over.waiting_host"));
            else
                // Your season is over but not the match: a waiting screen (no result until everyone has finished, 2026-11-30).
                gameOver.ShowMultiplayer(m_Net, State, false, KeepWatching, Loc.Get("over.keep_watching"), LeaveGame, Loc.Get("over.leave"), Loc.Get("over.waiting_hint"));
        }

        void KeepWatching()
        {
            m_ResultsDismissed = true;
            gameOver.Hide();
        }

        void PlayAgain()
        {
            var s = State;
            SceneFlow.StartSinglePlayer(new SinglePlayerLaunch
            {
                ScenarioId = s != null ? s.ScenarioId : 0,
                Seed = NewSeed(),
                VenueChoice = m_VenueChoice,
                Streamer = s != null ? (byte)s.Streamer : AppSettings.LastStreamer,
                // The same mode again (and the same rival streamer versus the AI).
                Mode = s != null ? s.Mode : m_LaunchMode,
                VersusAi = m_LaunchVersus,
                OpponentStreamer = m_LaunchOpponent,
                // The same puzzle level (or the tutorial) again.
                PuzzleLevel = m_PuzzleLevel,
                Tutorial = m_TutorialRun,
                // Into the same save slot (its level, its Free Play set or the Endless run).
                SaveSlot = m_Local != null ? m_Local.SaveSlot : null,
            });
        }

        // ================================================================== multiplayer callbacks

        void OnPlayersChanged()
        {
            if (m_Net == null) return;
            opponents.Render(m_Net, m_ViewId);
            UpdateViewBar();
            var s = View;
            if (s != null && s.Phase == GamePhase.Planning && !m_Scoring) planning.Render(s, PlanningCtx());
            if (m_GameOverShown) ShowMultiplayerResults();
        }

        void OnMatchPhaseChanged(MatchPhase phase)
        {
            if (State != null) CheckGameOver(State);
            UpdateViewBar();
        }

        void OnHeadline(string text) => ToastView.Show(Loc.Error(text), ToastKind.Info);

        // ================================================================== player actions

        // ------------------------------------------------------------------ your confirm dialogs (2026-11-28)

        /// <summary>The confirm / choice dialog you opened for one of your own moves (0 = none), and what it was opened for.</summary>
        int m_ActionDialog;
        GamePhase m_ActionDialogPhase;
        int m_ActionDialogNight;

        /// <summary>Call right after opening a dialog for one of your moves (End an empty stream, a removal, an action...).</summary>
        void TrackActionDialog()
        {
            m_ActionDialog = ModalDialog.CurrentSerial;
            var s = State;
            m_ActionDialogPhase = s != null ? s.Phase : GamePhase.Planning;
            m_ActionDialogNight = s != null ? s.Night : 0;
        }

        /// <summary>
        /// Closes your move's dialog once it no longer applies: another board came on screen, your stream ended or the next
        /// one began (a timer, a crash), or (Take Turns) your turn passed. Confirming it then would send a move for a moment
        /// that's gone. Other dialogs (Leave Game, the couch hand-over) are never touched.
        /// </summary>
        void CloseStaleActionDialog(bool boardChanging = false)
        {
            if (m_ActionDialog == 0) return;
            if (ModalDialog.CurrentSerial != m_ActionDialog)
            {
                m_ActionDialog = 0;
                return;
            }
            var s = State;
            bool stale = boardChanging || s == null || s.Phase != m_ActionDialogPhase || s.Night != m_ActionDialogNight || !CanAct;
            if (!stale) return;
            m_ActionDialog = 0;
            ModalDialog.CloseActive();
        }

        void Submit(GameCommand command)
        {
            if (State == null || !CanAct || m_Scoring) return;
            // The guided tutorial (2026-12-07): only the move its step asks for.
            if (TutorialBlocks(command))
            {
                NudgeTutorial();
                return;
            }
            // Teams: say which member sends it (the host checks it against the sender anyway).
            command.Member = m_Member;
            m_Session.Submit(command);
        }

        void EndParty()
        {
            var s = State;
            if (s == null || s.Phase != GamePhase.Party || !CanAct) return;
            if (s.House.Count == 0)
            {
                ModalDialog.Show(Loc.Get("game.end_empty_title"), Loc.Get("game.end_empty_body"), () => Submit(GameCommand.EndParty()),
                    Loc.Get("game.end_it"), Loc.Get("game.keep_streaming"));
                TrackActionDialog();
                return;
            }
            Submit(GameCommand.EndParty());
        }

        void NextNight()
        {
            var s = State;
            if (s == null || s.Phase != GamePhase.Planning || !CanAct) return;

            // Free For All, before the shop opens: Space / the button marks you ready for the shop.
            if (ShopGated)
            {
                ToggleShopReady();
                return;
            }

            if (m_Net != null && MatchModes.UsesRounds(m_Net.Settings.Mode))
            {
                // Ready toggles (2026-12-30, user request; it was final from 2026-11-26): pressed again, it's taken back and
                // you can keep shopping. The next stream starts when everyone is ready at the same time.
                m_Net.TryGetLocalPlayer(out var me);
                if (me.ReadyNextNight) m_Net.CancelNextNightReady();
                else Submit(GameCommand.StartNextNight());
                return;
            }
            // Take Turns: this ends your turn.
            Submit(GameCommand.StartNextNight());
        }

        // ------------------------------------------------------------------ streamer power

        void UseStreamerPower()
        {
            var s = State;
            if (s == null || !CanAct) return;
            bool rivals = RivalsAvailableFor(LocalId);
            // Teams: your own streamer's active (each member plays their own since 2026-11-18).
            var blocker = PartyEngine.GetPowerBlocker(s, rivals, m_Member);
            if (blocker != null)
            {
                OnCommandRejected(blocker);
                return;
            }

            if (!s.StreamerInfoOf(m_Member).NeedsRival || m_Net == null)
            {
                Submit(GameCommand.UsePower());
                return;
            }

            // Rival powers: choose who to hit when there's more than one rival (a team counts once, and never your own).
            var options = new List<string>();
            var indexes = new List<int>();
            var players = m_Net.PlayersSnapshot();
            var teamsListed = new HashSet<int>();
            for (int i = 0; i < players.Count; i++)
            {
                var p = players[i];
                if (p.ClientId == LocalId || !p.Connected || p.Finished || m_Net.SameTeam(p.ClientId, LocalId)) continue;
                if (m_Net.IsTeamMode && !teamsListed.Add(p.Team)) continue;
                string who = m_Net.IsTeamMode ? m_Net.TeamName(p.Team) : p.DisplayName.ToString();
                options.Add(Loc.Get("power.rival_option", "player", who, "influence", p.Influence));
                indexes.Add(i);
            }
            if (options.Count <= 1)
            {
                Submit(GameCommand.UsePower(indexes.Count == 1 ? indexes[0] : -1));
                return;
            }
            m_ChoosingRival = true;
            ModalDialog.ShowChoice(Loc.Get("power.pick_rival_title", "power", StreamerVisuals.PowerName(s.StreamerOf(m_Member))), Loc.Get("power.pick_rival_body"), options,
                pick =>
                {
                    m_ChoosingRival = false;
                    Submit(GameCommand.UsePower(indexes[Mathf.Clamp(pick, 0, indexes.Count - 1)]));
                },
                () => m_ChoosingRival = false);
            TrackActionDialog();
        }

        // ------------------------------------------------------------------ shop: Remove a Viewer

        /// <summary>Remove a Viewer: pick one of your viewer cards, confirm, and it leaves your Audience for good (it costs Influence).</summary>
        void OpenRemovePicker()
        {
            var s = State;
            if (s == null || !CanAct || s.Phase != GamePhase.Planning) return;
            if (ShopGated)
            {
                OnCommandRejected("mp.shop_closed");
                return;
            }
            // The tutorial's guided part (2026-12-09): only its Remove a Viewer step opens the picker.
            if (TutorialBlocksRemovePicker())
            {
                NudgeTutorial();
                return;
            }
            var blocker = PartyEngine.GetRemoveBlocker(s, m_Member);
            if (blocker != null)
            {
                OnCommandRejected(blocker);
                return;
            }
            // Teams: only your own Audience.
            var ids = new List<int>();
            foreach (var g in s.Rolodex)
                if (!g.Temporary && s.Owns(g, m_Member)) ids.Add(g.Id);
            string price = GameIcons.Amount(ResourceIcon.Influence, PartyEngine.RemovalCost(s, m_Member));
            picker.Open(Loc.Get("pick.remove_title", "cost", price), Loc.Get("pick.remove_hint", "min", GameRules.MinAudience), s, ids, pick =>
            {
                var chosen = State?.Find(pick);
                if (chosen == null) return;
                ModalDialog.Show(Loc.Get("pick.remove_confirm_title"),
                    Loc.Get("pick.remove_confirm_body", "viewer", GuestVisuals.NameTag(chosen.Identity), "cost", price),
                    () => Submit(GameCommand.RemoveGuest(pick)), Loc.Get("pick.remove_confirm"), Loc.Get("common.cancel"));
                TrackActionDialog();
            }, lockedNote: g => PartyEngine.IsUnremovable(g) ? Loc.Get("card.cant_remove") : TutorialRemovalNote(g));
        }

        // ------------------------------------------------------------------ actions: option -> targets -> submit

        void BeginAbility(int actorId)
        {
            var s = State;
            // Nothing new starts while a move or the scoring plays out (the board on screen isn't the real one yet).
            if (s == null || !CanAct || m_Scoring) return;
            if (Targeting) CancelTargeting(false);

            var blocker = PartyEngine.GetAbilityBlocker(s, actorId);
            if (blocker != null)
            {
                OnCommandRejected(blocker);
                RenderAll();
                return;
            }

            var guest = s.Find(actorId);
            var info = guest.Info;
            var options = GuestVisuals.Options(guest.Kind);
            if (options == null)
            {
                ContinueAbility(actorId, 0);
                return;
            }

            m_ChoosingActor = actorId;
            ModalDialog.ShowChoice($"{GuestVisuals.DisplayName(guest.Kind)}: {GuestVisuals.ActionName(guest.Kind)}", OptionHelp(s, info.Ability), options,
                option =>
                {
                    m_ChoosingActor = -1;
                    ContinueAbility(actorId, option);
                },
                () => m_ChoosingActor = -1, OptionsEnabled(s, info.Ability, options.Length));
            TrackActionDialog();
        }

        static string OptionHelp(PlayerState s, AbilityKind kind)
        {
            switch (kind)
            {
                case AbilityKind.Mood:
                    return Loc.Get("help.mood");
                case AbilityKind.Invest:
                    return Loc.Get("help.invest", ("cash", GameRules.StonksInvestCash), ("influence", GameRules.StonksInvestInfluence), ("mult", GameRules.StonksMultiplier),
                        ("have_cash", s.Cash), ("have_influence", s.Influence));
                case AbilityKind.Reroll:
                {
                    var last = PartyEngine.CanReroll(s) ? s.Find(s.LastRandomArrival) : null;
                    var reroll = last != null ? Loc.Get("help.reroll", "viewer", GuestVisuals.NameTag(last.Kind)) : Loc.Get("help.reroll_none");
                    return reroll + "\n" + Loc.Get("help.peek");
                }
                case AbilityKind.Drake:
                    return Loc.Get("help.drake");
                case AbilityKind.Convert:
                    return Loc.Get("help.convert");
                default:
                    return string.Empty;
            }
        }

        static bool[] OptionsEnabled(PlayerState s, AbilityKind kind, int count)
        {
            var enabled = new bool[count];
            for (int i = 0; i < count; i++) enabled[i] = true;
            if (kind == AbilityKind.Invest && count >= 2)
            {
                enabled[0] = s.Cash >= GameRules.StonksInvestCash;
                enabled[1] = s.Influence >= GameRules.StonksInvestInfluence;
            }
            else if (kind == AbilityKind.Reroll && count >= 2)
            {
                enabled[0] = PartyEngine.CanReroll(s);
                enabled[1] = s.Pool.Count > 0;
            }
            return enabled;
        }

        void ContinueAbility(int actorId, int option)
        {
            var s = State;
            if (s == null || !CanAct) return;
            var blocker = PartyEngine.GetAbilityBlocker(s, actorId);
            if (blocker != null)
            {
                OnCommandRejected(blocker);
                return;
            }

            var guest = s.Find(actorId);
            var info = guest.Info;
            string title = $"{GuestVisuals.DisplayName(guest.Kind)}: {GuestVisuals.ActionName(guest.Kind)}";

            switch (info.Target)
            {
                case TargetMode.None:
                    // Early Retirement can cost the card for good (and a click on the avatar uses it): ask first.
                    if (info.Ability == AbilityKind.EarlyRetirement)
                    {
                        ConfirmEarlyRetirement(s, guest, title, () => Submit(GameCommand.UseAbility(actorId, option: option)));
                        break;
                    }
                    // Burn It (Burner Account, 2026-12-05) loses the card for good: ask first too.
                    if (info.Ability == AbilityKind.BurnAccount)
                    {
                        // It scores a fixed amount of Influence on the way out (2026-12-09; it used to bank its price).
                        string burnBody = Loc.Get("confirm.burn_account_body", ("viewer", GuestVisuals.NameTag(guest.Kind)),
                            ("influence", GuestVisuals.InfluenceText(GameRules.BurnerAccountInfluence)));
                        ModalDialog.Show(title, burnBody, () => Submit(GameCommand.UseAbility(actorId, option: option)), Loc.Get("confirm.burn_account"), Loc.Get("common.cancel"));
                        TrackActionDialog();
                        break;
                    }
                    Submit(GameCommand.UseAbility(actorId, option: option));
                    break;

                case TargetMode.WaitingGuest:
                    m_PickingActor = actorId;
                    // From the actor's own queue (teams: each member's queue holds their own Audience).
                    var queue = new List<int>();
                    var fetcher = s.Find(actorId);
                    foreach (var waiting in s.Pool)
                        if (fetcher == null || s.Owns(s.Find(waiting), fetcher.Owner)) queue.Add(waiting);
                    picker.Open(title, Loc.Get("pick.fetch"), s, queue,
                        pick =>
                        {
                            m_PickingActor = -1;
                            Submit(GameCommand.UseAbility(actorId, pick, option: option));
                        }, () => m_PickingActor = -1);
                    break;

                case TargetMode.Inspect:
                    BeginInspect(actorId, title);
                    break;

                default:
                    m_TargetActor = actorId;
                    m_Option = option;
                    m_Picks.Clear();
                    UpdateTargetingBanner();
                    RenderAll();
                    break;
            }
        }

        /// <summary>
        /// A Boomer's Early Retirement: what the chat would bank now and the chance the Boomer retires for good, with Retire /
        /// Cancel. The numbers leave out random rolls (Core Fanbase scoring twice).
        /// </summary>
        void ConfirmEarlyRetirement(PlayerState s, GuestInstance boomer, string title, System.Action submit)
        {
            PartyEngine.ProjectEarlyRetirement(s, out int cash, out int influence);
            string values = GuestVisuals.CashText(cash) + "  " + GuestVisuals.InfluenceText(influence);
            // Since 2026-11-19 every copy of the card in chat retires with it, each taking its seat; since 2026-12-08 it always
            // retires, and with the Boomers' point (2 different Boomers in chat) the seats stay.
            int copies = PartyEngine.EarlyRetirementGroup(s, boomer).Count;
            bool kept = PartyEngine.EarlyRetirementKeepsSeat(s);
            string key = (copies > 1 ? "confirm.early_retirement_body_many" : "confirm.early_retirement_body") + (kept ? "_kept" : "");
            string body = Loc.Get(key, ("values", values), ("viewer", GuestVisuals.NameTag(boomer.Kind)), ("count", copies));
            ModalDialog.Show(title, body, submit, Loc.Get("confirm.early_retirement"), Loc.Get("common.cancel"));
            TrackActionDialog();
        }

        /// <summary>Grumpy Cat: deny one of the next viewers, then choose who comes next.</summary>
        void BeginInspect(int actorId, string title)
        {
            var s = State;
            var looked = s.Pool.GetRange(0, Mathf.Min(GameRules.GrumpyInspectCount, s.Pool.Count));
            m_PickingActor = actorId;
            picker.Open(title, Loc.Get("pick.inspect_reject"), s, looked, rejected =>
            {
                var rest = new List<int>(looked);
                rest.Remove(rejected);
                if (rest.Count <= 1)
                {
                    m_PickingActor = -1;
                    Submit(GameCommand.UseAbility(actorId, rejected, rest.Count == 1 ? rest[0] : -1));
                    return;
                }
                picker.Open(title, Loc.Get("pick.inspect_next"), State, rest,
                    first =>
                    {
                        m_PickingActor = -1;
                        Submit(GameCommand.UseAbility(actorId, rejected, first));
                    }, () => m_PickingActor = -1, keepOrder: true);
            }, () => m_PickingActor = -1, keepOrder: true);
        }

        void UpdateTargetingBanner()
        {
            var s = State;
            if (m_AttractionChoice >= 0)
            {
                var chosen = s?.Find(m_AttractionChoice);
                string who = chosen != null ? GuestVisuals.NameTag(chosen.Kind) : Loc.Get("common.someone");
                targetingBanner.Show(Loc.Get("target.attraction", "viewer", who));
                targetingBanner.SetConfirm(false);
                return;
            }

            var actor = s?.Find(m_TargetActor);
            if (actor == null) return;
            GuestInfo.TargetCount(actor.Info.Ability, out int min, out int max);
            targetingBanner.Show(TargetPrompt(s, actor));
            targetingBanner.SetConfirm(max > min, m_Picks.Count >= min, Loc.Get("target.confirm_count", "count", m_Picks.Count, "max", max));
        }

        string TargetPrompt(PlayerState s, GuestInstance actor)
        {
            var info = actor.Info;
            string who = GuestVisuals.NameTag(actor.Kind);
            string first = m_Picks.Count > 0 && s.Find(m_Picks[0]) != null ? GuestVisuals.NameTag(s.Find(m_Picks[0]).Kind) : string.Empty;
            switch (info.Ability)
            {
                case AbilityKind.Boot: return Loc.Get("target.boot", "actor", who, "self", GuestVisuals.DisplayName(actor.Kind));
                case AbilityKind.Troll: return Loc.Get("target.troll", "actor", who);
                case AbilityKind.PlayOff: return Loc.Get("target.playoff", "actor", who);
                case AbilityKind.Refund: return Loc.Get("target.refund", "actor", who);
                case AbilityKind.Mog: return Loc.Get("target.mog", "actor", who);
                case AbilityKind.Arson: return Loc.Get("target.arson", "actor", who);
                case AbilityKind.Strike: return Loc.Get("target.strike", "actor", who);
                case AbilityKind.Rickroll: return Loc.Get("target.rickroll", "actor", who);
                case AbilityKind.CopyPaste:
                    // For good while Copy Pasta has its point (a Trophy viewer is only ever copied for this stream).
                    return Communities.CopiesForGood(PartyEngine.CommunityScore(s, Community.CopyPasta)) && !actor.Temporary
                        ? Loc.Get("target.copy_paste_good", "actor", who)
                        : Loc.Get("target.copy_paste", "actor", who);
                case AbilityKind.Convert: return Loc.Get("target.convert", "actor", who, "option", GuestVisuals.OptionLabel(actor.Kind, m_Option));
                case AbilityKind.Immunity: return Loc.Get("target.immunity", "actor", who);
                case AbilityKind.SwapOrder:
                    return m_Picks.Count == 0 ? Loc.Get("target.swap_first", "actor", who) : Loc.Get("target.swap_second", "actor", who, "first", first);
                case AbilityKind.Pirouette:
                    return m_Picks.Count == 0 ? Loc.Get("target.pirouette_first", "actor", who) : Loc.Get("target.pirouette_second", "actor", who, "first", first);
                case AbilityKind.Drake:
                    return m_Picks.Count == 0 ? Loc.Get("target.drake_first", "actor", who) : Loc.Get(m_Option == 0 ? "target.drake_second_cash" : "target.drake_second_influence", "actor", who);
                case AbilityKind.Bombard:
                    return Loc.Get("target.bombard", "actor", who);
                case AbilityKind.Photograph: return Loc.Get("target.photograph", "actor", who);
                case AbilityKind.Style: return Loc.Get("target.style", "actor", who, "cap", GameRules.PermanentInfluenceCap);
                case AbilityKind.BootPair:
                    return m_Picks.Count == 0 ? Loc.Get("target.bot_pair_first", "actor", who) : Loc.Get("target.bot_pair_second", "actor", who, "first", first);
                default: return Loc.Get("target.default", "actor", who);
            }
        }

        void OnHouseCardClicked(GuestCardView card)
        {
            var s = State;
            if (!CanAct || s == null || card.IsEmpty || m_Scoring) return;
            int id = card.GuestId;

            // Not targeting: clicking a viewer whose action is ready uses it (same as its action button).
            if (!Targeting)
            {
                var clicked = s.Find(id);
                if (clicked != null && clicked.Info.HasAbility && s.Phase == GamePhase.Party && !s.UsedAbilities.Contains(id)
                    && PartyEngine.GetAbilityBlocker(s, id) == null)
                    BeginAbility(id);
                return;
            }

            if (m_AttractionChoice >= 0)
            {
                if (!PartyEngine.IsValidAttractionTarget(s, id)) return;
                int chosen = m_AttractionChoice;
                CancelTargeting(false);
                m_AttractionSubmitted = true;
                Submit(GameCommand.ResolveAttraction(id, chosen));
                return;
            }

            var actor = s.Find(m_TargetActor);
            if (actor == null)
            {
                CancelTargeting(true);
                return;
            }

            if (m_Picks.Remove(id))
            {
                UpdateTargetingBanner();
                RenderAll();
                return;
            }
            if (!PartyEngine.IsValidTarget(s, m_TargetActor, id, m_Picks)) return;

            m_Picks.Add(id);
            Fx.Play(FxCue.CardHover, card.AnimRoot, 2f);
            GuestInfo.TargetCount(actor.Info.Ability, out _, out int max);
            if (m_Picks.Count >= max)
            {
                ConfirmTargets();
                return;
            }
            UpdateTargetingBanner();
            RenderAll();
        }

        void ConfirmTargets()
        {
            var s = State;
            if (s == null || m_TargetActor < 0 || !CanAct) return;
            var actor = s.Find(m_TargetActor);
            if (actor == null) return;
            GuestInfo.TargetCount(actor.Info.Ability, out int min, out _);
            if (m_Picks.Count < min) return;

            var command = GameCommand.UseAbility(m_TargetActor,
                m_Picks.Count > 0 ? m_Picks[0] : -1,
                m_Picks.Count > 1 ? m_Picks[1] : -1,
                m_Picks.Count > 2 ? m_Picks[2] : -1,
                m_Option);
            var copied = m_Picks.Count > 0 ? s.Find(m_Picks[0]) : null;
            CancelTargeting(false);

            // Copy Paste for good (Copy Pasta has its point) changes the card from now on: ask first.
            if (actor.Info.Ability == AbilityKind.CopyPaste && PartyEngine.CopiesForGood(s, actor, copied))
            {
                string title = $"{GuestVisuals.DisplayName(actor.Kind)}: {GuestVisuals.ActionName(actor.Kind)}";
                string body = Loc.Get("confirm.copy_paste_body", ("viewer", GuestVisuals.NameTag(actor.Kind)), ("into", GuestVisuals.NameTag(copied.Kind)));
                ModalDialog.Show(title, body, () => Submit(command), Loc.Get("confirm.copy_paste"), Loc.Get("common.cancel"));
                TrackActionDialog();
                return;
            }
            Submit(command);
        }

        void CancelTargeting(bool render)
        {
            if (!Targeting) return;
            m_TargetActor = -1;
            m_Option = 0;
            m_Picks.Clear();
            m_AttractionChoice = -1;
            targetingBanner.Hide();
            if (render) RenderAll();
        }

        // ------------------------------------------------------------------ Distracted Boyfriend

        void PromptAttraction(PlayerState s)
        {
            if (!s.AttractionPending || m_AttractionSubmitted || Targeting || picker.IsOpen || ModalDialog.IsOpen || m_GameOverShown) return;
            var boyfriend = s.Find(s.AttractionActor);
            string title = Loc.Get("pick.attraction_title", "viewer", boyfriend != null ? GuestVisuals.DisplayName(boyfriend.Kind) : GuestVisuals.DisplayName(GuestType.DistractedBoyfriend));
            m_PickingActor = s.AttractionActor;
            picker.Open(title, Loc.Get("pick.attraction"), s, s.AttractionCandidates,
                pick =>
                {
                    m_PickingActor = -1;
                    m_AttractionChoice = pick;
                    UpdateTargetingBanner();
                    RenderAll();
                },
                () =>
                {
                    m_PickingActor = -1;
                    m_AttractionSubmitted = true;
                    Submit(GameCommand.ResolveAttraction(-1, -1));
                },
                Loc.Get("pick.skip"), true);
        }

        // ------------------------------------------------------------------ misc

        void ToggleRolodex()
        {
            var s = View;
            if (s != null) rolodex.Toggle(s, ViewOwnerName);
        }

        void OpenPause()
        {
            if (gameOver.IsOpen) return;
            pauseMenu.Open(m_VenueChoice, m_Net != null, m_Local != null && m_Local.Persists);
        }

        void ChangeVenue(string choice)
        {
            m_VenueChoice = choice;
            AppSettings.VenueId = choice;
            if (m_Session is LocalGameSession local) local.VenueChoice = choice;
            ApplyVenue(true);
            if (View != null) UpdateMusic(View);
        }

        void QuitGame()
        {
            if (m_Net != null)
            {
                bool host = m_Net.IsServer;
                ModalDialog.Show(Loc.Get("game.leave_title"), Loc.Get(host ? "game.leave_host" : "game.leave_client"), LeaveGame, Loc.Get("over.leave"), Loc.Get("lobby.stay"));
                return;
            }
            pauseMenu.Close();
            GoHome();
        }

        void LeaveGame()
        {
            if (NetworkService.HasInstance) NetworkService.Instance.Leave();
            SceneFlow.GoToMainMenu(null, openMultiplayer: true);
        }

        // ================================================================== input

        void Update()
        {
            ClearButtonSelection();
            UpdatePresence();
            UpdateTurnTimer();
            CloseStaleActionDialog();
            UpdateShopGate();
            UpdateRecap();
            UpdateTutorial();
            UpdatePuzzleTips();
            if (State == null || InputHelper.IsTyping) return;

            // The hidden auction (special event): its pop-up takes the keyboard and the pad while it's up.
            UpdateAuction();
            if (AuctionViewOpen)
            {
                PadNavigator.Paused = false;
                return;
            }

            if (m_Scoring)
            {
                CheckStagingAlive();
                PadNavigator.Paused = true;
                if (InputHelper.Pressed(HotKey.Space) || InputHelper.Pressed(HotKey.Enter) || InputHelper.Pressed(HotKey.Escape) || PointerClicked() || PadSkipPressed()) SkipScoring();
                return;
            }

            // The stream / shop summary: Space, Enter or Esc (or the pad's Confirm / Back) closes it (nothing else reacts meanwhile).
            if (RecapOpen)
            {
                PadNavigator.Paused = true;
                if (InputHelper.Pressed(HotKey.Space) || InputHelper.Pressed(HotKey.Enter) || InputHelper.Pressed(HotKey.Escape) || PadSkipPressed()) recap.Close();
                return;
            }

            UpdateCouch();
            if (UpdatePad()) return;
            // A puzzle tip takes the keys while it's up (Enter / Space / Esc = Got it).
            if (PuzzleTipInput()) return;
            // The tutorial's Next takes Enter / Space first (Space would otherwise add a viewer).
            if (TutorialInput()) return;

            if (InputHelper.Pressed(HotKey.Escape))
            {
                HandleEscape();
                return;
            }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            // Testing aid: F9 grants Cash and Influence in single player (never in release builds or multiplayer).
            if (InputHelper.Pressed(HotKey.F9) && m_Session is LocalGameSession debugSession)
            {
                debugSession.DebugGrant(50, 10);
                ToastView.Show($"Debug: +50 {GameIcons.Tag(ResourceIcon.Cash)}, +10 {GameIcons.Tag(ResourceIcon.Influence)}", ToastKind.Info);
                return;
            }
#endif

            if (ModalDialog.IsOpen || pauseMenu.IsOpen || gameOver.IsOpen || picker.IsOpen || (roundSummary != null && roundSummary.IsOpen)) return;

            // A opens and closes the Audience (2026-11-29; it was R).
            if (InputHelper.Pressed(HotKey.A))
            {
                ToggleRolodex();
                return;
            }
            if (!CanAct) return;
            var s = State;

            if (InputHelper.Pressed(HotKey.Space) || InputHelper.Pressed(HotKey.Enter))
            {
                if (s.Phase == GamePhase.Party && Targeting)
                {
                    ConfirmTargets();
                }
                else if (s.Phase == GamePhase.Party)
                {
                    if (s.PeekedId >= 0)
                    {
                        var peeked = s.Find(s.PeekedId);
                        if (!s.SideFull(peeked != null ? peeked.Owner : 0)) Submit(GameCommand.AdmitPeeked());
                    }
                    else if (PartyEngine.GetDoorBlocker(s, m_Member) == null)
                    {
                        // The button flashes its pressed look (UI Skin > Add Viewer pressed) as if clicked.
                        ButtonPressState.Flash(partyControls.doorButton);
                        Submit(GameCommand.OpenDoor());
                    }
                }
                else if (s.Phase == GamePhase.Planning)
                {
                    if (planning.nextNightButton != null && planning.nextNightButton.IsInteractable()) ButtonPressState.Flash(planning.nextNightButton);
                    NextNight();
                }
            }
            else if (InputHelper.Pressed(HotKey.E))
            {
                if (s.Phase == GamePhase.Party && !Targeting && PartyEngine.GetEndPartyBlocker(s) == null)
                {
                    ButtonPressState.Flash(partyControls.endButton);
                    EndParty();
                }
            }
        }

        static bool PointerClicked()
        {
#if ENABLE_INPUT_SYSTEM
            var mouse = UnityEngine.InputSystem.Mouse.current;
            return mouse != null && mouse.leftButton.wasPressedThisFrame;
#else
            return Input.GetMouseButtonDown(0);
#endif
        }

        void HandleEscape()
        {
            if (ModalDialog.IsOpen) ModalDialog.CloseActive();
            else if (picker.IsOpen) picker.Cancel();
            else if (rolodex.IsOpen) rolodex.Close();
            else if (roundSummary != null && roundSummary.IsOpen) roundSummary.Close();
            else if (Targeting) CancelTargeting(true);
            else if (pauseMenu.IsOpen) pauseMenu.Close();
            else if (!gameOver.IsOpen) OpenPause();
        }

        /// <summary>Clicked buttons must not keep keyboard focus, or Space/Enter would "click" them again.</summary>
        static void ClearButtonSelection()
        {
            var system = EventSystem.current;
            if (system == null) return;
            var selected = system.currentSelectedGameObject;
            if (selected != null && selected.GetComponent<TMP_InputField>() == null) system.SetSelectedGameObject(null);
        }
    }
}
