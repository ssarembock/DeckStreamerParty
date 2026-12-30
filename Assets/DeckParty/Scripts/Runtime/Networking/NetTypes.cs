using System;
using DeckParty.Core;
using Unity.Collections;
using Unity.Netcode;

namespace DeckParty.Networking
{
    public enum MatchPhase : byte
    {
        Lobby = 0,
        InGame = 1,
        Results = 2,
        /// <summary>
        /// Everyone is ready and the host pressed Start: each player picks their streamer (the fighting-game select screen),
        /// last thing before the match (2026-11-16). The match starts once everyone has locked in, or the pick timer runs out.
        /// </summary>
        PickingStreamers = 3,
    }

    public enum MatchMode : byte
    {
        /// <summary>
        /// Free For All: everyone streams at the same time (nobody can watch anyone else), then the shop opens for everyone at
        /// once after a 3-2-1 countdown, first come first served. The next night starts when all players are ready. The only
        /// mode with more than two players.
        /// </summary>
        SyncNights = 0,
        /// <summary>Removed on 2026-11-17 (only Take Turns and Free For All remain). Kept so the value never gets reused; a lobby set to it plays Take Turns.</summary>
        Race = 1,
        /// <summary>Each night players throw their parties one after another while everyone else watches.</summary>
        Turns = 2,
        /// <summary>
        /// 2v2 (2026-11-16): two teams of two. Each team shares one season (Cash, Influence, the stream and the shop) but
        /// each player keeps their own Audience and Sub Cap; a team's two sides of the stream score as one. Both teams stream
        /// at once, then the shop opens for everyone (the Free For All rounds). Exactly four players.
        /// </summary>
        TwoVsTwo = 3,
        /// <summary>
        /// Co-op Endless (2026-11-16): two players are one team in an Endless run (Trophies buy more streams and shop
        /// viewers): see how many streams you last together. Exactly two players.
        /// </summary>
        CoopEndless = 4,
    }

    /// <summary>Free For All: where the round is. Every stream runs at once, then the shared shop opens for everyone together.</summary>
    public enum RoundStage : byte
    {
        /// <summary>Players are streaming (or have finished and are waiting for the others).</summary>
        Streaming = 0,
        /// <summary>Everyone is ready: the 3-2-1 before the shop opens.</summary>
        Countdown = 1,
        /// <summary>The shop is open for everyone (first come, first served).</summary>
        Shopping = 2,
    }

    /// <summary>Lobby order and names of the match modes.</summary>
    public static class MatchModes
    {
        /// <summary>Take Turns needs exactly two players; with more, Free For All is the only mode (four: 2v2 too).</summary>
        public const int MaxPlayersForAnyMode = 2;

        /// <summary>Seconds every player has to pick a streamer once the host starts (then Random is picked for them).</summary>
        public const float StreamerPickSeconds = 30f;

        /// <summary>Seconds of the Free For All countdown before the shop opens.</summary>
        public const float ShopCountdownSeconds = 3f;

        public static readonly MatchMode[] Order = { MatchMode.Turns, MatchMode.SyncNights, MatchMode.TwoVsTwo, MatchMode.CoopEndless };

        /// <summary>
        /// Online Competitive's modes (the lobby offers only these), in the selector's order: Free For All first, the default
        /// since 2026-11-30 (<see cref="OnlineCategory.DefaultMode"/>), then Take Turns and 2v2.
        /// </summary>
        public static readonly MatchMode[] Competitive = { MatchMode.SyncNights, MatchMode.Turns, MatchMode.TwoVsTwo };

        /// <summary>Online Co-Op Endless's modes: just the co-op run.</summary>
        public static readonly MatchMode[] Coop = { MatchMode.CoopEndless };

        /// <summary>The modes a lobby of this kind offers.</summary>
        public static MatchMode[] ForCategory(int category) => category == OnlineCategory.Coop ? Coop : Competitive;

        /// <summary>Race was removed: anything still set to it plays Take Turns.</summary>
        public static MatchMode Valid(MatchMode mode) => mode == MatchMode.Race || !Enum.IsDefined(typeof(MatchMode), mode) ? MatchMode.Turns : mode;

        /// <summary>Players a 2v2 match needs.</summary>
        public const int TwoVsTwoPlayers = 4;
        /// <summary>Players a co-op run needs.</summary>
        public const int CoopPlayers = 2;

        /// <summary>Team modes: players share a season in teams of two (2v2, co-op).</summary>
        public static bool IsTeam(MatchMode mode) => mode == MatchMode.TwoVsTwo || mode == MatchMode.CoopEndless;

        /// <summary>
        /// Modes played in Free For All rounds: every stream at once, then the shop opens for everyone together, then the next
        /// stream once everyone is ready. Free For All itself and the team modes (each team streams at once).
        /// </summary>
        public static bool UsesRounds(MatchMode mode) => mode == MatchMode.SyncNights || IsTeam(mode);

        /// <summary>
        /// Whether a mode can be played (or picked in the lobby) with this many players: 2v2 with up to four (it starts with
        /// exactly four), co-op with up to two, Take Turns with two, Free For All with any number.
        /// </summary>
        public static bool Allowed(MatchMode mode, int players)
        {
            switch (mode)
            {
                case MatchMode.TwoVsTwo: return players <= TwoVsTwoPlayers;
                case MatchMode.CoopEndless: return players <= CoopPlayers;
                case MatchMode.SyncNights: return true;
                default: return players <= MaxPlayersForAnyMode;
            }
        }

        /// <summary>Players a mode needs to start (0 = any number from two).</summary>
        public static int RequiredPlayers(MatchMode mode) =>
            mode == MatchMode.TwoVsTwo ? TwoVsTwoPlayers : mode == MatchMode.CoopEndless ? CoopPlayers : 0;

        /// <summary>A mode's full name ("Take Turns", "Free For All", "2v2", "Co-op Endless").</summary>
        public static string Name(MatchMode mode)
        {
            switch (mode)
            {
                case MatchMode.Turns: return Loc.Get("mode.turns");
                case MatchMode.TwoVsTwo: return Loc.Get("mode.two_vs_two");
                case MatchMode.CoopEndless: return Loc.Get("mode.coop_endless");
                default: return Loc.Get("mode.sync");
            }
        }

        public static string[] Labels => new[]
        {
            Loc.Get("mode.turns"), Loc.Get("mode.sync"), Loc.Get("mode.two_vs_two"), Loc.Get("mode.coop_endless"),
        };

        public static int IndexOf(MatchMode mode)
        {
            int index = Array.IndexOf(Order, mode);
            return index >= 0 ? index : 0;
        }

        public static MatchMode At(int index) => Order[Math.Max(0, Math.Min(Order.Length - 1, index))];

        public static string ShortName(MatchMode mode)
        {
            switch (mode)
            {
                case MatchMode.Turns: return Loc.Get("mode.turns_short");
                case MatchMode.TwoVsTwo: return Loc.Get("mode.two_vs_two_short");
                case MatchMode.CoopEndless: return Loc.Get("mode.coop_short");
                default: return Loc.Get("mode.sync_short");
            }
        }

        /// <summary>
        /// The competitive modes, where players play against each other (Take Turns, Free For All, 2v2): the special events
        /// (the hidden auction) happen in these only, never in co-op.
        /// </summary>
        public static bool IsCompetitive(MatchMode mode) => Array.IndexOf(Competitive, Valid(mode)) >= 0;
    }

    /// <summary>Where the hidden auction is (special event, 2026-11-26).</summary>
    public enum AuctionStage : byte
    {
        None = 0,
        /// <summary>Everyone is bidding (shop orders wait until it's over).</summary>
        Bidding = 1,
        /// <summary>Resolved: the winner, the winning bid and everyone's bids are public for a few seconds.</summary>
        Result = 2,
    }

    /// <summary>
    /// The hidden auction as everyone sees it (host-written). While bidding only who has bid is known, never how much; the
    /// bids are revealed with the result. Bids are stored by the bidder's place in the player list (up to
    /// <see cref="MaxBidders"/>; teammates share their team's one bid).
    /// </summary>
    public struct AuctionNet : INetworkSerializable, IEquatable<AuctionNet>
    {
        public const int MaxBidders = 6;

        public AuctionStage Stage;
        public AuctionReward Reward;
        /// <summary>Server time when bidding closes (Bidding) or the result goes away (Result).</summary>
        public double Deadline;
        /// <summary>One bit per player (by player-list index) whose season has bid.</summary>
        public ulong BidMask;
        /// <summary>The winner (a client id; <see cref="DeckPartyNetSession.NoPlayer"/> when nobody bid).</summary>
        public ulong Winner;
        public int WinningBid;
        public int Bid0, Bid1, Bid2, Bid3, Bid4, Bid5;

        public bool HasBid(int playerIndex) => playerIndex >= 0 && playerIndex < 64 && (BidMask & (1UL << playerIndex)) != 0;

        /// <summary>The bid of the player at this index (Result only; -1 = no bid from their season).</summary>
        public int BidAt(int index)
        {
            switch (index)
            {
                case 0: return Bid0;
                case 1: return Bid1;
                case 2: return Bid2;
                case 3: return Bid3;
                case 4: return Bid4;
                case 5: return Bid5;
                default: return -1;
            }
        }

        public void SetBid(int index, int bid)
        {
            switch (index)
            {
                case 0: Bid0 = bid; break;
                case 1: Bid1 = bid; break;
                case 2: Bid2 = bid; break;
                case 3: Bid3 = bid; break;
                case 4: Bid4 = bid; break;
                case 5: Bid5 = bid; break;
            }
        }

        public static AuctionNet Empty => new AuctionNet { Winner = ulong.MaxValue, Bid0 = -1, Bid1 = -1, Bid2 = -1, Bid3 = -1, Bid4 = -1, Bid5 = -1 };

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Stage);
            serializer.SerializeValue(ref Reward);
            serializer.SerializeValue(ref Deadline);
            serializer.SerializeValue(ref BidMask);
            serializer.SerializeValue(ref Winner);
            serializer.SerializeValue(ref WinningBid);
            serializer.SerializeValue(ref Bid0);
            serializer.SerializeValue(ref Bid1);
            serializer.SerializeValue(ref Bid2);
            serializer.SerializeValue(ref Bid3);
            serializer.SerializeValue(ref Bid4);
            serializer.SerializeValue(ref Bid5);
        }

        public bool Equals(AuctionNet o) =>
            Stage == o.Stage && Reward == o.Reward && Deadline.Equals(o.Deadline) && BidMask == o.BidMask && Winner == o.Winner &&
            WinningBid == o.WinningBid && Bid0 == o.Bid0 && Bid1 == o.Bid1 && Bid2 == o.Bid2 && Bid3 == o.Bid3 && Bid4 == o.Bid4 && Bid5 == o.Bid5;

        public override bool Equals(object obj) => obj is AuctionNet other && Equals(other);
        public override int GetHashCode() => ((int)Stage * 397) ^ ((int)Reward * 31) ^ BidMask.GetHashCode() ^ Winner.GetHashCode() ^ WinningBid;
    }

    /// <summary>Lobby choices for the Take Turns timer: Off, Hard (30 s), Medium (60 s), Easy (120 s) and Custom.</summary>
    public static class TurnTimers
    {
        public static readonly int[] Presets = { 0, 30, 60, 120 };
        public const int CustomIndex = 4;
        public const int MinCustom = 10;
        public const int MaxCustom = 600;
        /// <summary>The countdown turns red and ticks for the last few seconds.</summary>
        public const int WarningSeconds = 10;

        public static string[] Labels => new[]
        {
            Loc.Get("timer.off"), Loc.Get("timer.hard", "seconds", 30), Loc.Get("timer.medium", "seconds", 60),
            Loc.Get("timer.easy", "seconds", 120), Loc.Get("timer.custom"),
        };

        public static int IndexOf(int seconds)
        {
            int index = Array.IndexOf(Presets, seconds);
            return index >= 0 ? index : CustomIndex;
        }

        public static string Describe(int seconds) => seconds <= 0 ? Loc.Get("timer.off") : Loc.Get("timer.seconds", "seconds", seconds);
    }

    /// <summary>Which countdown is running in a match: none, the stream timer or the shop timer.</summary>
    public enum MatchTimer : byte
    {
        None = 0,
        Stream = 1,
        Shop = 2,
    }

    /// <summary>Lobby choices for the shop timer (the stream timer uses <see cref="TurnTimers"/>): Off, 30, 60, 90 or 120 seconds.</summary>
    public static class ShopTimers
    {
        public static readonly int[] Presets = { 0, 30, 60, 90, 120 };

        public static string[] Labels
        {
            get
            {
                var labels = new string[Presets.Length];
                for (int i = 0; i < Presets.Length; i++)
                    labels[i] = Presets[i] <= 0 ? Loc.Get("timer.off") : Loc.Get("timer.seconds_short", "seconds", Presets[i]);
                return labels;
            }
        }

        public static int IndexOf(int seconds)
        {
            int index = Array.IndexOf(Presets, seconds);
            return index >= 0 ? index : 0;
        }

        public static string Describe(int seconds) => seconds <= 0 ? Loc.Get("timer.off") : Loc.Get("timer.shop_seconds", "seconds", seconds);
    }

    public struct MatchSettings : INetworkSerializable, IEquatable<MatchSettings>
    {
        public int ScenarioId;
        public byte Nights;
        public MatchMode Mode;
        /// <summary>The stream timer: seconds for one stream (Take Turns and Free For All; 0 = no timer).</summary>
        public ushort TurnSeconds;
        /// <summary>The shop timer: seconds for one visit to the shop (Take Turns and Free For All; 0 = no timer).</summary>
        public ushort ShopSeconds;
        /// <summary>
        /// The custom set's viewers (2026-11-29), used when <see cref="ScenarioId"/> is <see cref="ScenarioCatalog.CustomScenarioId"/>:
        /// the host's own saved set, sent to everyone so the lobby can show it.
        /// </summary>
        public GuestSetMask CustomSet;
        /// <summary>The custom set's viewers the host put on discount for the whole game (2026-12-30), a subset of <see cref="CustomSet"/>.</summary>
        public GuestSetMask CustomDiscounts;

        public static MatchSettings Default => new MatchSettings
        {
            ScenarioId = 0,
            Nights = GameRules.CompetitiveStreams,
            // Free For All by default (2026-11-30; it was Take Turns).
            Mode = MatchMode.SyncNights,
            TurnSeconds = 0,
        };

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref ScenarioId);
            serializer.SerializeValue(ref Nights);
            serializer.SerializeValue(ref Mode);
            serializer.SerializeValue(ref TurnSeconds);
            serializer.SerializeValue(ref ShopSeconds);
            serializer.SerializeValue(ref CustomSet.W0);
            serializer.SerializeValue(ref CustomSet.W1);
            serializer.SerializeValue(ref CustomSet.W2);
            serializer.SerializeValue(ref CustomSet.W3);
            serializer.SerializeValue(ref CustomDiscounts.W0);
            serializer.SerializeValue(ref CustomDiscounts.W1);
            serializer.SerializeValue(ref CustomDiscounts.W2);
            serializer.SerializeValue(ref CustomDiscounts.W3);
        }

        public bool Equals(MatchSettings other) => ScenarioId == other.ScenarioId && Nights == other.Nights && Mode == other.Mode && TurnSeconds == other.TurnSeconds && ShopSeconds == other.ShopSeconds
            && CustomSet.Equals(other.CustomSet) && CustomDiscounts.Equals(other.CustomDiscounts);
        public override bool Equals(object obj) => obj is MatchSettings other && Equals(other);
        public override int GetHashCode() => (ScenarioId * 397) ^ (Nights * 31) ^ (int)Mode ^ (TurnSeconds << 8) ^ (ShopSeconds << 20) ^ CustomSet.GetHashCode()
            ^ (CustomDiscounts.GetHashCode() * 7);

        /// <summary>Whether the stream and shop timers apply in this mode (not in Race, where everyone plays at their own pace).</summary>
        public bool TimersApply => Mode == MatchMode.Turns || Mode == MatchMode.SyncNights || MatchModes.IsTeam(Mode);

        /// <summary>The custom set (its viewers and discounts) when this lobby plays it, made playable; else null.</summary>
        public CustomSetChoice CustomChoice => ScenarioId == ScenarioCatalog.CustomScenarioId
            ? CustomSets.Sanitise(new CustomSetChoice(CustomSet.ToList(), CustomDiscounts.ToList()))
            : null;

        /// <summary>Puts a custom set (viewers and discounts) into the settings, made playable.</summary>
        public void SetCustom(CustomSetChoice choice)
        {
            var playable = CustomSets.Sanitise(choice);
            CustomSet = GuestSetMask.Of(playable.Viewers);
            CustomDiscounts = GuestSetMask.Of(playable.Discounted);
        }
    }

    /// <summary>A lobby member plus a live summary of their season (what opponents see).</summary>
    public struct NetPlayer : INetworkSerializable, IEquatable<NetPlayer>
    {
        public ulong ClientId;
        public FixedString64Bytes Name;
        public byte ColorIndex;
        /// <summary>The player's streamer (StreamerType; the Random pick is resolved by the host when the match starts).</summary>
        public byte Streamer;
        public bool LobbyReady;
        public bool Connected;
        public bool ReadyNextNight;
        /// <summary>Free For All: finished this night's stream and clicked Go to the Shop.</summary>
        public bool ReadyForShop;

        public byte Night;
        public byte Phase;
        public int Cash;
        public int Influence;
        public byte Capacity;
        public byte Guests;
        public byte DiamondsOwned;
        public byte DiamondsInHouse;
        public byte BestDiamonds;
        public byte Trouble;
        public int TotalCash;
        public byte WinNight;
        public byte Rank;
        public byte LastOutcome;
        /// <summary>How many other players are looking at this player's stream right now.</summary>
        public byte Watchers;
        /// <summary>
        /// The player's online platform id (a SteamID, an Epic product user id...) for avatars, names and profiles; empty
        /// off-platform. Only meaningful on <see cref="PlatformKind"/>: a match can mix platforms (join codes).
        /// </summary>
        public FixedString64Bytes PlatformUserId;
        /// <summary>Streamers this player has unlocked (one bit per StreamerType): Random only lands on these (2026-11-18).</summary>
        public uint StreamerMask;
        /// <summary>The platform the player's id belongs to (an OnlinePlatformKind; 0 = none).</summary>
        public byte PlatformKind;
        /// <summary>Team modes (2v2, co-op): the player's team (0 or 1). Picked in the lobby (2v2), always 0 in co-op.</summary>
        public byte Team;
        /// <summary>Team modes: the player's place in their team's season (member 0 or 1), set when the match starts.</summary>
        public byte Member;
        /// <summary>Endless runs (co-op): Trophies the team has banked.</summary>
        public int Trophies;
        /// <summary>The streamer pick before a match: this player has locked in (their pick is <see cref="Streamer"/>).</summary>
        public bool StreamerLocked;
        /// <summary>
        /// Times this player has used their streamer's active this match (2026-12-08): the Players panel notices it going up
        /// and shows the active's alert above their card.
        /// </summary>
        public byte PowerUses;
        /// <summary>
        /// The player's own Sub Cap (2026-12-09, the Players panel's Sub Cap icon): their season's, or in team modes their own
        /// side's (each member has one). <see cref="Capacity"/> stays the whole season's (both sides of a team).
        /// </summary>
        public byte SubCap;

        public static NetPlayer Create(ulong clientId, string name, byte colorIndex, byte streamer = 0, byte platformKind = 0, string platformUserId = null)
        {
            bool hasId = !string.IsNullOrEmpty(platformUserId);
            return new NetPlayer
            {
                ClientId = clientId,
                Name = NetStrings.Fs64(name),
                ColorIndex = colorIndex,
                Streamer = streamer,
                Connected = true,
                Capacity = GameRules.StartingCapacity,
                SubCap = GameRules.StartingCapacity,
                PlatformUserId = NetStrings.Fs64(hasId ? platformUserId : string.Empty),
                PlatformKind = hasId ? platformKind : (byte)0,
            };
        }

        /// <summary>The player's platform id as a string ("" when none).</summary>
        public string PlatformId => PlatformUserId.ToString();

        /// <summary>Whether the player's platform id belongs to this platform (so its avatar, name and profile can be shown).</summary>
        public bool IsOn(byte platformKind) => platformKind != 0 && PlatformKind == platformKind && PlatformUserId.Length > 0;

        public GamePhase GamePhase => (GamePhase)Phase;
        public bool Won => GamePhase == GamePhase.Victory;
        public bool Finished => GamePhase == GamePhase.Victory || GamePhase == GamePhase.Defeat;
        public string DisplayName => Name.ToString();

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref ClientId);
            serializer.SerializeValue(ref Name);
            serializer.SerializeValue(ref ColorIndex);
            serializer.SerializeValue(ref Streamer);
            serializer.SerializeValue(ref LobbyReady);
            serializer.SerializeValue(ref Connected);
            serializer.SerializeValue(ref ReadyNextNight);
            serializer.SerializeValue(ref ReadyForShop);
            serializer.SerializeValue(ref Night);
            serializer.SerializeValue(ref Phase);
            serializer.SerializeValue(ref Cash);
            serializer.SerializeValue(ref Influence);
            serializer.SerializeValue(ref Capacity);
            serializer.SerializeValue(ref Guests);
            serializer.SerializeValue(ref DiamondsOwned);
            serializer.SerializeValue(ref DiamondsInHouse);
            serializer.SerializeValue(ref BestDiamonds);
            serializer.SerializeValue(ref Trouble);
            serializer.SerializeValue(ref TotalCash);
            serializer.SerializeValue(ref WinNight);
            serializer.SerializeValue(ref Rank);
            serializer.SerializeValue(ref LastOutcome);
            serializer.SerializeValue(ref Watchers);
            serializer.SerializeValue(ref PlatformUserId);
            serializer.SerializeValue(ref PlatformKind);
            serializer.SerializeValue(ref StreamerMask);
            serializer.SerializeValue(ref Team);
            serializer.SerializeValue(ref Member);
            serializer.SerializeValue(ref Trophies);
            serializer.SerializeValue(ref StreamerLocked);
            serializer.SerializeValue(ref PowerUses);
            serializer.SerializeValue(ref SubCap);
        }

        public bool Equals(NetPlayer o)
        {
            return ClientId == o.ClientId && Name.Equals(o.Name) && ColorIndex == o.ColorIndex && Streamer == o.Streamer && LobbyReady == o.LobbyReady &&
                   Connected == o.Connected && ReadyNextNight == o.ReadyNextNight && ReadyForShop == o.ReadyForShop && Night == o.Night && Phase == o.Phase &&
                   Cash == o.Cash && Influence == o.Influence && Capacity == o.Capacity && Guests == o.Guests && DiamondsOwned == o.DiamondsOwned &&
                   DiamondsInHouse == o.DiamondsInHouse && BestDiamonds == o.BestDiamonds && Trouble == o.Trouble && TotalCash == o.TotalCash &&
                   WinNight == o.WinNight && Rank == o.Rank && LastOutcome == o.LastOutcome && Watchers == o.Watchers &&
                   PlatformUserId.Equals(o.PlatformUserId) && PlatformKind == o.PlatformKind && StreamerMask == o.StreamerMask && Team == o.Team && Member == o.Member && Trophies == o.Trophies && StreamerLocked == o.StreamerLocked && PowerUses == o.PowerUses &&
                   SubCap == o.SubCap;
        }

        public override bool Equals(object obj) => obj is NetPlayer other && Equals(other);
        public override int GetHashCode() => ClientId.GetHashCode();
    }

    /// <summary>A GameCommand on the wire.</summary>
    public struct NetCommand : INetworkSerializable
    {
        public byte Type;
        public int Actor;
        public int TargetA;
        public int TargetB;
        public int TargetC;
        public byte Option;
        public byte Guest;

        public static NetCommand From(GameCommand c) => new NetCommand
        {
            Type = (byte)c.Type,
            Actor = c.Actor,
            TargetA = c.TargetA,
            TargetB = c.TargetB,
            TargetC = c.TargetC,
            Option = (byte)c.Option,
            Guest = (byte)c.Guest,
        };

        public GameCommand ToCommand() => new GameCommand
        {
            Type = (CommandType)Type,
            Actor = Actor,
            TargetA = TargetA,
            TargetB = TargetB,
            TargetC = TargetC,
            Option = Option,
            Guest = (GuestType)Guest,
        };

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Type);
            serializer.SerializeValue(ref Actor);
            serializer.SerializeValue(ref TargetA);
            serializer.SerializeValue(ref TargetB);
            serializer.SerializeValue(ref TargetC);
            serializer.SerializeValue(ref Option);
            serializer.SerializeValue(ref Guest);
        }
    }

    /// <summary>A serialized PlayerState plus the events that produced it.</summary>
    public struct StatePacket : INetworkSerializable
    {
        public byte[] Data;

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            if (serializer.IsWriter && Data == null) Data = Array.Empty<byte>();
            serializer.SerializeValue(ref Data);
        }
    }

    public sealed class ChatMessage
    {
        public string Sender;
        /// <summary>Player text as typed. For system messages: a localization key with arguments (see Core.Err), shown with Loc.Error.</summary>
        public string Text;
        public int ColorIndex;
        public bool IsSystem;

        public string DisplayText => IsSystem ? Loc.Error(Text) : Text;
    }

    /// <summary>What a player is pointing at or choosing right now (multiplayer presence; never touches the game state).</summary>
    public enum PresenceKind : byte
    {
        None = 0,
        /// <summary>A = viewer id (a card in chat, the Audience, a picker).</summary>
        HoverCard = 1,
        /// <summary>A = viewer type (a shop row).</summary>
        HoverShop = 2,
        /// <summary>A = <see cref="PresenceButton"/>.</summary>
        HoverButton = 3,
        /// <summary>A = acting viewer id; Picks = targets picked so far; B = hovered target id (-1 none).</summary>
        Targeting = 4,
        /// <summary>A = acting viewer id; B = hovered option (-1 none). A choice dialog is open (Pepe's mood...).</summary>
        Choosing = 5,
        /// <summary>A = acting viewer id (or -1 for New Attraction); B = hovered viewer id. A viewer picker is open.</summary>
        Picking = 6,
        /// <summary>The shop is open and nothing in particular is hovered.</summary>
        Browsing = 7,
        /// <summary>A rival is being chosen for a streamer power.</summary>
        ChoosingRival = 8,
    }

    public enum PresenceButton : byte
    {
        None = 0,
        AddViewer = 1,
        EndStream = 2,
        Approve = 3,
        Deny = 4,
        RaiseSubCap = 5,
        EndTurn = 6,
        Power = 7,
        Audience = 8,
    }

    public struct PresenceMessage : INetworkSerializable, IEquatable<PresenceMessage>
    {
        public PresenceKind Kind;
        public int A;
        public int B;
        public int Pick0;
        public int Pick1;
        public int Pick2;
        /// <summary>Pointer position in the board's normalized space (0-1) for the ghost cursor; negative when off the board.</summary>
        public short CursorX;
        public short CursorY;

        public static PresenceMessage None => new PresenceMessage { Kind = PresenceKind.None, A = -1, B = -1, Pick0 = -1, Pick1 = -1, Pick2 = -1, CursorX = -1, CursorY = -1 };

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Kind);
            serializer.SerializeValue(ref A);
            serializer.SerializeValue(ref B);
            serializer.SerializeValue(ref Pick0);
            serializer.SerializeValue(ref Pick1);
            serializer.SerializeValue(ref Pick2);
            serializer.SerializeValue(ref CursorX);
            serializer.SerializeValue(ref CursorY);
        }

        public bool SameIntent(PresenceMessage o) => Kind == o.Kind && A == o.A && B == o.B && Pick0 == o.Pick0 && Pick1 == o.Pick1 && Pick2 == o.Pick2;
        public bool Equals(PresenceMessage o) => SameIntent(o) && CursorX == o.CursorX && CursorY == o.CursorY;
        public override bool Equals(object obj) => obj is PresenceMessage other && Equals(other);
        public override int GetHashCode() => ((int)Kind * 397) ^ A ^ (B << 4);
    }

    /// <summary>
    /// Emotes players can send (they pop up from the sender's avatar on every screen). The sprites in the Game Database
    /// (Multiplayer Emotes) are the emotes; until some are assigned, these text emotes stand in. Every peer runs the same
    /// build, so an index means the same emote everywhere.
    /// </summary>
    public static class Emotes
    {
        public static readonly string[] All = { "POG", "KEKW", "LUL", "F", "W", "L", "o7", "<3", "monkaS", "Copium" };
        /// <summary>Shortest time between two emotes from one player.</summary>
        public const float Cooldown = 1.5f;
        /// <summary>Anti-spam: at most <see cref="BurstCount"/> emotes per player in any <see cref="BurstWindow"/> seconds.</summary>
        public const int BurstCount = 4;
        public const float BurstWindow = 12f;
        public const int MaxSprites = 16;

        /// <summary>
        /// Whether one more emote fits the limits, given the times (seconds) of the sender's recent emotes, which it trims.
        /// The host and the sending client both check, so spam never reaches anyone.
        /// </summary>
        public static bool Allowed(System.Collections.Generic.List<float> recent, float now)
        {
            recent.RemoveAll(t => now - t > BurstWindow);
            if (recent.Count > 0 && now - recent[recent.Count - 1] < Cooldown) return false;
            return recent.Count < BurstCount;
        }

        /// <summary>Seconds until the next emote is allowed (0 = now).</summary>
        public static float WaitFor(System.Collections.Generic.List<float> recent, float now)
        {
            recent.RemoveAll(t => now - t > BurstWindow);
            float wait = recent.Count > 0 ? Cooldown - (now - recent[recent.Count - 1]) : 0f;
            if (recent.Count >= BurstCount) wait = Math.Max(wait, BurstWindow - (now - recent[0]));
            return Math.Max(0f, wait);
        }

        /// <summary>The sprite emotes, or null while the Game Database has none (the text emotes are used then).</summary>
        public static System.Collections.Generic.List<UnityEngine.Sprite> Sprites
        {
            get
            {
                var list = GameDatabase.Instance.emotes;
                return list != null && list.Count > 0 ? list : null;
            }
        }

        public static int Count
        {
            get
            {
                var sprites = Sprites;
                return sprites != null ? Math.Min(sprites.Count, MaxSprites) : All.Length;
            }
        }

        /// <summary>The sprite for an emote (null for a text emote or an empty slot).</summary>
        public static UnityEngine.Sprite SpriteAt(int index)
        {
            var sprites = Sprites;
            return sprites != null && index >= 0 && index < sprites.Count ? sprites[index] : null;
        }

        public static string TextAt(int index) => index >= 0 && index < All.Length ? All[index] : "?";
    }

    public static class NetStrings
    {
        public static FixedString64Bytes Fs64(string value)
        {
            var fs = new FixedString64Bytes();
            fs.CopyFromTruncated(value ?? string.Empty);
            return fs;
        }

        public static FixedString128Bytes Fs128(string value)
        {
            var fs = new FixedString128Bytes();
            fs.CopyFromTruncated(value ?? string.Empty);
            return fs;
        }
    }
}
