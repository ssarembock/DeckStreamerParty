# Pricing, Communities and Actives (8 December 2026, second batch)

This guide covers what changed in this batch, where to adjust it, and how to try each part in Unity. You can open it from **Deck Party > Open Pricing, Communities and Actives Guide**. The pricing rules have their own file, [PricingModel.md](PricingModel.md), which also opens from **Deck Party > Open Pricing Model**.

## 0. Before you play

1. **Run Deck Party > Setup > Build Everything.** It imports the strings in all 5 languages: 20 rows rewritten, 25 new, and the Communities rules text in How to Play updated.
2. **You don't need Rebuild Scenes and UI Prefabs.** The price sorter, the active badge on player cards and the empty-seat pop are all built at runtime.
3. **The Game Database updates itself once.** When it loads, it applies the community moves from section 3 (revision 13) to your own edits. Only the communities named in section 3 change on each card.
4. **Versions:**
   - The network protocol is now **deckparty-40**, because prices and rules changed and the player summary gained the actives count. Everyone in a lobby needs this build.
   - The save format is unchanged (21).

## 1. Hype Men donation pop-up

- **When the "one more Risk" warning is not showing**, the donation pop-up works as before: the guests' faces, "Thanks for the Donation!", then it fades.
- **When the warning is showing**, the warning stays as it is. Only the guests' takes fly up to the menu bar.
- **If the warning comes up during a donation**, the panel switches back to the warning.

**How to try it.** Get to 2 Risk in a stream, then add a Hype Man (Marketing Manager, Online Journalist). Do it once more at 0 Risk to compare.

## 2. Deplatform

- **The pause before DEPLATFORMED is now 0.6 s** (it was 1 s). Change it in **FX Library > Pacing > Deplatform pause**.
- **No more Deplatform or Server Down pictures.** Only the banner shows now.
  - The two fields are hidden in the Game Database's Stream Art and are marked "Unused".
  - Your images stay in the asset, in case you want them back.

## 3. Viewer cards and communities

### Community moves

These moves follow your table. Existing databases get them through revision 13.

| Card | Change |
|---|---|
| Mildly Risky Collaborator | Leaves the Boomers, joins the Troll Army |
| Paid Sponsorship | Leaves the Boomers, joins the Troll Army |
| Mainstream Celebrity | Leaves the Boomers, joins the Millennials |
| Master of Currency | Leaves the Boomers |
| Billionaire Isolationist | Leaves the Core Fanbase |
| Bunker Billionaire | Leaves the Core Fanbase |
| Doomer | Leaves the Millennials, joins Gen-Z |
| Highly Risky Collaborator | Joins the Troll Army |
| Risky Orbiter | Joins the Troll Army |
| Binge Bunny | Joins Gen-Z (keeps the Core Fanbase) |
| Affiliate | Joins Gen-Z |
| Billionaire Benefactor | Boomer only. It loses its own action, so it gets the Boomers' Early Retirement |
| Internet Starpower | Millennial only |

### Community rules

- **Troll Army.** With 2 or more different Troll Army viewers in chat, a scored stream earns +X Cash and +X Influence for every Risk in it, cancelled Risk included. X is the number of points, up to 5 (6 different Troll Army viewers).
- **Lurkers.** Each empty space earns +X Cash and +X Influence, where X is the number of points (up to 2).
- **Millennials.** When a Boomer retires, the heir gets +1 Cash, plus +1 Cash and +1 Influence per point (up to 2 points). The toast, the log and the stream summary show both amounts.
- **Gen-Z.** The growth now happens when the stream is scored, before the chat scores, so the new +1 counts in that same stream.
- **Boomers.** The community is now on or off. It has one point, which takes 2 different Boomers in chat.
  - Early Retirement always retires the Boomer. The 50% and 25% chances to stay are gone.
  - **Without the point**, every retiring copy takes its seat with it (Sub Cap -1 each), as before.
  - **With the point**, the seats stay. The Boomer and its seat leave the chat, the chat closes up, and a new empty seat pops in at the end.
  - The confirm dialog, the toast, the log, the stream summary and the Community Beats chip ("Seat stays" / "-1 seat") all say which case applies.

### Cards

- **Ban Speedrunner.** Removing it with Remove a Viewer now pays back **twice** the removal's Influence price as Cash.
- **Binge Bunny** now does what Gen Z with Job used to: +1 Influence for good every time it joins chat (up to 9). Its per-Loyal-Fan bonus is gone.
- **Gen Z with Job** now gets +1 **Cash** for good every time it joins chat (up to 9).
- **Forever Alone.** +1 Cash per empty space when scored, and +10 Cash more if only Lurkers are left in chat. Both apply together.
- **Terminally Online.** +2 Cash per empty space, and +15 Cash more if only Lurkers are left in chat.
  - Nothing can remove it: no kick of any kind (Mods, Gatekeepers, any action), no Remove a Viewer in the shop, no Temporary Ban.
  - The Remove a Viewer picker and the ban picker show it greyed out, with "Can't be removed" or "Can't be banned" across the card.
  - If the only viewers in chat that could be banned are ones like it, there is no Temporary Ban at all.

**How to try it.** In Free Play, use a custom set (Custom Set pop-up) with the cards you want to see, for example Terminally Online with a Chat Admin, or two different Boomers with a Millennial.

## 4. Pricing model

Every shop card is now priced by the formula in [PricingModel.md](PricingModel.md): your rules plus mine, the full price table, and the results worth watching.

**The tutorial changed with it.** In the third shop the Marketing Manager (now 9) costs more than the player has (7). The tutorial now uses Student Discount on it: "Too expensive? Not now!". A player who could afford it and bought it gets the Online Journalist free, as before.

**Prices follow communities.** A card's communities are part of its price. If you change a card's communities in the Game Database, its price changes too.

**Docs updated to match:**
- [StreamersViewersCommunities.md](StreamersViewersCommunities.md): every card's cost ("was N"), the changed card rules, and the section 4 community rules and member lists.
- [viewers.csv](viewers.csv): prices, communities, the changed descriptions and the Early Retirement notes.

## 5. Streamer actives in multiplayer

### The active badge

- When another player uses their streamer's active, an alert pops up just above their card in the Players panel. It shows the active's icon and name, in a darker shade of the streamer's colour.
- The icon then flies into the card's icon row and stays there as a badge.
- The badge lasts through the shop where the active was used and the player's next stream.
- Hovering the badge says who used which active and what it does.
- Your own uses get the badge without the alert.
- The alert follows the **Alert** switch in UI Skin > Players panel alerts (Deplatformed / Server Down / actives). The icon is the UI Skin entry **Action button icon** (a star while it's empty).
- This works online, in couch play and in Versus the AI.

### Hits from rivals

Actives that hit you are now announced at the start of your next stream, after the stream-count pop-up:

| Active | Banner |
|---|---|
| Fate's **Raid** | "RAIDED!", now naming who raided you. |
| EthicalFboi's **Wealth Tax** (new) | "TAXED!": who taxed you and how much Influence it took since your last stream. |
| AsmonPyrite's **Unclean The Room** | "ROOM UNCLEANED!": who did it and how many removed viewers are back. This used to be a toast. |

The hidden auction's Risk and Shield banners also wait for the stream-count pop-up now, instead of cutting it off.

**How to try it.** Use two players online (MPPM), or Couch Competitive. Pick Fate, EthicalFboi or AsmonPyrite, use the active on the other player in the shop, and watch the other player's next stream start.

## 6. How to Play: sort by price

How to Play > Viewers has a small icon button at the top right, level with the filter. It has no text; hover it for a tooltip.

- One click sorts by price, high to low (the long bar is on top).
- A second click sorts low to high (the bars flip).
- A third click goes back to the game's order (the bars are faded).

The filter still works with any order. The button takes the filter's colours from UI Skin > How to Play viewer filter.

## 7. My judgment calls (tell me if any is wrong)

1. Early Retirement always retires now. Your "on or off" for the Boomers is read as: the point keeps the seats.
2. Binge Bunny keeps the Core Fanbase as well as joining Gen-Z, and loses its old per-Loyal-Fan bonus.
3. Forever Alone's +10 and its per-space Cash both apply.
4. "+X Cash and +X" for the Lurkers is read as +X Cash and +X Influence.
5. Terminally Online's "can't be kicked out" covers every way out of chat except the end of the stream.
6. The active badge stays through the shop and the next stream. Your own uses get the badge without the alert.
7. Pricing calls are in [PricingModel.md](PricingModel.md), section 4.
