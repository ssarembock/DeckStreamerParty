namespace DeckParty.Core
{
    /// <summary>
    /// All 87 guest types: the viewer cards (50 in the current roster, the rest put aside; see
    /// <see cref="GuestCatalog.IsPutAside"/>) and the Bot token the Bots community sends. The numeric values are serialized
    /// (saves and network packets), so only ever append new entries at the end. Bump <see cref="StateSerializer"/>'s format
    /// version if you renumber. Identifiers follow the current English names; the Game Database migrates art stored under
    /// older names (see <see cref="GuestCatalog.RenamedFrom"/>).
    /// </summary>
    public enum GuestType : byte
    {
        // --- The audience classics (renamed in V3) ---
        LoyalFan = 0,
        /// <summary>The small Influence starter, called Whale until 2026-11-10 (the new Whale is <see cref="Whale"/>).</summary>
        Fish = 1,
        IneffectiveTroll = 2,
        Producer = 3,
        ChatAdmin = 4,
        Normie = 5,
        MildlyRiskyCollaborator = 6,
        JuniorPrManager = 7,
        DieHardFan = 8,
        MarketingManager = 9,

        // --- Meme guests 1-10 ---
        DegenDog = 10,
        Trollface = 11,
        Pepe = 12,
        Gigachad = 13,
        ThisIsFineDog = 14,
        Wojak = 15,
        GrumpyCat = 16,
        NyanCat = 17,
        StonksGuy = 18,
        Cheems = 19,

        // --- Meme guests 11-20 ---
        ChadVsVirgin = 20,
        Doomer = 21,
        NpcWojak = 22,
        ForeverAlone = 23,
        MeGusta = 24,
        KeyboardCat = 25,
        BongoCat = 26,
        PopCat = 27,
        BigChungus = 28,
        UgandanKnuckles = 29,

        // --- Meme guests 21-30 ---
        OverlyAttachedGirlfriend = 30,
        DisasterGirl = 31,
        HideThePainHarold = 32,
        SuccessKid = 33,
        BadLuckBrian = 34,
        TungTungTungSahur = 35,
        TralaleroTralala = 36,
        BombardiroCrocodilo = 37,
        BallerinaCappuccina = 38,
        SkibidiToilet = 39,

        // --- Meme guests 31-40 ---
        SigmaMale = 40,
        Karen = 41,
        Rickroll = 42,
        DistractedBoyfriend = 43,
        Drakeposting = 44,
        ConfusedMathLady = 45,
        SideEyeChloe = 46,
        RollSafe = 47,
        DistraughtCat = 48,
        DancingBaby = 49,

        // --- Diamond guests (formerly Stars, renamed in V3) ---
        BigBoomer = 50,
        ClippoTheClanker = 51,
        BiggerStar = 52,
        PrecociousYouth = 53,
        InternetStarpower = 54,
        PlatformOwner = 55,
        MainstreamCelebrity = 56,
        SeniorMarketingManager = 57,
        Evangelist = 58,

        // --- V3: the rest of the audience classics ---
        InfluentialTroll = 59,
        CybersecurityEngineer = 60,
        PaidSponsorship = 61,
        PromoCodeUser = 62,
        AccountManager = 63,
        CryptoEnthusiast = 64,
        GenerousDonator = 65,
        PrManager = 66,
        HighlyRiskyCollaborator = 67,
        ChatArbitrator = 68,
        BotDetector = 69,
        RiskyOrbiter = 70,
        SocialMediaManager = 71,
        BillionaireBenefactor = 72,
        TechAdmin = 73,
        OnlineJournalist = 74,
        /// <summary>Called Gatekeeper until 2026-11-16 (the Gatekeepers community is something else).</summary>
        InfluentialIsolationist = 75,
        BingeBunny = 76,
        HateWatcher = 77,
        Affiliate = 78,
        MasterOfCurrency = 79,
        ExecutivePr = 80,
        GenZWithJob = 81,

        // --- V4.2: not a viewer card. Rival Bots communities send these into your next stream (takes a space, earns nothing). ---
        Bot = 82,

        // --- Viewer card edits (2026-11-08): the original game's Dancer, scored as a group (see GameRules.DancingJenInfluence). ---
        DancingJen = 83,

        // --- Card edits (2026-11-10, StreamersViewersCommunities.md): the big Influence viewer (the old Whale is now Fish). ---
        Whale = 84,

        // --- Card edits (2026-11-16, StreamersViewersCommunities.md) ---
        BoomerTroll = 85,
        /// <summary>The Cash twin of the Influential Isolationist (+1 Cash per empty seat).</summary>
        BillionaireIsolationist = 86,

        // --- Risky variants (2026-11-18): an existing card with +1 Risk, 3 cheaper, its communities and its rules
        //     (GuestCatalog.VariantOf names the original; the engine scores them as it) ---
        /// <summary>Billionaire Isolationist with Risk (a Lurker).</summary>
        BunkerBillionaire = 87,
        /// <summary>Forever Alone with Risk (a Lurker).</summary>
        TerminallyOnline = 88,
        /// <summary>Tech Admin with Risk.</summary>
        PowerTrippingMod = 89,
        /// <summary>Social Media Manager with Risk.</summary>
        DataBroker = 90,
        /// <summary>Online Journalist with Risk.</summary>
        TabloidReporter = 91,

        // --- Community updates (2026-11-18) ---
        /// <summary>A strong Boomer: old media buying its way into streaming (+4 Cash, +3 Influence). Its action is Early Retirement.</summary>
        LegacyMediaMogul = 92,

        // --- 2026-11-26 (change_guidelines.md) ---
        /// <summary>
        /// The never-ending stack: +3 Cash +3 Influence, one per player each shop, and every copy anyone buys makes the next
        /// one +1 Cash +1 Influence better (GuestInfo.GrowthPerPurchase).
        /// </summary>
        PowerUser = 93,
        /// <summary>Special event card (the hidden auction only, never in a shop): +6 Cash, +1 Influence, cancels 1 Risk.</summary>
        AngelInvestor = 94,
        /// <summary>Special event card (the hidden auction only, never in a shop): +1 Cash, +8 Influence.</summary>
        InternetDarling = 95,

        // --- 2026-12-05 (second batch): two advanced cards for the later sets ---
        /// <summary>
        /// Wants to get banned on stream: +1 Influence and Risk. Removed with the shop's Remove a Viewer, the ban clip goes
        /// viral: you get the Influence the removal cost back as Cash.
        /// </summary>
        BanSpeedrunner = 96,
        /// <summary>A throwaway account: +1 Cash and Risk. Action: burn it (it leaves your Audience for good) and bank its cost as Influence.</summary>
        BurnerAccount = 97,

        // --- 2026-12-06: the Copy Pasta community (both get the community's Copy Paste action) ---
        /// <summary>Copy Pasta, Risk: +1 Cash +2 Influence. Copy Paste: becomes another viewer in chat for this stream (for good at Copy Pasta 1).</summary>
        ParodyAccount = 98,
        /// <summary>Copy Pasta, Risk: +2 Cash. Copy Paste: becomes another viewer in chat for this stream (for good at Copy Pasta 1).</summary>
        ClipReuploader = 99,
    }

    /// <summary>
    /// The old character groups ("families"). No longer used by the game: viewers belong to <see cref="Community"/>
    /// groups instead (Doge and Bongo Cat now use those). Kept, with every viewer's old value, in case they come back.
    /// </summary>
    public enum GuestCategory : byte
    {
        Community = 0,
        Animal = 1,
        Wojak = 2,
        RageComic = 3,
        Reaction = 4,
        Brainrot = 5,
        Diamond = 6,
        Tbd = 7,
    }

    /// <summary>The mechanical effect of a guest's once-per-party action.</summary>
    public enum AbilityKind : byte
    {
        None = 0,
        Fetch,      // Choose a waiting guest to come in.
        Boot,       // Remove one guest for the rest of the party (can be itself).
        Reset,      // Send everyone back outside so they can arrive again.
        Troll,      // Trollface: send a guest back outside; bonus for repeat victims.
        Mood,       // Pepe: pick Happy, Sad or Angry.
        Inspect,    // Grumpy Cat: look at the next 3, reject one, order the rest.
        Invest,     // Stonks Guy: stake Cash or Influence on the party succeeding.
        PlayOff,    // Keyboard Cat: evict a guest for Cash or Influence.
        Mog,        // Chad vs Virgin: compare printed Cash and transfer 1 permanently.
        Arson,      // Disaster Girl: +1 Deplatform Risk and +3 Cash to another guest.
        Reroll,     // Success Kid: reroll the last random arrival, or peek at the next guest.
        Strike,     // Tung Tung Tung Sahur: three strikes and you're out.
        SwapOrder,  // Tralalero Tralala: swap two guests' places in the arrival order.
        Bombard,    // Bombardiro Crocodilo: replace up to 3 guests with random waiting ones.
        Pirouette,  // Ballerina Cappuccina: two guests exchange printed Cash.
        Refund,     // Karen: remove a guest and get half their cost as Cash.
        Rickroll,   // Rickroll: a guest temporarily becomes another character.
        Drake,      // Drakeposting: zero one guest, double another.
        Convert,    // Confused Math Lady: convert a guest's Cash to Influence or back.
        SideEye,    // Side Eye Chloe: move the next guest to the back of the line.
        Immunity,   // Roll Safe: a guest ignores further ability effects tonight.
        Peek,       // Cybersecurity Engineer / Social Media Manager: look at the next guest, then let them in or deny them.
        Photograph, // Crypto Enthusiast: score another guest right now (banked immediately).
        Calm,       // Chat Arbitrator: clear Deplatform Risk from every risky guest for the rest of the party.
        BootPair,   // Bot Detector: remove two guests sitting next to each other.
        Interview,  // Billionaire Benefactor: everyone's Cash drop to 0; bank 1 Influence per Billionaire Benefactor.
        Style,      // Affiliate: a guest permanently earns +1 Influence.
        SendBack,   // Junior PR Manager (1, 2, 3... random viewers, growing per use) / Gatekeepers like the PR Manager (3, 6 or all, by the community's level): random viewers back to the queue.
        EarlyRetirement, // Every Boomer without an action of its own (2026-11-18): the whole chat scores now (banked, the stream goes on), then the Boomer may retire for good.
        BurnAccount,     // Burner Account (2026-12-05): the card leaves your Audience for good and you bank its cost as Influence.
        CopyPaste,       // Every Copy Pasta viewer (2026-12-06): becomes another viewer in chat for this stream; for good while Copy Pasta has its point.
    }

    /// <summary>Effect families for actions. Dancing Baby rewards two in a row from the same family.</summary>
    public enum ActionCategory : byte
    {
        None = 0,
        Recruit,
        Remove,
        Modify,
        Shuffle,
        Scout,
        Economy,
    }

    /// <summary>What an action asks the player to pick from the guests at the party.</summary>
    public enum TargetMode : byte
    {
        None = 0,       // No guest to pick.
        AnyAttendee,    // One guest, may be the actor.
        OtherAttendee,  // One guest other than the actor.
        TwoAttendees,   // Two different guests (either may be the actor).
        UpToThree,      // One to three guests other than the actor.
        WaitingGuest,   // A guest from the waiting line (picker).
        Inspect,        // Grumpy Cat's look-ahead (picker over the next guests).
        AdjacentPair,   // Two guests next to each other in chat (either may be the actor).
    }
}
