using System.Collections.Generic;

namespace DeckParty.Core
{
    /// <summary>
    /// A set of viewer types as 256 bits (every <see cref="GuestType"/> value fits, it's a byte): the custom character set
    /// travels in the lobby's match settings as this, so it costs 32 bytes however many viewers it holds.
    /// </summary>
    public struct GuestSetMask : System.IEquatable<GuestSetMask>
    {
        public ulong W0, W1, W2, W3;

        public bool IsEmpty => (W0 | W1 | W2 | W3) == 0;

        public bool Has(GuestType type)
        {
            int bit = (int)type;
            return (Word(bit >> 6) & (1UL << (bit & 63))) != 0;
        }

        public void Add(GuestType type)
        {
            int bit = (int)type;
            ulong flag = 1UL << (bit & 63);
            switch (bit >> 6)
            {
                case 0: W0 |= flag; break;
                case 1: W1 |= flag; break;
                case 2: W2 |= flag; break;
                default: W3 |= flag; break;
            }
        }

        ulong Word(int index) => index == 0 ? W0 : index == 1 ? W1 : index == 2 ? W2 : W3;

        public static GuestSetMask Of(IEnumerable<GuestType> types)
        {
            var mask = new GuestSetMask();
            if (types != null)
                foreach (var type in types) mask.Add(type);
            return mask;
        }

        /// <summary>The types in the mask, in enum order (sort them for display with <see cref="ScenarioCatalog.SortShop"/>).</summary>
        public List<GuestType> ToList()
        {
            var list = new List<GuestType>();
            for (int bit = 0; bit < 256; bit++)
                if ((Word(bit >> 6) & (1UL << (bit & 63))) != 0) list.Add((GuestType)bit);
            return list;
        }

        public bool Equals(GuestSetMask other) => W0 == other.W0 && W1 == other.W1 && W2 == other.W2 && W3 == other.W3;
        public override bool Equals(object obj) => obj is GuestSetMask other && Equals(other);
        public override int GetHashCode() => (W0 ^ (W1 * 31) ^ (W2 * 961) ^ (W3 * 29791)).GetHashCode();
    }

    /// <summary>
    /// The custom character set (2026-11-29): the viewers a player picks for the shop themselves. Loyal Fan and Fish are in
    /// every set (<see cref="ScenarioCatalog.AlwaysInShop"/>) and there's always at least <see cref="MinTrophies"/> Trophy
    /// viewer, so any set can be won. <see cref="Sanitise"/> makes any list follow those rules (a saved set from an older build,
    /// a set sent by a host).
    /// </summary>
    public static class CustomSets
    {
        /// <summary>The fewest Trophy viewers a custom set may have.</summary>
        public const int MinTrophies = 1;

        /// <summary>Every viewer a custom set can hold, in shop order (regular viewers by price, then Trophy viewers by price).</summary>
        public static List<GuestType> Choices()
        {
            var list = new List<GuestType>();
            foreach (var info in GuestCatalog.Roster)
                if (CanChoose(info.Type)) list.Add(info.Type);
            ScenarioCatalog.SortShop(list);
            return list;
        }

        /// <summary>A viewer that can be in a shop: in the roster and for sale (not a token, special or put-aside card).</summary>
        public static bool CanChoose(GuestType type) => GuestCatalog.InRoster(type) && GuestCatalog.Get(type).Purchasable;

        /// <summary>In every set, so it can't be switched off (Loyal Fan and Fish).</summary>
        public static bool IsLocked(GuestType type) => ScenarioCatalog.IsAlwaysInShop(type);

        public static bool IsTrophy(GuestType type) => GuestCatalog.Get(type).IsDiamond;

        public static int CountTrophies(IEnumerable<GuestType> types)
        {
            int count = 0;
            if (types != null)
                foreach (var type in types)
                    if (IsTrophy(type)) count++;
            return count;
        }

        /// <summary>Whether a set follows the rules as it is (enough Trophy viewers); the always-in viewers are added anyway.</summary>
        public static bool IsValid(IEnumerable<GuestType> types) => CountTrophies(types) >= MinTrophies;

        /// <summary>
        /// The set made playable: only viewers that can be in a shop, each once, Loyal Fan and Fish added, and (when it has no
        /// Trophy viewer) the cheapest one added, in shop order.
        /// </summary>
        public static List<GuestType> Sanitise(IEnumerable<GuestType> types)
        {
            var list = new List<GuestType>();
            if (types != null)
                foreach (var type in types)
                    if (CanChoose(type) && !list.Contains(type)) list.Add(type);
            foreach (var type in ScenarioCatalog.AlwaysInShop)
                if (CanChoose(type) && !list.Contains(type)) list.Add(type);
            if (CountTrophies(list) < MinTrophies)
            {
                foreach (var type in Choices())
                {
                    if (!IsTrophy(type) || list.Contains(type)) continue;
                    list.Add(type);
                    if (CountTrophies(list) >= MinTrophies) break;
                }
            }
            ScenarioCatalog.SortShop(list);
            return list;
        }

        /// <summary>The set a player starts from before they've made one: Going Live's viewers (a gentle set with one Trophy).</summary>
        public static List<GuestType> Default() => Sanitise(ScenarioCatalog.Get(0).FixedShop);

        /// <summary>
        /// A viewer the player can put on discount in their custom set (2026-12-30): any viewer a set can hold whose sale
        /// price would be lower (the same rate as Random Mix sales, <see cref="ShopDiscounts.Discount"/>). Loyal Fan and Fish
        /// can be discounted too: a custom set is the player's own choice.
        /// </summary>
        public static bool CanDiscount(GuestType type) => CanChoose(type) && ShopDiscounts.Discount(GuestCatalog.Get(type).Cost) > 0;

        /// <summary>
        /// The custom set made playable (<see cref="Sanitise(IEnumerable{GuestType})"/>), keeping only discounts on viewers that
        /// are in it and can be discounted, each once, in shop order.
        /// </summary>
        public static CustomSetChoice Sanitise(CustomSetChoice choice)
        {
            var viewers = Sanitise(choice?.Viewers);
            var discounted = new List<GuestType>();
            if (choice != null)
                foreach (var type in choice.Discounted)
                    if (viewers.Contains(type) && CanDiscount(type) && !discounted.Contains(type)) discounted.Add(type);
            ScenarioCatalog.SortShop(discounted);
            return new CustomSetChoice(viewers, discounted);
        }

        /// <summary>The starting custom set (<see cref="Default"/>) with nothing on discount.</summary>
        public static CustomSetChoice DefaultChoice() => new CustomSetChoice(Default());
    }

    /// <summary>
    /// A custom character set as the player made it (2026-12-30): its viewers and which of them are on discount for the whole
    /// game (the Custom Set pop-up's third click). The discounted viewers sell at the Random Mix sale price
    /// (<see cref="ShopDiscounts"/>) from the first shop to the last, for every player sharing the shop.
    /// </summary>
    public sealed class CustomSetChoice
    {
        /// <summary>The viewers in the set's shop.</summary>
        public readonly List<GuestType> Viewers = new List<GuestType>();
        /// <summary>The viewers on discount (all of them in <see cref="Viewers"/> once sanitised).</summary>
        public readonly List<GuestType> Discounted = new List<GuestType>();

        public CustomSetChoice() { }

        public CustomSetChoice(IEnumerable<GuestType> viewers, IEnumerable<GuestType> discounted = null)
        {
            if (viewers != null) Viewers.AddRange(viewers);
            if (discounted != null) Discounted.AddRange(discounted);
        }

        /// <summary>Viewers in the set.</summary>
        public int Count => Viewers.Count;

        public bool IsDiscounted(GuestType type) => Discounted.Contains(type);

        /// <summary>A copy with the same viewers and discounts (the pop-up edits a copy until the set is used).</summary>
        public CustomSetChoice Copy() => new CustomSetChoice(Viewers, Discounted);
    }
}
