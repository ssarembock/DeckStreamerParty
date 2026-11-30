using System;
using UnityEngine;

namespace DeckParty
{
    /// <summary>
    /// UI Skin > Hidden auction pop-up (2026-11-29): the colours and art of the auction card (special event). Every colour
    /// left unticked comes from one Site Colours panel (<see cref="coloursFrom"/>, Pop-ups by default), so the card follows
    /// the stream and shop colours with nothing set here. Applied live while playing (UI Skin changes repaint the open card).
    /// </summary>
    [Serializable]
    public sealed class AuctionLook
    {
        // ------------------------------------------------------------------ where the defaults come from

        [Tooltip("The Site Colours panel the unticked colours below come from (its inside, border and text colours). Pop-ups " +
                 "by default, like the other pop-ups on the stream.")]
        public SiteArea coloursFrom = SiteArea.PopUps;

        // ------------------------------------------------------------------ the card

        [Tooltip("The dimmed screen behind the card (it also blocks clicks on the stream and shop).")]
        public Color backdrop = new Color(0f, 0f, 0f, 0.55f);
        [Tooltip("Tick for the card's own inside colour (unticked: the panel's inside colour).")]
        public OptionalColour cardFill = new OptionalColour(SitePalette.Surface);
        [Tooltip("Optional picture for the card's inside (9-sliced: set its borders in the Sprite Editor). Empty = the rounded shape.")]
        public Sprite cardArt;
        [Tooltip("Draw the line round the card.")]
        public bool cardBorder = true;
        [Tooltip("Tick for the card border's own colour (unticked: the panel's border colour).")]
        public OptionalColour cardBorderColour = new OptionalColour(SitePalette.Outline);

        // ------------------------------------------------------------------ texts

        [Tooltip("Tick for the title's own colour (\"Hidden auction!\", \"Auction over\"). Unticked: the panel's text colour.")]
        public OptionalColour titleColour = new OptionalColour(SitePalette.Text);
        [Tooltip("Tick for the main texts' own colour (the prize's name and description, the bid amount, the result). " +
                 "Unticked: the panel's text colour.")]
        public OptionalColour textColour = new OptionalColour(SitePalette.Text);
        [Tooltip("Tick for the small texts' own colour (the rule under the title, your Cash, who's still bidding). " +
                 "Unticked: the panel's secondary text colour.")]
        public OptionalColour secondaryTextColour = new OptionalColour(SitePalette.TextDim);
        [Tooltip("The time left, top right.")]
        public Color timerColour = SitePalette.Danger;

        // ------------------------------------------------------------------ boxes

        [Tooltip("Tick for the colour of the box behind the prize's picture (unticked: the panel's soft fill).")]
        public OptionalColour pictureBox = new OptionalColour(SitePalette.SurfaceAlt);
        [Tooltip("Tick for the colour of the box behind the bid amount (unticked: the panel's soft fill).")]
        public OptionalColour amountBox = new OptionalColour(SitePalette.SurfaceAlt);

        // ------------------------------------------------------------------ buttons

        [Tooltip("The -5 / -1 / +1 / +5 / Max and Pass buttons. Tick for their own colour (unticked: the panel's soft fill).")]
        public PopUpButtonLook buttons = new PopUpButtonLook(SitePalette.SurfaceAlt, SitePalette.Text);
        [Tooltip("Place Bid, and the button under the result (Close) or the couch hand-over (Ready). Green with white text " +
                 "unless ticked.")]
        public PopUpButtonLook mainButton = new PopUpButtonLook(SitePalette.Go, Color.white);

        /// <summary>The UI Skin's look, or null without a Game Database.</summary>
        public static AuctionLook Current
        {
            get
            {
                var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
                return skin != null ? skin.auction : null;
            }
        }

        /// <summary>The look to use: the UI Skin's, or the built-in one.</summary>
        public static AuctionLook OrDefault => Current ?? s_Default;

        static readonly AuctionLook s_Default = new AuctionLook();

        /// <summary>A Site Colours colour of the panel the defaults come from.</summary>
        public Color Site(SiteColourRole role) => SiteColours.Get(role, coloursFrom);

        public Color CardFill => cardFill.Or(Site(SiteColourRole.PanelFill));
        public Color CardBorder => cardBorderColour.Or(Site(SiteColourRole.PanelBorder));
        public Color Title => titleColour.Or(Site(SiteColourRole.Text));
        public Color Text => textColour.Or(Site(SiteColourRole.Text));
        public Color SecondaryText => secondaryTextColour.Or(Site(SiteColourRole.SecondaryText));
        public Color PictureBox => pictureBox.Or(Site(SiteColourRole.SoftFill));
        public Color AmountBox => amountBox.Or(Site(SiteColourRole.SoftFill));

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

    /// <summary>
    /// One kind of button on a pop-up the UI Skin colours: the hidden auction card (<see cref="AuctionLook"/>) and the Custom
    /// Set pop-up (<see cref="CustomSetLook"/>). Unticked colours come from the look that holds it.
    /// </summary>
    [Serializable]
    public sealed class PopUpButtonLook
    {
        [Tooltip("Tick for the button's own inside colour.")]
        public OptionalColour fill = new OptionalColour(Color.white);
        [Tooltip("Tick for the button's own border colour.")]
        public OptionalColour border = new OptionalColour(SitePalette.Outline);
        [Tooltip("Draw the line round the button.")]
        public bool showBorder = true;
        [Tooltip("Tick for the caption's own colour.")]
        public OptionalColour text = new OptionalColour(SitePalette.Text);
        [Tooltip("Optional picture for the button (9-sliced: set its borders in the Sprite Editor). Empty = the rounded shape. " +
                 "It's tinted by the inside colour: leave that white (ticked) to show the picture's own colours.")]
        public Sprite art;
        [Tooltip("Tick for the colour while the pointer is over the button (unticked: a little darker, or lighter on a dark button).")]
        public OptionalColour hover = new OptionalColour(new Color(0.9f, 0.9f, 0.93f));
        [Tooltip("Tick for the colour while the button is pressed (unticked: darker, or lighter on a dark button).")]
        public OptionalColour pressed = new OptionalColour(new Color(0.76f, 0.76f, 0.83f));
        [Tooltip("How see-through the button is while it can't be used.")]
        [Range(0f, 1f)] public float disabledOpacity = 0.45f;

        public PopUpButtonLook() { }

        public PopUpButtonLook(Color fill, Color text)
        {
            this.fill = new OptionalColour(fill);
            this.text = new OptionalColour(text);
            States(fill, out var hovered, out var down, out _);
            hover = new OptionalColour(hovered);
            pressed = new OptionalColour(down);
        }

        /// <summary>The colours for the button's states, from its inside colour.</summary>
        public void States(Color fill, out Color hovered, out Color down, out Color disabled)
        {
            bool light = SiteColours.IsLight(fill);
            hovered = hover.Or(light ? Shade(fill, 0.9f) : Lighten(fill, 0.12f));
            down = pressed.Or(light ? Shade(fill, 0.76f) : Lighten(fill, 0.24f));
            var grey = Color.Lerp(fill, light ? new Color(0.8f, 0.8f, 0.84f) : new Color(0.3f, 0.3f, 0.34f), 0.35f);
            disabled = new Color(grey.r, grey.g, grey.b, fill.a * disabledOpacity);
        }

        static Color Shade(Color c, float by) => new Color(c.r * by, c.g * by, c.b * (by + (1f - by) * 0.3f), c.a);

        static Color Lighten(Color c, float by)
        {
            var mixed = Color.Lerp(c, Color.white, by);
            mixed.a = c.a;
            return mixed;
        }
    }
}
