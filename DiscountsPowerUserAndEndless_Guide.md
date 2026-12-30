# Discounts, the Power User, custom set discounts and the Endless pop-up (30 December, fourth batch)

Menu: **Deck Party > Open Discounts, Power User and Endless Guide**.

Four changes. **In Unity:** run **Deck Party > Setup > Build Everything** once. It imports the new text and removes the
deleted row from the string tables. No Rebuild is needed. A Rebuild only touches the built-in card's badge, which your
card prefab replaces anyway: "Sale" instead of "-30%" as its placeholder, and a little wider for longer words such as
the Tamil one. The game writes the badge text itself.

The network version is now **deckparty-50** and the save format **v24**. Old saves still load. Everyone in an online
match needs this build.

## 1. Discounts never name their rate

A card on discount (a Random Mix sale, or a custom set's pick, see section 3) still costs 30% less. The game no longer
says how much less:

- **Hover pop-up in the shop:** the title shows just what the card costs now. The struck-out old price and the green
  "On sale all game: 30% off." line are gone. The card's own badge says it's on discount.
- **Discount Text on the card:** it says **Sale** (CSV `shop.sale_tag`, 8 languages) instead of "-30%". Your card
  prefab's badge uses an icon with no text, so nothing changes there.
- **The card's price** still shows the old price struck through before the new one (~~10~~ 7). That's the discount
  applied, not explained. Say if you'd rather show only the new price.

I found no other player-facing text about the rate (How to Play, the Random Mix description and the tutorial don't
mention sales).

**Reminder about your card prefab:** your `DiscountBadge` object still has a **Shop Card Part** set to **Shield Badge**.
Set its **Part** to **Discount Badge** (or remove the component), and untick the object, or the badge won't follow the
discount.

## 2. The Power User skips a shop after a purchase

Before: one Power User per player in each shop, so you could buy one every shop.
Now: buy one, then **the next shop won't sell you another**; the shop after that will.

| Shop | You |
|---|---|
| 1 | buy a Power User |
| 2 | can't buy one (the card is greyed out) |
| 3 | can buy one again |

Everything else is the same: the +1 Cash / +1 Influence growth for every copy bought in the match, the stack (4, plus 2
per other player), the price (8). Other players have their own wait; in a team each player waits on their own.

- **Hover pop-up rule line:** "After you buy one, you can buy another 2 shops later."
- **While you wait,** the pop-up's orange line and a click on the card say "Power User: you can buy another 2 shops
  from now" (in the shop where you bought it), then "1 shop from now" (in the next shop).
- **AI:** Versus the AI's rival follows the same rule.

The wait is `GameRules.PowerUserShopCooldown` (1 shop skipped). Set it to 0 to go back to one per shop, or 2 to skip
two shops.

## 3. Custom set: three states per card

The Custom Set pop-up no longer draws a green outline or a tick on picked cards. Only the darkening shows what's in:

| Clicks | The card | In the game |
|---|---|---|
| 0 | darkened | not in the shop |
| 1 | normal | in the shop |
| 2 | normal, with its **Discount Badge** | in the shop, on discount for the whole game |
| 3 | darkened again | not in the shop |

- The line under the title says so: "Click a viewer to add it, again to discount it, and again to remove it."
- **Loyal Fan and Fish** are always in, so a click puts them on discount, and the next click takes them off it again
  (with the "always in every set" note).
- **Select All** picks every card and keeps your discounts. **Clear All** removes everything, discounts too.
- **Hover pop-up** on a discounted card shows its discounted price.
- The **character set screen** shows the discounted cards with their badge too. In a **lobby**, the other players see
  the host's discounted cards with the badge.
- Discounts are saved with the set, so the pop-up opens on them next time.
- **In the game,** the discounted cards cost the same as a Random Mix sale (30% less, at least 1 Cash off) from the
  first shop to the last, for everyone sharing the shop: online, couch, Versus the AI, the Campaign's Custom Game and
  Endless.
- A card whose price can't go lower (1 Cash) skips the discount click: the second click takes it out.

**Card prefab without a Discount Badge:** the pop-up puts its own red "Sale" tag on the card's bottom edge instead.
Its colours are in **UI Skin > Custom set pop-up > Cards** ("Discounted: Sale tag", "Discounted: tag text"). The old
"Picked: outline" and "Picked: badge" settings are gone from that section.

**To check:**
1. Open the Custom Set pop-up and click a darkened card three times: normal, badge, darkened.
2. Use the set with two discounted cards and start a game.
3. In the shop, those two cards have the badge and the struck price.

## 4. Endless asks Continue or New Run

The **New Run** button under the Endless card is gone. Clicking **Endless** (mouse, keyboard or pad):

- **with a run in progress,** a pop-up: **Endless Run in Progress**, "You're on stream 7 of 23. Continue this run, or
  start a new one? A new run replaces it once it begins." with **Continue**, **New Run** and **Cancel**.
  - **Continue** carries on with the saved run.
  - **New Run** goes to the character sets. The old run is only replaced once the new one actually starts, so backing
    out of the character sets keeps it.
  - **Cancel** (or Esc) stays on the mode screen.
- **with no run,** it goes straight to the character sets, as before.

The "Run in progress: Stream 7/23" line under the card stays.

## Calls I made

- **Badge word:** "Sale" (short enough for the badge in every language) rather than "Discount". It's CSV row
  `shop.sale_tag`, so you can change it there.
- **Struck price on the card kept** (only the pop-up lost its rate). Say if you want the card to show only the new price.
- **Loyal Fan and Fish can be discounted** in a custom set (Random Mix never puts them on sale). Say if you'd rather
  lock them out of discounts.
- **No limit** on how many cards a custom set can discount (Random Mix puts at most 3 on sale).
- **The Power User's price stays 8** even though it's now bought less often. `PricingModel.md` hasn't changed.
- **The previous batch was dated 31 December by mistake**; its guide, `CLAUDE.md` and the code comments now say 30
  December.
