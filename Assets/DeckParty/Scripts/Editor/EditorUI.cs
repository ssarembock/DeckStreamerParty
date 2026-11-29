using DeckParty.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.EditorTools
{
    public enum ButtonStyle
    {
        Normal,
        Primary,
        Secondary,
        Danger,
        Gold,
        Ghost,
    }

    /// <summary>Helpers for building uGUI hierarchies from code (used by the prefab and scene builders).</summary>
    internal static class EditorUI
    {
        public const int UILayer = 5;

        public static TMP_FontAsset Font;
        public static Sprite Rounded;
        public static Sprite RoundedSmall;
        public static Sprite Frame;
        public static Sprite Circle;
        public static Sprite Glow;
        public static Sprite Star;
        public static Sprite Cross;
        public static Sprite Shield;
        public static Sprite Sparkle;
        public static Sprite Coin;
        public static Sprite Door;
        public static Sprite Crown;
        public static Sprite Check;
        public static Sprite AddViewer;
        public static Sprite EndStream;
        public static Sprite Audience;
        public static Sprite Menu;
        public static Sprite Action;
        public static Sprite GoLive;
        public static Sprite Close;
        public static Sprite Night;
        public static Sprite Chat;
        public static Sprite Timer;
        public static Sprite Mute;
        public static Sprite RemoveViewer;
        public static Sprite Ring;
        public static Sprite Filter;

        public static void LoadArt()
        {
            // Only touch TMP_Settings once it exists; its getters throw if the essentials aren't imported yet.
            var settings = Resources.Load<TMP_Settings>("TMP Settings");
            Font = settings != null ? TMP_Settings.defaultFontAsset : null;
            if (Font == null) Font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            // The multi-language body font (Noto Sans with a Chinese fallback) once Localization setup has made it.
            var skin = AssetDatabase.LoadAssetAtPath<UISkin>(DeckPartyPaths.Skin);
            if (skin != null && skin.bodyFont != null) Font = skin.bodyFont;

            Rounded = PlaceholderArt.Load(PlaceholderArt.RoundedName);
            RoundedSmall = PlaceholderArt.Load(PlaceholderArt.RoundedSmallName);
            Frame = PlaceholderArt.Load(PlaceholderArt.FrameName);
            Circle = PlaceholderArt.Load(PlaceholderArt.CircleName);
            Glow = PlaceholderArt.Load(PlaceholderArt.GlowName);
            Star = PlaceholderArt.Load(PlaceholderArt.StarName);
            Cross = PlaceholderArt.Load(PlaceholderArt.CrossName);
            Shield = PlaceholderArt.Load(PlaceholderArt.ShieldName);
            Sparkle = PlaceholderArt.Load(PlaceholderArt.SparkleName);
            Coin = PlaceholderArt.Load(PlaceholderArt.CoinName);
            Door = PlaceholderArt.Load(PlaceholderArt.DoorName);
            Crown = PlaceholderArt.Load(PlaceholderArt.CrownName);
            Check = PlaceholderArt.Load(PlaceholderArt.CheckName);
            AddViewer = PlaceholderArt.Load(PlaceholderArt.AddViewerName);
            EndStream = PlaceholderArt.Load(PlaceholderArt.EndStreamName);
            Audience = PlaceholderArt.Load(PlaceholderArt.AudienceName);
            Menu = PlaceholderArt.Load(PlaceholderArt.MenuName);
            Action = PlaceholderArt.Load(PlaceholderArt.ActionName);
            GoLive = PlaceholderArt.Load(PlaceholderArt.GoLiveName);
            Close = PlaceholderArt.Load(PlaceholderArt.CloseName);
            Night = PlaceholderArt.Load(PlaceholderArt.NightName);
            Chat = PlaceholderArt.Load(PlaceholderArt.ChatName);
            Timer = PlaceholderArt.Load(PlaceholderArt.TimerName);
            Mute = PlaceholderArt.Load(PlaceholderArt.MuteName);
            RemoveViewer = PlaceholderArt.Load(PlaceholderArt.RemoveViewerName);
            Ring = PlaceholderArt.Load(PlaceholderArt.RingName);
            Filter = PlaceholderArt.Load(PlaceholderArt.FilterName);
        }

        // ------------------------------------------------------------------ rects

        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = UILayer;
            var rt = (RectTransform)go.transform;
            if (parent != null) rt.SetParent(parent, false);
            return rt;
        }

        /// <summary>Stretch to the parent with insets (left, top, right, bottom).</summary>
        public static RectTransform Stretch(this RectTransform rt, float left = 0, float top = 0, float right = 0, float bottom = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        /// <summary>Fixed-size rect at an anchor point. The pivot defaults to the anchor.</summary>
        public static RectTransform Place(this RectTransform rt, Vector2 anchor, Vector2 position, Vector2 size, Vector2? pivot = null)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot ?? anchor;
            rt.anchoredPosition = position;
            rt.sizeDelta = size;
            return rt;
        }

        /// <summary>Anchor box with pixel offsets (offsetMin = left/bottom, offsetMax = right/top, usually negative).</summary>
        public static RectTransform Box(this RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return rt;
        }

        /// <summary>A band glued to the top of the parent: from <paramref name="top"/> down <paramref name="height"/> pixels.</summary>
        public static RectTransform TopBand(this RectTransform rt, float top, float height, float left = 0, float right = 0)
        {
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.offsetMin = new Vector2(left, -top - height);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        /// <summary>A band glued to the bottom of the parent.</summary>
        public static RectTransform BottomBand(this RectTransform rt, float bottom, float height, float left = 0, float right = 0)
        {
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, bottom + height);
            return rt;
        }

        // ------------------------------------------------------------------ graphics

        public static Image Image(Transform parent, string name, Color color, Sprite sprite = null, SkinSlot? slot = null, bool raycast = false)
        {
            var rt = Rect(parent, name);
            var image = rt.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = raycast;
            if (sprite != null && sprite.border != Vector4.zero) image.type = UnityEngine.UI.Image.Type.Sliced;
            if (slot.HasValue) rt.gameObject.AddComponent<SkinnedImage>().slot = slot.Value;
            else TagByColour(image, color, false);
            return image;
        }

        // ------------------------------------------------------------------ site colours (UI Skin > Site Colours)

        static int s_SiteScopes;
        static int s_PlainScopes;

        /// <summary>Closes a colour scope (use it with <c>using</c>).</summary>
        public sealed class ColourScope : System.IDisposable
        {
            readonly bool m_Site;
            bool m_Closed;

            internal ColourScope(bool site)
            {
                m_Site = site;
                if (site) s_SiteScopes++;
                else s_PlainScopes++;
            }

            public void Dispose()
            {
                if (m_Closed) return;
                m_Closed = true;
                if (m_Site) s_SiteScopes--;
                else s_PlainScopes--;
            }
        }

        /// <summary>
        /// While open (the Game scene, the chat avatar and shop tile prefabs), the website look gets a SiteColour on each
        /// graphic so UI Skin > Site Colours recolours it live: panels made with SitePanel / SharpPanel, lines and fills in the
        /// Page, Divider and SurfaceAlt colours, and text in the Text, TextDim and TextFaint colours.
        /// </summary>
        public static ColourScope SiteColourScope() => new ColourScope(true);

        /// <summary>Inside a site scope: builds without Site Colours (buttons and badges keep their own look).</summary>
        public static ColourScope PlainColourScope() => new ColourScope(false);

        static bool SiteTagging => s_SiteScopes > 0 && s_PlainScopes == 0;

        /// <summary>Gives a graphic its Site Colours role (only inside a site scope) and its colour from the UI Skin.</summary>
        public static void TagSite(Graphic graphic, SiteColourRole role, float alpha = 1f)
        {
            if (!SiteTagging || graphic == null) return;
            if (!graphic.TryGetComponent<SiteColour>(out var tag)) tag = graphic.gameObject.AddComponent<SiteColour>();
            tag.role = role;
            tag.alpha = alpha;
            tag.Refresh();
        }

        /// <summary>
        /// Marks a named panel for Site Colours (only inside a site scope). Tag it before building what goes inside, so the
        /// contents pick up the panel's colours straight away.
        /// </summary>
        public static void TagArea(Component panel, SiteArea area)
        {
            if (!SiteTagging || panel == null || area == SiteArea.None) return;
            if (!panel.TryGetComponent<SiteAreaTag>(out var tag)) tag = panel.gameObject.AddComponent<SiteAreaTag>();
            tag.area = area;
        }

        /// <summary>A bordered panel's two images: the inside and the border (or a divider-coloured border).</summary>
        static void TagPanel(Graphic outer, Graphic inner, Color fill, Color border)
        {
            if (SameColour(fill, SitePalette.Surface)) TagSite(inner, SiteColourRole.PanelFill, fill.a);
            else if (SameColour(fill, SitePalette.SurfaceAlt)) TagSite(inner, SiteColourRole.SoftFill, fill.a);
            if (SameColour(border, SitePalette.Outline)) TagSite(outer, SiteColourRole.PanelBorder, border.a);
            else if (SameColour(border, SitePalette.Divider)) TagSite(outer, SiteColourRole.Divider, border.a);
        }

        static void TagByColour(Graphic graphic, Color color, bool text)
        {
            if (!SiteTagging || graphic == null) return;
            // Icons and accent graphics take their colours from their UI Skin entry and the site accent instead.
            if (graphic.GetComponent<SkinnedImage>() != null || graphic.GetComponent<SiteAccent>() != null) return;
            if (text)
            {
                if (SameColour(color, SitePalette.Text)) TagSite(graphic, SiteColourRole.Text, color.a);
                else if (SameColour(color, SitePalette.TextDim)) TagSite(graphic, SiteColourRole.SecondaryText, color.a);
                else if (SameColour(color, SitePalette.TextFaint)) TagSite(graphic, SiteColourRole.FaintText, color.a);
                return;
            }
            // White and black also colour pictures, masks and shadows, so panel insides and borders are only tagged by the
            // panel helpers (SitePanel, SharpPanel) and by hand.
            if (SameColour(color, SitePalette.Page)) TagSite(graphic, SiteColourRole.Page, color.a);
            else if (SameColour(color, SitePalette.Divider)) TagSite(graphic, SiteColourRole.Divider, color.a);
            else if (SameColour(color, SitePalette.SurfaceAlt)) TagSite(graphic, SiteColourRole.SoftFill, color.a);
        }

        static bool SameColour(Color a, Color b) =>
            Mathf.Abs(a.r - b.r) < 0.003f && Mathf.Abs(a.g - b.g) < 0.003f && Mathf.Abs(a.b - b.b) < 0.003f;

        public static Image Panel(Transform parent, string name, Color? color = null, SkinSlot slot = SkinSlot.Panel, bool raycast = true)
        {
            return Image(parent, name, color ?? UIPalette.Panel, Rounded, slot, raycast);
        }

        public static Image Icon(Transform parent, string name, Sprite sprite, Color color, SkinSlot slot, float size)
        {
            var image = Image(parent, name, color, sprite, slot);
            image.preserveAspect = true;
            image.rectTransform.sizeDelta = new Vector2(size, size);
            // The colour tints the white placeholder shape only: art you put in the UI Skin keeps its own colours
            // (multiplying it by black would turn it into a silhouette).
            var skinned = image.GetComponent<SkinnedImage>();
            if (skinned != null)
            {
                skinned.tintPlaceholderOnly = true;
                skinned.placeholderTint = color;
                // Icons drawn in the site's text colour follow their panel's text colour (UI Skin > Site Colours).
                if (SiteTagging && SameColour(color, SitePalette.Text)) skinned.siteText = true;
            }
            return image;
        }

        /// <summary>Border scale of the menu bar's icon frames: the placeholder frame drawn about 4 px thick with ~15 px corners.</summary>
        public const float MenuFramePixelsPerUnit = 1.75f;

        /// <summary>
        /// A frame or base that takes its art and colour from a UI Skin entry: <paramref name="sprite"/> and
        /// <paramref name="color"/> are the built-in look, used while the entry has no art or doesn't override the colour (and
        /// again as soon as you clear it, without a rebuild).
        /// </summary>
        public static Image SkinShape(Transform parent, string name, Sprite sprite, Color color, SkinSlot slot, float pixelsPerUnit = 1f,
            bool raycast = false)
        {
            var image = Image(parent, name, color, sprite, slot, raycast);
            image.pixelsPerUnitMultiplier = pixelsPerUnit;
            var skinned = image.GetComponent<SkinnedImage>();
            skinned.restoreDefaults = true;
            skinned.defaultSprite = sprite;
            skinned.defaultColor = color;
            skinned.defaultPixelsPerUnit = pixelsPerUnit;
            // Adding the component applied it before its slot was set: apply again with the real entry.
            skinned.Apply();
            return image;
        }

        public static TextMeshProUGUI Text(Transform parent, string name, string text, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Center, bool bold = false, bool header = false, bool wrap = true)
        {
            var rt = Rect(parent, name);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            if (Font != null) t.font = Font;
            // Captions written as keys ("menu.quit") show their English text and follow the in-game language.
            if (EditorLoc.IsKey(text))
            {
                rt.gameObject.AddComponent<LocalizedLabel>().key = text;
                text = EditorLoc.Get(text);
            }
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
            t.raycastTarget = false;
            t.richText = true;
            t.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            t.overflowMode = TextOverflowModes.Overflow;
            // Translations run 20-35% longer than English: every caption may shrink a little to fit.
            t.enableAutoSizing = true;
            t.fontSizeMax = size;
            t.fontSizeMin = Mathf.Max(11f, Mathf.Round(size * 0.6f));
            rt.gameObject.AddComponent<SkinnedText>().header = header;
            TagByColour(t, color, true);
            return t;
        }

        public static Color ColorFor(ButtonStyle style)
        {
            switch (style)
            {
                case ButtonStyle.Primary: return UIPalette.Pink;
                case ButtonStyle.Secondary: return UIPalette.Purple;
                case ButtonStyle.Danger: return UIPalette.Red;
                case ButtonStyle.Gold: return UIPalette.Gold;
                case ButtonStyle.Ghost: return UIPalette.PanelDeep;
                default: return UIPalette.PanelAlt;
            }
        }

        static SkinSlot SlotFor(ButtonStyle style)
        {
            switch (style)
            {
                case ButtonStyle.Primary:
                case ButtonStyle.Gold: return SkinSlot.ButtonPrimary;
                case ButtonStyle.Secondary: return SkinSlot.ButtonSecondary;
                case ButtonStyle.Danger: return SkinSlot.ButtonDanger;
                default: return SkinSlot.Button;
            }
        }

        public static Button Button(Transform parent, string name, string label, ButtonStyle style, float fontSize, out TextMeshProUGUI labelText)
        {
            var image = Image(parent, name, ColorFor(style), Rounded, SlotFor(style), true);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = new Color(0.94f, 0.94f, 0.94f, 1f);
            colors.highlightedColor = Color.white;
            colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
            colors.selectedColor = new Color(0.94f, 0.94f, 0.94f, 1f);
            colors.disabledColor = new Color(0.55f, 0.55f, 0.6f, 0.55f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            NoNavigation(button);
            image.gameObject.AddComponent<ButtonFeedback>();

            var textColor = style == ButtonStyle.Gold ? UIPalette.Night : UIPalette.Text;
            labelText = Text(image.transform, "Label", label, fontSize, textColor, TextAlignmentOptions.Center, true, false, false);
            labelText.rectTransform.Stretch(12, 4, 12, 4);
            return button;
        }

        public static Button Button(Transform parent, string name, string label, ButtonStyle style, float fontSize = 28f)
        {
            return Button(parent, name, label, style, fontSize, out _);
        }

        // ------------------------------------------------------------------ website look (stream and shop)

        /// <summary>How a website-look button is coloured.</summary>
        public enum SiteButton
        {
            /// <summary>The site accent with a white icon (Go Live, actions, Approve). The same on every platform.</summary>
            Accent,
            /// <summary>Black with a white icon or text (the main choice on pop-ups).</summary>
            Dark,
            /// <summary>White with a black border and a dark icon (Audience, Menu, Deny).</summary>
            Light,
            /// <summary>Always green with a white icon (Add Viewer).</summary>
            Go,
            /// <summary>Always red with a white icon (End the Stream).</summary>
            Stop,
        }

        /// <summary>
        /// An icon button in the website look: a slightly rounded rectangle (or a circle) with one icon and no text. The icon
        /// comes from a UI Skin slot (so your own icon art replaces it); what the button does goes in the hover tooltip.
        /// </summary>
        public static Button IconButton(Transform parent, string name, Sprite icon, SkinSlot iconSlot, SiteButton style, Vector2 size, float iconSize,
            out Image iconImage, string tooltip = null, bool round = false)
        {
            // Buttons keep their own colours whatever the panels' Site Colours are.
            using var plain = PlainColourScope();
            // Light buttons are white with a strong black border (the site's look); the border is the button's own Image.
            bool bordered = style == SiteButton.Light;
            var background = Image(parent, name, bordered ? SitePalette.Outline : SiteFill(style), round ? Circle : RoundedSmall, null, true);
            if (!round) background.type = UnityEngine.UI.Image.Type.Sliced;
            background.rectTransform.sizeDelta = size;
            if (style == SiteButton.Accent) background.gameObject.AddComponent<SiteAccent>().role = SiteAccent.Role.Fill;
            Image fill = null;
            if (bordered)
            {
                fill = Image(background.transform, "Fill", SiteFill(style), round ? Circle : RoundedSmall, null, false);
                if (!round) fill.type = UnityEngine.UI.Image.Type.Sliced;
                fill.rectTransform.Stretch(2.5f, 2.5f, 2.5f, 2.5f);
            }

            var button = background.gameObject.AddComponent<Button>();
            // Hover and press tint the white fill (tinting the black border wouldn't show).
            button.targetGraphic = fill != null ? fill : background;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.92f, 0.92f, 0.95f, 1f);
            colors.pressedColor = new Color(0.78f, 0.78f, 0.82f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.8f, 0.8f, 0.84f, 0.45f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            NoNavigation(button);
            background.gameObject.AddComponent<ButtonFeedback>();

            iconImage = Icon(background.transform, "Icon", icon, SiteContent(style), iconSlot, iconSize);
            iconImage.rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(iconSize, iconSize));
            if (style == SiteButton.Accent) iconImage.gameObject.AddComponent<SiteAccent>().role = SiteAccent.Role.Content;
            Tooltip(background, tooltip);
            return button;
        }

        public static Color SiteFill(SiteButton style)
        {
            switch (style)
            {
                case SiteButton.Accent: return SitePalette.Accent;
                case SiteButton.Dark: return SitePalette.Outline;
                case SiteButton.Go: return SitePalette.Go;
                case SiteButton.Stop: return SitePalette.Stop;
                default: return SitePalette.Surface;
            }
        }

        public static Color SiteContent(SiteButton style) => style == SiteButton.Light ? SitePalette.Text : Color.white;

        /// <summary>
        /// A website card: a slightly rounded rectangle with a thin border. Returns the inner fill (put content under it); the
        /// border is its parent, named <paramref name="name"/>.
        /// </summary>
        /// <param name="area">Which named panel this is in UI Skin > Site Colours (None: it uses the shared colours).</param>
        public static Image SitePanel(Transform parent, string name, Color fill, Color border, float borderWidth = 2f, bool raycast = true,
            SiteArea area = SiteArea.None)
        {
            var outer = Image(parent, name, border, PanelSprite, null, raycast);
            TagArea(outer, area);
            var inner = Image(outer.transform, "Fill", fill, PanelSprite, null, false);
            inner.rectTransform.Stretch(borderWidth, borderWidth, borderWidth, borderWidth);
            RoundPanel(outer, inner, borderWidth);
            TagPanel(outer, inner, fill, border);
            return inner;
        }

        /// <summary>The corner radius of the site's panels, in pixels (the large rounded sprite, see PlaceholderArt).</summary>
        public const float PanelRadius = 24f;

        /// <summary>The sprite for panels: the large rounded rectangle (soft, gradual corners).</summary>
        public static Sprite PanelSprite => Rounded;

        /// <summary>
        /// Gives a bordered panel soft corners: both images use the large rounded sprite, and the inner fill's corners are
        /// tightened so the black border stays the same thickness all the way round the curve.
        /// </summary>
        public static void RoundPanel(Image outer, Image inner, float borderWidth)
        {
            if (outer != null)
            {
                outer.sprite = PanelSprite;
                outer.type = UnityEngine.UI.Image.Type.Sliced;
                outer.pixelsPerUnitMultiplier = 1f;
            }
            if (inner != null)
            {
                inner.sprite = PanelSprite;
                inner.type = UnityEngine.UI.Image.Type.Sliced;
                inner.pixelsPerUnitMultiplier = PanelRadius / Mathf.Max(1f, PanelRadius - borderWidth);
            }
        }

        /// <summary>
        /// Like <see cref="SitePanel"/> but with square corners (no sprite: a plain rectangle and a plain border), for playing
        /// cards and pictures. Returns the inner fill; the border is its parent, named <paramref name="name"/>.
        /// </summary>
        public static Image SharpPanel(Transform parent, string name, Color fill, Color border, float borderWidth = 3f, bool raycast = false)
        {
            var outer = Image(parent, name, border, null, null, raycast);
            var inner = Image(outer.transform, "Fill", fill, null, null, false);
            inner.rectTransform.Stretch(borderWidth, borderWidth, borderWidth, borderWidth);
            TagPanel(outer, inner, fill, border);
            return inner;
        }

        /// <summary>Keeps this text readable on a white pop-up (pale colours in it are darkened, see <see cref="ReadableOnLight"/>).</summary>
        public static T Readable<T>(T text) where T : TMP_Text
        {
            if (text != null && text.GetComponent<ReadableOnLight>() == null) text.gameObject.AddComponent<ReadableOnLight>();
            return text;
        }

        /// <summary>
        /// A text button for the white pop-ups: <see cref="SiteButton.Dark"/> is black with white text (the main choice),
        /// <see cref="SiteButton.Light"/> is white with a black border and black text, <see cref="SiteButton.Accent"/> takes the
        /// site accent (Go and Stop are green and red).
        /// </summary>
        public static Button SiteTextButton(Transform parent, string name, string label, SiteButton style, float fontSize, out TextMeshProUGUI labelText)
        {
            // Buttons keep their own colours whatever the panels' Site Colours are.
            using var plain = PlainColourScope();
            var background = Image(parent, name, style == SiteButton.Light ? SitePalette.Outline : SiteFill(style), RoundedSmall, null, true);
            background.type = UnityEngine.UI.Image.Type.Sliced;
            if (style == SiteButton.Accent) background.gameObject.AddComponent<SiteAccent>().role = SiteAccent.Role.Fill;
            if (style == SiteButton.Light)
            {
                var fill = Image(background.transform, "Fill", SitePalette.Surface, RoundedSmall, null, false);
                fill.type = UnityEngine.UI.Image.Type.Sliced;
                fill.rectTransform.Stretch(2.5f, 2.5f, 2.5f, 2.5f);
            }

            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.9f, 0.9f, 0.93f, 1f);
            colors.pressedColor = new Color(0.75f, 0.75f, 0.8f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.8f, 0.8f, 0.84f, 0.45f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;
            NoNavigation(button);
            background.gameObject.AddComponent<ButtonFeedback>();

            labelText = Text(background.transform, "Label", label, fontSize, style == SiteButton.Light ? SitePalette.Text : Color.white, TextAlignmentOptions.Center, true, false, false);
            labelText.rectTransform.Stretch(14, 4, 14, 4);
            if (style == SiteButton.Accent) labelText.gameObject.AddComponent<SiteAccent>().role = SiteAccent.Role.Content;
            return button;
        }

        public static Button SiteTextButton(Transform parent, string name, string label, SiteButton style, float fontSize = 28f) =>
            SiteTextButton(parent, name, label, style, fontSize, out _);

        /// <summary>A hairline divider.</summary>
        public static Image Line(Transform parent, string name, Color color, float thickness = 2f)
        {
            var line = Image(parent, name, color, null, null, false);
            line.sprite = null;
            line.rectTransform.sizeDelta = new Vector2(thickness, thickness);
            return line;
        }

        /// <summary>A dark pill holding coloured numbers (gold and green read well on it).</summary>
        public static TextMeshProUGUI Pill(Transform parent, string name, float fontSize, out Image pill)
        {
            pill = Image(parent, name, SitePalette.Pill, RoundedSmall, null, true);
            pill.type = UnityEngine.UI.Image.Type.Sliced;
            var text = Text(pill.transform, "Label", string.Empty, fontSize, Color.white, TextAlignmentOptions.Center, true, false, false);
            text.rectTransform.Stretch(10, 2, 10, 2);
            return text;
        }

        public static void NoNavigation(Selectable selectable)
        {
            var nav = selectable.navigation;
            nav.mode = Navigation.Mode.None;
            selectable.navigation = nav;
        }

        // ------------------------------------------------------------------ layout

        public static VerticalLayoutGroup VLayout(Component target, float spacing, RectOffset padding = null, TextAnchor align = TextAnchor.UpperCenter,
            bool controlWidth = true, bool controlHeight = true, bool expandWidth = true, bool expandHeight = false)
        {
            var layout = target.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.padding = padding ?? new RectOffset(0, 0, 0, 0);
            layout.childAlignment = align;
            layout.childControlWidth = controlWidth;
            layout.childControlHeight = controlHeight;
            layout.childForceExpandWidth = expandWidth;
            layout.childForceExpandHeight = expandHeight;
            return layout;
        }

        public static HorizontalLayoutGroup HLayout(Component target, float spacing, RectOffset padding = null, TextAnchor align = TextAnchor.MiddleCenter,
            bool controlWidth = true, bool controlHeight = true, bool expandWidth = false, bool expandHeight = true)
        {
            var layout = target.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = spacing;
            layout.padding = padding ?? new RectOffset(0, 0, 0, 0);
            layout.childAlignment = align;
            layout.childControlWidth = controlWidth;
            layout.childControlHeight = controlHeight;
            layout.childForceExpandWidth = expandWidth;
            layout.childForceExpandHeight = expandHeight;
            return layout;
        }

        public static LayoutElement Layout(Component target, float preferredWidth = -1, float preferredHeight = -1, float flexibleWidth = -1, float flexibleHeight = -1,
            float minWidth = -1, float minHeight = -1)
        {
            var element = target.gameObject.GetComponent<LayoutElement>();
            if (element == null) element = target.gameObject.AddComponent<LayoutElement>();
            element.preferredWidth = preferredWidth;
            element.preferredHeight = preferredHeight;
            element.flexibleWidth = flexibleWidth;
            element.flexibleHeight = flexibleHeight;
            element.minWidth = minWidth;
            element.minHeight = minHeight;
            return element;
        }

        public static ContentSizeFitter Fit(Component target, bool horizontal, bool vertical)
        {
            var fitter = target.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = horizontal ? ContentSizeFitter.FitMode.PreferredSize : ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = vertical ? ContentSizeFitter.FitMode.PreferredSize : ContentSizeFitter.FitMode.Unconstrained;
            return fitter;
        }

        public static RectOffset Pad(int all) => new RectOffset(all, all, all, all);
        public static RectOffset Pad(int horizontal, int vertical) => new RectOffset(horizontal, horizontal, vertical, vertical);

        // ------------------------------------------------------------------ composite controls

        /// <summary>Vertical (or grid) scroll view. Returns the ScrollRect; the content transform is in <paramref name="content"/>.</summary>
        public static ScrollRect Scroll(Transform parent, string name, out RectTransform content, float spacing = 8f, RectOffset padding = null,
            Vector2? gridCell = null)
        {
            var root = Image(parent, name, new Color(0, 0, 0, 0), null, null, true);
            var scroll = root.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 40f;
            scroll.inertia = true;
            scroll.decelerationRate = 0.12f;

            var viewport = Rect(root.transform, "Viewport").Stretch(0, 0, 16, 0);
            viewport.gameObject.AddComponent<RectMask2D>();

            content = Rect(viewport, "Content");
            content.anchorMin = new Vector2(0, 1);
            content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            content.offsetMin = Vector2.zero;
            content.offsetMax = Vector2.zero;

            if (gridCell.HasValue)
            {
                var grid = content.gameObject.AddComponent<GridLayoutGroup>();
                grid.cellSize = gridCell.Value;
                grid.spacing = new Vector2(spacing, spacing);
                grid.padding = padding ?? Pad(8);
                grid.childAlignment = TextAnchor.UpperCenter;
                grid.constraint = GridLayoutGroup.Constraint.Flexible;
            }
            else
            {
                VLayout(content, spacing, padding ?? Pad(4), TextAnchor.UpperCenter, true, true, true, false);
            }
            Fit(content, false, true);

            var bar = Image(root.transform, "Scrollbar", UIPalette.PanelDeep, RoundedSmall, null, true);
            bar.rectTransform.anchorMin = new Vector2(1, 0);
            bar.rectTransform.anchorMax = new Vector2(1, 1);
            bar.rectTransform.pivot = new Vector2(1, 0.5f);
            bar.rectTransform.sizeDelta = new Vector2(10, 0);
            bar.rectTransform.anchoredPosition = Vector2.zero;
            var slidingArea = Rect(bar.transform, "Sliding Area").Stretch();
            var handle = Image(slidingArea, "Handle", UIPalette.Border, RoundedSmall, SkinSlot.ScrollHandle, true);
            handle.rectTransform.Stretch();
            var scrollbar = bar.gameObject.AddComponent<Scrollbar>();
            scrollbar.handleRect = handle.rectTransform;
            scrollbar.targetGraphic = handle;
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            NoNavigation(scrollbar);

            scroll.viewport = viewport;
            scroll.content = content;
            scroll.verticalScrollbar = scrollbar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
            scroll.verticalScrollbarSpacing = 4f;
            return scroll;
        }

        public static TMP_InputField Input(Transform parent, string name, string placeholder, float fontSize = 26f, int characterLimit = 32)
        {
            var background = Image(parent, name, UIPalette.PanelDeep, Rounded, SkinSlot.InputField, true);
            var field = background.gameObject.AddComponent<TMP_InputField>();

            var area = Rect(background.transform, "Text Area").Stretch(18, 6, 18, 6);
            area.gameObject.AddComponent<RectMask2D>();

            var hint = Text(area, "Placeholder", placeholder, fontSize, UIPalette.TextDim, TextAlignmentOptions.MidlineLeft, false, false, false);
            hint.fontStyle = FontStyles.Italic;
            hint.rectTransform.Stretch();
            var text = Text(area, "Text", string.Empty, fontSize, UIPalette.Text, TextAlignmentOptions.MidlineLeft, false, false, false);
            text.rectTransform.Stretch();

            field.textViewport = area;
            field.textComponent = text;
            field.placeholder = hint;
            field.targetGraphic = background;
            if (Font != null) field.fontAsset = Font;
            field.pointSize = fontSize;
            field.customCaretColor = true;
            field.caretColor = UIPalette.Text;
            field.selectionColor = UIPalette.Pink.WithAlpha(0.45f);
            field.characterLimit = characterLimit;
            field.lineType = TMP_InputField.LineType.SingleLine;
            return field;
        }

        public static Slider Slider(Transform parent, string name)
        {
            var resources = new DefaultControls.Resources { standard = Rounded, background = Rounded, knob = Circle };
            var go = DefaultControls.CreateSlider(resources);
            go.name = name;
            go.layer = UILayer;
            foreach (Transform child in go.GetComponentsInChildren<Transform>(true)) child.gameObject.layer = UILayer;
            go.transform.SetParent(parent, false);

            var slider = go.GetComponent<Slider>();
            NoNavigation(slider);
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0.8f;

            var background = go.transform.Find("Background").GetComponent<Image>();
            background.color = UIPalette.PanelDeep;
            var fill = go.transform.Find("Fill Area/Fill").GetComponent<Image>();
            fill.color = UIPalette.Pink;
            var handle = go.transform.Find("Handle Slide Area/Handle").GetComponent<Image>();
            handle.color = UIPalette.Text;
            ((RectTransform)handle.transform).sizeDelta = new Vector2(34, 0);
            return slider;
        }

        public static ToggleSwitch Toggle(Transform parent, string name, string label)
        {
            var row = Rect(parent, name);
            HLayout(row, 16, Pad(0), TextAnchor.MiddleLeft, true, true, false, true);
            var text = Text(row, "Label", label, 28, UIPalette.Text, TextAlignmentOptions.MidlineLeft, false, false, true);
            // Long labels (some languages) shrink, then wrap onto a second line, instead of running under the switch (2026-11-29).
            text.enableAutoSizing = true;
            text.fontSizeMin = 18f;
            text.fontSizeMax = 28f;
            Layout(text, -1, -1, 1);
            var button = Button(row, "Switch", "OFF", ButtonStyle.Normal, 24, out var stateLabel);
            Layout(button, 140, 56, 0);

            var toggle = row.gameObject.AddComponent<ToggleSwitch>();
            toggle.button = button;
            toggle.stateLabel = stateLabel;
            toggle.fill = button.GetComponent<Image>();
            return toggle;
        }

        public static OptionSelector Selector(Transform parent, string name, string title)
        {
            var root = Rect(parent, name);
            VLayout(root, 6, Pad(0), TextAnchor.UpperCenter, true, true, true, false);

            var titleText = Text(root, "Title", title, 22, UIPalette.TextDim, TextAlignmentOptions.MidlineLeft, true, false, false);
            Layout(titleText, -1, 28);

            var row = Rect(root, "Row");
            Layout(row, -1, 60);
            HLayout(row, 8, Pad(0), TextAnchor.MiddleCenter, true, true, false, true);

            var prev = Button(row, "Prev", "<", ButtonStyle.Normal, 30);
            Layout(prev, 60, 60, 0);
            var valueBox = Image(row, "Value", UIPalette.PanelDeep, Rounded, SkinSlot.InputField);
            Layout(valueBox, -1, 60, 1);
            var valueText = Text(valueBox.transform, "Label", "-", 24, UIPalette.Text, TextAlignmentOptions.Center, true, false, false);
            valueText.rectTransform.Stretch(8, 2, 8, 2);
            valueText.overflowMode = TextOverflowModes.Ellipsis;
            var next = Button(row, "Next", ">", ButtonStyle.Normal, 30);
            Layout(next, 60, 60, 0);

            var selector = root.gameObject.AddComponent<OptionSelector>();
            selector.prevButton = prev;
            selector.nextButton = next;
            selector.valueLabel = valueText;
            selector.titleLabel = titleText;
            return selector;
        }

        /// <summary>A labelled row: fixed-width label then a flexible control slot.</summary>
        public static RectTransform LabelledRow(Transform parent, string name, string label, float height, out RectTransform slot, float labelWidth = 300)
        {
            var row = Rect(parent, name);
            Layout(row, -1, height);
            HLayout(row, 16, Pad(0), TextAnchor.MiddleLeft, true, true, false, true);
            var text = Text(row, "Label", label, 28, UIPalette.Text, TextAlignmentOptions.MidlineLeft, false, false, false);
            // A label longer than its column (some languages) shrinks to fit instead of running into the control (2026-11-29).
            text.enableAutoSizing = true;
            text.fontSizeMin = 18f;
            text.fontSizeMax = 28f;
            Layout(text, labelWidth, -1, 0);
            slot = Rect(row, "Control");
            Layout(slot, -1, -1, 1);
            return row;
        }

        public static TooltipTrigger Tooltip(Component target, string text = null)
        {
            var trigger = target.gameObject.AddComponent<TooltipTrigger>();
            trigger.text = text;
            return trigger;
        }

        /// <summary>
        /// Full-screen modal shell: a component host (always active) with a Root child holding a dimmer and a centred panel.
        /// <paramref name="light"/>: the website pop-up look (a white card with a strong black border, under a lighter dim);
        /// otherwise the dark menu panel. Put the content under <paramref name="panel"/> either way.
        /// </summary>
        public static RectTransform ModalShell(Transform parent, string name, Vector2 panelSize, out GameObject root, out RectTransform panel, bool light = false)
        {
            var host = Rect(parent, name).Stretch();
            var rootRect = Rect(host, "Root").Stretch();
            root = rootRect.gameObject;
            var dim = Image(rootRect, "Dim", light ? new Color(0.06f, 0.06f, 0.08f, 0.55f) : new Color(0.02f, 0.01f, 0.05f, 0.72f), null, null, true);
            dim.rectTransform.Stretch();
            if (light)
            {
                var fill = SitePanel(rootRect, "Panel", SitePalette.Surface, SitePalette.Outline, ModalBorder, true, SiteArea.PopUps);
                panel = ((RectTransform)fill.transform.parent).Place(new Vector2(0.5f, 0.5f), Vector2.zero, panelSize);
                return host;
            }
            var panelImage = Panel(rootRect, "Panel", UIPalette.PanelDeep, SkinSlot.Panel, true);
            panel = panelImage.rectTransform.Place(new Vector2(0.5f, 0.5f), Vector2.zero, panelSize);
            return host;
        }

        /// <summary>The black border of the white pop-ups.</summary>
        public const float ModalBorder = 3.5f;
    }
}
