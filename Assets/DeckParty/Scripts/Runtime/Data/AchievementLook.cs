using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeckParty
{
    /// <summary>Where the achievement pop-up shows on the screen (2026-12-18). Stored by number: only append.</summary>
    public enum AchievementPopUpCorner
    {
        TopRight = 0,
        TopCentre = 1,
        TopLeft = 2,
        BottomRight = 3,
        BottomCentre = 4,
        BottomLeft = 5,
    }

    /// <summary>
    /// UI Skin > Achievements (2026-12-18): every achievement's icon (one row per achievement in the Achievement Library),
    /// the pop-up when one unlocks, and the Achievements screen in the main menu. Unticked colours come from one Site
    /// Colours panel (<see cref="coloursFrom"/>, Pop-ups by default), so both follow the game's colours with nothing set.
    /// </summary>
    [Serializable]
    public sealed class AchievementLook
    {
        /// <summary>The pictures per achievement (drawn as rows by the UI Skin inspector, one per library achievement).</summary>
        [HideInInspector] public List<AchievementIcon> icons = new List<AchievementIcon>();

        [Header("Icons")]
        [Tooltip("The icon for an achievement with no picture of its own (empty: a trophy drawn by the game).")]
        public Sprite defaultIcon;
        [Tooltip("The icon of a secret achievement until it's unlocked (empty: a question mark drawn by the game).")]
        public Sprite hiddenIcon;
        [Tooltip("How a locked achievement's icon is tinted when it has no Locked Icon of its own (multiplies the picture: grey " +
                 "and see-through by default).")]
        public Color lockedTint = new Color(0.42f, 0.42f, 0.47f, 0.75f);
        [Tooltip("Draw a round plate behind each icon (on the pop-up and the Achievements screen).")]
        public bool iconPlate = true;
        [Tooltip("The plate behind an unlocked achievement's icon.")]
        public Color unlockedPlate = new Color(1f, 0.78f, 0.25f, 0.22f);
        [Tooltip("The plate behind a locked achievement's icon.")]
        public Color lockedPlate = new Color(1f, 1f, 1f, 0.06f);

        [Header("Colours")]
        [Tooltip("The Site Colours panel the unticked colours below come from (inside, border, texts). Pop-ups by default.")]
        public SiteArea coloursFrom = SiteArea.PopUps;
        [Tooltip("The accent: \"Achievement unlocked\" on the pop-up, its shine, the progress bars and the unlocked cards' edge.")]
        public Color accent = new Color(1f, 0.78f, 0.25f);
        [Tooltip("Tick for the inside colour of the pop-up and the cards (unticked: the panel's inside).")]
        public OptionalColour fill = new OptionalColour(SitePalette.Surface);
        [Tooltip("Tick for the border colour (unticked: the panel's border).")]
        public OptionalColour border = new OptionalColour(SitePalette.Outline);
        [Tooltip("Tick for the names' colour (unticked: the panel's text).")]
        public OptionalColour titleColour = new OptionalColour(SitePalette.Text);
        [Tooltip("Tick for the descriptions' colour (unticked: the panel's secondary text).")]
        public OptionalColour textColour = new OptionalColour(SitePalette.TextDim);

        [Header("Pop-up when one unlocks")]
        [Tooltip("Show the pop-up (unticked: a short notice at the bottom, as before).")]
        public bool popUp = true;
        [Tooltip("Where it shows.")]
        public AchievementPopUpCorner popUpCorner = AchievementPopUpCorner.TopRight;
        [Tooltip("Its distance from that corner (x across, y down or up), in 1920x1080 layout pixels. The default clears the menu bar.")]
        public Vector2 popUpOffset = new Vector2(28f, 150f);
        [Tooltip("Its width.")]
        [Range(360f, 900f)] public float popUpWidth = 580f;
        [Tooltip("The icon's size on it.")]
        [Range(48f, 180f)] public float popUpIconSize = 104f;
        [Tooltip("Seconds it stays (it slides in and out around them). Several unlocks queue up.")]
        [Range(1.5f, 10f)] public float popUpSeconds = 4f;
        [Tooltip("Optional picture for the pop-up's card (9-sliced; tinted by the inside colour: tick it white for the picture's own colours).")]
        public Sprite popUpArt;
        [Tooltip("Play the light sweep across the card when it arrives.")]
        public bool popUpShine = true;

        [Header("Achievements screen")]
        [Tooltip("The dimmed screen behind the list (0 = none: the main menu background shows).")]
        public Color screenBackdrop = new Color(0f, 0f, 0f, 0.45f);
        [Tooltip("A card's width (the list fits as many columns as there's room for).")]
        [Range(320f, 900f)] public float cardWidth = 440f;
        [Tooltip("A card's height.")]
        [Range(100f, 220f)] public float cardHeight = 128f;
        [Tooltip("The icon's size on a card.")]
        [Range(48f, 180f)] public float cardIconSize = 88f;
        [Tooltip("Tick for a locked card's inside colour (unticked: the inside colour, a little darker).")]
        public OptionalColour lockedFill = new OptionalColour(new Color(0.1f, 0.1f, 0.12f));
        [Tooltip("The progress bar's empty part.")]
        public Color progressTrack = new Color(1f, 1f, 1f, 0.12f);
        [Tooltip("Show the progress bar and count (\"12 / 25\") on achievements that count up.")]
        public bool showProgress = true;
        [Tooltip("Show the date an achievement was unlocked.")]
        public bool showDate = true;
        [Tooltip("The section buttons down the left and Back. Tick for their own colours (unticked: a faint fill on the panel " +
                 "with the panel's text; the open section takes the accent).")]
        public PopUpButtonLook buttons = new PopUpButtonLook(new Color(1f, 1f, 1f, 0.08f), Color.white);

        /// <summary>A section button's inside, border and text; the open section uses the accent.</summary>
        public void ButtonColours(bool selected, out Color fillColour, out Color borderColour, out Color text)
        {
            borderColour = buttons.border.Or(new Color(1f, 1f, 1f, 0.25f));
            if (selected)
            {
                fillColour = accent;
                text = SiteColours.IsLight(accent) ? new Color(0.08f, 0.08f, 0.1f) : Color.white;
                return;
            }
            fillColour = buttons.fill.Or(new Color(1f, 1f, 1f, 0.08f));
            text = buttons.text.Or(Title);
        }

        public static AchievementLook Current
        {
            get
            {
                var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
                return skin != null ? skin.achievements : null;
            }
        }

        public static AchievementLook OrDefault => Current ?? s_Default;

        static readonly AchievementLook s_Default = new AchievementLook();

        public Color Site(SiteColourRole role) => SiteColours.Get(role, coloursFrom);

        public Color Fill => fill.Or(Site(SiteColourRole.PanelFill));
        public Color Border => border.Or(Site(SiteColourRole.PanelBorder));
        public Color Title => titleColour.Or(Site(SiteColourRole.Text));
        public Color Text => textColour.Or(Site(SiteColourRole.SecondaryText));
        public Color LockedFill => lockedFill.Or(Color.Lerp(Fill, Color.black, 0.25f));

        /// <summary>The entry for an achievement, or null.</summary>
        public AchievementIcon IconEntry(string id)
        {
            if (icons == null || string.IsNullOrEmpty(id)) return null;
            foreach (var entry in icons)
                if (entry != null && entry.id == id) return entry;
            return null;
        }

        /// <summary>
        /// The picture to show for an achievement and how to tint it. Locked: its Locked Icon in its own colours, else its icon
        /// with <see cref="lockedTint"/>; a secret one not yet unlocked shows <see cref="hiddenIcon"/>. Null sprite = the game
        /// draws its own (trophy or question mark).
        /// </summary>
        public Sprite IconFor(AchievementDefinition definition, bool unlocked, out Color tint, out bool secret)
        {
            tint = Color.white;
            secret = definition != null && definition.hidden && !unlocked;
            if (definition == null) return defaultIcon;
            if (secret)
            {
                tint = hiddenIcon != null ? Color.white : lockedTint;
                return hiddenIcon;
            }
            var entry = IconEntry(definition.id);
            if (!unlocked && entry != null && entry.lockedIcon != null) return entry.lockedIcon;
            var sprite = entry != null && entry.icon != null ? entry.icon : definition.icon != null ? definition.icon : defaultIcon;
            if (!unlocked) tint = lockedTint;
            return sprite;
        }
    }

    /// <summary>UI Skin > Achievements: one achievement's pictures (2026-12-18).</summary>
    [Serializable]
    public sealed class AchievementIcon
    {
        [Tooltip("The achievement's id in the Achievement Library.")]
        public string id;
        [Tooltip("Its icon (the pop-up, the Achievements screen). The stores use their own, uploaded to their sites.")]
        public Sprite icon;
        [Tooltip("Optional picture while it's still locked (empty: the icon, tinted with Locked Tint).")]
        public Sprite lockedIcon;
    }
}
