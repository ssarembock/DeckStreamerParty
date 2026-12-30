using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty
{
    /// <summary>
    /// Named UI art slots. Every skinned Image in the scenes and prefabs points at one of these. The readable names and where
    /// each one shows are in Editor/SkinSlotGuide.cs (the UI Skin inspector reads them): describe new slots there too.
    /// </summary>
    public enum SkinSlot
    {
        Panel = 0,
        PanelAlt = 1,
        Button = 2,
        ButtonPrimary = 3,
        ButtonDanger = 4,
        CardFrame = 5,
        CardFrameStar = 6,
        SlotEmpty = 7,
        Badge = 8,
        Circle = 9,
        IconCash = 10,
        IconInfluence = 11,
        IconTrouble = 12,
        IconStar = 13,
        IconCancel = 14,
        IconDoor = 15,
        IconCrown = 16,
        IconCheck = 17,
        Logo = 18,
        InputField = 19,
        TopBar = 20,
        Tooltip = 21,
        ScrollHandle = 22,
        Glow = 23,
        ButtonSecondary = 24,
        // Icon buttons of the stream and shop (V5: buttons show an icon, the words are in their hover tooltip).
        IconAddViewer = 25,
        IconEndStream = 26,
        IconAudience = 27,
        IconMenu = 28,
        IconAction = 29,
        IconGoLive = 30,
        IconClose = 31,
        IconNight = 32,
        /// <summary>The round border of the chat avatars (and their highlight).</summary>
        AvatarRing = 33,
        /// <summary>The icon in the Community Beats panel title.</summary>
        IconCommunityBeats = 34,
        /// <summary>The Stream Chat window's title (an icon instead of the words).</summary>
        IconStreamChat = 35,
        /// <summary>The countdown timers (stream and shop): an hourglass.</summary>
        IconTimer = 36,
        /// <summary>The mute-emotes button on each player in the Players panel.</summary>
        IconMute = 37,
        /// <summary>The shop's Remove a Viewer button.</summary>
        IconRemoveViewer = 38,
        // The rounded frames around the menu bar's icons (one entry each, so each can have its own art and colour).
        /// <summary>The frame around the stream counter icon (left of the menu bar).</summary>
        FrameNight = 39,
        /// <summary>The frame around the Cash icon in the menu bar.</summary>
        FrameCash = 40,
        /// <summary>The frame around the Influence icon in the menu bar.</summary>
        FrameInfluence = 41,
        /// <summary>The frame around the Trophies icon in the menu bar.</summary>
        FrameStars = 42,
        /// <summary>The frame of the Audience button in the menu bar (its border).</summary>
        FrameAudience = 43,
        /// <summary>The frame of the Menu button in the menu bar (its border).</summary>
        FrameMenu = 44,
        /// <summary>Not used since 2026-12-09: the rounded rectangle that sat under the Add Viewer button (removed; see <see cref="AddViewerButton"/>).</summary>
        AddViewerBase = 45,
        /// <summary>Not used since 2026-12-09: the rounded rectangle that sat under the End the Stream button (removed).</summary>
        EndStreamBase = 46,

        // --- Game modes (2026-11-16, additionalgamemodes.md) ---
        /// <summary>The background of the three big buttons on the single-player mode screen.</summary>
        ModeButton = 47,
        /// <summary>The Puzzles (character sets) button's icon on the single-player mode screen.</summary>
        IconModePuzzles = 48,
        /// <summary>The Endless button's icon on the single-player mode screen.</summary>
        IconModeEndless = 49,
        /// <summary>The Versus the AI button's icon on the single-player mode screen.</summary>
        IconModeVersusAi = 50,
        /// <summary>Endless shop: the Add a Stream button's icon.</summary>
        IconAddStream = 51,
        /// <summary>Endless shop: the Add a Viewer to the Shop button's icon.</summary>
        IconAddShopViewer = 52,
        /// <summary>Teams: the vertical line between the two players' sides of the stream chat.</summary>
        TeamDivider = 53,
        /// <summary>Lobby (2v2): the Switch Team button's icon.</summary>
        IconSwitchTeam = 54,

        // --- Controller and multiplayer modes (2026-11-17) ---
        /// <summary>The gamepad selector: the frame drawn around whatever the controller has highlighted.</summary>
        PadFocus = 55,
        /// <summary>Gamepad button glyphs, shown on buttons as prompts and in Settings > Controller (A / B / X / Y on an Xbox pad).</summary>
        PadSouth = 56,
        PadEast = 57,
        PadWest = 58,
        PadNorth = 59,
        PadLeftShoulder = 60,
        PadRightShoulder = 61,
        PadLeftTrigger = 62,
        PadRightTrigger = 63,
        PadSelect = 64,
        PadStart = 65,
        PadLeftStick = 66,
        PadRightStick = 67,
        /// <summary>The multiplayer mode screen's three button icons (the buttons use the Mode Button background).</summary>
        IconModeOnlineCompetitive = 68,
        IconModeOnlineCoop = 69,
        IconModeCouch = 70,
        /// <summary>The shop filter button (2026-11-21): the funnel on the button above the viewer cards and on its All option.</summary>
        IconFilter = 71,
        /// <summary>
        /// The Go Live button's pressed (Ready) icon (2026-11-26): shown once you press Ready for the next stream in Free For
        /// All, 2v2 and co-op, while the button stays locked. Empty: the built-in tick.
        /// </summary>
        IconGoLiveReady = 72,

        // --- 2026-12-05: Puzzles map, players panel alerts ---
        /// <summary>The badge icon on a player's row (multiplayer Players panel) whose stream ended Deplatformed. Empty: the Risk icon.</summary>
        IconDeplatformed = 73,
        /// <summary>The badge icon on a player's row whose stream ended Server Down. Empty: a built-in plug icon.</summary>
        IconServerDown = 74,

        // --- 2026-12-06: the Copy Pasta community ---
        /// <summary>
        /// The badge on a Copy Pasta card that became another viewer (in chat: for this stream or for good; in the Audience:
        /// for good). Empty: the Copy Pasta community icon.
        /// </summary>
        IconCopied = 75,

        // --- 2026-12-09: the stream's main buttons and the Players panel title ---
        /// <summary>
        /// The Add Viewer button's background (the shape behind its icon). Empty: the built-in green rounded rectangle. Your art
        /// shows in its own colours unless Override Colour is ticked.
        /// </summary>
        AddViewerButton = 76,
        /// <summary>The Add Viewer button's background while it's held down. Empty: the button keeps its background (darkened a little).</summary>
        AddViewerPressed = 77,
        /// <summary>The End the Stream button's background (the shape behind its icon). Empty: the built-in red rounded rectangle.</summary>
        EndStreamButton = 78,
        /// <summary>The End the Stream button's background while it's held down. Empty: the button keeps its background (darkened a little).</summary>
        EndStreamPressed = 79,
        /// <summary>The icon left of "Streamers", the Players panel's title in multiplayer. Empty: no icon.</summary>
        IconPlayersTitle = 80,

        // --- 2026-12-30: Risk pips and inactive buttons ---
        /// <summary>
        /// A Deplatform Risk pip that isn't lit yet (the Risk meter in the Stream Chat window's title): your art for an empty
        /// point, in its own colours unless Override Colour is ticked. Empty: the Risk icon, faded (the old look).
        /// </summary>
        RiskPipEmpty = 81,
        /// <summary>
        /// The background of any shop toolbar button you can't use right now (not enough Influence, not your turn...), instead
        /// of fading the button. Fully solid, in its own colours unless Override Colour is ticked; the button's icon stays on
        /// top. Empty: the buttons fade (the old look). Since 2026-12-31 the stream's Add Viewer has its own entry,
        /// <see cref="InactiveStreamButton"/>.
        /// </summary>
        InactiveButton = 82,

        // --- 2026-12-31: the stream's own inactive button ---
        /// <summary>
        /// The background of Add Viewer (in the Stream Chat window) while it can't be pressed: the chat is full, the queue is
        /// empty, or it isn't your turn. Fully solid, in its own colours unless Override Colour is ticked; the icon stays on top.
        /// Empty: the button fades (its Unavailable opacity). Created from the shop's <see cref="InactiveButton"/> art, so the
        /// look doesn't change until you give it art of its own.
        /// </summary>
        InactiveStreamButton = 83,
    }

    [Serializable]
    public sealed class SkinEntry
    {
        [HideInInspector] public string name;
        public SkinSlot slot;
        public Sprite sprite;
        [Tooltip("Sliced for 9-slice frames, Simple for icons.")]
        public Image.Type imageType = Image.Type.Sliced;
        [Tooltip("Scales the 9-slice border thickness.")]
        public float pixelsPerUnitMultiplier = 1f;
        [Tooltip("When ticked the colour below replaces the scene colour (use white to show the sprite's own colours).")]
        public bool overrideColor;
        public Color color = Color.white;
        /// <summary>
        /// Only for the stream's main button backgrounds (2026-12-09; <see cref="DeckParty.UI.MainButtonSkin.MovesIcon"/>): how
        /// far the icon on the button sits above (+) or below (-) the button's centre, in pixels of the game's 1920x1080
        /// layout, while this entry's look is showing. The UI Skin inspector draws it only for those entries.
        /// </summary>
        [Tooltip("Main buttons only: moves the icon up (+) or down (-) from the button's centre, in pixels of the game's 1920x1080 layout.")]
        public float iconOffset;
        /// <summary>
        /// Only for the Add Viewer / End the Stream button entries (2026-12-10): how solid your art stays while the button can't
        /// be used. Its colours never change; it only gets see-through. 0 = built-in (<see cref="BuiltInUnavailableOpacity"/>).
        /// </summary>
        [Tooltip("Main buttons only: how solid your art stays while the button can't be used (0: built-in, half see-through; 1: fully solid).")]
        [Range(0f, 1f)] public float unavailableOpacity;

        /// <summary>The built-in <see cref="unavailableOpacity"/> (half see-through).</summary>
        public const float BuiltInUnavailableOpacity = 0.5f;

        /// <summary>How solid this entry's art stays while its button can't be used.</summary>
        public float UnavailableOpacity => unavailableOpacity > 0f ? unavailableOpacity : BuiltInUnavailableOpacity;
    }

    /// <summary>
    /// The colour of one text element of the stream and shop (UI Skin > Text Colours). The scene builders list every text
    /// they make (Deck Party > Setup > Rebuild Scenes and UI Prefabs); a text follows its entry through
    /// <see cref="DeckParty.UI.SkinnedText"/>.
    /// </summary>
    [Serializable]
    public sealed class TextColourEntry
    {
        [Tooltip("The text's place in the scene or prefab (kept when you rebuild, so your colour stays on it).")]
        public string id;
        [Tooltip("A readable name for the text.")]
        public string label;
        [Tooltip("The part of the game it's in (menu bar, stream, shop...).")]
        public string group;
        [Tooltip("What the text said when the scene was built (the game rewrites most texts while playing).")]
        public string sample;
        [Tooltip("What made it: the Game scene, a UI prefab, or the game's code.")]
        public string source;
        [Tooltip("The last rebuild no longer made this text (kept because it has a colour of its own).")]
        public bool missing;
        [Tooltip("Ticked: the text uses the colour below instead of the game's colour.")]
        public bool overrideColor;
        public Color color = Color.black;
    }

    /// <summary>
    /// Central UI art. Drop sprites from your UI sprite sheet into the slots (or run
    /// Deck Party > Art > Auto-Assign Sprites) and every screen picks them up. The inspector (Editor/UISkinEditor.cs) lists
    /// every entry by name with where it shows.
    /// </summary>
    [CreateAssetMenu(menuName = "Deck Party/UI Skin", fileName = "UISkin")]
    public sealed class UISkin : ScriptableObject
    {
        [Tooltip("Optional TextMeshPro font used for all body text.")]
        public TMP_FontAsset bodyFont;
        [Tooltip("Optional TextMeshPro font for titles and big numbers.")]
        public TMP_FontAsset headerFont;

        public List<SkinEntry> entries = new List<SkinEntry>();

        [Tooltip("The colours of the website look (stream, shop, light pop-ups): page, panels, borders, dividers and text, " +
                 "shared or per panel. Applied live; kept when the scenes are rebuilt.")]
        public SiteColourSet siteColours = new SiteColourSet();

        [Tooltip("A colour for each text of the stream and shop. The list is filled when the scenes are rebuilt; tick an entry " +
                 "to give that text its own colour.")]
        public List<TextColourEntry> textColours = new List<TextColourEntry>();
        /// <summary>Which renames of scene objects the Text Colours list has had (see TextColourRegistry; 1 = the 2026-11-15 resource renames).</summary>
        [HideInInspector] public int textColourRevision;

        [Tooltip("The shop: its toolbar buttons (icon, text, shape), the prices above them and the viewer cards (your own card " +
                 "prefab, sizes, piles, colours). Empty or zero values keep the built-in look.")]
        public ShopLook shop = new ShopLook();

        [Tooltip("The gamepad: the selector frame's size and pulse, and the button prompts on the stream and shop buttons. The art " +
                 "(selector frame, button glyphs) is in the Controller entries below.")]
        public PadLook pad = new PadLook();

        [Tooltip("Multiplayer's left column (2026-11-18): the player rows (normal, yours, the stream on screen, hover) and the " +
                 "emote buttons (background, hover, locked, picture tint). The cards around them are Site Colours > Players and Emotes.")]
        public SidePanelLook sidePanel = new SidePanelLook();

        [Tooltip("The hidden auction pop-up (special event, 2026-11-29): the card, its texts, the picture and amount boxes and the " +
                 "buttons. Unticked colours follow a Site Colours panel (Pop-ups by default).")]
        public AuctionLook auction = new AuctionLook();

        [Tooltip("The Custom Set pop-up (2026-11-29): where a player picks the viewers of their own character set (the pop-up, " +
                 "its texts, the picked / not picked cards and the buttons), and the card size on the character set screen. " +
                 "Unticked colours follow a Site Colours panel (Pop-ups by default).")]
        public CustomSetLook customSet = new CustomSetLook();

        [Tooltip("The Puzzles map (2026-12-05): background, road, level nodes, your streamer's marker, the level card and the " +
                 "unlock animations.")]
        public PuzzleMapLook puzzleMap = new PuzzleMapLook();

        [Tooltip("The Puzzles tutorial (2026-12-05): its panel, the spotlight and pointer on what to press, and its buttons.")]
        public TutorialLook tutorial = new TutorialLook();

        [Tooltip("The pop-up when a stream starts (2026-12-05): the stream icon and the count rolling over (9/20 to 10/20).")]
        public StreamPopUpLook streamPopUp = new StreamPopUpLook();

        [Tooltip("Multiplayer's Players panel (2026-12-05): the alert and the row badge when someone's stream ends Deplatformed " +
                 "or Server Down.")]
        public StreamAlertLook streamAlerts = new StreamAlertLook();

        [Tooltip("How to Play's Viewers tab (2026-12-06): the shop's filter above the list of every viewer (its colours, sizes, " +
                 "or hide it).")]
        public ViewerFilterLook viewerFilter = new ViewerFilterLook();

        [Tooltip("The donation pop-up (2026-12-08): when a Hype Man's guests score on arrival, the panel at the bottom of the " +
                 "Stream Chat shows their faces, what they donated and the streamer saying thanks, then fades away.")]
        public DonationLook donation = new DonationLook();

        [Tooltip("Achievements (2026-12-18): every achievement's icon, the pop-up when one unlocks and the Achievements screen " +
                 "in the main menu. Unticked colours follow a Site Colours panel (Pop-ups by default).")]
        public AchievementLook achievements = new AchievementLook();

        [Tooltip("Viewer pop-ups (2026-12-22): the colours of an action's and an effect's name (bold titles above their " +
                 "explanation) and of a number in brackets that isn't the card's normal value right now.")]
        public ViewerPopUpLook viewerPopUps = new ViewerPopUpLook();

        [NonSerialized] Dictionary<SkinSlot, SkinEntry> m_Lookup;
        [NonSerialized] Dictionary<string, TextColourEntry> m_TextLookup;

        public static event Action SkinChanged;

        public SkinEntry Get(SkinSlot slot)
        {
            if (m_Lookup == null)
            {
                m_Lookup = new Dictionary<SkinSlot, SkinEntry>();
                foreach (var entry in entries)
                    if (entry != null) m_Lookup[entry.slot] = entry;
            }
            m_Lookup.TryGetValue(slot, out var result);
            return result;
        }

        public Sprite GetSprite(SkinSlot slot) => Get(slot)?.sprite;

        /// <summary>The text colour entry with this id, or null.</summary>
        public TextColourEntry GetText(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            if (m_TextLookup == null)
            {
                m_TextLookup = new Dictionary<string, TextColourEntry>();
                if (textColours != null)
                    foreach (var entry in textColours)
                        if (entry != null && !string.IsNullOrEmpty(entry.id)) m_TextLookup[entry.id] = entry;
            }
            m_TextLookup.TryGetValue(id, out var result);
            return result;
        }

        /// <summary>The colour this text should have, when its entry overrides the game's colour.</summary>
        public bool TryGetTextColour(string id, out Color color)
        {
            var entry = GetText(id);
            if (entry != null && entry.overrideColor)
            {
                color = entry.color;
                return true;
            }
            color = default;
            return false;
        }

        /// <summary>Adds any missing slots so the inspector always lists every slot.</summary>
        public void EnsureAllSlots()
        {
            foreach (SkinSlot slot in Enum.GetValues(typeof(SkinSlot)))
            {
                var existing = entries.Find(e => e != null && e.slot == slot);
                if (existing == null)
                {
                    entries.Add(existing = new SkinEntry { slot = slot });
                    SeedNewEntry(existing);
                }
                existing.name = slot.ToString();
            }
            entries.Sort((a, b) => a.slot.CompareTo(b.slot));
            if (siteColours == null) siteColours = new SiteColourSet();
            siteColours.EnsureAllAreas();
            if (textColours == null) textColours = new List<TextColourEntry>();
            if (shop == null) shop = new ShopLook();
            shop.EnsureAll();
            if (sidePanel == null) sidePanel = new SidePanelLook();
            if (auction == null) auction = new AuctionLook();
            if (customSet == null) customSet = new CustomSetLook();
            if (puzzleMap == null) puzzleMap = new PuzzleMapLook();
            puzzleMap.EnsureRevision();
            if (tutorial == null) tutorial = new TutorialLook();
            if (streamPopUp == null) streamPopUp = new StreamPopUpLook();
            if (streamAlerts == null) streamAlerts = new StreamAlertLook();
            if (viewerFilter == null) viewerFilter = new ViewerFilterLook();
            if (donation == null) donation = new DonationLook();
            if (achievements == null) achievements = new AchievementLook();
            m_Lookup = null;
            m_TextLookup = null;
        }

        /// <summary>
        /// A new entry that splits off an older one starts as a copy of it, so the game looks the same until you change it
        /// (2026-12-31: the stream's Inactive button entry starts with the shop's Inactive button art).
        /// </summary>
        void SeedNewEntry(SkinEntry entry)
        {
            SkinSlot from;
            switch (entry.slot)
            {
                case SkinSlot.InactiveStreamButton: from = SkinSlot.InactiveButton; break;
                default: return;
            }
            var source = entries.Find(e => e != null && e.slot == from);
            if (source == null) return;
            entry.sprite = source.sprite;
            entry.imageType = source.imageType;
            entry.pixelsPerUnitMultiplier = source.pixelsPerUnitMultiplier;
            entry.overrideColor = source.overrideColor;
            entry.color = source.color;
        }

        /// <summary>Tells every skinned graphic to re-apply (after a change made from code rather than the inspector).</summary>
        public void NotifyChanged()
        {
            m_Lookup = null;
            m_TextLookup = null;
            SkinChanged?.Invoke();
        }

        void OnValidate()
        {
            foreach (var entry in entries)
                if (entry != null) entry.name = entry.slot.ToString();
            m_Lookup = null;
            m_TextLookup = null;
            SkinChanged?.Invoke();
        }
    }
}
