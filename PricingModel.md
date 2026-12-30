# Pricing Model

*8 December 2026, updated 9 December (the Loyal Fan / Fish swap, Whale, Billionaire Benefactor, Burner Account, and Copy Pasta's permanent Trophy copies).* Every viewer card in the shop now gets its price from a formula: what the card prints and does. Nobody types roster prices any more. If you change a card's stats, action, Risk, Shield or communities, its price follows on its own.

- **Code:** `Assets/DeckParty/Scripts/Core/GuestPricing.cs`. Every value below is a named constant at the top of the file. `GuestInfo.Cost` asks this class.
- **Not priced by the model:** put-aside cards, the Bot token, the starting-only Ineffective Troll and the hidden auction's two special cards. They keep the price typed in `GuestCatalog` (`GuestInfo.PrintedCost`). The old typed prices of roster cards are still there too, but only for reference ("Old" in the table below).
- **Communities are read live.** If you move a card to another community in the Game Database, its price changes too, the same way on every player's machine.
- **Rounding:** prices round to the nearest whole Cash (halves round up). No card costs less than 1.

## 1. Your rules

| Mechanic | Price |
|---|---|
| Each printed Cash | +2 |
| Each printed Influence | +3 |
| A reward printed below zero | its negative value, then -1 more |
| Risk | -6 |
| Shield (cancels 1 Risk) | +6 |
| An action | +3 to +5 (see below) |
| Trophy viewer | +30 |
| Exactly 2 communities | +2 |
| Exactly 3 communities | +5 |
| Boomer | +2 (on top of the community count) |

**Actions, from +3 to +5.** The price follows how much control the action gives.

| Price | Actions | Why |
|---|---|---|
| +3 | Peek, Send Back, Early Retirement | Peek and Send Back only shape the queue. Early Retirement scores the chat early, but the card leaves for good. |
| +4 | Boot (remove one viewer), Upsell | One clean, targeted move. |
| +5 | Fetch (pick from the queue), Boot Pair, Keep the Peace, Copy Paste, Burn It | They pick the exact viewer, hit two viewers, clear all Risk, become another card, or turn the card into Influence. |

## 2. My additions for everything else

| Mechanic | Price | Reasoning |
|---|---|---|
| Brings a viewer into chat on joining | +3 per viewer | The guest takes a seat and scores on arrival, so it's worth about an extra small viewer. Generous Donator counts as bringing one. |
| A Hype Man's Fetch (since 9 December, second batch) | +3 | The viewer it picks from the queue scores on arrival, like a brought-in guest. Producer and Evangelist. |
| "Per X" reward (per empty space, per Risk, per risky viewer, per community) | the reward × **2** | Two of anything is a typical stream. Fewer would make these cards look free; more would overprice them in a full chat. |
| Bonus that needs a full chat (Promo Code User) | half its value | You won't fill the chat every stream. |
| Bonus that needs a chat of only Lurkers (Forever Alone, Terminally Online) | a quarter of its value | Very hard to set up on purpose. Their per-space Cash is priced on its own (×2). |
| +1 for good every entrance (Binge Bunny, Gen Z with Job), Affiliate's Checkout Code | the reward × **3** | A card shows up in roughly three streams during a run. |
| Group cards (Dancing Jen, Crypto Bro) | one card's share with 4 copies in chat | Group scoring only pays off with copies. 4 is where the table gets good. |
| Hate-Watcher's Risk on every other entrance | -3 | Half a Risk. |
| Ban Speedrunner's viral ban clip | +4 | Removing it pays twice the removal price in Cash, but the removal costs Influence first. |
| Distraught Cat (+1 Cash or Influence permanently per viewer who leaves) | +15 | Two leavers at the average of Cash and Influence, kept like every growth (×3). It was +5 while the gain lasted one stream (permanent since 22 December). |
| Copy Paste can copy a Trophy viewer for good | +10 on top of the action | Two Copy Pasta cards can mint a permanent Trophy viewer (9 December; it was +5 while a Trophy copy lasted one stream). |
| A one-off Influence payout (Burner Account's Burn It, +10 Influence) | +7 (`GuestPricing.BurnPayout`) | It comes once and the card is gone, so it's worth far less than an Influence printed for every stream; 7 puts the card at the 10 you set (9 December). |
| Keep the Peace clears every Risk | +6 on top of the action (a Shield) | It does at least what a Shield does. |
| Can't be removed, kicked or banned (Terminally Online) | -2 | Its Risk can never be taken out of chat. |
| 4 or more communities | +9 | No card has 4 yet. This continues the 2 → 5 steps. |

**Risky variants** (Bunker Billionaire, Terminally Online, Power-Tripping Mod, Data Broker, Tabloid Reporter) no longer take a flat -3. They are priced like any card: the original's rules, plus Risk at -6.

## 3. Every card

Sorted by new price. "Old" is the price before this change.

| Card | Old | New | Change | How the price is made |
|---|---|---|---|---|
| Ban Speedrunner | 4 | **1** | -3 | 1 Influence +3, Risk -6, viral ban clip +4 |
| Paid Sponsorship | 14 | **2** | -12 | 4 Cash +8, Risk -6 |
| Power-Tripping Mod | 6 | **2** | -4 | 2 Cash +4, Risk -6, action Boot +4 |
| Fish | 3 | **2** | -1 | 1 Cash +2 (9 December: it swapped with the Loyal Fan) |
| Loyal Fan | 2 | **3** | +1 | 1 Influence +3 (9 December: it swapped with the Fish) |
| Data Broker | 5 | **3** | -2 | 3 Cash +6, Risk -6, action Peek +3 |
| Chat Admin | 4 | **4** | 0 | 1 Cash +2, -1 Influence -3, negative Influence -1, action Boot +4, 2 communities +2 |
| Crypto Bro | 6 | **5** | -1 | group share at 4 copies (Cash) +4.5 (30 December: Cash, it was Influence) |
| Hate-Watcher | 5 | **5** | 0 | 4 Cash +8, Risk every other entrance -3 |
| Junior PR Manager | 5 | **5** | 0 | 2 Cash +4, -1 Influence -3, negative Influence -1, action Send Back +3, 2 communities +2 |
| Account Manager | 5 | **6** | +1 | 3 Cash +6, -1 Influence -3, negative Influence -1, action Style +4 |
| Degen Dog | 7 | **6** | -1 | 1 Cash +2, +1 Cash per community in chat +4 |
| Gen Z with Job | 12 | **6** | -6 | +1 Cash for good every entrance +6 |
| Influential Troll | 5 | **6** | +1 | 4 Influence +12, Risk -6 |
| Mildly Risky Collaborator | 9 | **6** | -3 | 3 Cash +6, 2 Influence +6, Risk -6 |
| Bot Detector | 8 | **7** | -1 | 1 Cash +2, action Boot Pair +5 |
| Bunker Billionaire | 7 | **7** | 0 | 1 Cash +2, Risk -6, Early Retirement +3, +1 Cash per empty space +4, 2 communities +2, Boomer +2 |
| Chat Arbitrator | 7 | **7** | 0 | -1 Influence -3, negative Influence -1, action Calm +5, clears every Risk +6 |
| Cybersecurity Engineer | 4 | **7** | +3 | 3 Cash +6, -1 Influence -3, negative Influence -1, action Peek +3, 2 communities +2 |
| PR Manager | 6 | **7** | +1 | 3 Cash +6, -1 Influence -3, negative Influence -1, action Send Back +3, 2 communities +2 |
| Promo Code User | 5 | **7** | +2 | 1 Cash +2, +3 Influence if chat is full +4.5 |
| Social Media Manager | 8 | **7** | -1 | 3 Cash +6, -1 Influence -3, negative Influence -1, action Peek +3, 2 communities +2 |
| Generous Donator | 5 | **8** | +3 | 1 Cash +2, 1 Influence +3, brings 1 +3 |
| Highly Risky Collaborator | 6 | **8** | +2 | 4 Influence +12, Risk -6, 2 communities +2 |
| Normie | 4 | **8** | +4 | 1 Cash +2, Shield +6 |
| Power User | 6 | **8** | +2 | 3 Cash +6, 3 Influence +9, set by hand -7 (10 December: buying one helps your rivals; it was 15) |
| Tech Admin | 9 | **8** | -1 | 2 Cash +4, action Boot +4 |
| Whale | 8 | **8** | 0 | 4 Cash +8 (9 December: Cash, it was Influence) |
| Marketing Manager | 5 | **9** | +4 | 4 Cash +8, -1 Influence -3, negative Influence -1, brings 1 +3, 2 communities +2 |
| Risky Orbiter | 7 | **9** | +2 | 2 Cash +4, 3 Influence +9, Risk -6, 2 communities +2 |
| Burner Account | 10 | **10** | 0 | 1 Cash +2, Risk -6, action Burn It +5, its one-off +10 Influence +7, 2 communities +2 |
| Producer | 3 | **10** | +7 | 2 Cash +4, -1 Influence -3, negative Influence -1, action Fetch +5, fetched viewer scores on arrival (Hype Men) +3, 2 communities +2 (Staff and Hype Men since 9 December, second batch; it was 5) |
| Affiliate | 8 | **11** | +3 | 1 Cash +2, Checkout Code (+1 Influence for good) +9 |
| Influential Isolationist | 7 | **11** | +4 | 1 Influence +3, +1 Influence per empty space +6, 2 communities +2 |
| Doomer | 7 | **12** | +5 | 1 Cash +2, +2 Cash per Risk +8, 2 communities +2 |
| Terminally Online | 5 | **12** | +7 | 1 Cash +2, Risk -6, +15 Cash with only Lurkers +7.5, +2 Cash per empty space +8, can't be removed -2, 2 communities +2 |
| Billionaire Benefactor | 9 | **12** | +3 | 4 Influence +12 (9 December: Core Fanbase, no Early Retirement) |
| Dancing Jen | 7 | **12** | +5 | group share at 4 copies (Influence) +12 (30 December: Influence, it was Cash) |
| Clip Reuploader | 10 | **13** | +3 | 2 Cash +4, Risk -6, Copy Paste +5, can copy a Trophy viewer for good +10 |
| Billionaire Isolationist | 10 | **13** | +3 | 1 Cash +2, Early Retirement +3, +1 Cash per empty space +4, 2 communities +2, Boomer +2 |
| Binge Bunny | 5 | **13** | +8 | 1 Cash +2, +1 Influence for good every entrance +9, 2 communities +2 |
| Boomer Troll | 13 | **13** | 0 | 3 Cash +6, 2 Influence +6, Risk -6, Early Retirement +3, 2 communities +2, Boomer +2 |
| Die Hard Fan | 7 | **13** | +6 | 2 Cash +4, 1 Influence +3, Shield +6 |
| Executive PR | 15 | **13** | -2 | 1 Cash +2, -1 Influence -3, negative Influence -1, Early Retirement +3, +2 Cash per risky viewer +8, 2 communities +2, Boomer +2 |
| Forever Alone | 8 | **13** | +5 | 1 Cash +2, +10 Cash with only Lurkers +5, +1 Cash per empty space +4, 2 communities +2 |
| Tabloid Reporter | 8 | **13** | +5 | 2 Cash +4, 3 Influence +9, Risk -6, brings 2 +6 |
| Master of Currency | 12 | **15** | +3 | 1 Influence +3, +2 Influence per risky viewer +12 |
| Distraught Cat | 7 | **15** | +8 | +1 Cash or Influence permanently per viewer who leaves +15 (22 December: the gain is permanent now; it was +5 while it lasted one stream) |
| Parody Account | 12 | **17** | +5 | 1 Cash +2, 2 Influence +6, Risk -6, Copy Paste +5, can copy a Trophy viewer for good +10 |
| Online Journalist | 11 | **19** | +8 | 2 Cash +4, 3 Influence +9, brings 2 +6 |
| Legacy Media Mogul | 16 | **22** | +6 | 4 Cash +8, 3 Influence +9, Early Retirement +3, Boomer +2 |
| Clippo The Clanker | 25 | **28** | +3 | -2 Cash -4, negative Cash -1, -1 Influence -3, negative Influence -1, Trophy +30, Early Retirement +3, 2 communities +2, Boomer +2 |
| Precocious Youth | 35 | **30** | -5 | Trophy +30 |
| Big Boomer | 29 | **32** | +3 | 1 Influence +3, Risk -6, Trophy +30, Early Retirement +3, Boomer +2 |
| Bigger Star | 35 | **33** | -2 | Trophy +30, brings 1 +3 |
| Internet Starpower | 45 | **36** | -9 | Shield +6, Trophy +30 |
| Senior Marketing Manager | 50 | **38** | -12 | 5 Cash +10, -1 Influence -3, negative Influence -1, Trophy +30, 2 communities +2 |
| Evangelist | 55 | **38** | -17 | Trophy +30, action Fetch +5, fetched viewer scores on arrival (Hype Men) +3 (it was 35 until 9 December, second batch) |
| Mainstream Celebrity | 54 | **41** | -13 | 4 Cash +8, 1 Influence +3, Trophy +30 |
| Platform Owner | 45 | **43** | -2 | 3 Influence +9, Trophy +30, action Boot +4 |

## 4. Worth a look in play

The formula only follows the rules above. These results are what those rules give, not my own judgment of the cards. Each one is easy to change.

- **Cheap risky cards.** Paid Sponsorship is now 2, Power-Tripping Mod 2, Data Broker 3, Burner Account 3 and Ban Speedrunner 1. Risk at -6 cancels most of what these cards print. If they sell too well, the simplest fix is to make `Risk` smaller (for example 5).
- **Ban Speedrunner trade.** You buy it for 1, then remove it with Remove a Viewer (5 Influence, +5 each later time) and get 10 Cash back. That swaps Influence for Cash at 2 to 1. The rising removal price limits it. Watch whether players farm it.
- **Burner Account** costs 10 and Burn It banks a flat +10 Influence (9 December; on 8 December it banked its own price, 3). So it's a straight 10 Cash to 10 Influence swap, minus the Risk it carries while in chat.
- **Trophy viewers got cheaper**, from 5 to 20 Cash less: Evangelist 55 → 35, Mainstream Celebrity 54 → 41, Senior Marketing Manager 50 → 38. Before, each Trophy card had its own price. Now every Trophy costs a flat +30 plus whatever else it does. If wins come too fast, raise `Trophy`.
- **Shields cost more.** Normie 4 → 8, Die Hard Fan 7 → 13. A Shield is worth as much as Risk costs (6), as you set it.
- **Hype Men cost more.** Marketing Manager 5 → 9, Online Journalist 11 → 19. Each brought-in viewer adds +3. **Tutorial:** in its third shop the player now can't afford the Marketing Manager (7 Cash), so Student Discount makes the Marketing Manager free, with its own panel ("Too expensive? Not now!"). The Online Journalist is the free card only for a player who could afford the Marketing Manager anyway. Streams 1 and 2 of the tutorial didn't change: the Chat Admin still costs 4, so 1 Cash is left and shop 2 still has nothing to buy.
- **The Producer is a Hype Man** (9 December, second batch): its Shoutout's viewer scores on arrival, so it went from 5 to 10, and the Evangelist from 35 to 38. It's the cheapest way to fetch exactly the viewer you want, and with the Marketing Manager it makes Corporate Synergy's Hype Men point.
- **Random Mix sales** (29 December): in half of all Random Mix games, 1 to 3 of the set's own cards cost 30% less (rounded down, at least 1 Cash off) for the whole game. The sale sits on top of the prices in this table, which don't change. Loyal Fan and Fish are never on sale. Details: `ShopSalesAndButtons_Guide.md`. In code, `PartyEngine.ShopPrice` gives a card's price in one season, and `ShopDiscounts.cs` holds the numbers.
- **Power User** costs **8**, set by hand (10 December). The formula gives 15 (+3 Cash and +3 Influence), but buying one helps your rivals: every copy anyone buys makes the next one stronger, and they can still buy that next copy this shop while you can't (one per player per shop). It's the only price set by hand: `GuestPricing.TryGetSetPrice` (the `s_SetPrices` table, with the reason). The breakdown still lists what the formula gives, then one line takes it to 8.

## 5. Changing it

- To change a value, edit the constant in `GuestPricing.cs`. Every card updates, and no other change is needed.
- To change one card, change what it prints in `GuestCatalog` or its communities in the Game Database. Don't type a price.
  - The exception is a card whose value the formula can't see, like the Power User (it helps your rivals). Add it to
    `s_SetPrices` in `GuestPricing.cs` with the price and the reason (10 December).
- A new card is priced with no extra work. A new passive rule needs one `case` in `GuestPricing.AddPassive`, or it's priced on its printed stats only. That's how Distraught Cat came out at 1 before it got its own line.
- Online play: the price is part of the rules, so a price change needs a new protocol version (the 9 December batch is `deckparty-41`; the Power User at 8 is `deckparty-44`).
