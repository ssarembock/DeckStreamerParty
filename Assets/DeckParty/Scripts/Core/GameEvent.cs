namespace DeckParty.Core
{
    /// <summary>Why a guest left the party.</summary>
    public enum LeaveReason : byte
    {
        Evicted = 0,    // Out for the rest of the night.
        SentOutside = 1,// Back in the waiting line; may arrive again tonight.
        Replaced = 2,   // Swapped out by Bombardiro or Distracted Boyfriend; out for the night.
        Followed = 3,   // Overly Attached Girlfriend leaving with her partner.
        Gone = 4,       // Removed from the Squad for good (This Is Fine Dog).
    }

    /// <summary>Things that happened while executing a command, in order. The UI turns these into log lines, sounds and animation.</summary>
    public enum GameEventType : byte
    {
        NightStarted = 0,      // A = night
        GuestArrived = 1,      // Guest, A = source guest id (-1 = front door), B = slot
        GuestRemoved = 2,      // Guest, A = actor id (-1 = none), B = LeaveReason
        GuestRejected = 3,     // Guest
        GuestPeeked = 4,       // Guest, A = actor id
        GuestScored = 5,       // Guest, A = cash, B = influence, C = 1 for end-of-party scoring
        AbilityUsed = 6,       // Guest = actor, A = target A, B = target B, C = option
        EveryoneOutside = 7,   // Guest = actor, A = count
        PoliceRaid = 8,        // Deplatformed. A = net Deplatform Risk
        FireMarshal = 9,       // Server Down. A = occupancy, B = capacity
        PartyEnded = 10,       // A = cash, B = influence, C = diamonds
        InfluenceShortfall = 11,    // A = unpaid influence, B = penalty
        GuestBlamed = 12,      // Guest (temporary ban)
        GuestPurchased = 13,   // Guest, A = cost, B = the team member who bought it
        HouseExpanded = 14,    // A = new capacity, B = cost, C = the team member whose Sub Cap it raised
        Victory = 15,          // A = night
        Defeat = 16,
        GuestGained = 17,      // Guest, A = cash, B = influence (tonight's card bonus)
        PartyPotGained = 18,   // Guest = source, A = cash, B = influence (paid straight into tonight's take)
        TroubleAdded = 19,     // Guest, A = amount
        TroubleRemoved = 20,   // Guest, A = amount
        ThisIsFine = 21,       // Guest = dog, A = Deplatform Risk cleared
        Infected = 22,         // Guest = infected, A = source id
        Attached = 23,         // Guest = Overly Attached Girlfriend, A = partner id
        StatsCopied = 24,      // Guest = NPC Wojak, A = source id, B = cash, C = influence
        TemporaryCopy = 25,    // Guest = new copy
        ShieldBlocked = 26,    // Guest = Bad Luck Brian, A = new permanent bonus
        PermanentChange = 27,  // Guest, A = delta, B = new permanent bonus
        Struck = 28,           // Guest = target, A = strike number
        Transformed = 29,      // Guest = target, A = new kind
        PositionsSwapped = 30, // A = id, B = id
        PrintedExchanged = 31, // A = id, B = id
        MoodChosen = 32,       // Guest = Pepe, A = mood
        Invested = 33,         // A = cash, B = influence
        InvestmentPaid = 34,   // A = cash, B = influence
        MovedToBack = 35,      // Guest
        ImmunityGranted = 36,  // Guest
        Converted = 37,        // Guest, A = mode
        Zeroed = 38,           // Guest
        Doubled = 39,          // Guest, A = mode
        AttractionRevealed = 40, // Guest = Distracted Boyfriend, A = count
        AttractionResolved = 41, // A = replaced id (-1 = skipped), B = chosen id
        TemporaryCopiesLeft = 42,// A = count

        // Streamer powers
        PowerUsed = 43,        // A = streamer, B = Influence paid
        HeatApplied = 44,      // A = Deplatform Risk from rivals' raids at the start of this stream
        ShieldApplied = 45,    // A = Deplatform Risk ignored this stream (Smoke Bomb)
        GiveawayActive = 46,   // A = extra Cash per viewer this stream
        PalCaught = 47,        // Guest = the viewer caught from the shop
        SoftLanding = 48,      // A = Cash banked despite being deplatformed (Soft Landing, armed for the stream)
        StreakBonus = 49,      // A = bonus Cash, B = streak length (Beautiful Sequence, used in the shop)
        FreeActionUsed = 50,   // Guest = the viewer whose action refreshed (Double Move)
        XRayActive = 51,       // A = how many queued viewers are visible
        RaidReceived = 52,     // A = Deplatform Risk added to your next stream, B = raider's player index
        TaxPaid = 53,          // A = Influence paid, B = taxer's player index
        TaxReceived = 54,      // A = Influence received, B = payer's player index
        DoubleMoveActive = 55, // A = free action refreshes this stream

        // V3 audience classics
        InterviewGiven = 56,   // Guest = Billionaire Benefactor, A = Influence banked, B = viewers whose Cash dropped to 0
        InfluenceBoosted = 57,      // Guest, A = delta, B = new permanent Influence bonus
        ScoredNow = 58,        // Guest = viewer scored mid-stream (banked), A = Cash, B = Influence, C = source viewer id
        MoodFlipped = 59,      // Guest = Hate-Watcher, A = 1 now hate-watching (risky), 0 now harmless

        // V4 communities
        CommunityBonus = 60,   // Guest, A = Community, B = amount. Staff: Influence cost waived (B). Content: scores twice.
                               // Finance Bros: Influence reward doubled (B = extra Influence). Doomsdayers: a rival's curse, scores nothing.
        ServerRestored = 61,   // Techspertise brought the server back, the stream still scores. A = chance %, B = occupancy, C = capacity
        TrollsPaid = 62,       // Deplatformed, but the Trolls pay out. A = Cash, B = Influence
        DoomApplied = 63,      // A = rival Doomsdayers points on this stream, B = chance per viewer (%)
        CommunityReward = 64,  // Stream-wide community reward when scored (Boomer, Millennial, Zoomer). A = Community, B = Cash, C = Influence
                               // (CommunityBonus with A = ArmchairActivists: that Armchair Activist scored nothing;
                               // A = Cash: B = extra Cash. C = 2 on anything rolled in the Memetics Division repeat)

        // V4.2 communities
        MemeticsRepeat = 65,   // Memetics Division: the whole stream scores a second time. A = chance %
        BotsSent = 66,         // Your Bots community sent Bots to the next player's next stream. A = count, B = chance per Bots viewer (%)
        BotsArrived = 67,      // A rival's Bots joined your Audience for this stream. A = count

        // V5 communities
        ActionRefreshed = 68,  // Mods / Marketers / Voyeurs: the action can be used again. Guest = actor, A = Community, B = extra uses left
        BoomerRetired = 69,    // A Boomer left your Audience for good (since 2026-11-18 after its Early Retirement, during the stream). Guest = the Boomer (no longer owned), A = Sub Cap seats it took with it (1, or 0 at the minimum Sub Cap; since 2026-11-19), B = 1 when the Boomers community kept its seat (2026-12-08)
        Inheritance = 70,      // Millennials: a Millennial inherited from a Boomer. Guest = Millennial, A = Cash gained, B = new permanent Cash bonus (Influence until 2026-11-16), C = Influence gained (2026-12-08)
        GenZGrowth = 71,       // Gen-Z: a viewer grew for good. Guest, A = Cash gained, B = Influence gained
        ModsShield = 72,       // Retired 2026-11-16 (the Mods' old rule): A = 1: your next stream will start with 1 Risk cancelled (B = chance %); A = 2: applied as this stream starts
        ShopPerk = 73,         // A stream earned a shop effect. A = Community (Boomer, ShopControl, Saboteurs), B = amount
        SentBack = 74,         // Junior PR Manager / a Gatekeeper sent random viewers back to the queue. Guest = actor, A = count sent, B = count aimed for
        GuestDismissed = 75,   // Shop: Remove a Viewer took this viewer out of your Audience for good. Guest = the viewer (no longer owned), A = Influence paid
        ExtraSeatActive = 76,  // Three-Hour Episode: A = extra Sub Cap this stream
        BarkActive = 77,       // Bark at Chat: A = extra Cash for each viewer carrying Risk this stream
        SoftLandingReady = 78, // Soft Landing is on for this stream (if it gets deplatformed, half its Cash are banked)
        HypeSeatTaken = 79,    // Hype Men: a viewer a Hype Man brought in took a spare seat past the Sub Cap. Guest = viewer, A = the Hype Man's id, B = spare seats still free
        // --- Game modes (2026-11-16) ---
        StreamBought = 80,     // Endless: one more stream bought. A = Trophies paid, B = the run's streams now
        ShopViewerAdded = 81,  // Endless: a viewer was added to the shop. A = (int)GuestType, B = Trophies paid
        TrophiesBanked = 82,   // Endless: a scored stream banked Trophies. A = Trophies gained, B = Trophies banked now
        MemberStreamEnded = 83,// Teams: a member ended their side of the stream (it's scored when every member has). A = member
        RivalVictory = 84,     // Versus the AI: the rival won, so this season is lost. A = the rival's winning stream
        // --- Streamers added 2026-11-18 ---
        SubathonReady = 85,    // Subathon is on for this stream (the first viewer who would crash the server goes back to the queue)
        SubathonSaved = 86,    // Subathon: this viewer would have crashed the server and went back to the queue. Guest = viewer
        DoubleDownReady = 87,  // Double or Nothing is on for this stream. A = most extra Cash, B = Influence at stake
        DoubleDownPaid = 88,   // Double or Nothing paid off: the scored stream earned A extra Cash
        DoubleDownLost = 89,   // Double or Nothing: the stream failed and A Influence was lost
        // --- Community updates (2026-11-18) ---
        EarlyRetirement = 90,  // A Boomer's Early Retirement scored the whole chat right now (banked; the GuestScored events before it are that scoring). Guest = the Boomer, A = Cash, B = Influence
        BoomerStayed = 91,     // Early Retirement: the Boomer didn't retire this time (the Boomers' points saved it). Guest = the Boomer, A = the chance it had to retire (%)
        // --- Special event: the hidden auction (2026-11-26) ---
        AuctionWon = 92,           // This season won the hidden auction. Guest = the card won (card rewards), A = Cash paid, B = (int)AuctionReward, C = the team member who bid
        AuctionRiskReceived = 93,  // A rival won "+2 Risk for everyone else": this season's next streams start riskier. A = Risk a stream, B = streams
        AuctionRiskApplied = 94,   // This stream starts with the auction's Deplatform Risk. A = Risk, B = streams still to come after this one
        AuctionShieldApplied = 95, // This stream starts with the auction's Shield. A = Risk cancelled, B = streams still to come after this one
        // --- 2026-12-05 (second batch) ---
        FreeBuyArmed = 96,     // Student Discount: the next A viewers bought from the shop are free
        FreeBuyUsed = 97,      // Student Discount: this viewer was bought for nothing. Guest = the card, A = the price it would have cost, B = free buys left
        ReactReady = 98,       // React Content is on for this stream (the newest viewer in chat scores twice)
        ReactScored = 99,      // React Content: the newest viewer scored again. GuestId/Guest = that viewer, A = Cash, B = Influence
        SymphonyReady = 100,   // Retired 2026-12-30 with Ludwig van Streamhoven's Collab Symphony (never raised now; the value stays taken)
        BanClipViral = 101,    // Ban Speedrunner: removed with Remove a Viewer, the clip paid back the removal. Guest = the card, A = Cash gained
        AccountBurned = 102,   // Burner Account: burned for good and banked its cost. GuestId/Guest = the card, A = Influence banked
        // --- 2026-12-06 ---
        CopyPasted = 103,      // Copy Paste: a Copy Pasta card became another viewer. GuestId = the card, Guest = what it was (its kind before), A = the viewer it became, B = 1 for good / 0 this stream, C = the viewer copied (id)
        // --- 2026-12-07: AsmonPyrite's Unclean The Room ---
        UncleanReceived = 104, // Unclean The Room reached this season (a rival's, or your own): your removed cards come back for your next stream. A = the user's player index (-1 = this season's own), B = cards that will come back
        RoomUncleaned = 105,   // This stream started with the removed cards back in the Audience (they leave when it ends). A = cards back
        // --- 2026-12-20: the new streamers ---
        FlashSaleArmed = 106,  // The Lipstick Emperor's OMG, Buy It!: the next viewer bought in this shop costs A less Cash
        WorldTourArrived = 107, // Jinny Tea's IRL World Tour: this stream started with A viewers from the shop in the queue (temporary; they leave when it ends)
        // --- 2026-12-30 ---
        EasyInterview = 108,   // Soviet Softball's Easy Interview: GuestId/Guest = the Audience card that lost its Risk permanently, C = the member
    }

    public struct GameEvent
    {
        public GameEventType Type;
        public int GuestId;
        public GuestType Guest;
        public int A;
        public int B;
        public int C;

        public override string ToString() => $"{Type} guest={GuestId}:{Guest} a={A} b={B} c={C}";
    }
}
