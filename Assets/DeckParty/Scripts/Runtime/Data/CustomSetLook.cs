using System;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// UI Skin > Custom set pop-up (2026-11-29): the look of the pop-up where a player picks the viewers of their own character
    /// set, and the size of the viewer cards on the character set screen. Every colour left unticked comes from one Site
    /// Colours panel (<see cref="coloursFrom"/>, Pop-ups by default), so the pop-up matches the other pop-ups with nothing set
    /// here. Changes show straight away, also on an open pop-up.
    /// </summary>
    [Serializable]
    public sealed class CustomSetLook
    {
        // ------------------------------------------------------------------ where the defaults come from

        [Tooltip("The Site Colours panel the unticked colours below come from (its inside, border, divider, soft fill and text " +
                 "colours). Pop-ups by default, like the game's other pop-ups.")]
        public SiteArea coloursFrom = SiteArea.PopUps;

        // ------------------------------------------------------------------ the pop-up

        [Tooltip("The dimmed screen behind the pop-up (it also blocks clicks on the menu under it).")]
        public Color backdrop = new Color(0f, 0f, 0f, 0.6f);
        [Tooltip("The pop-up's width and height on the 1920 x 1080 design screen (it shrinks to fit smaller screens).")]
        public Vector2 size = new Vector2(1640f, 960f);
        [Tooltip("Tick for the pop-up's own inside colour (unticked: the panel's inside colour).")]
        public OptionalColour panelFill = new OptionalColour(SitePalette.Surface);
        [Tooltip("Optional picture for the pop-up's inside (9-sliced: set its borders in the Sprite Editor). Empty = the rounded " +
                 "shape. It's tinted by the inside colour: tick that white to show the picture's own colours.")]
        public Sprite panelArt;
        [Tooltip("Draw the line round the pop-up.")]
        public bool panelBorder = true;
        [Tooltip("Tick for the border's own colour (unticked: the panel's border colour).")]
        public OptionalColour panelBorderColour = new OptionalColour(SitePalette.Outline);
        [Tooltip("Tick for the colour of the lines under the title and above the buttons (unticked: the panel's divider colour).")]
        public OptionalColour dividerColour = new OptionalColour(SitePalette.Divider);

        // ------------------------------------------------------------------ texts

        [Tooltip("Tick for the title's own colour (\"Custom set\"). Unticked: the panel's text colour.")]
        public OptionalColour titleColour = new OptionalColour(SitePalette.Text);
        [Tooltip("Tick for the section headings' colour (\"Viewers\", \"Trophy viewers\"). Unticked: the panel's text colour.")]
        public OptionalColour sectionColour = new OptionalColour(SitePalette.Text);
        [Tooltip("Tick for the main texts' colour (the count at the bottom). Unticked: the panel's text colour.")]
        public OptionalColour textColour = new OptionalColour(SitePalette.Text);
        [Tooltip("Tick for the small texts' colour (the line under the title, the counts beside the headings). Unticked: the " +
                 "panel's secondary text colour.")]
        public OptionalColour secondaryTextColour = new OptionalColour(SitePalette.TextDim);
        [Tooltip("The warning when the set can't be used yet (no Trophy viewer picked).")]
        public Color warningColour = SitePalette.Danger;

        // ------------------------------------------------------------------ cards

        [Tooltip("The width of each viewer card in the pop-up (the height follows the card's proportions, as in the shop).")]
        [Range(100f, 280f)] public float cardWidth = 150f;
        [Tooltip("The space between cards (a hovered card tilts and grows into it).")]
        [Range(8f, 60f)] public float cardSpacing = 24f;
        // Retired 2026-12-30 (user request): a picked card has no outline or tick any more, only the darkened look of the
        // cards that aren't picked. Kept so skins saved with them still load; nothing reads them.
        [HideInInspector] public OptionalColour selectedOutline = new OptionalColour(SitePalette.Go);
        [HideInInspector] public float selectedOutlineWidth = 6f;
        [HideInInspector] public Sprite checkIcon;
        [HideInInspector] public OptionalColour checkBadge = new OptionalColour(SitePalette.Go);
        [HideInInspector] public float checkSize = 42f;

        [Tooltip("Tick for the tint over cards that aren't picked (unticked: a soft grey that lets them sink back). The alpha " +
                 "sets how much darker they get (2026-12-30: never see-through, so the icons on top stay solid). Picked cards " +
                 "show as they are: this is the only picked / not picked mark.")]
        public OptionalColour unpickedTint = new OptionalColour(new Color(0.5f, 0.5f, 0.55f, 0.55f));
        [Tooltip("A discounted card shows its own Discount Badge (UI Skin > Shop > Card prefab). A card prefab without one gets " +
                 "this pop-up's \"Sale\" tag on its bottom edge instead: tick for the tag's colour (unticked: red).")]
        public OptionalColour discountTagFill = new OptionalColour(SitePalette.Danger);
        [Tooltip("Tick for the \"Sale\" tag's text colour (unticked: white).")]
        public OptionalColour discountTagText = new OptionalColour(Color.white);
        [Tooltip("Tick for the colour of the \"Always in\" tag on Loyal Fan and Fish (unticked: the panel's soft fill).")]
        public OptionalColour lockedTagFill = new OptionalColour(SitePalette.SurfaceAlt);
        [Tooltip("Tick for the \"Always in\" tag's text colour (unticked: the panel's text colour).")]
        public OptionalColour lockedTagText = new OptionalColour(SitePalette.Text);

        // ------------------------------------------------------------------ buttons

        [Tooltip("Clear All, Select All and Cancel. Tick for their own colours (unticked: the panel's soft fill, border and text).")]
        public PopUpButtonLook buttons = new PopUpButtonLook(SitePalette.SurfaceAlt, SitePalette.Text);
        [Tooltip("The confirm button (a tick: use the set, or close when looking at the host's set). Green unless ticked; its " +
                 "Caption colour tints the built-in tick.")]
        public PopUpButtonLook mainButton = new PopUpButtonLook(SitePalette.Go, Color.white);
        [Tooltip("Optional picture on the main button (it shows a tick, no words). Empty = the UI Skin's Tick icon (Approve, " +
                 "Confirm, Ready), or a built-in tick. Shown in its own colours.")]
        public Sprite confirmIcon;
        [Tooltip("The tick's height on the main button.")]
        [Range(20f, 80f)] public float confirmIconSize = 44f;

        // ------------------------------------------------------------------ the character set screen

        [Tooltip("The width of the viewer cards on the character set screen, under the set's description.")]
        [Range(100f, 280f)] public float previewCardWidth = 150f;
        [Tooltip("The space between those cards.")]
        [Range(8f, 60f)] public float previewSpacing = 24f;

        /// <summary>The UI Skin's look, or null without a Game Database.</summary>
        public static CustomSetLook Current
        {
            get
            {
                var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
                return skin != null ? skin.customSet : null;
            }
        }

        /// <summary>The look to use: the UI Skin's, or the built-in one.</summary>
        public static CustomSetLook OrDefault => Current ?? s_Default;

        static readonly CustomSetLook s_Default = new CustomSetLook();

        /// <summary>A Site Colours colour of the panel the defaults come from.</summary>
        public Color Site(SiteColourRole role) => SiteColours.Get(role, coloursFrom);

        public Color PanelFill => panelFill.Or(Site(SiteColourRole.PanelFill));
        public Color PanelBorder => panelBorderColour.Or(Site(SiteColourRole.PanelBorder));
        public Color Divider => dividerColour.Or(Site(SiteColourRole.Divider));
        public Color Title => titleColour.Or(Site(SiteColourRole.Text));
        public Color Section => sectionColour.Or(Site(SiteColourRole.Text));
        public Color Text => textColour.Or(Site(SiteColourRole.Text));
        public Color SecondaryText => secondaryTextColour.Or(Site(SiteColourRole.SecondaryText));
        public Color UnpickedTint => unpickedTint.Or(new Color(0.5f, 0.5f, 0.55f, 0.55f));
        public Color DiscountTagFill => discountTagFill.Or(SitePalette.Danger);
        public Color DiscountTagText => discountTagText.Or(Color.white);
        public Color LockedTagFill => lockedTagFill.Or(Site(SiteColourRole.SoftFill));
        public Color LockedTagText => lockedTagText.Or(Site(SiteColourRole.Text));

        /// <summary>The small buttons' inside, border and text (unticked: the panel's soft fill, border and text).</summary>
        public void ButtonColours(out Color fill, out Color border, out Color text)
        {
            fill = buttons.fill.Or(Site(SiteColourRole.SoftFill));
            border = buttons.border.Or(Site(SiteColourRole.PanelBorder));
            text = buttons.text.Or(Site(SiteColourRole.Text));
        }

        /// <summary>The main button's inside, border and text (unticked: green, the panel's border, white).</summary>
        public void MainButtonColours(out Color fill, out Color border, out Color text)
        {
            fill = mainButton.fill.Or(SitePalette.Go);
            border = mainButton.border.Or(Site(SiteColourRole.PanelBorder));
            text = mainButton.text.Or(Color.white);
        }
    }
}
