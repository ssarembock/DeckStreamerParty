using System;
using System.Collections.Generic;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// What a puzzle level's second or third star asks for (2026-12-09: each level's stars are themed to its idea). Saved as
    /// a number in the Puzzle Library: only append.
    /// </summary>
    public enum PuzzleGoalKind
    {
        /// <summary>No star.</summary>
        None = 0,
        /// <summary>Win on or before stream <see cref="PuzzleGoal.target"/>.</summary>
        WinBy = 1,
        /// <summary>Win without ever being deplatformed.</summary>
        NeverDeplatformed = 2,
        /// <summary>Win without ever going Server Down.</summary>
        NeverServerDown = 3,
        /// <summary>Win without being deplatformed or going Server Down (the old "clean run").</summary>
        CleanRun = 4,
        /// <summary>Have <see cref="PuzzleGoal.target"/> copies of <see cref="PuzzleGoal.viewer"/> in chat when a stream is scored.</summary>
        CopiesInStream = 5,
        /// <summary>One <see cref="PuzzleGoal.viewer"/> card grows to <see cref="PuzzleGoal.target"/> printed Cash.</summary>
        CashReached = 6,
        /// <summary>One <see cref="PuzzleGoal.viewer"/> card grows to <see cref="PuzzleGoal.target"/> printed Influence.</summary>
        InfluenceReached = 7,
        /// <summary>Use Early Retirement <see cref="PuzzleGoal.target"/> times.</summary>
        EarlyRetirements = 8,
        /// <summary>One Millennial card inherits <see cref="PuzzleGoal.target"/> times.</summary>
        SameHeir = 9,
        /// <summary>Score <see cref="PuzzleGoal.target"/> streams with nothing but Lurkers in chat.</summary>
        LurkerStreams = 10,
        /// <summary>The Mods kick <see cref="PuzzleGoal.target"/> viewers out of chat in one stream.</summary>
        KicksInStream = 11,
        /// <summary>Have <see cref="PuzzleGoal.target"/> Influence banked at once.</summary>
        InfluenceHeld = 12,
        /// <summary>Copy Paste <see cref="PuzzleGoal.target"/> viewers for good in one stream.</summary>
        PermanentCopiesInStream = 13,
        /// <summary>Win with no card carrying Risk left in your Audience.</summary>
        NoRiskyAudience = 14,
        /// <summary>
        /// Score a stream with <see cref="PuzzleGoal.community"/> at <see cref="PuzzleGoal.target"/> points (0 = its full
        /// bonus) (2026-12-09, second batch).
        /// </summary>
        CommunityMaxed = 15,
        /// <summary>Win without your Influence ever running short (no salary the bank couldn't pay).</summary>
        NeverShortOfInfluence = 16,
    }

    /// <summary>One star goal of a puzzle level (2026-12-09). It's only checked when the level is won.</summary>
    [Serializable]
    public sealed class PuzzleGoal
    {
        [Tooltip("What the star asks for. None: the level has no such star.")]
        public PuzzleGoalKind kind;
        [Tooltip("The number in the goal: the stream to win by, the copies, the kicks, the Influence...")]
        [Min(0)] public int target;
        [Tooltip("The viewer the goal is about (copies in a stream, a card's growth).")]
        public GuestType viewer;
        [Tooltip("The community the goal is about (Community Maxed).")]
        public Community community = Community.Staff;

        public PuzzleGoal() { }

        public PuzzleGoal(PuzzleGoalKind kind, int target = 0, GuestType viewer = GuestType.LoyalFan)
        {
            this.kind = kind;
            this.target = target;
            this.viewer = viewer;
        }

        /// <summary>A community goal: <paramref name="points"/> 0 = the community's full bonus.</summary>
        public static PuzzleGoal ForCommunity(PuzzleGoalKind kind, Community community, int points = 0) =>
            new PuzzleGoal(kind, points) { community = community };

        public bool IsSet => kind != PuzzleGoalKind.None;

        /// <summary>Community Maxed: the points the goal needs (its target, or the community's full bonus).</summary>
        int PointsNeeded => target > 0 ? target : Mathf.Max(1, Communities.MaxPoints(community));

        /// <summary>The goal was met by this won season.</summary>
        public bool MetBy(PlayerState s)
        {
            if (s == null || s.Phase != GamePhase.Victory) return false;
            int need = Mathf.Max(1, target);
            switch (kind)
            {
                case PuzzleGoalKind.WinBy: return s.WinNight > 0 && s.WinNight <= need;
                case PuzzleGoalKind.NeverDeplatformed: return s.Raids == 0;
                case PuzzleGoalKind.NeverServerDown: return s.FireMarshals == 0;
                case PuzzleGoalKind.CleanRun: return s.Raids == 0 && s.FireMarshals == 0;
                case PuzzleGoalKind.CopiesInStream: return SeasonFeats.Get(s, SeasonFeat.MostCopiesScored, viewer) >= need;
                case PuzzleGoalKind.CashReached: return SeasonFeats.Get(s, SeasonFeat.TopCash, viewer) >= need;
                case PuzzleGoalKind.InfluenceReached: return SeasonFeats.Get(s, SeasonFeat.TopInfluence, viewer) >= need;
                case PuzzleGoalKind.EarlyRetirements: return SeasonFeats.Get(s, SeasonFeat.EarlyRetirements) >= need;
                case PuzzleGoalKind.SameHeir: return SeasonFeats.Get(s, SeasonFeat.MostInheritances) >= need;
                case PuzzleGoalKind.LurkerStreams: return SeasonFeats.Get(s, SeasonFeat.LurkerStreams) >= need;
                case PuzzleGoalKind.KicksInStream: return SeasonFeats.Get(s, SeasonFeat.MostKicks) >= need;
                case PuzzleGoalKind.InfluenceHeld: return SeasonFeats.Get(s, SeasonFeat.MostInfluenceHeld) >= need;
                case PuzzleGoalKind.PermanentCopiesInStream: return SeasonFeats.Get(s, SeasonFeat.MostPermanentCopies) >= need;
                case PuzzleGoalKind.NoRiskyAudience:
                    foreach (var g in s.Rolodex)
                        if (g != null && !g.Temporary && g.BaseInfo.Trouble) return false;
                    return true;
                case PuzzleGoalKind.CommunityMaxed: return SeasonFeats.Get(s, SeasonFeat.MostCommunityPoints, (int)community) >= PointsNeeded;
                case PuzzleGoalKind.NeverShortOfInfluence: return SeasonFeats.Get(s, SeasonFeat.InfluenceShortfalls) == 0;
                default: return false;
            }
        }

        /// <summary>
        /// How far this season has got (for the goal's progress line in the game), or -1 when the goal isn't a count
        /// (win by a stream, never deplatformed...).
        /// </summary>
        public int Progress(PlayerState s)
        {
            if (s == null) return -1;
            switch (kind)
            {
                case PuzzleGoalKind.CopiesInStream: return SeasonFeats.Get(s, SeasonFeat.MostCopiesScored, viewer);
                case PuzzleGoalKind.CashReached: return SeasonFeats.Get(s, SeasonFeat.TopCash, viewer);
                case PuzzleGoalKind.InfluenceReached: return SeasonFeats.Get(s, SeasonFeat.TopInfluence, viewer);
                case PuzzleGoalKind.EarlyRetirements: return SeasonFeats.Get(s, SeasonFeat.EarlyRetirements);
                case PuzzleGoalKind.SameHeir: return SeasonFeats.Get(s, SeasonFeat.MostInheritances);
                case PuzzleGoalKind.LurkerStreams: return SeasonFeats.Get(s, SeasonFeat.LurkerStreams);
                case PuzzleGoalKind.KicksInStream: return SeasonFeats.Get(s, SeasonFeat.MostKicks);
                case PuzzleGoalKind.InfluenceHeld: return SeasonFeats.Get(s, SeasonFeat.MostInfluenceHeld);
                case PuzzleGoalKind.PermanentCopiesInStream: return SeasonFeats.Get(s, SeasonFeat.MostPermanentCopies);
                case PuzzleGoalKind.CommunityMaxed: return SeasonFeats.Get(s, SeasonFeat.MostCommunityPoints, (int)community);
                default: return -1;
            }
        }

        /// <summary>The goal in words (CSV puzzles.goal_*).</summary>
        public string Describe()
        {
            string name = ViewerName();
            switch (kind)
            {
                case PuzzleGoalKind.WinBy: return Loc.Get("puzzles.goal_fast", "stream", target);
                case PuzzleGoalKind.NeverDeplatformed: return Loc.Get("puzzles.goal_no_deplatform");
                case PuzzleGoalKind.NeverServerDown: return Loc.Get("puzzles.goal_no_server_down");
                case PuzzleGoalKind.CleanRun: return Loc.Get("puzzles.goal_clean");
                case PuzzleGoalKind.CopiesInStream: return Loc.Get("puzzles.goal_copies", "count", target, "viewer", name);
                case PuzzleGoalKind.CashReached: return Loc.Get("puzzles.goal_cash_reached", "count", target, "viewer", name);
                case PuzzleGoalKind.InfluenceReached: return Loc.Get("puzzles.goal_influence_reached", "count", target, "viewer", name);
                case PuzzleGoalKind.EarlyRetirements: return Loc.Get("puzzles.goal_early_retirements", "count", target);
                case PuzzleGoalKind.SameHeir: return Loc.Get("puzzles.goal_same_heir", "count", target);
                case PuzzleGoalKind.LurkerStreams: return Loc.Get("puzzles.goal_lurker_streams", "count", target);
                case PuzzleGoalKind.KicksInStream: return Loc.Get("puzzles.goal_kicks", "count", target);
                case PuzzleGoalKind.InfluenceHeld: return Loc.Get("puzzles.goal_influence_held", "count", target);
                case PuzzleGoalKind.PermanentCopiesInStream: return Loc.Get("puzzles.goal_permanent_copies", "count", target);
                case PuzzleGoalKind.NoRiskyAudience: return Loc.Get("puzzles.goal_no_risky");
                case PuzzleGoalKind.CommunityMaxed:
                    return Loc.Get("puzzles.goal_community_max", "community", CommunityText(),
                        "count", Communities.MembersForPoint(community, PointsNeeded));
                case PuzzleGoalKind.NeverShortOfInfluence: return Loc.Get("puzzles.goal_no_shortfall");
                default: return string.Empty;
            }
        }

        /// <summary>The community's icon and name, in its colour (as the rules texts show communities).</summary>
        string CommunityText() =>
            GameIcons.Tag(community) + " " + GuestVisuals.Colored("<b>" + CommunityVisuals.Name(community) + "</b>", CommunityVisuals.Color(community));

        string ViewerName() => "<b>" + GuestVisuals.DisplayName(viewer) + "</b>";

        /// <summary>Short English text for editor tools.</summary>
        public string Summary()
        {
            switch (kind)
            {
                case PuzzleGoalKind.None: return "-";
                case PuzzleGoalKind.WinBy: return $"Win by stream {target}";
                case PuzzleGoalKind.CopiesInStream: return $"{target} {viewer} in a scored stream";
                case PuzzleGoalKind.CashReached: return $"a {viewer} at {target} Cash";
                case PuzzleGoalKind.InfluenceReached: return $"a {viewer} at {target} Influence";
                case PuzzleGoalKind.CommunityMaxed: return $"{community} at {(target > 0 ? target.ToString() : "full")} points in a scored stream";
                case PuzzleGoalKind.NeverDeplatformed:
                case PuzzleGoalKind.NeverServerDown:
                case PuzzleGoalKind.CleanRun:
                case PuzzleGoalKind.NoRiskyAudience:
                case PuzzleGoalKind.NeverShortOfInfluence:
                    return kind.ToString();
                default: return $"{kind} {target}";
            }
        }
    }

    /// <summary>One level on the Puzzles map (2026-12-05). The level's rules are its character set's; this adds where it sits on
    /// the map, its picture and its star goals.</summary>
    [Serializable]
    public sealed class PuzzleLevel
    {
        [Tooltip("Stable id (lower case, underscores). Saved in players' progress: never change it once players have it.")]
        public string id = "new_level";
        [Tooltip("The character set this level plays (0 Going Live, 9-16 the other puzzle sets, 5 Random Mix, 8 the tutorial's own set).")]
        public int scenarioId;
        [Tooltip("The guided tutorial: the steps explain the game while you play, the level is done when they finish, and it can " +
                 "be skipped. No stars.")]
        public bool tutorial;
        [Tooltip("A bonus level: shown with a star badge on the map. It still unlocks in order like the others.")]
        public bool bonus;
        [Tooltip("Optional picture for the level's card on the map (empty: the set's Trophy viewers' pictures).")]
        public Sprite preview;
        [Tooltip("Optional colour for the level's node and card stripe (unticked: the map's accent colour, or gold for a bonus level).")]
        public OptionalColour colour = new OptionalColour(new Color(1f, 0.42f, 0.71f));
        [Tooltip("Where the level's node sits on the map, from (0, 0) bottom left to (1, 1) top right of the map area.")]
        public Vector2 mapPosition = new Vector2(0.5f, 0.5f);
        [Tooltip("The second star (the first is always: win the level). Checked when the level is won.")]
        public PuzzleGoal secondStar = new PuzzleGoal(PuzzleGoalKind.WinBy, 18);
        [Tooltip("The third star. Checked when the level is won.")]
        public PuzzleGoal thirdStar = new PuzzleGoal(PuzzleGoalKind.NeverDeplatformed);
        [Tooltip("The communities the level is about, shown on its map card as the level's combo (one, or two joined by +). " +
                 "Empty: no combo row.")]
        public List<Community> focus = new List<Community>();
        [Tooltip("The level's viewers to spotlight on its map card: 3, 6 or 9 (they should be in the level's set). The card " +
                 "shows three at a time and swaps in the next three every few seconds, most important first. Up to 9; " +
                 "empty: the set's Trophy viewers.")]
        public List<GuestType> keyViewers = new List<GuestType>();

        /// <summary>The star goal in slot 1 (second star) or 2 (third star); null for slot 0 (winning) or a missing goal.</summary>
        public PuzzleGoal Goal(int slot) => slot == 1 ? secondStar : slot == 2 ? thirdStar : null;

        /// <summary>The level's short map-card text (CSV puzzles.blurb.&lt;id&gt;), or its set's description for a level you added.</summary>
        public string Blurb()
        {
            string key = "puzzles.blurb." + id;
            if (Loc.Has(key)) return Loc.Get(key);
            return tutorial ? Loc.Get("puzzles.tutorial_desc") : ContentText.ScenarioDescription(scenarioId);
        }
    }

    /// <summary>
    /// The Puzzles levels in order (Resources/PuzzleLibrary.asset, made by Deck Party > Setup > Build Everything, or the Progression
    /// Tester's Select Puzzle Library button). With no asset the built-in list below is used. Each level unlocks when the one before
    /// it is done (unless <see cref="lockProgression"/> is off); the Progression Tester can unlock everything for testing.
    /// </summary>
    public sealed class PuzzleLibrary : ScriptableObject
    {
        public const string ResourceName = "PuzzleLibrary";

        public const string TutorialId = "tutorial";

        /// <summary>A season started from the map's Free Play (a set that isn't a level): it still goes back to the map.</summary>
        public const string FreePlayId = "free_play";

        /// <summary>
        /// The built-in levels' revision (2026-12-09: 2, the nine-level rework with themed stars; 3, the same day's second
        /// batch: Corporate Synergy before Copy That, the map spread wider, each level's combo and key viewers; 4, the third
        /// batch: 3, 6 or 9 key viewers per level). An asset from before 3 is replaced by the built-in levels; a revision-3
        /// asset only gets the longer key viewer lists (<see cref="UpgradeKeyViewers"/>). Build Everything does it; until
        /// then the game uses the built-in list.
        /// </summary>
        public const int CurrentRevision = 4;

        [Tooltip("Levels unlock one at a time: each needs the one before it done. Untick to open every level (the stars still count).")]
        public bool lockProgression = true;

        [Tooltip("The levels in the order they're played (the map's path runs through them in this order).")]
        public List<PuzzleLevel> levels = new List<PuzzleLevel>();

        [HideInInspector] public int revision;

        static PuzzleLibrary s_Current;
        static PuzzleLibrary s_BuiltInOnly;

        /// <summary>The library asset, or the built-in levels while it doesn't exist (or is from before the current revision).</summary>
        public static PuzzleLibrary Current
        {
            get
            {
                if (s_Current != null && s_Current.levels != null && s_Current.levels.Count > 0) return s_Current;
                var loaded = Resources.Load<PuzzleLibrary>(ResourceName);
                if (loaded != null && loaded.levels != null && loaded.levels.Count > 0 && loaded.revision >= CurrentRevision) return s_Current = loaded;
                // No asset, an empty one, or a stale one: the built-in levels, so the map always has something to show.
                if (s_BuiltInOnly == null)
                {
                    s_BuiltInOnly = CreateInstance<PuzzleLibrary>();
                    s_BuiltInOnly.hideFlags = HideFlags.DontSave;
                    s_BuiltInOnly.levels = Defaults();
                    s_BuiltInOnly.revision = CurrentRevision;
                }
                if (loaded != null) s_BuiltInOnly.lockProgression = loaded.lockProgression;
                return s_BuiltInOnly;
            }
        }

        /// <summary>Forgets the cached asset (the editor calls this after creating or editing it).</summary>
        public static void ClearCache() => s_Current = null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_Current = null;

        public int Count => levels.Count;

        public PuzzleLevel At(int index) => index >= 0 && index < levels.Count ? levels[index] : null;

        public int IndexOf(string id)
        {
            for (int i = 0; i < levels.Count; i++)
                if (levels[i] != null && levels[i].id == id) return i;
            return -1;
        }

        /// <summary>The first level that plays this character set, or -1.</summary>
        public int IndexOfScenario(int scenarioId)
        {
            for (int i = 0; i < levels.Count; i++)
                if (levels[i] != null && levels[i].scenarioId == scenarioId) return i;
            return -1;
        }

        /// <summary>
        /// The built-in levels (2026-12-09): the tutorial, the nine puzzle sets in order (Corporate Synergy, the Staff level,
        /// second to last), then Random Mix as the bonus level. The map snakes from the bottom left up to the top: three rows
        /// joined at the ends, spread over the whole map area (the top row stays low enough for the marker to clear the title).
        /// Each level names its combo (the communities it's about) and its key viewers for the map card: 3 for the small,
        /// focused levels (the tutorial, Going Live, Exchange Programme), 6 for most, 9 for Corporate Synergy (the whole
        /// department). The card shows them three at a time, the first three first.
        /// </summary>
        public static List<PuzzleLevel> Defaults() => new List<PuzzleLevel>
        {
            Level(TutorialId, ScenarioCatalog.TutorialScenarioId, new Vector2(0.03f, 0.08f), new Color(0.24f, 0.86f, 0.85f), null, null,
                Focus(Community.CoreFanbase), Viewers(GuestType.ChatAdmin, GuestType.Normie, GuestType.PrecociousYouth), tutorial: true),
            // 1 The starter: win quickly, and stay on the platform.
            Level("going_live", ScenarioCatalog.GoingLiveScenarioId, new Vector2(0.26f, 0.16f), new Color(0.42f, 0.89f, 0.55f),
                new PuzzleGoal(PuzzleGoalKind.WinBy, 20), new PuzzleGoal(PuzzleGoalKind.NeverDeplatformed),
                Focus(Community.CoreFanbase), Viewers(GuestType.Whale, GuestType.DieHardFan, GuestType.InternetStarpower)),
            // 2 Hype Men fill the chat: never go over the Sub Cap.
            Level("hype_train", ScenarioCatalog.HypeTrainScenarioId, new Vector2(0.50f, 0.08f), new Color(1f, 0.31f, 0.55f),
                new PuzzleGoal(PuzzleGoalKind.WinBy, 18), new PuzzleGoal(PuzzleGoalKind.NeverServerDown),
                Focus(Community.HypeMen), Viewers(GuestType.GenerousDonator, GuestType.OnlineJournalist, GuestType.Evangelist,
                    GuestType.TabloidReporter, GuestType.BiggerStar, GuestType.Normie)),
            // 3 Group cards: the whole flock in one scored stream (5 is each card's copy limit).
            Level("birds_of_a_feather", ScenarioCatalog.BirdsOfAFeatherScenarioId, new Vector2(0.74f, 0.16f), new Color(0.98f, 0.62f, 0.86f),
                new PuzzleGoal(PuzzleGoalKind.CopiesInStream, GameRules.GroupCardMaxCopies, GuestType.DancingJen),
                new PuzzleGoal(PuzzleGoalKind.CopiesInStream, GameRules.GroupCardMaxCopies, GuestType.CryptoEnthusiast),
                Focus(Community.Millennial, Community.Voyeurs), Viewers(GuestType.DancingJen, GuestType.CryptoEnthusiast, GuestType.CybersecurityEngineer,
                    GuestType.SocialMediaManager, GuestType.DataBroker, GuestType.MainstreamCelebrity)),
            // 4 Entrance growth to the cap (9).
            Level("revolving_door", ScenarioCatalog.RevolvingDoorScenarioId, new Vector2(0.97f, 0.44f), new Color(0.36f, 0.6f, 1f),
                new PuzzleGoal(PuzzleGoalKind.CashReached, GameRules.PermanentInfluenceCap, GuestType.GenZWithJob),
                new PuzzleGoal(PuzzleGoalKind.InfluenceReached, GameRules.PermanentInfluenceCap, GuestType.BingeBunny),
                Focus(Community.GenZ, Community.Gatekeepers), Viewers(GuestType.GenZWithJob, GuestType.BingeBunny, GuestType.PrManager,
                    GuestType.DistraughtCat, GuestType.JuniorPrManager, GuestType.PrecociousYouth)),
            // 5 Boomers retire, one Millennial inherits again and again.
            Level("generational_trauma", ScenarioCatalog.GenerationalTraumaScenarioId, new Vector2(0.73f, 0.52f), new Color(1f, 0.6f, 0.2f),
                new PuzzleGoal(PuzzleGoalKind.EarlyRetirements, 3), new PuzzleGoal(PuzzleGoalKind.SameHeir, 3),
                Focus(Community.Boomer, Community.Millennial), Viewers(GuestType.BigBoomer, GuestType.LegacyMediaMogul, GuestType.SeniorMarketingManager,
                    GuestType.BoomerTroll, GuestType.BillionaireIsolationist, GuestType.CryptoEnthusiast)),
            // 6 Lurkers-only streams, and the Mods clearing the room.
            Level("ghost_town", ScenarioCatalog.GhostTownScenarioId, new Vector2(0.49f, 0.44f), new Color(0.55f, 0.95f, 0.78f),
                new PuzzleGoal(PuzzleGoalKind.LurkerStreams, 2), new PuzzleGoal(PuzzleGoalKind.KicksInStream, 5),
                Focus(Community.Lurkers, Community.Mods), Viewers(GuestType.ForeverAlone, GuestType.TerminallyOnline, GuestType.ChatAdmin,
                    GuestType.BotDetector, GuestType.TechAdmin, GuestType.PlatformOwner)),
            // 7 Influence from Cash: hold a pile of it.
            Level("exchange_programme", ScenarioCatalog.ExchangeProgrammeScenarioId, new Vector2(0.25f, 0.52f), new Color(0.73f, 0.55f, 1f),
                new PuzzleGoal(PuzzleGoalKind.WinBy, 18), new PuzzleGoal(PuzzleGoalKind.InfluenceHeld, 20),
                Focus(Community.Trolls), Viewers(GuestType.BurnerAccount, GuestType.DegenDog, GuestType.Whale)),
            // 8 Staff (2026-12-09, second batch): the whole department at once, and never miss payroll.
            Level("corporate_synergy", ScenarioCatalog.CorporateSynergyScenarioId, new Vector2(0.03f, 0.76f), new Color(0.72f, 0.88f, 0.3f),
                PuzzleGoal.ForCommunity(PuzzleGoalKind.CommunityMaxed, Community.Staff), new PuzzleGoal(PuzzleGoalKind.NeverShortOfInfluence),
                Focus(Community.Staff, Community.HypeMen), Viewers(GuestType.Producer, GuestType.AccountManager, GuestType.ChatArbitrator,
                    GuestType.ClippoTheClanker, GuestType.MarketingManager, GuestType.ChatAdmin,
                    GuestType.JuniorPrManager, GuestType.SeniorMarketingManager, GuestType.InfluentialTroll)),
            // 9 Copy Pasta for good, and the Trophy shortcut it gives.
            Level("copy_that", ScenarioCatalog.CopyThatScenarioId, new Vector2(0.33f, 0.88f), new Color(0.98f, 0.86f, 0.36f),
                new PuzzleGoal(PuzzleGoalKind.PermanentCopiesInStream, 3), new PuzzleGoal(PuzzleGoalKind.WinBy, 14),
                Focus(Community.CopyPasta), Viewers(GuestType.ParodyAccount, GuestType.ClipReuploader, GuestType.BiggerStar,
                    GuestType.PrecociousYouth, GuestType.InternetStarpower, GuestType.Whale)),
            // 10 Bonus: a fresh set every time; win fast, and with a clean Audience. No combo or key viewers: who knows?
            Level("random_mix", ScenarioCatalog.RandomScenarioId, new Vector2(0.64f, 0.82f), new Color(1f, 0.79f, 0.29f),
                new PuzzleGoal(PuzzleGoalKind.WinBy, 16), new PuzzleGoal(PuzzleGoalKind.NoRiskyAudience), null, null, bonus: true),
        };

        static List<Community> Focus(params Community[] communities) => new List<Community>(communities);

        static List<GuestType> Viewers(params GuestType[] viewers) => new List<GuestType>(viewers);

        static PuzzleLevel Level(string id, int scenario, Vector2 position, Color colour, PuzzleGoal second, PuzzleGoal third,
            List<Community> focus, List<GuestType> keyViewers, bool tutorial = false, bool bonus = false) => new PuzzleLevel
        {
            id = id,
            scenarioId = scenario,
            tutorial = tutorial,
            bonus = bonus,
            mapPosition = position,
            colour = new OptionalColour(colour, true),
            secondStar = second ?? new PuzzleGoal(PuzzleGoalKind.None),
            thirdStar = third ?? new PuzzleGoal(PuzzleGoalKind.None),
            focus = focus ?? new List<Community>(),
            keyViewers = keyViewers ?? new List<GuestType>(),
        };

        /// <summary>
        /// Brings a revision-3 library up to date without resetting it (2026-12-09, third batch): a level's key viewers grow
        /// to the built-in 3, 6 or 9 when they're still the built-in list from revision 3 (or the start of the new one); a
        /// list you changed stays, and so does everything else. Returns how many levels changed.
        /// </summary>
        public int UpgradeKeyViewers()
        {
            int changed = 0;
            var builtIn = Defaults();
            foreach (var level in levels)
            {
                if (level == null) continue;
                var own = builtIn.Find(d => d != null && d.id == level.id);
                if (own == null || own.keyViewers == null) continue;
                var mine = level.keyViewers ?? new List<GuestType>();
                bool start = mine.Count < own.keyViewers.Count;
                for (int i = 0; start && i < mine.Count; i++) start = mine[i] == own.keyViewers[i];
                if (!start) continue;
                level.keyViewers = new List<GuestType>(own.keyViewers);
                changed++;
            }
            revision = CurrentRevision;
            return changed;
        }

        /// <summary>Puts the built-in levels back (the editor's reset button, and a library from before <see cref="CurrentRevision"/>).</summary>
        public void ResetToDefaults()
        {
            lockProgression = true;
            // Pictures the user gave a level that's still there are kept.
            var pictures = new Dictionary<string, Sprite>();
            if (levels != null)
                foreach (var level in levels)
                    if (level != null && level.preview != null && !string.IsNullOrEmpty(level.id)) pictures[level.id] = level.preview;
            levels = Defaults();
            foreach (var level in levels)
                if (pictures.TryGetValue(level.id, out var picture)) level.preview = picture;
            revision = CurrentRevision;
        }
    }
}
