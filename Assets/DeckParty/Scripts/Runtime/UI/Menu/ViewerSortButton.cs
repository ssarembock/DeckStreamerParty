using System;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// How to Play > Viewers: a small icon-only button at the top right, level with the filter (2026-12-08). Each click goes
    /// to the next order: price high to low, price low to high, then back to the game's own order. The icon is three bars
    /// (longest on top = high to low, flipped = low to high) with the Cash icon in its corner; the words are in the tooltip
    /// only. Built at runtime by <see cref="HowToPlayScreen"/>; its colours follow the filter's Site Colours panel.
    /// </summary>
    public sealed class ViewerSortButton : MonoBehaviour
    {
        public enum Order { Default, PriceHighToLow, PriceLowToHigh }

        const float BorderPixelsPerUnit = 1.4f;

        public Order Current { get; private set; } = Order.Default;

        /// <summary>The order changed (the list sorts itself again).</summary>
        public event Action<Order> Changed;

        Image m_Fill;
        Image m_Border;
        Image m_Bars;
        Image m_Cash;
        TooltipTrigger m_Tooltip;
        bool m_Built;

        /// <summary>Makes the button under <paramref name="parent"/>, top right, <paramref name="size"/> square, centred in a band <paramref name="band"/> tall.</summary>
        public static ViewerSortButton Create(RectTransform parent, float size, float band)
        {
            var rect = UiFactory.Rect("PriceSort", parent);
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            var view = rect.gameObject.AddComponent<ViewerSortButton>();
            rect.gameObject.AddComponent<SiteAreaTag>();
            view.Build();
            view.Fit(size, band);
            return view;
        }

        /// <summary>The filter's bar height: the button stays square and level with it.</summary>
        public void Fit(float size, float band)
        {
            var rect = (RectTransform)transform;
            size = Mathf.Max(24f, Mathf.Min(size, band));
            rect.sizeDelta = new Vector2(size, size);
            rect.anchoredPosition = new Vector2(0f, -(band - size) * 0.5f);
            if (!m_Built) return;
            float bars = size * 0.56f;
            UiFactory.Place(m_Bars.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-bars * 0.5f - size * 0.06f, -bars * 0.5f), new Vector2(bars * 0.5f - size * 0.06f, bars * 0.5f));
            float cash = size * 0.36f;
            UiFactory.Place(m_Cash.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-cash - size * 0.1f, size * 0.1f), new Vector2(-size * 0.1f, size * 0.1f + cash));
        }

        void Build()
        {
            if (m_Built) return;
            var rect = (RectTransform)transform;
            m_Fill = UiFactory.Image("Fill", rect, Color.white, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(m_Fill.rectTransform);
            m_Fill.raycastTarget = true;
            m_Border = UiFactory.Image("Border", rect, Color.black, RuntimeSprites.RoundedFrame, true);
            m_Border.pixelsPerUnitMultiplier = BorderPixelsPerUnit;
            m_Border.raycastTarget = false;
            UiFactory.Stretch(m_Border.rectTransform);
            m_Bars = UiFactory.Image("Bars", rect, Color.black, RuntimeSprites.SortBars);
            m_Bars.preserveAspect = true;
            m_Bars.raycastTarget = false;
            m_Cash = UiFactory.Image("Cash", rect, Color.white);
            m_Cash.preserveAspect = true;
            m_Cash.raycastTarget = false;

            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = m_Fill;
            button.transition = Selectable.Transition.ColorTint;
            var colours = button.colors;
            colours.highlightedColor = new Color(0.92f, 0.92f, 0.92f, 1f);
            colours.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            colours.selectedColor = Color.white;
            button.colors = colours;
            button.onClick.AddListener(Next);
            m_Tooltip = rect.gameObject.AddComponent<TooltipTrigger>();
            m_Built = true;
            Paint();
        }

        void OnEnable()
        {
            UISkin.SkinChanged -= Paint;
            UISkin.SkinChanged += Paint;
            Loc.Changed -= Paint;
            Loc.Changed += Paint;
            Paint();
        }

        void OnDisable()
        {
            UISkin.SkinChanged -= Paint;
            Loc.Changed -= Paint;
        }

        void Next()
        {
            Current = Current == Order.Default ? Order.PriceHighToLow : Current == Order.PriceHighToLow ? Order.PriceLowToHigh : Order.Default;
            AudioService.Play(Sfx.Click, 0.6f);
            Paint();
            Changed?.Invoke(Current);
        }

        /// <summary>Colours from the panel's Site Colours (the area tag on this button), the icon for the order, the tooltip.</summary>
        public void Paint()
        {
            if (!m_Built || this == null) return;
            var text = SiteColours.Get(SiteColourRole.Text, transform);
            m_Fill.color = SiteColours.Get(SiteColourRole.PanelFill, transform);
            // Sorted: the site accent on the border, like the filter in use.
            m_Border.color = Current == Order.Default ? SiteColours.Get(SiteColourRole.PanelBorder, transform) : SiteTheme.Accent;
            m_Bars.color = Current == Order.Default ? new Color(text.r, text.g, text.b, text.a * 0.45f) : text;
            m_Bars.rectTransform.localScale = new Vector3(1f, Current == Order.PriceLowToHigh ? -1f : 1f, 1f);

            var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
            var cash = skin != null ? skin.GetSprite(SkinSlot.IconCash) : null;
            m_Cash.gameObject.SetActive(cash != null);
            if (cash != null)
            {
                m_Cash.sprite = cash;
                m_Cash.color = GameIcons.SlotTint(SkinSlot.IconCash, text);
                if (Current == Order.Default) m_Cash.color = new Color(m_Cash.color.r, m_Cash.color.g, m_Cash.color.b, m_Cash.color.a * 0.6f);
            }

            string state = Current == Order.PriceHighToLow ? Loc.Get("howto.sort_high")
                : Current == Order.PriceLowToHigh ? Loc.Get("howto.sort_low")
                : Loc.Get("howto.sort_default");
            if (m_Tooltip != null) m_Tooltip.Text = TipText.Titled(Loc.Get("howto.sort_title"), state).Line(Loc.Get("howto.sort_tip"));
        }
    }
}
