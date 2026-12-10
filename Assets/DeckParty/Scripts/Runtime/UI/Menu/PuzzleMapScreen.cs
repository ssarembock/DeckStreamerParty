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
    /// <para>The first level is the interactive tutorial (Skip Tutorial opens the next one). Free Play opens the character
    /// set screen with the sets you've unlocked plus Open Lobby and the Custom Set.</para>
    /// <para>Built at runtime (no Rebuild): <see cref="MainMenuController"/> makes it under the menu's screens. Look: UI Skin >
    /// Puzzles map (<see cref="PuzzleMapLook"/>). Keyboard / pad: left and right choose, Enter / Confirm plays, Esc / Back
    /// goes back.</para>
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
        Image m_Gradient, m_BackgroundArt, m_Vignette;
        Texture2D m_GradientTexture;
        Color m_GradientTop, m_GradientBottom;
        RectTransform m_SparkleLayer;
        readonly List<Sparkle> m_Sparkles = new List<Sparkle>();

        RectTransform m_MapArea;
        Image m_MapArt;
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
        PopUpButton m_Play, m_Restart, m_SkipTutorial, m_Back, m_FreePlay;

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
            if (m_GradientTexture != null) Destroy(m_GradientTexture);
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
        }

        void BuildBackground()
        {
            // Past the 16:9 frame on every side, so wide screens are covered too.
            var back = UiFactory.Rect("Background", m_Root);
            UiFactory.Stretch(back);
            back.offsetMin = new Vector2(-1600f, -900f);
            back.offsetMax = new Vector2(1600f, 900f);
            back.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            m_Gradient = UiFactory.Image("Gradient", back, Color.white);
            UiFactory.Stretch(m_Gradient.rectTransform);
            m_Gradient.raycastTarget = true; // stops clicks reaching the menu behind
            m_BackgroundArt = UiFactory.Image("Art", back, Color.white);
            UiFactory.Stretch(m_BackgroundArt.rectTransform);
            m_BackgroundArt.raycastTarget = false;
            m_BackgroundArt.preserveAspect = false;

            m_SparkleLayer = UiFactory.Rect("Sparkles", m_Root);
            UiFactory.Stretch(m_SparkleLayer);

            m_Vignette = UiFactory.Image("Vignette", m_Root, new Color(0f, 0f, 0f, 0.5f), RuntimeSprites.Vignette);
            UiFactory.Stretch(m_Vignette.rectTransform);
            m_Vignette.raycastTarget = false;
        }

        void BuildMap()
        {
            m_MapArea = UiFactory.Rect("Map", m_Root);
            m_MapArt = UiFactory.Image("MapArt", m_MapArea, Color.white);
            UiFactory.Stretch(m_MapArt.rectTransform);
            m_MapArt.preserveAspect = true;
            m_MapArt.raycastTarget = false;
            m_RoadLayer = Layer("Road", m_MapArea);
            m_NodeLayer = Layer("Nodes", m_MapArea);
            m_FxLayer = Layer("Fx", m_MapArea);

            m_Marker = UiFactory.Rect("Marker", m_MapArea);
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
            m_Title = UiFactory.Text("Title", m_Root, 64f, Color.white, TextAlignmentOptions.TopLeft, true);
            TopLeft(m_Title.rectTransform, 70f, 44f, 1100f, 80f);
            m_Title.raycastTarget = false;
            m_Subtitle = UiFactory.Text("Subtitle", m_Root, 26f, Color.white, TextAlignmentOptions.TopLeft);
            TopLeft(m_Subtitle.rectTransform, 74f, 120f, 1100f, 40f);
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

            m_FreePlay = PopUpButton.Create(m_Root, "FreePlay", Loc.Get("puzzles.free_play"), 260f, 64f, OpenFreePlay, 24f, false);
            PadShortcut.Bind(m_FreePlay.Button, PadAction.Menu);
            var tip = m_FreePlay.gameObject.AddComponent<TooltipTrigger>();
            tip.textKey = "puzzles.free_play_tip";
            // No controls hint along the bottom any more ("Arrow keys to choose · Enter to play · Esc to go back"; removed
            // 2026-12-09): the keys still work.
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
        }

        void PaintBackground(PuzzleMapLook look)
        {
            if (m_GradientTexture == null || m_GradientTop != look.backgroundTop || m_GradientBottom != look.backgroundBottom)
            {
                if (m_GradientTexture == null)
                {
                    m_GradientTexture = new Texture2D(2, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
                }
                for (int y = 0; y < 64; y++)
                {
                    var c = Color.Lerp(look.backgroundBottom, look.backgroundTop, y / 63f);
                    m_GradientTexture.SetPixel(0, y, c);
                    m_GradientTexture.SetPixel(1, y, c);
                }
                m_GradientTexture.Apply();
                m_Gradient.sprite = Sprite.Create(m_GradientTexture, new Rect(0, 0, 2, 64), new Vector2(0.5f, 0.5f), 100f);
                m_GradientTop = look.backgroundTop;
                m_GradientBottom = look.backgroundBottom;
            }
            m_Gradient.color = Color.white;
            m_BackgroundArt.gameObject.SetActive(look.backgroundArt != null);
            m_BackgroundArt.sprite = look.backgroundArt;
            m_BackgroundArt.color = look.backgroundTint;
            m_MapArt.gameObject.SetActive(look.mapArt != null);
            m_MapArt.sprite = look.mapArt;
            m_MapArt.color = look.mapArtTint;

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
            m_Title.text = Loc.Get("puzzles.title");
            m_Title.color = look.titleColour;
            m_Subtitle.text = Loc.Get(Library.lockProgression ? "puzzles.subtitle" : "puzzles.subtitle_open");
            m_Subtitle.color = look.textColour;

            int stars = 0, max = 0, done = 0;
            for (int i = 0; i < Count; i++)
            {
                stars += CountBits((int)ShownStars(i));
                max += PuzzleProgress.MaxStars(i);
                if (ShownComplete(i)) done++;
            }
            m_Totals.text = $"{stars} / {max}\n<size=60%><color=#{ColorUtility.ToHtmlStringRGBA(look.textColour)}>{Loc.Get("puzzles.levels_done", "done", done, "count", Count)}</color></size>";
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
            m_FreePlay.SetCaption(Loc.Get("puzzles.free_play"));
            m_FreePlay.Paint(small, fill, border, text);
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
            // Free Play sits at the map's bottom right.
            var free = m_FreePlay.Rect;
            free.anchorMin = free.anchorMax = new Vector2(1f, 0f);
            free.pivot = new Vector2(1f, 0f);
            free.anchoredPosition = new Vector2(look.cardOnRight ? -(Side + card + Gap) : -Side, 44f);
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
            m_Points.Clear();
            for (int i = 0; i < Count; i++)
            {
                var level = Library.At(i);
                var at = level != null ? level.mapPosition : new Vector2((i + 0.5f) / Mathf.Max(1, Count), 0.5f);
                float x = Mathf.Lerp(-size.x * 0.5f + padX, size.x * 0.5f - padX, Mathf.Clamp01(at.x));
                float y = Mathf.Lerp(-size.y * 0.5f + padBottom, size.y * 0.5f - padTop, Mathf.Clamp01(at.y));
                m_Points.Add(new Vector2(x, y));
            }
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
        }

        void BuildRoad(PuzzleMapLook look)
        {
            m_SegmentStart.Clear();
            m_SegmentCount.Clear();
            int used = 0;
            float spacing = Mathf.Max(6f, look.roadDotSpacing);
            float clear = look.nodeSize * 0.62f;
            for (int seg = 0; seg + 1 < m_Points.Count; seg++)
            {
                m_SegmentStart.Add(used);
                // Walk the curve in small steps and drop a dot every "spacing" along it.
                const int Steps = 80;
                float carried = spacing * 0.5f;
                var previous = RoadPoint(seg, 0f);
                int made = 0;
                for (int k = 1; k <= Steps; k++)
                {
                    var point = RoadPoint(seg, k / (float)Steps);
                    carried += Vector2.Distance(previous, point);
                    previous = point;
                    if (carried < spacing) continue;
                    carried = 0f;
                    if (Vector2.Distance(point, m_Points[seg]) < clear || Vector2.Distance(point, m_Points[seg + 1]) < clear) continue;
                    var dot = Dot(used++);
                    dot.rectTransform.anchoredPosition = point;
                    dot.rectTransform.sizeDelta = new Vector2(look.roadDotSize, look.roadDotSize);
                    made++;
                }
                m_SegmentCount.Add(made);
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
                : setIcon != null ? setIcon
                : level.bonus ? (look.starArt != null ? look.starArt : RuntimeSprites.Star) : null;
            n.Icon.gameObject.SetActive(open && icon != null);
            n.Icon.sprite = icon;
            n.Icon.color = setIcon != null ? (keepColours ? Color.white : look.nodeText) : level.bonus ? look.starColour : look.nodeText;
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
                if (Library.At(i) != null && !Library.At(i).tutorial) number++;
            return number;
        }

        string LevelName(int index)
        {
            var level = Library.At(index);
            return level == null ? string.Empty : ContentText.ScenarioName(level.scenarioId);
        }

        string LevelLabel(int index)
        {
            var level = Library.At(index);
            if (level == null) return string.Empty;
            if (level.tutorial) return Loc.Get("puzzles.tutorial_label");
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
            m_KeyHeader.text = Loc.Get(m_KeyMystery ? "puzzles.key_viewers_mystery" : "puzzles.key_viewers");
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
            AnimateNodes(look);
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
            else if (InputHelper.MenuPressed(HotKey.Left) || InputHelper.MenuPressed(HotKey.Up)) Step(-1);
            else if (InputHelper.MenuPressed(HotKey.Right) || InputHelper.MenuPressed(HotKey.Down)) Step(1);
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
                var c = look.sparkleColour;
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

        /// <summary>Left / right: the next open level that way.</summary>
        void Step(int direction)
        {
            int next = m_Selected + direction;
            if (next < 0 || next >= Count) return;
            if (!ShownUnlocked(next))
            {
                // The road ends at a locked level: it shakes.
                m_Nodes[next].Shake = 1f;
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
            AudioService.Play(Sfx.Click);
            PaintCard(PuzzleMapLook.OrDefault);
            UITween.Punch(this, m_Card, 0.035f, 0.22f);
            // The marker turns into the streamer for this level (The Student on the tutorial).
            PaintMarkerPortrait(PuzzleMapLook.OrDefault, true);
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

            float duration = UITween.Scaled(look.WalkSeconds(distance));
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

        /// <summary>A new season of a level (into its save slot). Your streamer is picked next (its Back comes back here).</summary>
        void StartLevel(PuzzleLevel level)
        {
            var launch = new SinglePlayerLaunch
            {
                ScenarioId = level.scenarioId,
                Seed = (uint)Random.Range(1, int.MaxValue),
                VenueChoice = AppSettings.VenueAuto,
                Mode = GameMode.Classic,
                PuzzleLevel = level.id,
                SaveSlot = SaveSlots.Puzzle(level.id),
            };
            AppSettings.LastScenario = level.scenarioId;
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

        void OpenFreePlay()
        {
            if (m_Celebration != null) return;
            m_Menu.ShowFreePlay();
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
                for (int k = 0; k < dots; k++)
                {
                    int index = start + k;
                    if (index < m_DotLit.Count) m_DotLit[index] = 1f;
                    if (index < m_Dots.Count)
                    {
                        m_Dots[index].color = look.roadColour;
                        var dot = m_Dots[index].rectTransform;
                        if (!m_SkipCelebration) StartCoroutine(UITween.Run(UITween.Scaled(0.2f), t => dot.localScale = Vector3.one * Mathf.LerpUnclamped(1.9f, 1f, UITween.EaseOutBack(t))));
                    }
                    if (k % 3 == 0) AudioService.Play(Sfx.Coin);
                    if (!m_SkipCelebration) yield return Wait(look.roadFillSecondsPerDot);
                }
            }

            var node = m_Nodes[to];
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
            node.Punch = 1f;
            Burst(node.Root.position, look.LevelColour(Library.At(to)), 1.4f);
            AudioService.Play(Sfx.Expand);
            if (node.NewTag.gameObject.activeSelf) UITween.PopIn(this, node.NewTag.rectTransform, 0.3f, 0.1f, 0.2f);
            PaintHeader(look);
            if (!m_SkipCelebration) yield return Wait(0.35f);

            // Your streamer hops over to it.
            m_Selected = to;
            PuzzleProgress.LastSelected = to;
            PaintCard(look);
            PaintMarkerPortrait(look, true);
            WalkTo(to);
            while (m_Walk != null && !m_SkipCelebration) yield return null;
            if (!m_SkipCelebration) yield return Wait(0.25f);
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
