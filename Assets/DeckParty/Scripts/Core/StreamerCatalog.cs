using System;
using System.Collections.Generic;

namespace DeckParty.Core
{
    /// <summary>The streamer a player plays as (chosen on the Select Your Streamer screen). Values are saved and sent over the network.</summary>
    public enum StreamerType : byte
    {
        /// <summary>No streamer: an internal default only since 2026-12-20 (it's no longer on the select screen).</summary>
        None = 0,
        Fate = 1,
        BroJogan = 2,
        /// <summary>Alcohol Arms (2026-12-20, replaced Shinobi; parody of a motivational podcaster): Uncancellable ignores 2 Risk next stream.</summary>
        AlcoholArms = 3,
        IRunFast = 4,
        MrShark = 5,
        EthicalFboi = 6,
        /// <summary>The Black Knight (2026-12-20, replaced Soft Hard Body Man; parody of a chess streamer): Castling banks half a deplatformed stream's Cash.</summary>
        BlackKnight = 7,
        StrategicAbomination = 8,
        Palmane = 9,
        ManimMakethMan = 10,
        /// <summary>The Lipstick Emperor (2026-12-20, replaced the Rude Radiologist; parody of a live-shopping host): OMG, Buy It! takes Cash off the next viewer bought.</summary>
        LipstickEmperor = 11,

        // --- 2026-11-18: locked until their unlock achievement (Game Database > Streamers > Unlock Condition) ---
        /// <summary>The Subathon King (parody of a subathon streamer): Subathon saves the first Server Down.</summary>
        KaiSonnet = 12,
        /// <summary>The High Roller (parody of a gambling streamer): Double or Nothing.</summary>
        TrainWrex = 13,

        // --- 2026-12-05 (second batch) ---
        /// <summary>
        /// The tutorial's streamer, never on the select screen (not in <see cref="Roster"/>): Student Discount makes the next
        /// viewer bought from the shop free. Art in the Game Database like any streamer.
        /// </summary>
        TheStudent = 14,
        /// <summary>The React Andy (parody of a react streamer): React Content, the newest viewer in chat scores twice.</summary>
        XQueue = 15,
        /// <summary>
        /// Soviet Softball (2026-12-30, replaced Ludwig van Streamhoven in the same slot; parody of an interview streamer famous
        /// for easy questions): Easy Interview, one random viewer in your Audience loses its Risk permanently.
        /// </summary>
        SovietSoftball = 16,

        // --- 2026-12-07 ---
        /// <summary>
        /// The Messy Room (parody of a reaction streamer famous for his room): Unclean The Room, every player's viewers removed
        /// with Remove a Viewer are back in their Audience for their next stream (and gone again when it ends).
        /// </summary>
        AsmonPyrite = 17,

        // --- 2026-12-20 ---
        /// <summary>
        /// Jinny Tea (parody of an IRL travel streamer; took No Streamer's place on the select screen): IRL World Tour, random
        /// viewers from the shop join the next stream's queue for that stream only.
        /// </summary>
        JinnyTea = 18,
    }

    public enum PowerKind : byte
    {
        None = 0,
        /// <summary>Always on; nothing to press.</summary>
        Passive = 1,
        /// <summary>Takes effect immediately when used.</summary>
        Instant = 2,
        /// <summary>Armed in the shop and applied when your next stream starts.</summary>
        NextStream = 3,
        /// <summary>Hits a rival (multiplayer only).</summary>
        Rival = 4,
    }

    /// <summary>
    /// Rule data for one streamer. Names and descriptions are localized on the Unity side (keys "streamer.&lt;Type&gt;.*").
    /// Actives are paid in Influence, and like raising the Sub Cap each use costs more (no maximum).
    /// </summary>
    public sealed class StreamerInfo
    {
        public readonly StreamerType Type;
        public readonly PowerKind Kind;
        /// <summary>Influence the first use costs.</summary>
        public readonly int InfluenceCost;
        /// <summary>Added to the cost after every use.</summary>
        public readonly int InfluenceStep;
        /// <summary>Turns the power is unavailable after a use (0 = once per turn).</summary>
        public readonly int Cooldown;

        public StreamerInfo(StreamerType type, PowerKind kind, int influence = 0, int influenceStep = 0, int cooldown = 0)
        {
            Type = type;
            Kind = kind;
            InfluenceCost = influence;
            InfluenceStep = influenceStep;
            Cooldown = cooldown;
        }

        public bool IsActive => Kind == PowerKind.Instant || Kind == PowerKind.NextStream || Kind == PowerKind.Rival;
        public bool IsPassive => Kind == PowerKind.Passive;
        public bool NeedsRival => Kind == PowerKind.Rival;
    }

    /// <summary>The streamer roster and their powers. Every tunable number is here.</summary>
    public static class StreamerCatalog
    {
        /// <summary>The "Random" tile on the select screen. Resolved to a real streamer before the game starts.</summary>
        public const byte RandomPick = 255;

        // --- Power tuning ---
        public const int RaidHeat = 1;
        /// <summary>Raids alone can't push a solo stream past this much Deplatform Risk (a team's: <see cref="PartyEngine.RiskLimit"/> - 1).</summary>
        public const int MaxRaidHeat = GameRules.RaidTroubleThreshold - 1;
        /// <summary>Uncancellable (Alcohol Arms, 2026-12-20): Deplatform Risk the next stream ignores (Shinobi's Smoke Bomb was 1).</summary>
        public const int UncancellableShield = 2;
        /// <summary>OMG, Buy It! (the Lipstick Emperor): Cash off the next viewer bought in this shop.</summary>
        public const int FlashSaleDiscount = 4;
        /// <summary>IRL World Tour (Jinny Tea): random viewers from the shop that join the next stream's queue, for that stream only.</summary>
        public const int WorldTourGuests = 3;
        public const int GiveawayBonus = 1;
        public const int WealthTaxAmount = 2;
        // Pal Sphere (Palmane) has had no price limit since 2026-12-05 (it was 6 or less); it still never gives a Trophy viewer.
        public const int XRayCount = 3;
        /// <summary>Student Discount (The Student): viewers made free per use.</summary>
        public const int StudentFreeBuys = 1;
        // Collab Symphony (Ludwig van Streamhoven's +1 viewer per community) left with him on 2026-12-30.
        /// <summary>Beautiful Sequence (Manim Maketh Man): Cash per great stream in a row, up to this much.</summary>
        public const int StreakMaxBonus = 5;
        /// <summary>Three-Hour Episode (Bro Jogan): extra Sub Cap for the next stream only.</summary>
        public const int EpisodeSeats = 1;
        /// <summary>Bark at Chat (IRunFast): extra Cash for each viewer carrying Risk in the next stream.</summary>
        public const int BarkBonus = 2;
        /// <summary>Double or Nothing (Train Wrex): a scored stream earns its Cash again, up to this much extra.</summary>
        public const int DoubleDownMaxBonus = 10;
        /// <summary>Double or Nothing: Influence lost when the stream fails (deplatformed or Server Down).</summary>
        public const int DoubleDownLoss = 2;

        /// <summary>
        /// Unclean The Room (AsmonPyrite, 2026-12-07) reaches every season in the match, the user's own included: the session
        /// passes it on (<see cref="PartyEngine.ReceiveUncleanRoom"/>), like the host does with rival powers.
        /// </summary>
        public static bool ReachesEveryone(StreamerType type) => type == StreamerType.AsmonPyrite;

        static readonly StreamerInfo[] s_All =
        {
            new StreamerInfo(StreamerType.None, PowerKind.None),
            new StreamerInfo(StreamerType.Fate, PowerKind.Rival, influence: 1, influenceStep: 1, cooldown: 2),
            new StreamerInfo(StreamerType.BroJogan, PowerKind.NextStream, influence: 2, influenceStep: 1, cooldown: 2),
            // Uncancellable (2026-12-20): ignores 2 Risk, so it costs 3, 4, 5... (Smoke Bomb ignored 1 for 2, 3, 4...).
            new StreamerInfo(StreamerType.AlcoholArms, PowerKind.NextStream, influence: 3, influenceStep: 1, cooldown: 2),
            new StreamerInfo(StreamerType.IRunFast, PowerKind.NextStream, influence: 2, influenceStep: 1, cooldown: 2),
            new StreamerInfo(StreamerType.MrShark, PowerKind.NextStream, influence: 5, influenceStep: 5, cooldown: 2), // 5, 10, 15, 20... since 2026-11-19 (was 3, +1)
            new StreamerInfo(StreamerType.EthicalFboi, PowerKind.Rival, influence: 1, influenceStep: 1, cooldown: 2),
            new StreamerInfo(StreamerType.BlackKnight, PowerKind.NextStream, influence: 1, influenceStep: 1),
            new StreamerInfo(StreamerType.StrategicAbomination, PowerKind.NextStream, influence: 2, influenceStep: 1, cooldown: 2),
            new StreamerInfo(StreamerType.Palmane, PowerKind.Instant, influence: 2, influenceStep: 1, cooldown: 3),
            new StreamerInfo(StreamerType.ManimMakethMan, PowerKind.Instant, influence: 1, influenceStep: 1, cooldown: 2),
            // OMG, Buy It! (2026-12-20): 1, 2, 3... Influence; usable again once the discount has been spent on a viewer.
            new StreamerInfo(StreamerType.LipstickEmperor, PowerKind.Instant, influence: 1, influenceStep: 1),
            new StreamerInfo(StreamerType.KaiSonnet, PowerKind.NextStream, influence: 2, influenceStep: 1, cooldown: 2),
            new StreamerInfo(StreamerType.TrainWrex, PowerKind.NextStream, influence: 1, influenceStep: 1, cooldown: 2),
            // Student Discount: 0, 5, 10, 15... Influence; cooldown 0 = once per shop, so it's back in the next shop.
            new StreamerInfo(StreamerType.TheStudent, PowerKind.Instant, influence: 0, influenceStep: 5),
            new StreamerInfo(StreamerType.XQueue, PowerKind.NextStream, influence: 2, influenceStep: 1, cooldown: 2),
            // Easy Interview (2026-12-30, user request): 10, 15, 20, 25... Influence, once per shop (cooldown 0).
            new StreamerInfo(StreamerType.SovietSoftball, PowerKind.Instant, influence: 10, influenceStep: 5),
            // Unclean The Room (2026-12-07, user request): 5, 10, 15... Influence, no cooldown (the rising price is the limit).
            new StreamerInfo(StreamerType.AsmonPyrite, PowerKind.NextStream, influence: 5, influenceStep: 5),
            // IRL World Tour (2026-12-20): 2, 3, 4... Influence, then a shop without it.
            new StreamerInfo(StreamerType.JinnyTea, PowerKind.NextStream, influence: 2, influenceStep: 1, cooldown: 1),
        };

        /// <summary>
        /// Real streamers in select-screen order (Random is an extra tile after them, bottom right since 2026-12-20, when Jinny Tea
        /// took No Streamer's place). The Student isn't one.
        /// </summary>
        public static readonly StreamerType[] Roster =
        {
            StreamerType.Fate, StreamerType.BroJogan, StreamerType.AlcoholArms, StreamerType.IRunFast,
            StreamerType.MrShark, StreamerType.EthicalFboi, StreamerType.BlackKnight, StreamerType.StrategicAbomination,
            StreamerType.Palmane, StreamerType.ManimMakethMan, StreamerType.LipstickEmperor, StreamerType.KaiSonnet, StreamerType.TrainWrex,
            StreamerType.XQueue, StreamerType.SovietSoftball, StreamerType.AsmonPyrite, StreamerType.JinnyTea,
        };

        /// <summary>
        /// Every streamer with art in the Game Database: the <see cref="Roster"/> plus the tutorial's Student (who can't be
        /// picked, so random picks, unlocks and the select screen use <see cref="Roster"/>).
        /// </summary>
        public static readonly StreamerType[] WithArt = BuildWithArt();

        static StreamerType[] BuildWithArt()
        {
            var list = new List<StreamerType>(Roster) { StreamerType.TheStudent };
            list.Sort();
            return list.ToArray();
        }

        /// <summary>A streamer only the tutorial uses (never on the select screen, never a random pick).</summary>
        public static bool IsTutorialOnly(StreamerType type) => type == StreamerType.TheStudent;

        public static IReadOnlyList<StreamerInfo> All => s_All;

        public static bool IsValid(StreamerType type) => (int)type >= 0 && (int)type < s_All.Length;

        public static StreamerInfo Get(StreamerType type) => IsValid(type) ? s_All[(int)type] : s_All[0];

        /// <summary>Turns a select-screen pick (which may be <see cref="RandomPick"/>) into a real streamer.</summary>
        public static StreamerType Resolve(byte pick, Random random) => Resolve(pick, random, AllUnlocked);

        /// <summary>
        /// Turns a pick into a real streamer for a player with these streamers unlocked (one bit per <see cref="StreamerType"/>,
        /// see <see cref="MaskOf"/>). Random only lands on unlocked streamers, and a locked pick becomes a random one.
        /// </summary>
        public static StreamerType Resolve(byte pick, Random random, uint unlockedMask)
        {
            if (unlockedMask == 0) unlockedMask = AllUnlocked;
            var type = (StreamerType)pick;
            // No Streamer can't be picked any more (2026-12-20): a None pick (a player who never chose) plays a random streamer.
            if (pick != RandomPick && IsValid(type) && type != StreamerType.None && !IsTutorialOnly(type) && InMask(type, unlockedMask)) return type;

            var pool = new List<StreamerType>();
            foreach (var candidate in Roster)
                if (InMask(candidate, unlockedMask)) pool.Add(candidate);
            return pool.Count > 0 ? pool[random.Next(pool.Count)] : StreamerType.None;
        }

        /// <summary>Every streamer unlocked (a player whose unlocks aren't known, and the AI's own rules).</summary>
        public static uint AllUnlocked
        {
            get
            {
                uint mask = 0;
                foreach (var type in Roster) mask |= MaskOf(type);
                return mask;
            }
        }

        public static uint MaskOf(StreamerType type) => (int)type > 0 && (int)type < 32 ? 1u << (int)type : 0u;

        public static bool InMask(StreamerType type, uint mask) => (mask & MaskOf(type)) != 0;

        /// <summary>
        /// The Influence the next use costs: it grows with every use, like raising the Sub Cap, with no maximum (2026-11-18).
        /// The Boomers' discount for this shop comes off (never below 0), as it does for Sub Cap upgrades.
        /// </summary>
        /// <param name="member">Teams: whose active (each member plays their own streamer, with their own price).</param>
        public static int Cost(PlayerState s, int member = 0)
        {
            var info = Get(s.StreamerOf(member));
            if (!info.IsActive) return 0;
            return Math.Max(0, BaseCost(s, member) - Math.Max(0, s.ExpansionDiscount));
        }

        /// <summary>The next use's price before the Boomers' discount.</summary>
        public static int BaseCost(PlayerState s, int member = 0)
        {
            var info = Get(s.StreamerOf(member));
            if (!info.IsActive) return 0;
            return info.InfluenceCost + info.InfluenceStep * Math.Max(0, s.PowerUsesOf(member));
        }
    }
}
