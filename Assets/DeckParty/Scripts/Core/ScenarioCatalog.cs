using System.Collections.Generic;

namespace DeckParty.Core
{
    /// <summary>A character set: which guests can be recruited this season.</summary>
    public sealed class ScenarioDefinition
    {
        public readonly int Id;
        public readonly string Name;
        public readonly string Tagline;
        public readonly string Description;
        public readonly string DefaultVenueId;
        public readonly GuestType[] FixedShop;
        public readonly bool IsRandom;
        public readonly bool IsSandbox;
        /// <summary>The custom set (2026-11-29): the viewers the player picks (see <see cref="CustomSets"/>).</summary>
        public readonly bool IsCustom;
        /// <summary>
        /// The Puzzles tutorial's set (2026-12-05): only played from the puzzle map's first level, never listed with the
        /// character sets or in lobbies (it isn't in <see cref="ScenarioCatalog.All"/>).
        /// </summary>
        public readonly bool IsTutorial;

        public ScenarioDefinition(int id, string name, string tagline, string description, string venueId,
            GuestType[] shop, bool isRandom = false, bool isSandbox = false, bool isCustom = false, bool isTutorial = false)
        {
            Id = id;
            Name = name;
            Tagline = tagline;
            Description = description;
            DefaultVenueId = venueId;
            FixedShop = shop ?? new GuestType[0];
            IsRandom = isRandom;
            IsSandbox = isSandbox;
            IsCustom = isCustom;
            IsTutorial = isTutorial;
        }

        /// <summary>Preset character sets count toward the completion goal.</summary>
        public bool IsPreset => !IsRandom && !IsSandbox && !IsCustom && !IsTutorial;
    }

    public static class ScenarioCatalog
    {
        public const int RandomScenarioId = 5;
        public const int SandboxScenarioId = 6;
        /// <summary>The custom set (2026-11-29), listed last: the shop is the viewers the player picked.</summary>
        public const int CustomScenarioId = 7;
        /// <summary>
        /// The Puzzles tutorial (2026-12-05): a small, cheap set for the guided first level. Hidden: <see cref="Get"/> finds it,
        /// <see cref="All"/> (the character set lists, lobbies, progress counts) doesn't list it.
        /// </summary>
        public const int TutorialScenarioId = 8;
        /// <summary>The tutorial always deals the same viewers, so its steps read the same for everyone.</summary>
        public const uint TutorialSeed = 20261205u;
        /// <summary>Preset character sets (ids 0-4; 5, 6 and 7 are Random Mix, Open Lobby and the custom set).</summary>
        public const int PresetCount = 5;

        /// <summary>Random Mix: regular viewers drawn (13 since 2026-11-18, it was 12), at least <see cref="RandomRiskyGuests"/> of them carrying Risk.</summary>
        const int RandomRegularGuests = 13;
        const int RandomRiskyGuests = 3;
        /// <summary>Trophy viewers in a Random Mix shop (3, as since the first build).</summary>
        const int RandomDiamondGuests = 3;

        /// <summary>
        /// The fewest Trophy viewers a Random Mix shop may ever have (2026-11-27): with only one, the win is hard to reach and
        /// the season goes stale. <see cref="BuildShop"/> guarantees it whatever <see cref="RandomDiamondGuests"/> is set to.
        /// </summary>
        public const int RandomMinTrophies = 2;

        // V5: five preset sets, one per Party House scenario (Alien Invitation, High or Low, Best Wishes, Money Management,
        // A Magical Night), each holding the new versions of that scenario's guests and stars. Guests this game doesn't have
        // were swapped for the closest viewer (Private Eye -> Cybersecurity Engineer, Cheerleader -> Binge Bunny,
        // Magician -> Distraught Cat); the Dancer is Dancing Jen since 2026-11-08. The first set has one Trophy, like Alien
        // Invitation; the others have two.
        // 2026-11-16 (card edits): every shop also sells Loyal Fan and Fish (AlwaysInShop), and the sets were tuned to the
        // new communities: Going Live gives the Precocious Youth a Gen-Z partner, Clickbait Roulette and Brand Deal Wishlist
        // get the Boomer Troll, Brand Deal Wishlist a third Hype Man, Monetization Meeting a second Boomer, and Algorithm
        // Magic is about kicking (Mods, Gatekeepers) and the empty seats it leaves (both Isolationists, Forever Alone).
        // 2026-11-18: one more viewer carrying Risk in each set, picked for its theme. Risky variants whose original is already
        // in a set are left out (they share its art for now): Going Live gets the Data Broker (cheap staff), Clickbait Roulette
        // the Tabloid Reporter, Brand Deal Wishlist a Paid Sponsorship, Monetization Meeting a Mildly Risky Collaborator (a
        // Boomer whose log-off feeds the Millennials) and Algorithm Magic, which had no Risk at all, the Risky Orbiter (Lurkers).
        // 2026-11-27: the Power User (a stack that never runs out and grows with every copy bought) joins the two sets built
        // on permanent growth: Clickbait Roulette (Gen Z with Job grows every time it joins) and Brand Deal Wishlist (the
        // Affiliate's Checkout Codes, and a strong Core Fanbase). Random Mix can draw it like any regular viewer.
        // 2026-12-05: the two advanced cards, the Ban Speedrunner (Remove a Viewer pays back as Cash) and the Burner Account
        // (burns itself for its cost in Influence), join the two later puzzle sets, Monetization Meeting and Algorithm Magic.
        // 2026-12-06: the Copy Pasta pair (Parody Account, Clip Reuploader: Copy Paste into another viewer, for good when both
        // are in chat) joins Brand Deal Wishlist (two very different Trophies to fake) and Algorithm Magic (one perfect stream).
        // Ids are kept (progress is stored per id); the old sets 7-9 are gone.
        static readonly ScenarioDefinition[] s_All =
        {
            new ScenarioDefinition(0, "Going Live", "Your first broadcast",
                "A gentle first season: cheap regulars, staff to run the room and a single Trophy to collect.",
                "bedroom", new[]
                {
                    GuestType.Producer, GuestType.ChatAdmin, GuestType.Normie, GuestType.JuniorPrManager, GuestType.PaidSponsorship,
                    GuestType.MildlyRiskyCollaborator, GuestType.MarketingManager, GuestType.PromoCodeUser, GuestType.DancingJen,
                    GuestType.BillionaireBenefactor, GuestType.InfluentialTroll, GuestType.Whale,
                    GuestType.DataBroker,
                    GuestType.PrecociousYouth,
                }),
            new ScenarioDefinition(1, "Clickbait Roulette", "Big risks, bigger numbers",
                "Risky collaborators and hate-watchers pay well, a Boomer profits from every one of them, Gen-Z grows and Voyeurs peek at who's next.",
                "city_irl", new[]
                {
                    GuestType.RiskyOrbiter, GuestType.DieHardFan, GuestType.SocialMediaManager, GuestType.JuniorPrManager, GuestType.CybersecurityEngineer,
                    GuestType.MasterOfCurrency, GuestType.GenZWithJob, GuestType.BoomerTroll, GuestType.HighlyRiskyCollaborator,
                    GuestType.HateWatcher, GuestType.InfluentialTroll, GuestType.Doomer,
                    GuestType.TabloidReporter,
                    GuestType.PowerUser,
                    GuestType.MainstreamCelebrity, GuestType.BiggerStar,
                }),
            new ScenarioDefinition(2, "Brand Deal Wishlist", "Be careful what you wish for",
                "Crypto hype, checkout codes and PR spin. Hype Men keep the chat packed, a Degen Dog chases every community, Copy Pasta accounts fake whoever's hot, and two very different Trophies wait at the top.",
                "content_house", new[]
                {
                    GuestType.MildlyRiskyCollaborator, GuestType.Affiliate, GuestType.ChatArbitrator, GuestType.PrManager, GuestType.CryptoEnthusiast,
                    GuestType.BingeBunny, GuestType.OnlineJournalist, GuestType.ExecutivePr, GuestType.Normie,
                    GuestType.GenerousDonator, GuestType.BoomerTroll, GuestType.DegenDog,
                    GuestType.PaidSponsorship,
                    GuestType.PowerUser,
                    GuestType.ParodyAccount, GuestType.ClipReuploader,
                    GuestType.Evangelist, GuestType.BigBoomer,
                }),
            new ScenarioDefinition(3, "Monetization Meeting", "Every cent accounted for",
                "Staff on payroll, sponsors on call and a Trophy that costs a fortune. Count every coin: a Millennial inherits whenever a Boomer logs off.",
                "studio_stage", new[]
                {
                    GuestType.SocialMediaManager, GuestType.PrManager, GuestType.ChatAdmin, GuestType.Affiliate, GuestType.CryptoEnthusiast,
                    GuestType.CybersecurityEngineer, GuestType.DieHardFan, GuestType.AccountManager, GuestType.PaidSponsorship,
                    GuestType.HighlyRiskyCollaborator, GuestType.BillionaireIsolationist, GuestType.Whale,
                    GuestType.MildlyRiskyCollaborator,
                    GuestType.BanSpeedrunner, GuestType.BurnerAccount,
                    GuestType.ClippoTheClanker, GuestType.SeniorMarketingManager,
                }),
            new ScenarioDefinition(4, "Algorithm Magic", "One perfect stream",
                "Mods kick, Gatekeepers clear the room and the Isolationists profit from every empty seat. Hype Men refill the chat for two rare Trophies, and Copy Pasta accounts can pose as one for that perfect stream.",
                "cursed_stream", new[]
                {
                    GuestType.BillionaireBenefactor, GuestType.OnlineJournalist, GuestType.GenerousDonator, GuestType.BotDetector, GuestType.InfluentialIsolationist,
                    GuestType.BillionaireIsolationist, GuestType.PrManager, GuestType.DieHardFan, GuestType.ChatAdmin,
                    GuestType.TechAdmin, GuestType.DistraughtCat, GuestType.ForeverAlone,
                    GuestType.RiskyOrbiter,
                    GuestType.BanSpeedrunner, GuestType.BurnerAccount,
                    GuestType.ParodyAccount, GuestType.ClipReuploader,
                    GuestType.PlatformOwner, GuestType.InternetStarpower,
                }),
            new ScenarioDefinition(RandomScenarioId, "Random Mix", "A fresh character set every time",
                "Loyal Fans, Fish, thirteen random viewers (at least three carrying Risk) and three random Trophy viewers.",
                "metaverse", null, isRandom: true),
            new ScenarioDefinition(SandboxScenarioId, "Open Lobby", "Everyone's invited (sandbox)",
                "Every recruitable guest is in the shop. Great for experimenting; does not count toward progress.",
                "irl_beach", null, isSandbox: true),
            // 2026-11-29: the player's own set (picked in the Custom Set pop-up, saved between runs). Like Open Lobby, it doesn't
            // count toward progress.
            new ScenarioDefinition(CustomScenarioId, "Custom Set", "Pick your own viewers",
                "The viewers you choose, plus Loyal Fans and Fish. Any mix you like, with at least one Trophy viewer to win with. Does not count toward progress.",
                "studio_stage", null, isCustom: true),
        };

        /// <summary>
        /// Sold in every shop, whatever the set (2026-11-16): the two buyable starting viewers, like the original game's Old
        /// Friend and Rich Pal. Random Mix sells them on top of its thirteen random viewers.
        /// </summary>
        public static readonly GuestType[] AlwaysInShop = { GuestType.LoyalFan, GuestType.Fish };

        public static bool IsAlwaysInShop(GuestType type) => System.Array.IndexOf(AlwaysInShop, type) >= 0;

        /// <summary>
        /// Sets that are played but never listed (2026-12-05): the Puzzles tutorial. Cheap staff and regulars, one viewer that
        /// cancels Risk, one that carries it, and an affordable Trophy viewer, so every idea the tutorial shows is in the shop.
        /// </summary>
        static readonly ScenarioDefinition[] s_Hidden =
        {
            new ScenarioDefinition(TutorialScenarioId, "Tutorial", "Learn the ropes",
                "A small set for your first streams: a Chat Admin who removes viewers, two Hype Men who bring friends, one viewer that cancels Risk, and a Trophy viewer to aim for.",
                "bedroom", new[]
                {
                    // 2026-12-07: the steps buy the Chat Admin (shop 1), the Marketing Manager and the Online Journalist (shop 3,
                    // the Hype Men); Normie, Binge Bunny and Mildly Risky Collaborator are gone, so the shop stays small. Loyal
                    // Fan and Fish are on sale as in every set; shop 2 still has nothing affordable (1 Cash, see TutorialOpening).
                    GuestType.ChatAdmin, GuestType.MarketingManager, GuestType.DieHardFan, GuestType.OnlineJournalist,
                    GuestType.PrecociousYouth,
                }, isTutorial: true),
        };

        /// <summary>The sets the player can pick (character set screen, lobbies). The tutorial isn't one of them.</summary>
        public static IReadOnlyList<ScenarioDefinition> All => s_All;

        public static ScenarioDefinition Get(int id)
        {
            for (int i = 0; i < s_All.Length; i++)
                if (s_All[i].Id == id) return s_All[i];
            for (int i = 0; i < s_Hidden.Length; i++)
                if (s_Hidden[i].Id == id) return s_Hidden[i];
            return s_All[0];
        }

        /// <summary>True for the Puzzles tutorial's set.</summary>
        public static bool IsTutorial(int id) => id == TutorialScenarioId;

        /// <summary>Builds the shop for a character set. Random shops are derived from the game seed.</summary>
        /// <param name="customSet">The custom set's viewers (only read for <see cref="CustomScenarioId"/>; made playable by
        /// <see cref="CustomSets.Sanitise"/>, so a missing or broken list still gives a shop that can be won).</param>
        public static List<GuestType> BuildShop(int scenarioId, uint seed, IEnumerable<GuestType> customSet = null)
        {
            var scenario = Get(scenarioId);
            var shop = new List<GuestType>();

            // Only the current roster: put-aside viewers and the Bot token never reach a shop.
            if (scenario.IsCustom)
            {
                shop.AddRange(CustomSets.Sanitise(customSet));
            }
            else if (scenario.IsSandbox)
            {
                foreach (var info in GuestCatalog.Roster)
                    if (info.Purchasable) shop.Add(info.Type);
            }
            else if (scenario.IsRandom)
            {
                var regulars = new List<GuestType>();
                var diamonds = new List<GuestType>();
                foreach (var info in GuestCatalog.Roster)
                {
                    if (!info.Purchasable || IsAlwaysInShop(info.Type)) continue;
                    (info.IsDiamond ? diamonds : regulars).Add(info.Type);
                }

                ulong rng = DeterministicRandom.Seed(seed ^ 0x5EEDu);
                // At least three viewers carrying Risk, then the rest from everyone left (more risky ones can still come up).
                var risky = regulars.FindAll(type => GuestCatalog.Get(type).Trouble);
                int before = shop.Count;
                PickInto(risky, RandomRiskyGuests, shop, ref rng);
                for (int i = before; i < shop.Count; i++) regulars.Remove(shop[i]);
                PickInto(regulars, RandomRegularGuests - (shop.Count - before), shop, ref rng);
                // Never fewer than two Trophy viewers (fewer only if the roster itself has fewer).
                PickInto(diamonds, System.Math.Max(RandomMinTrophies, RandomDiamondGuests), shop, ref rng);
            }
            else
            {
                foreach (var type in scenario.FixedShop)
                    if (GuestCatalog.InRoster(type) && !shop.Contains(type)) shop.Add(type);
            }

            // Loyal Fan and Fish are in every shop, the tutorial's included (its first stream pays 5 Cash, so the 1 Cash left
            // after the Chat Admin can't buy a Loyal Fan (2) in the shop after the Deplatform).
            foreach (var type in AlwaysInShop)
                if (GuestCatalog.InRoster(type) && GuestCatalog.Get(type).Purchasable && !shop.Contains(type)) shop.Add(type);

            SortShop(shop);
            return shop;
        }

        /// <summary>The shop's order: regular viewers by price, then Trophy viewers by price.</summary>
        public static void SortShop(List<GuestType> shop)
        {
            shop.Sort((a, b) =>
            {
                var ia = GuestCatalog.Get(a);
                var ib = GuestCatalog.Get(b);
                if (ia.IsDiamond != ib.IsDiamond) return ia.IsDiamond ? 1 : -1;
                int c = ia.Cost.CompareTo(ib.Cost);
                return c != 0 ? c : ((int)a).CompareTo((int)b);
            });
        }

        static void PickInto(List<GuestType> source, int count, List<GuestType> into, ref ulong rng)
        {
            var bag = new List<GuestType>(source);
            for (int i = 0; i < count && bag.Count > 0; i++)
            {
                int index = DeterministicRandom.Range(ref rng, bag.Count);
                into.Add(bag[index]);
                bag.RemoveAt(index);
            }
        }
    }
}
