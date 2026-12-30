using System;
using System.Collections.Generic;
using DeckParty.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace DeckParty
{
    [Serializable]
    public sealed class GuestArt
    {
        [HideInInspector] public string name;
        /// <summary>Stable id (the GuestType name). Entries are matched by this, so renaming or translating a viewer never moves art.</summary>
        [HideInInspector] public string key;
        public GuestType type;
        [Tooltip("Character portrait from your sprite sheet. Leave empty for the coloured placeholder. Always used as the fallback.")]
        public Sprite portrait;
        [Tooltip("Head-only picture for the round chat avatar (stream chat and the waiting-viewer panel). It fills the circle. " +
                 "Leave empty to show the portrait zoomed in on the head (Avatar Zoom / Avatar Offset).")]
        public Sprite avatar;
        [Tooltip("Without an Avatar sprite: how far the portrait is zoomed inside the chat circle (1 = whole portrait).")]
        [Range(1f, 4f)] public float avatarZoom = 1.8f;
        [Tooltip("Without an Avatar sprite: where the portrait sits in the circle, in circle widths (negative y moves it down, showing the top of the portrait).")]
        public Vector2 avatarOffset = new Vector2(0f, -0.32f);
        [Tooltip("Placeholder / accent colour. Alpha 0 = use the colour of the viewer's first community.")]
        public Color tint = new Color(1f, 1f, 1f, 0f);
        [Tooltip("The viewer's communities (none, one or several). Every different viewer in chat from a community gives it a point; " +
                 "points give the community's bonus. Starts from the built-in defaults.")]
        public CommunityMask communities;

        [Header("Animation (optional, overrides the portrait)")]
        [Tooltip("Your animated character prefab (rigged PSB or sprite-swap). Rendered onto the card by the portrait stage.")]
        public GameObject characterPrefab;
        [Tooltip("Drives the prefab (overrides its own controller). With no prefab, it animates a sprite renderer showing the portrait. " +
                 "States: Idle, Idle_Pre_Active, Active, Idle_Post_Active, Score, optional Enter/Exit/Hit/Celebrate.")]
        public RuntimeAnimatorController animatorController;
        [Tooltip("Zoom applied after the character is fitted to the card (1 = fit).")]
        [Range(0.3f, 3f)] public float framingZoom = 1f;
        [Tooltip("Offset after fitting, in fractions of the card portrait (x right, y up).")]
        public Vector2 framingOffset;

        /// <summary>Legacy rename field (now done through the localization CSV). Kept so old databases still load.</summary>
        [HideInInspector] public string displayNameOverride;

        public bool IsAnimated => characterPrefab != null || animatorController != null;
    }

    /// <summary>Art for one streamer (the character a player picks on the Select Your Streamer screen).</summary>
    [Serializable]
    public sealed class StreamerArt
    {
        [HideInInspector] public string name;
        public StreamerType type;
        [Tooltip("Select-screen, shop and facecam portrait. Leave empty for the coloured placeholder.")]
        public Sprite portrait;
        [Tooltip("Optional animated character. States: Idle, Select (picked on the select screen), Anxious (one Deplatform Risk from being deplatformed), " +
                 "optional Hit (deplatformed or Server Down) and Celebrate (a stream ends well), both played in the facecam.")]
        public GameObject characterPrefab;
        [Tooltip("Optional controller for the prefab (or for the portrait on its own).")]
        public RuntimeAnimatorController animatorController;
        [Tooltip("The satirical platform they stream on: picks the animated logo at the top-left of the stream and shop (nothing else changes).")]
        public StreamPlatform platform;
        /// <summary>Set once the streamer's built-in platform has been filled in, so your choice is kept afterwards.</summary>
        [HideInInspector] public bool platformSeeded;
        [Tooltip("The stream setup (background) shown while this streamer is live.")]
        public VenueDefinition venue;
        [Tooltip("Accent colour. Alpha 0 = use the built-in colour.")]
        public Color color = new Color(1f, 1f, 1f, 0f);
        [Tooltip("Lines shown under the streamer on the select screen. One is picked at random each time they're highlighted. " +
                 "They show exactly as typed in every language (the original catchphrase stays translated while its text is unchanged).")]
        [TextArea(1, 3)] public List<string> quotes = new List<string>();
        /// <summary>Set once the original catchphrase has been copied into <see cref="quotes"/>, so deleting it stays deleted.</summary>
        [HideInInspector] public bool quotesSeeded;

        [Tooltip("The achievement that unlocks this streamer. None = unlocked from the start. Locked streamers show on the select " +
                 "screen with what unlocks them, and can't be picked (Random never lands on them).")]
        [AchievementId] public string unlockAchievement = "";
        /// <summary>Set once the built-in condition (Unlocks.DefaultStreamerCondition) has been copied in, so your choice is kept afterwards.</summary>
        [HideInInspector] public bool unlockSeeded;

        public bool IsAnimated => characterPrefab != null || animatorController != null;
    }

    [Serializable]
    public sealed class EvolvingStage
    {
        public int minCapacity;
        public VenueDefinition venue;
    }

    /// <summary>The icon for one viewer community: on cards, shop tiles, tooltips, text and the Community Beats chips.</summary>
    [Serializable]
    public sealed class CommunityIcon
    {
        [HideInInspector] public string name;
        public Community community;
        [Tooltip("Small square icon for this community (it also appears inside text, so keep it readable at ~24 px). Leave empty for the built-in badge.")]
        public Sprite icon;
    }

    /// <summary>Old: the icon for one character group (groups were replaced by communities; kept so old databases load).</summary>
    [Serializable]
    public sealed class GroupIcon
    {
        [HideInInspector] public string name;
        public GuestCategory group;
        [Tooltip("Small square icon for this group. Leave empty to show no icon.")]
        public Sprite icon;
    }

    /// <summary>
    /// Emojis that float up from the viewers in chat. Three moods, picked by how close the stream is to being deplatformed:
    /// calm streams send mostly peaceful ones, tense streams argue, and one Deplatform Risk from the limit they get angry.
    /// Each mood has animated emojis (UI prefabs with their own Animator, e.g. the 90 Animated Emojis 2D pack's
    /// Prefabs/Emojis) and still sprites. Once any animated emoji is set the game uses only the animated lists; the sprites
    /// are the fallback while all three animated lists are empty.
    /// </summary>
    [Serializable]
    public sealed class ViewerEmojiSet
    {
        [Tooltip("Animated happy / peaceful emojis: UI prefabs (RectTransform root, Images and an Animator), such as the ones in " +
                 "90 Animated emojis 2D/Prefabs/Emojis. Not the 'Canvas Emoji' versions, which carry their own Canvas.")]
        public List<GameObject> peacefulAnimated = new List<GameObject>();
        [Tooltip("Animated slightly argumentative emojis (UI prefabs with an Animator).")]
        public List<GameObject> argumentativeAnimated = new List<GameObject>();
        [Tooltip("Animated very angry emojis (UI prefabs with an Animator).")]
        public List<GameObject> angryAnimated = new List<GameObject>();
        [Tooltip("Playback speed of the animated emojis' own animations (1 = as made).")]
        [Range(0.25f, 3f)] public float animationSpeed = 1f;

        [Tooltip("Still happy / peaceful emojis. Only used while every animated list is empty. Slice your sprite sheet, select all the slices and drag them onto this list.")]
        public List<Sprite> peaceful = new List<Sprite>();
        [Tooltip("Still slightly argumentative emojis (only used while every animated list is empty).")]
        public List<Sprite> argumentative = new List<Sprite>();
        [Tooltip("Still very angry emojis (only used while every animated list is empty).")]
        public List<Sprite> angry = new List<Sprite>();

        [Header("Timing (seconds between emojis across the whole chat)")]
        [Tooltip("No Deplatform Risk.")]
        [Range(0.3f, 10f)] public float calmInterval = 3.2f;
        [Tooltip("Some Deplatform Risk.")]
        [Range(0.2f, 10f)] public float tenseInterval = 1.8f;
        [Tooltip("One Deplatform Risk from the limit.")]
        [Range(0.1f, 10f)] public float heatedInterval = 0.9f;
        [Tooltip("Emoji size in pixels (at 1080p).")]
        [Range(24f, 160f)] public float size = 64f;
        [Tooltip("How far they float up, in pixels.")]
        [Range(20f, 300f)] public float rise = 110f;
        [Tooltip("How long one emoji lasts.")]
        [Range(0.5f, 5f)] public float lifetime = 1.8f;

        /// <summary>True when any animated emoji is set: then only the animated lists are used.</summary>
        public bool HasAnimated => Any(peacefulAnimated) || Any(argumentativeAnimated) || Any(angryAnimated);

        public bool HasArt => HasAnimated || Any(peaceful) || Any(argumentative) || Any(angry);

        /// <summary>The animated list of a mood (0 peaceful, 1 argumentative, 2 angry).</summary>
        public List<GameObject> AnimatedFor(int mood)
        {
            switch (mood)
            {
                case 0: return peacefulAnimated ??= new List<GameObject>();
                case 1: return argumentativeAnimated ??= new List<GameObject>();
                default: return angryAnimated ??= new List<GameObject>();
            }
        }

        /// <summary>The still sprite list of a mood (0 peaceful, 1 argumentative, 2 angry).</summary>
        public List<Sprite> SpritesFor(int mood)
        {
            switch (mood)
            {
                case 0: return peaceful ??= new List<Sprite>();
                case 1: return argumentative ??= new List<Sprite>();
                default: return angry ??= new List<Sprite>();
            }
        }

        static bool Any<T>(List<T> list) where T : UnityEngine.Object
        {
            if (list == null) return false;
            foreach (var item in list)
                if (item != null) return true;
            return false;
        }
    }

    /// <summary>
    /// The one asset that connects your art to the game (Resources/DeckPartyDatabase).
    /// Guest portraits, venues, the UI skin and audio all hang off it.
    /// </summary>
    [CreateAssetMenu(menuName = "Deck Party/Game Database", fileName = "DeckPartyDatabase")]
    public sealed class GameDatabase : ScriptableObject
    {
        public const string ResourcePath = "DeckPartyDatabase";

        public List<GuestArt> guests = new List<GuestArt>();
        public List<StreamerArt> streamers = new List<StreamerArt>();
        public List<VenueDefinition> venues = new List<VenueDefinition>();
        [Tooltip("Venue sequence used by the 'Evolving' option: the house upgrades as capacity grows.")]
        public List<EvolvingStage> evolvingVenue = new List<EvolvingStage>();
        public UISkin skin;
        public AudioLibrary audio;
        [Tooltip("Feel feedbacks, Sprite Shaders Ultimate materials and polish switches (generated by Deck Party > Setup).")]
        public FxLibrary fx;
        [Tooltip("Renders animated characters onto cards (generated by Deck Party > Setup).")]
        public GameObject portraitStage;

        [Tooltip("The images behind the main menu, shown in this order. With none, the background is plain white.")]
        public List<Sprite> mainMenuBackgrounds = new List<Sprite>();
        [Tooltip("How long each image stays before fading into the next.")]
        [Range(2f, 60f)] public float mainMenuBackgroundSeconds = 9f;
        [Tooltip("Darkens the images so the menu's pale text stays readable. 0 shows them untouched.")]
        [Range(0f, 1f)] public float mainMenuBackgroundDim = 0.28f;

        [Header("Stream chat bubble")]
        [Tooltip("The big square chat bubble the viewers sit in during a stream. Give the sprite 9-slice borders in the Sprite Editor so it stretches cleanly.")]
        public Sprite chatBubble;
        [Tooltip("The bubble's tail: a sprite pointing DOWN, drawn on top of the bubble's top edge so the chat seems to come down from the computer in the background. " +
                 "Where it sits along the edge is set per stream setup (Venue > Chat Bubble Tail Position).")]
        public Sprite chatBubbleTail;
        [Tooltip("Tint for the bubble and its tail (white = the sprites' own colours).")]
        public Color chatBubbleTint = Color.white;

        [Header("Viewer emojis (float up from viewers in chat)")]
        public ViewerEmojiSet viewerEmojis = new ViewerEmojiSet();

        [Header("Multiplayer emotes")]
        [Tooltip("One sprite per emote button (slice your emote sheet and drag the slices here, in button order). Pressing one makes it pop up " +
                 "from your avatar on every player's screen. Leave empty to use the built-in text emotes. Up to 16.")]
        public List<Sprite> emotes = new List<Sprite>();

        [Tooltip("Each emote's unlock condition, in the same order as the emotes above (or the built-in text emotes while there are " +
                 "no sprites). None = players have it from the start; an achievement = it's locked until that unlocks.")]
        [AchievementId] public List<string> emoteUnlocks = new List<string>();

        [Header("Stream endings")]
        // 2026-12-08 (user request): no longer shown; Deplatform and Server Down use their text banner. Kept so the art isn't lost.
        [Tooltip("Unused since 2026-12-08 (was shown full-screen when the streamer got deplatformed).")]
        [FormerlySerializedAs("platformBanImage")]
        public Sprite deplatformImage;
        [Tooltip("Unused since 2026-12-08 (was shown full-screen when chat went over the Sub Cap).")]
        public Sprite serverDownImage;

        [Header("Special event: the hidden auction (multiplayer)")]
        [Tooltip("The hidden auction's \"+2 Risk for everyone else\" reward: the picture on the auction card (and on the winner's notice). " +
                 "Empty: the Deplatform Risk icon. Square art works best (it's shown up to 220 px).")]
        public Sprite auctionRiskImage;
        [Tooltip("The hidden auction's \"+2 Shield for you\" reward: the picture on the auction card. Empty: the Shield icon. Square art works best.")]
        public Sprite auctionShieldImage;
        [Tooltip("Optional: a picture at the top of the hidden auction pop-up (a gavel, a banner...). Empty: just the title.")]
        public Sprite auctionBanner;

        [Tooltip("No longer used: the Stream Chat window has no footer picture (its footer band only holds the near-deplatform " +
                 "warning). Kept so a picture you set isn't lost.")]
        [HideInInspector]
        public Sprite chatFooterImage;

        [Header("Viewer communities")]
        [Tooltip("An icon for each community, shown on cards, shop tiles, tooltips, in text and on the Community Beats chips.")]
        public List<CommunityIcon> communityIcons = new List<CommunityIcon>();

        [Header("Platforms (the website look of the stream and shop)")]
        [Tooltip("One entry per satirical platform: the animated logo's sprites, placement, timing and placeholder colours.")]
        public List<PlatformArt> platforms = new List<PlatformArt>();
        [Tooltip("The platform shown when a player has no streamer.")]
        public StreamPlatform noStreamerPlatform = StreamPlatform.Lookout;

        [Header("The Algorithm (2026-12-20)")]
        [Tooltip("The picture on the right of Select Your Streamer when you play alone or together (Puzzles, Endless, Versus the AI " +
                 "and Co-Op Endless): The Algorithm is who you stream against. Empty = a gold \"A\" circle. Drawn at the top of the " +
                 "Streamers section.")]
        public Sprite algorithmPortrait;

        /// <summary>Old character group icons (groups were replaced by communities). Hidden; kept so nothing you assigned is lost.</summary>
        [HideInInspector] public List<GroupIcon> groupIcons = new List<GroupIcon>();

        /// <summary>Set once every viewer's communities have been copied from the built-in defaults; after that your edits rule.</summary>
        [HideInInspector] public bool communitiesSeeded;

        /// <summary>
        /// Which batch of built-in communities this database has taken in. When communities are added to the game, their
        /// default members are merged in once (your edits to the older communities are kept). 0 = seeded before revisions.
        /// </summary>
        [HideInInspector] public int communitiesRevision;

        /// <summary>
        /// 1: the first seven communities. 2: Boomer, Millennial, Zoomer and Armchair Activists. 3: the V4.2 card table (Clout,
        /// Memetics Division and Bots; every roster card takes the table's communities). 4: the V5 card table
        /// (ViewerCardsAndCommunityLogic.xlsx: Gen-Z, Gatekeepers, Hype Men, Mods, Full Stream, Marketers, Voyeurs...; every
        /// roster card takes the table's communities again). 5: the viewer card edits of 2026-11-08 (Crypto Enthusiast and
        /// the new Dancing Jen join the Millennials; only those two cards change, so your other edits are kept). 6: the card edits
        /// of 2026-11-10 (StreamersViewersCommunities.md: six communities retired, several cards moved, Fish / Whale, Degen Dog,
        /// Doomer and Forever Alone back); every roster card takes the new table once. 7: the card edits of 2026-11-16
        /// (StreamersViewersCommunities.md: the old Gatekeepers are Mods, new Gatekeepers, Boomer Troll and the Isolationists,
        /// several cards moved); every roster card takes the new table once. 8: the Lurkers (2026-11-18) are merged into the
        /// cards that have them by default (the Isolationists, Forever Alone, Risky Orbiter and two risky variants); your other
        /// edits are kept. 9: the community updates of 2026-11-18 (Boomers get Early Retirement): every card with an action of
        /// its own leaves the Boomers, and one left in no community joins the Core Fanbase unless it's a Trophy viewer
        /// (<see cref="GuestCatalog.WithoutActionBoomers"/>, run on your edits; nothing else changes). 10: Clippo The Clanker
        /// joins the Boomers (2026-11-19; added to its communities, nothing else changes). 11: every viewer that brings others
        /// into chat as it joins is a Hype Man (2026-11-26: the Marketing Manager was the one missing; added, nothing else changes).
        /// 12: the Data Broker leaves the Staff (2026-12-07; taken off its communities, nothing else changes). 13: the card
        /// moves of 2026-12-08 (Boomers trimmed, Troll Army and Gen-Z grow; <see cref="WithCardMoves2026_12_08"/>, run on your edits). 14: Billionaire Benefactor leaves the Boomers for the Core Fanbase
        /// (2026-12-09; only that card changes). 15: the Producer joins the Hype Men (2026-12-09, second batch: its Shoutout's
        /// viewer scores on arrival; added, nothing else changes).
        /// </summary>
        public const int CommunityDefaultsRevision = 15;

        /// <summary>Which batch of built-in streamer changes this database has taken in (see <see cref="StreamerDefaultsRevision"/>).</summary>
        [HideInInspector] public int streamersRevision;

        /// <summary>
        /// 1 (2026-12-20): Shinobi, Soft Hard Body Man and the Rude Radiologist were replaced by Alcohol Arms, the Black Knight and
        /// the Lipstick Emperor (same slots): their quotes, platform and colour go back to the new built-in ones once. Portraits,
        /// animations and the stream setup link are kept until you assign new ones. 2 (2026-12-30): Ludwig van Streamhoven was
        /// replaced by Soviet Softball (same slot), the same way.
        /// </summary>
        public const int StreamerDefaultsRevision = 2;

        /// <summary>The streamers each revision replaced (their slots take the new streamer's built-in quotes, platform and colour once).</summary>
        static StreamerType[] ReplacedIn(int revision)
        {
            switch (revision)
            {
                case 1: return new[] { StreamerType.AlcoholArms, StreamerType.BlackKnight, StreamerType.LipstickEmperor };
                case 2: return new[] { StreamerType.SovietSoftball };
                default: return System.Array.Empty<StreamerType>();
            }
        }

        /// <summary>Whether a revision's built-in communities replace a roster card's (instead of merging into them).</summary>
        static bool IsRosterTableRevision(int revision) => revision == 3 || revision == 4 || revision == 6 || revision == 7;

        /// <summary>Whether a revision resets this one card to its built-in communities (a revision that edits a few cards).</summary>
        static bool ResetsCard(int revision, GuestType type) =>
            revision == 5 && (type == GuestType.CryptoEnthusiast || type == GuestType.DancingJen);

        static CommunityMask AddedInRevision(int revision)
        {
            switch (revision)
            {
                case 2: return CommunityMask.Boomer | CommunityMask.Millennial | CommunityMask.Zoomer | CommunityMask.ArmchairActivists;
                case 8: return CommunityMask.Lurkers;
                default: return CommunityMask.None;
            }
        }

        /// <summary>
        /// A viewer's communities with the defaults of any communities added since this database was seeded. The V4.2 card
        /// and V5 card tables redefined every roster card's communities, so those take each table once (put-aside cards keep theirs).
        /// </summary>
        CommunityMask WithNewDefaults(GuestArt art)
        {
            var mask = art.communities;
            for (int revision = Math.Max(1, communitiesRevision) + 1; revision <= CommunityDefaultsRevision; revision++)
            {
                if (ResetsCard(revision, art.type))
                {
                    mask = GuestCatalog.DefaultCommunitiesOf(art.type);
                    continue;
                }
                if (revision == 9)
                {
                    mask = GuestCatalog.WithoutActionBoomers(art.type, mask);
                    continue;
                }
                if (revision == 10)
                {
                    if (art.type == GuestType.ClippoTheClanker) mask |= CommunityMask.Boomer;
                    continue;
                }
                if (revision == 11)
                {
                    if (GuestCatalog.BringsOnJoin(art.type)) mask |= CommunityMask.HypeMen;
                    continue;
                }
                if (revision == 12)
                {
                    if (art.type == GuestType.DataBroker) mask &= ~CommunityMask.Staff;
                    continue;
                }
                if (revision == 13)
                {
                    mask = WithCardMoves2026_12_08(art.type, mask);
                    continue;
                }
                if (revision == 14)
                {
                    if (art.type == GuestType.BillionaireBenefactor) mask = (mask & ~CommunityMask.Boomer) | CommunityMask.CoreFanbase;
                    continue;
                }
                if (revision == 15)
                {
                    if (art.type == GuestType.Producer) mask |= CommunityMask.HypeMen;
                    continue;
                }
                if (IsRosterTableRevision(revision))
                {
                    if (GuestCatalog.InRoster(art.type)) mask = GuestCatalog.DefaultCommunitiesOf(art.type);
                    continue;
                }
                mask |= GuestCatalog.DefaultCommunitiesOf(art.type) & AddedInRevision(revision);
            }
            return mask;
        }

        /// <summary>
        /// Revision 13 (2026-12-08): the community moves of that day, applied to your edits (only the named communities change
        /// on each card; Billionaire Benefactor and Internet Starpower take their new communities outright).
        /// </summary>
        static CommunityMask WithCardMoves2026_12_08(GuestType type, CommunityMask mask)
        {
            switch (type)
            {
                case GuestType.MildlyRiskyCollaborator:
                case GuestType.PaidSponsorship:
                    return (mask & ~CommunityMask.Boomer) | CommunityMask.Trolls;
                case GuestType.MainstreamCelebrity:
                    return (mask & ~CommunityMask.Boomer) | CommunityMask.Millennial;
                case GuestType.MasterOfCurrency:
                    return mask & ~CommunityMask.Boomer;
                case GuestType.BillionaireIsolationist:
                case GuestType.BunkerBillionaire:
                    return mask & ~CommunityMask.CoreFanbase;
                case GuestType.Doomer:
                    return (mask & ~CommunityMask.Millennial) | CommunityMask.GenZ;
                case GuestType.HighlyRiskyCollaborator:
                case GuestType.RiskyOrbiter:
                    return mask | CommunityMask.Trolls;
                case GuestType.BingeBunny:
                case GuestType.Affiliate:
                    return mask | CommunityMask.GenZ;
                case GuestType.BillionaireBenefactor:
                case GuestType.InternetStarpower:
                    return GuestCatalog.DefaultCommunitiesOf(type);
                default:
                    return mask;
            }
        }

        static GameDatabase s_Instance;
        static bool s_IsFallback;
        [NonSerialized] Dictionary<GuestType, GuestArt> m_GuestLookup;
        [NonSerialized] Dictionary<StreamerType, StreamerArt> m_StreamerLookup;
        [NonSerialized] List<VenueDefinition> m_RuntimeVenues;

        public static GameDatabase Instance
        {
            get
            {
                if (s_Instance != null && !s_IsFallback) return s_Instance;

                var loaded = Resources.Load<GameDatabase>(ResourcePath);
                if (loaded != null)
                {
                    bool fresh = s_Instance != loaded;
                    s_Instance = loaded;
                    s_IsFallback = false;
                    if (fresh) loaded.ApplyCommunities();
                    return s_Instance;
                }

                if (s_Instance == null)
                {
                    Debug.LogWarning("[DeckParty] Resources/DeckPartyDatabase not found - using built-in placeholders. Run Deck Party > Setup > Build Everything.");
                    s_Instance = CreateInstance<GameDatabase>();
                    s_Instance.hideFlags = HideFlags.DontSave;
                    s_IsFallback = true;
                }
                return s_Instance;
            }
        }

        /// <summary>Forget the cached instance (used by editor tooling after regenerating assets).</summary>
        public static void ResetCache()
        {
            s_Instance = null;
            s_IsFallback = false;
        }

        public bool HasMainMenuBackgrounds => mainMenuBackgrounds.Exists(sprite => sprite != null);

        public IReadOnlyList<VenueDefinition> Venues
        {
            get
            {
                if (venues != null && venues.Count > 0 && venues.TrueForAll(v => v != null)) return venues;
                if (m_RuntimeVenues == null) m_RuntimeVenues = VenuePresets.CreateRuntimeDefaults();
                return m_RuntimeVenues;
            }
        }

        /// <summary>
        /// The art to show for a viewer. A risky variant with no art of its own yet (no portrait, avatar or animation) shows
        /// its original's (Bunker Billionaire shows the Billionaire Isolationist) until you give it some.
        /// </summary>
        public GuestArt GetGuestArt(GuestType type)
        {
            var result = GetGuestArtEntry(type);
            if (HasOwnArt(result) || !GuestCatalog.TryGetVariantOf(type, out var original)) return result;
            var fallback = GetGuestArtEntry(original);
            return fallback ?? result;
        }

        /// <summary>The viewer's own entry, with no fallback (for tools that assign art).</summary>
        public GuestArt GetGuestArtEntry(GuestType type)
        {
            if (m_GuestLookup == null)
            {
                m_GuestLookup = new Dictionary<GuestType, GuestArt>();
                foreach (var art in guests)
                    if (art != null) m_GuestLookup[art.type] = art;
            }
            m_GuestLookup.TryGetValue(type, out var result);
            return result;
        }

        static bool HasOwnArt(GuestArt art) => art != null && (art.portrait != null || art.avatar != null || art.IsAnimated);

        public Sprite GetCommunityIcon(Community community)
        {
            if (communityIcons == null) return null;
            foreach (var entry in communityIcons)
                if (entry != null && entry.community == community) return entry.icon;
            return null;
        }

        /// <summary>The art for a platform, or null when the database has no entry for it (the logo then uses built-in shapes).</summary>
        public PlatformArt GetPlatformArt(StreamPlatform platform)
        {
            if (platforms == null) return null;
            foreach (var entry in platforms)
                if (entry != null && entry.platform == platform) return entry;
            return null;
        }

        /// <summary>One entry per platform, with the built-in colours and placements (art and tuning you change are kept).</summary>
        public void EnsureAllPlatforms()
        {
            if (platforms == null) platforms = new List<PlatformArt>();
            platforms.RemoveAll(p => p == null || !Enum.IsDefined(typeof(StreamPlatform), p.platform));
            foreach (StreamPlatform platform in Enum.GetValues(typeof(StreamPlatform)))
            {
                var entry = platforms.Find(p => p.platform == platform);
                if (entry == null) platforms.Add(entry = PlatformArt.CreateDefault(platform));
                entry.name = PlatformArt.Title(platform);
            }
            platforms.Sort((a, b) => a.platform.CompareTo(b.platform));
        }

        /// <summary>One icon slot per community (icons you assign are kept).</summary>
        public void EnsureAllCommunityIcons()
        {
            if (communityIcons == null) communityIcons = new List<CommunityIcon>();
            communityIcons.RemoveAll(c => c == null || !Enum.IsDefined(typeof(Community), c.community));
            foreach (var community in Communities.All)
            {
                var entry = communityIcons.Find(c => c.community == community);
                if (entry == null) communityIcons.Add(entry = new CommunityIcon { community = community });
                entry.name = community.ToString();
            }
            communityIcons.Sort((a, b) => a.community.CompareTo(b.community));
        }

        /// <summary>
        /// Hands every viewer's communities to the rules (<see cref="GuestCatalog.SetCommunities"/>). Until the database has
        /// been seeded (Deck Party > Setup) the built-in defaults are used.
        /// </summary>
        public void ApplyCommunities()
        {
            GuestCatalog.ResetCommunities();
            if (!communitiesSeeded || guests == null) return;
            // New communities get their default members straight away, even before Setup saves them into the database.
            foreach (var art in guests)
                if (art != null && GuestCatalog.IsValid(art.type)) GuestCatalog.SetCommunities(art.type, WithNewDefaults(art));
        }

        /// <summary>Puts every viewer back on the built-in communities.</summary>
        public void ResetCommunitiesToDefaults()
        {
            foreach (var art in guests)
                if (art != null && GuestCatalog.IsValid(art.type)) art.communities = GuestCatalog.DefaultCommunitiesOf(art.type);
            communitiesSeeded = true;
            communitiesRevision = CommunityDefaultsRevision;
            ApplyCommunities();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void ApplyCommunitiesOnLoad() => Instance.ApplyCommunities();

        public Sprite GetGroupIcon(GuestCategory group)
        {
            if (groupIcons == null) return null;
            foreach (var entry in groupIcons)
                if (entry != null && entry.group == group) return entry.icon;
            return null;
        }

        /// <summary>One icon slot per character group (icons you assign are kept).</summary>
        public void EnsureAllGroupIcons()
        {
            if (groupIcons == null) groupIcons = new List<GroupIcon>();
            groupIcons.RemoveAll(g => g == null);
            foreach (GuestCategory group in Enum.GetValues(typeof(GuestCategory)))
            {
                var entry = groupIcons.Find(g => g.group == group);
                if (entry == null) groupIcons.Add(entry = new GroupIcon { group = group });
                entry.name = group == GuestCategory.Tbd ? "TBD (to be determined)" : group.ToString();
            }
            groupIcons.Sort((a, b) => a.group.CompareTo(b.group));
        }

        public StreamerArt GetStreamerArt(StreamerType type)
        {
            if (m_StreamerLookup == null)
            {
                m_StreamerLookup = new Dictionary<StreamerType, StreamerArt>();
                foreach (var art in streamers)
                    if (art != null) m_StreamerLookup[art.type] = art;
            }
            m_StreamerLookup.TryGetValue(type, out var result);
            return result;
        }

        /// <summary>The venue with exactly this id, or null.</summary>
        public VenueDefinition FindVenue(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            var list = Venues;
            for (int i = 0; i < list.Count; i++)
                if (list[i] != null && string.Equals(list[i].id, id, StringComparison.OrdinalIgnoreCase)) return list[i];
            return null;
        }

        public VenueDefinition GetVenue(string id)
        {
            var list = Venues;
            for (int i = 0; i < list.Count; i++)
                if (list[i] != null && string.Equals(list[i].id, id, StringComparison.OrdinalIgnoreCase)) return list[i];
            return list.Count > 0 ? list[0] : null;
        }

        /// <summary>Resolves a stream setup choice ("auto", "evolving" or an id) for the given game.</summary>
        /// <param name="member">Teams: whose streamer's own setup "auto" uses (each member plays their own streamer).</param>
        public VenueDefinition ResolveVenue(string choice, PlayerState state, int member = 0)
        {
            if (string.IsNullOrEmpty(choice) || choice == AppSettings.VenueAuto)
            {
                // A streamer brings their own setup.
                var streamer = state != null ? state.StreamerOf(member) : StreamerType.None;
                if (streamer != StreamerType.None)
                {
                    var own = GetStreamerArt(streamer)?.venue ?? FindVenue(VenuePresets.StreamerStageId(streamer));
                    if (own != null) return own;
                }
                var scenario = ScenarioCatalog.Get(state != null ? state.ScenarioId : 0);
                if (scenario.IsRandom && state != null)
                {
                    var list = Venues;
                    return list[(int)(state.Seed % (uint)list.Count)];
                }
                return GetVenue(scenario.DefaultVenueId);
            }

            if (choice == AppSettings.VenueEvolving)
            {
                int capacity = state != null ? state.Capacity : GameRules.StartingCapacity;
                if (evolvingVenue != null && evolvingVenue.Count > 0)
                {
                    VenueDefinition best = null;
                    int bestThreshold = int.MinValue;
                    foreach (var stage in evolvingVenue)
                    {
                        if (stage == null || stage.venue == null) continue;
                        if (capacity >= stage.minCapacity && stage.minCapacity >= bestThreshold)
                        {
                            best = stage.venue;
                            bestThreshold = stage.minCapacity;
                        }
                    }
                    if (best != null) return best;
                }

                string id = VenuePresets.Evolving[0].venueId;
                foreach (var stage in VenuePresets.Evolving)
                    if (capacity >= stage.minCapacity) id = stage.venueId;
                return GetVenue(id);
            }

            return GetVenue(choice);
        }

        /// <summary>Choice ids for venue selectors: auto, evolving, then every venue.</summary>
        public List<(string id, string label)> VenueChoices()
        {
            var result = new List<(string id, string label)>
            {
                (AppSettings.VenueAuto, Loc.Get("venue.auto")),
                (AppSettings.VenueEvolving, Loc.Get("venue.evolving")),
            };
            foreach (var venue in Venues)
                if (venue != null) result.Add((venue.id, VenueName(venue)));
            return result;
        }

        public static string VenueName(VenueDefinition venue) => venue == null ? string.Empty : Loc.RawOr($"venue.{venue.id}", venue.displayName);

        /// <summary>
        /// One entry per streamer, in roster order, plus the tutorial's Student (art only; nobody can pick it). New entries
        /// start with the streamer's original catchphrase as their first quote.
        /// </summary>
        public void EnsureAllStreamers()
        {
            streamers.RemoveAll(s => s == null || !StreamerCatalog.IsValid(s.type) || s.type == StreamerType.None);
            for (int revision = Math.Max(0, streamersRevision) + 1; revision <= StreamerDefaultsRevision; revision++)
            {
                var replaced = ReplacedIn(revision);
                foreach (var art in streamers)
                {
                    if (System.Array.IndexOf(replaced, art.type) < 0) continue;
                    art.quotes = new List<string>();
                    art.quotesSeeded = false;
                    art.platformSeeded = false;
                    art.color = new Color(1f, 1f, 1f, 0f);
                }
            }
            streamersRevision = StreamerDefaultsRevision;
            foreach (var type in StreamerCatalog.WithArt)
            {
                var existing = streamers.Find(s => s.type == type);
                if (existing == null) streamers.Add(existing = new StreamerArt { type = type });
                existing.name = type.ToString();
                if (!existing.platformSeeded)
                {
                    existing.platformSeeded = true;
                    existing.platform = StreamerVisuals.DefaultPlatform(type);
                }
                if (existing.quotes == null) existing.quotes = new List<string>();
                if (!existing.quotesSeeded)
                {
                    string original = Loc.EnglishRaw(StreamerVisuals.OriginalQuoteKey(type));
                    if (existing.quotes.Count == 0 && !string.IsNullOrEmpty(original)) existing.quotes.Add(original);
                    // Seeded once a quote is there (2026-12-20: text not loaded yet tries again next time instead of leaving none).
                    existing.quotesSeeded = existing.quotes.Count > 0 || !string.IsNullOrEmpty(original);
                }
                // Unlock conditions: the built-in one is copied in once (Kai Sonnet and Train Wrex start locked); yours rule after.
                if (!existing.unlockSeeded)
                {
                    existing.unlockSeeded = true;
                    existing.unlockAchievement = Unlocks.DefaultStreamerCondition(type);
                }
                if (existing.unlockAchievement == null) existing.unlockAchievement = string.Empty;
            }
            streamers.Sort((a, b) => a.type.CompareTo(b.type));
            m_StreamerLookup = null;
            EnsureEmoteUnlocks();
        }

        /// <summary>One unlock condition per emote (sprites, or the built-in text emotes while there are none).</summary>
        public void EnsureEmoteUnlocks()
        {
            if (emoteUnlocks == null) emoteUnlocks = new List<string>();
            int count = Networking.Emotes.Count;
            while (emoteUnlocks.Count < count) emoteUnlocks.Add(string.Empty);
            for (int i = 0; i < emoteUnlocks.Count; i++)
                if (emoteUnlocks[i] == null) emoteUnlocks[i] = string.Empty;
        }

        /// <summary>
        /// One entry per viewer type, in roster order, matched by a stable id (the GuestType name) so renames and
        /// translations never move art. Entries from an older roster (whose id no longer matches the type at that slot)
        /// are reset so a portrait never shows on the wrong character. Returns how many stale entries were reset.
        /// </summary>
        public int EnsureAllGuests()
        {
            int reset = 0;
            guests.RemoveAll(g => g == null || !GuestCatalog.IsValid(g.type));
            foreach (var info in GuestCatalog.All)
            {
                string key = info.Type.ToString();
                var existing = guests.Find(g => g.type == info.Type);
                if (existing == null) guests.Add(existing = new GuestArt { type = info.Type, communities = GuestCatalog.DefaultCommunitiesOf(info.Type) });
                else
                {
                    // Old databases have no id yet: their (English) name is checked once, then the id takes over.
                    // A viewer renamed in V3 keeps its art: its old id maps to its new type.
                    bool renamed = !string.IsNullOrEmpty(existing.key) && GuestCatalog.RenamedFrom.TryGetValue(existing.key, out var newType) && newType == info.Type;
                    bool stale = renamed ? false
                        : !string.IsNullOrEmpty(existing.key) ? existing.key != key
                        : !string.IsNullOrEmpty(existing.name) && existing.name != info.Name;
                    if (stale)
                    {
                        if (existing.portrait != null || existing.IsAnimated) reset++;
                        existing.portrait = null;
                        existing.characterPrefab = null;
                        existing.animatorController = null;
                        existing.tint = new Color(1f, 1f, 1f, 0f);
                        existing.communities = GuestCatalog.DefaultCommunitiesOf(info.Type);
                    }
                }
                // Databases from before communities start from the built-in ones (once; your edits are kept after that).
                // Communities added later bring their default members in once.
                if (!communitiesSeeded) existing.communities = GuestCatalog.DefaultCommunitiesOf(info.Type);
                else existing.communities = WithNewDefaults(existing);
                existing.key = key;
                existing.name = info.Name;
                existing.displayNameOverride = null;
            }
            guests.Sort((a, b) => a.type.CompareTo(b.type));
            communitiesSeeded = true;
            communitiesRevision = CommunityDefaultsRevision;
            m_GuestLookup = null;
            ApplyCommunities();
            return reset;
        }

        void OnValidate()
        {
            m_GuestLookup = null;
            m_StreamerLookup = null;
            // Community edits in the inspector apply straight away (the next stream uses them).
            if (s_Instance == this) ApplyCommunities();
        }
    }
}
