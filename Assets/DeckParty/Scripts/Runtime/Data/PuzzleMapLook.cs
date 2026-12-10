using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// UI Skin > Puzzles map (2026-12-05): the level select reached from Single Player > Puzzles. A map with the levels as nodes
    /// along a dotted road, your streamer as the marker walking between them, and the selected level's card (picture, stars, Play).
    /// Every colour here has a built-in default; pictures are optional. Changes show straight away on an open map.
    /// </summary>
    [Serializable]
    public sealed class PuzzleMapLook
    {
        [Header("Background")]
        [Tooltip("The colour at the top of the screen behind the map.")]
        public Color backgroundTop = new Color(0.09f, 0.07f, 0.2f);
        [Tooltip("The colour at the bottom of the screen behind the map.")]
        public Color backgroundBottom = new Color(0.2f, 0.08f, 0.26f);
        [Tooltip("Optional picture over the whole screen (stretched to cover it). Tinted by Background tint.")]
        public Sprite backgroundArt;
        public Color backgroundTint = Color.white;
        [Tooltip("Optional picture of the map itself, behind the road and the nodes (fits the map area).")]
        public Sprite mapArt;
        public Color mapArtTint = Color.white;
        [Tooltip("Soft glowing dots drifting across the background (0 = none).")]
        [Range(0, 60)] public int sparkles = 26;
        public Color sparkleColour = new Color(1f, 1f, 1f, 0.22f);

        [Header("Title and totals")]
        public Color titleColour = Color.white;
        public Color textColour = new Color(0.86f, 0.83f, 0.95f);
        [Tooltip("The star colour (earned stars on the nodes, the card and the totals).")]
        public Color starColour = new Color(1f, 0.79f, 0.29f);
        [Tooltip("Stars not earned yet.")]
        public Color starEmptyColour = new Color(1f, 1f, 1f, 0.18f);
        [Tooltip("Optional star picture (empty: a built-in star).")]
        public Sprite starArt;

        [Header("Road")]
        [Tooltip("The road's dots between levels you can play.")]
        public Color roadColour = new Color(1f, 1f, 1f, 0.9f);
        [Tooltip("The road's dots towards levels still locked.")]
        public Color roadLockedColour = new Color(1f, 1f, 1f, 0.16f);
        [Tooltip("The size of each dot of the road.")]
        [Range(4f, 30f)] public float roadDotSize = 12f;
        [Tooltip("The space between two dots of the road.")]
        [Range(10f, 80f)] public float roadDotSpacing = 26f;
        [Tooltip("How much the road bends between nodes (0 = straight lines).")]
        [Range(0f, 1f)] public float roadCurve = 0.35f;
        [Tooltip("Optional dot picture (empty: a round dot).")]
        public Sprite roadDotArt;

        [Header("Level nodes")]
        [Tooltip("The size of a level's node on the map.")]
        [Range(60f, 220f)] public float nodeSize = 118f;
        [Tooltip("The accent colour of levels without a colour of their own.")]
        public Color accent = new Color(1f, 0.31f, 0.55f);
        [Tooltip("The inside of a node you can play.")]
        public Color nodeFill = new Color(0.13f, 0.1f, 0.24f);
        [Tooltip("The inside of a locked node.")]
        public Color nodeLockedFill = new Color(0.16f, 0.15f, 0.2f);
        [Tooltip("The ring round a locked node.")]
        public Color nodeLockedRing = new Color(1f, 1f, 1f, 0.22f);
        [Tooltip("The number (or icon) on a node.")]
        public Color nodeText = Color.white;
        [Tooltip("The badge on a level you've done.")]
        public Color clearedBadge = new Color(0.42f, 0.89f, 0.55f);
        [Tooltip("The NEW tag on a level unlocked but not played yet.")]
        public Color newTag = new Color(1f, 0.31f, 0.55f);
        [Tooltip("Optional node picture (empty: a round badge). Tinted by the node's colours.")]
        public Sprite nodeArt;
        [Tooltip("Optional ring picture round the node (empty: a round ring).")]
        public Sprite nodeRingArt;
        [Tooltip("Optional padlock picture on locked nodes (empty: a built-in padlock).")]
        public Sprite lockArt;
        [Tooltip("Optional picture on the tutorial's node (empty: a built-in mortarboard).")]
        public Sprite tutorialIcon;
        /// <summary>
        /// A picture for each character set's node, shown instead of the level's number (2026-12-05). Drawn by the UI Skin
        /// inspector as one row per level of the Puzzle Library ("Level icons"), so it's hidden here.
        /// </summary>
        [HideInInspector] public List<PuzzleSetIcon> setIcons = new List<PuzzleSetIcon>();
        [Tooltip("The selected node grows to this size (1 = no change).")]
        [Range(1f, 1.6f)] public float selectedScale = 1.18f;
        [Tooltip("How far playable, unplayed nodes pulse (0 = no pulse).")]
        [Range(0f, 0.3f)] public float newPulse = 0.08f;

        [Header("Marker (your streamer)")]
        [Tooltip("Show your streamer above the selected node, walking along the road when you move.")]
        public bool showMarker = true;
        [Tooltip("Ticked (2026-12-06): the marker shows The Student on the tutorial and, on any other level, the streamer who last " +
                 "played it (your last-picked streamer on a level nobody has played yet). Unticked: always your last-picked streamer.")]
        public bool markerFollowsLevel = true;
        [Range(50f, 200f)] public float markerSize = 96f;
        [Tooltip("The ring round the marker's portrait.")]
        public Color markerRing = Color.white;
        [Tooltip("Seconds the marker takes from one node to the next. Longer walks go faster per node (see Longest walk).")]
        [Range(0.1f, 1.5f)] public float markerHopSeconds = BuiltInHopSeconds;
        [Tooltip("The longest a walk takes, however many levels it crosses. Each extra level speeds the whole walk up " +
                 "(2 levels take about 1.4 hops' time, 4 levels 2 hops' time), and nothing takes longer than this.")]
        [Range(0.3f, 3f)] public float markerMaxWalkSeconds = 1.1f;
        [Tooltip("How high the marker jumps while it walks.")]
        [Range(0f, 120f)] public float markerHopHeight = 34f;

        [Header("Level card")]
        [Tooltip("Where the card sits: right of the map (ticked) or under it.")]
        public bool cardOnRight = true;
        [Tooltip("The card's width (on the right) or height (underneath).")]
        [Range(300f, 760f)] public float cardSize = BuiltInCardSize;
        [Tooltip("The size of the key viewers' faces on the card (they shrink to fit the card's width).")]
        [Range(56f, 130f)] public float keyViewerSize = 92f;
        [Tooltip("A level with 6 or 9 key viewers shows them three at a time: seconds before the next three swap in " +
                 "(the swap waits while the pointer is on a face).")]
        [Range(1.5f, 12f)] public float keyViewerSeconds = 4f;
        [Tooltip("How long one face's swap takes (it fades and drifts out, then the next one fades and rises in).")]
        [Range(0.1f, 1.2f)] public float keyViewerFade = 0.5f;
        public Color cardFill = new Color(0.1f, 0.08f, 0.18f, 0.94f);
        public Color cardBorder = new Color(1f, 1f, 1f, 0.18f);
        [Tooltip("Optional 9-sliced picture for the card (tinted by the card colour).")]
        public Sprite cardArt;
        public Color cardTitle = Color.white;
        public Color cardText = new Color(0.86f, 0.83f, 0.95f);
        [Tooltip("The small lines (level number, best stream, locked note).")]
        public Color cardDimText = new Color(0.72f, 0.68f, 0.84f);
        [Tooltip("The goals (stars) list: a goal done.")]
        public Color goalDone = new Color(0.42f, 0.89f, 0.55f);
        [Tooltip("The Play button (Skip Tutorial and Free Play use the small buttons below).")]
        public PopUpButtonLook playButton = new PopUpButtonLook(new Color(0.42f, 0.89f, 0.55f), new Color(0.06f, 0.05f, 0.1f));
        [Tooltip("The small buttons: Skip Tutorial, Free Play, Back.")]
        public PopUpButtonLook smallButtons = new PopUpButtonLook(new Color(1f, 1f, 1f, 0.1f), Color.white);

        [Header("Random Mix win streak")]
        [Tooltip("The Random Mix level's card shows your win streak (2026-12-09): Random Mix seasons won in a row, in Puzzles " +
                 "or Free Play, with your best. A loss ends it, and so does starting over a Random Mix season still in progress.")]
        public bool showStreak = true;
        [Tooltip("Optional picture beside the count (empty: a built-in flame).")]
        public Sprite streakIcon;
        [Tooltip("Ticked: the picture keeps its own colours (greyed out with no streak). Unticked: it takes the streak colours.")]
        public bool streakIconKeepsColours = true;
        [Tooltip("The flame and the count while a streak is going.")]
        public Color streakColour = new Color(1f, 0.56f, 0.22f);
        [Tooltip("The flame and the count with no streak (0).")]
        public Color streakColdColour = new Color(1f, 1f, 1f, 0.32f);
        [Tooltip("The box behind the streak.")]
        public Color streakBox = new Color(1f, 1f, 1f, 0.06f);
        [Tooltip("Seconds per step while the count rolls up to a new streak the first time the card shows it.")]
        [Range(0.05f, 0.6f)] public float streakStepSeconds = 0.18f;

        [Header("Animation")]
        [Tooltip("Seconds per dot while the road to a newly unlocked level fills in.")]
        [Range(0.01f, 0.2f)] public float roadFillSecondsPerDot = 0.045f;
        [Tooltip("Seconds between earned stars popping in.")]
        [Range(0.1f, 1f)] public float starPopSeconds = 0.32f;
        [Tooltip("Burst of rays behind a node when it unlocks or gets a star.")]
        public bool bursts = true;
        public Color burstColour = new Color(1f, 0.87f, 0.45f, 0.75f);

        /// <summary>Which one-time changes to the defaults this skin has had (see <see cref="EnsureRevision"/>).</summary>
        [SerializeField, HideInInspector] int revision;

        /// <summary>
        /// 1 (2026-12-09, second batch): the level card is about 10% thinner (560 -> 504) and gains the key viewers' face size.
        /// 2 (third batch): a quicker hop (0.42 -> 0.36 s), the longest walk, and the key viewers' swap timing.
        /// </summary>
        public const int Revision = 2;

        /// <summary>The card width since 2026-12-09 (it was 560).</summary>
        public const float BuiltInCardSize = 504f;

        /// <summary>The marker's single hop since 2026-12-09, third batch (it was 0.42).</summary>
        public const float BuiltInHopSeconds = 0.36f;

        public int SavedRevision => revision;

        /// <summary>Makes the one-time default changes this skin hasn't had yet (called by <see cref="UISkin.EnsureAllSlots"/>).</summary>
        public void EnsureRevision()
        {
            if (revision < 1)
            {
                // Only the old default moves; a width you set yourself stays.
                if (Mathf.Approximately(cardSize, 560f)) cardSize = BuiltInCardSize;
                if (keyViewerSize < 56f) keyViewerSize = 92f;
            }
            if (revision < 2)
            {
                // The same: only an unchanged hop speeds up.
                if (Mathf.Approximately(markerHopSeconds, 0.42f)) markerHopSeconds = BuiltInHopSeconds;
                if (markerMaxWalkSeconds < 0.3f) markerMaxWalkSeconds = 1.1f;
                if (keyViewerSeconds < 1.5f) keyViewerSeconds = 4f;
                if (keyViewerFade < 0.1f) keyViewerFade = 0.5f;
            }
            revision = Revision;
        }

        /// <summary>
        /// Seconds the marker takes to walk <paramref name="levels"/> levels along the road (part of one when a walk is turned
        /// round mid-hop). One hop takes Hop seconds; a longer walk takes Hop x the square root of its length, so every
        /// extra level makes each hop quicker, and no walk is longer than <see cref="markerMaxWalkSeconds"/>.
        /// </summary>
        public float WalkSeconds(float levels)
        {
            float hop = Mathf.Max(0.05f, markerHopSeconds);
            if (levels <= 1f) return hop * Mathf.Max(0f, levels);
            float seconds = Mathf.Min(hop * Mathf.Sqrt(levels), Mathf.Max(hop, markerMaxWalkSeconds));
            // Each hop stays long enough to read as a hop.
            return Mathf.Max(seconds, 0.08f * levels);
        }

        /// <summary>The hop height for a walk of <paramref name="levels"/>: quicker hops are lower (down to about half).</summary>
        public float HopHeight(float levels)
        {
            if (levels <= 1f) return markerHopHeight;
            float perHop = WalkSeconds(levels) / levels;
            return markerHopHeight * Mathf.Clamp(perHop / Mathf.Max(0.05f, markerHopSeconds), 0.45f, 1f);
        }

        /// <summary>The UI Skin's look, or null without a Game Database.</summary>
        public static PuzzleMapLook Current
        {
            get
            {
                var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
                return skin != null ? skin.puzzleMap : null;
            }
        }

        /// <summary>The look to use: the UI Skin's, or the built-in one.</summary>
        public static PuzzleMapLook OrDefault => Current ?? s_Default;

        static readonly PuzzleMapLook s_Default = new PuzzleMapLook();

        /// <summary>A level's own colour, or the accent (gold for a bonus level).</summary>
        public Color LevelColour(PuzzleLevel level)
        {
            if (level == null) return accent;
            if (level.colour.use) return level.colour.colour;
            return level.bonus ? starColour : accent;
        }

        /// <summary>The character set's node picture (null = none set: the node shows its number, or a bonus level's star).</summary>
        public Sprite SetIcon(int scenarioId, out bool keepColours)
        {
            var entry = SetIconEntry(scenarioId);
            keepColours = entry == null || entry.keepColours;
            return entry != null ? entry.icon : null;
        }

        /// <summary>The set's entry in <see cref="setIcons"/>, or null.</summary>
        public PuzzleSetIcon SetIconEntry(int scenarioId)
        {
            if (setIcons == null) return null;
            foreach (var entry in setIcons)
                if (entry != null && entry.scenarioId == scenarioId && entry.icon != null) return entry;
            return null;
        }
    }

    /// <summary>UI Skin > Puzzles map > Level icons: one character set's picture on its node (2026-12-05).</summary>
    [Serializable]
    public sealed class PuzzleSetIcon
    {
        [Tooltip("The character set (its scenario id) the picture is for.")]
        public int scenarioId;
        [Tooltip("The picture on the set's node, instead of the level number.")]
        public Sprite icon;
        [Tooltip("Ticked: the picture keeps its own colours. Unticked: it's tinted the node text colour (for white silhouettes).")]
        public bool keepColours = true;
    }
}
