using System.Collections.Generic;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// Every achievement in the game (Resources/AchievementLibrary.asset; Deck Party > Achievements and Unlocks Tester has a
    /// button to select it). Add more with + in the Inspector: give each a stable id, the stat it counts and its target,
    /// and its id on each store. The built-in suite below is put back if any go missing (their settings are kept once they
    /// exist); names and descriptions are in the strings CSV (achievement.&lt;id&gt;.name / .desc), icons in UI Skin >
    /// Achievements.
    /// <para>2026-12-18: the full suite for launch (56): getting started, Puzzles (areas, stars), big streams, ways of winning,
    /// mishaps, viewers and actions, streamers, and every mode. The store ids are the ids in capitals.</para>
    /// </summary>
    public sealed class AchievementLibrary : ScriptableObject
    {
        public const string ResourceName = "AchievementLibrary";

        // The first achievements' ids (unlock conditions refer to these).
        public const string FirstSinglePlayer = "first_single_player";
        public const string FirstMultiplayer = "first_multiplayer";
        public const string FirstEndless = "first_endless";
        public const string FirstStreamerUnlock = "first_streamer_unlock";
        public const string FirstEmoteUnlock = "first_emote_unlock";
        // Puzzles (2026-12-05).
        public const string TutorialComplete = "tutorial_complete";
        public const string AllPuzzles = "all_puzzles";
        // 2026-12-05 (second batch): unlocks Ludwig van Streamhoven online (Soviet Softball, in his slot, since 2026-12-30).
        public const string ThreePuzzles = "three_puzzles";

        [Tooltip("The achievements, in the order the Achievements screen and the tester show them.")]
        public List<AchievementDefinition> achievements = new List<AchievementDefinition>();

        /// <summary>1 = the built-in achievements have their Achievements screen section (2026-12-18).</summary>
        [SerializeField, HideInInspector] int categoryRevision;

        /// <summary>
        /// 1 = Full Roster counts Jinny Tea (2026-12-20: 16 streamers became 17). Only a target still at the old built-in value
        /// moves, so one you set yourself is kept.
        /// </summary>
        [SerializeField, HideInInspector] int targetRevision;

        static AchievementLibrary s_Current;
        static AchievementLibrary s_BuiltInOnly;

        /// <summary>
        /// The library asset, or the built-in suite while it doesn't exist (Build Everything creates it). Achievements added to
        /// the built-in suite after the asset was made join it in memory until Build Everything saves them.
        /// </summary>
        public static AchievementLibrary Current
        {
            get
            {
                if (s_Current != null) return s_Current;
                s_Current = Resources.Load<AchievementLibrary>(ResourceName);
                if (s_Current != null)
                {
                    s_Current.EnsureStarters();
                    return s_Current;
                }
                if (s_BuiltInOnly == null)
                {
                    s_BuiltInOnly = CreateInstance<AchievementLibrary>();
                    s_BuiltInOnly.hideFlags = HideFlags.DontSave;
                    s_BuiltInOnly.EnsureStarters();
                }
                return s_BuiltInOnly;
            }
        }

        /// <summary>Forgets the cached asset (the editor calls this after creating it).</summary>
        public static void ClearCache()
        {
            s_Current = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_Current = null;

        public AchievementDefinition Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (var definition in achievements)
                if (definition != null && definition.id == id) return definition;
            return null;
        }

        /// <summary>
        /// The built-in suite (2026-12-18), in the order the Achievements screen lists it. The first eight are the ones from the
        /// first brief (their ids are kept: unlock conditions name them).
        /// </summary>
        public static List<AchievementDefinition> Starters() => new List<AchievementDefinition>
        {
            // ---------------- Getting started
            Make(AchievementCategory.GettingStarted, FirstSinglePlayer, AchievementStat.SinglePlayerGamesPlayed, 1, "Going Live", "Finish your first single-player game."),
            Make(AchievementCategory.GettingStarted, "first_win", AchievementStat.SinglePlayerWins, 1, "First Paycheck", "Win a single-player season."),
            Make(AchievementCategory.GettingStarted, "wins_10", AchievementStat.SinglePlayerWins, 10, "Content Creator", "Win 10 single-player seasons."),
            Make(AchievementCategory.GettingStarted, "streams_100", AchievementStat.StreamsScored, 100, "Hundred Stream Club", "End 100 streams with a score."),
            Make(AchievementCategory.GettingStarted, "streams_500", AchievementStat.StreamsScored, 500, "No Days Off", "End 500 streams with a score."),

            // ---------------- Puzzles (shown as "Campaign" since 2026-12-30)
            Make(AchievementCategory.Puzzles, TutorialComplete, AchievementStat.TutorialsCompleted, 1, "Stream School", "Finish the Campaign tutorial."),
            Make(AchievementCategory.Puzzles, ThreePuzzles, AchievementStat.PuzzleLevelsCleared, 3, "Hat Trick", "Clear three Campaign levels."),
            Make(AchievementCategory.Puzzles, "area_basement", AchievementStat.PuzzleAreaCleared, 1, "Moving Out", "Clear every level in The Basement.", PuzzleLibrary.BasementId),
            Make(AchievementCategory.Puzzles, "area_studio_apartment", AchievementStat.PuzzleAreaCleared, 1, "Paid the Rent", "Clear every level in The Studio Apartment.", PuzzleLibrary.StudioId),
            Make(AchievementCategory.Puzzles, "area_big_leagues", AchievementStat.PuzzleAreaCleared, 1, "Made It", "Clear every level in The Big Leagues.", PuzzleLibrary.BigLeaguesId),
            Make(AchievementCategory.Puzzles, AllPuzzles, AchievementStat.PuzzleLevelsCleared, 10, "Content Machine", "Clear every Campaign level."),
            Make(AchievementCategory.Puzzles, "stars_15", AchievementStat.PuzzleStars, 15, "Rising Star", "Earn 15 stars in the Campaign."),
            Make(AchievementCategory.Puzzles, "stars_all", AchievementStat.AllPuzzleStars, 1, "Platinum Plaque", "Earn every star in the Campaign."),
            Make(AchievementCategory.Puzzles, "perfect_level", AchievementStat.PerfectPuzzleLevels, 1, "Flawless", "Earn all three stars on a Campaign level."),

            // ---------------- Big streams
            Make(AchievementCategory.BigStreams, "stream_cash_40", AchievementStat.BestStreamCash, 40, "Big Payday", "Earn 40 Cash in one stream."),
            Make(AchievementCategory.BigStreams, "stream_cash_100", AchievementStat.BestStreamCash, 100, "Money Printer", "Earn 100 Cash in one stream."),
            Make(AchievementCategory.BigStreams, "stream_influence_15", AchievementStat.BestStreamInfluence, 15, "Influencer", "Earn 15 Influence in one stream."),
            Make(AchievementCategory.BigStreams, "stream_trophies_5", AchievementStat.BestStreamTrophies, 5, "Trophy Cabinet", "End a stream with 5 Trophy viewers in chat."),
            Make(AchievementCategory.BigStreams, "chat_25", AchievementStat.BestChatSize, 25, "Packed House", "End a stream with 25 viewers in chat."),
            Make(AchievementCategory.BigStreams, "sub_cap_40", AchievementStat.BestSubCap, 40, "Stadium Tour", "Raise your Sub Cap to 40."),
            Make(AchievementCategory.BigStreams, "influence_held_40", AchievementStat.BestInfluenceHeld, 40, "Power Broker", "Have 40 Influence banked at once."),
            Make(AchievementCategory.BigStreams, "streak_8", AchievementStat.BestStreak, 8, "On a Roll", "End 8 streams in a row with a score, none of them failed."),
            Make(AchievementCategory.BigStreams, "streak_15", AchievementStat.BestStreak, 15, "Unstoppable", "End 15 streams in a row with a score, none of them failed."),

            // ---------------- Ways of winning
            Make(AchievementCategory.Winning, "clean_win", AchievementStat.CleanWins, 1, "Terms of Service", "Win a single-player season without being Deplatformed or going Server Down."),
            Make(AchievementCategory.Winning, "fast_win", AchievementStat.FastWins, 1, "Speedrunner", "Win a single-player season by stream 10."),
            Make(AchievementCategory.Winning, "last_stream_win", AchievementStat.LastStreamWins, 1, "Down to the Wire", "Win a season on its last stream."),
            Make(AchievementCategory.Winning, "custom_win", AchievementStat.CustomSetWins, 1, "House Rules", "Win a season with your own Custom Set."),
            Make(AchievementCategory.Winning, "random_streak_3", AchievementStat.BestRandomStreak, 3, "Hot Streak", "Win 3 Random Mix seasons in a row."),
            Make(AchievementCategory.Winning, "streamers_5", AchievementStat.StreamersWonWith, 5, "Versatile", "Win seasons with 5 different streamers."),

            // ---------------- Mishaps
            Make(AchievementCategory.Mishaps, "first_deplatform", AchievementStat.Deplatforms, 1, "Community Guidelines", "Get Deplatformed for the first time."),
            Make(AchievementCategory.Mishaps, "deplatform_25", AchievementStat.Deplatforms, 25, "Repeat Offender", "Get Deplatformed 25 times."),
            Make(AchievementCategory.Mishaps, "first_server_down", AchievementStat.ServerDowns, 1, "Server Meltdown", "Crash the server for the first time."),
            Make(AchievementCategory.Mishaps, "edge_stream", AchievementStat.EdgeStreams, 1, "Living on the Edge", "End a stream with a score one Risk away from being Deplatformed."),
            Make(AchievementCategory.Mishaps, "payroll_problems", AchievementStat.InfluenceShortfalls, 1, "Payroll Problems", "Run short of Influence to pay a stream's fees.", hidden: true),

            // ---------------- Viewers and actions
            Make(AchievementCategory.Viewers, "viewers_100", AchievementStat.ViewersBought, 100, "Big Spender", "Recruit 100 viewers from the shop."),
            Make(AchievementCategory.Viewers, "trophies_25", AchievementStat.TrophyViewersBought, 25, "Trophy Hunter", "Recruit 25 Trophy viewers from the shop."),
            Make(AchievementCategory.Viewers, "actions_200", AchievementStat.ViewerActionsUsed, 200, "Hands-On Host", "Use 200 viewer actions."),
            Make(AchievementCategory.Viewers, "actives_50", AchievementStat.StreamerActivesUsed, 50, "Main Character Energy", "Use your streamer's active 50 times."),
            Make(AchievementCategory.Viewers, "remove_viewer", AchievementStat.ViewersRemoved, 1, "Spring Cleaning", "Remove a viewer from your Audience."),
            Make(AchievementCategory.Viewers, "retirements_10", AchievementStat.EarlyRetirements, 10, "Retirement Plan", "Use Early Retirement 10 times."),
            Make(AchievementCategory.Viewers, "copy_forever", AchievementStat.PermanentCopies, 1, "Ctrl+C, Ctrl+V", "Copy a viewer for good with Copy Pasta."),
            Make(AchievementCategory.Viewers, "kicks_50", AchievementStat.ViewersKicked, 50, "Bouncer", "Have the Mods kick 50 viewers out of chat."),
            Make(AchievementCategory.Viewers, "hype_25", AchievementStat.HypeArrivalScorings, 25, "Hype Squad", "Have Hype Men's guests score on arrival 25 times."),
            Make(AchievementCategory.Viewers, "community_max", AchievementStat.BestCommunitiesMaxed, 1, "Community Pillar", "End a stream with a community at its full bonus."),
            Make(AchievementCategory.Viewers, "communities_6", AchievementStat.BestCommunitiesScored, 6, "Melting Pot", "End a stream with 6 communities scoring at once."),

            // ---------------- Streamers and unlocks
            Make(AchievementCategory.Unlocks, FirstStreamerUnlock, AchievementStat.StreamersUnlocked, 1, "New Talent", "Unlock your first streamer."),
            Make(AchievementCategory.Unlocks, "all_streamers", AchievementStat.StreamersOwned, Core.StreamerCatalog.Roster.Length, "Full Roster", "Unlock every streamer."),
            Make(AchievementCategory.Unlocks, FirstEmoteUnlock, AchievementStat.EmotesUnlocked, 1, "Emote-Only Mode", "Unlock your first emote."),

            // ---------------- Modes
            Make(AchievementCategory.Modes, FirstEndless, AchievementStat.EndlessGamesPlayed, 1, "24/7 Stream", "Finish your first Endless run."),
            Make(AchievementCategory.Modes, "endless_30", AchievementStat.BestEndlessStreams, 30, "Marathon Stream", "Last 30 streams in one Endless run."),
            Make(AchievementCategory.Modes, "endless_50", AchievementStat.BestEndlessStreams, 50, "Forever Live", "Last 50 streams in one Endless run."),
            Make(AchievementCategory.Modes, "versus_win", AchievementStat.VersusWins, 1, "Beat the Algorithm", "Beat the AI in Versus the AI."),
            Make(AchievementCategory.Modes, FirstMultiplayer, AchievementStat.MultiplayerGamesPlayed, 1, "Collab Stream", "Finish your first multiplayer game."),
            Make(AchievementCategory.Modes, "mp_win", AchievementStat.CompetitiveWins, 1, "Top of the Charts", "Win a competitive multiplayer match."),
            Make(AchievementCategory.Modes, "team_win", AchievementStat.TeamWins, 1, "Tag Team", "Win a 2v2 match."),
            Make(AchievementCategory.Modes, "coop_25", AchievementStat.BestCoopStreams, 25, "Better Together", "Last 25 streams in a Co-op Endless run."),
            Make(AchievementCategory.Modes, "auction_win", AchievementStat.AuctionsWon, 1, "Going Once, Going Twice", "Win a hidden auction.", hidden: true),
        };

        static AchievementDefinition Make(AchievementCategory category, string id, AchievementStat stat, int target, string name, string description, string key = "",
            bool hidden = false)
        {
            string storeId = id.ToUpperInvariant();
            return new AchievementDefinition
            {
                id = id,
                category = category,
                stat = stat,
                target = target,
                key = key ?? string.Empty,
                fallbackName = name,
                fallbackDescription = description,
                hidden = hidden,
                platformIds = new PlatformAchievementIds { steam = storeId, epic = storeId },
            };
        }

        /// <summary>Adds any built-in achievement that's missing (by id), in the suite's order. Returns true when something was added.</summary>
        public bool EnsureStarters()
        {
            if (achievements == null) achievements = new List<AchievementDefinition>();
            achievements.RemoveAll(a => a == null);
            bool changed = false;
            var starters = Starters();
            for (int i = 0; i < starters.Count; i++)
            {
                if (Find(starters[i].id) != null) continue;
                // After the built-in achievement before it, so the list keeps the suite's order.
                int after = -1;
                for (int b = i - 1; b >= 0 && after < 0; b--)
                    after = achievements.IndexOf(Find(starters[b].id));
                achievements.Insert(after >= 0 ? after + 1 : Mathf.Min(i, achievements.Count), starters[i]);
                changed = true;
            }
            // Achievements from before 2026-12-18 get their section on the Achievements screen once.
            if (categoryRevision < 1)
            {
                foreach (var starter in starters)
                {
                    var existing = Find(starter.id);
                    if (existing != null && existing.category == AchievementCategory.GettingStarted) existing.category = starter.category;
                }
                categoryRevision = 1;
                changed = true;
            }
            if (targetRevision < 1)
            {
                var roster = Find("all_streamers");
                if (roster != null && roster.target == 16) roster.target = Core.StreamerCatalog.Roster.Length;
                targetRevision = 1;
                changed = true;
            }
            return changed;
        }
    }
}
