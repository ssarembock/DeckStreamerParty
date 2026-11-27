using System;
using System.Collections.Generic;
using DeckParty.Core;
using TMPro;
using UnityEngine;

namespace DeckParty.UI
{
    /// <summary>
    /// After being deplatformed: pick which viewer gets a Temporary Ban (they sit out the next stream). Since 2026-11-27 the
    /// suspects show as the shop's cards with no price or pile, tilting in 3D under the pointer (<see cref="OwnedCards"/>).
    /// </summary>
    public sealed class RaidBlameView : MonoBehaviour
    {
        [SerializeField] internal TMP_Text titleLabel;
        [SerializeField] internal TMP_Text messageLabel;
        [SerializeField] internal RectTransform grid;
        [SerializeField] internal GuestCardView cardPrefab;

        const float CardScale = 0.8f;
        /// <summary>The owned cards' width (their height follows the shop card's proportions).</summary>
        const float OwnedCardWidth = 200f;

        public event Action<int> GuestChosen;

        readonly List<GuestCardView> m_Cards = new List<GuestCardView>();
        readonly List<CollectionCard> m_Owned = new List<CollectionCard>();

        /// <param name="watching">When watching someone else, who's choosing (cards aren't clickable). Null for your own party.</param>
        public void Render(PlayerState s, string watching = null)
        {
            titleLabel.text = Terms.Raid;
            messageLabel.text = watching != null
                ? Loc.Get("ban.message") + "\n" + watching
                : Loc.Get("ban.message") + "\n" + Loc.Get("ban.choose");
            if (OwnedCards.Available)
            {
                RenderOwned(s, watching == null);
                return;
            }
            GuestCardView.FitGrid(grid, CardScale);

            for (int i = 0; i < s.RaidSuspects.Count; i++)
            {
                if (i >= m_Cards.Count)
                {
                    var created = Instantiate(cardPrefab, grid);
                    created.Clicked += card => GuestChosen?.Invoke(card.GuestId);
                    m_Cards.Add(created);
                }
                var view = m_Cards[i];
                var g = s.Find(s.RaidSuspects[i]);
                view.gameObject.SetActive(g != null);
                if (g == null) continue;
                view.ShowGuest(g, s, false);
                view.SetClickable(watching == null);
                view.SetHighlight(g.Info.Trouble ? CardHighlight.Selectable : CardHighlight.None);
                view.SetScale(CardScale);
            }
            for (int i = s.RaidSuspects.Count; i < m_Cards.Count; i++) m_Cards[i].gameObject.SetActive(false);
        }

        /// <summary>The suspects as the shop's cards (2026-11-27). Click one to ban it (on your own stream).</summary>
        void RenderOwned(PlayerState s, bool clickable)
        {
            foreach (var old in m_Cards) old.gameObject.SetActive(false);
            OwnedCards.DropStale(m_Owned);
            OwnedCards.FitGrid(grid, OwnedCardWidth);
            int shown = 0;
            for (int i = 0; i < s.RaidSuspects.Count; i++)
            {
                var g = s.Find(s.RaidSuspects[i]);
                if (g == null) continue;
                if (shown >= m_Owned.Count)
                {
                    var made = CollectionCard.Create(grid);
                    if (made == null) return;
                    made.Clicked += card => GuestChosen?.Invoke(card.GuestId);
                    m_Owned.Add(made);
                }
                var owned = m_Owned[shown++];
                owned.transform.SetSiblingIndex(shown - 1);
                owned.Show(g, s, false, clickable);
                owned.SetUnavailable(false);
            }
            for (int i = shown; i < m_Owned.Count; i++) m_Owned[i].gameObject.SetActive(false);
        }
    }
}
