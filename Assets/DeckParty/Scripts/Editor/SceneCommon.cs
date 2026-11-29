using System.Linq;
using DeckParty.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

namespace DeckParty.EditorTools
{
    /// <summary>Pieces every Deck Party scene shares: camera, event system, canvases, background and overlays.</summary>
    internal static class SceneCommon
    {
        public static void CreateCamera()
        {
            var go = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = go.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.4f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = UIPalette.Night;
            camera.transform.position = new Vector3(0, 0, -10);
            go.AddComponent<AudioListener>();
        }

        public static void CreateEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            var module = go.AddComponent<InputSystemUIInputModule>();
            AssignDefaultUIActions(module);
#else
            go.AddComponent<StandaloneInputModule>();
#endif
        }

#if ENABLE_INPUT_SYSTEM
        const string DefaultActionsPath = "Packages/com.unity.inputsystem/InputSystem/Plugins/PlayerInput/DefaultInputActions.inputactions";

        /// <summary>
        /// Points the UI module at the Input System package's saved DefaultInputActions asset (what Unity's own
        /// "Create > UI > Event System" does). Don't use InputSystemUIInputModule.AssignDefaultActions() here: it builds
        /// an in-memory asset that can't be saved into a scene and is unloaded when the builder opens the next scene.
        /// If the asset can't be found, the module is left empty and assigns built-in defaults itself at runtime.
        /// </summary>
        static void AssignDefaultUIActions(InputSystemUIInputModule module)
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(DefaultActionsPath);
            if (asset == null) return;

            var references = AssetDatabase.LoadAllAssetsAtPath(DefaultActionsPath).OfType<InputActionReference>().ToList();
            InputActionReference Find(string actionName) => references.FirstOrDefault(r =>
                r != null && r.action != null && r.action.actionMap != null && r.action.actionMap.name == "UI" && r.action.name == actionName);

            module.actionsAsset = asset;
            module.point = Find("Point");
            module.leftClick = Find("Click");
            module.rightClick = Find("RightClick");
            module.middleClick = Find("MiddleClick");
            module.scrollWheel = Find("ScrollWheel");
            module.move = Find("Navigate");
            module.submit = Find("Submit");
            module.cancel = Find("Cancel");
            module.trackedDevicePosition = Find("TrackedDevicePosition");
            module.trackedDeviceOrientation = Find("TrackedDeviceOrientation");
        }
#endif

        public static RectTransform CreateCanvas(string name, int sortingOrder, bool interactive = true)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = EditorUI.UILayer;
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            canvas.pixelPerfect = false;

            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scaler.referencePixelsPerUnit = 100;

            if (interactive) go.AddComponent<GraphicRaycaster>();
            return (RectTransform)go.transform;
        }

        public static VenueBackgroundView CreateBackground(Transform canvas)
        {
            var root = EditorUI.Rect(canvas, "Venue").Stretch();

            var gradientRect = EditorUI.Rect(root, "Gradient").Stretch();
            var gradient = gradientRect.gameObject.AddComponent<RawImage>();
            gradient.color = UIPalette.Night;
            gradient.raycastTarget = false;

            var artRect = EditorUI.Rect(root, "Art").Stretch();
            var art = artRect.gameObject.AddComponent<Image>();
            art.raycastTarget = false;
            art.enabled = false;
            var fitter = artRect.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = 16f / 9f;

            var decor = EditorUI.Rect(root, "Decor").Stretch();
            var lights = EditorUI.Rect(root, "Lights").Stretch();

            var foreground = EditorUI.Image(root, "Foreground", Color.white);
            foreground.rectTransform.Stretch();
            foreground.enabled = false;

            var tint = EditorUI.Image(root, "Tint", new Color(0, 0, 0, 0));
            tint.rectTransform.Stretch();

            var readability = EditorUI.Image(root, "Readability", new Color(0.03f, 0.02f, 0.08f, 0.28f));
            readability.rectTransform.Stretch();

            var view = root.gameObject.AddComponent<VenueBackgroundView>();
            view.gradient = gradient;
            view.art = art;
            view.artFitter = fitter;
            view.decorRoot = decor;
            view.lightsRoot = lights;
            view.foreground = foreground;
            view.tint = tint;
            return view;
        }

        /// <summary>Header title + subtitle at the top-left of a screen.</summary>
        public static TextMeshProUGUI Header(Transform screen, string title, string subtitle)
        {
            var t = EditorUI.Text(screen, "Title", title, 64, UIPalette.Text, TextAlignmentOptions.MidlineLeft, true, true, false);
            t.rectTransform.Place(new Vector2(0, 1), new Vector2(80, -36), new Vector2(1100, 80), new Vector2(0, 1));
            if (!string.IsNullOrEmpty(subtitle))
            {
                var s = EditorUI.Text(screen, "Subtitle", subtitle, 26, UIPalette.TextDim, TextAlignmentOptions.MidlineLeft, false, false, false);
                s.rectTransform.Place(new Vector2(0, 1), new Vector2(82, -112), new Vector2(1300, 40), new Vector2(0, 1));
            }
            return t;
        }

        public static RectTransform Screen(Transform parent, string name)
        {
            var screen = EditorUI.Rect(parent, name).Stretch();
            screen.gameObject.AddComponent<CanvasGroup>();
            return screen;
        }

        public static Button BackButton(Transform screen)
        {
            var back = EditorUI.Button(screen, "Back", "common.back", ButtonStyle.Ghost, 28);
            back.GetComponent<RectTransform>().Place(new Vector2(0, 0), new Vector2(60, 40), new Vector2(220, 80), new Vector2(0, 0));
            return back;
        }

        public static EventLogView LogList(Transform parent, string name, TMP_Text linePrefab, int maxLines)
        {
            var scroll = EditorUI.Scroll(parent, name, out var content, 6, EditorUI.Pad(8, 6));
            var log = scroll.gameObject.AddComponent<EventLogView>();
            log.scroll = scroll;
            log.content = content;
            log.linePrefab = linePrefab;
            log.maxLines = maxLines;
            return log;
        }

        public static ChatView Chat(RectTransform parent, float top, TMP_Text linePrefab)
        {
            var host = EditorUI.Rect(parent, "ChatView").Box(Vector2.zero, Vector2.one, new Vector2(14, 14), new Vector2(-14, -top));
            var log = LogList(host, "Messages", linePrefab, 80);
            log.GetComponent<RectTransform>().Box(Vector2.zero, Vector2.one, new Vector2(0, 70), Vector2.zero);

            var row = EditorUI.Rect(host, "InputRow").BottomBand(0, 60);
            EditorUI.HLayout(row, 10, EditorUI.Pad(0), TextAnchor.MiddleCenter, true, true, false, true);
            var input = EditorUI.Input(row, "Input", "lobby.chat_placeholder", 22, 100);
            EditorUI.Layout(input, -1, 60, 1);
            var send = EditorUI.Button(row, "Send", "lobby.send", ButtonStyle.Primary, 24);
            EditorUI.Layout(send, 120, 60, 0);

            var chat = host.gameObject.AddComponent<ChatView>();
            chat.log = log;
            chat.input = input;
            chat.sendButton = send;
            return chat;
        }

        /// <summary>Modal dialog, toast and tooltip, in that order (tooltip last so it draws on top).</summary>
        public static void CreateOverlays(Transform overlay)
        {
            // Modal dialog
            // Every pop-up is a white card with a strong black border and black text (UIFixes).
            var host = EditorUI.ModalShell(overlay, "ModalDialog", new Vector2(940, 460), out var root, out var panel, true);
            var title = EditorUI.Readable(EditorUI.Text(panel, "Title", "Title", 40, SitePalette.Text, TextAlignmentOptions.Center, true, true, false));
            title.rectTransform.TopBand(32, 60, 40, 40);
            var titleLine = EditorUI.Line(panel, "TitleLine", SitePalette.Divider);
            titleLine.rectTransform.TopBand(104, 4, 40, 40);
            var message = EditorUI.Readable(EditorUI.Text(panel, "Message", "Message", 27, SitePalette.Text, TextAlignmentOptions.Center));
            message.rectTransform.Box(Vector2.zero, Vector2.one, new Vector2(56, 136), new Vector2(-56, -118));
            var buttons = EditorUI.Rect(panel, "Buttons").BottomBand(36, 80, 70, 70);
            EditorUI.HLayout(buttons, 24, EditorUI.Pad(0), TextAnchor.MiddleCenter, true, true, true, true);
            var cancel = EditorUI.SiteTextButton(buttons, "Cancel", "common.cancel", EditorUI.SiteButton.Light, 26, out var cancelLabel);
            var confirm = EditorUI.SiteTextButton(buttons, "Confirm", "common.ok", EditorUI.SiteButton.Dark, 26, out var confirmLabel);
            // The dialog sets these per use, so they must not be overwritten by their localized captions.
            Object.DestroyImmediate(cancelLabel.GetComponent<LocalizedLabel>());
            Object.DestroyImmediate(confirmLabel.GetComponent<LocalizedLabel>());
            var dialog = host.gameObject.AddComponent<ModalDialog>();
            dialog.root = root;
            dialog.titleLabel = title;
            dialog.messageLabel = message;
            dialog.confirmButton = confirm;
            dialog.confirmLabel = confirmLabel;
            dialog.cancelButton = cancel;
            dialog.cancelLabel = cancelLabel;

            // Toast
            var toastRect = EditorUI.Rect(overlay, "Toast").Place(new Vector2(0.5f, 1), new Vector2(0, -22), new Vector2(1180, 84), new Vector2(0.5f, 1));
            var group = toastRect.gameObject.AddComponent<CanvasGroup>();
            // The label sits beside the panel (not inside it), so the whole toast is the pop-up area.
            EditorUI.TagArea(toastRect, SiteArea.PopUps);
            var toastBg = EditorUI.SitePanel(toastRect, "Background", SitePalette.Surface, SitePalette.Outline, EditorUI.ModalBorder, false, SiteArea.PopUps);
            ((RectTransform)toastBg.transform.parent).Stretch();
            var accent = EditorUI.Image(toastRect, "Accent", UIPalette.Teal, EditorUI.RoundedSmall);
            accent.rectTransform.Box(new Vector2(0, 0), new Vector2(0, 1), new Vector2(10, 12), new Vector2(20, -12));
            var toastLabel = EditorUI.Readable(EditorUI.Text(toastRect, "Label", string.Empty, 26, SitePalette.Text, TextAlignmentOptions.Center));
            toastLabel.rectTransform.Stretch(30, 8, 20, 8);
            toastLabel.enableAutoSizing = true;
            toastLabel.fontSizeMin = 16;
            toastLabel.fontSizeMax = 26;
            var toast = toastRect.gameObject.AddComponent<ToastView>();
            toast.group = group;
            toast.label = toastLabel;
            toast.accent = accent;

            // Tooltip: the shop and streamer panels' card (soft corners, black border, white inside), sized to its text up
            // to TooltipView.maxWidth. A bold title row, a grey divider, then the body (TipText builds the text).
            var tipHost = EditorUI.Rect(overlay, "Tooltip").Stretch();
            var tipGroup = tipHost.gameObject.AddComponent<CanvasGroup>();
            var tipPanel = EditorUI.Image(tipHost, "Panel", SitePalette.Outline, EditorUI.PanelSprite);
            EditorUI.TagArea(tipPanel, SiteArea.Tooltips);
            EditorUI.TagSite(tipPanel, SiteColourRole.PanelBorder);
            tipPanel.rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
            tipPanel.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            tipPanel.rectTransform.pivot = new Vector2(0, 1);
            tipPanel.rectTransform.sizeDelta = new Vector2(TooltipMaxWidth, 120);
            var tipFill = EditorUI.Image(tipPanel.transform, "Fill", SitePalette.Surface, EditorUI.PanelSprite);
            EditorUI.TagSite(tipFill, SiteColourRole.PanelFill);
            tipFill.rectTransform.Stretch(TooltipBorder, TooltipBorder, TooltipBorder, TooltipBorder);
            tipFill.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            // Smaller corners than the big panels (a pop-up is small), the border the same thickness all round.
            tipPanel.type = Image.Type.Sliced;
            tipPanel.pixelsPerUnitMultiplier = EditorUI.PanelRadius / TooltipRadius;
            tipFill.type = Image.Type.Sliced;
            tipFill.pixelsPerUnitMultiplier = EditorUI.PanelRadius / Mathf.Max(1f, TooltipRadius - TooltipBorder);
            EditorUI.VLayout(tipPanel, 10, new RectOffset(20, 20, 14, 16), TextAnchor.UpperLeft, true, true, true, false);
            EditorUI.Fit(tipPanel, false, true);

            var tipTitle = EditorUI.Readable(EditorUI.Text(tipPanel.transform, "Title", string.Empty, 22, SitePalette.Text, TextAlignmentOptions.TopLeft, true));
            tipTitle.enableAutoSizing = false;
            var tipDivider = EditorUI.Line(tipPanel.transform, "Divider", SitePalette.Divider, 2f);
            EditorUI.TagSite(tipDivider, SiteColourRole.Divider);
            EditorUI.Layout(tipDivider, -1, 2f);
            var tipLabel = EditorUI.Readable(EditorUI.Text(tipPanel.transform, "Label", string.Empty, 20, SitePalette.Text, TextAlignmentOptions.TopLeft));
            tipLabel.enableAutoSizing = false;
            tipLabel.lineSpacing = 6f;

            var tooltip = tipHost.gameObject.AddComponent<TooltipView>();
            tooltip.panel = tipPanel.rectTransform;
            tooltip.label = tipLabel;
            tooltip.header = tipTitle;
            tooltip.divider = tipDivider;
            tooltip.group = tipGroup;
            tooltip.maxWidth = TooltipMaxWidth;
        }

        /// <summary>The hover pop-up's widest size, its border and its corner radius, in pixels.</summary>
        const float TooltipMaxWidth = 440f;
        const float TooltipBorder = 3f;
        const float TooltipRadius = 14f;

        /// <summary>
        /// The Display &amp; Language block (language, window mode, resolution + Apply, screen shake, reduce flashing, Activity
        /// log), shared by the Settings screen and the in-game menu.
        /// </summary>
        /// <summary>Size of the Apply button and its gap from the panel's bottom-right corner.</summary>
        public static readonly Vector2 ApplySize = new Vector2(220, 64);
        public const float ApplyMargin = 26f;

        /// <param name="applyCorner">
        /// The panel whose bottom-right corner holds Apply when <paramref name="parent"/> has no vertical layout. With one
        /// (the Settings screen, the in-game menu; 2026-11-29) Apply gets its own right-aligned row at the bottom of that
        /// column instead, inside the layout, so it can never cover a setting.
        /// </param>
        /// <param name="comfortParent">Where Screen Shake, Reduce Flashing and the Activity Log go (null: under the display settings).</param>
        public static DisplaySettingsView DisplayBlock(Transform parent, RectTransform applyCorner, float labelWidth = 260f, Transform comfortParent = null)
        {
            var root = EditorUI.Rect(parent, "Display");
            EditorUI.VLayout(root, 8, EditorUI.Pad(0), TextAnchor.UpperCenter, true, true, true, false);

            var language = EditorUI.Selector(root, "Language", "settings.language");
            EditorUI.Layout(language, -1, 96);
            var mode = EditorUI.Selector(root, "WindowMode", "settings.window_mode");
            EditorUI.Layout(mode, -1, 96);
            var resolution = EditorUI.Selector(root, "Resolution", "settings.resolution");
            EditorUI.Layout(resolution, -1, 96);

            // The hint wraps onto a second line when a language needs it (its height follows the text).
            var hint = EditorUI.Text(root, "Hint", "settings.fullscreen_hint", 18, UIPalette.TextDim, TextAlignmentOptions.MidlineLeft, false, false, true);
            var hintElement = hint.gameObject.AddComponent<LayoutElement>();
            hintElement.minHeight = 24f;

            var comfort = comfortParent != null ? comfortParent : root;
            var shake = MainMenuSceneBuilder.SliderRow(comfort, "Shake", "settings.shake", labelWidth);
            var reduce = EditorUI.Toggle(comfort, "ReduceFlashing", "settings.reduce_flashing");
            EditorUI.Layout(reduce, -1, 56);
            // The Activity log is off by default (the side panel stays clear); players can switch it on here. It's a
            // multiplayer-only panel since 2026-11-21, so the in-game menu hides this in single player.
            var activityLog = EditorUI.Toggle(comfort, "ActivityLog", "settings.activity_log");
            EditorUI.Layout(activityLog, -1, 56);

            // Apply (2026-11-29): its own row at the bottom right of the panel's column, inside the layout, so no setting can
            // ever end up under it (it used to float over the panel's corner). Without a column layout it keeps the corner.
            Button apply;
            TMPro.TextMeshProUGUI applyLabel;
            if (parent.GetComponent<VerticalLayoutGroup>() != null)
            {
                var push = EditorUI.Rect(parent, "ApplySpacer");
                EditorUI.Layout(push, -1, 0, -1, 1);
                var footer = EditorUI.Rect(parent, "ApplyRow");
                EditorUI.Layout(footer, -1, ApplySize.y);
                EditorUI.HLayout(footer, 0, EditorUI.Pad(0), TextAnchor.MiddleRight, true, true, false, false);
                apply = EditorUI.Button(footer, "Apply", "settings.apply", ButtonStyle.Secondary, 24, out applyLabel);
                EditorUI.Layout(apply, ApplySize.x, ApplySize.y, 0);
            }
            else
            {
                apply = EditorUI.Button(applyCorner, "Apply", "settings.apply", ButtonStyle.Secondary, 24, out applyLabel);
                apply.GetComponent<RectTransform>().Place(new Vector2(1, 0), new Vector2(-ApplyMargin, ApplyMargin), ApplySize, new Vector2(1, 0));
                var applyElement = apply.GetComponent<LayoutElement>();
                if (applyElement == null) applyElement = apply.gameObject.AddComponent<LayoutElement>();
                applyElement.ignoreLayout = true;
            }
            Object.DestroyImmediate(applyLabel.GetComponent<LocalizedLabel>());

            var view = root.gameObject.AddComponent<DisplaySettingsView>();
            view.languageSelector = language;
            view.modeSelector = mode;
            view.resolutionSelector = resolution;
            view.applyButton = apply;
            view.applyLabel = applyLabel;
            view.shakeSlider = shake;
            view.reduceFlashingToggle = reduce;
            view.activityLogToggle = activityLog;
            return view;
        }
    }
}
