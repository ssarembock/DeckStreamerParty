using System;
using System.Collections.Generic;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Modal grid for choosing a viewer who isn't in chat (Shoutout, Grumpy Cat, Distracted Boyfriend...), or one of your
    /// cards (Remove a Viewer), or a viewer to add to the shop (Endless). Every copy is its own card, identical ones too
    /// (2026-11-30: they used to be grouped as one card with "x2"). Since 2026-11-27 they show as the shop's cards with no price or pile, tilting in 3D under the pointer
    /// (<see cref="OwnedCards"/>).
    /// </summary>
    public sealed class GuestPickerView : MonoBehaviour
    {
        [SerializeField] internal GameObject root;
        [SerializeField] internal TMP_Text titleLabel;
        [SerializeField] internal TMP_Text hintLabel;
        [SerializeField] internal RectTransform grid;
        [SerializeField] internal GuestCardView cardPrefab;
        [SerializeField] internal Button cancelButton;

        const float CardScale = 0.72f;
        /// <summary>The owned cards' width (their height follows the shop card's proportions).</summary>
        const float OwnedCardWidth = 190f;

        readonly List<GuestCardView> m_Cards = new List<GuestCardView>();
        readonly List<CollectionCard> m_Owned = new List<CollectionCard>();
        Action<int> m_OnPick;
        Action m_OnCancel;
        Func<GuestInstance, string> m_LockedNote;
        PlayerState m_State;
        TMP_Text m_CancelLabel;

        public bool IsOpen => root.activeSelf;

        /// <summary>
        /// The phase the picker was opened in (a stream's pickers in Party, Remove a Viewer in the shop). It closes when the
        /// season moves on to another phase, not on every update: a teammate's move doesn't close yours.
        /// </summary>
        public GamePhase OpenedPhase { get; private set; }
        /// <summary>A card in the picker was hovered (viewer id) or left (-1). Used for multiplayer presence.</summary>
        public event Action<int> CardHovered;

        /// <summary>The card showing this viewer (for presence highlights), or null.</summary>
        public RectTransform FindCard(int guestId)
        {
            foreach (var card in m_Owned)
                if (card != null && card.gameObject.activeSelf && card.GuestId == guestId) return card.AnimRoot;
            foreach (var card in m_Cards)
                if (card.gameObject.activeSelf && card.GuestId == guestId) return card.AnimRoot;
            return null;
        }

        void Awake()
        {
            cancelButton.onClick.AddListener(Cancel);
            m_CancelLabel = cancelButton.GetComponentInChildren<TMP_Text>(true);
            root.SetActive(false);
        }

        /// <summary>
        /// Opens the picker. <paramref name="onCancel"/> runs when the player backs out (Cancel button or Esc);
        /// <paramref name="keepOrder"/> shows the guests in the given order instead of sorted (Trophy viewers first, then by name).
        /// </summary>
        public void Open(string title, string hint, PlayerState s, IReadOnlyList<int> ids, Action<int> onPick,
            Action onCancel = null, string cancelLabel = null, bool keepOrder = false, Func<GuestInstance, string> lockedNote = null)
        {
            m_LockedNote = lockedNote;
            m_State = s;
            m_OnPick = onPick;
            m_OnCancel = onCancel;
            OpenedPhase = s != null ? s.Phase : GamePhase.Planning;
            titleLabel.text = title;
            hintLabel.text = hint;
            if (m_CancelLabel != null) m_CancelLabel.text = string.IsNullOrEmpty(cancelLabel) ? Loc.Get("common.cancel_esc") : cancelLabel;

            // One card per copy, identical copies included (each is a viewer you own).
            var guests = new List<GuestInstance>();
            foreach (var id in ids)
            {
                var g = s.Find(id);
                if (g != null) guests.Add(g);
            }

            if (!keepOrder)
            {
                guests.Sort((a, b) =>
                {
                    if (a.BaseInfo.IsDiamond != b.BaseInfo.IsDiamond) return a.BaseInfo.IsDiamond ? -1 : 1;
                    int byName = string.CompareOrdinal(a.BaseInfo.Name, b.BaseInfo.Name);
                    return byName != 0 ? byName : a.Id.CompareTo(b.Id);
                });
            }

            if (OwnedCards.Available) FillOwned(s, guests);
            else FillSmall(s, guests);

            root.SetActive(true);
            root.transform.SetAsLastSibling();
            UITween.PopIn(this, root.transform, 0.2f, 0f, 0.9f);
        }

        /// <summary>The shop's cards (2026-11-27).</summary>
        void FillOwned(PlayerState s, List<GuestInstance> guests)
        {
            foreach (var old in m_Cards) old.gameObject.SetActive(false);
            OwnedCards.DropStale(m_Owned);
            OwnedCards.FitGrid(grid, OwnedCardWidth);
            for (int i = 0; i < guests.Count; i++)
            {
                if (i >= m_Owned.Count)
                {
                    var made = CollectionCard.Create(grid);
                    if (made == null) break;
                    made.Clicked += card => PickId(card.GuestId);
                    made.Hovered += (card, on) => CardHovered?.Invoke(on ? card.GuestId : -1);
                    m_Owned.Add(made);
                }
                var owned = m_Owned[i];
                owned.transform.SetSiblingIndex(i);
                // A card that can't be picked (2026-12-08: Terminally Online in Remove a Viewer) shows greyed with a note.
                string note = m_LockedNote?.Invoke(guests[i]);
                bool locked = !string.IsNullOrEmpty(note);
                owned.Show(guests[i], s, false, !locked);
                owned.SetUnavailable(locked);
                owned.SetNote(note);
            }
            for (int i = guests.Count; i < m_Owned.Count; i++) m_Owned[i].gameObject.SetActive(false);
        }

        /// <summary>The older small cards (only while no shop card is known).</summary>
        void FillSmall(PlayerState s, List<GuestInstance> guests)
        {
            GuestCardView.FitGrid(grid, CardScale);
            for (int i = 0; i < guests.Count; i++)
            {
                if (i >= m_Cards.Count)
                {
                    var created = Instantiate(cardPrefab, grid);
                    created.Clicked += Pick;
                    created.Hovered += (c, on) => CardHovered?.Invoke(on ? c.GuestId : -1);
                    m_Cards.Add(created);
                }
                var card = m_Cards[i];
                card.gameObject.SetActive(true);
                card.ShowGuest(guests[i], s, false);
                card.SetCount(1);
                card.SetClickable(string.IsNullOrEmpty(m_LockedNote?.Invoke(guests[i])));
                card.SetHighlight(CardHighlight.None);
                card.SetScale(CardScale);
            }
            for (int i = guests.Count; i < m_Cards.Count; i++) m_Cards[i].gameObject.SetActive(false);
        }

        void Pick(GuestCardView card) => PickId(card.GuestId);

        void PickId(int id)
        {
            var guest = m_State?.Find(id);
            if (guest != null && m_LockedNote != null && !string.IsNullOrEmpty(m_LockedNote(guest))) return;
            var callback = m_OnPick;
            Close();
            callback?.Invoke(id);
        }

        /// <summary>The player backed out: runs the cancel callback, then closes.</summary>
        public void Cancel()
        {
            var callback = m_OnCancel;
            Close();
            callback?.Invoke();
        }

        /// <summary>Closes without running any callback.</summary>
        public void Close()
        {
            m_OnPick = null;
            m_OnCancel = null;
            m_LockedNote = null;
            m_State = null;
            root.SetActive(false);
        }
    }
}
