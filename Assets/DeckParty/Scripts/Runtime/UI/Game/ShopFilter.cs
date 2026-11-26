using System;
using DeckParty.Core;

namespace DeckParty.UI
{
    /// <summary>What the shop filter (<see cref="ShopFilterView"/>) keeps on show (2026-11-21).</summary>
    public enum ShopFilterKind
    {
        /// <summary>Every viewer (the default).</summary>
        All = 0,
        /// <summary>Viewers in one community (<see cref="ShopFilter.Community"/>).</summary>
        Community = 1,
        /// <summary>Viewers that carry Deplatform Risk (the card's Risk badge).</summary>
        Risk = 2,
        /// <summary>Viewers that cancel Risk (the card's Shield badge).</summary>
        Shield = 3,
        /// <summary>Trophy viewers.</summary>
        Trophies = 4,
    }

    /// <summary>
    /// One shop filter: All, a community, Risk, Shield or Trophies. It reads the same facts as the shop cards' badges
    /// (<see cref="GuestInfo.Trouble"/>, <see cref="GuestInfo.CancelsTrouble"/>, <see cref="GuestInfo.IsDiamond"/>) and the
    /// communities from the Game Database, so what it keeps always matches what the cards show.
    /// </summary>
    public readonly struct ShopFilter : IEquatable<ShopFilter>
    {
        public readonly ShopFilterKind Kind;
        /// <summary>The community, when <see cref="Kind"/> is <see cref="ShopFilterKind.Community"/>.</summary>
        public readonly Community Community;

        public ShopFilter(ShopFilterKind kind, Community community = default)
        {
            Kind = kind;
            Community = kind == ShopFilterKind.Community ? community : default;
        }

        public static ShopFilter All => new ShopFilter(ShopFilterKind.All);
        public static ShopFilter Of(Community community) => new ShopFilter(ShopFilterKind.Community, community);

        public bool IsAll => Kind == ShopFilterKind.All;

        /// <summary>Whether the shop keeps this viewer on show.</summary>
        public bool Matches(GuestType type)
        {
            switch (Kind)
            {
                case ShopFilterKind.Community: return GuestCatalog.InCommunity(type, Community);
                case ShopFilterKind.Risk: return GuestCatalog.Get(type).Trouble;
                case ShopFilterKind.Shield: return GuestCatalog.Get(type).CancelsTrouble;
                case ShopFilterKind.Trophies: return GuestCatalog.Get(type).IsDiamond;
                default: return true;
            }
        }

        public bool Equals(ShopFilter other) => Kind == other.Kind && Community == other.Community;
        public override bool Equals(object obj) => obj is ShopFilter other && Equals(other);
        public override int GetHashCode() => ((int)Kind * 397) ^ (int)Community;
        public static bool operator ==(ShopFilter a, ShopFilter b) => a.Equals(b);
        public static bool operator !=(ShopFilter a, ShopFilter b) => !a.Equals(b);
    }
}
