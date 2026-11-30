using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// A rounded button with a border and a caption, coloured from a <see cref="PopUpButtonLook"/> (the pop-ups the UI Skin
    /// colours: the hidden auction and the Custom Set pop-up). Built at runtime by <see cref="Create"/>; <see cref="Paint"/>
    /// keeps the fill image white and puts the colours in the button's colour states, so hover, pressed and can't-use show
    /// exact colours on light and dark buttons alike (a tint can only darken).
    /// </summary>
    public sealed class PopUpButton : MonoBehaviour
    {
        public Button Button { get; private set; }
        public Image Fill { get; private set; }
        public Image Border { get; private set; }
        public TMP_Text Label { get; private set; }
        /// <summary>The icon in place of the caption (<see cref="SetIcon"/>); null until one is set.</summary>
        public Image Icon { get; private set; }

        public RectTransform Rect => (RectTransform)transform;

        /// <param name="capitals">The caption in capitals (the header font's title style, as on the auction card); false keeps the
        /// caption's own case ("Clear All").</param>
        public static PopUpButton Create(Transform parent, string name, string caption, float width, float height, Action onClick, float fontSize = 26f,
            bool capitals = true)
        {
            var rect = UiFactory.Rect(name, parent);
            rect.sizeDelta = new Vector2(width, height);
            var fill = UiFactory.Image("Fill", rect, Color.white, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(fill.rectTransform);
            fill.raycastTarget = true;
            var border = UiFactory.Image("Border", rect, SitePalette.Outline, RuntimeSprites.RoundedFrame, true);
            border.pixelsPerUnitMultiplier = 1.8f;
            UiFactory.Stretch(border.rectTransform);
            var label = UiFactory.Text("Label", rect, fontSize, SitePalette.Text, TextAlignmentOptions.Center, true);
            if (!capitals) label.fontStyle = FontStyles.Bold;
            UiFactory.Stretch(label.rectTransform, 8f);
            label.text = caption;

            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = fill;
            var colours = button.colors;
            colours.fadeDuration = 0.08f;
            button.colors = colours;
            var navigation = button.navigation;
            navigation.mode = Navigation.Mode.None;
            button.navigation = navigation;
            button.onClick.AddListener(() => onClick?.Invoke());
            rect.gameObject.AddComponent<ButtonFeedback>();

            var view = rect.gameObject.AddComponent<PopUpButton>();
            view.Button = button;
            view.Fill = fill;
            view.Border = border;
            view.Label = label;
            return view;
        }

        public void SetCaption(string text)
        {
            if (Label != null) Label.text = text;
        }

        /// <summary>
        /// Shows <paramref name="sprite"/> in the middle instead of the caption (null = the caption again). <paramref name="size"/> is
        /// the icon's height (it keeps its proportions).
        /// </summary>
        public void SetIcon(Sprite sprite, Color colour, float size)
        {
            if (sprite == null)
            {
                if (Icon != null) Icon.gameObject.SetActive(false);
                if (Label != null) Label.gameObject.SetActive(true);
                return;
            }
            if (Icon == null)
            {
                Icon = UiFactory.Image("Icon", transform, Color.white, sprite);
                Icon.preserveAspect = true;
                Icon.raycastTarget = false;
                var rect = Icon.rectTransform;
                rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.anchoredPosition = Vector2.zero;
            }
            Icon.gameObject.SetActive(true);
            Icon.sprite = sprite;
            Icon.color = colour;
            float width = sprite.rect.height > 0f ? size * sprite.rect.width / sprite.rect.height : size;
            Icon.rectTransform.sizeDelta = new Vector2(width, size);
            if (Label != null) Label.gameObject.SetActive(false);
        }

        /// <summary>Colours this button: <paramref name="fill"/> inside, <paramref name="border"/> round it, <paramref name="text"/> for the caption.</summary>
        public void Paint(PopUpButtonLook look, Color fill, Color border, Color text) => Paint(Button, Fill, Border, Label, look, fill, border, text);

        /// <summary>Colours any button built this way (see the class summary for why the fill stays white).</summary>
        public static void Paint(Button button, Image fillImage, Image borderImage, TMP_Text label, PopUpButtonLook look, Color fill, Color border, Color text)
        {
            if (button == null || look == null) return;
            if (fillImage != null)
            {
                fillImage.sprite = look.art != null ? look.art : RuntimeSprites.Rounded;
                fillImage.type = Image.Type.Sliced;
                fillImage.color = Color.white;
            }
            if (borderImage != null)
            {
                borderImage.enabled = look.showBorder;
                borderImage.color = border;
            }
            if (label != null) label.color = text;
            look.States(fill, out var hovered, out var down, out var disabled);
            var colours = button.colors;
            colours.normalColor = fill;
            colours.selectedColor = fill;
            colours.highlightedColor = hovered;
            colours.pressedColor = down;
            colours.disabledColor = disabled;
            colours.colorMultiplier = 1f;
            button.colors = colours;
        }
    }
}
