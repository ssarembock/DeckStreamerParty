using System;

namespace DeckParty.Core
{
    /// <summary>
    /// Every tunable number in the Deck Party rule set lives here so balance changes are one-line edits.
    /// </summary>
    public static class GameRules
    {
        /// <summary>
        /// The old season length (25): seasons that set nothing else, and the length old saves are recognised by. Every mode
        /// sets its own now: Campaign levels <see cref="PuzzleStreams"/>, Versus the AI <see cref="VersusAiStreams"/>,
        /// competitive multiplayer and couch play <see cref="CompetitiveStreams"/>, Endless <see cref="EndlessStartingStreams"/>.
        /// </summary>
        public const int DefaultNights = 25;

        /// <summary>
        /// Streams in a Versus the AI season (2026-12-30, user request: 20, like the Campaign and competitive multiplayer; it was
        /// 25). The AI's season copies the player's length.
        /// </summary>
        public const int VersusAiStreams = 20;

        /// <summary>
        /// Trophies in one scored stream that win Versus the AI (2026-12-30, user request: 3, like the Campaign and competitive
        /// multiplayer; it was 4). The AI's season copies the player's goal.
        /// </summary>
        public const int VersusAiTrophiesToWin = 3;

        /// <summary>
        /// Streams in a Puzzles level (2026-12-30, user request: 20, like competitive multiplayer; it was 25). Every level of
        /// the map, the tutorial, Random Mix and the Custom Game too.
        /// </summary>
        public const int PuzzleStreams = 20;

        /// <summary>
        /// Trophies in one scored stream that win a Puzzles level (2026-12-30, user request: 3, like competitive multiplayer;
        /// it was 4). The tutorial already had 3 (<see cref="TutorialTrophiesToWin"/>).
        /// </summary>
        public const int PuzzleTrophiesToWin = 3;
        /// <summary>Sub Cap every season starts with (6 since 2026-11-10, to speed the game up a little; it was 5).</summary>
        public const int StartingCapacity = 6;
        /// <summary>
        /// The highest Sub Cap one player's chat can reach in a solo season (40 since the 2026-11-18 UI updates: the chat's 4
        /// rows of 10; it was 30, and 34 before that). Teams have <see cref="TeamMaxCapacity"/> a player. Use
        /// <see cref="MaxCapacityFor"/> (or PartyEngine.MaxCapacity) for the limit that applies to a season.
        /// </summary>
        public const int MaxCapacity = HouseColumns * HouseMaxRows;

        /// <summary>Teams (2v2, co-op): the highest Sub Cap one player's side of the chat can reach (50, 5 rows of 10; it was 40).</summary>
        public const int TeamMaxCapacity = HouseColumns * TeamHouseMaxRows;

        /// <summary>The seat limit of one player's chat: <see cref="MaxCapacity"/> solo, <see cref="TeamMaxCapacity"/> a player in a team.</summary>
        public static int MaxCapacityFor(bool team) => team ? TeamMaxCapacity : MaxCapacity;

        public const int FirstExpansionCost = 2;

        /// <summary>Net Deplatform Risk at (or above) this value gets the stream deplatformed (internally: a raid).</summary>
        public const int RaidTroubleThreshold = 3;

        /// <summary>
        /// Teams (2v2, co-op Endless): the two players share one Risk count for the whole stream, so they get a higher limit.
        /// Use <see cref="PartyEngine.RiskLimit"/> for the limit that applies to a season.
        /// </summary>
        public const int TeamRiskLimit = 4;

        /// <summary>The most Risk pips any season shows (the team limit).</summary>
        public const int MaxRiskLimit = TeamRiskLimit;

        /// <summary>The old goal (4 Trophies in one scored stream): seasons saved before the per-season goal, and the goal old
        /// saves are recognised by. Every mode sets its own now (3 since 2026-12-30 for the Campaign
        /// (<see cref="PuzzleTrophiesToWin"/>), Versus the AI (<see cref="VersusAiTrophiesToWin"/>) and competitive multiplayer).
        /// Each season keeps its own goal (<see cref="PlayerState.TrophiesToWin"/>, read through
        /// <see cref="PartyEngine.TrophiesToWin"/>).</summary>
        public const int DiamondsToWin = 4;

        /// <summary>The tutorial level wins with this many Trophies in one stream (2026-12-07; every Puzzles level since 2026-12-30).</summary>
        public const int TutorialTrophiesToWin = PuzzleTrophiesToWin;

        /// <summary>
        /// The tutorial's first streams with no community luck (2026-12-07, fourth batch): stream 1, the Deplatform stream and
        /// the Chat Admin stream score exactly what the cards show (communities are explained in the shop after them).
        /// </summary>
        public const int TutorialSteadyStreams = 3;

        /// <summary>
        /// The tutorial's guided streams (2026-12-09): their queues are fixed, and a viewer kicked back to the queue goes to its
        /// back instead of a random spot, so the viewers still to come are the ones the steps expect.
        /// </summary>
        public const int TutorialGuidedStreams = 4;

        /// <summary>
        /// The tutorial stream right after the shop that explains communities (2026-12-09): its Core Fanbase viewers all score
        /// twice, for certain, and nothing else rolls. That pays the Influence for the guided Remove a Viewer in the next shop.
        /// </summary>
        public const int TutorialFanbaseStream = 4;

        /// <summary>Competitive multiplayer (online and couch) wins with this many Trophies in one stream (2026-11-18).</summary>
        public const int CompetitiveTrophiesToWin = 3;

        /// <summary>Streams a competitive multiplayer match lasts by default (online lobbies and couch play; 2026-11-18).</summary>
        public const int CompetitiveStreams = 20;

        /// <summary>
        /// A single player's stack of each non-Diamond viewer (Diamonds are unlimited): what the shop holds in single player.
        /// Loyal Fan and Fish (in every shop since 2026-11-16) hold this many on top of the starting copies. Since 2026-11-26
        /// it is no longer a limit per player: in multiplayer every stack is shared and whoever buys first gets it.
        /// </summary>
        public const int MaxCopiesPerGuest = 4;

        /// <summary>
        /// Bigger matches get bigger stacks (2026-12-30, user request): every stack is its single-player size plus this many
        /// copies for each other player in the match, the AI of Versus the AI included. So a 4-copy stack holds 6 with two
        /// players, 8 with three and 10 with four; Dancing Jen and the Crypto Bro (5 alone, enough for their table's top step)
        /// 7, 9 and 11. The stack is shared by every player: a copy one player buys is gone for everyone (2026-11-26).
        /// The number of different viewers in the shop doesn't change.
        /// </summary>
        public const int StockPerExtraPlayer = 2;

        /// <summary>The copies a stack gains in a match of this many players (0 in single player).</summary>
        public static int ExtraStock(int players) => StockPerExtraPlayer * Math.Max(0, players - 1);

        /// <summary>
        /// The Power User's single-player stack (2026-11-29; it was unlimited). Like every stack it gains
        /// <see cref="StockPerExtraPlayer"/> for each other player (2026-12-30; it was 4 per player): 4, 6, 8, 10.
        /// Removed and retired copies stay out of it, as for every card.
        /// </summary>
        public const int PowerUserStockPerPlayer = 4;

        /// <summary>
        /// Shops a player skips after buying a Power User before they can buy the next one (2026-12-30, user request: one
        /// bought in a shop means none in the next shop, another in the shop after). It was 0 (one per shop).
        /// </summary>
        public const int PowerUserShopCooldown = 1;

        /// <summary>Highest printed Influence permanent bonuses can raise a viewer to (Affiliate's Checkout Code, Gen Z with Job).</summary>
        public const int PermanentInfluenceCap = 9;

        /// <summary>
        /// Distraught Cat's Everyone Leaves Me (permanent since 2026-12-22, user request; it lasted one stream): it stops growing once
        /// its printed Cash and Influence add up to this.
        /// </summary>
        public const int DistraughtCatCap = 9;

        /// <summary>Cash lost for every Influence a party cannot pay.</summary>
        public const int InfluenceShortfallCashPenalty = 7;

        /// <summary>Most viewers in one chat row (2026-11-18: 10, it was 8). The chat never scrolls: the avatars shrink to fit.</summary>
        public const int HouseColumns = 10;

        /// <summary>Most rows of Sub Cap seats in one player's chat (with <see cref="HouseColumns"/>: 40 seats, <see cref="MaxCapacity"/>; it was 3).</summary>
        public const int HouseMaxRows = 4;

        /// <summary>Teams: most rows of Sub Cap seats on one player's side of the chat (with <see cref="HouseColumns"/>: 50 seats, <see cref="TeamMaxCapacity"/>; it was 4).</summary>
        public const int TeamHouseMaxRows = 5;

        /// <summary>Most rows of Sub Cap seats in one player's chat (or side of a team's chat).</summary>
        public static int HouseMaxRowsFor(bool team) => team ? TeamHouseMaxRows : HouseMaxRows;

        // --- Meme guest tuning ---
        public const int DogeMaxBonus = 5;
        public const int GigachadSoloBonus = 3;
        public const int GigachadCrowdPenalty = 2;
        public const int WojakPerSufferer = 2;
        public const int WojakMaxBonus = 6;
        public const int NyanMaxPerArrival = 6;
        public const int StonksInvestCash = 2;
        public const int StonksInvestInfluence = 1;
        public const int StonksMultiplier = 3;
        /// <summary>
        /// Forever Alone (2026-12-08): Cash when every viewer left in chat at scoring is a Lurker (it used to need Forever
        /// Alone to be the only viewer), on top of <see cref="ForeverAlonePerSpace"/> per empty space.
        /// </summary>
        public const int ForeverAloneSoloBonus = 10;
        /// <summary>Forever Alone (2026-12-08): Cash per empty space in chat when scored (always; it used to be instead of the solo bonus).</summary>
        public const int ForeverAlonePerSpace = 1;
        /// <summary>Terminally Online (2026-12-08): Forever Alone's rule with bigger numbers: +15 with only Lurkers in chat...</summary>
        public const int TerminallyOnlineSoloBonus = 15;
        /// <summary>...and +2 Cash per empty space.</summary>
        public const int TerminallyOnlinePerSpace = 2;
        /// <summary>Ban Speedrunner (2026-12-08): removed with Remove a Viewer, it pays this many times the removal's Influence price as Cash (it was 1x).</summary>
        public const int BanClipMultiplier = 2;
        /// <summary>
        /// Burner Account's Burn It (2026-12-09, user request): it scores this much Influence on the spot, then leaves the
        /// Audience for good (it used to bank its price as Influence).
        /// </summary>
        public const int BurnerAccountInfluence = 10;
        public const int BigChungusCapacityBase = 10;
        public const int BigChungusMaxBonus = 5;
        public const int HaroldMaxBonus = 5;
        public const int SigmaMaxBonus = 8;
        public const int KarenMaxRefund = 8;
        public const int DancingBabyCombo = 3;
        public const int DancingBabyMaxBonus = 9;
        public const int GrumpyInspectCount = 3;
        public const int AttractionRevealCount = 3;

        // --- Audience classics tuning ---
        /// <summary>Promo Code User: Influence when chat is full at scoring time (2026-11-10; it was +5 Cash).</summary>
        public const int PromoCodeFullInfluence = 3;
        /// <summary>Master of Currency ($) and Executive PR (Cash): bonus per viewer still carrying Deplatform Risk.</summary>
        public const int PerRiskyViewerBonus = 2;
        /// <summary>
        /// PR Manager's Damage Control when it isn't a Gatekeeper (only if you take it out of the Gatekeepers in the Game
        /// Database): random viewers sent back to the queue. As a Gatekeeper it sends 3, 6 or everyone else (Communities.GatekeeperSendBack).
        /// </summary>
        public const int PrManagerSendBack = 5;

        // --- Group-scoring cards (viewer card edits, 2026-11-08) ---
        // The copies in chat score one total together, read from a table by how many are in chat (1 to 5), instead of
        // each copy scoring on its own. The original game's Dancer scored D squared each; Dancing Jen scores D squared in all.
        // 2026-12-30 (user request): the two swapped resources with the same tables. Dancing Jen scores Influence (it scored
        // Cash) and the Crypto Bro scores Cash (it scored Influence).
        static readonly int[] s_DancingJenInfluence = { 1, 4, 9, 16, 25 };
        static readonly int[] s_CryptoBroCash = { 0, 1, 4, 9, 16 };

        /// <summary>
        /// The copies a group-scoring card needs for its table's top step (one step per copy), and so its single-player shop
        /// stack: enough to max out the card alone. Each other player in the match adds <see cref="StockPerExtraPlayer"/>.
        /// </summary>
        public const int GroupCardMaxCopies = 5;

        /// <summary>Dancing Jen: the Influence the whole group scores with this many Jens in chat (25 at most).</summary>
        public static int DancingJenInfluence(int copies) => GroupStep(s_DancingJenInfluence, copies);

        /// <summary>Crypto Bro (GuestType.CryptoEnthusiast): the Cash the whole group scores with this many in chat (nothing alone, 16 at most).</summary>
        public static int CryptoBroCash(int copies) => GroupStep(s_CryptoBroCash, copies);

        /// <summary>The cards whose copies in chat score one total together, by how many there are (Dancing Jen, Crypto Bro).</summary>
        public static bool IsGroupCard(GuestType type) => type == GuestType.DancingJen || type == GuestType.CryptoEnthusiast;

        /// <summary>Whether a group card's total is Influence (Dancing Jen) rather than Cash (Crypto Bro).</summary>
        public static bool GroupScoresInfluence(GuestType type) => type == GuestType.DancingJen;

        /// <summary>What the whole group of a group card scores with this many copies in chat (0 for other cards).</summary>
        public static int GroupTotal(GuestType type, int copies) =>
            type == GuestType.DancingJen ? DancingJenInfluence(copies) :
            type == GuestType.CryptoEnthusiast ? CryptoBroCash(copies) : 0;

        static int GroupStep(int[] table, int copies) => copies <= 0 ? 0 : table[Math.Min(copies, table.Length) - 1];

        /// <summary>Remove a Viewer (shop): the first removal costs this much Influence (5 since the small changes of 2026-11-18; it was 3, and 2 before that).</summary>
        public const int FirstRemovalCost = 5;
        /// <summary>Remove a Viewer: every removal after the first costs this much more (5 since the small changes of 2026-11-18; it was 2, and 1 before that). No maximum.</summary>
        public const int RemovalCostStep = 5;
        /// <summary>Remove a Viewer can't take your Audience below this many viewer cards.</summary>
        public const int MinAudience = 5;

        /// <summary>Remove a Viewer's price after <paramref name="removalsBought"/> removals: 5, 10, 15, 20... Influence.</summary>
        public static int RemovalCost(int removalsBought) => FirstRemovalCost + RemovalCostStep * Math.Max(0, removalsBought);

        // --- Endless mode (2026-11-16, additionalgamemodes.md) ---
        /// <summary>Endless: streams a run starts with (Trophies buy more). 20 since 2026-11-18, for a harder run; it was 25.</summary>
        public const int EndlessStartingStreams = 20;
        /// <summary>
        /// Endless: Trophies the first extra shop viewer costs; each one after costs this much more. (Extra streams used
        /// the same prices until 2026-11-18; they follow <see cref="EndlessStreamCost"/> now.)
        /// </summary>
        public const int EndlessFirstTrophyCost = 2;
        public const int EndlessTrophyCostStep = 1;
        /// <summary>Endless: viewers offered when adding a viewer to the shop (pick one).</summary>
        public const int EndlessViewerChoices = 3;

        /// <summary>Endless: Trophies the next shop viewer costs after <paramref name="bought"/> of them (2, 3, 4...).</summary>
        public static int EndlessTrophyCost(int bought) => EndlessFirstTrophyCost + EndlessTrophyCostStep * Math.Max(0, bought);

        /// <summary>
        /// Endless: Trophies the next extra stream costs after <paramref name="bought"/> of them, along the Fibonacci numbers
        /// without the first 1: 1, 2, 3, 5, 8, 13, 21... (2026-11-18, user request; it was 2, then 1 more each time).
        /// </summary>
        public static int EndlessStreamCost(int bought)
        {
            int previous = 1, cost = 1;
            for (int i = 0; i < bought; i++)
            {
                int next = previous + cost;
                // Far past anything a run can afford: stop before int overflows.
                if (next < cost || next > 1_000_000_000) return 1_000_000_000;
                previous = cost;
                cost = next;
            }
            return cost;
        }

        // --- Teams (2v2, co-op) ---
        /// <summary>Players in a team (2v2 and co-op).</summary>
        public const int TeamSize = 2;

        /// <summary>
        /// When true, guest fees are paid from banked Influence before the Cash penalty applies.
        /// When false, only the party's own Influence income can cover fees.
        /// </summary>
        public static readonly bool FeesDrawFromBank = true;

        /// <summary>Raising the Sub Cap: 2 Influence, then 1 more each time, with no maximum (2026-11-18; it stopped at 12).</summary>
        public static int ExpansionCost(int expansionsBought)
        {
            return FirstExpansionCost + Math.Max(0, expansionsBought);
        }
    }
}
