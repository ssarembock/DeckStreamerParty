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
                view.SetClickable(watching == null && PartyEngine.CanBeBanned(s, g.Id));
                view.SetHighlight(PartyEngine.CarriesRisk(g) ? CardHighlight.Selectable : CardHighlight.None);
                view.SetScale(CardScale);
            }
            for (int i = s.RaidSuspects.Count; i < m_Cards.Count; i++) m_Cards[i].gameObject.SetActive(false);
        }

        /// <summary>
        /// The suspects as the shop's cards (2026-11-27). Click one to ban it (on your own stream). Teams (2026-11-30): each
        /// player's viewers in their own column, their name on top, as in the Audience.
        /// </summary>
        void RenderOwned(PlayerState s, bool clickable)
        {
            foreach (var old in m_Cards) old.gameObject.SetActive(false);
            var suspects = new List<GuestInstance>();
            foreach (var id in s.RaidSuspects)
            {
                var g = s.Find(id);
                if (g != null) suspects.Add(g);
            }

            bool split = s.IsTeam && Columns.SetTeam(true);
            if (!s.IsTeam) Columns.SetTeam(false);
            if (!split)
            {
                Fill(grid, m_Owned, suspects, s, clickable);
                return;
            }
            var left = suspects.FindAll(g => g.Owner == 0);
            var right = suspects.FindAll(g => g.Owner != 0);
            Fill(grid, m_Owned, left, s, clickable);
            Fill(Columns.Right, m_Owned2, right, s, clickable);
            for (int member = 0; member < 2; member++)
            {
                string name = MemberName != null ? MemberName(member) : null;
                if (string.IsNullOrEmpty(name)) name = Loc.Get("couch.player", "number", member + 1);
                int count = member == 0 ? left.Count : right.Count;
                Columns.Head(member).text = $"<b>{name}</b>  <size=75%>{Loc.Get("audience.count", "count", count)}</size>";
            }
        }

        /// <summary>One column's cards (the whole grid when not a team).</summary>
        void Fill(RectTransform target, List<CollectionCard> cards, List<GuestInstance> guests, PlayerState s, bool clickable)
        {
            OwnedCards.DropStale(cards);
            OwnedCards.FitGrid(target, OwnedCardWidth);
            int shown = 0;
            foreach (var g in guests)
            {
                if (shown >= cards.Count)
                {
                    var made = CollectionCard.Create(target);
                    if (made == null) return;
                    made.Clicked += card => GuestChosen?.Invoke(card.GuestId);
                    cards.Add(made);
                }
                var owned = cards[shown++];
                owned.transform.SetSiblingIndex(shown - 1);
                // Terminally Online (2026-12-08) is shown, greyed out with a note, but can't take the ban.
                bool banned = PartyEngine.CanBeBanned(s, g.Id);
                owned.Show(g, s, false, clickable && banned);
                owned.SetUnavailable(!banned);
                owned.SetNote(banned ? null : Loc.Get("card.cant_ban"));
            }
            for (int i = shown; i < cards.Count; i++) cards[i].gameObject.SetActive(false);
        }

        /// <summary>
        /// The shown cards whose viewer passes <paramref name="match"/> (by guest id), for the tutorial's rings around the
        /// viewers it asks you to ban (2026-12-07).
        /// </summary>
        public List<RectTransform> FindCards(Predicate<int> match)
        {
            var list = new List<RectTransform>();
            if (match == null) return list;
            foreach (var card in m_Owned)
                if (card != null && card.gameObject.activeInHierarchy && match(card.GuestId)) list.Add(card.transform as RectTransform);
            foreach (var card in m_Owned2)
                if (card != null && card.gameObject.activeInHierarchy && match(card.GuestId)) list.Add(card.transform as RectTransform);
            foreach (var card in m_Cards)
                if (card != null && card.gameObject.activeInHierarchy && match(card.GuestId)) list.Add(card.transform as RectTransform);
            return list;
        }

        // ------------------------------------------------------------------ teams (2026-11-30)

        /// <summary>Teams: a player's name for their column (0 = left, 1 = right), set by the game screen.</summary>
        public Func<int, string> MemberName;

        readonly List<CollectionCard> m_Owned2 = new List<CollectionCard>();
        TeamColumns m_Columns;

        /// <summary>The two columns (made the first time a team is deplatformed); the names take the message's colour.</summary>
        TeamColumns Columns => m_Columns ?? (m_Columns = new TeamColumns(grid, messageLabel.font,
            _ => messageLabel.color, _ => new Color(messageLabel.color.r, messageLabel.color.g, messageLabel.color.b, 0.3f)));
    }
}
