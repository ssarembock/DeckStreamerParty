using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// The viewer cards shown outside the shop (2026-11-27): the Audience, the viewer pickers (Remove a Viewer, Shoutout,
    /// Absolutely Not, New Attraction, Add a Viewer to the Shop), the Temporary Ban picker, the waiting viewer and the hidden
    /// auction's prize. They're the shop's card (your own from UI Skin > Shop > Card Prefab, or the built-in one) with the
    /// price, the pile and the copies left hidden (<see cref="ShopItemView.BindOwned"/>), and they tilt in 3D under the
    /// pointer (<see cref="CardTilt3D"/>). <see cref="CollectionCard"/> is one of them.
    /// </summary>
    public static class OwnedCards
    {
        /// <summary>The built-in shop card (the game screen registers the shop's prefab as it starts).</summary>
        public static ShopItemView BuiltInPrefab;

        /// <summary>The built-in card's height for its width (the shop's tile aspect).</summary>
        public static float BuiltInAspect = 1.36f;

        /// <summary>The card in use: yours from UI Skin > Shop, or the built-in one (null before the game screen registers it).</summary>
        public static GameObject Source
        {
            get
            {
                var look = ShopLook.Current;
                if (look != null && look.cardPrefab != null) return look.cardPrefab;
                return BuiltInPrefab != null ? BuiltInPrefab.gameObject : null;
            }
        }

        public static bool Available => Source != null;

        public static bool IsBuiltIn(GameObject source) => BuiltInPrefab != null && source == BuiltInPrefab.gameObject;

        /// <summary>Height for width, as in the shop: UI Skin > Shop's card aspect, your card's own proportions, or the built-in tile's.</summary>
        public static float Aspect
        {
            get
            {
                var look = ShopLook.Current;
                if (look != null && look.cardAspect > 0f) return look.cardAspect;
                var source = Source;
                if (source != null && !IsBuiltIn(source))
                {
                    var design = ShopCardFit.DesignSize(source);
                    return design.y / Mathf.Max(1f, design.x);
                }
                return BuiltInAspect;
            }
        }

        /// <summary>A card's size at this width (its height from <see cref="Aspect"/>).</summary>
        public static Vector2 Size(float width) => new Vector2(width, Mathf.Round(width * Aspect));

        /// <summary>
        /// Sizes a grid's cells for owned cards this wide, with room between them for a hovered card to tilt and grow.
        /// </summary>
        public static void FitGrid(RectTransform grid, float width, float minSpacing = 26f)
        {
            if (grid == null || !grid.TryGetComponent<GridLayoutGroup>(out var layout)) return;
            layout.cellSize = Size(width);
            var spacing = layout.spacing;
            if (spacing.x < minSpacing || spacing.y < minSpacing) layout.spacing = new Vector2(Mathf.Max(spacing.x, minSpacing), Mathf.Max(spacing.y, minSpacing));
            var padding = layout.padding;
            int pad = Mathf.RoundToInt(minSpacing * 0.6f);
            if (padding.left < pad || padding.top < pad)
                layout.padding = new RectOffset(Mathf.Max(padding.left, pad), Mathf.Max(padding.right, pad), Mathf.Max(padding.top, pad), Mathf.Max(padding.bottom, pad));
        }

        /// <summary>
        /// Throws away cards made from a different prefab than the one in use (UI Skin > Shop's card changed), so the next
        /// fill makes new ones. Returns true when any went.
        /// </summary>
        public static bool DropStale(List<CollectionCard> cards)
        {
            var source = Source;
            bool dropped = false;
            for (int i = cards.Count - 1; i >= 0; i--)
            {
                if (cards[i] != null && cards[i].Source == source) continue;
                if (cards[i] != null)
                {
                    cards[i].gameObject.SetActive(false);
                    Object.Destroy(cards[i].gameObject);
                }
                cards.RemoveAt(i);
                dropped = true;
            }
            return dropped;
        }
    }
}
