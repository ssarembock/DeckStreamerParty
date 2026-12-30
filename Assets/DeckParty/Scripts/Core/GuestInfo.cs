namespace DeckParty.Core
{
    /// <summary>
    /// Immutable rule data for one guest type. Presentation (sprites, colours, renames) lives in the
    /// Unity-side GameDatabase so the rules stay identical on every peer.
    /// </summary>
    public sealed class GuestInfo
    {
        public readonly GuestType Type;
        public readonly string Name;

        /// <summary>
        /// The price in Cash. Since 2026-12-08 the shop's cards are priced by <see cref="GuestPricing"/> (PricingModel.md);
        /// the rest keep <see cref="PrintedCost"/>.
        /// </summary>
        public int Cost => GuestPricing.Price(Type);

        /// <summary>The price typed in the catalogue: used by put-aside, starting-only and special cards (the model prices the rest).</summary>
        public readonly int PrintedCost;

        public readonly bool Purchasable;
        public readonly bool IsDiamond;
        public readonly GuestCategory Category;
        public readonly int Cash;
        public readonly int Influence;
        public readonly bool Trouble;
        public readonly bool CancelsTrouble;
        public readonly int Brings;
        /// <summary>House spaces this guest takes up (Big Chungus takes 3).</summary>
        public readonly int Size;
        /// <summary>The action printed on the card itself (None for most viewers). <see cref="Ability"/> adds the community's.</summary>
        public readonly AbilityKind OwnAbility;
        readonly string m_OwnAbilityName;
        public readonly string Description;

        /// <summary>
        /// The viewer's action: the card's own, or else the one its community gives (2026-11-18: every Boomer without an
        /// action of its own has Early Retirement, <see cref="GuestCatalog.CommunityAbility"/>). Read live, so a Game
        /// Database community edit changes it.
        /// </summary>
        public AbilityKind Ability => OwnAbility != AbilityKind.None ? OwnAbility : GuestCatalog.CommunityAbility(Type);

        /// <summary>Whether <see cref="Ability"/> comes from the viewer's community rather than the card (Early Retirement).</summary>
        public bool HasCommunityAbility => OwnAbility == AbilityKind.None && Ability != AbilityKind.None;

        /// <summary>The action's English name (players see char.&lt;type&gt;.action, or ability.&lt;kind&gt;.name for a community's action).</summary>
        public string AbilityName => HasCommunityAbility ? GuestCatalog.CommunityAbilityName(Ability) : m_OwnAbilityName;

        public GuestInfo(
            GuestType type,
            string name,
            int cost,
            GuestCategory category,
            string description,
            int cash = 0,
            int influence = 0,
            bool trouble = false,
            bool diamond = false,
            bool cancels = false,
            int brings = 0,
            int size = 1,
            AbilityKind ability = AbilityKind.None,
            string abilityName = null,
            bool purchasable = true,
            int maxCopies = 0,
            bool unlimitedStock = false,
            bool onePerShop = false,
            int growthPerPurchase = 0,
            int stockPerPlayer = 0,
            int shopCooldown = 0)
        {
            Type = type;
            Name = name;
            PrintedCost = cost;
            Category = category;
            Description = description;
            Cash = cash;
            Influence = influence;
            Trouble = trouble;
            IsDiamond = diamond;
            CancelsTrouble = cancels;
            Brings = brings;
            Size = size < 1 ? 1 : size;
            OwnAbility = ability;
            m_OwnAbilityName = abilityName ?? ability.ToString();
            Purchasable = purchasable;
            m_MaxCopies = maxCopies;
            UnlimitedStock = unlimitedStock;
            OnePerShop = onePerShop;
            GrowthPerPurchase = growthPerPurchase;
            StockPerPlayer = stockPerPlayer < 0 ? 0 : stockPerPlayer;
            ShopCooldown = onePerShop && shopCooldown > 0 ? shopCooldown : 0;
        }

        // 0 = the standard stack (GameRules.MaxCopiesPerGuest). Group-scoring cards (Dancing Jen, Crypto Enthusiast)
        // have 5, so the top step of their table (25) can be reached; Loyal Fan and Fish count their starting copies too.
        readonly int m_MaxCopies;

        /// <summary>The shop never runs out of this card (nothing uses it since 2026-11-29: the Power User has a stack per player now).</summary>
        public readonly bool UnlimitedStock;

        /// <summary>
        /// The card's own single-player stack (the Power User since 2026-11-29: 4; it used to be unlimited). Like every stack
        /// it gains <see cref="GameRules.StockPerExtraPlayer"/> per other player (2026-12-30; it was this many per player).
        /// 0 = the standard stack.
        /// </summary>
        public readonly int StockPerPlayer;

        /// <summary>Each player may buy one copy per visit to the shop (the Power User).</summary>
        public readonly bool OnePerShop;

        /// <summary>
        /// One-per-shop cards: the visits to the shop a player has to skip after buying one before they can buy the next
        /// (2026-12-30, the Power User: 1, so a copy bought in one shop means none in the next and another in the one after).
        /// 0 = the next shop already sells them another.
        /// </summary>
        public readonly int ShopCooldown;

        /// <summary>
        /// How many stream starts a purchase blocks the card for this player: the rest of this visit to the shop plus
        /// <see cref="ShopCooldown"/> more (0 for cards that aren't one per shop).
        /// </summary>
        public int ShopsBlockedAfterPurchase => OnePerShop ? 1 + ShopCooldown : 0;

        /// <summary>
        /// Every copy bought before (by anyone in the match) adds this much Cash and Influence to the next copy, for good
        /// (the Power User: +1 / +1). Stored on the copy as its permanent bonus.
        /// </summary>
        public readonly int GrowthPerPurchase;

        public bool HasAbility => Ability != AbilityKind.None;

        /// <summary>
        /// The size of a single player's stack, counting the starting copies (Trophies and unlimited cards: no limit). Since
        /// 2026-11-26 nobody has a copy limit of their own: this only sizes the shared stack (<see cref="ShopStockFor"/>).
        /// </summary>
        public int MaxCopies => IsDiamond || UnlimitedStock ? int.MaxValue : StockPerPlayer > 0 ? StockPerPlayer : m_MaxCopies > 0 ? m_MaxCopies : GameRules.MaxCopiesPerGuest;

        /// <summary>
        /// Copies of this card in the shop for the whole match, shared by every player (2026-12-30, user request): the
        /// single-player stack (<see cref="MaxCopies"/> minus the <paramref name="startingCopies"/> each player starts with,
        /// which don't come out of the shop: 4 for most cards, 5 for Dancing Jen and the Crypto Bro) plus
        /// <see cref="GameRules.StockPerExtraPlayer"/> for each other player, the AI of Versus the AI included. Whoever buys
        /// first gets them: a stack that runs out for one player has run out for everyone (2026-11-26).
        /// </summary>
        public int ShopStockFor(int players, int startingCopies = 0)
        {
            if (IsDiamond || UnlimitedStock) return int.MaxValue;
            int alone = StockPerPlayer > 0 ? StockPerPlayer : System.Math.Max(0, MaxCopies - startingCopies);
            return alone + GameRules.ExtraStock(players);
        }

        public TargetMode Target => TargetFor(Ability);

        public ActionCategory ActionCategory => CategoryOf(Ability);

        public string[] Options => OptionsFor(Ability);

        public static TargetMode TargetFor(AbilityKind kind)
        {
            switch (kind)
            {
                case AbilityKind.Fetch: return TargetMode.WaitingGuest;
                case AbilityKind.Inspect: return TargetMode.Inspect;
                case AbilityKind.Boot:
                case AbilityKind.Convert:
                case AbilityKind.Immunity:
                case AbilityKind.Style: return TargetMode.AnyAttendee;
                case AbilityKind.Troll:
                case AbilityKind.PlayOff:
                case AbilityKind.Mog:
                case AbilityKind.Arson:
                case AbilityKind.Strike:
                case AbilityKind.Refund:
                case AbilityKind.Rickroll:
                case AbilityKind.Photograph:
                case AbilityKind.CopyPaste: return TargetMode.OtherAttendee;
                case AbilityKind.SwapOrder:
                case AbilityKind.Pirouette:
                case AbilityKind.Drake: return TargetMode.TwoAttendees;
                case AbilityKind.Bombard: return TargetMode.UpToThree;
                case AbilityKind.BootPair: return TargetMode.AdjacentPair;
                default: return TargetMode.None;
            }
        }

        public static ActionCategory CategoryOf(AbilityKind kind)
        {
            switch (kind)
            {
                case AbilityKind.Fetch: return ActionCategory.Recruit;
                case AbilityKind.Boot:
                case AbilityKind.Troll:
                case AbilityKind.PlayOff:
                case AbilityKind.Strike:
                case AbilityKind.Bombard:
                case AbilityKind.Refund:
                case AbilityKind.BootPair: return ActionCategory.Remove;
                case AbilityKind.Mood:
                case AbilityKind.Mog:
                case AbilityKind.Arson:
                case AbilityKind.Pirouette:
                case AbilityKind.Drake:
                case AbilityKind.Convert:
                case AbilityKind.Immunity:
                case AbilityKind.Calm:
                case AbilityKind.Style: return ActionCategory.Modify;
                case AbilityKind.Reset:
                case AbilityKind.SendBack:
                case AbilityKind.SwapOrder:
                case AbilityKind.Rickroll:
                case AbilityKind.CopyPaste: return ActionCategory.Shuffle;
                case AbilityKind.Inspect:
                case AbilityKind.Reroll:
                case AbilityKind.SideEye:
                case AbilityKind.Peek: return ActionCategory.Scout;
                case AbilityKind.Invest:
                case AbilityKind.Photograph:
                case AbilityKind.Interview:
                case AbilityKind.EarlyRetirement:
                case AbilityKind.BurnAccount: return ActionCategory.Economy;
                default: return ActionCategory.None;
            }
        }

        /// <summary>Choices the player makes before picking targets, or null when the action has none.</summary>
        public static string[] OptionsFor(AbilityKind kind)
        {
            switch (kind)
            {
                case AbilityKind.Mood: return new[] { "Happy", "Sad", "Angry" };
                case AbilityKind.Invest: return new[] { "Invest 2 Cash", "Invest 1 $" };
                case AbilityKind.Reroll: return new[] { "Reroll", "Peek" };
                case AbilityKind.Drake: return new[] { "Double Cash", "Double $" };
                case AbilityKind.Convert: return new[] { "Cash to $", "$ to Cash" };
                default: return null;
            }
        }

        /// <summary>How many guests the action needs picked (min, max).</summary>
        public static void TargetCount(AbilityKind kind, out int min, out int max)
        {
            switch (TargetFor(kind))
            {
                case TargetMode.AnyAttendee:
                case TargetMode.OtherAttendee:
                case TargetMode.WaitingGuest:
                    min = max = 1;
                    break;
                case TargetMode.TwoAttendees:
                case TargetMode.AdjacentPair:
                    min = max = 2;
                    break;
                case TargetMode.UpToThree:
                    min = 1;
                    max = 3;
                    break;
                default:
                    min = max = 0;
                    break;
            }
        }
    }
}
