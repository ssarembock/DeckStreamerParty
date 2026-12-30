using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// The background of the stream's two main buttons, Add Viewer and End the Stream (2026-12-09). Its picture comes from a
    /// UI Skin entry ("Add Viewer button" / "End the Stream button"), and while the button is held down from the matching
    /// "pressed" entry. Only the background changes: the icon on top keeps its own entry and never swaps.
    /// <list type="bullet">
    /// <item>No art: the built-in rounded rectangle in the button's fixed colour (green / red).</item>
    /// <item>Your art: shown in its own colours, unless the entry's Override Colour is ticked. No hover, press or WIN tint
    /// either (2026-12-10); while the button can't be used it only fades (the entry's Unavailable opacity).</item>
    /// <item>A pressed entry with art (or only Override Colour ticked) replaces the button's own press darkening; an empty
    /// pressed entry keeps the old look (the background darkens a little while held).</item>
    /// </list>
    /// The icon's height follows the showing entry's Icon offset (2026-12-09; <see cref="SkinEntry.iconOffset"/>): pixels of
    /// the game's 1920x1080 layout from the button's centre, so it scales with the screen exactly like the button does.
    /// Scenes built before get it from <see cref="PartyControlsView"/> at runtime.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Image))]
    public sealed class MainButtonSkin : MonoBehaviour
    {
        [SerializeField] internal SkinSlot normalSlot = SkinSlot.AddViewerButton;
        [SerializeField] internal SkinSlot pressedSlot = SkinSlot.AddViewerPressed;
        [Tooltip("While the button can't be used, show the UI Skin's \"Inactive button: Add Viewer (stream)\" art (when it has " +
                 "some) instead of fading (2026-12-30: Add Viewer, for a full chat). Set at runtime.")]
        [SerializeField] internal bool useInactiveArt;
        [Header("Built-in look (set when the button is built)")]
        [SerializeField] internal Sprite defaultSprite;
        [SerializeField] internal Color defaultColour = Color.white;
        [SerializeField] internal float defaultPixelsPerUnit = 1f;
        [Tooltip("The icon on the button (moved by the UI Skin entries' Icon offset). Older scenes: found by its name, \"Icon\".")]
        [SerializeField] internal RectTransform icon;
        [Tooltip("Where the icon sits with no offset (its built place, kept so the offset never adds up).")]
        [SerializeField] internal Vector2 iconRestPosition;
        [SerializeField, HideInInspector] internal bool iconRestCaptured;

        /// <summary>The UI Skin entries that have an Icon offset (the four main button backgrounds).</summary>
        public static bool MovesIcon(SkinSlot slot) =>
            slot == SkinSlot.AddViewerButton || slot == SkinSlot.AddViewerPressed ||
            slot == SkinSlot.EndStreamButton || slot == SkinSlot.EndStreamPressed;

        /// <summary>True for the two "pressed" entries (their offset is used while the button is held down).</summary>
        public static bool IsPressedSlot(SkinSlot slot) => slot == SkinSlot.AddViewerPressed || slot == SkinSlot.EndStreamPressed;

        Image m_Image;
        Button m_Button;
        ButtonPressState m_Press;
        bool m_HasColours;
        ColorBlock m_Colours;
        bool m_Captured;

        /// <summary>The background's colour at rest (the built-in green / red, white for your own art, or the entry's colour).</summary>
        public Color RestColour { get; private set; } = Color.white;

        /// <summary>True while the button shows its pressed background.</summary>
        public bool ShowingPressed { get; private set; }

        /// <summary>
        /// Whether the button shows background art of your own (2026-12-10). Its colours are then never changed: no hover, press
        /// or WIN tint (the WIN pulse grows the icon instead, <see cref="SetIconPulse"/>), and while the button can't be used it
        /// only fades (the entry's Unavailable opacity).
        /// </summary>
        public bool HasArt { get; private set; }

        /// <summary>
        /// Grows the icon by <paramref name="amount"/> (0.1 = 10% bigger; 0 = its own size). The WIN pulse on your own art,
        /// which keeps its colours (2026-12-10).
        /// </summary>
        public void SetIconPulse(float amount)
        {
            if (icon == null) return;
            var scale = Vector3.one * (1f + Mathf.Max(0f, amount));
            if (icon.localScale != scale) icon.localScale = scale;
        }

        /// <summary>
        /// The skin on <paramref name="button"/>'s background, added if it has none (older scenes; it keeps the background's
        /// current sprite as the built-in one).
        /// </summary>
        public static MainButtonSkin Attach(Button button, SkinSlot normal, SkinSlot pressed, Color colour, bool inactiveArt = false)
        {
            if (button == null || !button.TryGetComponent<Image>(out _)) return null;
            if (!button.TryGetComponent<MainButtonSkin>(out var skin)) skin = button.gameObject.AddComponent<MainButtonSkin>();
            skin.normalSlot = normal;
            skin.pressedSlot = pressed;
            skin.defaultColour = colour;
            skin.useInactiveArt = inactiveArt;
            skin.Apply();
            return skin;
        }

        /// <summary>
        /// The UI Skin's stream Inactive button entry (2026-12-30; its own entry since 2026-12-31,
        /// <see cref="SkinSlot.InactiveStreamButton"/>, separate from the shop's) when this button uses it, can't be pressed
        /// right now and the entry has art; null otherwise (and in the editor).
        /// </summary>
        SkinEntry InactiveEntry(UISkin skin)
        {
            if (!useInactiveArt || !Application.isPlaying || m_Button == null || m_Button.IsInteractable() || skin == null) return null;
            var entry = skin.Get(SkinSlot.InactiveStreamButton);
            return entry != null && entry.sprite != null ? entry : null;
        }

        /// <summary>Whether the inactive art was showing when the button was last drawn.</summary>
        bool m_ShownInactive;

        /// <summary>The stream turns the button on and off without telling it: it redraws when that changes (2026-12-30).</summary>
        void LateUpdate()
        {
            if (!useInactiveArt || !Application.isPlaying) return;
            var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
            if ((InactiveEntry(skin) != null) != m_ShownInactive) Apply();
        }

        void OnEnable()
        {
            m_Image = GetComponent<Image>();
            m_Button = GetComponent<Button>();
            CaptureDefaults();
            FindIcon();
            UISkin.SkinChanged += Apply;
            if (Application.isPlaying)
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

        /// <summary>Added at runtime to an older scene: the background it has now is the built-in look.</summary>
        void CaptureDefaults()
        {
            if (m_Captured || defaultSprite != null || m_Image == null) return;
            m_Captured = true;
            defaultSprite = m_Image.sprite;
            defaultPixelsPerUnit = Mathf.Max(0.01f, m_Image.pixelsPerUnitMultiplier);
        }

        /// <summary>
        /// The icon and its built place. Buttons built before the offset (or given this component at runtime) find their
        /// "Icon" child and take where it sits now as the place with no offset, once (stored, so it never drifts).
        /// </summary>
        void FindIcon()
        {
            if (icon == null) icon = transform.Find("Icon") as RectTransform;
            if (icon == null || iconRestCaptured) return;
            iconRestPosition = icon.anchoredPosition;
            iconRestCaptured = true;
        }

        /// <summary>The icon at its built place, <paramref name="offset"/> pixels higher (lower when negative).</summary>
        void PlaceIcon(float offset)
        {
            if (icon == null) return;
            var position = new Vector2(iconRestPosition.x, iconRestPosition.y + offset);
            if (icon.anchoredPosition != position) icon.anchoredPosition = position;
        }

        public void Apply()
        {
            if (this == null || m_Image == null) return;
            var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
            var normal = skin != null ? skin.Get(normalSlot) : null;
            var down = skin != null ? skin.Get(pressedSlot) : null;
            bool normalArt = normal != null && normal.sprite != null;
            bool downArt = down != null && down.sprite != null;
            bool hasPressedLook = down != null && (downArt || down.overrideColor);

            var sprite = normalArt ? normal.sprite : defaultSprite;
            var type = normalArt ? normal.imageType : TypeFor(defaultSprite);
            float ppu = normalArt ? normal.pixelsPerUnitMultiplier : defaultPixelsPerUnit;
            var colour = normal != null && normal.overrideColor ? normal.color : normalArt ? Color.white : defaultColour;
            RestColour = colour;
            HasArt = normalArt;

            bool held = m_Press != null && m_Press.IsPressed;
            ShowingPressed = hasPressedLook && held;
            // The icon's height: the pressed entry's offset while held when the button has a pressed look (or that offset is
            // set on its own: the icon then dips without new art); the button entry's offset otherwise.
            bool pressedOffset = held && down != null && (hasPressedLook || down.iconOffset != 0f);
            PlaceIcon(pressedOffset ? down.iconOffset : normal != null ? normal.iconOffset : 0f);
            if (ShowingPressed)
            {
                if (downArt)
                {
                    sprite = down.sprite;
                    type = down.imageType;
                    ppu = down.pixelsPerUnitMultiplier;
                }
                colour = down.overrideColor ? down.color : downArt ? Color.white : colour;
            }

            // Can't be pressed (2026-12-30; Add Viewer with a full chat): the stream's Inactive button art, fully solid, in its own colours.
            var inactive = InactiveEntry(skin);
            m_ShownInactive = inactive != null;
            if (inactive != null)
            {
                sprite = inactive.sprite;
                type = inactive.imageType;
                ppu = inactive.pixelsPerUnitMultiplier;
                colour = inactive.overrideColor ? inactive.color : Color.white;
                ShowingPressed = false;
            }

            if (m_Image.sprite != sprite) m_Image.sprite = sprite;
            m_Image.type = type == Image.Type.Sliced && (sprite == null || sprite.border == Vector4.zero) ? Image.Type.Simple : type;
            m_Image.pixelsPerUnitMultiplier = Mathf.Max(0.01f, ppu);
            m_Image.color = colour;
            ApplyTint(hasPressedLook, normalArt ? normal.UnavailableOpacity : 1f, inactive != null);
        }

        /// <summary>
        /// With a pressed look of your own, the button's tint no longer darkens it while held (your pressed art is the press);
        /// without one, the button's own tint comes back. With your own art (2026-12-10) nothing tints it at all: hover, press
        /// and selection leave its colours alone, and while the button can't be used it only fades to
        /// <paramref name="artOpacity"/>.
        /// </summary>
        void ApplyTint(bool hasPressedLook, float artOpacity, bool inactiveArt = false)
        {
            // Only while playing: the scene keeps the button's own tint.
            if (!Application.isPlaying || m_Button == null || m_Button.transition != Selectable.Transition.ColorTint) return;
            if (!m_HasColours)
            {
                m_Colours = m_Button.colors;
                m_HasColours = true;
            }
            var colours = m_Colours;
            if (HasArt)
            {
                colours.normalColor = Color.white;
                colours.highlightedColor = Color.white;
                colours.pressedColor = Color.white;
                colours.selectedColor = Color.white;
                colours.disabledColor = new Color(1f, 1f, 1f, artOpacity);
                colours.colorMultiplier = 1f;
            }
            // The inactive art is the "can't press it" look: shown at full strength, never faded or darkened on top.
            if (inactiveArt)
            {
                colours.disabledColor = Color.white;
                colours.colorMultiplier = 1f;
            }
            if (hasPressedLook) colours.pressedColor = colours.normalColor;
            if (m_Button.colors != colours) m_Button.colors = colours;
        }

        static Image.Type TypeFor(Sprite sprite) => sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
    }
}
