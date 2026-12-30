using System.Collections.Generic;
using System.IO;
using System.Text;
using DeckParty.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UI;

namespace DeckParty.EditorTools
{
    /// <summary>
    /// Deck Party > Testing > Check Button Colours (2026-12-29). In Play mode, with the shop or a stream on screen, it takes the
    /// finished frame and compares the colour under every shop toolbar button and the Add Viewer / End the Stream buttons
    /// with the same spot in your PNG. For one frame it also draws reference swatches on top of everything (each button's
    /// art, a plain colour and a grey), which tells apart:
    /// <list type="bullet">
    /// <item>something on the button changing it (a tint, see-through, a layer drawn over it: listed by name);</item>
    /// <item>Unity drawing the art differently even on its own (import or rendering);</item>
    /// <item>nothing in Unity at all (every number matches): the change then happens after Unity, in Windows or the monitor.</item>
    /// </list>
    /// The report goes to the Console and the clipboard.
    /// </summary>
    internal static class ButtonColourCheck
    {
        const string MenuPath = "Deck Party/Testing/Check Button Colours";
        /// <summary>Colour steps (out of 255) still counted as the same colour.</summary>
        const int Tolerance = 2;
        const float SwatchHeight = 64f;
        const float SwatchGap = 16f;

        static readonly Color32 Grey = new Color32(128, 128, 128, 255);

        /// <summary>The reference swatches while they exist (left out of "drawn over it").</summary>
        static Transform s_Swatches;

        sealed class Target
        {
            public string label;
            public Image art;
            public Transform button;
            public Vector2 uv;
            public Color32 file;
            public bool hasFile;
            public Image swatch;
        }

        [MenuItem(MenuPath, priority = 360)]
        static void Run()
        {
            var targets = FindTargets();
            if (targets.Count == 0)
            {
                EditorUtility.DisplayDialog("Check Button Colours",
                    "No shop toolbar button or Add Viewer / End the Stream button is on screen. Open the shop or a stream in Play " +
                    "mode, then run this again.", "OK");
                return;
            }

            var files = new Dictionary<string, Texture2D>();
            foreach (var target in targets) PickSpot(target, files);

            GameObject swatches = null;
            Image plain = null, grey = null;
            Color32 plainColour = targets[0].hasFile ? targets[0].file : new Color32(214, 0, 174, 255);
            ScreenColourProbe.Capture(
                () => swatches = BuildSwatches(targets, plainColour, out plain, out grey),
                shot =>
                {
                    try { Report(targets, shot, plain, plainColour, grey); }
                    finally
                    {
                        foreach (var texture in files.Values) Object.DestroyImmediate(texture);
                        s_Swatches = null;
                    }
                },
                () =>
                {
                    if (swatches != null) Object.Destroy(swatches);
                });
        }

        [MenuItem(MenuPath, true)]
        static bool CanRun() => EditorApplication.isPlaying;

        // ------------------------------------------------------------------ finding the buttons

        static List<Target> FindTargets()
        {
            var targets = new List<Target>();
            foreach (var skin in Object.FindObjectsByType<ShopButtonSkin>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                if (Shows(skin.fill))
                    targets.Add(new Target { label = ShopName(skin.Button), art = skin.fill, button = skin.transform });
            foreach (var skin in Object.FindObjectsByType<MainButtonSkin>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
                if (skin.TryGetComponent<Image>(out var image) && Shows(image))
                    targets.Add(new Target
                    {
                        label = skin.normalSlot == SkinSlot.EndStreamButton ? "End the Stream" : "Add Viewer",
                        art = image,
                        button = skin.transform,
                    });
            return targets;
        }

        static bool Shows(Image image)
        {
            if (image == null || !image.isActiveAndEnabled || image.sprite == null || image.canvasRenderer.cull) return false;
            if (image.canvasRenderer.GetInheritedAlpha() < 0.01f) return false;
            var screen = ScreenPoint(image, new Vector2(0.5f, 0.5f));
            return screen.x >= 0f && screen.y >= 0f && screen.x < Screen.width && screen.y < Screen.height;
        }

        static string ShopName(ShopButton button)
        {
            switch (button)
            {
                case ShopButton.Power: return "Use (streamer active)";
                case ShopButton.RaiseSubCap: return "Raise Sub Cap";
                case ShopButton.RemoveViewer: return "Remove a Viewer";
                case ShopButton.GoLive: return "Go Live";
                case ShopButton.AddStream: return "Add a Stream";
                case ShopButton.AddShopViewer: return "Add a Viewer to the Shop";
                default: return button.ToString();
            }
        }

        // ------------------------------------------------------------------ where to look

        /// <summary>
        /// A spot on the button's face away from its icon and text (near the left or right end, a little above the middle),
        /// and the colour at that spot in the PNG.
        /// </summary>
        static void PickSpot(Target target, Dictionary<string, Texture2D> files)
        {
            var candidates = new[] { new Vector2(0.06f, 0.62f), new Vector2(0.94f, 0.62f), new Vector2(0.06f, 0.45f), new Vector2(0.94f, 0.45f) };
            target.uv = candidates[0];
            int fewest = int.MaxValue;
            foreach (var uv in candidates)
            {
                int covered = Covering(target.art, ScreenPoint(target.art, uv)).Count;
                if (covered >= fewest) continue;
                fewest = covered;
                target.uv = uv;
                if (covered == 0) break;
            }
            target.hasFile = TryFilePixel(target.art, target.uv, files, out target.file);
        }

        /// <summary>Where a spot of the image (0-1 across and up its rectangle) is on screen.</summary>
        static Vector2 ScreenPoint(Graphic graphic, Vector2 uv)
        {
            var corners = new Vector3[4];
            graphic.rectTransform.GetWorldCorners(corners);
            var world = corners[0] + (corners[3] - corners[0]) * uv.x + (corners[1] - corners[0]) * uv.y;
            return RectTransformUtility.WorldToScreenPoint(CameraFor(graphic), world);
        }

        static Camera CameraFor(Graphic graphic)
        {
            var canvas = graphic.canvas != null ? graphic.canvas.rootCanvas : null;
            return canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        }

        /// <summary>The spot of the image's rectangle as a spot of its sprite (Preserve Aspect leaves bars at the sides).</summary>
        static Vector2 SpriteUv(Image image, Vector2 uv)
        {
            if (image.type != Image.Type.Simple || !image.preserveAspect) return uv;
            var rect = image.rectTransform.rect;
            var size = image.sprite.rect.size;
            if (rect.width <= 0f || rect.height <= 0f || size.x <= 0f || size.y <= 0f) return uv;
            float scale = Mathf.Min(rect.width / size.x, rect.height / size.y);
            var drawn = size * scale;
            var offset = (rect.size - drawn) * 0.5f;
            return new Vector2(Mathf.Clamp01((uv.x * rect.width - offset.x) / drawn.x), Mathf.Clamp01((uv.y * rect.height - offset.y) / drawn.y));
        }

        /// <summary>The colour at that spot in the PNG file itself (read from disk, as you exported it).</summary>
        static bool TryFilePixel(Image image, Vector2 uv, Dictionary<string, Texture2D> files, out Color32 colour)
        {
            colour = default;
            var sprite = image.sprite;
            var path = sprite != null ? AssetDatabase.GetAssetPath(sprite.texture) : null;
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return false;
            if (!files.TryGetValue(path, out var file))
            {
                file = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
                if (!file.LoadImage(File.ReadAllBytes(path)))
                {
                    Object.DestroyImmediate(file);
                    return false;
                }
                files[path] = file;
            }
            var spot = SpriteUv(image, uv);
            var rect = sprite.rect;
            float sx = file.width / (float)Mathf.Max(1, sprite.texture.width);
            float sy = file.height / (float)Mathf.Max(1, sprite.texture.height);
            int x = Mathf.Clamp(Mathf.FloorToInt((rect.x + spot.x * rect.width) * sx), 0, file.width - 1);
            int y = Mathf.Clamp(Mathf.FloorToInt((rect.y + spot.y * rect.height) * sy), 0, file.height - 1);
            colour = file.GetPixel(x, y);
            return true;
        }

        // ------------------------------------------------------------------ what's drawn over a spot

        /// <summary>Every visible graphic drawn after <paramref name="art"/> that covers the screen spot.</summary>
        static List<string> Covering(Image art, Vector2 screen)
        {
            var found = new List<string>();
            var artSorting = SortingCanvas(art.canvas);
            int artOrder = artSorting != null ? artSorting.sortingOrder : 0;
            foreach (var graphic in Object.FindObjectsByType<Graphic>(FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (graphic == art || !graphic.isActiveAndEnabled || graphic.canvasRenderer.cull || graphic.depth < 0) continue;
                if (s_Swatches != null && graphic.transform.IsChildOf(s_Swatches)) continue;
                float alpha = graphic.color.a * graphic.canvasRenderer.GetColor().a * graphic.canvasRenderer.GetInheritedAlpha();
                if (alpha < 0.004f) continue;
                var sorting = SortingCanvas(graphic.canvas);
                int order = sorting != null ? sorting.sortingOrder : 0;
                bool sameRoot = graphic.canvas != null && art.canvas != null && graphic.canvas.rootCanvas == art.canvas.rootCanvas;
                bool after = order > artOrder || (order == artOrder && sorting == artSorting && sameRoot && graphic.depth > art.depth)
                             || (order == artOrder && sorting != artSorting);
                if (!after || !Covers(graphic, screen) || Clipped(graphic, screen)) continue;
                found.Add(Describe(graphic, alpha) + (order == artOrder && sorting != artSorting ? " (another canvas at the same order: may be under it)" : ""));
            }
            return found;
        }

        /// <summary>The canvas that decides when a graphic is drawn: the root, or a nested canvas with Override Sorting.</summary>
        static Canvas SortingCanvas(Canvas canvas)
        {
            while (canvas != null && !canvas.isRootCanvas && !canvas.overrideSorting)
                canvas = canvas.transform.parent != null ? canvas.transform.parent.GetComponentInParent<Canvas>() : null;
            return canvas;
        }

        static bool Covers(Graphic graphic, Vector2 screen)
        {
            var camera = CameraFor(graphic);
            if (graphic is TMP_Text text)
            {
                // Only where its letters are, not its whole box.
                if (string.IsNullOrEmpty(text.text)) return false;
                var bounds = text.textBounds;
                if (bounds.size.x <= 0f || bounds.size.y <= 0f) return false;
                var t = text.rectTransform;
                Vector2 a = RectTransformUtility.WorldToScreenPoint(camera, t.TransformPoint(bounds.min));
                Vector2 b = RectTransformUtility.WorldToScreenPoint(camera, t.TransformPoint(bounds.max));
                return screen.x >= Mathf.Min(a.x, b.x) && screen.x <= Mathf.Max(a.x, b.x) && screen.y >= Mathf.Min(a.y, b.y) && screen.y <= Mathf.Max(a.y, b.y);
            }
            return RectTransformUtility.RectangleContainsScreenPoint(graphic.rectTransform, screen, camera);
        }

        static bool Clipped(Graphic graphic, Vector2 screen)
        {
            var camera = CameraFor(graphic);
            for (var t = graphic.transform.parent; t != null; t = t.parent)
            {
                bool clips = (t.TryGetComponent<RectMask2D>(out var rectMask) && rectMask.isActiveAndEnabled)
                             || (t.TryGetComponent<Mask>(out var mask) && mask.isActiveAndEnabled);
                if (clips && !RectTransformUtility.RectangleContainsScreenPoint((RectTransform)t, screen, camera)) return true;
            }
            return false;
        }

        static string Describe(Graphic graphic, float alpha)
        {
            var colour = graphic.color * graphic.canvasRenderer.GetColor();
            string kind = graphic is TMP_Text ? "text" : graphic is Image image && image.sprite != null ? "picture " + image.sprite.name : "shape";
            string material = graphic.material != null && graphic.material != Graphic.defaultGraphicMaterial ? ", material " + graphic.material.name : string.Empty;
            return $"{PathOf(graphic.transform)} ({kind}, {Hex(colour)}, {Mathf.RoundToInt(alpha * 100f)}% visible{material})";
        }

        static string PathOf(Transform transform)
        {
            var parts = new List<string>();
            for (var t = transform; t != null; t = t.parent) parts.Insert(0, t.name);
            return string.Join("/", parts);
        }

        // ------------------------------------------------------------------ reference swatches

        /// <summary>
        /// On top of everything, along the top-left of the screen (over the menu bar, away from every button checked): each
        /// button's art on its own, then a plain colour (your first button's face colour) and a grey (128). Shown for one
        /// frame only.
        /// </summary>
        static GameObject BuildSwatches(List<Target> targets, Color32 plainColour, out Image plain, out Image grey)
        {
            var root = new GameObject("ButtonColourCheckSwatches", typeof(RectTransform), typeof(Canvas));
            root.hideFlags = HideFlags.DontSave;
            s_Swatches = root.transform;
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;
            canvas.sortingOrder = short.MaxValue;
            // No Canvas Scaler: one unit is one screen pixel, so the swatches are sized from the screen (inside the menu bar).
            float height = Mathf.Clamp(Screen.height * SwatchHeight / 1080f, 16f, SwatchHeight);
            float gap = height * SwatchGap / SwatchHeight;
            float x = gap;
            foreach (var target in targets)
            {
                var sprite = target.art.sprite;
                float aspect = sprite.rect.height > 0f ? sprite.rect.width / sprite.rect.height : 2f;
                target.swatch = Swatch(root.transform, "Art " + target.label, sprite, Color.white, new Vector2(x, gap), new Vector2(height * aspect, height));
                x += height * aspect + gap;
            }
            plain = Swatch(root.transform, "Plain colour", null, plainColour, new Vector2(x, gap), new Vector2(height, height));
            x += height + gap;
            grey = Swatch(root.transform, "Grey", null, Grey, new Vector2(x, gap), new Vector2(height, height));
            return root;
        }

        static Image Swatch(Transform parent, string name, Sprite sprite, Color colour, Vector2 position, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(position.x, -position.y);
            rect.sizeDelta = size;
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;
            image.color = colour;
            image.raycastTarget = false;
            return image;
        }

        // ------------------------------------------------------------------ the report

        static void Report(List<Target> targets, Texture2D shot, Image plain, Color32 plainColour, Image grey)
        {
            if (shot == null)
            {
                EditorUtility.DisplayDialog("Check Button Colours", "Unity couldn't take the picture of the screen. Click the Game view once and run it again.", "OK");
                return;
            }

            var report = new StringBuilder();
            report.AppendLine($"Button colours (Deck Party > Testing > Check Button Colours), {System.DateTime.Now:yyyy-MM-dd HH:mm}");
            report.AppendLine($"Screen {Screen.width}x{Screen.height}, picture {shot.width}x{shot.height}, colour space {QualitySettings.activeColorSpace}");
            report.AppendLine();

            var greyShown = Read(shot, grey, new Vector2(0.5f, 0.5f));
            var plainShown = Read(shot, plain, new Vector2(0.5f, 0.5f));
            bool greyExact = Same(greyShown, Grey);
            bool plainExact = Same(plainShown, plainColour);
            report.AppendLine("Reference swatches drawn on top of everything (bottom-left of the screen, one frame):");
            report.AppendLine($"  Grey {Hex(Grey)} -> on screen {Hex(greyShown)}{Verdict(greyShown, Grey)}");
            report.AppendLine($"  Plain colour {Hex(plainColour)} -> on screen {Hex(plainShown)}{Verdict(plainShown, plainColour)}");
            if (!greyExact)
                report.AppendLine("  The grey is off too: Unity's picture of the screen isn't trustworthy here (send this report to Claude).");
            report.AppendLine();

            int exact = 0, inScene = 0, onItsOwn = 0;
            foreach (var target in targets)
            {
                var art = target.art;
                var shown = Read(shot, art, target.uv);
                var alone = target.swatch != null ? Read(shot, target.swatch, SpriteUv(art, target.uv)) : default;
                report.AppendLine($"{target.label} ({art.sprite.name}, spot {Mathf.RoundToInt(target.uv.x * 100f)}% across, {Mathf.RoundToInt(target.uv.y * 100f)}% up)");
                if (!target.hasFile)
                {
                    report.AppendLine($"  On screen {Hex(shown)} (couldn't read the PNG to compare)");
                    report.AppendLine();
                    continue;
                }
                report.AppendLine($"  Your PNG: {Hex(target.file)}   On screen: {Hex(shown)}{Verdict(shown, target.file)}");
                report.AppendLine($"  The same art drawn alone on top of everything: {Hex(alone)}{Verdict(alone, target.file)}");

                var tint = art.color * art.canvasRenderer.GetColor();
                float opacity = art.color.a * art.canvasRenderer.GetColor().a * art.canvasRenderer.GetInheritedAlpha();
                string material = art.material != null && art.material != Graphic.defaultGraphicMaterial
                    ? $"{art.material.name} ({(art.material.shader != null ? art.material.shader.name : "no shader")})" : "default UI";
                report.AppendLine($"  Image colour {Hex(art.color)}, button tint {Hex(art.canvasRenderer.GetColor())}, opacity {Mathf.RoundToInt(opacity * 100f)}%, material {material}");
                var texture = art.sprite.texture;
                report.AppendLine($"  Texture {texture.width}x{texture.height} {texture.graphicsFormat}{(GraphicsFormatUtility.IsSRGBFormat(texture.graphicsFormat) ? " (sRGB)" : " (not sRGB)")}, image type {art.type}{(art.preserveAspect ? ", preserve aspect" : string.Empty)}");
                if (target.button.TryGetComponent<Button>(out var button))
                    report.AppendLine($"  Button: {(button.interactable ? "usable" : "can't be used now (fades to its Unavailable opacity)")}, transition {button.transition}");

                var covering = Covering(art, ScreenPoint(art, target.uv));
                report.AppendLine(covering.Count == 0 ? "  Drawn over that spot: nothing" : "  Drawn over that spot:");
                foreach (var line in covering) report.AppendLine("    " + line);

                if (Same(shown, target.file))
                {
                    exact++;
                    report.AppendLine("  Result: exact.");
                }
                else if (Same(alone, target.file))
                {
                    inScene++;
                    var reasons = new List<string>();
                    if (!White(tint)) reasons.Add($"it's multiplied by {Hex(tint)}");
                    if (opacity < 0.995f) reasons.Add($"it's {Mathf.RoundToInt(opacity * 100f)}% solid, so the panel shows through");
                    if (covering.Count > 0) reasons.Add("something is drawn over it (listed above)");
                    if (material != "default UI") reasons.Add("it uses its own material");
                    report.AppendLine("  Result: Unity draws this art right on its own, so something on this button changes it: " +
                                      (reasons.Count > 0 ? string.Join("; ", reasons) + "." : "nothing found here (send this report to Claude)."));
                }
                else
                {
                    onItsOwn++;
                    report.AppendLine("  Result: even drawn on its own the art comes out different (import or rendering; send this report to Claude).");
                }
                report.AppendLine();
            }

            string summary;
            if (exact == targets.Count && greyExact && plainExact)
                summary = "Unity puts exactly your PNG colours on screen for every button. If a colour picker still reads something else, " +
                          "the change happens after Unity: Windows (HDR, Night light, Auto colour management, a monitor colour profile), " +
                          "the graphics card's colour settings, or the picker is comparing with a colour-managed app (Figma, a browser).";
            else if (inScene > 0 && onItsOwn == 0)
                summary = $"{inScene} button(s) are changed by something on the button itself (see each Result).";
            else
                summary = $"{onItsOwn} button(s) come out different even drawn on their own (see each Result).";
            report.AppendLine("Summary: " + summary);

            string text = report.ToString();
            EditorGUIUtility.systemCopyBuffer = text;
            Debug.Log(text);
            EditorUtility.DisplayDialog("Check Button Colours", summary + "\n\nThe full report is in the Console and copied to the clipboard.", "OK");
        }

        /// <summary>The colour in the screen picture at a spot of a graphic.</summary>
        static Color32 Read(Texture2D shot, Graphic graphic, Vector2 uv)
        {
            if (graphic == null) return default;
            var screen = ScreenPoint(graphic, uv);
            int x = Mathf.Clamp(Mathf.FloorToInt(screen.x * shot.width / Mathf.Max(1f, Screen.width)), 0, shot.width - 1);
            int y = Mathf.Clamp(Mathf.FloorToInt(screen.y * shot.height / Mathf.Max(1f, Screen.height)), 0, shot.height - 1);
            return shot.GetPixel(x, y);
        }

        static bool Same(Color32 a, Color32 b) =>
            Mathf.Abs(a.r - b.r) <= Tolerance && Mathf.Abs(a.g - b.g) <= Tolerance && Mathf.Abs(a.b - b.b) <= Tolerance;

        static bool White(Color colour) => colour.r > 0.995f && colour.g > 0.995f && colour.b > 0.995f;

        static string Verdict(Color32 shown, Color32 expected) =>
            Same(shown, expected) ? "  (exact)" : $"  (off by R {shown.r - expected.r:+0;-0;0}, G {shown.g - expected.g:+0;-0;0}, B {shown.b - expected.b:+0;-0;0})";

        static string Hex(Color32 colour) => $"#{colour.r:X2}{colour.g:X2}{colour.b:X2}";

        static string Hex(Color colour) => Hex((Color32)colour);
    }
}
