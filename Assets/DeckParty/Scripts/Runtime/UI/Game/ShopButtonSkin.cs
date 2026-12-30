using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Gives one shop toolbar button its look from UI Skin > Shop: icon (art, colour, size), shape (background sprite, fill,
    /// border, size) and text (built-in numbers, translated words, your own text or none), plus the size and gap of the price
    /// above it. Applies live in the editor and while playing. The views pass the built-in caption through
    /// <see cref="SetCaption"/>; the built-in look is stored here by the scene builder, so clearing a setting brings it back.
    /// </summary>
    [ExecuteAlways]
    public sealed class ShopButtonSkin : MonoBehaviour
    {
        [SerializeField] internal ShopButton button;
        [Tooltip("The button's outline (on white buttons). Empty on filled buttons (Use, Go Live).")]
        [SerializeField] internal Image border;
        [Tooltip("The button's inside (the button's own image on filled buttons).")]
        [SerializeField] internal Image fill;
        [SerializeField] internal Image icon;
        [Tooltip("Optional: a picture shown before the icon, centred with it (the streamer on the Use button).")]
        [SerializeField] internal RectTransform lead;
        [SerializeField] internal TMP_Text label;
        [Tooltip("The price above the button (optional).")]
        [SerializeField] internal TMP_Text cost;
        [Tooltip("Go Live only: the icon shown instead while the button is pressed (you're Ready). Set by the scene builder; older " +
                 "scenes hand it over at runtime.")]
        [SerializeField] internal Image pressedIcon;

        [Header("Built-in look (set by the scene builder)")]
        [SerializeField] internal Sprite defaultShape;
        [SerializeField] internal Color defaultFill = Color.white;
        [SerializeField] internal Color defaultBorder = Color.black;
        [SerializeField] internal float defaultBorderWidth = 2.5f;
        [SerializeField] internal Vector2 defaultSize = new Vector2(200, 96);
        [SerializeField] internal float defaultIconSize = 46f;
        [Tooltip("The smallest space between the icon (or text) and the button's sides. The icon and text are centred together.")]
        [SerializeField] internal float iconInset = 20f;
        [SerializeField] internal Color defaultIconColour = Color.black;
        [SerializeField] internal Sprite defaultIcon;
        [SerializeField] internal float defaultTextSize = 28f;
        [SerializeField] internal Color defaultTextColour = Color.black;
        [SerializeField] internal ShopButtonText defaultText = ShopButtonText.BuiltIn;
        [SerializeField] internal float defaultCostSize = 26f;
        [SerializeField] internal float defaultCostGap = 6f;
        [Tooltip("What the button says in the editor before the game writes it (the built-in caption).")]
        [SerializeField] internal string previewCaption = string.Empty;

        string m_BuiltIn;
        bool m_HasBuiltIn;
        bool m_Pressed;
        bool m_HasNormalColours;
        ColorBlock m_NormalColours;
        /// <summary>Held down right now (2026-12-09): the background shows UI Skin > Shop > this button > Pressed state.</summary>
        ButtonPressState m_Press;

        public ShopButton Button => button;

        void OnEnable()
        {
            UISkin.SkinChanged += Apply;
            if (Application.isPlaying && GetComponent<Button>() != null)
            {
                m_Press = ButtonPressState.On(this);
                m_Press.Changed += Apply;
            }
            Apply();
        }

        void OnDisable()
        {
            UISkin.SkinChanged -= Apply;
            if (m_Press != null) m_Press.Changed -= Apply;
        }

        /// <summary>
        /// Go Live only (2026-12-30): whether this match has a Ready look at all (online Free For All, 2v2 and co-op, where Ready
        /// means waiting for the others). Elsewhere pressing Go Live just goes live (or ends your turn), so its pressed art,
        /// which looks like the Ready (Cancel) button, never shows. Set by the shop every time it's drawn.
        /// </summary>
        public bool UsesReadyLook
        {
            get => m_UsesReadyLook;
            set
            {
                if (m_UsesReadyLook == value) return;
                m_UsesReadyLook = value;
                Apply();
            }
        }

        bool m_UsesReadyLook = true;

        /// <summary>Whether this button's pressed art may show (always, but Go Live only in matches with a Ready look).</summary>
        bool PressArtAllowed => button != ShopButton.GoLive || m_UsesReadyLook;

        /// <summary>
        /// True while the button is held down and has a pressed state of its own (UI Skin > Shop > Pressed state). Not in the
        /// Ready look (that has its own pressed art), and not on Go Live where there's no Ready (2026-12-30).
        /// </summary>
        bool Held(ShopButtonLook look) => !m_Pressed && PressArtAllowed && look != null && look.HasPressedState && m_Press != null && m_Press.IsPressed;

        /// <summary>
        /// True while the pointer (or the controller's selector) is over the usable button and it has a hover state of its own
        /// (UI Skin > Shop > Hover state, 2026-12-29). Held down, the pressed state wins when the button has one.
        /// </summary>
        bool Hovered(ShopButtonLook look) => !m_Pressed && look != null && look.HasHoverState && m_Press != null && m_Press.IsHovered && !Held(look);

        /// <summary>The pointer is over the usable button (whatever its look), for the hover icon offset.</summary>
        bool PointerOver => !m_Pressed && m_Press != null && m_Press.IsHovered;

        /// <summary>
        /// Go Live in its Ready look with art of your own (2026-12-10): the Ready background (2026-12-30: UI Skin > Shop > Go
        /// Live > Ready look; older skins: the Pressed state art) in its own colours, instead of the background tinted green.
        /// </summary>
        bool ReadyShowsArt(ShopButtonLook look) =>
            m_Pressed && look != null && (look.readyShape != null || (look.HasArt && look.pressedShape != null));

        /// <summary>
        /// The Ready background right now (2026-12-30: Ready can be taken back, so it reacts like a button): the Ready pressed art
        /// while held, the Ready hover art while the pointer or selector is over it, else the Ready background.
        /// </summary>
        Sprite ReadySprite(ShopButtonLook look)
        {
            if (!ReadyShowsArt(look)) return null;
            bool down = m_Press != null && m_Press.IsPressed;
            bool over = m_Press != null && m_Press.IsHovered;
            if (down && look.readyPressedShape != null) return look.readyPressedShape;
            if ((down || over) && look.readyHoverShape != null) return look.readyHoverShape;
            return look.ReadyShape;
        }

        /// <summary>
        /// The UI Skin's "Inactive button: shop" entry (2026-12-30), when the button can't be used right now and that entry has
        /// art: the button's background swaps to it at full strength instead of fading. Null otherwise (and in the editor). The
        /// stream's Add Viewer has its own entry since 2026-12-31 (<see cref="SkinSlot.InactiveStreamButton"/>).
        /// </summary>
        SkinEntry InactiveArt()
        {
            if (!Application.isPlaying || m_Pressed) return null;
            var selectable = GetComponent<Button>();
            if (selectable == null || selectable.IsInteractable()) return null;
            var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
            var entry = skin != null ? skin.Get(SkinSlot.InactiveButton) : null;
            return entry != null && entry.sprite != null ? entry : null;
        }

        /// <summary>Whether the inactive background was showing when the button was last drawn.</summary>
        bool m_ShownInactive;

        /// <summary>The shop turns buttons on and off without telling them: they redraw when that changes (2026-12-30).</summary>
        void LateUpdate()
        {
            if (!Application.isPlaying) return;
            if ((InactiveArt() != null) != m_ShownInactive) Apply();
        }

        /// <summary>
        /// How far the button's contents (icon, plus the text and streamer picture beside it) sit above (+) or below (-) the
        /// middle, in pixels of the 1920x1080 layout (2026-12-09): UI Skin > Shop > Icon offset at rest, Pressed icon offset
        /// while held down, Hover icon offset (when set) while hovered (2026-12-29). The Ready (locked) look keeps the resting
        /// offset, unless it shows your pressed art (then the pressed offset, as that art is drawn for it).
        /// </summary>
        float IconOffset(ShopButtonLook look)
        {
            if (look == null) return 0f;
            bool held = (!m_Pressed && PressArtAllowed && m_Press != null && m_Press.IsPressed) || ReadyShowsArt(look);
            return look.IconOffset(held, PointerOver);
        }

        /// <summary>The game's own caption for this button (shown when UI Skin > Shop sets its Text to Built-in).</summary>
        public void SetCaption(string builtIn)
        {
            m_BuiltIn = builtIn ?? string.Empty;
            m_HasBuiltIn = true;
            ApplyText(Look());
        }

        /// <summary>Whether the button shows its pressed (Ready) look.</summary>
        public bool Pressed => m_Pressed;

        /// <summary>
        /// The Go Live button's pressed (Ready) state (2026-11-26): the icon swaps to the Ready icon and the background to the
        /// Ready look. Since 2026-12-30 the button stays usable (pressing it again takes Ready back), so the shop decides
        /// whether it can be pressed. Off restores everything. <paramref name="readyIcon"/> hands older scenes' Ready icon over
        /// (rebuilt scenes have it already).
        /// </summary>
        public void SetPressed(bool pressed, Image readyIcon = null)
        {
            if (pressedIcon == null && readyIcon != null) pressedIcon = readyIcon;
            if (m_Pressed == pressed && Application.isPlaying) return;
            m_Pressed = pressed;
            Apply();
        }

        /// <summary>
        /// The button's tints: locked in the Ready look it stays solid (the disabled tint would make it look broken rather than
        /// pressed); with a pressed state of its own the press no longer darkens it (your pressed look is the press).
        /// With background art of your own (2026-12-10) nothing tints it: hover, press and selection leave its colours alone,
        /// and while the button can't be used it only gets see-through (UI Skin > Shop > Unavailable opacity).
        /// Only while playing, so the scene keeps the button's own tints.
        /// </summary>
        void ApplyTints(ShopButtonLook look)
        {
            if (!Application.isPlaying) return;
            var button = GetComponent<Button>();
            if (button == null || button.transition != Selectable.Transition.ColorTint) return;
            if (!m_HasNormalColours)
            {
                m_NormalColours = button.colors;
                m_HasNormalColours = true;
            }
            var colours = m_NormalColours;
            if (look != null && (look.HasArt || ReadyShowsArt(look)))
            {
                colours.normalColor = Color.white;
                colours.highlightedColor = Color.white;
                colours.pressedColor = Color.white;
                colours.selectedColor = Color.white;
                colours.disabledColor = new Color(1f, 1f, 1f, look.UnavailableOpacity);
                colours.colorMultiplier = 1f;
            }
            if (m_Pressed) colours.disabledColor = Color.white;
            // The Inactive button art (2026-12-30) is the "can't use it" look: it shows at full strength, never faded on top.
            if (m_ShownInactive) colours.disabledColor = Color.white;
            if (look != null && look.HasPressedState && PressArtAllowed) colours.pressedColor = colours.normalColor;
            // Your hover look is the hover (2026-12-29): no extra tint on top of it (and none held down, where it stays).
            if (look != null && look.HasHoverState)
            {
                colours.highlightedColor = colours.normalColor;
                if (!look.HasPressedState) colours.pressedColor = colours.normalColor;
            }
            if (button.colors != colours) button.colors = colours;
        }

        /// <summary>The site's green: the built-in fill of a pressed (Ready) button.</summary>
        static Color DefaultPressedFill => SitePalette.Go;

        void ApplyPressed(ShopButtonLook look)
        {
            if (pressedIcon == null) return;
            // The Ready icon has its own UI Skin entry (IconGoLiveReady); with no art there it keeps the built-in tick.
            if (pressedIcon.TryGetComponent<SkinnedImage>(out var skinned) && skinned.Slot != SkinSlot.IconGoLiveReady && Application.isPlaying)
                skinned.Slot = SkinSlot.IconGoLiveReady;
            if (!m_Pressed) return;

            if (icon != null) icon.gameObject.SetActive(false);
            pressedIcon.gameObject.SetActive(true);
            bool ownArt = look != null && look.pressedIcon != null;
            if (skinned != null) skinned.enabled = !ownArt;
            if (ownArt) pressedIcon.sprite = look.pressedIcon;
            pressedIcon.type = Image.Type.Simple;
            pressedIcon.preserveAspect = true;
            if (pressedIcon.TryGetComponent<SiteAccent>(out var iconAccent)) iconAccent.enabled = false;
            pressedIcon.color = look != null && look.pressedIconColour.use ? look.pressedIconColour.colour
                : ownArt ? Color.white
                : skinned != null ? GameIcons.SlotTint(SkinSlot.IconGoLiveReady, Color.white) : Color.white;
            var size = icon != null ? icon.rectTransform.sizeDelta : pressedIcon.rectTransform.sizeDelta;
            pressedIcon.rectTransform.sizeDelta = size;
            if (icon != null)
            {
                var iconRect = icon.rectTransform;
                var rect = pressedIcon.rectTransform;
                rect.anchorMin = iconRect.anchorMin;
                rect.anchorMax = iconRect.anchorMax;
                rect.pivot = iconRect.pivot;
                rect.anchoredPosition = iconRect.anchoredPosition;
            }

            if (fill != null)
            {
                if (fill.TryGetComponent<SiteAccent>(out var fillAccent)) fillAccent.enabled = false;
                // Your own art keeps its colours (2026-12-10; the Ready art is shown by ApplyShape); the built-in shape turns green.
                var colour = look != null && look.pressedFill.use ? look.pressedFill.colour
                    : look != null && (look.HasArt || look.readyShape != null) ? Color.white
                    : DefaultPressedFill;
                float opacity = look != null && look.pressedOpacity > 0f ? look.pressedOpacity : 1f;
                colour.a *= opacity;
                fill.color = colour;
            }
        }

        ShopButtonLook Look()
        {
            var shop = ShopLook.Current;
            return shop != null ? shop.Get(button) : null;
        }

        public void Apply()
        {
            if (this == null) return;
            var look = Look();
            ApplySize(look);
            ApplyShape(look);
            ApplyIcon(look);
            ApplyPressed(look);
            ApplyText(look);
            ApplyCost();
            ApplyTints(look);
        }

        /// <summary>
        /// The button's size. Normally (2026-12-29) every toolbar button shares one: UI Skin > Shop > Button size
        /// (<see cref="ShopLook.SharedButtonSize"/>). With Same size for every button unticked: the button's own Size, or the
        /// built-in one; background art that isn't 9-sliced keeps its own proportions (2026-11-27): the button takes the art's
        /// shape at that height instead of stretching it (unless you set a width yourself).
        /// </summary>
        Vector2 Size(ShopButtonLook look)
        {
            var shop = ShopLook.Current;
            if (shop != null && shop.sameButtonSize && button != ShopButton.Audience) return shop.SharedButtonSize();
            var size = defaultSize;
            if (look != null && look.size.x > 0f) size.x = look.size.x;
            if (look != null && look.size.y > 0f) size.y = look.size.y;
            var shape = look != null ? look.shape : null;
            bool widthSet = look != null && look.size.x > 0f;
            if (shape != null && shape.border == Vector4.zero && !widthSet && shape.rect.height > 0f)
                size.x = Mathf.Round(size.y * shape.rect.width / shape.rect.height);
            return size;
        }

        void ApplySize(ShopButtonLook look)
        {
            var size = Size(look);
            var rect = (RectTransform)transform;
            if (rect.sizeDelta != size) rect.sizeDelta = size;
            if (TryGetComponent<LayoutElement>(out var layout))
            {
                layout.preferredWidth = size.x;
                layout.preferredHeight = size.y;
                // Never squeezed (2026-12-29): in a short row (Co-op Endless beside the Players panel) the toolbar used to narrow
                // every button, stretching their art; the flexible space and the waiting text give way instead.
                layout.minWidth = size.x;
                layout.minHeight = size.y;
            }
        }

        /// <summary>
        /// The background. Your own art (2026-12-10) shows in its own colours: white fill, no site accent (Use, Go Live), and
        /// no built-in border (that drew a second, black copy of the art under it). Only colours you tick yourself tint it.
        /// </summary>
        void ApplyShape(ShopButtonLook look)
        {
            // Held down (2026-12-09): the pressed background (and inside colour) instead; the icon and text stay as they are.
            // Go Live locked in its Ready look shows the pressed art too (2026-12-10). Hovered (2026-12-29): the hover
            // background and inside colour, the same way.
            // Can't be used right now (2026-12-30): UI Skin > "Inactive button: shop", the same art for every toolbar button, instead of fading.
            var inactive = InactiveArt();
            m_ShownInactive = inactive != null;
            bool held = inactive == null && Held(look);
            bool hovered = inactive == null && Hovered(look);
            var ready = inactive == null ? ReadySprite(look) : null;
            bool heldArt = ready == null && held && look.pressedShape != null;
            bool hoverArt = ready == null && !heldArt && hovered && look.hoverShape != null;
            bool restingArt = look != null && look.HasArt;
            bool showsArt = inactive != null || ready != null || heldArt || hoverArt || restingArt;
            var sprite = inactive != null ? inactive.sprite : ready != null ? ready : heldArt ? look.pressedShape
                : hoverArt ? look.hoverShape : restingArt ? look.shape : defaultShape;
            float scale = inactive != null ? Mathf.Max(0.01f, inactive.pixelsPerUnitMultiplier)
                : showsArt ? Mathf.Max(0.01f, look.shapeScale) : 1f;
            // The inactive art has no border of its own (the built-in border would draw a black copy of it).
            float width = inactive != null ? 0f : look != null && look.borderWidth >= 0f ? look.borderWidth : showsArt ? 0f : defaultBorderWidth;

            if (border != null)
            {
                SetSprite(border, sprite, scale);
                // The outline is also what you click, so a hidden border stays (see-through) instead of switching off.
                var colour = look != null ? look.border.Or(defaultBorder) : defaultBorder;
                border.color = width > 0f ? colour : new Color(colour.r, colour.g, colour.b, 0f);
            }
            if (fill != null)
            {
                SetSprite(fill, sprite, scale);
                if (border != null && fill != border)
                {
                    var rect = fill.rectTransform;
                    float inset = Mathf.Max(0f, width);
                    rect.offsetMin = new Vector2(inset, inset);
                    rect.offsetMax = new Vector2(-inset, -inset);
                }
                bool heldColour = held && look.pressedShapeFill.use;
                bool hoverColour = !heldColour && hovered && look.hoverShapeFill.use;
                bool inactiveColour = inactive != null;
                bool own = inactiveColour || heldColour || hoverColour || (look != null && look.fill.use);
                // Your art in its own colours: white multiplies by nothing. The inactive art takes only its entry's Override Colour.
                var ownColour = inactiveColour ? (inactive.overrideColor ? inactive.color : Color.white)
                    : heldColour ? look.pressedShapeFill.colour : hoverColour ? look.hoverShapeFill.colour
                    : own ? look.fill.colour : showsArt ? Color.white : defaultFill;
                // The accent buttons (Use, Go Live) take the site accent unless you give them your own colour or your own art.
                if (fill.TryGetComponent<SiteAccent>(out var accent))
                {
                    accent.enabled = !own && !showsArt;
                    if (own || showsArt) fill.color = ownColour;
                    else if (Application.isPlaying) accent.Apply();
                    else fill.color = defaultFill;
                }
                else fill.color = ownColour;
            }
        }

        static void SetSprite(Image image, Sprite sprite, float scale)
        {
            if (image.sprite != sprite) image.sprite = sprite;
            image.type = sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            image.pixelsPerUnitMultiplier = scale;
        }

        void ApplyIcon(ShopButtonLook look)
        {
            if (icon == null) return;
            float size = look != null && look.iconSize > 0f ? look.iconSize : defaultIconSize;
            icon.rectTransform.sizeDelta = new Vector2(size, size);

            bool ownArt = look != null && look.icon != null;
            bool ownColour = look != null && look.iconColour.use;
            var skinned = icon.GetComponent<SkinnedImage>();
            var accent = icon.GetComponent<SiteAccent>();
            if (skinned != null) skinned.enabled = !ownArt && !ownColour;
            if (accent != null) accent.enabled = !ownColour;
            // Icons keep their own proportions (2026-11-27): one picture, never stretched to the square box.
            icon.type = Image.Type.Simple;
            icon.preserveAspect = true;
            if (ownArt || ownColour)
            {
                var skin = GameDatabase.Instance.skin;
                var slotSprite = skinned != null && skin != null ? skin.GetSprite(skinned.Slot) : null;
                icon.sprite = ownArt ? look.icon : slotSprite != null ? slotSprite : defaultIcon;
                icon.color = ownColour ? look.iconColour.colour
                    : skinned != null ? GameIcons.SlotTint(skinned.Slot, skinned.PlaceholderTint) : defaultIconColour;
            }
            else if (skinned != null) skinned.Apply();
            if (accent != null && accent.enabled && Application.isPlaying) accent.Apply();
        }

        string Caption(ShopButtonLook look)
        {
            var mode = look != null ? look.text : defaultText;
            switch (mode)
            {
                case ShopButtonText.Words: return Words();
                case ShopButtonText.Custom: return look != null ? look.customText ?? string.Empty : string.Empty;
                case ShopButtonText.None: return string.Empty;
                default: return m_HasBuiltIn ? m_BuiltIn : previewCaption;
            }
        }

        string Words()
        {
            try
            {
                return Loc.Get(ShopLook.WordsKey(button));
            }
            catch
            {
                return ShopLook.WordsKey(button);
            }
        }

        void ApplyText(ShopButtonLook look)
        {
            string caption = Caption(look);
            bool hasText = !string.IsNullOrEmpty(caption) && label != null;
            if (label != null) label.gameObject.SetActive(hasText);
            if (!hasText)
            {
                Arrange(look, false);
                return;
            }
            if (label.text != caption) label.text = caption;
            float size = look != null && look.textSize > 0f ? look.textSize : defaultTextSize;
            label.fontSizeMax = size;
            label.fontSize = size;
            label.fontSizeMin = Mathf.Max(11f, Mathf.Round(size * 0.6f));
            bool ownColour = look != null && look.textColour.use;
            if (label.TryGetComponent<SiteAccent>(out var accent))
            {
                accent.enabled = !ownColour;
                if (ownColour) label.color = look.textColour.colour;
                else if (Application.isPlaying) accent.Apply();
                else label.color = defaultTextColour;
            }
            else label.color = ownColour ? look.textColour.colour : defaultTextColour;
            Arrange(look, true);
        }

        /// <summary>Space between the icon and the text.</summary>
        const float IconTextGap = 10f;

        /// <summary>
        /// Centres the button's contents together, as one group: the leading picture (if any), the icon, then the text. The
        /// text's own width decides where the rest goes. Text too long for the button shrinks to fit (never closer than
        /// <see cref="iconInset"/> to the sides). The whole group sits <see cref="IconOffset"/> pixels above the middle. In
        /// the Ready (locked) look the Ready icon takes the icon's place.
        /// </summary>
        void Arrange(ShopButtonLook look, bool hasText)
        {
            var size = Size(look);
            float y = IconOffset(look);
            bool hasLead = lead != null && lead.gameObject.activeSelf;
            var shownIcon = icon != null && icon.gameObject.activeSelf ? icon
                : m_Pressed && pressedIcon != null && pressedIcon.gameObject.activeSelf ? pressedIcon : null;
            bool hasIcon = shownIcon != null;
            float leadSize = hasLead ? lead.sizeDelta.x : 0f;
            float iconSize = hasIcon ? shownIcon.rectTransform.sizeDelta.x : 0f;
            float leadGap = hasLead && (hasIcon || hasText) ? IconTextGap : 0f;
            float gap = hasIcon && hasText ? IconTextGap : 0f;
            float margin = Mathf.Max(0f, iconInset);

            float textWidth = 0f;
            if (hasText)
            {
                float room = Mathf.Max(0f, size.x - 2f * margin - leadSize - leadGap - iconSize - gap);
                float wanted = label.GetPreferredValues(label.text, float.PositiveInfinity, size.y).x + 2f;
                textWidth = Mathf.Min(wanted, room);
            }
            float start = Mathf.Max(0f, (size.x - (leadSize + leadGap + iconSize + gap + textWidth)) * 0.5f);

            if (hasLead) Place(lead, new Vector2(0f, 0.5f), new Vector2(start, y), new Vector2(0f, 0.5f));
            start += leadSize + leadGap;
            if (hasIcon) Place(shownIcon.rectTransform, new Vector2(0f, 0.5f), new Vector2(start, y), new Vector2(0f, 0.5f));
            if (!hasText) return;
            var rect = label.rectTransform;
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 0.5f);
            float x = start + iconSize + gap;
            rect.offsetMin = new Vector2(x, 4f + y);
            rect.offsetMax = new Vector2(x + textWidth, -4f + y);
            label.horizontalAlignment = HorizontalAlignmentOptions.Center;
        }

        static void Place(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 pivot)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
        }

        void ApplyCost()
        {
            if (cost == null) return;
            var shop = ShopLook.Current;
            float size = shop != null && shop.costSize > 0f ? shop.costSize : defaultCostSize;
            float gap = shop != null && shop.costGap >= 0f ? shop.costGap : defaultCostGap;
            cost.fontSizeMax = size;
            cost.fontSize = size;
            cost.fontSizeMin = Mathf.Max(11f, Mathf.Round(size * 0.6f));
            var rect = cost.rectTransform;
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.offsetMin = new Vector2(0f, gap);
            rect.offsetMax = new Vector2(0f, gap + size * 1.3f);
        }
    }
}
