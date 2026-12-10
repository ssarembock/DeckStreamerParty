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
        /// <summary>
        /// Viewers that every other set sells (<see cref="ScenarioCatalog.AlwaysInShop"/>) but this one doesn't (2026-12-09:
        /// Exchange Programme has no Loyal Fan, so no shop card brings Influence).
        /// </summary>
        public readonly GuestType[] NotSold;

        public ScenarioDefinition(int id, string name, string tagline, string description, string venueId,
            GuestType[] shop, bool isRandom = false, bool isSandbox = false, bool isCustom = false, bool isTutorial = false,
            GuestType[] notSold = null)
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
            NotSold = notSold ?? new GuestType[0];
        }

        /// <summary>Preset character sets count toward the completion goal.</summary>
        public bool IsPreset => !IsRandom && !IsSandbox && !IsCustom && !IsTutorial;

        /// <summary>This set sells the viewer even though it's one of <see cref="ScenarioCatalog.AlwaysInShop"/>.</summary>
        public bool SellsAlwaysInShop(GuestType type) => System.Array.IndexOf(NotSold, type) < 0;
    }

    public static class ScenarioCatalog
    {
        public const int GoingLiveScenarioId = 0;
        public const int RandomScenarioId = 5;
        public const int SandboxScenarioId = 6;
        /// <summary>The custom set (2026-11-29), listed last: the shop is the viewers the player picked.</summary>
        public const int CustomScenarioId = 7;
        /// <summary>
        /// The Puzzles tutorial (2026-12-05): a small, cheap set for the guided first level. Hidden: <see cref="Get"/> finds it,
        /// <see cref="All"/> (the character set lists, lobbies, progress counts) doesn't list it.
        /// </summary>
        public const int TutorialScenarioId = 8;
        // The puzzle sets added on 2026-12-09 (the Puzzles map's levels 2-8; Going Live stays level 1, Random Mix the bonus).
        public const int HypeTrainScenarioId = 9;
        public const int BirdsOfAFeatherScenarioId = 10;
        public const int RevolvingDoorScenarioId = 11;
        public const int GenerationalTraumaScenarioId = 12;
        public const int GhostTownScenarioId = 13;
        public const int ExchangeProgrammeScenarioId = 14;
        public const int CopyThatScenarioId = 15;
        /// <summary>The Staff level (2026-12-09, second batch), played just before Copy That on the Puzzles map.</summary>
        public const int CorporateSynergyScenarioId = 16;
        /// <summary>The tutorial always deals the same viewers, so its steps read the same for everyone.</summary>
        public const uint TutorialSeed = 20261205u;
        /// <summary>Preset character sets (the nine puzzle sets; Random Mix, Open Lobby and the custom set aren't presets).</summary>
        public const int PresetCount = 9;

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

        // 2026-12-09 (puzzle rework, user request): nine Puzzles levels, each built around one idea, in the order the map plays
        // them. Every set sells Loyal Fan and Fish (AlwaysInShop; Exchange Programme leaves the Loyal Fan out) and has at
        // least one Trophy viewer. The old sets 1-4 (Clickbait Roulette, Brand Deal Wishlist, Monetization Meeting, Algorithm
        // Magic) are gone; their ids aren't reused, so old cleared marks and saves can't leak into the new levels.
        //  1 Going Live: a starter set, no actions, little Risk, good resources.
        //  2 Hype Train: the Normie and every Hype Man but the Marketing Manager (Hype Men, Server Down).
        //  3 Birds of a Feather: Dancing Jen and Crypto Bro (group scoring) with the peek viewers to line them up.
        //  4 Revolving Door: Gen-Z cards that grow on every entrance, and Gatekeepers to send them round again (2026-12-09,
        //    second batch: no Mods any more; every Gen-Z card and both Gatekeepers, the Normie for the starting trolls).
        //  5 Generational Trauma: Boomers retire early, Millennials inherit.
        //  6 Ghost Town: Forever Alone and Terminally Online (the only Lurkers) with Mods to empty the chat.
        //  7 Exchange Programme: no shop card brings Influence; the Burner Account is the reliable source.
        //  8 Corporate Synergy (2026-12-09, second batch): Staff on a salary (they cost Influence when scored) and the Staff
        //    community that pays it back; the Producer and the Marketing Manager are Hype Men too.
        //  9 Copy That: Copy Pasta accounts copy Trophy viewers for good.
        // 10 Random Mix (bonus): unchanged.
        static readonly ScenarioDefinition[] s_All =
        {
            new ScenarioDefinition(GoingLiveScenarioId, "Going Live", "Your first broadcast",
                "Your first broadcast: plain viewers with big numbers, a little Risk, two viewers who cancel it and one Trophy viewer to collect. No actions to learn.",
                "bedroom", new[]
                {
                    GuestType.MildlyRiskyCollaborator, GuestType.Whale, GuestType.BillionaireBenefactor, GuestType.DieHardFan,
                    GuestType.InternetStarpower,
                }),
            new ScenarioDefinition(HypeTrainScenarioId, "Hype Train", "Every guest brings a friend",
                "Hype Men bring viewers in and score them on arrival, so chat fills fast. Watch the Sub Cap: one viewer too many and the server goes down.",
                "city_irl", new[]
                {
                    GuestType.GenerousDonator, GuestType.Normie, GuestType.TabloidReporter, GuestType.OnlineJournalist,
                    GuestType.BiggerStar, GuestType.Evangelist,
                }),
            new ScenarioDefinition(BirdsOfAFeatherScenarioId, "Birds of a Feather", "Together they're unstoppable",
                "Dancing Jens and Crypto Bros score more for every copy in chat. Peek at the queue to let the flock in and keep everyone else out.",
                "content_house", new[]
                {
                    GuestType.DataBroker, GuestType.CryptoEnthusiast, GuestType.CybersecurityEngineer, GuestType.SocialMediaManager,
                    GuestType.DancingJen, GuestType.Normie,
                    GuestType.InternetStarpower, GuestType.MainstreamCelebrity,
                }),
            new ScenarioDefinition(RevolvingDoorScenarioId, "Revolving Door", "In, out, and in again",
                "Gatekeepers send viewers back to the queue, and every time Gen Z with Job or Binge Bunny walks back in, they grow for good.",
                "studio_stage", new[]
                {
                    // Gen-Z: Gen Z with Job, Binge Bunny, Junior PR Manager, Doomer, Affiliate, Precocious Youth. Gatekeepers: PR
                    // Manager and Distraught Cat (the only two). The Normie is the one card for the starting trolls' Risk, now
                    // that no Mod can kick them; the Evangelist fetches a viewer back from the queue.
                    GuestType.Normie, GuestType.DistraughtCat, GuestType.GenZWithJob, GuestType.JuniorPrManager, GuestType.PrManager,
                    GuestType.Doomer, GuestType.BingeBunny, GuestType.Affiliate,
                    GuestType.PrecociousYouth, GuestType.Evangelist,
                }),
            new ScenarioDefinition(GenerationalTraumaScenarioId, "Generational Trauma", "OK, Boomer",
                "Boomers cash out a whole stream with Early Retirement and log off for good, and a Millennial inherits every time one does.",
                "content_house", new[]
                {
                    GuestType.CryptoEnthusiast, GuestType.HighlyRiskyCollaborator, GuestType.Normie, GuestType.BillionaireIsolationist,
                    GuestType.BoomerTroll, GuestType.ExecutivePr, GuestType.LegacyMediaMogul,
                    GuestType.BigBoomer, GuestType.SeniorMarketingManager,
                }),
            new ScenarioDefinition(GhostTownScenarioId, "Ghost Town", "Nobody here but us",
                "Forever Alone and Terminally Online love an empty chat, and pay big when only Lurkers are left. Mods clear the room for them.",
                "cursed_stream", new[]
                {
                    GuestType.ChatAdmin, GuestType.HateWatcher, GuestType.BotDetector, GuestType.Whale, GuestType.Normie,
                    GuestType.TechAdmin, GuestType.ForeverAlone, GuestType.TerminallyOnline,
                    GuestType.PlatformOwner, GuestType.InternetStarpower,
                }),
            new ScenarioDefinition(ExchangeProgrammeScenarioId, "Exchange Programme", "Cash in, Influence out",
                "Almost nobody here earns Influence, and the shop sells no Loyal Fans. Burner Accounts turn Cash into Influence: buy one, burn it, buy another.",
                "irl_beach", new[]
                {
                    GuestType.DegenDog, GuestType.Whale, GuestType.Normie, GuestType.DancingJen, GuestType.TechAdmin,
                    GuestType.BurnerAccount,
                    GuestType.PrecociousYouth, GuestType.InternetStarpower, GuestType.SeniorMarketingManager,
                }, notSold: new[] { GuestType.LoyalFan }),
            new ScenarioDefinition(CorporateSynergyScenarioId, "Corporate Synergy", "This meeting could have been an email",
                "Staff draw a salary: most cost Influence every time the stream scores. Hire a whole department, though, and the Staff community soon makes up for the payroll.",
                "studio_stage", new[]
                {
                    // Staff (the Producer and the Marketing Manager are Hype Men too), the Influential Troll's Risk for the Chat
                    // Arbitrator to calm, and two Staff Trophy viewers.
                    GuestType.Producer, GuestType.ChatAdmin, GuestType.JuniorPrManager, GuestType.MarketingManager,
                    GuestType.AccountManager, GuestType.ChatArbitrator, GuestType.InfluentialTroll,
                    GuestType.ClippoTheClanker, GuestType.SeniorMarketingManager,
                }),
            new ScenarioDefinition(CopyThatScenarioId, "Copy That", "Fake it till you make it",
                "Copy Pasta accounts become another viewer, and with two different ones in chat the copy is for good, Trophy viewers included.",
                "studio_stage", new[]
                {
                    GuestType.Normie, GuestType.Whale, GuestType.ClipReuploader, GuestType.DieHardFan, GuestType.ParodyAccount,
                    GuestType.PrecociousYouth, GuestType.BiggerStar, GuestType.InternetStarpower,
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
        /// Friend and Rich Pal. Random Mix sells them on top of its thirteen random viewers. A set can leave one out
        /// (<see cref="ScenarioDefinition.NotSold"/>).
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
                "A small set for your first streams: a Chat Admin who removes viewers, two viewers who cancel Risk, and a Trophy viewer to aim for.",
                "bedroom", new[]
                {
                    // 2026-12-09: the steps buy the Chat Admin (shop 1), the Normie (shop 3, its Shield) and the Precocious Youth
                    // (shop 4, free with Student Discount). The Hype Men left the tutorial (their pop-ups are puzzle tips now).
                    // Loyal Fan and Fish are on sale as in every set; shop 2 has nothing affordable (1 Cash, see TutorialOpening).
                    GuestType.ChatAdmin, GuestType.Normie, GuestType.DieHardFan,
                    GuestType.PrecociousYouth,
                }, isTutorial: true),
        };

        /// <summary>The sets the player can pick (character set screen, lobbies), in the Puzzles map's order. The tutorial isn't one of them.</summary>
        public static IReadOnlyList<ScenarioDefinition> All => s_All;

        public static ScenarioDefinition Get(int id)
        {
            for (int i = 0; i < s_All.Length; i++)
                if (s_All[i].Id == id) return s_All[i];
            for (int i = 0; i < s_Hidden.Length; i++)
                if (s_Hidden[i].Id == id) return s_Hidden[i];
            return s_All[0];
        }

        /// <summary>The set exists (an old save or lobby may name one that was removed on 2026-12-09).</summary>
        public static bool Exists(int id)
        {
            for (int i = 0; i < s_All.Length; i++)
                if (s_All[i].Id == id) return true;
            for (int i = 0; i < s_Hidden.Length; i++)
                if (s_Hidden[i].Id == id) return true;
            return false;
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
            // after the Chat Admin can't buy a Loyal Fan (3) in the shop after the Deplatform), unless the set leaves one out.
            foreach (var type in AlwaysInShop)
                if (scenario.SellsAlwaysInShop(type) && GuestCatalog.InRoster(type) && GuestCatalog.Get(type).Purchasable && !shop.Contains(type))
                    shop.Add(type);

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
