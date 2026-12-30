using System;
using System.Collections.Generic;

namespace DeckParty.Core
{
    /// <summary>
    /// Random Mix sales (2026-12-29): when a Random Mix shop is made, half the time one to three of its viewer cards go on sale
    /// for the whole game, 30% off (rounded down, at least 1 Cash off). Out of 100 shops: 50 have no sale, 39 one card on sale,
    /// 10 two and 1 three. The sale is rolled from the shop's own seed, so in a match (online, couch, Versus the AI) every player
    /// shares the same sale on the same shared shop, and it's kept in the season (<see cref="PlayerState.Discounted"/>), so
    /// saves and the host's snapshots carry it.
    /// <para>Loyal Fan and Fish (in every shop) never go on sale: the sale is one of the Random Mix's own picks, so it changes
    /// what's worth building around. Trophy viewers can be picked like any other card.</para>
    /// </summary>
    public static class ShopDiscounts
    {
        /// <summary>How much a card on sale is reduced, in percent of its price (rounded down).</summary>
        public const int Percent = 30;
        /// <summary>A card on sale is always at least this much cheaper (a 2-Cash card costs 1).</summary>
        public const int MinimumDiscount = 1;
        /// <summary>The most cards one shop can have on sale.</summary>
        public const int MaxCards = 3;

        // Chances out of 100 that a shop has exactly this many cards on sale (the rest, 50, have none).
        public const int OneCardChance = 39;
        public const int TwoCardsChance = 10;
        public const int ThreeCardsChance = 1;

        /// <summary>Salt for the sale's roll, so it doesn't follow the same draws as the shop's picks.</summary>
        const uint Salt = 0x5A1Eu;

        /// <summary>
        /// Testing aid: 1 to 3 = every new Random Mix game puts exactly this many cards on sale; 0 = the normal chances. Set by
        /// the editor menu Deck Party > Testing > Random Mix Sales (on the host online), kept until cancelled there.
        /// </summary>
        public static int ForcedCount;

        /// <summary>Whether this character set's shops can have a sale: the random set (Random Mix) only.</summary>
        public static bool AppliesTo(int scenarioId) => ScenarioCatalog.Exists(scenarioId) && ScenarioCatalog.Get(scenarioId).IsRandom;

        /// <summary>How much cheaper a card of this price is on sale: 30% rounded down, at least 1 (0 for a card that costs 1 or less).</summary>
        public static int Discount(int price) => price <= MinimumDiscount ? 0 : Math.Max(MinimumDiscount, price * Percent / 100);

        /// <summary>What a card of this price costs on sale (never below 1).</summary>
        public static int SalePrice(int price) => price - Discount(price);

        /// <summary>Whether a card can be the one on sale: one of the set's own picks (not Loyal Fan / Fish) that costs more than 1.</summary>
        public static bool CanGoOnSale(GuestType type)
        {
            if (!GuestCatalog.IsValid(type) || ScenarioCatalog.IsAlwaysInShop(type)) return false;
            var info = GuestCatalog.Get(type);
            return info.Purchasable && Discount(info.Cost) > 0;
        }

        /// <summary>How many cards go on sale for a roll from 0 to 99 (50 / 39 / 10 / 1 chances of 0 / 1 / 2 / 3).</summary>
        public static int CountForRoll(int roll)
        {
            int none = 100 - OneCardChance - TwoCardsChance - ThreeCardsChance;
            if (roll < none) return 0;
            if (roll < none + OneCardChance) return 1;
            if (roll < none + OneCardChance + TwoCardsChance) return 2;
            return Math.Min(3, MaxCards);
        }

        /// <summary>
        /// The cards on sale in this shop for the whole game (empty half the time), picked from <paramref name="shop"/> with the
        /// shop's seed. The same shop and seed always give the same sale.
        /// </summary>
        public static List<GuestType> Roll(IReadOnlyList<GuestType> shop, uint seed)
        {
            var sale = new List<GuestType>();
            if (shop == null) return sale;
            ulong rng = DeterministicRandom.Seed(DeterministicRandom.Derive(seed, Salt));
            int count = CountForRoll(DeterministicRandom.Range(ref rng, 100));
            if (ForcedCount > 0) count = Math.Min(ForcedCount, MaxCards);
            if (count <= 0) return sale;

            var candidates = new List<GuestType>();
            foreach (var type in shop)
                if (CanGoOnSale(type) && !candidates.Contains(type)) candidates.Add(type);
            for (int i = 0; i < count && candidates.Count > 0; i++)
            {
                int index = DeterministicRandom.Range(ref rng, candidates.Count);
                sale.Add(candidates[index]);
                candidates.RemoveAt(index);
            }
            return sale;
        }
    }
}
