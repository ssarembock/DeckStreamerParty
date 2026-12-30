using System;
using System.Collections.Generic;
using UnityEngine;

namespace DeckParty
{
    /// <summary>A colour that is only used when ticked (otherwise the game's own colour applies).</summary>
    [Serializable]
    public struct OptionalColour
    {
        public bool use;
        public Color colour;

        public OptionalColour(Color colour, bool use = false)
        {
            this.use = use;
            this.colour = colour;
        }

        /// <summary>This colour when ticked, otherwise <paramref name="fallback"/>.</summary>
        public Color Or(Color fallback) => use ? colour : fallback;
    }

    /// <summary>The buttons in the shop's toolbar (the row above the viewer cards). Stored by value: only append.</summary>
    public enum ShopButton
    {
        /// <summary>The streamer's active (the Use button beside the portrait).</summary>
        Power = 0,
        RaiseSubCap = 1,
        RemoveViewer = 2,
        /// <summary>Older scenes only: the shop no longer has its own Audience button (the menu bar has one).</summary>
        Audience = 3,
        GoLive = 4,
        /// <summary>Endless only: buy one more stream with Trophies.</summary>
        AddStream = 5,
        /// <summary>Endless only: add a viewer to the shop with Trophies.</summary>
        AddShopViewer = 6,
    }

    /// <summary>What a shop button says beside its icon.</summary>
    public enum ShopButtonText
    {
        /// <summary>The game's own: +1 (Sub Cap), -1 (Remove a Viewer); nothing on Use (the streamer and its icon) and Go Live.</summary>
        BuiltIn = 0,
        /// <summary>A short word in the player's language ("Use", "Sub Cap +1", "Remove", "Audience", "Go Live").</summary>
        Words = 1,
        /// <summary>Your own text (the same in every language).</summary>
        Custom = 2,
        /// <summary>Only the icon, centred.</summary>
        None = 3,
    }

    /// <summary>How a shop card you can't buy looks (UI Skin > Shop; saved in the skin: only append).</summary>
    public enum CantBuyLook
    {
        /// <summary>Tint every picture and text of the card (2026-11-27, the default).</summary>
        GreyOut = 0,
        /// <summary>Lay the card's veil part over it (the look before 2026-11-27).</summary>
        Veil = 1,
    }

    /// <summary>One shop button's look (UI Skin > Shop). Empty or zero values keep the built-in look.</summary>
    [Serializable]
    public sealed class ShopButtonLook
    {
        [HideInInspector] public string name;
        public ShopButton button;

        [Header("Icon")]
        [Tooltip("Empty: the button's icon entry further down the UI Skin.")]
        public Sprite icon;
        public OptionalColour iconColour = new OptionalColour(Color.black);
        [Tooltip("Icon width and height in pixels. 0: the built-in size.")]
        public float iconSize;
        [Tooltip("Moves the icon up (+) or down (-), in pixels of the game's 1920x1080 layout (2026-12-09). The text and the " +
                 "streamer picture beside it move with it, so they stay in line. 0: the built-in place (the middle).")]
        public float iconOffset;

        [Header("Shape")]
        [Tooltip("The button's background (a 9-slice sprite stretches without bending its corners). Empty: the built-in rounded " +
                 "rectangle. Your art shows in its own colours (2026-12-10): no site colour, border, hover, press or Ready tint, " +
                 "unless you tick a colour below yourself.")]
        public Sprite shape;
        [Tooltip("Makes the 9-slice corners thinner (higher) or thicker (lower).")]
        public float shapeScale = 1f;
        [Tooltip("Ticked: multiplies the background by this colour. Unticked: the built-in colour, or your art's own colours.")]
        public OptionalColour fill = new OptionalColour(Color.white);
        [Tooltip("The border's colour. With your own art the border only shows when Border width is above 0.")]
        public OptionalColour border = new OptionalColour(Color.black);
        [Tooltip("Border thickness in pixels. -1: the built-in border (none with your own art); 0: no border.")]
        public float borderWidth = -1f;
        [Tooltip("Width and height in pixels. 0: the built-in size.")]
        public Vector2 size;
        [Tooltip("Your art while the button can't be used (not enough Influence, not your turn...): how solid it stays. Its colours " +
                 "never change, it only gets see-through. 0: built-in (0.5); 1: stays fully solid.")]
        [Range(0f, 1f)] public float unavailableOpacity;

        /// <summary>The built-in <see cref="unavailableOpacity"/> (half see-through).</summary>
        public const float BuiltInUnavailableOpacity = 0.5f;

        /// <summary>How solid your background art stays while the button can't be used.</summary>
        public float UnavailableOpacity => unavailableOpacity > 0f ? unavailableOpacity : BuiltInUnavailableOpacity;

        /// <summary>Whether the button has background art of your own (shown in its own colours, 2026-12-10).</summary>
        public bool HasArt => shape != null;

        // The pressed state (2026-12-09): while the button is held down (or flashed by a key or pad press) its background swaps
        // to this. The icon and text keep their art; only their height can change (pressedIconOffset).
        [Header("Pressed state (while held down)")]
        [Tooltip("The button's background while it's held down (9-slice like Background art), in its own colours. Empty: the " +
                 "background stays (the built-in one darkens a little, as before), unless Pressed inside colour is ticked. Go Live " +
                 "shows it only online in Free For All, 2v2 and co-op (in single player, Versus the AI and Take Turns pressing it " +
                 "just goes live or ends your turn); its Ready look has its own art below.")]
        public Sprite pressedShape;
        [Tooltip("The inside colour while held down. Unticked: the usual inside colour (white shows your pressed art in its own colours).")]
        public OptionalColour pressedShapeFill = new OptionalColour(Color.white);
        [Tooltip("Where the icon sits while held down: up (+) or down (-) from the middle, in pixels of the game's 1920x1080 layout, " +
                 "measured like Icon offset (not added to it). Used whenever the button has a pressed background or colour; without " +
                 "one, 0 keeps the icon where it is and any other value still moves it while held.")]
        public float pressedIconOffset;

        /// <summary>Whether this button has a pressed state of its own (art or a colour).</summary>
        public bool HasPressedState => pressedShape != null || pressedShapeFill.use;

        // The hover state (2026-12-29): while the pointer (or the controller's selector) is over the button and it can be used,
        // its background swaps to this. Held down, the pressed state wins when there is one.
        [Header("Hover state (pointer over the button)")]
        [Tooltip("The button's background while the pointer or the controller's selector is over it and it can be used (9-slice " +
                 "like Background art), in its own colours. Empty: the background stays, unless Hover inside colour is ticked.")]
        public Sprite hoverShape;
        [Tooltip("The inside colour while hovered. Unticked: the usual inside colour (white shows your hover art in its own colours).")]
        public OptionalColour hoverShapeFill = new OptionalColour(Color.white);
        [Tooltip("Where the icon sits while hovered: up (+) or down (-) from the middle, in pixels of the game's 1920x1080 layout, " +
                 "measured like Icon offset (not added to it). 0: the icon stays where it is at rest.")]
        public float hoverIconOffset;

        /// <summary>Whether this button has a hover state of its own (art or a colour).</summary>
        public bool HasHoverState => hoverShape != null || hoverShapeFill.use;

        /// <summary>
        /// The icon's offset (pixels of the 1920x1080 layout, + = up) while the button is at rest or held down (2026-12-09).
        /// Held down it uses <see cref="pressedIconOffset"/> when the button has a pressed look, or when that offset is set.
        /// </summary>
        public float IconOffset(bool held) => IconOffset(held, false);

        /// <summary>
        /// The icon's offset at rest, held down or hovered (2026-12-29): held down as <see cref="IconOffset(bool)"/>; hovered
        /// (and not using the pressed offset) <see cref="hoverIconOffset"/> when it's set, else the resting offset.
        /// </summary>
        public float IconOffset(bool held, bool hovered)
        {
            if (held && (HasPressedState || pressedIconOffset != 0f)) return pressedIconOffset;
            if (hovered && hoverIconOffset != 0f) return hoverIconOffset;
            return iconOffset;
        }

        [Header("Text")]
        public ShopButtonText text = ShopButtonText.BuiltIn;
        [Tooltip("Used when Text is Custom. Not translated: it shows the same in every language.")]
        public string customText;
        public OptionalColour textColour = new OptionalColour(Color.black);
        [Tooltip("Font size. 0: the built-in size.")]
        public float textSize;

        // The pressed (Ready) state (2026-11-26). Only the Go Live button has one: in online Free For All, 2v2 and co-op, once
        // you press Ready for the next stream the button switches to this look. Since 2026-12-30 pressing it again takes Ready
        // back (it was locked before), so the look has its own hover and pressed backgrounds. Single player, Versus the AI and
        // Take Turns never show it.
        [Header("Ready look: Go Live only (online Free For All, 2v2, co-op)")]
        [Tooltip("The button's background while you're ready, in its own colours (a Cancel button: pressing it takes Ready back). " +
                 "Empty: the Pressed state art (how skins before 30 December showed Ready).")]
        public Sprite readyShape;
        [Tooltip("The background while you're ready and the pointer (or the controller's selector) is over the button. Empty: " +
                 "the Ready background stays.")]
        public Sprite readyHoverShape;
        [Tooltip("The background while you're ready and the button is held down. Empty: the Ready hover art, else the Ready " +
                 "background.")]
        public Sprite readyPressedShape;

        /// <summary>The background while you're ready: <see cref="readyShape"/>, or (older skins) the pressed state art.</summary>
        public Sprite ReadyShape => readyShape != null ? readyShape : pressedShape;

        [Tooltip("The icon while you're ready. Empty: the UI Skin's 'Go Live button: Ready (pressed) icon' entry " +
                 "(IconGoLiveReady), and with that empty too, the built-in tick.")]
        public Sprite pressedIcon;
        [Tooltip("The icon's colour while you're ready. Unticked: white (or your art's own colours).")]
        public OptionalColour pressedIconColour = new OptionalColour(Color.white);
        [Tooltip("The button's fill while you're ready. Unticked: the site's green (SitePalette.Go) on the built-in shape; your " +
                 "own art keeps its colours (the Ready background if you set one, else the Background art).")]
        public OptionalColour pressedFill = new OptionalColour(new Color(0.118f, 0.62f, 0.31f));
        [Tooltip("How see-through the button is while you're ready (1 = fully solid, the default).")]
        [Range(0.2f, 1f)] public float pressedOpacity = 1f;
    }

    /// <summary>
    /// UI Skin > Shop: the toolbar buttons (icon, text, shape), their prices above them, and the viewer cards (your own card
    /// prefab, sizes, piles and colours). Everything left empty, zero or unticked keeps the built-in look.
    /// </summary>
    [Serializable]
    public sealed class ShopLook
    {
        public List<ShopButtonLook> buttons = new List<ShopButtonLook>();
        /// <summary>Which one-time changes to the defaults this skin has had (see <see cref="EnsureAll"/>).</summary>
        [SerializeField, HideInInspector] int revision;

        /// <summary>
        /// 1: the Use button no longer says "Use" by default (2026-11-15). 2: the owned-card tilt settings get their defaults
        /// (2026-11-27). 3: the buttons' pressed-state colour starts at white (2026-12-09). 4: every toolbar button is the same
        /// size (2026-12-29). 5: the buttons' hover-state colour starts at white (2026-12-29). 6: Go Live's Ready look gets its
        /// own background (2026-12-30): the Pressed state art, which showed Ready before, moves there.
        /// </summary>
        public const int Revision = 6;

        public int SavedRevision => revision;

        // One size for the whole toolbar (2026-12-29). Before, each button took its own: Go Live was built taller (104 px) than
        // the rest (96), so with art that isn't 9-sliced it also came out wider, and art a couple of pixels wider gave a wider button.
        [Header("Toolbar buttons: size")]
        [Tooltip("Every toolbar button (the streamer active, Sub Cap +1, Remove a Viewer, Go Live and the two Endless buttons) is " +
                 "exactly the same width and height: Button size below. Unticked: each button uses its own Size (or its built-in size).")]
        public bool sameButtonSize = true;
        [Tooltip("The size of every toolbar button while Same size for every button is ticked, in pixels of the 1920x1080 layout. " +
                 "Height 0: built-in (96). Width 0: your background art's shape at that height (the widest art, so none gets " +
                 "squeezed), or built-in (210) without art.")]
        public Vector2 buttonSize;

        /// <summary>The toolbar buttons' height when <see cref="buttonSize"/> leaves it at 0 (the built Sub Cap +1 button's).</summary>
        public const float BuiltInButtonHeight = 96f;
        /// <summary>The toolbar buttons' width when <see cref="buttonSize"/> leaves it at 0 and no button has art of its own.</summary>
        public const float BuiltInButtonWidth = 210f;

        /// <summary>
        /// The one size every toolbar button takes while <see cref="sameButtonSize"/> is on: <see cref="buttonSize"/>, with a 0
        /// height = 96 and a 0 width = the widest proportions among the buttons' background art that isn't 9-sliced (that art
        /// keeps its shape; slightly narrower art stretches by a pixel or two), else 210.
        /// </summary>
        public Vector2 SharedButtonSize()
        {
            float height = buttonSize.y > 0f ? buttonSize.y : BuiltInButtonHeight;
            float width = buttonSize.x;
            if (width <= 0f)
            {
                float aspect = 0f;
                if (buttons != null)
                    foreach (var look in buttons)
                    {
                        // The Audience button left the toolbar on 2026-11-15; its old art doesn't count.
                        if (look == null || look.button == ShopButton.Audience) continue;
                        var art = look.shape;
                        if (art == null || art.border != Vector4.zero || art.rect.height <= 0f) continue;
                        aspect = Mathf.Max(aspect, art.rect.width / art.rect.height);
                    }
                width = aspect > 0f ? Mathf.Round(height * aspect) : BuiltInButtonWidth;
            }
            return new Vector2(width, height);
        }

        [Header("Prices above the buttons")]
        [Tooltip("Font size of the price above Use, Sub Cap +1 and Remove a Viewer. 0: the built-in size.")]
        public float costSize;
        [Tooltip("Space between a price and the top of its button, in pixels. -1: the built-in gap.")]
        public float costGap = -1f;
        public OptionalColour costColour = new OptionalColour(Color.black);
        [Tooltip("The price's colour when you don't have enough Influence. Unticked: red.")]
        public OptionalColour costTooExpensive = new OptionalColour(new Color(0.86f, 0.2f, 0.24f));

        [Header("Viewer cards")]
        [Tooltip("Your own card design (a prefab). Empty: the built-in card. See ShopCardPrefab_Guidelines.md.")]
        public GameObject cardPrefab;
        [Tooltip("Cards never get narrower than this (more columns fit on wider screens). 0: built-in (160).")]
        public float minCardWidth;
        [Tooltip("Cards never get wider than this. 0: built-in (196).")]
        public float maxCardWidth;
        [Tooltip("Card height divided by its width. 0: built-in (1.4), or your prefab's own proportions.")]
        public float cardAspect;
        [Tooltip("Space between cards, across and down. 0: built-in (38 x 36).")]
        public Vector2 cardSpacing;
        [Tooltip("Extra space added between one row of cards and the next, on top of the space down. -1: built-in (32); 0: none.")]
        public float rowGap = -1f;

        [Tooltip("Space above the first row of cards (between the top of the card area and the first row), in pixels. " +
                 "-1: built-in (30 plus the extra space between rows).")]
        public float firstRowSpace = -1f;

        /// <summary>The extra space between rows when <see cref="rowGap"/> is -1.</summary>
        public const float BuiltInRowGap = 32f;

        /// <summary>The extra space between rows of cards, in pixels (the skin's value, or the built-in one).</summary>
        public float RowGap => rowGap >= 0f ? rowGap : BuiltInRowGap;
        [Tooltip("How much a card grows under the pointer (1 = not at all). 0: built-in (1.04).")]
        public float hoverScale;

        [Header("Built-in card")]
        [Tooltip("The card's outline and inside (a 9-slice sprite gives it rounded corners). Empty: square corners.")]
        public Sprite cardShape;
        [Tooltip("Card border thickness in pixels. -1: built-in (3); 0: no border.")]
        public float cardBorderWidth = -1f;
        [Tooltip("Hide the card backs stacked above each card.")]
        public bool hidePiles;
        [Tooltip("How far each card back peeks out above the one in front, in pixels. 0: built-in (7).")]
        public float pileStep;

        [Header("Card colours (any card)")]
        public OptionalColour trophyBorder = new OptionalColour(new Color(0.85f, 0.65f, 0.13f));
        public OptionalColour price = new OptionalColour(Color.black);
        public OptionalColour priceTooExpensive = new OptionalColour(new Color(0.86f, 0.2f, 0.24f));
        public OptionalColour copiesLeft = new OptionalColour(new Color(0.4f, 0.4f, 0.45f));
        public OptionalColour lastCopy = new OptionalColour(new Color(0.9f, 0.55f, 0.1f));
        public OptionalColour soldOut = new OptionalColour(new Color(0.86f, 0.2f, 0.24f));
        [Header("When a card can't be bought (2026-11-27)")]
        [Tooltip("Grey Out: every picture and text of the card is tinted, following its own shape (icons that stick out past " +
                 "the border grey out too, nothing outside the card does). Veil: the card's Can't Buy Veil part is laid over it " +
                 "(the old look; a rectangle unless you give the veil the card's shape).")]
        public CantBuyLook cantBuyLook = CantBuyLook.GreyOut;
        [Tooltip("Grey Out: the colour every part of the card is multiplied by (lower alpha darkens it; parts never turn see-through). Unticked: a soft grey.")]
        public OptionalColour cantBuyTint = new OptionalColour(new Color(0.58f, 0.58f, 0.62f, 0.9f));
        [Tooltip("Veil: the veil over a card you can't buy right now.")]
        public OptionalColour cantBuyVeil = new OptionalColour(new Color(1f, 1f, 1f, 0.62f));

        [Header("Owned cards: the Audience and the viewer pickers (2026-11-27)")]
        [Tooltip("How far an owned card tilts toward the pointer when you hover it (degrees; 0 = no tilt).")]
        [Range(0f, 25f)] public float ownedCardTilt = 12f;
        [Tooltip("How strong the 3D perspective of the tilt is (higher = flatter). In card heights from the viewer.")]
        [Range(1f, 6f)] public float ownedCardPerspective = 2.4f;
        [Tooltip("How much an owned card grows while hovered (1 = not at all).")]
        [Range(1f, 1.2f)] public float ownedCardLift = 1.05f;

        /// <summary>The look of one button (always present after <see cref="EnsureAll"/>).</summary>
        public ShopButtonLook Get(ShopButton button)
        {
            if (buttons == null) return null;
            foreach (var look in buttons)
                if (look != null && look.button == button) return look;
            return null;
        }

        /// <summary>
        /// Adds a look for any button that has none, and makes the one-time default changes this skin hasn't had yet:
        /// revision 1 takes the "Use" word off the Use button (it shows the streamer and the icon instead).
        /// </summary>
        public void EnsureAll()
        {
            if (buttons == null) buttons = new List<ShopButtonLook>();
            foreach (ShopButton button in Enum.GetValues(typeof(ShopButton)))
            {
                var look = Get(button);
                if (look == null) buttons.Add(look = new ShopButtonLook { button = button });
                look.name = button.ToString();
            }
            buttons.Sort((a, b) => a.button.CompareTo(b.button));

            if (revision < 1)
            {
                // The old default was Words ("Use"); your own Custom text or None stays as you set it.
                var power = Get(ShopButton.Power);
                if (power != null && power.text == ShopButtonText.Words) power.text = ShopButtonText.BuiltIn;
            }
            if (revision < 2)
            {
                // Skins saved before the owned cards: their tilt settings start at the defaults, not at zero.
                if (ownedCardTilt <= 0f) ownedCardTilt = 12f;
                if (ownedCardPerspective < 1f) ownedCardPerspective = 2.4f;
                if (ownedCardLift < 1f) ownedCardLift = 1.05f;
            }
            if (revision < 3)
            {
                // Skins saved before the pressed state (2026-12-09) load its colour as see-through black: start it at white,
                // so ticking it shows something.
                foreach (var look in buttons)
                    if (look != null && !look.pressedShapeFill.use && look.pressedShapeFill.colour.a <= 0f)
                        look.pressedShapeFill = new OptionalColour(Color.white);
            }
            if (revision < 4)
            {
                // Skins saved before the shared button size (2026-12-29) load the switch as off: every button the same size.
                sameButtonSize = true;
            }
            if (revision < 5)
            {
                // Skins saved before the hover state (2026-12-29) load its colour as see-through black: start it at white.
                foreach (var look in buttons)
                    if (look != null && !look.hoverShapeFill.use && look.hoverShapeFill.colour.a <= 0f)
                        look.hoverShapeFill = new OptionalColour(Color.white);
            }
            if (revision < 6)
            {
                // Go Live's Pressed state art was also its Ready look (2026-12-10), so it showed while you pressed Go Live in
                // single player too. It becomes the Ready background (2026-12-30); Pressed state is then only the press.
                var goLive = Get(ShopButton.GoLive);
                if (goLive != null && goLive.readyShape == null && goLive.pressedShape != null)
                {
                    goLive.readyShape = goLive.pressedShape;
                    goLive.pressedShape = null;
                }
            }
            revision = Revision;
        }

        /// <summary>The translated word a button shows when its Text is Words.</summary>
        public static string WordsKey(ShopButton button)
        {
            switch (button)
            {
                case ShopButton.Power: return "shopbtn.power";
                case ShopButton.RaiseSubCap: return "shopbtn.raise_cap";
                case ShopButton.RemoveViewer: return "shopbtn.remove";
                case ShopButton.Audience: return "shopbtn.audience";
                case ShopButton.AddStream: return "shopbtn.add_stream";
                case ShopButton.AddShopViewer: return "shopbtn.add_viewer";
                default: return "shopbtn.go_live";
            }
        }

        /// <summary>The shop settings of the current UI Skin (null when there's no skin).</summary>
        public static ShopLook Current
        {
            get
            {
                var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
                return skin != null ? skin.shop : null;
            }
        }

        /// <summary>The colour of a price above a shop button.</summary>
        public static Color CostColour(bool affordable, Color siteText)
        {
            var look = Current;
            if (affordable) return look != null ? look.costColour.Or(siteText) : siteText;
            return look != null ? look.costTooExpensive.Or(SitePalette.Danger) : SitePalette.Danger;
        }
    }
}
