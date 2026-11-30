using System;
using DeckParty.Core;
using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// One owned viewer card outside the shop (2026-11-27; see <see cref="OwnedCards"/>): a holder (a grid cell) with the
    /// shop's card inside, bound to a viewer someone owns, with no price or pile, and the 3D hover tilt. Click it to pick it
    /// when the panel lets you choose.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class CollectionCard : MonoBehaviour
    {
        /// <summary>The shop card inside.</summary>
        public ShopItemView Item { get; private set; }

        /// <summary>The prefab it was made from (to notice when UI Skin > Shop's card changes).</summary>
        public GameObject Source { get; private set; }

        /// <summary>The owned viewer shown (-1 = none).</summary>
        public int GuestId { get; private set; } = -1;

        public GuestType Type => Item != null ? Item.Type : default;

        public RectTransform Rect => (RectTransform)transform;

        /// <summary>What highlights and effects point at (the card).</summary>
        public RectTransform AnimRoot => Item != null ? Item.AnimRoot : Rect;

        public event Action<CollectionCard> Clicked;
        public event Action<CollectionCard, bool> Hovered;

        CardTilt3D m_Tilt;

        /// <summary>A new card in <paramref name="parent"/> (a grid, or any rect: it fills it). Null before a card prefab is known.</summary>
        public static CollectionCard Create(Transform parent, string name = "Card")
        {
            var source = OwnedCards.Source;
            if (source == null || parent == null) return null;
            var holder = new GameObject(name, typeof(RectTransform));
            holder.layer = parent.gameObject.layer;
            holder.transform.SetParent(parent, false);
            var card = holder.AddComponent<CollectionCard>();
            card.Build(source);
            return card;
        }

        void Build(GameObject source)
        {
            Source = source;
            ShopItemView item;
            if (OwnedCards.IsBuiltIn(source))
            {
                item = Instantiate(OwnedCards.BuiltInPrefab, transform, false);
                var rect = (RectTransform)item.transform;
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                rect.localScale = Vector3.one;
            }
            else
            {
                // Your own card keeps the size you designed it at, scaled to fit the cell (like in the shop).
                item = gameObject.AddComponent<ShopCardFit>().Spawn(source);
            }
            Item = item;
            item.BuyClicked += _ => Clicked?.Invoke(this);
            item.Hovered += (_, on) => Hovered?.Invoke(this, on);

            m_Tilt = item.gameObject.AddComponent<CardTilt3D>();
            // The whole cell grows, so the card's own hover feedback (and its punch when clicked) isn't fought over.
            m_Tilt.liftTarget = Rect;
            ApplyLook();
        }

        void OnEnable() => UISkin.SkinChanged += ApplyLook;

        void OnDisable() => UISkin.SkinChanged -= ApplyLook;

        /// <summary>UI Skin > Shop's tilt settings.</summary>
        void ApplyLook()
        {
            if (m_Tilt == null) return;
            var look = ShopLook.Current;
            if (look == null) return;
            m_Tilt.maxTilt = look.ownedCardTilt;
            m_Tilt.perspective = look.ownedCardPerspective > 0f ? look.ownedCardPerspective : 2.4f;
            m_Tilt.lift = look.ownedCardLift > 0f ? look.ownedCardLift : 1.05f;
        }

        /// <param name="live">The copy is in chat now (its hover pop-up says what it scores this stream).</param>
        /// <param name="clickable">The panel lets you pick it.</param>
        /// <param name="count">Identical copies grouped on this card ("x2"), or 1.</param>
        public void Show(GuestInstance guest, PlayerState state, bool live, bool clickable, int count = 1)
        {
            if (guest == null || Item == null) return;
            GuestId = guest.Id;
            gameObject.SetActive(true);
            Item.BindOwned(guest, state, live, clickable, count);
            if (m_Tilt != null) m_Tilt.Refresh();
            ApplyLook();
        }

        /// <summary>Greys the card out: not available right now (banned, gone this stream).</summary>
        public void SetUnavailable(bool unavailable)
        {
            if (Item != null) Item.SetUnavailable(unavailable);
        }

        /// <summary>
        /// A viewer card from the catalogue, not one someone owns (2026-11-29: the character set screen and the Custom Set
        /// pop-up): the card's face, its hover pop-up, no price or pile.
        /// </summary>
        public void ShowType(GuestType type, bool clickable)
        {
            if (Item == null) return;
            GuestId = -1;
            gameObject.SetActive(true);
            Item.BindCatalogue(type, clickable);
            if (m_Tilt != null) m_Tilt.Refresh();
            ApplyLook();
        }
    }
}
