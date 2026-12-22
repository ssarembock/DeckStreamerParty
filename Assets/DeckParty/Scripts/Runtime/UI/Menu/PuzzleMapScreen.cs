using System.Collections;
using System.Collections.Generic;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Single Player > Puzzles (2026-12-05): the level select. The levels of <see cref="PuzzleLibrary"/> sit as nodes along a
    /// dotted road; your streamer stands on the selected one and walks the road to the next; the card on the right shows the
    /// level (picture, description, its three star goals, best win) with Play. Each level opens when the one before it is
    /// done (<see cref="PuzzleProgress"/>), and coming back from a season plays what it earned: the stars pop in, the road to
    /// the next level fills, its padlock breaks and your streamer hops over.
    /// <para>The first level is the interactive tutorial (Skip Tutorial opens the next one).</para>
    /// <para>Areas (2026-12-18): the map shows one area at a time. 2026-12-19: each area's road ends at a map icon (a "gate")
    /// leading on to the next area and starts at one leading back; clicking one slides the map there. There are no tabs and
    /// no Free Play button any more.</para>
    /// <para>Built at runtime (no Rebuild): <see cref="MainMenuController"/> makes it under the menu's screens. Look: UI Skin >
    /// Puzzles map (<see cref="PuzzleMapLook"/>). Keyboard / pad: left / right (or up / down) walk to the level before or
    /// after, across areas too; Enter / Confirm plays, Esc / Back goes back.</para>
    /// </summary>
    public sealed class PuzzleMapScreen : UIScreen
    {
        // ================================================================== built parts

        sealed class Node
        {
            public RectTransform Root;
            public RectTransform Body;
            public Button Button;
            public Image Shadow, Rays, Ring, Fill, Icon, Lock, Badge, BadgeIcon, NewTag;
            public TMP_Text Number, Name, NewLabel;
            public RectTransform StarsRow, NameRect;
            public readonly List<Image> Stars = new List<Image>();
            public bool Hovered;
            public float Shake;
            public float Punch;
        }

        sealed class Sparkle
        {
            public RectTransform Rect;
            public Image Image;
            public Vector2 Velocity;
            public float Phase, Speed, Size;
        }

        MainMenuController m_Menu;
        bool m_Built;
        RectTransform m_Root;
        Image m_Vignette;
        RectTransform m_SparkleLayer;
        readonly List<Sparkle> m_Sparkles = new List<Sparkle>();

        RectTransform m_MapArea;
        RectTransform m_RoadLayer, m_NodeLayer, m_FxLayer;
        readonly List<Image> m_Dots = new List<Image>();
        readonly List<int> m_SegmentStart = new List<int>();
        readonly List<int> m_SegmentCount = new List<int>();
        readonly List<Node> m_Nodes = new List<Node>();
        readonly List<Vector2> m_Points = new List<Vector2>();
        Vector2 m_LaidOutSize;
        int m_LaidOutCount = -1;

        RectTransform m_Marker;
        Image m_MarkerRing, m_MarkerPortrait, m_MarkerPointer, m_MarkerShadow;

        // ---- The areas (2026-12-18): the map is a strip of pages, one per area, sliding inside a soft-edged window. ----
        /// <summary>One area's background: its colours and picture, faded in over the last one.</summary>
        sealed class BackLayer
        {
            public RectTransform Root;
            public CanvasGroup Group;
            public Image Gradient, Art;
            public Texture2D Texture;
            public Color Top, Bottom;
            public int Section = -1;
        }

        /// <summary>
        /// A map icon at an area's edge (2026-12-19), on the road where it leaves the page: the "exit" at the right edge leads
        /// on to the next area (locked until that area's first level opens), the "entry" at the left edge leads back to the
        /// area before. They come in pairs, one pair per stretch of road that crosses from one area into the next.
        /// </summary>
        sealed class Gate
        {
            /// <summary>The road segment it sits on: from the last level of one area (this index) to the first of the next.</summary>
            public int Seg;
            /// <summary>The area it's in, and the area it leads to.</summary>
            public int Section, Target;
            /// <summary>True: the exit at the right edge (to the next area). False: the entry at the left edge (back).</summary>
            public bool Forward;
            /// <summary>Where it sits along its segment (0-1), and where on the strip.</summary>
            public float T;
            public Vector2 Position;
            public RectTransform Root, Body, LabelRect, Nudge;
            public Button Button;
            public Image Shadow, Rays, Fill, Ring, Icon, Lock, NewTag, NudgeArrow;
            public TMP_Text Label, NewLabel;
            public bool Hovered;
            public float Shake, Punch;
        }

        RectTransform m_Viewport, m_Strip, m_PageLayer;
        RectMask2D m_ViewportMask;
        readonly List<Image> m_PageArts = new List<Image>();
        readonly BackLayer[] m_Backs = new BackLayer[2];
        /// <summary>The background layer on top (the other one is fading out, or hidden).</summary>
        int m_BackFront;
        Coroutine m_BackFade;
        /// <summary>Where the strip is, in pages (1.5 = halfway between the second and third area).</summary>
        float m_Scroll;
        float m_ScrollVelocity;
        /// <summary>The area the map is sliding to (the selected level's).</summary>
        int m_Section;
        /// <summary>The area icons (exit, entry, exit, entry...: pairs per segment that crosses areas, see <see cref="Gate"/>).</summary>
        readonly List<Gate> m_Gates = new List<Gate>();
        /// <summary>How many of <see cref="m_Gates"/> the library uses (always pairs).</summary>
        int m_GateCount;
        /// <summary>Where the exit and entry icons sit across a page (from its middle), worked out by <see cref="LayoutMap"/>.</summary>
        float m_ExitX, m_EntryX;
        /// <summary>Exit icons the celebration has opened ahead of their area's first level (its padlock breaks first).</summary>
        readonly HashSet<int> m_OpenedGates = new HashSet<int>();
        /// <summary>Per road segment: how many of its dots come before its exit icon (all of them on a segment within an area).</summary>
        readonly List<int> m_SegmentSplit = new List<int>();
        /// <summary>How far the map's window reaches past the page on the left and right (set by <see cref="LayoutAreas"/>).</summary>
        float m_WindowLeft, m_WindowRight;
        RectTransform m_Banner;
        CanvasGroup m_BannerGroup;
        Image m_BannerBand;
        TMP_Text m_BannerKicker, m_BannerName, m_BannerTagline;
        Coroutine m_BannerRoutine;
        /// <summary>The last level picked in each area (going back to an area lands there).</summary>
        readonly Dictionary<int, int> m_LastInSection = new Dictionary<int, int>();
        TMP_Text m_Kicker;

        // The card's streamer row (2026-12-18): who plays the level, and what beating it unlocks.
        RectTransform m_StreamerRow;
        Image m_StreamerFace, m_StreamerRing;
        TMP_Text m_StreamerText;

        TMP_Text m_Title, m_Subtitle, m_Totals, m_Testing;
        Image m_TotalsStar;
        RectTransform m_TestingPill;

        /// <summary>One community of the level's combo on its card: a pill with the community's icon and name.</summary>
        sealed class ComboChip
        {
            public RectTransform Root;
            public LayoutElement Layout;
            public Image Fill, Border, IconBack, Icon;
            public TMP_Text Label;
            public TooltipTrigger Tip;
            public Community Community;
        }

        /// <summary>One key viewer spot on the level card: a round face with the level's ring, its community badges and its name.</summary>
        sealed class KeyTile
        {
            public RectTransform Root, Face;
            public CanvasGroup Group;
            public Image Glow, Mask, Art, Ring;
            public TMP_Text Letter, Name;
            public readonly List<Image> Badges = new List<Image>();
            public readonly List<Image> BadgeIcons = new List<Image>();
            public readonly List<Image> BadgeRings = new List<Image>();
            public TooltipTrigger Tip;
            public GuestType Type;
            public bool Mystery;
            /// <summary>The spot's place in the row (the swap drifts it up and down from here).</summary>
            public float BaseX;
            /// <summary>The pointer (or the pad's selector) is on the face: the swap waits.</summary>
            public bool Hovered;
        }

        /// <summary>
        /// The most combo communities the card shows, the most key viewers a level lists (3, 6 or 9: the card cycles through
        /// them three at a time, 2026-12-09 third batch), the key viewer spots on the card, and badges per face.
        /// </summary>
        const int MaxCombo = 3, MaxKeyViewers = 9, KeySlots = 3, MaxBadges = 3;
        /// <summary>The card's inner padding (left / right, top, bottom).</summary>
        const int CardPadSide = 34, CardPadTop = 38, CardPadBottom = 30;
        /// <summary>The streamer's face on the card (2026-12-18).</summary>
        const float StreamerFaceSize = 60f;

        RectTransform m_Card;
        Image m_CardFill, m_CardBorder, m_CardStripe;
        TMP_Text m_CardTitle, m_CardDescription, m_CardLock, m_CardSaved, m_KeyHeader;
        RectTransform m_Preview;
        Image m_PreviewPicture;
        RectTransform m_ComboRow, m_KeyRow;
        LayoutElement m_KeyRowLayout;
        readonly List<ComboChip> m_Chips = new List<ComboChip>();
        readonly List<TMP_Text> m_ComboPlus = new List<TMP_Text>();
        readonly List<KeyTile> m_KeyTiles = new List<KeyTile>();
        readonly List<Image> m_GoalStars = new List<Image>();
        readonly List<TMP_Text> m_GoalTexts = new List<TMP_Text>();
        readonly List<RectTransform> m_GoalRows = new List<RectTransform>();
        PopUpButton m_Play, m_Restart, m_SkipTutorial, m_Back;

        // The Random Mix level's win streak (2026-12-09): [flame] 3  WIN STREAK / Best 5, in a soft box under the key viewers.
        RectTransform m_Streak, m_StreakFlame;
        Image m_StreakBox, m_StreakGlow, m_StreakIcon;
        TMP_Text m_StreakCount, m_StreakTitle, m_StreakBest;
        TooltipTrigger m_StreakTip;
        /// <summary>The count and best on show (-1 = not painted yet), so a change made elsewhere (the tester) repaints.</summary>
        int m_StreakValue = -1, m_StreakBestShown = -1;
        /// <summary>Seconds into the roll to a new streak (-1 = not rolling).</summary>
        float m_StreakRoll = -1f;
        int m_StreakFrom, m_StreakTo;

        // ================================================================== state

        int m_Selected;
        /// <summary>The node the marker stands on (it walks there from wherever it was).</summary>
        int m_MarkerAt = -1;
        /// <summary>Where the marker is along the road while it walks (2.4 = 40% of the way from level 3 to level 4).</summary>
        float m_MarkerPath;
        /// <summary>The way the current walk goes (+1 / -1).</summary>
        int m_WalkDirection;
        Coroutine m_Walk;
        Vector2 m_MarkerPos;
        float m_MarkerHop;
        bool m_Walking;
        Coroutine m_Celebration;
        bool m_SkipCelebration;
        /// <summary>What the map shows (it lags the saved progress until the celebration has played it).</summary>
        bool[] m_ShownUnlocked = new bool[0];
        PuzzleStars[] m_ShownStars = new PuzzleStars[0];
        bool[] m_ShownComplete = new bool[0];
        /// <summary>Per road dot: how lit it is (0 locked colour, 1 open colour); the unlock fills it dot by dot.</summary>
        readonly List<float> m_DotLit = new List<float>();

        public void Init(MainMenuController menu) => m_Menu = menu;

        static PuzzleLibrary Library => PuzzleLibrary.Current;

        // ================================================================== creating

        /// <summary>Makes the screen under the menu's screens (the main menu scene has none built in).</summary>
        public static PuzzleMapScreen Create(Transform screens)
        {
            var rect = UiFactory.Rect("PuzzleMapScreen", screens);
            UiFactory.Stretch(rect);
            rect.gameObject.AddComponent<CanvasGroup>();
            var screen = rect.gameObject.AddComponent<PuzzleMapScreen>();
            screen.Build();
            rect.gameObject.SetActive(false);
            return screen;
        }

        void Awake()
        {
            Build();
            Loc.Changed += OnLanguageChanged;
            UISkin.SkinChanged += OnSkinChanged;
            PuzzleProgress.Changed += OnProgressChanged;
        }

        protected override void OnDestroy()
        {
            Loc.Changed -= OnLanguageChanged;
            UISkin.SkinChanged -= OnSkinChanged;
            PuzzleProgress.Changed -= OnProgressChanged;
            foreach (var layer in m_Backs)
                if (layer != null && layer.Texture != null) Destroy(layer.Texture);
            base.OnDestroy();
        }

        void OnLanguageChanged()
        {
            if (IsVisible) RefreshAll();
        }

        void OnSkinChanged()
        {
            if (!IsVisible) return;
            m_LaidOutCount = -1;
            RefreshAll();
        }

        /// <summary>The Progression Tester changed something while the map is open: show it (no celebration).</summary>
        void OnProgressChanged()
        {
            if (!IsVisible || m_Celebration != null) return;
            SyncShownToSaved(false);
            RefreshAll();
        }

        void Build()
        {
            if (m_Built) return;
            m_Built = true;
            m_Root = (RectTransform)transform;
            // The gamepad: this screen moves with the D-pad itself (left / right between levels).
            if (GetComponent<PadSelfNavigation>() == null) gameObject.AddComponent<PadSelfNavigation>();

            BuildBackground();
            BuildMap();
            BuildHeader();
            BuildCard();
            BuildFooter();
            BuildBanner();
        }

        void BuildBackground()
        {
            // Past the 16:9 frame on every side, so wide screens are covered too.
            var back = UiFactory.Rect("Background", m_Root);
            UiFactory.Stretch(back);
            back.offsetMin = new Vector2(-1600f, -900f);
            back.offsetMax = new Vector2(1600f, 900f);
            back.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            // Stops clicks reaching the menu behind (the layers above don't catch any).
            var blocker = UiFactory.Image("Blocker", back, new Color(0f, 0f, 0f, 1f));
            UiFactory.Stretch(blocker.rectTransform);
            blocker.raycastTarget = true;
            // 2026-12-18: two layers, one per area, so the next area's background fades in over the last one.
            for (int i = 0; i < m_Backs.Length; i++)
            {
                var layer = new BackLayer { Root = UiFactory.Rect("Area" + i, back) };
                UiFactory.Stretch(layer.Root);
                layer.Group = layer.Root.gameObject.AddComponent<CanvasGroup>();
                layer.Group.blocksRaycasts = false;
                layer.Gradient = UiFactory.Image("Gradient", layer.Root, Color.white);
                UiFactory.Stretch(layer.Gradient.rectTransform);
                layer.Gradient.raycastTarget = false;
                layer.Art = UiFactory.Image("Art", layer.Root, Color.white);
                // 2026-12-20: sized every frame to the picture's own shape over the visible screen (LayoutBackArt). It used to
                // stretch over this whole oversized backdrop, so only the middle third of a picture showed, squashed.
                layer.Art.rectTransform.anchorMin = layer.Art.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                layer.Art.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                layer.Art.raycastTarget = false;
                layer.Art.preserveAspect = false;
                m_Backs[i] = layer;
            }

            m_SparkleLayer = UiFactory.Rect("Sparkles", m_Root);
            UiFactory.Stretch(m_SparkleLayer);

            m_Vignette = UiFactory.Image("Vignette", m_Root, new Color(0f, 0f, 0f, 0.5f), RuntimeSprites.Vignette);
            UiFactory.Stretch(m_Vignette.rectTransform);
            m_Vignette.raycastTarget = false;
        }

        void BuildMap()
        {
            m_MapArea = UiFactory.Rect("Map", m_Root);
            // 2026-12-18: the map is a strip of pages (one per area) sliding inside a window a little bigger than the map area
            // (room for the marker's hop and the names), clipped with soft left and right edges. The strip itself is exactly the
            // map area at page 0, so positions are worked out as before plus a page's width per area.
            m_Viewport = UiFactory.Rect("Window", m_MapArea);
            UiFactory.Stretch(m_Viewport);
            m_ViewportMask = m_Viewport.gameObject.AddComponent<RectMask2D>();
            m_Strip = UiFactory.Rect("Strip", m_Viewport);
            UiFactory.Stretch(m_Strip);
            m_PageLayer = Layer("Pages", m_Strip);
            m_RoadLayer = Layer("Road", m_Strip);
            m_NodeLayer = Layer("Nodes", m_Strip);
            m_FxLayer = Layer("Fx", m_Strip);

            m_Marker = UiFactory.Rect("Marker", m_Strip);
            m_Marker.anchorMin = m_Marker.anchorMax = new Vector2(0.5f, 0.5f);
            m_MarkerShadow = UiFactory.Image("Shadow", m_Marker, new Color(0f, 0f, 0f, 0.35f), RuntimeSprites.Glow);
            m_MarkerShadow.raycastTarget = false;
            m_MarkerPointer = UiFactory.Image("Pointer", m_Marker, Color.white, RuntimeSprites.TailDown);
            m_MarkerPointer.raycastTarget = false;
            var mask = UiFactory.Image("Mask", m_Marker, Color.white, RuntimeSprites.Circle);
            UiFactory.Stretch(mask.rectTransform, 6f);
            mask.raycastTarget = false;
            mask.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            m_MarkerPortrait = UiFactory.Image("Portrait", mask.rectTransform, Color.white);
            UiFactory.Stretch(m_MarkerPortrait.rectTransform);
            m_MarkerPortrait.preserveAspect = true;
            m_MarkerPortrait.raycastTarget = false;
            m_MarkerRing = UiFactory.Image("Ring", m_Marker, Color.white, RuntimeSprites.Ring);
            UiFactory.Stretch(m_MarkerRing.rectTransform);
            m_MarkerRing.raycastTarget = false;
        }

        static RectTransform Layer(string name, Transform parent)
        {
            var layer = UiFactory.Rect(name, parent);
            UiFactory.Stretch(layer);
            return layer;
        }

        void BuildHeader()
        {
            // 2026-12-18: "PUZZLES - AREA 2 OF 4" over the area's name, its tagline under it.
            m_Kicker = UiFactory.Text("Kicker", m_Root, 20f, Color.white, TextAlignmentOptions.TopLeft, true);
            TopLeft(m_Kicker.rectTransform, 74f, 26f, 1100f, 30f);
            m_Kicker.characterSpacing = 6f;
            m_Kicker.raycastTarget = false;
            m_Title = UiFactory.Text("Title", m_Root, 60f, Color.white, TextAlignmentOptions.TopLeft, true);
            TopLeft(m_Title.rectTransform, 70f, 54f, 1100f, 76f);
            m_Title.raycastTarget = false;
            m_Subtitle = UiFactory.Text("Subtitle", m_Root, 25f, Color.white, TextAlignmentOptions.TopLeft);
            TopLeft(m_Subtitle.rectTransform, 74f, 128f, 1100f, 40f);
            m_Subtitle.raycastTarget = false;

            // Totals, top right: a star and "7 / 18", the levels done under it.
            m_TotalsStar = UiFactory.Image("TotalsStar", m_Root, Color.white, RuntimeSprites.Star);
            var star = m_TotalsStar.rectTransform;
            star.anchorMin = star.anchorMax = new Vector2(1f, 1f);
            star.pivot = new Vector2(1f, 1f);
            star.sizeDelta = new Vector2(54f, 54f);
            m_TotalsStar.raycastTarget = false;
            m_Totals = UiFactory.Text("Totals", m_Root, 34f, Color.white, TextAlignmentOptions.TopRight, true);
            var totals = m_Totals.rectTransform;
            totals.anchorMin = totals.anchorMax = new Vector2(1f, 1f);
            totals.pivot = new Vector2(1f, 1f);
            totals.sizeDelta = new Vector2(520f, 110f);
            m_Totals.raycastTarget = false;

            m_TestingPill = UiFactory.Rect("Testing", m_Root);
            m_TestingPill.anchorMin = m_TestingPill.anchorMax = new Vector2(0.5f, 1f);
            m_TestingPill.pivot = new Vector2(0.5f, 1f);
            m_TestingPill.anchoredPosition = new Vector2(0f, -22f);
            m_TestingPill.sizeDelta = new Vector2(520f, 40f);
            var pill = UiFactory.Image("Fill", m_TestingPill, new Color(0.9f, 0.25f, 0.3f, 0.9f), RuntimeSprites.Rounded, true);
            UiFactory.Stretch(pill.rectTransform);
            pill.raycastTarget = false;
            m_Testing = UiFactory.Text("Label", m_TestingPill, 19f, Color.white);
            UiFactory.Stretch(m_Testing.rectTransform, 6f);
            m_Testing.fontStyle = FontStyles.Bold;
            m_Testing.raycastTarget = false;
        }

        static void TopLeft(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
        }

        void BuildCard()
        {
            m_Card = UiFactory.Rect("LevelCard", m_Root);
            m_CardFill = UiFactory.Image("Fill", m_Card, Color.white, RuntimeSprites.Rounded, true);
            Ignore(m_CardFill.rectTransform);
            UiFactory.Stretch(m_CardFill.rectTransform);
            m_CardFill.raycastTarget = true;
            m_CardBorder = UiFactory.Image("Border", m_Card, Color.white, RuntimeSprites.RoundedFrame, true);
            Ignore(m_CardBorder.rectTransform);
            UiFactory.Stretch(m_CardBorder.rectTransform);
            m_CardBorder.pixelsPerUnitMultiplier = 2.2f;
            m_CardBorder.raycastTarget = false;
            m_CardStripe = UiFactory.Image("Stripe", m_Card, Color.white, RuntimeSprites.Rounded, true);
            Ignore(m_CardStripe.rectTransform);
            m_CardStripe.rectTransform.anchorMin = new Vector2(0f, 1f);
            m_CardStripe.rectTransform.anchorMax = new Vector2(1f, 1f);
            m_CardStripe.rectTransform.offsetMin = new Vector2(24f, -12f);
            m_CardStripe.rectTransform.offsetMax = new Vector2(-24f, -5f);
            m_CardStripe.pixelsPerUnitMultiplier = 6f;
            m_CardStripe.raycastTarget = false;

            // 2026-12-09, second batch (user request): a simpler card. The title, a short blurb, the level's combo (its
            // communities joined by +), a few key viewers, the stars, Play. No tagline, level label, long description or best
            // run any more, and no intro pop-up in the level (this card is the pre-amble).
            var layout = m_Card.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(CardPadSide, CardPadSide, CardPadTop, CardPadBottom);
            layout.spacing = 12f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            m_CardTitle = CardText("Title", 44f, true);
            m_CardTitle.enableAutoSizing = true;
            m_CardTitle.fontSizeMin = 28f;
            m_CardTitle.fontSizeMax = 44f;
            m_CardTitle.textWrappingMode = TextWrappingModes.NoWrap;
            m_CardTitle.overflowMode = TextOverflowModes.Ellipsis;
            var titleLayout = m_CardTitle.gameObject.AddComponent<LayoutElement>();
            titleLayout.preferredHeight = titleLayout.minHeight = 54f;

            m_CardDescription = CardText("Blurb", 23f, false);
            m_CardDescription.lineSpacing = 6f;

            // 2026-12-18: who plays the level (its own streamer until it's beaten) and what beating it unlocks.
            m_StreamerRow = UiFactory.Rect("Streamer", m_Card);
            var streamerRow = m_StreamerRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            streamerRow.spacing = 14f;
            streamerRow.childAlignment = TextAnchor.MiddleLeft;
            streamerRow.childControlWidth = true;
            streamerRow.childControlHeight = true;
            streamerRow.childForceExpandWidth = false;
            streamerRow.childForceExpandHeight = false;
            var faceHolder = UiFactory.Rect("Face", m_StreamerRow);
            var faceLayout = faceHolder.gameObject.AddComponent<LayoutElement>();
            faceLayout.preferredWidth = faceLayout.minWidth = faceLayout.preferredHeight = faceLayout.minHeight = StreamerFaceSize;
            var faceMask = UiFactory.Image("Mask", faceHolder, new Color(1f, 1f, 1f, 0.08f), RuntimeSprites.Circle);
            UiFactory.Stretch(faceMask.rectTransform, 3f);
            faceMask.raycastTarget = false;
            faceMask.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            m_StreamerFace = UiFactory.Image("Portrait", faceMask.rectTransform, Color.white);
            UiFactory.Stretch(m_StreamerFace.rectTransform);
            m_StreamerFace.preserveAspect = true;
            m_StreamerFace.raycastTarget = false;
            m_StreamerRing = UiFactory.Image("Ring", faceHolder, Color.white, RuntimeSprites.Ring);
            UiFactory.Stretch(m_StreamerRing.rectTransform);
            m_StreamerRing.raycastTarget = false;
            m_StreamerText = UiFactory.Text("Text", m_StreamerRow, 19f, Color.white, TextAlignmentOptions.MidlineLeft);
            m_StreamerText.textWrappingMode = TextWrappingModes.Normal;
            m_StreamerText.lineSpacing = 4f;
            m_StreamerText.raycastTarget = false;
            m_StreamerText.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            // The level's own picture, when it has one (Puzzle Library > preview).
            m_Preview = UiFactory.Rect("Preview", m_Card);
            var previewLayout = m_Preview.gameObject.AddComponent<LayoutElement>();
            previewLayout.preferredHeight = previewLayout.minHeight = 100f;
            var previewBox = UiFactory.Image("Box", m_Preview, new Color(1f, 1f, 1f, 0.06f), RuntimeSprites.Rounded, true);
            UiFactory.Stretch(previewBox.rectTransform);
            previewBox.raycastTarget = false;
            m_PreviewPicture = UiFactory.Image("Picture", m_Preview, Color.white);
            UiFactory.Stretch(m_PreviewPicture.rectTransform, 6f);
            m_PreviewPicture.preserveAspect = true;
            m_PreviewPicture.raycastTarget = false;

            BuildCombo();
            m_KeyHeader = CardText("KeyViewersHeader", 18f, true);
            m_KeyHeader.characterSpacing = 4f;
            BuildKeyViewers();
            BuildStreak();

            for (int i = 0; i < 3; i++)
            {
                var row = UiFactory.Rect("Goal" + i, m_Card);
                var rowLayout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
                rowLayout.spacing = 10f;
                rowLayout.childAlignment = TextAnchor.MiddleLeft;
                rowLayout.childControlWidth = true;
                rowLayout.childControlHeight = true;
                rowLayout.childForceExpandWidth = false;
                rowLayout.childForceExpandHeight = false;
                var starImage = UiFactory.Image("Star", row, Color.white, RuntimeSprites.Star);
                starImage.preserveAspect = true;
                starImage.raycastTarget = false;
                var starLayout = starImage.gameObject.AddComponent<LayoutElement>();
                starLayout.preferredWidth = starLayout.minWidth = starLayout.preferredHeight = starLayout.minHeight = 28f;
                var text = UiFactory.Text("Text", row, 19f, Color.white, TextAlignmentOptions.MidlineLeft);
                text.textWrappingMode = TextWrappingModes.Normal;
                text.raycastTarget = false;
                text.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
                m_GoalRows.Add(row);
                m_GoalStars.Add(starImage);
                m_GoalTexts.Add(text);
            }

            m_CardLock = CardText("Locked", 21f, false);
            m_CardLock.fontStyle = FontStyles.Bold;
            // A level with a season in progress (2026-12-05: every level keeps its own save) says where it stands.
            m_CardSaved = CardText("Saved", 20f, false);
            m_CardSaved.fontStyle = FontStyles.Bold;

            var spacer = UiFactory.Rect("Spacer", m_Card);
            spacer.gameObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            m_Play = PopUpButton.Create(m_Card, "Play", Loc.Get("puzzles.play"), 300f, 76f, OnPlay, 32f);
            var playLayout = m_Play.gameObject.AddComponent<LayoutElement>();
            playLayout.preferredHeight = playLayout.minHeight = 76f;
            // Restart: a new season of the level, over its save (only while one is in progress).
            m_Restart = PopUpButton.Create(m_Card, "Restart", Loc.Get("puzzles.restart"), 300f, 56f, AskRestart, 22f, false);
            var restartLayout = m_Restart.gameObject.AddComponent<LayoutElement>();
            restartLayout.preferredHeight = restartLayout.minHeight = 56f;
            m_Restart.gameObject.SetActive(false);
            m_SkipTutorial = PopUpButton.Create(m_Card, "SkipTutorial", Loc.Get("puzzles.skip_tutorial"), 300f, 56f, AskSkipTutorial, 22f, false);
            var skipLayout = m_SkipTutorial.gameObject.AddComponent<LayoutElement>();
            skipLayout.preferredHeight = skipLayout.minHeight = 56f;
            PadShortcut.Bind(m_SkipTutorial.Button, PadAction.Audience);
        }

        TMP_Text CardText(string name, float size, bool header)
        {
            var text = UiFactory.Text(name, m_Card, size, Color.white, TextAlignmentOptions.TopLeft, header);
            text.textWrappingMode = TextWrappingModes.Normal;
            text.raycastTarget = false;
            return text;
        }

        static void Ignore(RectTransform rect) => rect.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;

        const float ChipHeight = 46f, ChipIcon = 36f, ChipPadLeft = 5f, ChipPadRight = 16f, ChipGap = 9f, ChipBorder = 2.5f;
        const float ChipLabelLeft = ChipPadLeft + ChipIcon + ChipGap, ChipFontMax = 21f, ChipFontMin = 15f;
        const float PlusWidth = 22f, ComboSpacing = 8f;
        const float KeyNameHeight = 40f, KeyNameGap = 6f;

        /// <summary>The combo row: up to three community pills joined by "+".</summary>
        void BuildCombo()
        {
            m_ComboRow = UiFactory.Rect("Combo", m_Card);
            var row = m_ComboRow.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = ComboSpacing;
            row.childAlignment = TextAnchor.MiddleLeft;
            row.childControlWidth = true;
            row.childControlHeight = true;
            row.childForceExpandWidth = false;
            row.childForceExpandHeight = false;
            var rowLayout = m_ComboRow.gameObject.AddComponent<LayoutElement>();
            rowLayout.preferredHeight = rowLayout.minHeight = ChipHeight;

            for (int i = 0; i < MaxCombo; i++)
            {
                if (i > 0)
                {
                    var plus = UiFactory.Text("Plus" + i, m_ComboRow, 30f, Color.white, TextAlignmentOptions.Center, true);
                    plus.text = "+";
                    plus.raycastTarget = false;
                    var plusLayout = plus.gameObject.AddComponent<LayoutElement>();
                    plusLayout.preferredWidth = plusLayout.minWidth = PlusWidth;
                    plusLayout.preferredHeight = plusLayout.minHeight = ChipHeight;
                    m_ComboPlus.Add(plus);
                }

                var chip = new ComboChip { Root = UiFactory.Rect("Chip" + i, m_ComboRow) };
                chip.Layout = chip.Root.gameObject.AddComponent<LayoutElement>();
                chip.Layout.preferredHeight = chip.Layout.minHeight = ChipHeight;
                // A pill: the community's colour as a thin border round a dark tint of it.
                chip.Border = UiFactory.Image("Border", chip.Root, Color.white, RuntimeSprites.Rounded, true);
                UiFactory.Stretch(chip.Border.rectTransform);
                chip.Border.pixelsPerUnitMultiplier = 0.9f;
                chip.Border.raycastTarget = true; // hover: the community's rules
                chip.Fill = UiFactory.Image("Fill", chip.Root, Color.white, RuntimeSprites.Rounded, true);
                UiFactory.Stretch(chip.Fill.rectTransform, ChipBorder);
                chip.Fill.pixelsPerUnitMultiplier = 0.9f;
                chip.Fill.raycastTarget = false;
                // The community's icon on a small white disc, as on the chat avatars' badges (the icon art is drawn for it).
                chip.IconBack = UiFactory.Image("IconBack", chip.Root, Color.white, RuntimeSprites.Circle);
                chip.IconBack.raycastTarget = false;
                var back = chip.IconBack.rectTransform;
                back.anchorMin = back.anchorMax = new Vector2(0f, 0.5f);
                back.pivot = new Vector2(0f, 0.5f);
                back.sizeDelta = new Vector2(ChipIcon, ChipIcon);
                back.anchoredPosition = new Vector2(ChipPadLeft, 0f);
                chip.Icon = UiFactory.Image("Icon", back, Color.white);
                UiFactory.Stretch(chip.Icon.rectTransform, 4f);
                chip.Icon.preserveAspect = true;
                chip.Icon.raycastTarget = false;
                chip.Label = UiFactory.Text("Label", chip.Root, ChipFontMax, Color.white, TextAlignmentOptions.MidlineLeft);
                chip.Label.fontStyle = FontStyles.Bold;
                chip.Label.textWrappingMode = TextWrappingModes.NoWrap;
                chip.Label.overflowMode = TextOverflowModes.Ellipsis;
                chip.Label.raycastTarget = false;
                var label = chip.Label.rectTransform;
                label.anchorMin = new Vector2(0f, 0f);
                label.anchorMax = new Vector2(1f, 1f);
                label.offsetMin = new Vector2(ChipLabelLeft, 0f);
                label.offsetMax = new Vector2(-ChipPadRight, 0f);
                chip.Tip = chip.Border.gameObject.AddComponent<TooltipTrigger>();
                var captured = chip;
                chip.Tip.Provider = () => CommunityVisuals.Tooltip(captured.Community);
                m_Chips.Add(chip);
            }
        }

        /// <summary>The key viewers' row (laid out by hand in <see cref="PaintKeyViewers"/>).</summary>
        void BuildKeyViewers()
        {
            m_KeyRow = UiFactory.Rect("KeyViewers", m_Card);
            m_KeyRowLayout = m_KeyRow.gameObject.AddComponent<LayoutElement>();
            m_KeyRowLayout.preferredHeight = m_KeyRowLayout.minHeight = 150f;
            for (int i = 0; i < KeySlots; i++) m_KeyTiles.Add(BuildKeyTile(i));
        }

        KeyTile BuildKeyTile(int index)
        {
            var tile = new KeyTile { Root = UiFactory.Rect("Viewer" + index, m_KeyRow) };
            tile.Root.anchorMin = tile.Root.anchorMax = new Vector2(0f, 1f);
            tile.Root.pivot = new Vector2(0.5f, 1f);
            // The swap fades the whole spot (face, badges and name).
            tile.Group = tile.Root.gameObject.AddComponent<CanvasGroup>();

            // Pivot in the middle, so the swap's slight shrink and grow is about the face's centre.
            tile.Face = UiFactory.Rect("Face", tile.Root);
            tile.Face.anchorMin = tile.Face.anchorMax = new Vector2(0.5f, 1f);
            tile.Face.pivot = new Vector2(0.5f, 0.5f);
            tile.Glow = UiFactory.Image("Glow", tile.Face, Color.white, RuntimeSprites.Glow);
            Centre(tile.Glow.rectTransform, 1.55f);
            tile.Glow.raycastTarget = false;
            tile.Mask = UiFactory.Image("Mask", tile.Face, Color.white, RuntimeSprites.Circle);
            UiFactory.Stretch(tile.Mask.rectTransform, 5f);
            tile.Mask.raycastTarget = true; // hover: the viewer's card
            tile.Mask.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            tile.Art = UiFactory.Image("Art", tile.Mask.rectTransform, Color.white);
            tile.Art.preserveAspect = true;
            tile.Art.raycastTarget = false;
            tile.Letter = UiFactory.Text("Letter", tile.Mask.rectTransform, 40f, Color.white, TextAlignmentOptions.Center, true);
            UiFactory.Stretch(tile.Letter.rectTransform);
            tile.Letter.raycastTarget = false;
            tile.Ring = UiFactory.Image("Ring", tile.Face, Color.white, RuntimeSprites.Ring);
            UiFactory.Stretch(tile.Ring.rectTransform);
            tile.Ring.raycastTarget = false;

            // Its communities: small badges fanned along the bottom of the ring, as on the chat avatars.
            for (int b = 0; b < MaxBadges; b++)
            {
                var badge = UiFactory.Image("Badge" + b, tile.Face, Color.white, RuntimeSprites.Circle);
                badge.raycastTarget = false;
                badge.rectTransform.anchorMin = badge.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                var badgeIcon = UiFactory.Image("Icon", badge.rectTransform, Color.white);
                UiFactory.Stretch(badgeIcon.rectTransform, 4f);
                badgeIcon.preserveAspect = true;
                badgeIcon.raycastTarget = false;
                var badgeRing = UiFactory.Image("Ring", badge.rectTransform, Color.white, RuntimeSprites.Ring);
                UiFactory.Stretch(badgeRing.rectTransform);
                badgeRing.raycastTarget = false;
                tile.Badges.Add(badge);
                tile.BadgeIcons.Add(badgeIcon);
                tile.BadgeRings.Add(badgeRing);
            }

            tile.Name = UiFactory.Text("Name", tile.Root, 17f, Color.white, TextAlignmentOptions.Top);
            tile.Name.textWrappingMode = TextWrappingModes.Normal;
            tile.Name.enableAutoSizing = true;
            tile.Name.fontSizeMin = 11f;
            tile.Name.fontSizeMax = 17f;
            tile.Name.overflowMode = TextOverflowModes.Ellipsis;
            tile.Name.raycastTarget = false;
            var name = tile.Name.rectTransform;
            name.anchorMin = name.anchorMax = new Vector2(0.5f, 1f);
            name.pivot = new Vector2(0.5f, 1f);

            tile.Tip = tile.Mask.gameObject.AddComponent<TooltipTrigger>();
            tile.Tip.Provider = () => tile.Mystery ? Loc.Get("puzzles.key_mystery_tip") : GuestVisuals.Tooltip(tile.Type, catalogue: true);
            // While a face is hovered (its card's pop-up is open), the faces don't swap.
            var events = tile.Mask.gameObject.AddComponent<EventTrigger>();
            AddTrigger(events, EventTriggerType.PointerEnter, () => tile.Hovered = true);
            AddTrigger(events, EventTriggerType.PointerExit, () => tile.Hovered = false);
            return tile;
        }

        void BuildFooter()
        {
            m_Back = PopUpButton.Create(m_Root, "Back", Loc.Get("common.back"), 220f, 64f, GoBack, 24f, false);
            var back = m_Back.Rect;
            back.anchorMin = back.anchorMax = new Vector2(0f, 0f);
            back.pivot = new Vector2(0f, 0f);
            back.anchoredPosition = new Vector2(60f, 44f);
            // No controls hint along the bottom any more ("Arrow keys to choose · Enter to play · Esc to go back"; removed
            // 2026-12-09): the keys still work. No Free Play button either (removed 2026-12-19): a beaten level can be
            // replayed with any streamer, and its set opens in Endless and Versus the AI.
        }

        // ================================================================== the areas (2026-12-18)

        /// <summary>
        /// The area icons (2026-12-19): one pair, an exit and an entry, per stretch of road that crosses from one area into the
        /// next (made as the library needs them; the rest are hidden).
        /// </summary>
        void EnsureGates()
        {
            int pairs = 0;
            for (int seg = 0; seg + 1 < Count; seg++)
            {
                if (SectionOf(seg) == SectionOf(seg + 1)) continue;
                for (int side = 0; side < 2; side++)
                {
                    int index = pairs * 2 + side;
                    if (index >= m_Gates.Count) m_Gates.Add(BuildGate(index));
                    var gate = m_Gates[index];
                    gate.Seg = seg;
                    gate.Forward = side == 0;
                    gate.Section = gate.Forward ? SectionOf(seg) : SectionOf(seg + 1);
                    gate.Target = gate.Forward ? SectionOf(seg + 1) : SectionOf(seg);
                    gate.Root.gameObject.SetActive(true);
                }
                pairs++;
            }
            m_GateCount = pairs * 2;
            for (int i = m_GateCount; i < m_Gates.Count; i++) m_Gates[i].Root.gameObject.SetActive(false);
        }

        Gate BuildGate(int index)
        {
            var gate = new Gate();
            gate.Root = UiFactory.Rect("AreaGate" + index, m_NodeLayer);
            gate.Root.anchorMin = gate.Root.anchorMax = new Vector2(0.5f, 0.5f);
            gate.Body = UiFactory.Rect("Body", gate.Root);
            UiFactory.Stretch(gate.Body);

            gate.Rays = UiFactory.Image("Rays", gate.Body, new Color(1f, 1f, 1f, 0f), RuntimeSprites.Rays);
            Centre(gate.Rays.rectTransform, 2.2f);
            gate.Rays.raycastTarget = false;
            gate.Shadow = UiFactory.Image("Shadow", gate.Body, new Color(0f, 0f, 0f, 0.45f), RuntimeSprites.Glow);
            Centre(gate.Shadow.rectTransform, 1.5f);
            gate.Shadow.rectTransform.anchoredPosition = new Vector2(0f, -8f);
            gate.Shadow.raycastTarget = false;
            gate.Fill = UiFactory.Image("Fill", gate.Body, Color.white, RuntimeSprites.Circle);
            Centre(gate.Fill.rectTransform, 0.9f);
            gate.Fill.raycastTarget = true;
            gate.Ring = UiFactory.Image("Ring", gate.Body, Color.white, RuntimeSprites.Ring);
            Centre(gate.Ring.rectTransform, 1f);
            gate.Ring.raycastTarget = false;
            gate.Icon = UiFactory.Image("Icon", gate.Body, Color.white, RuntimeSprites.BoldArrow);
            Centre(gate.Icon.rectTransform, 0.56f);
            gate.Icon.preserveAspect = true;
            gate.Icon.raycastTarget = false;
            gate.Lock = UiFactory.Image("Lock", gate.Body, Color.white, RuntimeSprites.Padlock);
            Centre(gate.Lock.rectTransform, 0.5f);
            gate.Lock.preserveAspect = true;
            gate.Lock.raycastTarget = false;

            // The small arrow beside it, nudging towards the edge it leads over.
            gate.Nudge = UiFactory.Rect("Nudge", gate.Root);
            gate.NudgeArrow = UiFactory.Image("Arrow", gate.Nudge, Color.white, RuntimeSprites.Chevron);
            UiFactory.Stretch(gate.NudgeArrow.rectTransform);
            gate.NudgeArrow.preserveAspect = true;
            gate.NudgeArrow.raycastTarget = false;

            gate.NewTag = UiFactory.Image("New", gate.Body, Color.white, RuntimeSprites.Rounded, true);
            var tag = gate.NewTag.rectTransform;
            tag.anchorMin = tag.anchorMax = new Vector2(0.5f, 1f);
            tag.pivot = new Vector2(0.5f, 0f);
            tag.sizeDelta = new Vector2(84f, 32f);
            tag.anchoredPosition = new Vector2(0f, 6f);
            gate.NewTag.pixelsPerUnitMultiplier = 3f;
            gate.NewTag.raycastTarget = false;
            gate.NewLabel = UiFactory.Text("Label", tag, 17f, Color.white, TextAlignmentOptions.Center, true);
            UiFactory.Stretch(gate.NewLabel.rectTransform, 2f);
            gate.NewLabel.raycastTarget = false;

            gate.Label = UiFactory.Text("Name", gate.Root, 19f, Color.white, TextAlignmentOptions.Top);
            gate.LabelRect = gate.Label.rectTransform;
            gate.LabelRect.anchorMin = gate.LabelRect.anchorMax = new Vector2(0.5f, 0f);
            gate.LabelRect.pivot = new Vector2(0.5f, 1f);
            gate.Label.textWrappingMode = TextWrappingModes.Normal;
            gate.Label.raycastTarget = false;

            gate.Button = gate.Fill.gameObject.AddComponent<Button>();
            gate.Button.transition = Selectable.Transition.None;
            var nav = gate.Button.navigation;
            nav.mode = Navigation.Mode.None;
            gate.Button.navigation = nav;
            gate.Button.onClick.AddListener(() => OnGateClicked(gate));
            var events = gate.Fill.gameObject.AddComponent<EventTrigger>();
            AddTrigger(events, EventTriggerType.PointerEnter, () => OnGateHover(gate, true));
            AddTrigger(events, EventTriggerType.PointerExit, () => OnGateHover(gate, false));
            var tip = gate.Fill.gameObject.AddComponent<TooltipTrigger>();
            tip.Provider = () => AreaTooltip(gate.Target);
            return gate;
        }

        /// <summary>The area's name across the map when you arrive in it: a band with "AREA 2", the name and its tagline.</summary>
        void BuildBanner()
        {
            m_Banner = UiFactory.Rect("AreaBanner", m_MapArea);
            m_Banner.anchorMin = new Vector2(0f, 0.5f);
            m_Banner.anchorMax = new Vector2(1f, 0.5f);
            m_Banner.pivot = new Vector2(0.5f, 0.5f);
            m_Banner.sizeDelta = new Vector2(0f, 190f);
            m_BannerGroup = m_Banner.gameObject.AddComponent<CanvasGroup>();
            m_BannerGroup.blocksRaycasts = false;
            m_BannerGroup.interactable = false;
            m_BannerBand = UiFactory.Image("Band", m_Banner, new Color(0f, 0f, 0f, 0.55f), RuntimeSprites.Rounded, true);
            UiFactory.Stretch(m_BannerBand.rectTransform);
            m_BannerBand.raycastTarget = false;
            m_BannerKicker = UiFactory.Text("Kicker", m_Banner, 22f, Color.white, TextAlignmentOptions.Center, true);
            UiFactory.Place(m_BannerKicker.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(20f, -50f), new Vector2(-20f, -16f));
            m_BannerKicker.characterSpacing = 8f;
            m_BannerKicker.raycastTarget = false;
            m_BannerName = UiFactory.Text("Name", m_Banner, 66f, Color.white, TextAlignmentOptions.Center, true);
            UiFactory.Place(m_BannerName.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(20f, -42f), new Vector2(-20f, 40f));
            m_BannerName.raycastTarget = false;
            m_BannerTagline = UiFactory.Text("Tagline", m_Banner, 24f, Color.white, TextAlignmentOptions.Center);
            UiFactory.Place(m_BannerTagline.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(20f, 14f), new Vector2(-20f, 50f));
            m_BannerTagline.raycastTarget = false;
            m_Banner.gameObject.SetActive(false);
        }

        int SectionCount => Library.SectionCount;

        /// <summary>The area a level is in (0 for a library without areas).</summary>
        int SectionOf(int levelIndex) => Library.SectionOfLevel(levelIndex);

        PuzzleAreaLook AreaLook(int section, PuzzleMapLook look) => look.Area(Library.Section(section).id);

        /// <summary>The area can be reached: its first level is open on the map.</summary>
        bool SectionOpen(int section)
        {
            Library.SectionRange(section, out int first, out int count);
            return count > 0 && ShownUnlocked(first);
        }

        /// <summary>Stars earned / stars there are in an area (as the map shows them).</summary>
        void SectionStars(int section, out int stars, out int max)
        {
            stars = max = 0;
            for (int i = 0; i < Count; i++)
            {
                if (SectionOf(i) != section) continue;
                stars += CountBits((int)ShownStars(i));
                max += PuzzleProgress.MaxStars(i);
            }
        }

        /// <summary>An area's pop-up (on the map icons leading to it): its name, tagline, stars, and what opens it while it's locked.</summary>
        string AreaTooltip(int section)
        {
            var area = Library.Section(section);
            var tip = TipText.Titled(area.Name());
            tip.Line(area.Tagline());
            if (!SectionOpen(section))
            {
                Library.SectionRange(section, out int first, out _);
                tip.Warn(first > 0 ? Loc.Get("puzzles.area_locked", "level", "<b>" + LevelName(first - 1) + "</b>") : Loc.Get("puzzles.locked"));
            }
            else
            {
                SectionStars(section, out int stars, out int max);
                if (max > 0) tip.Detail(Loc.Get("puzzles.area_stars", "stars", stars, "max", max));
            }
            return tip;
        }

        /// <summary>The way back is always open; the way on opens with the next area's first level (or when the celebration opens it).</summary>
        bool GateOpen(Gate gate) => !gate.Forward || ShownUnlocked(gate.Seg + 1) || m_OpenedGates.Contains(gate.Seg);

        /// <summary>The exit icon on road segment <paramref name="seg"/> (from the last level of an area into the next), or null.</summary>
        Gate ExitGate(int seg)
        {
            for (int i = 0; i < m_GateCount; i += 2)
                if (m_Gates[i].Seg == seg) return m_Gates[i];
            return null;
        }

        /// <summary>The entry icon on road segment <paramref name="seg"/>, or null.</summary>
        Gate EntryGate(int seg)
        {
            for (int i = 1; i < m_GateCount; i += 2)
                if (m_Gates[i].Seg == seg) return m_Gates[i];
            return null;
        }

        /// <summary>The icon in area <paramref name="section"/> that leads to area <paramref name="target"/>, or null.</summary>
        Gate GateTo(int section, int target)
        {
            for (int i = 0; i < m_GateCount; i++)
                if (m_Gates[i].Section == section && m_Gates[i].Target == target) return m_Gates[i];
            return null;
        }

        /// <summary>The area's page has a way back on its left edge / a way on at its right edge.</summary>
        bool HasEntry(int section)
        {
            for (int i = 1; i < m_GateCount; i += 2)
                if (m_Gates[i].Section == section) return true;
            return false;
        }

        bool HasExit(int section)
        {
            for (int i = 0; i < m_GateCount; i += 2)
                if (m_Gates[i].Section == section) return true;
            return false;
        }

        static float GateSize(PuzzleMapLook look) => look.nodeSize * Mathf.Clamp(look.gateScale, 0.3f, 2f);

        static float GateLabelWidth(PuzzleMapLook look) => Mathf.Max(150f, GateSize(look) * 1.7f);

        void PaintGates(PuzzleMapLook look)
        {
            for (int i = 0; i < m_GateCount; i++) PaintGate(m_Gates[i], look);
        }

        /// <summary>
        /// An area icon: a round badge in the colours of the area it leads to, with that area's icon (or an arrow pointing the
        /// way), "NEXT AREA" / "BACK" over the area's name under it, a small arrow nudging towards the edge, and NEW while the
        /// next area has a level you haven't played. Locked: a padlock, greyed out.
        /// </summary>
        void PaintGate(Gate gate, PuzzleMapLook look)
        {
            var area = AreaLook(gate.Target, look);
            var accent = area.Accent(look);
            bool open = GateOpen(gate);
            gate.Fill.sprite = look.gateArt != null ? look.gateArt : look.nodeArt != null ? look.nodeArt : RuntimeSprites.Circle;
            gate.Fill.color = open ? look.nodeFill : look.nodeLockedFill;
            gate.Ring.sprite = look.nodeRingArt != null ? look.nodeRingArt : RuntimeSprites.Ring;
            gate.Ring.color = open ? accent : look.nodeLockedRing;
            gate.Rays.color = new Color(accent.r, accent.g, accent.b, gate.Rays.color.a);

            // Inside: the area's own icon in its own colours, else an arrow (turned round on the way back).
            bool own = area.icon != null;
            gate.Icon.gameObject.SetActive(open);
            gate.Icon.sprite = own ? area.icon : look.gateArrow != null ? look.gateArrow : RuntimeSprites.BoldArrow;
            gate.Icon.color = own ? Color.white : look.nodeText;
            gate.Icon.rectTransform.localScale = new Vector3(!own && !gate.Forward ? -1f : 1f, 1f, 1f);
            gate.Lock.sprite = look.lockArt != null ? look.lockArt : RuntimeSprites.Padlock;
            gate.Lock.color = new Color(1f, 1f, 1f, 0.75f);
            gate.Lock.rectTransform.localScale = Vector3.one;
            gate.Lock.gameObject.SetActive(!open);

            gate.Nudge.gameObject.SetActive(open && look.gateNudge);
            gate.NudgeArrow.color = new Color(accent.r, accent.g, accent.b, 0.9f);
            gate.Nudge.localScale = new Vector3(gate.Forward ? 1f : -1f, 1f, 1f);

            var ink = open ? look.textColour : new Color(look.textColour.r, look.textColour.g, look.textColour.b, 0.45f);
            var kicker = ColorUtility.ToHtmlStringRGBA(open ? accent : ink);
            string way = Loc.Get(gate.Forward ? "puzzles.gate_next" : "puzzles.gate_back");
            gate.Label.text = $"<size=72%><allcaps><color=#{kicker}>{way}</color></allcaps></size>\n<b>{Library.Section(gate.Target).Name()}</b>";
            gate.Label.color = ink;

            bool isNew = gate.Forward && open && IsNew(gate.Seg + 1);
            gate.NewTag.gameObject.SetActive(isNew);
            gate.NewTag.color = look.newTag;
            gate.NewLabel.text = Loc.Get("puzzles.new");
            gate.NewLabel.color = Color.white;
        }

        /// <summary>Where the area icons sit: on the road, at each page's edge (inside the soft fade), sized to the nodes.</summary>
        void LayoutGates(PuzzleMapLook look, Vector2 size)
        {
            float gate = GateSize(look);
            float label = GateLabelWidth(look);
            for (int i = 0; i < m_GateCount; i++)
            {
                var g = m_Gates[i];
                float x = g.Section * size.x + (g.Forward ? m_ExitX : m_EntryX);
                g.T = RoadTAtX(g.Seg, x);
                g.Position = RoadPoint(g.Seg, g.T);
                g.Root.anchoredPosition = g.Position;
                g.Root.sizeDelta = new Vector2(gate, gate);
                g.Nudge.anchorMin = g.Nudge.anchorMax = new Vector2(0.5f, 0.5f);
                g.Nudge.sizeDelta = new Vector2(gate * 0.26f, gate * 0.34f);
                g.Nudge.anchoredPosition = new Vector2((g.Forward ? 1f : -1f) * gate * 0.66f, 0f);
                g.LabelRect.sizeDelta = new Vector2(label, 84f);
                g.LabelRect.anchoredPosition = new Vector2(0f, -8f);
                g.Label.fontSize = Mathf.Clamp(look.nodeSize * 0.16f, 15f, 22f);
            }
        }

        /// <summary>The point along road segment <paramref name="seg"/> (0-1) where the road reaches <paramref name="x"/>.</summary>
        float RoadTAtX(int seg, float x)
        {
            float lo = 0f, hi = 1f;
            bool rising = RoadPoint(seg, 1f).x >= RoadPoint(seg, 0f).x;
            for (int k = 0; k < 24; k++)
            {
                float mid = (lo + hi) * 0.5f;
                if ((RoadPoint(seg, mid).x < x) == rising) lo = mid;
                else hi = mid;
            }
            return (lo + hi) * 0.5f;
        }

        void OnGateHover(Gate gate, bool hovered)
        {
            gate.Hovered = hovered;
            if (hovered && m_Celebration == null && GateOpen(gate)) AudioService.Play(Sfx.Hover);
        }

        /// <summary>An area icon: on to the next area (once it's open) or back to the one before; the map slides there.</summary>
        void OnGateClicked(Gate gate)
        {
            if (m_Celebration != null)
            {
                m_SkipCelebration = true;
                return;
            }
            if (!GateOpen(gate))
            {
                // Not reached yet: it shakes (its pop-up says which level opens it).
                gate.Shake = 1f;
                AudioService.Play(Sfx.Error);
                return;
            }
            gate.Punch = 0.6f;
            GoToSection(gate.Target);
        }

        /// <summary>Every frame: hover growth, NEW pulse, shakes and punches, the hover rays, and the nudging arrow.</summary>
        void AnimateGates(PuzzleMapLook look)
        {
            float now = Time.unscaledTime, dt = Time.unscaledDeltaTime;
            float size = GateSize(look);
            for (int i = 0; i < m_GateCount; i++)
            {
                var g = m_Gates[i];
                bool open = GateOpen(g);
                float scale = g.Hovered && open ? 1.1f : 1f;
                if (g.NewTag.gameObject.activeSelf && look.newPulse > 0f) scale *= 1f + (Mathf.Sin(now * 4f + i) * 0.5f + 0.5f) * look.newPulse;
                g.Punch = Mathf.MoveTowards(g.Punch, 0f, dt * 2.6f);
                scale *= 1f + Mathf.Sin(g.Punch * Mathf.PI) * 0.35f * g.Punch;
                g.Body.localScale = Vector3.one * Mathf.Lerp(g.Body.localScale.x, scale, 1f - Mathf.Exp(-dt * 14f));
                g.Shake = Mathf.MoveTowards(g.Shake, 0f, dt * 2.2f);
                g.Body.localRotation = Quaternion.Euler(0f, 0f, g.Shake > 0f ? Mathf.Sin(now * 60f) * 14f * g.Shake : 0f);

                var rays = g.Rays.color;
                float raysAlpha = g.Hovered && open ? 0.3f : 0f;
                g.Rays.color = new Color(rays.r, rays.g, rays.b, Mathf.Lerp(rays.a, raysAlpha, 1f - Mathf.Exp(-dt * 8f)));
                g.Rays.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -now * 18f);

                if (g.Nudge.gameObject.activeSelf)
                {
                    float bob = (Mathf.Sin(now * 4.2f + i) * 0.5f + 0.5f) * size * 0.08f;
                    g.Nudge.anchoredPosition = new Vector2((g.Forward ? 1f : -1f) * (size * 0.66f + bob), 0f);
                }
                if (g.NewTag.gameObject.activeSelf)
                    g.NewTag.rectTransform.anchoredPosition = new Vector2(0f, 6f + Mathf.Abs(Mathf.Sin(now * 3.2f + i)) * 6f);
            }
        }

        /// <summary>
        /// The map slides to another area (an area icon, or the selected level is in another area): its background fades in and
        /// (with <paramref name="announce"/>) its name crosses the map.
        /// </summary>
        void SetSection(int section, bool announce, bool newlyOpened = false)
        {
            section = Mathf.Clamp(section, 0, Mathf.Max(0, SectionCount - 1));
            var look = PuzzleMapLook.OrDefault;
            if (section == m_Section && !newlyOpened) return;
            bool changed = section != m_Section;
            m_Section = section;
            if (changed) FadeBackgroundTo(section, look);
            PaintHeader(look);
            if (announce && look.areaBanner && SectionCount > 1) ShowBanner(section, newlyOpened, look);
        }

        /// <summary>An area icon: to that area's last-picked level, else its furthest open one (your streamer walks there).</summary>
        void GoToSection(int section)
        {
            if (m_Celebration != null)
            {
                m_SkipCelebration = true;
                return;
            }
            if (section < 0 || section >= SectionCount || section == m_Section) return;
            if (!SectionOpen(section))
            {
                // Not reached yet: the icon leading there shakes.
                var gate = GateTo(m_Section, section);
                if (gate != null) gate.Shake = 1f;
                AudioService.Play(Sfx.Error);
                return;
            }
            Library.SectionRange(section, out int first, out int count);
            int target = -1;
            if (m_LastInSection.TryGetValue(section, out int last) && SectionOf(last) == section && ShownUnlocked(last)) target = last;
            // No level remembered there: the area's furthest open one.
            if (target < 0)
                for (int i = first; i < first + count; i++)
                    if (ShownUnlocked(i)) target = i;
            if (target >= 0) Select(target, true);
        }

        void ShowBanner(int section, bool newlyOpened, PuzzleMapLook look)
        {
            if (m_BannerRoutine != null) StopCoroutine(m_BannerRoutine);
            var area = AreaLook(section, look);
            m_BannerBand.color = look.areaBannerBand;
            m_BannerKicker.text = newlyOpened ? Loc.Get("puzzles.area_new") : Loc.Get("puzzles.area_kicker", "area", section + 1, "count", SectionCount);
            m_BannerKicker.color = newlyOpened ? look.starColour : look.textColour;
            m_BannerName.text = Library.Section(section).Name();
            m_BannerName.color = area.Accent(look);
            m_BannerTagline.text = Library.Section(section).Tagline();
            m_BannerTagline.color = look.textColour;
            m_BannerRoutine = StartCoroutine(BannerRoutine(look));
        }

        IEnumerator BannerRoutine(PuzzleMapLook look)
        {
            m_Banner.gameObject.SetActive(true);
            m_Banner.SetAsLastSibling();
            float slide = 0.32f, hold = Mathf.Max(0.3f, look.areaBannerSeconds), fade = 0.4f;
            float start = Time.unscaledTime;
            while (true)
            {
                float t = Time.unscaledTime - start;
                float alpha, x;
                if (t < slide)
                {
                    float e = UITween.EaseOutCubic(t / slide);
                    alpha = e;
                    x = Mathf.Lerp(160f, 0f, e);
                }
                else if (t < slide + hold)
                {
                    alpha = 1f;
                    x = 0f;
                }
                else if (t < slide + hold + fade)
                {
                    float e = (t - slide - hold) / fade;
                    alpha = 1f - e;
                    x = Mathf.Lerp(0f, -120f, e * e);
                }
                else break;
                m_BannerGroup.alpha = alpha;
                m_Banner.anchoredPosition = new Vector2(x, 0f);
                yield return null;
            }
            m_Banner.gameObject.SetActive(false);
            m_BannerRoutine = null;
        }

        /// <summary>Sets a background layer to an area's colours and picture.</summary>
        void PaintBack(BackLayer layer, int section, PuzzleMapLook look)
        {
            var area = AreaLook(section, look);
            var top = area.Top(look);
            var bottom = area.Bottom(look);
            if (layer.Texture == null || layer.Top != top || layer.Bottom != bottom)
            {
                if (layer.Texture == null)
                    layer.Texture = new Texture2D(2, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
                for (int y = 0; y < 64; y++)
                {
                    var c = Color.Lerp(bottom, top, y / 63f);
                    layer.Texture.SetPixel(0, y, c);
                    layer.Texture.SetPixel(1, y, c);
                }
                layer.Texture.Apply();
                layer.Gradient.sprite = Sprite.Create(layer.Texture, new Rect(0, 0, 2, 64), new Vector2(0.5f, 0.5f), 100f);
                layer.Top = top;
                layer.Bottom = bottom;
            }
            layer.Gradient.color = Color.white;
            var art = area.Background(look);
            layer.Art.gameObject.SetActive(art != null);
            layer.Art.sprite = art;
            layer.Art.color = area.BackgroundTint(look);
            layer.Section = section;
            // Sized at once, so a new picture never shows a frame at the wrong size (Update keeps it fitted after that).
            if (TryVisibleRect(layer.Root, out var screen)) LayoutBackArt(layer, look, screen);
        }

        /// <summary>The background straight to an area (opening the map, a skin change).</summary>
        void SnapBackground(int section, PuzzleMapLook look)
        {
            if (m_BackFade != null) StopCoroutine(m_BackFade);
            m_BackFade = null;
            PaintBack(m_Backs[m_BackFront], section, look);
            m_Backs[m_BackFront].Group.alpha = 1f;
            m_Backs[m_BackFront].Root.SetAsLastSibling();
            var back = m_Backs[1 - m_BackFront];
            back.Group.alpha = 0f;
            back.Section = -1;
        }

        /// <summary>The next area's background fades in over the current one.</summary>
        void FadeBackgroundTo(int section, PuzzleMapLook look)
        {
            if (m_Backs[m_BackFront].Section == section && m_BackFade == null) return;
            if (m_BackFade != null) StopCoroutine(m_BackFade);
            var from = m_Backs[m_BackFront];
            m_BackFront = 1 - m_BackFront;
            var to = m_Backs[m_BackFront];
            PaintBack(to, section, look);
            to.Root.SetAsLastSibling();
            float startAlpha = to.Group.alpha;
            float seconds = UITween.Scaled(look.areaFadeSeconds);
            m_BackFade = StartCoroutine(UITween.Run(seconds, t =>
            {
                to.Group.alpha = Mathf.Lerp(startAlpha, 1f, UITween.EaseInOut(t));
                if (t >= 1f)
                {
                    from.Group.alpha = 0f;
                    m_BackFade = null;
                }
            }));
            if (seconds <= 0f)
            {
                to.Group.alpha = 1f;
                from.Group.alpha = 0f;
                m_BackFade = null;
            }
        }

        /// <summary>Each area's own map picture, on its page of the strip (it slides with the road and the levels).</summary>
        void LayoutPages(PuzzleMapLook look, Vector2 size)
        {
            int count = SectionCount;
            while (m_PageArts.Count < count)
            {
                var art = UiFactory.Image("Page" + (m_PageArts.Count + 1), m_PageLayer, Color.white);
                art.preserveAspect = true;
                art.raycastTarget = false;
                art.rectTransform.anchorMin = art.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                m_PageArts.Add(art);
            }
            for (int i = 0; i < m_PageArts.Count; i++)
            {
                var art = m_PageArts[i];
                var area = i < count ? AreaLook(i, look) : null;
                var sprite = area != null ? area.MapArt(look) : null;
                art.gameObject.SetActive(sprite != null);
                if (sprite == null) continue;
                art.sprite = sprite;
                art.color = area.MapArtTint(look);
                art.rectTransform.anchoredPosition = new Vector2(i * size.x, 0f);
                art.rectTransform.sizeDelta = size;
            }
        }

        /// <summary>
        /// Every frame: the strip slides toward the current area (eased), the backgrounds drift a little with it, and the
        /// sparkles take the area's colour.
        /// </summary>
        void AnimateSections(PuzzleMapLook look)
        {
            float width = m_MapArea.rect.width;
            if (!(width > 1f)) return;
            float smooth = Mathf.Max(0.05f, look.areaSlideSeconds * 0.32f);
            m_Scroll = Mathf.SmoothDamp(m_Scroll, m_Section, ref m_ScrollVelocity, smooth, Mathf.Infinity, Time.unscaledDeltaTime);
            if (Mathf.Abs(m_Scroll - m_Section) < 0.0005f && Mathf.Abs(m_ScrollVelocity) < 0.001f) m_Scroll = m_Section;
            m_Strip.anchoredPosition = new Vector2(-m_Scroll * width, 0f);
            foreach (var layer in m_Backs)
            {
                if (layer == null || layer.Section < 0) continue;
                if (TryVisibleRect(layer.Root, out var screen)) LayoutBackArt(layer, look, screen);
            }
        }

        static readonly Vector3[] s_Corners = new Vector3[4];
        RectTransform m_CanvasRect;

        /// <summary>
        /// The part of the screen you can see (the whole root canvas, past the 16:9 frame on wide or tall screens), in
        /// <paramref name="space"/>'s coordinates. False while there's nothing usable (a window resized to nothing).
        /// </summary>
        bool TryVisibleRect(RectTransform space, out Rect visible)
        {
            visible = default;
            if (m_CanvasRect == null)
            {
                var canvas = GetComponentInParent<Canvas>();
                if (canvas != null) m_CanvasRect = canvas.rootCanvas.transform as RectTransform;
            }
            if (m_CanvasRect == null || space == null) return false;
            m_CanvasRect.GetWorldCorners(s_Corners);
            Vector2 a = space.InverseTransformPoint(s_Corners[0]);
            Vector2 b = space.InverseTransformPoint(s_Corners[2]);
            visible = Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
            return visible.width > 1f && visible.height > 1f && !float.IsInfinity(visible.width) && !float.IsInfinity(visible.height);
        }

        /// <summary>
        /// Sizes a background picture (2026-12-20) to its own shape over the visible screen: Fill Screen just covers it (times
        /// Background Zoom), Whole Picture fits inside it (the area's colours show in the bars). As the map slides between
        /// areas the picture drifts only as far as it reaches past the screen, so an edge never shows.
        /// </summary>
        void LayoutBackArt(BackLayer layer, PuzzleMapLook look, Rect screen)
        {
            var art = layer.Art;
            var sprite = art.sprite;
            if (sprite == null || !art.gameObject.activeSelf) return;
            float aspect = sprite.rect.height > 0f ? sprite.rect.width / sprite.rect.height : 0f;
            if (!(aspect > 0.01f) || float.IsInfinity(aspect)) aspect = 16f / 9f;
            float height = look.backgroundFit == PuzzleBackgroundFit.WholePicture
                ? Mathf.Min(screen.height, screen.width / aspect)
                : Mathf.Max(screen.height, screen.width / aspect) * Mathf.Max(1f, look.backgroundZoom);
            var size = new Vector2(height * aspect, height);
            float room = Mathf.Max(0f, (size.x - screen.width) * 0.5f);
            float drift = Mathf.Clamp(-(m_Scroll - layer.Section) * look.areaParallax, -room, room);
            // Anchored to the layer's centre, so the screen's middle is measured from there.
            var centre = screen.center - layer.Root.rect.center + new Vector2(drift, 0f);
            var rect = art.rectTransform;
            if ((rect.sizeDelta - size).sqrMagnitude > 0.01f) rect.sizeDelta = size;
            if ((rect.anchoredPosition - centre).sqrMagnitude > 0.0001f) rect.anchoredPosition = centre;
        }

        // ================================================================== showing

        protected override void OnShow()
        {
            Build();
            PuzzleProgress.Reload();
            PuzzleProgress.AcknowledgeExisting();
            m_SkipCelebration = false;
            m_LaidOutCount = -1;
            // The card's key viewers start again at the level's first three.
            m_KeyLevel = -1;
            SyncShownToSaved(true);

            // Where to stand: the level last played (or looked at), else the furthest one open.
            int start = PuzzleProgress.LastSelected;
            if (start < 0 || start >= m_ShownUnlocked.Length || !m_ShownUnlocked[start]) start = FurthestShown();
            m_Selected = Mathf.Clamp(start, 0, Mathf.Max(0, Count - 1));
            m_MarkerAt = m_Selected;
            // The map opens on that level's area, already there (no slide, no banner).
            m_Section = SectionOf(m_Selected);
            m_Scroll = m_Section;
            m_ScrollVelocity = 0f;
            m_LastInSection.Clear();
            m_LastInSection[m_Section] = m_Selected;
            SnapBackground(m_Section, PuzzleMapLook.OrDefault);
            RefreshAll();
            SnapMarker();

            if (HasPendingCelebration()) m_Celebration = StartCoroutine(Celebrate());
        }

        protected override void OnHide()
        {
            if (m_Celebration != null)
            {
                StopCoroutine(m_Celebration);
                m_Celebration = null;
                FinishCelebrationNow();
            }
            if (m_Walk != null) StopCoroutine(m_Walk);
            m_Walk = null;
            m_Walking = false;
            if (m_StreakRoll >= 0f) EndStreakRoll(PuzzleMapLook.OrDefault, false);
            if (m_BannerRoutine != null) StopCoroutine(m_BannerRoutine);
            m_BannerRoutine = null;
            if (m_Banner != null) m_Banner.gameObject.SetActive(false);
            if (m_BackFade != null) StopCoroutine(m_BackFade);
            m_BackFade = null;
        }

        int Count => Library.Count;

        /// <summary>
        /// The map's picture of the progress. <paramref name="holdBack"/>: levels still to be revealed show locked and stars
        /// still to pop show empty (the celebration plays them); false shows everything as saved.
        /// </summary>
        void SyncShownToSaved(bool holdBack)
        {
            int count = Count;
            m_ShownUnlocked = new bool[count];
            m_ShownStars = new PuzzleStars[count];
            m_ShownComplete = new bool[count];
            bool reveals = Library.lockProgression;
            for (int i = 0; i < count; i++)
            {
                // With the lock off every level is open: nothing to reveal.
                if (!reveals && PuzzleProgress.NeedsReveal(i)) PuzzleProgress.MarkRevealed(i);
                bool pendingReveal = holdBack && PuzzleProgress.NeedsReveal(i);
                m_ShownUnlocked[i] = PuzzleProgress.IsUnlocked(i) && !pendingReveal;
                var stars = PuzzleProgress.Stars(i);
                if (holdBack) stars &= ~PuzzleProgress.UnshownStars(i);
                m_ShownStars[i] = stars;
                m_ShownComplete[i] = PuzzleProgress.IsComplete(i) && (!holdBack || PuzzleProgress.UnshownStars(i) == PuzzleStars.None || PuzzleProgress.IsSkipped(i));
            }
            if (!holdBack)
                for (int i = 0; i < count; i++)
                {
                    PuzzleProgress.MarkStarsShown(i);
                    PuzzleProgress.MarkRevealed(i);
                }
            m_DotLit.Clear();
            m_OpenedGates.Clear();
        }

        int FurthestShown()
        {
            int furthest = 0;
            for (int i = 0; i < m_ShownUnlocked.Length; i++)
                if (m_ShownUnlocked[i]) furthest = i;
            return furthest;
        }

        bool HasPendingCelebration()
        {
            for (int i = 0; i < Count; i++)
                if (PuzzleProgress.UnshownStars(i) != PuzzleStars.None || (Library.lockProgression && PuzzleProgress.NeedsReveal(i))) return true;
            return false;
        }

        // ================================================================== painting

        void RefreshAll()
        {
            if (!m_Built) return;
            var look = PuzzleMapLook.OrDefault;
            PaintBackground(look);
            PaintHeader(look);
            LayoutAreas(look);
            EnsureNodes();
            LayoutMap(look, true);
            for (int i = 0; i < m_Nodes.Count; i++) PaintNode(i, look);
            PaintRoad(look);
            PaintMarker(look);
            PaintCard(look);
            PaintFooter(look);
            PaintGates(look);
        }

        void PaintBackground(PuzzleMapLook look)
        {
            // 2026-12-18: each area has its own background (UI Skin > Puzzles map > Areas). A repaint (a skin change) updates
            // the layers in place; the area's own fade runs from SetSection.
            foreach (var layer in m_Backs)
                if (layer != null && layer.Section >= 0) PaintBack(layer, layer.Section, look);
            if (m_Backs[m_BackFront].Section != m_Section && m_BackFade == null) SnapBackground(m_Section, look);

            while (m_Sparkles.Count < look.sparkles)
            {
                var image = UiFactory.Image("Sparkle", m_SparkleLayer, Color.white, RuntimeSprites.Glow);
                image.raycastTarget = false;
                var rect = image.rectTransform;
                rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
                var sparkle = new Sparkle
                {
                    Rect = rect,
                    Image = image,
                    Phase = Random.value * 10f,
                    Speed = Random.Range(0.4f, 1.2f),
                    Size = Random.Range(8f, 26f),
                    Velocity = new Vector2(Random.Range(-8f, 8f), Random.Range(10f, 28f)),
                };
                rect.anchoredPosition = new Vector2(Random.Range(-1000f, 1000f), Random.Range(-560f, 560f));
                m_Sparkles.Add(sparkle);
            }
            for (int i = 0; i < m_Sparkles.Count; i++) m_Sparkles[i].Rect.gameObject.SetActive(i < look.sparkles);
        }

        void PaintHeader(PuzzleMapLook look)
        {
            // 2026-12-18: the area's name and tagline ("PUZZLES - AREA 2 OF 4" over them). A library without areas keeps the old title.
            bool areas = SectionCount > 1;
            var area = Library.Section(m_Section);
            m_Kicker.gameObject.SetActive(areas);
            m_Kicker.text = Loc.Get("puzzles.header_kicker", "area", m_Section + 1, "count", SectionCount);
            m_Kicker.color = AreaLook(m_Section, look).Accent(look);
            m_Title.text = areas ? area.Name() : Loc.Get("puzzles.title");
            m_Title.color = look.titleColour;
            m_Subtitle.text = areas ? area.Tagline() : Loc.Get(Library.lockProgression ? "puzzles.subtitle" : "puzzles.subtitle_open");
            m_Subtitle.color = look.textColour;

            // The stars over every level, and the levels done (not counting the tutorial or the Custom Game).
            int stars = 0, max = 0, done = 0, levels = 0;
            for (int i = 0; i < Count; i++)
            {
                stars += CountBits((int)ShownStars(i));
                max += PuzzleProgress.MaxStars(i);
                if (!PuzzleProgress.CountsAsLevel(i)) continue;
                levels++;
                if (ShownComplete(i)) done++;
            }
            m_Totals.text = $"{stars} / {max}\n<size=60%><color=#{ColorUtility.ToHtmlStringRGBA(look.textColour)}>{Loc.Get("puzzles.levels_done", "done", done, "count", levels)}</color></size>";
            m_Totals.color = look.titleColour;
            m_TotalsStar.sprite = look.starArt != null ? look.starArt : RuntimeSprites.Star;
            m_TotalsStar.color = look.starColour;
            float width = Mathf.Max(80f, m_Totals.GetPreferredValues($"{stars} / {max}").x);
            m_Totals.rectTransform.anchoredPosition = new Vector2(-70f, -44f);
            m_TotalsStar.rectTransform.anchoredPosition = new Vector2(-70f - width - 14f, -46f);

            bool testing = PuzzleProgress.TestingAllowed && (PuzzleProgress.DebugUnlockAll || !Library.lockProgression);
            m_TestingPill.gameObject.SetActive(testing);
            if (testing) m_Testing.text = PuzzleProgress.DebugUnlockAll ? "TESTING: every level unlocked (Progression Tester)" : "Progression lock is off (Puzzle Library)"; // developer-only, not localized
        }

        void PaintFooter(PuzzleMapLook look)
        {
            var small = look.smallButtons;
            Color fill = small.fill.Or(new Color(1f, 1f, 1f, 0.1f)), border = small.border.Or(new Color(1f, 1f, 1f, 0.3f)), text = small.text.Or(look.textColour);
            m_Back.SetCaption(Loc.Get("common.back"));
            m_Back.Paint(small, fill, border, text);
            m_SkipTutorial.SetCaption(Loc.Get("puzzles.skip_tutorial"));
            m_SkipTutorial.Paint(small, fill, border, text);
            m_Restart.SetCaption(Loc.Get("puzzles.restart"));
            m_Restart.Paint(small, fill, border, text);
        }

        /// <summary>The map on the left and the card on the right (or the card along the bottom).</summary>
        void LayoutAreas(PuzzleMapLook look)
        {
            // 2026-12-09, second batch: a slightly smaller gap, so the map takes the width the thinner card gave back.
            const float Top = 176f, Bottom = 130f, Side = 56f, Gap = 34f;
            float card = look.cardSize;
            if (look.cardOnRight)
            {
                m_MapArea.anchorMin = Vector2.zero;
                m_MapArea.anchorMax = Vector2.one;
                m_MapArea.offsetMin = new Vector2(Side, Bottom);
                m_MapArea.offsetMax = new Vector2(-(Side + card + Gap), -Top);
                m_Card.anchorMin = new Vector2(1f, 0f);
                m_Card.anchorMax = new Vector2(1f, 1f);
                m_Card.pivot = new Vector2(1f, 0.5f);
                m_Card.offsetMin = new Vector2(-(Side + card), Bottom - 30f);
                m_Card.offsetMax = new Vector2(-Side, -(Top - 40f));
            }
            else
            {
                float height = Mathf.Clamp(card * 0.62f, 220f, 470f);
                m_MapArea.anchorMin = Vector2.zero;
                m_MapArea.anchorMax = Vector2.one;
                m_MapArea.offsetMin = new Vector2(Side, Bottom + height + Gap * 0.5f);
                m_MapArea.offsetMax = new Vector2(-Side, -Top);
                m_Card.anchorMin = new Vector2(0f, 0f);
                m_Card.anchorMax = new Vector2(1f, 0f);
                m_Card.pivot = new Vector2(0.5f, 0f);
                m_Card.offsetMin = new Vector2(Side + 260f, Bottom - 30f);
                m_Card.offsetMax = new Vector2(-(Side + 300f), Bottom - 30f + height);
            }
            // 2026-12-18: the map's window reaches out to the screen's side padding (left) and half the gap to the card (right),
            // and up over the header for the marker's hop; its left and right edges fade. The strip inside is exactly the map
            // area at page 0.
            float left = Side - 12f, right = look.cardOnRight ? Gap * 0.5f : Side - 12f;
            const float Up = 150f, Down = 24f;
            m_Viewport.offsetMin = new Vector2(-left, -Down);
            m_Viewport.offsetMax = new Vector2(right, Up);
            m_Strip.offsetMin = new Vector2(left, Down);
            m_Strip.offsetMax = new Vector2(-right, -Up);
            m_ViewportMask.softness = new Vector2Int(Mathf.Max(0, look.edgeFade), 0);
            // The area icons stay clear of the soft edges (2026-12-19; the tabs along the bottom are gone).
            m_WindowLeft = left;
            m_WindowRight = right;
        }

        void EnsureNodes()
        {
            int count = Count;
            while (m_Nodes.Count < count) m_Nodes.Add(BuildNode(m_Nodes.Count));
            for (int i = 0; i < m_Nodes.Count; i++) m_Nodes[i].Root.gameObject.SetActive(i < count);
        }

        Node BuildNode(int index)
        {
            var node = new Node();
            node.Root = UiFactory.Rect("Level" + index, m_NodeLayer);
            node.Root.anchorMin = node.Root.anchorMax = new Vector2(0.5f, 0.5f);
            node.Body = UiFactory.Rect("Body", node.Root);
            UiFactory.Stretch(node.Body);

            node.Rays = UiFactory.Image("Rays", node.Body, Color.white, RuntimeSprites.Rays);
            Centre(node.Rays.rectTransform, 2.3f);
            node.Rays.raycastTarget = false;
            node.Shadow = UiFactory.Image("Shadow", node.Body, new Color(0f, 0f, 0f, 0.45f), RuntimeSprites.Glow);
            Centre(node.Shadow.rectTransform, 1.5f);
            node.Shadow.rectTransform.anchoredPosition = new Vector2(0f, -10f);
            node.Shadow.raycastTarget = false;
            node.Fill = UiFactory.Image("Fill", node.Body, Color.white, RuntimeSprites.Circle);
            Centre(node.Fill.rectTransform, 0.9f);
            node.Fill.raycastTarget = true;
            node.Ring = UiFactory.Image("Ring", node.Body, Color.white, RuntimeSprites.Ring);
            Centre(node.Ring.rectTransform, 1f);
            node.Ring.raycastTarget = false;
            node.Number = UiFactory.Text("Number", node.Body, 44f, Color.white, TextAlignmentOptions.Center, true);
            UiFactory.Stretch(node.Number.rectTransform, 10f);
            node.Number.raycastTarget = false;
            node.Icon = UiFactory.Image("Icon", node.Body, Color.white);
            Centre(node.Icon.rectTransform, 0.56f);
            node.Icon.preserveAspect = true;
            node.Icon.raycastTarget = false;
            node.Lock = UiFactory.Image("Lock", node.Body, Color.white, RuntimeSprites.Padlock);
            Centre(node.Lock.rectTransform, 0.52f);
            node.Lock.preserveAspect = true;
            node.Lock.raycastTarget = false;

            node.Badge = UiFactory.Image("Badge", node.Body, Color.white, RuntimeSprites.Circle);
            var badge = node.Badge.rectTransform;
            badge.anchorMin = badge.anchorMax = new Vector2(0.86f, 0.86f);
            badge.sizeDelta = new Vector2(40f, 40f);
            node.Badge.raycastTarget = false;
            node.BadgeIcon = UiFactory.Image("Tick", badge, Color.white, RuntimeSprites.Tick);
            UiFactory.Stretch(node.BadgeIcon.rectTransform, 7f);
            node.BadgeIcon.raycastTarget = false;

            node.NewTag = UiFactory.Image("New", node.Body, Color.white, RuntimeSprites.Rounded, true);
            var tag = node.NewTag.rectTransform;
            tag.anchorMin = tag.anchorMax = new Vector2(0.5f, 1f);
            tag.pivot = new Vector2(0.5f, 0f);
            tag.sizeDelta = new Vector2(84f, 32f);
            tag.anchoredPosition = new Vector2(0f, 6f);
            node.NewTag.pixelsPerUnitMultiplier = 3f;
            node.NewTag.raycastTarget = false;
            node.NewLabel = UiFactory.Text("Label", tag, 17f, Color.white, TextAlignmentOptions.Center, true);
            UiFactory.Stretch(node.NewLabel.rectTransform, 2f);
            node.NewLabel.raycastTarget = false;

            node.StarsRow = UiFactory.Rect("Stars", node.Root);
            node.StarsRow.anchorMin = node.StarsRow.anchorMax = new Vector2(0.5f, 0f);
            node.StarsRow.pivot = new Vector2(0.5f, 1f);
            for (int i = 0; i < 3; i++)
            {
                var star = UiFactory.Image("Star" + i, node.StarsRow, Color.white, RuntimeSprites.Star);
                star.preserveAspect = true;
                star.raycastTarget = false;
                star.rectTransform.anchorMin = star.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                node.Stars.Add(star);
            }

            node.Name = UiFactory.Text("Name", node.Root, 19f, Color.white, TextAlignmentOptions.Top);
            node.NameRect = node.Name.rectTransform;
            node.NameRect.anchorMin = node.NameRect.anchorMax = new Vector2(0.5f, 0f);
            node.NameRect.pivot = new Vector2(0.5f, 1f);
            node.Name.textWrappingMode = TextWrappingModes.Normal;
            node.Name.raycastTarget = false;

            node.Button = node.Fill.gameObject.AddComponent<Button>();
            node.Button.transition = Selectable.Transition.None;
            var nav = node.Button.navigation;
            nav.mode = Navigation.Mode.None;
            node.Button.navigation = nav;
            int at = index;
            node.Button.onClick.AddListener(() => OnNodeClicked(at));
            var events = node.Fill.gameObject.AddComponent<EventTrigger>();
            AddTrigger(events, EventTriggerType.PointerEnter, () => OnNodeHover(at, true));
            AddTrigger(events, EventTriggerType.PointerExit, () => OnNodeHover(at, false));
            return node;
        }

        static void AddTrigger(EventTrigger trigger, EventTriggerType type, System.Action action)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(_ => action());
            trigger.triggers.Add(entry);
        }

        static void Centre(RectTransform rect, float scale)
        {
            rect.anchorMin = new Vector2(0.5f - scale * 0.5f, 0.5f - scale * 0.5f);
            rect.anchorMax = new Vector2(0.5f + scale * 0.5f, 0.5f + scale * 0.5f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        /// <summary>The nodes' places in the map area and the road's dots between them (again when the area's size changes).</summary>
        void LayoutMap(PuzzleMapLook look, bool force)
        {
            var size = m_MapArea.rect.size;
            if (!(size.x > 1f) || !(size.y > 1f)) return;
            if (!force && m_LaidOutCount == Count && (size - m_LaidOutSize).sqrMagnitude < 1f) return;
            m_LaidOutSize = size;
            m_LaidOutCount = Count;

            float node = look.nodeSize;
            // 2026-12-09, second batch: less padding round the edges, so the eleven levels spread over more of the area.
            float padX = node * 0.62f, padTop = node * 0.82f, padBottom = node * 1.05f;

            // 2026-12-19: the area icons sit just inside each page's soft edges (with room for the nudging arrow and the
            // label), and the levels of a page with an icon keep clear of it, leaving a stretch of road between them.
            EnsureGates();
            float gate = GateSize(look);
            float half = Mathf.Max(gate * 0.5f + gate * 0.3f, GateLabelWidth(look) * 0.5f);
            float fade = Mathf.Max(0, look.edgeFade);
            m_ExitX = size.x * 0.5f - (Mathf.Max(0f, fade - m_WindowRight) + 10f) - half;
            m_EntryX = -size.x * 0.5f + (Mathf.Max(0f, fade - m_WindowLeft) + 10f) + half;
            float roadRoom = gate * 0.5f + node * 0.5f + node * 0.6f;

            m_Points.Clear();
            for (int i = 0; i < Count; i++)
            {
                var level = Library.At(i);
                var at = level != null ? level.mapPosition : new Vector2((i + 0.5f) / Mathf.Max(1, Count), 0.5f);
                // 2026-12-18: each area is one page of the strip, a map's width to the right of the one before.
                int section = SectionOf(i);
                float page = section * size.x;
                float left = -size.x * 0.5f + padX, right = size.x * 0.5f - padX;
                if (HasEntry(section)) left = Mathf.Max(left, m_EntryX + roadRoom);
                if (HasExit(section)) right = Mathf.Min(right, m_ExitX - roadRoom);
                if (right < left) left = right = (left + right) * 0.5f;
                float x = page + Mathf.Lerp(left, right, Mathf.Clamp01(at.x));
                float y = Mathf.Lerp(-size.y * 0.5f + padBottom, size.y * 0.5f - padTop, Mathf.Clamp01(at.y));
                m_Points.Add(new Vector2(x, y));
            }
            LayoutPages(look, size);
            LayoutGates(look, size);
            for (int i = 0; i < Count && i < m_Nodes.Count; i++)
            {
                var n = m_Nodes[i];
                n.Root.anchoredPosition = m_Points[i];
                n.Root.sizeDelta = new Vector2(node, node);
                n.StarsRow.anchoredPosition = new Vector2(0f, -4f);
                n.StarsRow.sizeDelta = new Vector2(node * 1.1f, node * 0.3f);
                float star = node * 0.27f;
                for (int s = 0; s < n.Stars.Count; s++)
                {
                    n.Stars[s].rectTransform.sizeDelta = new Vector2(star, star);
                    n.Stars[s].rectTransform.anchoredPosition = new Vector2((s - 1) * star * 1.05f, s == 1 ? -star * 0.18f : 0f);
                }
                n.NameRect.sizeDelta = new Vector2(Mathf.Max(170f, node * 1.7f), 60f);
                n.NameRect.anchoredPosition = new Vector2(0f, -node * 0.32f - 8f);
                n.Name.fontSize = Mathf.Clamp(node * 0.17f, 15f, 24f);
            }
            BuildRoad(look);
            // A layout that waited for the map's size (the first frame) or followed a resize: the new dots and area icons
            // take their colours now (a full repaint paints them again anyway).
            PaintRoad(look);
            PaintGates(look);
        }

        void BuildRoad(PuzzleMapLook look)
        {
            m_SegmentStart.Clear();
            m_SegmentCount.Clear();
            m_SegmentSplit.Clear();
            int used = 0;
            float spacing = Mathf.Max(6f, look.roadDotSpacing);
            float clear = look.nodeSize * 0.62f;
            float gateClear = GateSize(look) * 0.62f;
            for (int seg = 0; seg + 1 < m_Points.Count; seg++)
            {
                m_SegmentStart.Add(used);
                // 2026-12-19: a stretch of road into the next area runs to the exit icon on this page and on from the entry icon
                // on the next one; the bit between them (over the pages' edges) has no dots.
                var exit = ExitGate(seg);
                var entry = exit != null ? EntryGate(seg) : null;
                bool crosses = exit != null && entry != null;
                int split = -1;
                // Walk the curve in small steps and drop a dot every "spacing" along it.
                const int Steps = 80;
                float carried = spacing * 0.5f;
                var previous = RoadPoint(seg, 0f);
                int made = 0;
                for (int k = 1; k <= Steps; k++)
                {
                    float t = k / (float)Steps;
                    var point = RoadPoint(seg, t);
                    carried += Vector2.Distance(previous, point);
                    previous = point;
                    if (carried < spacing) continue;
                    carried = 0f;
                    if (crosses)
                    {
                        if (t > exit.T && t < entry.T) continue;
                        if (Vector2.Distance(point, exit.Position) < gateClear || Vector2.Distance(point, entry.Position) < gateClear) continue;
                        if (t >= entry.T && split < 0) split = made;
                    }
                    if (Vector2.Distance(point, m_Points[seg]) < clear || Vector2.Distance(point, m_Points[seg + 1]) < clear) continue;
                    var dot = Dot(used++);
                    dot.rectTransform.anchoredPosition = point;
                    dot.rectTransform.sizeDelta = new Vector2(look.roadDotSize, look.roadDotSize);
                    made++;
                }
                m_SegmentCount.Add(made);
                m_SegmentSplit.Add(split < 0 ? made : split);
            }
            for (int i = used; i < m_Dots.Count; i++) m_Dots[i].gameObject.SetActive(false);
            while (m_DotLit.Count < used) m_DotLit.Add(-1f);
        }

        Image Dot(int index)
        {
            while (m_Dots.Count <= index)
            {
                var dot = UiFactory.Image("Dot", m_RoadLayer, Color.white, RuntimeSprites.Circle);
                dot.raycastTarget = false;
                dot.rectTransform.anchorMin = dot.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                m_Dots.Add(dot);
            }
            var image = m_Dots[index];
            image.gameObject.SetActive(true);
            image.rectTransform.localScale = Vector3.one;
            return image;
        }

        /// <summary>A point on the road between node <paramref name="seg"/> and the next (a cardinal spline: Road curve bends it).</summary>
        Vector2 RoadPoint(int seg, float t)
        {
            int n = m_Points.Count;
            if (n == 0) return Vector2.zero;
            var p0 = m_Points[Mathf.Clamp(seg - 1, 0, n - 1)];
            var p1 = m_Points[Mathf.Clamp(seg, 0, n - 1)];
            var p2 = m_Points[Mathf.Clamp(seg + 1, 0, n - 1)];
            var p3 = m_Points[Mathf.Clamp(seg + 2, 0, n - 1)];
            float curve = PuzzleMapLook.OrDefault.roadCurve;
            var m1 = (p2 - p0) * curve;
            var m2 = (p3 - p1) * curve;
            float t2 = t * t, t3 = t2 * t;
            return (2f * t3 - 3f * t2 + 1f) * p1 + (t3 - 2f * t2 + t) * m1 + (-2f * t3 + 3f * t2) * p2 + (t3 - t2) * m2;
        }

        void PaintRoad(PuzzleMapLook look)
        {
            var dotSprite = look.roadDotArt != null ? look.roadDotArt : RuntimeSprites.Circle;
            for (int seg = 0; seg < m_SegmentStart.Count; seg++)
            {
                bool open = seg + 1 < m_ShownUnlocked.Length && m_ShownUnlocked[seg + 1];
                for (int k = 0; k < m_SegmentCount[seg]; k++)
                {
                    int index = m_SegmentStart[seg] + k;
                    if (index >= m_Dots.Count) break;
                    if (index < m_DotLit.Count && (m_DotLit[index] < 0f || m_Celebration == null)) m_DotLit[index] = open ? 1f : 0f;
                    float lit = index < m_DotLit.Count ? m_DotLit[index] : open ? 1f : 0f;
                    m_Dots[index].sprite = dotSprite;
                    m_Dots[index].color = Color.Lerp(look.roadLockedColour, look.roadColour, lit);
                }
            }
        }

        bool ShownUnlocked(int i) => i >= 0 && i < m_ShownUnlocked.Length && m_ShownUnlocked[i];
        PuzzleStars ShownStars(int i) => i >= 0 && i < m_ShownStars.Length ? m_ShownStars[i] : PuzzleStars.None;
        bool ShownComplete(int i) => i >= 0 && i < m_ShownComplete.Length && m_ShownComplete[i];

        /// <summary>Not played (or done) yet: the node pulses and wears NEW.</summary>
        bool IsNew(int i) => ShownUnlocked(i) && !ShownComplete(i) && PuzzleProgress.Plays(i) == 0;

        void PaintNode(int i, PuzzleMapLook look)
        {
            var level = Library.At(i);
            var n = m_Nodes[i];
            if (level == null) return;
            bool open = ShownUnlocked(i);
            var colour = look.LevelColour(level);

            n.Fill.sprite = look.nodeArt != null ? look.nodeArt : RuntimeSprites.Circle;
            n.Fill.color = open ? look.nodeFill : look.nodeLockedFill;
            n.Ring.sprite = look.nodeRingArt != null ? look.nodeRingArt : RuntimeSprites.Ring;
            n.Ring.color = open ? colour : look.nodeLockedRing;
            n.Rays.color = new Color(colour.r, colour.g, colour.b, 0f);

            n.Lock.sprite = look.lockArt != null ? look.lockArt : RuntimeSprites.Padlock;
            n.Lock.color = new Color(1f, 1f, 1f, 0.75f);
            n.Lock.gameObject.SetActive(!open);

            // Inside: the tutorial's mortarboard, the set's own picture (UI Skin > Puzzles map > Level icons), a bonus level's
            // star, else the level's number.
            bool keepColours = true;
            var setIcon = level.tutorial ? null : look.SetIcon(level.scenarioId, out keepColours);
            Sprite icon = level.tutorial ? (look.tutorialIcon != null ? look.tutorialIcon : RuntimeSprites.Mortarboard)
                : level.custom ? (look.customIcon != null ? look.customIcon : RuntimeSprites.Pencil)
                : setIcon != null ? setIcon
                : level.bonus ? (look.starArt != null ? look.starArt : RuntimeSprites.Star) : null;
            n.Icon.gameObject.SetActive(open && icon != null);
            n.Icon.sprite = icon;
            n.Icon.color = setIcon != null ? (keepColours ? Color.white : look.nodeText) : level.custom && look.customIcon != null ? Color.white
                : level.bonus ? look.starColour : look.nodeText;
            n.Number.gameObject.SetActive(open && icon == null);
            n.Number.text = LevelNumber(i).ToString();
            n.Number.color = look.nodeText;
            n.Number.fontSize = look.nodeSize * 0.38f;

            bool complete = ShownComplete(i);
            n.Badge.gameObject.SetActive(complete);
            n.Badge.color = PuzzleProgress.IsSkipped(i) && ShownStars(i) == PuzzleStars.None ? look.nodeLockedRing : look.clearedBadge;
            n.BadgeIcon.color = Color.white;

            bool isNew = IsNew(i);
            n.NewTag.gameObject.SetActive(isNew);
            n.NewTag.color = look.newTag;
            n.NewLabel.text = Loc.Get("puzzles.new");
            n.NewLabel.color = Color.white;

            int max = PuzzleProgress.MaxStars(i);
            var stars = ShownStars(i);
            var starSprite = look.starArt != null ? look.starArt : RuntimeSprites.Star;
            for (int s = 0; s < n.Stars.Count; s++)
            {
                bool shown = s < max;
                n.Stars[s].gameObject.SetActive(shown);
                if (!shown) continue;
                n.Stars[s].sprite = starSprite;
                n.Stars[s].color = StarEarned(i, stars, s) ? look.starColour : look.starEmptyColour;
            }
            n.StarsRow.gameObject.SetActive(max > 0 && open);

            n.Name.text = open ? LevelName(i) : Loc.Get("puzzles.locked_name");
            n.Name.color = open ? look.textColour : new Color(look.textColour.r, look.textColour.g, look.textColour.b, 0.45f);
            // The name sits under the stars when there are any.
            n.NameRect.anchoredPosition = new Vector2(0f, max > 0 && open ? -look.nodeSize * 0.32f - 8f : -10f);
        }

        /// <summary>Stars in goal order: the first is the win, then the level's star goals (only the goals it has).</summary>
        static bool StarEarned(int index, PuzzleStars stars, int slot) => (stars & PuzzleProgress.StarInSlot(index, slot)) != 0;

        /// <summary>The level's number on the map (the tutorial doesn't count).</summary>
        int LevelNumber(int index)
        {
            int number = 0;
            for (int i = 0; i <= index && i < Count; i++)
                if (Library.At(i) != null && !Library.At(i).tutorial && !Library.At(i).custom) number++;
            return number;
        }

        string LevelName(int index)
        {
            var level = Library.At(index);
            return level == null ? string.Empty : level.Title();
        }

        string LevelLabel(int index)
        {
            var level = Library.At(index);
            if (level == null) return string.Empty;
            if (level.tutorial) return Loc.Get("puzzles.tutorial_label");
            if (level.custom) return Loc.Get("puzzles.custom_label");
            if (level.bonus) return Loc.Get("puzzles.bonus_label");
            return Loc.Get("puzzles.level", "number", LevelNumber(index));
        }

        void PaintMarker(PuzzleMapLook look)
        {
            m_Marker.gameObject.SetActive(look.showMarker && Count > 0);
            if (!look.showMarker) return;
            float size = look.markerSize;
            m_Marker.sizeDelta = new Vector2(size, size);
            m_MarkerRing.color = look.markerRing;
            m_MarkerPointer.color = look.markerRing;
            var pointer = m_MarkerPointer.rectTransform;
            pointer.anchorMin = pointer.anchorMax = new Vector2(0.5f, 0f);
            pointer.pivot = new Vector2(0.5f, 1f);
            pointer.sizeDelta = new Vector2(size * 0.32f, size * 0.24f);
            pointer.anchoredPosition = new Vector2(0f, size * 0.04f);
            var shadow = m_MarkerShadow.rectTransform;
            shadow.anchorMin = shadow.anchorMax = new Vector2(0.5f, 0.5f);
            shadow.sizeDelta = new Vector2(size * 1.4f, size * 1.4f);

            // A full repaint (skin change, opening the map) always sets the picture again.
            m_MarkerStreamer = (StreamerType)255;
            PaintMarkerPortrait(look, false);
        }

        /// <summary>The streamer the marker shows now (255 = not painted yet).</summary>
        StreamerType m_MarkerStreamer = (StreamerType)255;

        /// <summary>
        /// The marker's portrait for the level it's on or heading to (2026-12-06): The Student on the tutorial, else whoever
        /// last played that level, else your last-picked streamer. A change pops the portrait.
        /// </summary>
        void PaintMarkerPortrait(PuzzleMapLook look, bool pop)
        {
            if (m_MarkerPortrait == null) return;
            int index = Count > 0 && ShownUnlocked(Mathf.Clamp(m_Selected, 0, Count - 1)) ? m_Selected : m_MarkerAt;
            var streamer = MarkerStreamer(look, index);
            if (streamer == m_MarkerStreamer && m_MarkerPortrait.sprite != null) return;
            m_MarkerStreamer = streamer;
            var portrait = streamer != StreamerType.None ? StreamerVisuals.Portrait(streamer) : null;
            m_MarkerPortrait.sprite = portrait != null ? portrait : RuntimeSprites.Star;
            m_MarkerPortrait.color = portrait != null ? Color.white : look.starColour;
            if (pop && isActiveAndEnabled) UITween.Punch(this, m_MarkerPortrait.rectTransform, 0.18f, 0.3f);
        }

        /// <summary>Who the marker shows on level <paramref name="index"/> (see <see cref="PaintMarkerPortrait"/>).</summary>
        StreamerType MarkerStreamer(PuzzleMapLook look, int index)
        {
            if (look.markerFollowsLevel)
            {
                var level = index >= 0 && index < Count ? Library.At(index) : null;
                if (level != null && level.tutorial) return StreamerType.TheStudent;
                // A level not beaten yet is played by its own streamer (2026-12-18).
                if (level != null && level.HasFixedStreamer && !PuzzleProgress.IsComplete(index)) return level.streamer;
                if (index >= 0 && PuzzleProgress.TryLastStreamer(index, out var played) && !StreamerCatalog.IsTutorialOnly(played)) return played;
            }
            byte last = AppSettings.LastStreamer;
            return last == StreamerCatalog.RandomPick || last == 0 ? StreamerType.None : (StreamerType)last;
        }

        void PaintCard(PuzzleMapLook look)
        {
            int i = Mathf.Clamp(m_Selected, 0, Mathf.Max(0, Count - 1));
            var level = Library.At(i);
            m_CardFill.sprite = look.cardArt != null ? look.cardArt : RuntimeSprites.Rounded;
            m_CardFill.color = look.cardFill;
            m_CardBorder.color = look.cardBorder;
            var colour = look.LevelColour(level);
            m_CardStripe.color = colour;
            if (level == null) return;

            bool open = ShownUnlocked(i);
            m_CardTitle.text = LevelName(i);
            m_CardTitle.color = look.cardTitle;
            // 2026-12-09, second batch: one short blurb (CSV puzzles.blurb.<level id>) instead of tagline + rules.
            m_CardDescription.text = level.Blurb();
            m_CardDescription.color = look.cardText;
            PaintStreamerRow(i, level, look);

            PaintPreview(level);
            PaintCombo(level, look);
            PaintKeyViewers(i, level, look);
            PaintStreak(level, look, open);

            // The star goals.
            int max = PuzzleProgress.MaxStars(i);
            var stars = ShownStars(i);
            var starSprite = look.starArt != null ? look.starArt : RuntimeSprites.Star;
            for (int g = 0; g < m_GoalRows.Count; g++)
            {
                bool shown = g < max;
                m_GoalRows[g].gameObject.SetActive(shown);
                if (!shown) continue;
                bool earned = StarEarned(i, stars, g);
                m_GoalStars[g].sprite = starSprite;
                m_GoalStars[g].color = earned ? look.starColour : look.starEmptyColour;
                m_GoalTexts[g].text = GoalText(i, level, g);
                m_GoalTexts[g].color = earned ? look.goalDone : look.cardText;
            }

            // How to open it, or the tutorial's state.
            bool tutorialDone = level.tutorial && PuzzleProgress.IsComplete(i);
            m_CardLock.gameObject.SetActive(!open || (level.tutorial && tutorialDone));
            if (!open)
            {
                m_CardLock.text = Loc.Get("puzzles.locked_note", "level", i > 0 ? $"<b>{LevelName(i - 1)}</b>" : string.Empty);
                m_CardLock.color = look.cardDimText;
            }
            else if (tutorialDone)
            {
                m_CardLock.text = Loc.Get(PuzzleProgress.IsSkipped(i) && ShownStars(i) == PuzzleStars.None ? "puzzles.tutorial_skipped" : "puzzles.tutorial_done");
                m_CardLock.color = look.goalDone;
            }

            // A season in progress on this level (its own save): Continue, with Restart under it.
            string saved = open && !level.tutorial ? SaveSystem.Describe(SaveSlots.Puzzle(level.id)) : null;
            bool inProgress = saved != null;
            m_CardSaved.gameObject.SetActive(inProgress);
            if (inProgress)
            {
                m_CardSaved.text = Loc.Get("puzzles.in_progress", "save", saved);
                m_CardSaved.color = look.goalDone;
            }

            var play = look.playButton;
            m_Play.SetCaption(Loc.Get(level.tutorial && tutorialDone ? "puzzles.replay_tutorial" : inProgress ? "puzzles.continue" : open ? "puzzles.play" : "puzzles.locked"));
            m_Play.Paint(play, play.fill.Or(look.goalDone), play.border.Or(look.goalDone), play.text.Or(new Color(0.06f, 0.05f, 0.1f)));
            m_Play.Button.interactable = open && m_Celebration == null;
            m_Restart.gameObject.SetActive(inProgress);
            m_Restart.Button.interactable = m_Celebration == null;
            m_SkipTutorial.gameObject.SetActive(level.tutorial && open && !tutorialDone);
            m_SkipTutorial.Button.interactable = m_Celebration == null;
            LayoutRebuilder.MarkLayoutForRebuild(m_Card);
        }

        string GoalText(int index, PuzzleLevel level, int goal)
        {
            // The tutorial is won with 3 (2026-12-07), every other level with 4.
            if (goal <= 0) return Loc.Get("puzzles.goal_clear", "trophies", level.tutorial ? GameRules.TutorialTrophiesToWin : GameRules.DiamondsToWin);
            // 2026-12-09: each level's own star goals.
            var star = PuzzleProgress.GoalInSlot(index, goal);
            return star != null ? star.Describe() : string.Empty;
        }

        /// <summary>
        /// The card's streamer row (2026-12-18): the level's own streamer (face and name) until it's beaten, with what beating
        /// it unlocks (that streamer for single player, and the set for Free Play, Endless and Versus the AI); once beaten, any
        /// streamer, with a tick by what it unlocked. The tutorial is The Student's; the Custom Game is anyone's.
        /// </summary>
        void PaintStreamerRow(int index, PuzzleLevel level, PuzzleMapLook look)
        {
            bool done = PuzzleProgress.IsComplete(index);
            bool fixedNow = level.HasFixedStreamer && !done;
            var face = level.tutorial ? StreamerType.TheStudent : level.HasFixedStreamer ? level.streamer : StreamerType.None;
            var portrait = face != StreamerType.None ? StreamerVisuals.Portrait(face) : null;
            m_StreamerFace.sprite = portrait != null ? portrait : RuntimeSprites.Star;
            m_StreamerFace.color = portrait != null ? (fixedNow || level.tutorial ? Color.white : new Color(1f, 1f, 1f, 0.55f)) : look.starColour;
            m_StreamerRing.color = fixedNow || level.tutorial ? look.LevelColour(level) : new Color(1f, 1f, 1f, 0.3f);

            string dim = "#" + ColorUtility.ToHtmlStringRGBA(look.cardDimText);
            string good = "#" + ColorUtility.ToHtmlStringRGBA(look.goalDone);
            string name = face != StreamerType.None ? "<b>" + StreamerVisuals.Name(face) + "</b>" : string.Empty;
            string line1, line2;
            if (level.tutorial)
            {
                line1 = Loc.Get("puzzles.streamer_fixed", "streamer", name);
                line2 = null;
            }
            else if (level.custom)
            {
                line1 = Loc.Get("puzzles.streamer_any");
                line2 = Loc.Get("puzzles.custom_rule");
            }
            else if (fixedNow)
            {
                line1 = Loc.Get("puzzles.streamer_fixed", "streamer", name);
                line2 = Loc.Get("puzzles.unlock_both", "streamer", name);
            }
            else if (!level.HasFixedStreamer)
            {
                line1 = Loc.Get("puzzles.streamer_any");
                line2 = done ? Loc.Get("puzzles.unlocked_set") : Loc.Get("puzzles.unlock_set");
            }
            else
            {
                line1 = Loc.Get("puzzles.streamer_any");
                line2 = Loc.Get("puzzles.unlocked_both", "streamer", name);
            }
            bool unlocked = done && !level.tutorial && !level.custom;
            m_StreamerText.text = line2 == null ? line1 : $"{line1}\n<size=86%><color={(unlocked ? good : dim)}>{line2}</color></size>";
            m_StreamerText.color = look.cardText;
        }

        /// <summary>The level's own picture, only when the Puzzle Library gives it one.</summary>
        void PaintPreview(PuzzleLevel level)
        {
            bool picture = level.preview != null;
            m_Preview.gameObject.SetActive(picture);
            m_PreviewPicture.sprite = level.preview;
        }

        /// <summary>The card's width inside its padding (what the combo and the key viewers must fit in).</summary>
        float CardInnerWidth(PuzzleMapLook look)
        {
            float width = look.cardOnRight ? look.cardSize : m_Card.rect.width;
            if (!(width > 1f)) width = look.cardSize;
            return Mathf.Max(120f, width - 2f * CardPadSide);
        }

        static float Luma(Color c) => 0.299f * c.r + 0.587f * c.g + 0.114f * c.b;

        static Color Opaque(Color c) => new Color(c.r, c.g, c.b, 1f);

        /// <summary>
        /// The level's combo: its focus communities as pills joined by "+", each in its community's colour (hover: its rules).
        /// The names shrink together until the row fits the card, then end in "..." if they still don't.
        /// </summary>
        void PaintCombo(PuzzleLevel level, PuzzleMapLook look)
        {
            var focus = new List<Community>();
            if (level.focus != null)
                foreach (var community in level.focus)
                    if ((int)community < Communities.Count && !focus.Contains(community) && focus.Count < MaxCombo) focus.Add(community);
            int count = focus.Count;
            m_ComboRow.gameObject.SetActive(count > 0);
            for (int p = 0; p < m_ComboPlus.Count; p++)
            {
                m_ComboPlus[p].gameObject.SetActive(p + 1 < count);
                m_ComboPlus[p].color = look.cardDimText;
            }
            for (int k = 0; k < m_Chips.Count; k++) m_Chips[k].Root.gameObject.SetActive(k < count);
            if (count == 0) return;

            float inner = CardInnerWidth(look);
            int children = count * 2 - 1;
            float fixedWidth = (count - 1) * PlusWidth + (children - 1) * ComboSpacing + count * (ChipLabelLeft + ChipPadRight);
            var widths = new float[count];
            float size = ChipFontMax;
            for (; size >= ChipFontMin; size -= 1f)
            {
                float total = fixedWidth;
                for (int k = 0; k < count; k++)
                {
                    var label = m_Chips[k].Label;
                    label.fontSize = size;
                    widths[k] = Mathf.Ceil(label.GetPreferredValues(CommunityVisuals.Name(focus[k]), 10000f, ChipHeight).x) + 2f;
                    total += widths[k];
                }
                if (total <= inner) break;
            }
            size = Mathf.Max(size, ChipFontMin);
            // Still too wide at the smallest size: the labels share what's left, in proportion.
            float room = inner - fixedWidth, wanted = 0f;
            foreach (float w in widths) wanted += w;
            if (wanted > room && wanted > 0f)
                for (int k = 0; k < count; k++) widths[k] = Mathf.Max(24f, Mathf.Floor(widths[k] * room / wanted));

            bool darkCard = Luma(look.cardFill) < 0.5f;
            for (int k = 0; k < count; k++)
            {
                var chip = m_Chips[k];
                var community = focus[k];
                var tint = CommunityVisuals.Color(community);
                chip.Community = community;
                chip.Border.color = Opaque(tint);
                chip.Fill.color = Opaque(Color.Lerp(Opaque(look.cardFill), tint, darkCard ? 0.22f : 0.16f));
                chip.IconBack.color = Color.white;
                chip.Icon.sprite = GameIcons.Sprite(community);
                chip.Icon.color = Color.white;
                chip.Label.text = CommunityVisuals.Name(community);
                chip.Label.fontSize = size;
                chip.Label.color = Opaque(darkCard ? Color.Lerp(tint, Color.white, 0.55f) : Color.Lerp(tint, Color.black, 0.5f));
                chip.Layout.preferredWidth = chip.Layout.minWidth = ChipLabelLeft + widths[k] + ChipPadRight;
            }
        }

        /// <summary>
        /// The viewers the card cycles through: the level's key viewers (3, 6 or 9; at most <see cref="MaxKeyViewers"/>),
        /// else its set's Trophy viewers.
        /// </summary>
        static List<GuestType> KeyViewersOf(PuzzleLevel level)
        {
            var types = new List<GuestType>();
            if (level.custom)
            {
                // The Custom Game (2026-12-18): your saved Custom Set, Trophy viewers first (not Loyal Fan and Fish, always in).
                var set = CustomSetStore.Load();
                for (int pass = 0; pass < 2; pass++)
                    foreach (var type in set)
                        if (!CustomSets.IsLocked(type) && CustomSets.IsTrophy(type) == (pass == 0) && !types.Contains(type) && types.Count < MaxKeyViewers)
                            types.Add(type);
                return types;
            }
            if (level.keyViewers != null)
                foreach (var type in level.keyViewers)
                    if (!types.Contains(type) && types.Count < MaxKeyViewers) types.Add(type);
            if (types.Count > 0 || level.tutorial) return types;
            var scenario = ScenarioCatalog.Get(level.scenarioId);
            if (scenario.IsRandom) return types;
            foreach (var type in ScenarioCatalog.BuildShop(level.scenarioId, 1))
                if (GuestCatalog.Get(type).IsDiamond && !types.Contains(type) && types.Count < KeySlots) types.Add(type);
            return types;
        }

        /// <summary>The key viewers on the card (the level's whole list; three are shown at a time).</summary>
        readonly List<GuestType> m_KeyList = new List<GuestType>();
        /// <summary>The level whose key viewers the card shows (-1: none yet; a new level starts at its first three).</summary>
        int m_KeyLevel = -1;
        bool m_KeyMystery;
        /// <summary>Which three of the list are showing (0, 1, 2).</summary>
        int m_KeyPage;
        /// <summary>Seconds the current three have been showing.</summary>
        float m_KeyTimer;
        /// <summary>Seconds into a swap (-1: no swap running).</summary>
        float m_KeySwap = -1f;
        /// <summary>The swap's halfway point has passed: the next three are painted and fading in.</summary>
        bool m_KeySwapped;

        int KeyPages => m_KeyMystery ? 1 : Mathf.Max(1, (m_KeyList.Count + KeySlots - 1) / KeySlots);

        /// <summary>
        /// The key viewers (2026-12-09, third batch): a level lists 3, 6 or 9, and the card's three spots show them three at
        /// a time, swapping every few seconds (<see cref="AnimateKeyViewers"/>). Another level starts at its first three; a
        /// repaint of the same level (stars, celebrations) keeps the three on show. Random Mix shows three mystery faces.
        /// </summary>
        void PaintKeyViewers(int index, PuzzleLevel level, PuzzleMapLook look)
        {
            var types = KeyViewersOf(level);
            bool mystery = types.Count == 0 && !level.tutorial && ScenarioCatalog.Get(level.scenarioId).IsRandom;
            m_KeyList.Clear();
            m_KeyList.AddRange(types);
            m_KeyMystery = mystery;
            if (index != m_KeyLevel)
            {
                m_KeyLevel = index;
                m_KeyPage = 0;
                m_KeyTimer = 0f;
                EndKeySwap();
                foreach (var tile in m_KeyTiles) tile.Hovered = false;
            }
            if (m_KeyPage >= KeyPages) m_KeyPage = 0;
            PaintKeyPage(look);
        }

        /// <summary>
        /// The three on show: round faces in the level's colour with their community badges and names, spread evenly across
        /// the card and sized to fit it (never past its edges). The spots are always a third of the card wide, so every page
        /// has the same layout; a short last page (a list that isn't a multiple of three) sits in the middle.
        /// </summary>
        void PaintKeyPage(PuzzleMapLook look)
        {
            var level = m_KeyLevel >= 0 && m_KeyLevel < Count ? Library.At(m_KeyLevel) : null;
            int total = m_KeyMystery ? KeySlots : m_KeyList.Count;
            bool any = level != null && total > 0;
            m_KeyHeader.gameObject.SetActive(any);
            m_KeyRow.gameObject.SetActive(any);
            if (!any) return;
            m_KeyHeader.text = Loc.Get(m_KeyMystery ? "puzzles.key_viewers_mystery" : level != null && level.custom ? "puzzles.key_viewers_custom" : "puzzles.key_viewers");
            m_KeyHeader.color = look.cardDimText;

            int first = m_KeyMystery ? 0 : m_KeyPage * KeySlots;
            int count = Mathf.Min(KeySlots, total - first);
            var colour = look.LevelColour(level);
            float inner = CardInnerWidth(look);
            float slot = inner / KeySlots;
            float face = Mathf.Clamp(Mathf.Min(look.keyViewerSize, slot - 18f), 40f, 130f);
            float badge = Mathf.Round(Mathf.Clamp(face * 0.32f, 20f, 36f));
            float nameTop = face + badge * 0.4f + KeyNameGap;
            // Random Mix (2026-12-09): with the win streak box on its card, the mystery faces drop their "Surprise!" names to
            // make room (hover a face for its note). They have no community badges either, so the row is just the faces.
            bool names = !(m_KeyMystery && look.showStreak);
            float height = names ? nameTop + KeyNameHeight : face + 6f;
            m_KeyRowLayout.preferredHeight = m_KeyRowLayout.minHeight = height;
            float start = (inner - slot * count) * 0.5f;

            bool darkCard = Luma(look.cardFill) < 0.5f;
            var faceFill = Opaque(Color.Lerp(Opaque(look.cardFill), colour, 0.3f));
            for (int t = 0; t < m_KeyTiles.Count; t++)
            {
                var tile = m_KeyTiles[t];
                bool shown = t < count;
                tile.Root.gameObject.SetActive(shown);
                if (!shown)
                {
                    tile.Hovered = false;
                    continue;
                }
                tile.Mystery = m_KeyMystery;
                tile.Type = m_KeyMystery ? GuestType.Normie : m_KeyList[first + t];
                tile.Root.sizeDelta = new Vector2(slot, height);
                tile.BaseX = start + slot * (t + 0.5f);
                if (m_KeySwap < 0f)
                {
                    tile.Root.anchoredPosition = new Vector2(tile.BaseX, 0f);
                    tile.Group.alpha = 1f;
                    tile.Face.localScale = Vector3.one;
                }
                tile.Face.sizeDelta = new Vector2(face, face);
                tile.Face.anchoredPosition = new Vector2(0f, -face * 0.5f);
                tile.Glow.color = new Color(colour.r, colour.g, colour.b, darkCard ? 0.4f : 0.25f);
                tile.Ring.color = Opaque(colour);

                if (m_KeyMystery)
                {
                    tile.Art.enabled = false;
                    tile.Mask.color = faceFill;
                    tile.Letter.gameObject.SetActive(true);
                    tile.Letter.text = "?";
                    tile.Letter.fontSize = face * 0.5f;
                    tile.Letter.color = look.cardTitle;
                }
                else ShowKeyFace(tile, tile.Type, face - 10f, faceFill, look);

                // Community badges fanned along the bottom of the ring (none on the mystery faces).
                var communities = new List<Community>();
                if (!m_KeyMystery)
                {
                    var mask = GuestCatalog.CommunitiesOf(tile.Type);
                    foreach (var community in Communities.All)
                        if (Communities.Has(mask, community) && communities.Count < MaxBadges) communities.Add(community);
                }
                for (int b = 0; b < tile.Badges.Count; b++)
                {
                    bool on = b < communities.Count;
                    tile.Badges[b].gameObject.SetActive(on);
                    if (!on) continue;
                    float angle = (-90f + (b - (communities.Count - 1) * 0.5f) * 34f) * Mathf.Deg2Rad;
                    var rect = tile.Badges[b].rectTransform;
                    rect.sizeDelta = new Vector2(badge, badge);
                    rect.anchoredPosition = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (face * 0.5f);
                    tile.Badges[b].color = Color.white;
                    tile.BadgeIcons[b].sprite = GameIcons.Sprite(communities[b]);
                    tile.BadgeIcons[b].color = Color.white;
                    tile.BadgeRings[b].color = Opaque(CommunityVisuals.Color(communities[b]));
                }

                tile.Name.gameObject.SetActive(names);
                tile.Name.text = m_KeyMystery ? Loc.Get("puzzles.key_mystery") : GuestVisuals.DisplayName(tile.Type);
                tile.Name.color = look.cardText;
                var name = tile.Name.rectTransform;
                name.sizeDelta = new Vector2(slot - 6f, KeyNameHeight);
                name.anchoredPosition = new Vector2(0f, -nameTop);
            }
        }

        /// <summary>Seconds between one spot's swap and the next one's (left to right).</summary>
        const float KeySwapStagger = 0.08f;
        /// <summary>How far a face drifts while it swaps, in pixels (out upwards, in from below).</summary>
        const float KeySwapDrift = 10f;

        /// <summary>
        /// Every frame: a level with more than three key viewers swaps in the next three every few seconds (UI Skin > Puzzles
        /// map > Key viewer seconds). The swap is subtle and runs left to right: each face fades, shrinks a touch and drifts
        /// up, then the next viewer fades in rising from just below. It waits while a face is hovered (its card is open).
        /// </summary>
        void AnimateKeyViewers(PuzzleMapLook look)
        {
            if (KeyPages <= 1 || m_KeyRow == null || !m_KeyRow.gameObject.activeInHierarchy)
            {
                if (m_KeySwap >= 0f) EndKeySwap();
                return;
            }
            float dt = Time.unscaledDeltaTime;
            if (m_KeySwap < 0f)
            {
                bool hovered = false;
                foreach (var tile in m_KeyTiles)
                    if (tile.Hovered && tile.Root.gameObject.activeSelf) hovered = true;
                if (hovered) return;
                m_KeyTimer += dt;
                if (m_KeyTimer < look.keyViewerSeconds) return;
                m_KeySwap = 0f;
                m_KeySwapped = false;
            }

            float half = UITween.Scaled(look.keyViewerFade) * 0.5f;
            if (half <= 0.01f)
            {
                // Animations off: the next three just appear.
                m_KeyPage = (m_KeyPage + 1) % KeyPages;
                PaintKeyPage(look);
                EndKeySwap();
                return;
            }
            m_KeySwap += dt;
            float spread = KeySwapStagger * (KeySlots - 1);
            float outEnd = half + spread;
            if (!m_KeySwapped && m_KeySwap >= outEnd)
            {
                m_KeyPage = (m_KeyPage + 1) % KeyPages;
                m_KeySwapped = true;
                PaintKeyPage(look);
            }
            for (int i = 0; i < m_KeyTiles.Count; i++)
            {
                var tile = m_KeyTiles[i];
                if (!tile.Root.gameObject.activeSelf) continue;
                if (!m_KeySwapped)
                {
                    float e = UITween.EaseInOut(Mathf.Clamp01((m_KeySwap - i * KeySwapStagger) / half));
                    SetKeySwap(tile, 1f - e, KeySwapDrift * e, 1f - 0.1f * e);
                }
                else
                {
                    float e = UITween.EaseOutCubic(Mathf.Clamp01((m_KeySwap - outEnd - i * KeySwapStagger) / half));
                    SetKeySwap(tile, e, -KeySwapDrift * (1f - e), 0.9f + 0.1f * e);
                }
            }
            if (m_KeySwapped && m_KeySwap >= outEnd + half + spread)
            {
                EndKeySwap();
                m_KeyTimer = 0f;
            }
        }

        static void SetKeySwap(KeyTile tile, float alpha, float drift, float scale)
        {
            tile.Group.alpha = alpha;
            tile.Root.anchoredPosition = new Vector2(tile.BaseX, drift);
            tile.Face.localScale = new Vector3(scale, scale, 1f);
        }

        /// <summary>Stops a swap and puts every spot back in place, fully shown.</summary>
        void EndKeySwap()
        {
            m_KeySwap = -1f;
            m_KeySwapped = false;
            foreach (var tile in m_KeyTiles) SetKeySwap(tile, 1f, 0f, 1f);
        }

        /// <summary>The viewer's head: their avatar picture, else the portrait zoomed on the head (Avatar Zoom / Offset), else initials.</summary>
        static void ShowKeyFace(KeyTile tile, GuestType type, float circle, Color emptyFill, PuzzleMapLook look)
        {
            var art = GameDatabase.Instance != null ? GameDatabase.Instance.GetGuestArt(type) : null;
            var head = art != null ? art.avatar : null;
            var sprite = head != null ? head : art != null ? art.portrait : null;
            float zoom = head != null ? 1f : art != null && art.avatarZoom > 0.01f ? art.avatarZoom : 1.8f;
            var offset = head != null ? Vector2.zero : art != null ? art.avatarOffset : new Vector2(0f, -0.32f);

            tile.Art.sprite = sprite;
            tile.Art.enabled = sprite != null;
            tile.Mask.color = sprite != null ? emptyFill : Opaque(GuestVisuals.Tint(type));
            tile.Letter.gameObject.SetActive(sprite == null);
            if (sprite == null)
            {
                tile.Letter.text = GuestVisuals.Initials(type);
                tile.Letter.fontSize = circle * 0.36f;
                tile.Letter.color = look.nodeText;
            }
            var rect = tile.Art.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(circle, circle) * zoom;
            rect.anchoredPosition = new Vector2(offset.x * circle, offset.y * circle);
        }

        static int CountBits(int value)
        {
            int count = 0;
            for (; value != 0; value &= value - 1) count++;
            return count;
        }

        // ================================================================== the Random Mix win streak (2026-12-09)

        const float StreakHeight = 64f, StreakIconSize = 42f, StreakPad = 18f, StreakGap = 12f;
        /// <summary>A pause before the roll starts (the card has just appeared), and the longest a roll up takes.</summary>
        const float StreakRollDelay = 0.35f, StreakRollLongest = 1.3f;

        /// <summary>The Random Mix level (the map's last): its card tracks Random Mix wins in a row.</summary>
        static bool IsRandomLevel(PuzzleLevel level) => level != null && !level.tutorial && ScenarioCatalog.Get(level.scenarioId).IsRandom;

        /// <summary>
        /// The streak box: [flame] 3  WIN STREAK over "Best: 5", in a soft box under the key viewers. Hover it for what counts.
        /// Placed by hand inside the box (the card's layout only gives it its width and height).
        /// </summary>
        void BuildStreak()
        {
            m_Streak = UiFactory.Rect("WinStreak", m_Card);
            var layout = m_Streak.gameObject.AddComponent<LayoutElement>();
            layout.preferredHeight = layout.minHeight = StreakHeight;

            m_StreakBox = UiFactory.Image("Box", m_Streak, Color.white, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(m_StreakBox.rectTransform);
            // The box takes the pointer for the tooltip.
            m_StreakBox.raycastTarget = true;
            m_StreakTip = m_Streak.gameObject.AddComponent<TooltipTrigger>();

            // The flame on the left, with a soft glow behind it while a streak is going.
            m_StreakFlame = UiFactory.Rect("Flame", m_Streak);
            m_StreakFlame.anchorMin = m_StreakFlame.anchorMax = new Vector2(0f, 0.5f);
            m_StreakFlame.pivot = new Vector2(0.5f, 0.5f);
            m_StreakFlame.sizeDelta = new Vector2(StreakIconSize, StreakIconSize);
            m_StreakGlow = UiFactory.Image("Glow", m_StreakFlame, Color.white, RuntimeSprites.Glow);
            var glow = m_StreakGlow.rectTransform;
            glow.anchorMin = glow.anchorMax = glow.pivot = new Vector2(0.5f, 0.5f);
            glow.sizeDelta = new Vector2(StreakIconSize, StreakIconSize) * 2.2f;
            m_StreakGlow.raycastTarget = false;
            m_StreakIcon = UiFactory.Image("Icon", m_StreakFlame, Color.white, RuntimeSprites.Flame);
            UiFactory.Stretch(m_StreakIcon.rectTransform);
            // The flame flickers from its base.
            m_StreakIcon.rectTransform.pivot = new Vector2(0.5f, 0.08f);
            m_StreakIcon.preserveAspect = true;
            m_StreakIcon.raycastTarget = false;

            m_StreakCount = UiFactory.Text("Count", m_Streak, 42f, Color.white, TextAlignmentOptions.Center, true);
            m_StreakCount.fontStyle = FontStyles.Bold;
            m_StreakCount.textWrappingMode = TextWrappingModes.NoWrap;
            m_StreakCount.overflowMode = TextOverflowModes.Overflow;
            m_StreakCount.raycastTarget = false;

            // The words right of the count: WIN STREAK over the best.
            m_StreakTitle = UiFactory.Text("Title", m_Streak, 18f, Color.white, TextAlignmentOptions.BottomLeft, true);
            m_StreakTitle.characterSpacing = 3f;
            m_StreakTitle.textWrappingMode = TextWrappingModes.NoWrap;
            m_StreakTitle.overflowMode = TextOverflowModes.Ellipsis;
            m_StreakTitle.raycastTarget = false;
            m_StreakBest = UiFactory.Text("Best", m_Streak, 19f, Color.white, TextAlignmentOptions.TopLeft, false);
            m_StreakBest.textWrappingMode = TextWrappingModes.NoWrap;
            m_StreakBest.overflowMode = TextOverflowModes.Ellipsis;
            m_StreakBest.raycastTarget = false;
        }

        /// <summary>
        /// Shows the streak box on the Random Mix level's card (open, and UI Skin > Puzzles map > Show streak ticked). A streak
        /// the map hasn't shown yet starts at the old count; <see cref="AnimateStreak"/> rolls it once the card is settled.
        /// </summary>
        void PaintStreak(PuzzleLevel level, PuzzleMapLook look, bool open)
        {
            bool show = look.showStreak && open && IsRandomLevel(level);
            m_Streak.gameObject.SetActive(show);
            if (!show)
            {
                // Leaving mid-roll: the rest of it is skipped (the box shows the saved streak next time).
                if (m_StreakRoll >= 0f) EndStreakRoll(look, false);
                return;
            }
            m_StreakBox.color = look.streakBox;
            m_StreakTitle.text = Loc.Get("puzzles.streak_title");
            m_StreakTitle.color = look.cardDimText;
            if (m_StreakRoll >= 0f) SetStreak(look, m_StreakValue, m_StreakBestShown, false);
            else if (ProgressStore.RandomStreakChanged)
                SetStreak(look, ProgressStore.RandomStreakShown, Mathf.Max(ProgressStore.BestRandomStreakShown, ProgressStore.RandomStreakShown), false);
            else SetStreak(look, ProgressStore.RandomStreak, ProgressStore.BestRandomStreak, false);
        }

        /// <summary>Paints a count and a best (both may be mid-roll), and the tooltip.</summary>
        void SetStreak(PuzzleMapLook look, int value, int best, bool pop)
        {
            value = Mathf.Max(0, value);
            best = Mathf.Max(best, value);
            m_StreakValue = value;
            m_StreakBestShown = best;
            bool hot = value > 0;
            var colour = hot ? look.streakColour : look.streakColdColour;

            m_StreakCount.text = value.ToString();
            m_StreakCount.color = colour;
            bool ownArt = look.streakIcon != null;
            m_StreakIcon.sprite = ownArt ? look.streakIcon : RuntimeSprites.Flame;
            m_StreakIcon.color = ownArt && look.streakIconKeepsColours ? (hot ? Color.white : new Color(0.55f, 0.55f, 0.6f, 0.55f)) : colour;
            m_StreakGlow.gameObject.SetActive(hot);
            m_StreakGlow.color = WithAlpha(look.streakColour, 0.34f);

            m_StreakBest.text = best > 0 ? Loc.Get("puzzles.streak_best", "count", best) : Loc.Get("puzzles.streak_none");
            // Your best is the streak you're on: it lights up.
            m_StreakBest.color = hot && value >= best ? look.streakColour : look.cardDimText;

            var tip = TipText.Titled(Loc.Get("puzzles.streak_title"), Loc.Get("puzzles.streak_now", "count", value))
                .Line(Loc.Get("puzzles.streak_tip"));
            if (best > 0) tip.Detail(Loc.Get("puzzles.streak_best", "count", best));
            m_StreakTip.Text = tip;

            LayoutStreak(0f);
            if (pop && isActiveAndEnabled)
            {
                UITween.Punch(this, m_StreakCount.rectTransform, 0.32f, 0.28f);
                UITween.Punch(this, m_StreakFlame, 0.2f, 0.3f);
            }
        }

        /// <summary>Places the flame, the count (as wide as its digits) and the words after it. <paramref name="shake"/> nudges the flame and count sideways.</summary>
        void LayoutStreak(float shake)
        {
            m_StreakFlame.anchoredPosition = new Vector2(StreakPad + StreakIconSize * 0.5f + shake, 0f);
            float left = StreakPad + StreakIconSize + StreakGap;
            float width = Mathf.Max(26f, m_StreakCount.GetPreferredValues(m_StreakCount.text, 400f, 80f).x);
            var count = m_StreakCount.rectTransform;
            count.anchorMin = count.anchorMax = new Vector2(0f, 0.5f);
            // Centred, so its pop grows from the middle of the digits.
            count.pivot = new Vector2(0.5f, 0.5f);
            count.sizeDelta = new Vector2(width + 4f, StreakHeight - 12f);
            count.anchoredPosition = new Vector2(left + width * 0.5f + shake, 0f);
            float words = left + width + StreakGap;
            UiFactory.Place(m_StreakTitle.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(words, 1f), new Vector2(-StreakPad, 25f));
            UiFactory.Place(m_StreakBest.rectTransform, new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(words, -25f), new Vector2(-StreakPad, -1f));
        }

        /// <summary>
        /// Every frame, while the Random Mix card shows: a streak the map hasn't shown yet rolls to its new count once
        /// (after any celebration, and once the marker has arrived). Up: the count ticks up one win at a time, each tick
        /// popping the count and the flame with a flare of the glow; passing your best lights the best line. Down (a loss, or
        /// starting over): the count shivers, cools and drops to 0. In between, the flame flickers gently while a streak is going.
        /// </summary>
        void AnimateStreak(PuzzleMapLook look)
        {
            if (m_Streak == null || !m_Streak.gameObject.activeInHierarchy) return;
            float dt = Time.unscaledDeltaTime;
            if (m_StreakRoll < 0f)
            {
                if (ProgressStore.RandomStreakChanged)
                {
                    if (m_Celebration != null || ModalDialog.IsOpen || m_Walking) return;
                    m_StreakFrom = ProgressStore.RandomStreakShown;
                    m_StreakTo = ProgressStore.RandomStreak;
                    // The count starts from what the map last showed; the best shows its old value until the roll passes it.
                    SetStreak(look, m_StreakFrom, Mathf.Max(ProgressStore.BestRandomStreakShown, m_StreakFrom), false);
                    ProgressStore.MarkRandomStreakShown();
                    m_StreakRoll = 0f;
                    return;
                }
                // A change made somewhere else (the Progression Tester) shows at once.
                if (m_StreakValue != ProgressStore.RandomStreak || m_StreakBestShown != ProgressStore.BestRandomStreak)
                    SetStreak(look, ProgressStore.RandomStreak, ProgressStore.BestRandomStreak, false);
                Flicker(look, 0f);
                return;
            }

            m_StreakRoll += dt;
            float t = m_StreakRoll - StreakRollDelay;
            if (t < 0f) return;
            if (m_StreakTo > m_StreakFrom)
            {
                int steps = m_StreakTo - m_StreakFrom;
                float step = Mathf.Min(UITween.Scaled(look.streakStepSeconds), StreakRollLongest / steps);
                int value = step <= 0.001f ? m_StreakTo : Mathf.Min(m_StreakTo, m_StreakFrom + 1 + (int)(t / step));
                if (value != m_StreakValue)
                {
                    SetStreak(look, value, Mathf.Max(m_StreakBestShown, value), true);
                    AudioService.Play(value == m_StreakTo ? Sfx.StarArrive : Sfx.Coin);
                }
                // Each tick flares the glow, then it settles.
                float since = step > 0.001f ? t - (value - m_StreakFrom - 1) * step : 1f;
                Flicker(look, 1f - Mathf.Clamp01(since / 0.4f));
                if (value >= m_StreakTo && since >= 0.45f) EndStreakRoll(look, true);
            }
            else
            {
                // The streak ended: the count shivers and cools, then drops.
                float duration = UITween.Scaled(0.55f);
                float k = duration > 0.001f ? Mathf.Clamp01(t / duration) : 1f;
                if (k < 0.5f)
                {
                    var cooling = Color.Lerp(look.streakColour, look.streakColdColour, k * 2f);
                    m_StreakCount.color = cooling;
                    if (look.streakIcon == null || !look.streakIconKeepsColours) m_StreakIcon.color = cooling;
                    m_StreakGlow.color = WithAlpha(look.streakColour, 0.34f * (1f - k * 2f));
                }
                else if (m_StreakValue != m_StreakTo) SetStreak(look, m_StreakTo, ProgressStore.BestRandomStreak, false);
                LayoutStreak(Mathf.Sin(t * 68f) * 7f * (1f - k));
                if (k >= 1f) EndStreakRoll(look, true);
            }
        }

        /// <summary>Ends a roll: the box shows the saved streak and best, in place.</summary>
        void EndStreakRoll(PuzzleMapLook look, bool paint)
        {
            m_StreakRoll = -1f;
            if (paint) SetStreak(look, ProgressStore.RandomStreak, ProgressStore.BestRandomStreak, false);
            else LayoutStreak(0f);
            m_StreakIcon.rectTransform.localScale = Vector3.one;
        }

        /// <summary>The flame's gentle flicker while a streak is going, plus <paramref name="flare"/> (0-1) of extra glow.</summary>
        void Flicker(PuzzleMapLook look, float flare)
        {
            if (m_StreakValue <= 0)
            {
                m_StreakIcon.rectTransform.localScale = Vector3.one;
                return;
            }
            float time = Time.unscaledTime;
            float wave = Mathf.Sin(time * 5.3f) * 0.6f + Mathf.Sin(time * 8.9f + 1.3f) * 0.4f;
            m_StreakIcon.rectTransform.localScale = new Vector3(1f - 0.025f * wave, 1f + 0.05f * wave, 1f);
            m_StreakGlow.color = WithAlpha(look.streakColour, Mathf.Clamp01(0.3f + 0.06f * wave + 0.45f * flare));
        }

        static Color WithAlpha(Color colour, float alpha) => new Color(colour.r, colour.g, colour.b, alpha);

        // ================================================================== every frame

        void Update()
        {
            if (!IsVisible) return;
            var look = PuzzleMapLook.OrDefault;
            LayoutMap(look, false);
            AnimateSections(look);
            AnimateNodes(look);
            AnimateGates(look);
            AnimateMarker(look);
            AnimateSparkles(look);
            AnimateKeyViewers(look);
            AnimateStreak(look);
            HandleInput();
        }

        void HandleInput()
        {
            if (InputHelper.IsTyping || ModalDialog.IsOpen) return;
            if (m_Celebration != null)
            {
                // Any key or click hurries the celebration along.
                if (InputHelper.MenuPressed(HotKey.Enter) || InputHelper.MenuPressed(HotKey.Space) || InputHelper.MenuPressed(HotKey.Escape) ||
                    PointerPressed())
                    m_SkipCelebration = true;
                return;
            }
            if (InputHelper.MenuPressed(HotKey.Escape)) GoBack();
            else if (InputHelper.MenuPressed(HotKey.Left)) Step(-1);
            else if (InputHelper.MenuPressed(HotKey.Right)) Step(1);
            // Up / down: the level before / after, as left / right (2026-12-19: they no longer jump between areas; the road
            // and its area icons are the way from one area to the next).
            else if (InputHelper.MenuPressed(HotKey.Up)) Step(-1);
            else if (InputHelper.MenuPressed(HotKey.Down)) Step(1);
            else if (InputHelper.MenuPressed(HotKey.Enter) || InputHelper.MenuPressed(HotKey.Space)) OnPlay();
        }

        static bool PointerPressed()
        {
#if ENABLE_INPUT_SYSTEM
            var mouse = UnityEngine.InputSystem.Mouse.current;
            return mouse != null && mouse.leftButton.wasPressedThisFrame;
#else
            return Input.GetMouseButtonDown(0);
#endif
        }

        void AnimateNodes(PuzzleMapLook look)
        {
            float now = Time.unscaledTime;
            float dt = Time.unscaledDeltaTime;
            for (int i = 0; i < Count && i < m_Nodes.Count; i++)
            {
                var n = m_Nodes[i];
                bool selected = i == m_Selected;
                float scale = selected ? look.selectedScale : 1f;
                if (n.Hovered && !selected) scale += 0.06f;
                if (IsNew(i) && !selected && look.newPulse > 0f) scale *= 1f + (Mathf.Sin(now * 4f + i) * 0.5f + 0.5f) * look.newPulse;
                n.Punch = Mathf.MoveTowards(n.Punch, 0f, dt * 2.6f);
                scale *= 1f + Mathf.Sin(n.Punch * Mathf.PI) * 0.35f * n.Punch;
                float current = n.Body.localScale.x;
                n.Body.localScale = Vector3.one * Mathf.Lerp(current, scale, 1f - Mathf.Exp(-dt * 14f));

                n.Shake = Mathf.MoveTowards(n.Shake, 0f, dt * 2.2f);
                float wobble = n.Shake > 0f ? Mathf.Sin(now * 60f) * 14f * n.Shake : 0f;
                n.Body.localRotation = Quaternion.Euler(0f, 0f, wobble);

                // The selected node's rays turn slowly behind it.
                var colour = look.LevelColour(Library.At(i));
                float raysAlpha = selected && ShownUnlocked(i) ? 0.32f : 0f;
                var rays = n.Rays.color;
                rays = new Color(colour.r, colour.g, colour.b, Mathf.Lerp(rays.a, raysAlpha, 1f - Mathf.Exp(-dt * 8f)));
                n.Rays.color = rays;
                n.Rays.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -now * 18f);

                if (n.NewTag.gameObject.activeSelf)
                    n.NewTag.rectTransform.anchoredPosition = new Vector2(0f, 6f + Mathf.Abs(Mathf.Sin(now * 3.2f + i)) * 6f);
            }
        }

        void AnimateMarker(PuzzleMapLook look)
        {
            if (!look.showMarker || m_MarkerAt < 0 || m_MarkerAt >= m_Points.Count) return;
            if (!m_Walking) m_MarkerPos = m_Points[m_MarkerAt];
            float node = look.nodeSize * (m_Walking ? 1f : (m_MarkerAt == m_Selected ? look.selectedScale : 1f));
            float bob = m_Walking ? 0f : Mathf.Sin(Time.unscaledTime * 3f) * 6f;
            float lift = node * 0.5f + look.markerSize * 0.62f + bob + m_MarkerHop;
            m_Marker.anchoredPosition = m_MarkerPos + new Vector2(0f, lift);
            m_MarkerShadow.rectTransform.anchoredPosition = new Vector2(0f, -lift * 0.02f);
            float squash = m_Walking ? 1f + Mathf.Sin(Time.unscaledTime * 24f) * 0.04f : 1f;
            m_Marker.localScale = new Vector3(1f / squash, squash, 1f);
            m_Marker.SetAsLastSibling();
        }

        void SnapMarker()
        {
            if (m_MarkerAt >= 0 && m_MarkerAt < m_Points.Count) m_MarkerPos = m_Points[m_MarkerAt];
            m_MarkerPath = Mathf.Max(0, m_MarkerAt);
            m_MarkerHop = 0f;
            m_Walking = false;
        }

        void AnimateSparkles(PuzzleMapLook look)
        {
            // Each area can have its own sparkle colour (2026-12-18).
            var sparkleColour = AreaLook(m_Section, look).Sparkles(look);
            float dt = Time.unscaledDeltaTime;
            float now = Time.unscaledTime;
            var rect = m_SparkleLayer.rect;
            float halfW = Mathf.Max(960f, rect.width * 0.5f + 200f), halfH = Mathf.Max(540f, rect.height * 0.5f + 60f);
            for (int i = 0; i < m_Sparkles.Count && i < look.sparkles; i++)
            {
                var s = m_Sparkles[i];
                var p = s.Rect.anchoredPosition + s.Velocity * dt;
                if (p.y > halfH) p = new Vector2(Random.Range(-halfW, halfW), -halfH);
                s.Rect.anchoredPosition = p;
                float twinkle = Mathf.Sin(now * s.Speed * 2f + s.Phase) * 0.5f + 0.5f;
                var c = sparkleColour;
                s.Image.color = new Color(c.r, c.g, c.b, c.a * (0.35f + twinkle * 0.65f));
                s.Rect.sizeDelta = Vector2.one * s.Size * (0.7f + twinkle * 0.5f);
            }
        }

        // ================================================================== choosing and playing

        void OnNodeHover(int index, bool hovered)
        {
            if (index < m_Nodes.Count) m_Nodes[index].Hovered = hovered;
            if (hovered && m_Celebration == null && ShownUnlocked(index)) AudioService.Play(Sfx.Hover);
        }

        void OnNodeClicked(int index)
        {
            if (m_Celebration != null)
            {
                m_SkipCelebration = true;
                return;
            }
            // A second click on the selected level plays it.
            if (index == m_Selected && ShownUnlocked(index))
            {
                OnPlay();
                return;
            }
            Select(index, true);
        }

        /// <summary>Left / right: the next open level that way (in the next area too: the map slides along with your streamer).</summary>
        void Step(int direction)
        {
            int next = m_Selected + direction;
            if (next < 0 || next >= Count) return;
            if (!ShownUnlocked(next))
            {
                // The road ends at a locked level: it shakes. In an area not reached yet (off the map), the icon leading
                // there shakes instead.
                var gate = SectionOf(next) != SectionOf(m_Selected) ? GateTo(SectionOf(m_Selected), SectionOf(next)) : null;
                if (gate != null) gate.Shake = 1f;
                else m_Nodes[next].Shake = 1f;
                AudioService.Play(Sfx.Error);
                return;
            }
            Select(next, true);
        }

        void Select(int index, bool walk)
        {
            if (index < 0 || index >= Count) return;
            if (!ShownUnlocked(index))
            {
                // A locked level: its card says how to open it; the marker stays.
                m_Nodes[index].Shake = 1f;
                AudioService.Play(Sfx.Error);
                m_Selected = index;
                PaintCard(PuzzleMapLook.OrDefault);
                return;
            }
            m_Selected = index;
            PuzzleProgress.LastSelected = index;
            m_LastInSection[SectionOf(index)] = index;
            AudioService.Play(Sfx.Click);
            PaintCard(PuzzleMapLook.OrDefault);
            UITween.Punch(this, m_Card, 0.035f, 0.22f);
            // The marker turns into the streamer for this level (its own streamer until it's beaten).
            PaintMarkerPortrait(PuzzleMapLook.OrDefault, true);
            // Another area: the map slides there and its name crosses the map (2026-12-18).
            SetSection(SectionOf(index), true);
            if (walk) WalkTo(index);
        }

        void WalkTo(int index)
        {
            if (m_Walk != null) StopCoroutine(m_Walk);
            m_Walk = StartCoroutine(Walk(index));
        }

        /// <summary>
        /// The walk along the road (2026-12-09, third batch): one run from wherever the marker is to the target, hopping at
        /// every level it passes (the marker never cuts across). The longer the walk, the quicker each hop
        /// (<see cref="PuzzleMapLook.WalkSeconds"/>): it eases in and out as a whole rather than stopping at every node, and
        /// a new pick mid-walk carries on from where the marker is instead of snapping back to the last level.
        /// </summary>
        IEnumerator Walk(int target)
        {
            var look = PuzzleMapLook.OrDefault;
            float from = m_Walking ? m_MarkerPath : m_MarkerAt;
            float distance = Mathf.Abs(target - from);
            if (m_MarkerAt < 0 || !look.showMarker || m_Points.Count < 2 || distance < 0.001f)
            {
                m_MarkerAt = target;
                SnapMarker();
                m_Walk = null;
                yield break;
            }
            int direction = target > from ? 1 : -1;
            // Already running the same way: no ease-in, so it doesn't slow down and start again.
            bool carryOn = m_Walking && direction == m_WalkDirection;
            m_Walking = true;
            m_WalkDirection = direction;

            float duration = look.WalkSeconds(distance);
            // Into another area (2026-12-18): at least as long as the map's slide, so your streamer walks in as it arrives.
            if (SectionOf(Mathf.RoundToInt(from)) != SectionOf(target)) duration = Mathf.Max(duration, look.areaSlideSeconds);
            duration = UITween.Scaled(duration);
            float height = look.HopHeight(distance);
            // The next level the marker lands on.
            int next = direction > 0 ? Mathf.FloorToInt(from + 0.001f) + 1 : Mathf.CeilToInt(from - 0.001f) - 1;
            float start = Time.unscaledTime;
            while (true)
            {
                float t = duration <= 0f ? 1f : Mathf.Clamp01((Time.unscaledTime - start) / duration);
                float e = carryOn ? 1f - (1f - t) * (1f - t) : UITween.EaseInOut(t);
                float path = Mathf.Clamp(Mathf.Lerp(from, target, e), 0f, m_Points.Count - 1);
                m_MarkerPath = path;
                int seg = Mathf.Clamp(Mathf.FloorToInt(path), 0, m_Points.Count - 2);
                m_MarkerPos = RoadPoint(seg, path - seg);
                float within = path - Mathf.Floor(path);
                m_MarkerHop = Mathf.Sin(within * Mathf.PI) * height;

                // Every level passed is a landing: the marker stands there, the node bounces.
                while (direction > 0 ? next <= target && path >= next - 0.0001f : next >= target && path <= next + 0.0001f)
                {
                    m_MarkerAt = next;
                    if (duration > 0f || next == target) AudioService.Play(Sfx.GuestArrive);
                    if (next < m_Nodes.Count) m_Nodes[next].Punch = next == target ? 0.6f : 0.4f;
                    next += direction;
                }
                if (t >= 1f) break;
                yield return null;
            }
            m_MarkerAt = target;
            m_MarkerPath = target;
            m_MarkerHop = 0f;
            m_Walking = false;
            m_Walk = null;
        }

        void OnPlay()
        {
            if (m_Celebration != null) return;
            int i = m_Selected;
            var level = Library.At(i);
            if (level == null) return;
            if (!ShownUnlocked(i))
            {
                m_Nodes[i].Shake = 1f;
                AudioService.Play(Sfx.Error);
                return;
            }
            PuzzleProgress.LastSelected = i;
            AudioService.Play(Sfx.Purchase);

            if (level.tutorial)
            {
                // The tutorial starts straight away (its own set, always dealt the same, never saved), with The Student.
                SceneFlow.StartSinglePlayer(TutorialLaunch(level.id));
                return;
            }

            // The level's season in progress carries on where it was left (2026-12-05: each level has its own save).
            string slot = SaveSlots.Puzzle(level.id);
            AppSettings.LastScenario = level.scenarioId;
            if (SaveSystem.HasSave(slot))
            {
                SceneFlow.StartSinglePlayer(new SinglePlayerLaunch
                {
                    ContinueSave = true,
                    SaveSlot = slot,
                    ScenarioId = level.scenarioId,
                    PuzzleLevel = level.id,
                    Mode = GameMode.Classic,
                });
                return;
            }
            StartLevel(level);
        }

        /// <summary>
        /// A new season of a level (into its save slot). A level not beaten yet starts at once with its own streamer
        /// (2026-12-18); a beaten one goes to the streamer select first (its Back comes back here). The Custom Game opens the
        /// Custom Set pop-up first, on your saved set.
        /// </summary>
        void StartLevel(PuzzleLevel level)
        {
            if (level.custom)
            {
                CustomSetView.Edit(CustomSetStore.Load(), set => LaunchLevel(level, set));
                return;
            }
            LaunchLevel(level, null);
        }

        void LaunchLevel(PuzzleLevel level, List<GuestType> customSet)
        {
            var launch = new SinglePlayerLaunch
            {
                ScenarioId = level.scenarioId,
                Seed = (uint)Random.Range(1, int.MaxValue),
                VenueChoice = AppSettings.VenueAuto,
                Mode = GameMode.Classic,
                PuzzleLevel = level.id,
                SaveSlot = SaveSlots.Puzzle(level.id),
                CustomSet = customSet,
            };
            AppSettings.LastScenario = level.scenarioId;
            int index = Library.IndexOf(level.id);
            if (level.HasFixedStreamer && (index < 0 || !PuzzleProgress.IsComplete(index)))
            {
                launch.Streamer = (byte)level.streamer;
                launch.FixedStreamer = true;
                SceneFlow.StartSinglePlayer(launch);
                return;
            }
            m_Menu.PickStreamersAndStart(launch, true);
        }

        /// <summary>Restart: a new season of the level in place of the one in progress (it's replaced once the new one starts).</summary>
        void AskRestart()
        {
            if (m_Celebration != null || ModalDialog.IsOpen) return;
            var level = Library.At(m_Selected);
            if (level == null || level.tutorial) return;
            PuzzleProgress.LastSelected = m_Selected;
            // Random Mix (2026-12-09): starting over ends a win streak, and the dialog says so.
            ModalDialog.Show(Loc.Get("puzzles.restart_title"),
                Loc.Get("puzzles.restart_body", "level", $"<b>{LevelName(m_Selected)}</b>") + ProgressStore.RestartStreakWarning(level.scenarioId),
                () => StartLevel(level), Loc.Get("puzzles.restart"), Loc.Get("common.cancel"));
        }

        /// <summary>
        /// The interactive tutorial's launch (the map's first level, and How to Play's Play the Tutorial): its own set, its
        /// fixed seed, never saved, played by The Student (a streamer only the tutorial has).
        /// </summary>
        public static SinglePlayerLaunch TutorialLaunch(string levelId = PuzzleLibrary.TutorialId) => new SinglePlayerLaunch
        {
            Tutorial = true,
            PuzzleLevel = string.IsNullOrEmpty(levelId) ? PuzzleLibrary.TutorialId : levelId,
            ScenarioId = ScenarioCatalog.TutorialScenarioId,
            Seed = ScenarioCatalog.TutorialSeed,
            Streamer = (byte)StreamerType.TheStudent,
            Mode = GameMode.Classic,
        };

        void AskSkipTutorial()
        {
            if (m_Celebration != null || ModalDialog.IsOpen) return;
            ModalDialog.Show(Loc.Get("tutorial.skip_title"), Loc.Get("puzzles.skip_tutorial_body"), () =>
            {
                PuzzleProgress.SkipTutorial();
                // The next level's unlock plays now.
                m_Celebration = StartCoroutine(Celebrate());
            }, Loc.Get("tutorial.skip_confirm"), Loc.Get("tutorial.skip_cancel"));
        }

        void GoBack()
        {
            if (m_Celebration != null)
            {
                m_SkipCelebration = true;
                return;
            }
            m_Menu.ShowSinglePlayer();
        }

        // ================================================================== the celebration (coming back with progress)

        /// <summary>
        /// Plays what's new, level by level: the stars pop in (the cleared badge with them), then the road to the next level
        /// lights up dot by dot, its padlock shakes and breaks, it pops open with NEW, and your streamer hops over. Any key or
        /// click hurries it to the end.
        /// </summary>
        IEnumerator Celebrate()
        {
            var look = PuzzleMapLook.OrDefault;
            // Let the screen fade in first.
            yield return Wait(0.45f);
            int count = Count;
            int lastRevealed = -1;
            for (int i = 0; i < count; i++)
            {
                var unshown = PuzzleProgress.UnshownStars(i);
                bool wasComplete = ShownComplete(i);
                if (unshown != PuzzleStars.None || (!wasComplete && PuzzleProgress.IsComplete(i)))
                {
                    if (i != m_Selected && ShownUnlocked(i))
                    {
                        Select(i, true);
                        while (m_Walk != null && !m_SkipCelebration) yield return null;
                    }
                    yield return PopStars(i, unshown, look);
                    PuzzleProgress.MarkStarsShown(i);
                }

                if (i + 1 < count && Library.lockProgression && PuzzleProgress.NeedsReveal(i + 1))
                {
                    yield return Reveal(i, look);
                    PuzzleProgress.MarkRevealed(i + 1);
                    lastRevealed = i + 1;
                }
            }
            // Anything else (a level revealed out of order by the tester) without the show.
            SyncShownToSaved(false);
            m_Celebration = null;
            RefreshAll();
            if (lastRevealed >= 0)
            {
                m_Selected = lastRevealed;
                PuzzleProgress.LastSelected = lastRevealed;
                m_LastInSection[SectionOf(lastRevealed)] = lastRevealed;
                SetSection(SectionOf(lastRevealed), false);
                PaintCard(look);
                PaintMarkerPortrait(look, true);
                WalkTo(lastRevealed);
            }
        }

        IEnumerator PopStars(int i, PuzzleStars unshown, PuzzleMapLook look)
        {
            var n = m_Nodes[i];
            var have = ShownStars(i);
            for (int slot = 0; slot < 3; slot++)
            {
                var bit = PuzzleProgress.StarInSlot(i, slot);
                if ((unshown & bit) == 0) continue;
                have |= bit;
                m_ShownStars[i] = have;
                PaintNode(i, look);
                if (i == m_Selected) PaintCard(look);
                if (slot < n.Stars.Count)
                {
                    var star = n.Stars[slot].rectTransform;
                    Burst(star.position, look.starColour, 0.9f);
                    if (!m_SkipCelebration) yield return UITween.Run(UITween.Scaled(0.24f), t => star.localScale = Vector3.one * Mathf.LerpUnclamped(2.4f, 1f, UITween.EaseOutBack(t)));
                    star.localScale = Vector3.one;
                }
                AudioService.Play(Sfx.StarArrive);
                if (!m_SkipCelebration) yield return Wait(look.starPopSeconds);
            }
            if (!ShownComplete(i) && PuzzleProgress.IsComplete(i))
            {
                m_ShownComplete[i] = true;
                PaintNode(i, look);
                n.Punch = 1f;
                Burst(n.Badge.rectTransform.position, look.clearedBadge, 0.7f);
                AudioService.Play(Sfx.Coin);
                if (!m_SkipCelebration) yield return Wait(0.35f);
            }
            PaintHeader(look);
        }

        /// <summary>The road from level <paramref name="from"/> to the next lights up, the padlock breaks and the level opens.</summary>
        IEnumerator Reveal(int from, PuzzleMapLook look)
        {
            int to = from + 1;
            // Stand on the level just done first.
            if (m_MarkerAt != from && ShownUnlocked(from))
            {
                Select(from, true);
                while (m_Walk != null && !m_SkipCelebration) yield return null;
            }

            if (from < m_SegmentStart.Count)
            {
                int start = m_SegmentStart[from], dots = m_SegmentCount[from];
                int split = from < m_SegmentSplit.Count ? Mathf.Clamp(m_SegmentSplit[from], 0, dots) : dots;
                // 2026-12-19: into a new area, the road lights up to the exit icon at this area's edge, its padlock breaks,
                // the map slides over (NEW AREA across it) and the road lights up on from the entry icon to the level.
                yield return FillRoad(start, 0, split, look);
                var exit = ExitGate(from);
                if (exit != null && !GateOpen(exit))
                {
                    yield return OpenGate(exit, look);
                    SetSection(SectionOf(to), !m_SkipCelebration, true);
                    if (!m_SkipCelebration) yield return Wait(look.areaSlideSeconds + 0.2f);
                    var entry = EntryGate(from);
                    if (entry != null) entry.Punch = 0.6f;
                }
                yield return FillRoad(start, split, dots, look);
            }

            var node = m_Nodes[to];
            // The next level opens in a new area (2026-12-18): the map slides there first, with NEW AREA across it, so the
            // padlock breaks on screen.
            if (SectionOf(to) != m_Section)
            {
                SetSection(SectionOf(to), !m_SkipCelebration, true);
                if (!m_SkipCelebration) yield return Wait(look.areaSlideSeconds + 0.2f);
            }
            // The padlock shakes, then breaks open.
            node.Shake = 1f;
            AudioService.Play(Sfx.DoorKnock);
            if (!m_SkipCelebration) yield return Wait(0.5f);
            var lockRect = node.Lock.rectTransform;
            if (!m_SkipCelebration)
                yield return UITween.Run(UITween.Scaled(0.22f), t =>
                {
                    lockRect.localScale = Vector3.one * Mathf.Lerp(1f, 1.8f, t);
                    node.Lock.color = new Color(1f, 1f, 1f, 0.75f * (1f - t));
                });
            lockRect.localScale = Vector3.one;
            m_ShownUnlocked[to] = true;
            PaintNode(to, look);
            PaintRoad(look);
            PaintGates(look);
            node.Punch = 1f;
            Burst(node.Root.position, look.LevelColour(Library.At(to)), 1.4f);
            AudioService.Play(Sfx.Expand);
            if (node.NewTag.gameObject.activeSelf) UITween.PopIn(this, node.NewTag.rectTransform, 0.3f, 0.1f, 0.2f);
            PaintHeader(look);
            if (!m_SkipCelebration) yield return Wait(0.35f);

            // Your streamer hops over to it (into a new area: the map slides there with NEW AREA across it).
            m_Selected = to;
            PuzzleProgress.LastSelected = to;
            m_LastInSection[SectionOf(to)] = to;
            PaintCard(look);
            PaintMarkerPortrait(look, true);
            if (SectionOf(to) != m_Section) SetSection(SectionOf(to), !m_SkipCelebration, true);
            WalkTo(to);
            while (m_Walk != null && !m_SkipCelebration) yield return null;
            if (!m_SkipCelebration) yield return Wait(0.25f);
        }

        /// <summary>Lights up road dots <paramref name="from"/> to <paramref name="to"/> of a segment (starting at dot <paramref name="start"/>), one by one.</summary>
        IEnumerator FillRoad(int start, int from, int to, PuzzleMapLook look)
        {
            for (int k = from; k < to; k++)
            {
                int index = start + k;
                if (index < m_DotLit.Count) m_DotLit[index] = 1f;
                if (index < m_Dots.Count)
                {
                    m_Dots[index].color = look.roadColour;
                    var dot = m_Dots[index].rectTransform;
                    if (!m_SkipCelebration) StartCoroutine(UITween.Run(UITween.Scaled(0.2f), t => dot.localScale = Vector3.one * Mathf.LerpUnclamped(1.9f, 1f, UITween.EaseOutBack(t))));
                }
                if ((k - from) % 3 == 0) AudioService.Play(Sfx.Coin);
                if (!m_SkipCelebration) yield return Wait(look.roadFillSecondsPerDot);
            }
        }

        /// <summary>An exit icon opens (2026-12-19): its padlock shakes and breaks, and it lights up in the next area's colours.</summary>
        IEnumerator OpenGate(Gate gate, PuzzleMapLook look)
        {
            gate.Shake = 1f;
            AudioService.Play(Sfx.DoorKnock);
            if (!m_SkipCelebration) yield return Wait(0.45f);
            var lockRect = gate.Lock.rectTransform;
            if (!m_SkipCelebration)
                yield return UITween.Run(UITween.Scaled(0.22f), t =>
                {
                    lockRect.localScale = Vector3.one * Mathf.Lerp(1f, 1.8f, t);
                    gate.Lock.color = new Color(1f, 1f, 1f, 0.75f * (1f - t));
                });
            m_OpenedGates.Add(gate.Seg);
            PaintGate(gate, look);
            gate.Punch = 1f;
            Burst(gate.Root.position, AreaLook(gate.Target, look).Accent(look), 1.2f);
            AudioService.Play(Sfx.Expand);
            if (!m_SkipCelebration) yield return Wait(0.3f);
        }

        /// <summary>The map left mid-celebration: everything shows as saved and counts as seen.</summary>
        void FinishCelebrationNow()
        {
            SyncShownToSaved(false);
            m_SkipCelebration = false;
        }

        /// <summary>A burst of rays and a ring at a point (world space), fading out.</summary>
        void Burst(Vector3 worldPosition, Color colour, float size)
        {
            var look = PuzzleMapLook.OrDefault;
            if (!look.bursts || m_SkipCelebration) return;
            var rays = UiFactory.Image("Burst", m_FxLayer, Color.white, RuntimeSprites.Rays);
            rays.raycastTarget = false;
            var rect = rays.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.position = worldPosition;
            float baseSize = look.nodeSize * 1.6f * size;
            var tint = Color.Lerp(colour, look.burstColour, 0.5f);
            var ring = UiFactory.Image("Ring", m_FxLayer, Color.white, RuntimeSprites.Ring);
            ring.raycastTarget = false;
            var ringRect = ring.rectTransform;
            ringRect.anchorMin = ringRect.anchorMax = new Vector2(0.5f, 0.5f);
            ringRect.position = worldPosition;
            StartCoroutine(BurstRoutine(rays, ring, baseSize, tint));
        }

        IEnumerator BurstRoutine(Image rays, Image ring, float size, Color tint)
        {
            float duration = UITween.Scaled(0.7f);
            float start = Time.unscaledTime;
            while (true)
            {
                float t = duration <= 0f ? 1f : Mathf.Clamp01((Time.unscaledTime - start) / duration);
                float e = UITween.EaseOutCubic(t);
                rays.rectTransform.sizeDelta = Vector2.one * size * Mathf.Lerp(0.3f, 1.2f, e);
                rays.rectTransform.localRotation = Quaternion.Euler(0f, 0f, t * 70f);
                rays.color = new Color(tint.r, tint.g, tint.b, tint.a * (1f - t));
                ring.rectTransform.sizeDelta = Vector2.one * size * Mathf.Lerp(0.2f, 0.9f, e);
                ring.color = new Color(tint.r, tint.g, tint.b, (1f - t) * 0.9f);
                if (t >= 1f) break;
                yield return null;
            }
            Destroy(rays.gameObject);
            Destroy(ring.gameObject);
        }

        IEnumerator Wait(float seconds)
        {
            float end = Time.unscaledTime + UITween.Scaled(seconds);
            while (Time.unscaledTime < end && !m_SkipCelebration) yield return null;
        }
    }
}
