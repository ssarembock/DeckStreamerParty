using System;
using UnityEngine;

namespace DeckParty
{
    /// <summary>Where the tutorial's panel sits.</summary>
    public enum TutorialPanelPlacement
    {
        /// <summary>Beside whatever the step points at (above, below, left or right, wherever it fits), else the corner below.</summary>
        BesideTarget = 0,
        BottomLeft = 1,
        BottomRight = 2,
        TopLeft = 3,
        TopRight = 4,
        Centre = 5,
    }

    /// <summary>
    /// UI Skin > Tutorial (2026-12-05): the look of the Puzzles tutorial's guidance in the Game scene. The panel that explains each
    /// step, the spotlight that dims everything but the button to press, the pulsing ring and the arrow pointing at it, and
    /// the panel's buttons (Next, Skip). Text comes from the strings CSV (tutorial.*). Changes show straight away.
    /// </summary>
    [Serializable]
    public sealed class TutorialLook
    {
        [Header("Panel")]
        public TutorialPanelPlacement placement = TutorialPanelPlacement.BesideTarget;
        [Tooltip("The panel's width (its height follows the text).")]
        [Range(320f, 900f)] public float panelWidth = 560f;
        [Tooltip("Space between the panel and what it points at (or the screen edge).")]
        [Range(0f, 120f)] public float panelGap = 34f;
        public Color panelFill = new Color(0.1f, 0.08f, 0.18f, 0.97f);
        public Color panelBorder = new Color(0.24f, 0.86f, 0.85f);
        [Range(0f, 8f)] public float panelBorderWidth = 3f;
        [Tooltip("Optional 9-sliced picture for the panel (tinted by the panel colour).")]
        public Sprite panelArt;
        [Tooltip("A coloured stripe along the panel's top.")]
        public bool accentStripe = true;
        public Color accent = new Color(0.24f, 0.86f, 0.85f);

        [Header("Guide (optional portrait beside the text)")]
        [Tooltip("A portrait of whoever talks you through it (a mentor, a mascot). Empty: your streamer's portrait, if Use streamer is ticked.")]
        public Sprite guidePortrait;
        [Tooltip("With no portrait above, show your streamer's.")]
        public bool useStreamerPortrait = true;
        [Range(60f, 220f)] public float portraitSize = 112f;
        public Color portraitRing = new Color(0.24f, 0.86f, 0.85f);

        [Header("Text")]
        public Color titleColour = Color.white;
        [Range(18f, 60f)] public float titleSize = 34f;
        public Color bodyColour = new Color(0.88f, 0.86f, 0.95f);
        [Range(14f, 44f)] public float bodySize = 25f;
        [Tooltip("The step counter (\"3 / 12\") and the hint under the text.")]
        public Color dimColour = new Color(0.66f, 0.62f, 0.8f);
        [Tooltip("Letters typed per second as a step appears (0 = all at once).")]
        [Range(0f, 200f)] public float typeSpeed = 90f;

        [Header("Spotlight and pointer")]
        [Tooltip("Dim everything but what the step points at (it also stops clicks outside it while the step waits for you).")]
        public bool spotlight = true;
        [Tooltip("The dimmed screen round the target.")]
        public Color spotlightDim = new Color(0f, 0f, 0f, 0.55f);
        [Tooltip("The ring round what the step points at.")]
        public Color ringColour = new Color(1f, 0.87f, 0.3f);
        [Range(1f, 12f)] public float ringWidth = 5f;
        [Tooltip("Extra room round the target inside the ring.")]
        [Range(0f, 40f)] public float ringPadding = 12f;
        [Tooltip("How fast the ring pulses (pulses a second, 0 = still).")]
        [Range(0f, 4f)] public float ringPulse = 1.3f;
        [Tooltip("Show a bouncing arrow pointing at the target.")]
        public bool arrow = true;
        public Color arrowColour = new Color(1f, 0.87f, 0.3f);
        [Range(30f, 140f)] public float arrowSize = 64f;
        [Tooltip("Optional arrow picture, pointing right (empty: a built-in arrow).")]
        public Sprite arrowArt;

        [Header("Marked cards (the Hype Men step)")]
        [Tooltip("Rings round every card a step singles out inside the spotlight (the Hype Men in the shop).")]
        public bool markCards = true;
        [Tooltip("Ticked: this colour. Unticked: the marked cards' community colour (Hype Men).")]
        public OptionalColour markColour = new OptionalColour(new Color(1f, 0.87f, 0.3f));
        [Range(1f, 12f)] public float markWidth = 4f;
        [Tooltip("Extra room round each marked card inside its ring.")]
        [Range(0f, 30f)] public float markPadding = 6f;
        [Tooltip("How fast the marks pulse (pulses a second, 0 = still).")]
        [Range(0f, 4f)] public float markPulse = 1.6f;
        [Tooltip("The community's icon on each mark's top-left corner.")]
        public bool markIcon = true;
        [Range(20f, 96f)] public float markIconSize = 46f;

        [Header("Buttons")]
        public PopUpButtonLook nextButton = new PopUpButtonLook(new Color(0.24f, 0.86f, 0.85f), new Color(0.06f, 0.05f, 0.1f));
        public PopUpButtonLook skipButton = new PopUpButtonLook(new Color(1f, 1f, 1f, 0.08f), new Color(0.72f, 0.68f, 0.84f));

        [Header("Animation")]
        [Tooltip("Seconds the panel takes to pop in for each step.")]
        [Range(0.05f, 1f)] public float panelPopSeconds = 0.28f;
        [Tooltip("Seconds the spotlight takes to glide to the next target.")]
        [Range(0.05f, 1f)] public float spotlightMoveSeconds = 0.35f;

        /// <summary>The UI Skin's look, or null without a Game Database.</summary>
        public static TutorialLook Current
        {
            get
            {
                var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
                return skin != null ? skin.tutorial : null;
            }
        }

        public static TutorialLook OrDefault => Current ?? s_Default;

        static readonly TutorialLook s_Default = new TutorialLook();
    }
}
