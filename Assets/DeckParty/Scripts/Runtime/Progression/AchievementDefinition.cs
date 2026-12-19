using System;
using DeckParty.Platforms;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// What the game counts for achievements. An achievement unlocks when its stat reaches its target. Values are saved
    /// by name in the player's progress, so only ever append (and never rename) entries.
    /// </summary>
    public enum AchievementStat
    {
        None = 0,
        /// <summary>Single-player games finished (puzzles, Endless, Versus the AI): the season reached its end screen.</summary>
        SinglePlayerGamesPlayed = 1,
        /// <summary>Multiplayer games finished (online or couch): your season reached its end screen.</summary>
        MultiplayerGamesPlayed = 2,
        /// <summary>Endless runs finished (solo Endless or co-op Endless).</summary>
        EndlessGamesPlayed = 3,
        /// <summary>Streamers unlocked (a locked streamer's unlock condition was met).</summary>
        StreamersUnlocked = 4,
        /// <summary>Emotes unlocked (a locked emote's unlock condition was met).</summary>
        EmotesUnlocked = 5,
        /// <summary>Puzzles levels done (2026-12-05; the tutorial isn't counted): set to the number done, never lowered by play.</summary>
        PuzzleLevelsCleared = 6,
        /// <summary>The Puzzles tutorial finished (1 once it has been).</summary>
        TutorialsCompleted = 7,

        // ---- 2026-12-18: the full suite. "Best" counters keep the best ever; the others add up over every game. ----
        /// <summary>Single-player seasons won (Puzzles, Free Play, Versus the AI; not the tutorial or Endless).</summary>
        SinglePlayerWins = 8,
        /// <summary>Streams scored (any mode; your own streams).</summary>
        StreamsScored = 9,
        /// <summary>Best: the most Cash one stream earned.</summary>
        BestStreamCash = 10,
        /// <summary>Best: the most Influence one stream earned.</summary>
        BestStreamInfluence = 11,
        /// <summary>Best: the most Trophy viewers in chat when a stream was scored.</summary>
        BestStreamTrophies = 12,
        /// <summary>Streams that ended Deplatformed.</summary>
        Deplatforms = 13,
        /// <summary>Streams that ended Server Down.</summary>
        ServerDowns = 14,
        /// <summary>Viewers recruited from the shop.</summary>
        ViewersBought = 15,
        /// <summary>Trophy viewers recruited from the shop.</summary>
        TrophyViewersBought = 16,
        /// <summary>Viewer actions used.</summary>
        ViewerActionsUsed = 17,
        /// <summary>Streamer actives used.</summary>
        StreamerActivesUsed = 18,
        /// <summary>Viewers taken out with Remove a Viewer.</summary>
        ViewersRemoved = 19,
        /// <summary>Boomers' Early Retirements used.</summary>
        EarlyRetirements = 20,
        /// <summary>Copy Pastes made for good.</summary>
        PermanentCopies = 21,
        /// <summary>Viewers the Mods kicked out of chat.</summary>
        ViewersKicked = 22,
        /// <summary>Times a Hype Man's guest scored on arrival.</summary>
        HypeArrivalScorings = 23,
        /// <summary>Best: the highest Sub Cap reached.</summary>
        BestSubCap = 24,
        /// <summary>Best: the most Influence banked at once.</summary>
        BestInfluenceHeld = 25,
        /// <summary>Best: the most streams scored in a row.</summary>
        BestStreak = 26,
        /// <summary>Best: the most streams one solo Endless run lasted.</summary>
        BestEndlessStreams = 27,
        /// <summary>Versus the AI seasons won.</summary>
        VersusWins = 28,
        /// <summary>Competitive multiplayer matches won (online, couch).</summary>
        CompetitiveWins = 29,
        /// <summary>2v2 matches won.</summary>
        TeamWins = 30,
        /// <summary>Best: the most streams one Co-op Endless run lasted.</summary>
        BestCoopStreams = 31,
        /// <summary>Seasons won with a Custom Set.</summary>
        CustomSetWins = 32,
        /// <summary>Best: the longest Random Mix win streak.</summary>
        BestRandomStreak = 33,
        /// <summary>Single-player seasons won without being deplatformed or going Server Down.</summary>
        CleanWins = 34,
        /// <summary>Single-player seasons won by stream 10.</summary>
        FastWins = 35,
        /// <summary>Seasons won on their last stream.</summary>
        LastStreamWins = 36,
        /// <summary>Best: Puzzles stars earned.</summary>
        PuzzleStars = 37,
        /// <summary>Best: Puzzles levels with every star.</summary>
        PerfectPuzzleLevels = 38,
        /// <summary>Per Puzzles area (key = the area's id): 1 once every level in it is done.</summary>
        PuzzleAreaCleared = 39,
        /// <summary>Different streamers you've won a season with.</summary>
        StreamersWonWith = 40,
        /// <summary>Best: streams scored one Risk away from being deplatformed, in one season.</summary>
        EdgeStreams = 41,
        /// <summary>Times a stream's Influence costs were more than the bank held.</summary>
        InfluenceShortfalls = 42,
        /// <summary>Best: the most communities at their full bonus in one scored stream.</summary>
        BestCommunitiesMaxed = 43,
        /// <summary>Best: the most communities scoring in one scored stream.</summary>
        BestCommunitiesScored = 44,
        /// <summary>Best: the most viewers in chat when a stream was scored.</summary>
        BestChatSize = 45,
        /// <summary>Hidden auctions won.</summary>
        AuctionsWon = 46,
        /// <summary>Streamers you can play in single player (worked out from the unlocks, not counted).</summary>
        StreamersOwned = 47,
        /// <summary>1 once every star on the Puzzles map is earned (worked out from the Puzzle Library, whatever its levels).</summary>
        AllPuzzleStars = 48,
    }

    /// <summary>The sections of the Achievements screen (2026-12-18). Stored by number: only append.</summary>
    public enum AchievementCategory
    {
        GettingStarted = 0,
        Puzzles = 1,
        BigStreams = 2,
        Winning = 3,
        Mishaps = 4,
        Viewers = 5,
        Unlocks = 6,
        Modes = 7,
    }

    /// <summary>
    /// One achievement: the game's own record (it works with no store at all), and the ids it has on each store so the
    /// unlock is passed on to Steam, Epic and later platforms. Names and descriptions come from the strings CSV
    /// (achievement.&lt;id&gt;.name / .desc); the fallbacks here are used until those rows exist.
    /// </summary>
    [Serializable]
    public sealed class AchievementDefinition
    {
        [Tooltip("Stable id (lower case, underscores). Saved in players' progress and used by unlock conditions: never change it once players have it.")]
        public string id = "new_achievement";

        [Tooltip("What's counted.")]
        public AchievementStat stat = AchievementStat.SinglePlayerGamesPlayed;

        [Tooltip("The count that unlocks it (1 = the first time).")]
        [Min(1)] public int target = 1;

        [Tooltip("The section it's listed under on the Achievements screen.")]
        public AchievementCategory category = AchievementCategory.GettingStarted;

        [Tooltip("For stats kept per thing (Puzzle Area Cleared): which one (a Puzzles area's id, e.g. \"basement\"). Empty for the rest.")]
        public string key = "";

        [Tooltip("Shown in the game until the strings CSV has achievement.<id>.name.")]
        public string fallbackName = "New Achievement";

        [Tooltip("Shown in the game until the strings CSV has achievement.<id>.desc.")]
        [TextArea(1, 3)] public string fallbackDescription = "";

        [Tooltip("Old optional icon. Since 2026-12-18 the icons are set in UI Skin > Achievements (this one is only used when " +
                 "the UI Skin has none for it). The stores use their own, uploaded to their sites.")]
        public Sprite icon;

        [Tooltip("Hide the description until it's unlocked (a secret achievement).")]
        public bool hidden;

        [Tooltip("Its id on each store. Empty = the store doesn't have it (nothing is sent there).")]
        public PlatformAchievementIds platformIds = new PlatformAchievementIds();

        public AchievementDefinition Copy()
        {
            var copy = (AchievementDefinition)MemberwiseClone();
            copy.platformIds = platformIds != null ? platformIds.Copy() : new PlatformAchievementIds();
            return copy;
        }
    }

    /// <summary>
    /// An achievement's id on each store (its API name on Steam, its achievement id in the Epic Developer Portal...).
    /// Steam and Epic are wired up; the others are placeholders for when those platforms are added.
    /// </summary>
    [Serializable]
    public sealed class PlatformAchievementIds
    {
        [Tooltip("API Name in Steamworks (App Admin > Stats & Achievements).")]
        public string steam = "";
        [Tooltip("Achievement Id in the Epic Developer Portal (Game Services > Achievements).")]
        public string epic = "";

        [Header("Placeholders (platforms not built yet)")]
        public string xbox = "";
        public string playStation = "";
        public string nintendoSwitch = "";
        public string appleGameCenter = "";
        public string googlePlayGames = "";

        /// <summary>The id on this platform, or "" when it has none.</summary>
        public string For(OnlinePlatformKind kind)
        {
            switch (kind)
            {
                case OnlinePlatformKind.Steam: return steam ?? string.Empty;
                case OnlinePlatformKind.Epic: return epic ?? string.Empty;
                case OnlinePlatformKind.Xbox: return xbox ?? string.Empty;
                case OnlinePlatformKind.PlayStation: return playStation ?? string.Empty;
                case OnlinePlatformKind.NintendoSwitch: return nintendoSwitch ?? string.Empty;
                case OnlinePlatformKind.AppleGameCenter: return appleGameCenter ?? string.Empty;
                case OnlinePlatformKind.GooglePlayGames: return googlePlayGames ?? string.Empty;
                default: return string.Empty;
            }
        }

        public PlatformAchievementIds Copy() => (PlatformAchievementIds)MemberwiseClone();
    }

    /// <summary>
    /// Marks a string field as an achievement id: the Inspector shows a dropdown of the achievements (plus None).
    /// Used for unlock conditions (Game Database > Streamers, Emotes).
    /// </summary>
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class AchievementIdAttribute : PropertyAttribute
    {
        /// <summary>The label for "no condition".</summary>
        public readonly string noneLabel;

        public AchievementIdAttribute(string noneLabel = "None (unlocked from the start)") => this.noneLabel = noneLabel;
    }
}
