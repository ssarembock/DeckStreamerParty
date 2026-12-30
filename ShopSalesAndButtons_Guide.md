# Random Mix sales and shop button size (29 December)

Menu: **Deck Party > Open Shop Sales and Button Size Guide**.

What changed:

1. **Random Mix sales.** In some Random Mix games, a few cards cost 30% less for the whole game.
2. **Shop buttons.** Every shop toolbar button is now the same width and height, and each one can have a hover graphic.

**In Unity:** run **Deck Party > Setup > Build Everything** once, for the two new strings. No Rebuild is needed. The
built-in shop card (used only when UI Skin > Shop has no card prefab) gets its badge at the next Rebuild.

---

## 1. Random Mix sales

### The rules

| | |
|---|---|
| **Which games** | Random Mix only: its Puzzles level, Endless, Versus the AI, couch play and online lobbies. The preset sets, Open Lobby, the custom set and the tutorial never have a sale. |
| **How often** | Rolled once, when the game's shop is made. Out of 100 games: 50 have no sale, 39 have 1 card on sale, 10 have 2, and 1 has 3. Three is the most. |
| **How much** | 30% off, rounded down, and always at least 1 Cash off. |
| **How long** | The whole game. The sale is saved with the game, so Continue keeps it. |
| **Which cards** | Any of the cards the Random Mix picked, Trophy viewers included. Never Loyal Fan or Fish (they're in every shop), and never a card that costs 1 (it would be free). |
| **Multiplayer** | Everyone in the match shares one shop, so everyone gets the same cards on sale. |

Some prices:

| Price | 2 | 3 | 5 | 7 | 10 | 13 | 20 | 35 | 41 |
|---|---|---|---|---|---|---|---|---|---|
| **On sale** | 1 | 2 | 4 | 5 | 7 | 10 | 14 | 25 | 29 |

Other price changes work from the sale price:
- The Lipstick Emperor's **OMG, Buy It!** takes its 4 off the sale price.
- The Student's **Student Discount** still makes the next card free.
- A rival's surcharge is added to the sale price.

Cards added with Endless's **Add a Viewer to the Shop** are never on sale.

### Where players see it

- **The card's price** shows the old price struck through and faded, then the sale price. It looks like The Student's
  Student Discount (~~10~~ 7). No setup needed: the card's **Price** part does it by itself.
- **The Discount Badge** on the card, if your card prefab has one (next section).
- **The hover pop-up** shows the sale price next to the name. (Updated 30 December: no struck price and no "30% off" line
  any more; the badge on the card says it's on discount. See `DiscountsPowerUserAndEndless_Guide.md`.)

Cards outside the shop never show the sale: the Audience view, the pickers, the character set screen and the auction.

### Adding the badge to your card prefab

The badge is an extra "on sale" tag. The game switches it on only on cards that are on sale.

**The quick way.** In **UI Skin > Shop > Viewer cards**, under **Card prefab**, press **Add the discount badge**. You
can also select the prefab in the Project window and choose **Deck Party > Shop > Add Discount Badge**. Either one adds:
- **DiscountBadge**: a red rounded tag on the bottom-right corner of the picture, switched off;
- **DiscountText** inside it, reading "Sale" (it read "-30%" before 30 December).

Both are placed above the card's content and under the can't-buy veil. Restyle, move or replace them as you like. If
the prefab is open in Prefab Mode, the change is made there (Ctrl+Z undoes it): save the prefab afterwards.

**Your own child.** Add any object to the card and do one of these:
- name it **DiscountBadge** (or Discount, Discounted, Sale, SaleBadge; case doesn't matter);
- or add a **Shop Card Part** component and pick **Discount Badge**.

Leave it switched off in the prefab.

For the badge's text, put a TextMeshPro text inside the badge and either:
- name it **DiscountText** (or SaleText, DiscountLabel);
- or give it a Shop Card Part set to **Discount Text**.

The game writes the text in the player's language (CSV row `shop.sale_tag`: "Sale" since 30 December; it never says
by how much). Leave the text out if
your badge art already says it.

Things to know:
- **The UI Skin's part list** shows "Discount Badge" under **Found** once the game can see it.
- **Room for two numbers.** The Price needs room for both prices, because the price never wraps onto a second line.
  If your Price box is narrow, turn on **Auto Size** on that text.
- **Grey-out.** When the player can't afford a card, the badge greys out with the rest of the card. To keep it bright,
  add a **Grey Out Ignore** component to the badge.

### Trying it out

Half of Random Mix games have no sale, so there's a testing menu: **Deck Party > Testing > Random Mix Sales**.

| Choice | What it does |
|---|---|
| **Always 1 / 2 / 3 Cards on Sale** | Every new Random Mix game in this editor puts that many cards on sale. |
| **Normal Chances** | Back to the normal chances. |

A tick shows the current choice. Notes:
- It stays on through Play until you change it or close the editor.
- It only affects a game when the game is made, so start a new run: a saved game keeps its own sale.
- Online, it works on the host's editor.

### Changing the numbers

They're constants at the top of `Assets/DeckParty/Scripts/Core/ShopDiscounts.cs`:

| Constant | Meaning |
|---|---|
| `Percent` | How much is off (30). |
| `MinimumDiscount` | The least that comes off (1). |
| `MaxCards` | The most cards on sale (3). |
| `OneCardChance`, `TwoCardsChance`, `ThreeCardsChance` | Chances out of 100 (39, 10, 1). The rest of the 100 is the chance of no sale. |

`ShopDiscounts.AppliesTo` decides which sets can have a sale, and `CanGoOnSale` decides which cards can be picked.

Changing a number changes the rules, so online play also needs a new protocol version (`NetworkService.ProtocolVersion`).

---

## 2. Shop buttons: one size for all

### What was wrong

The six toolbar buttons are Streamer active, Raise Sub Cap, Remove a Viewer, Go Live / Ready, and Endless's Add a
Stream and Add a Viewer to the Shop. They weren't built at the same size:
- Go Live was 240 x 104.
- The others were 170 to 210 wide and 96 tall.

Your button art isn't 9-sliced, so each button took the art's proportions at its own height. Go Live came out 226 x 104
and the others about 208 x 96. The Ready and Remove a Viewer art is also 2 px wider than the rest (422 instead of 420).

When the row was short, for example in Co-op Endless with the side panel showing, the row also squeezed every button.

### What it does now

**UI Skin > Shop > Toolbar buttons** starts with a new **Button size** box:

| Setting | What it does |
|---|---|
| **Same size for every button** | On by default, and switched on once in your skin. Every toolbar button, the Ready look included, takes the one size below. |
| **Button size** | 0 x 0 = automatic: 96 tall, with the width that fits the widest of your button pictures at that height. With your art that's **209 x 96**; without art it's 210 x 96. Type a width and height to choose your own. The box under it says the size in use. |

While it's on, each button's own **Shape > Size** is greyed out. Untick **Same size for every button** to size the
buttons one by one again, as before.

The buttons are never squeezed any more. In a short row, the space between them and the "waiting for others" text give
way instead. With all six buttons and the side panel, the row still fits.

Go Live is now 96 tall like the others (it was 104). The shop timer above it follows the button.

### Hover state (added the same day)

Each button in **UI Skin > Shop > Toolbar buttons** now has a **Hover state** block, just above **Pressed state**:

| Setting | What it does |
|---|---|
| **Hover background art** | The button's background while the pointer is over it. Draw it at the same size as the **Background art**. Like the other art, it shows in its own colours. |
| **Hover inside colour** | Tick it to colour the inside while hovered: a tint on your hover art, or the colour of the built-in shape. |
| **Hover icon offset** | Where the icon (and the text beside it) sits while hovered, measured from the middle like **Icon offset**. 0 leaves the icon where it is at rest. |

When the hover look shows:
- **The controller selector counts.** Moving the selector onto a button shows its hover look too.
- **Only when the button can be used.** No hover look while you can't afford it or it isn't your turn. It also appears
  or disappears by itself if that changes while the pointer is over the button.
- **Held down.** The **Pressed state** wins when it has art or a colour. If it has neither, the hover look stays while
  the button is held.
- **Go Live** shows no hover look once it's locked in its Ready look.

The button still grows a little under the pointer, as before. Leave the hover art and colour empty and nothing else
changes.

### Checking the buttons' colours (added the same day)

The button art should reach the screen exactly as you exported it. Nothing in the game tints it at rest, and the
imported textures match your PNGs pixel for pixel. To check what actually reaches the screen:

1. Press Play and open the shop (or a stream, for Add Viewer / End the Stream).
2. Pick **Deck Party > Testing > Check Button Colours**.

For one frame it draws small swatches over the top-left of the menu bar: each button's art on its own, a plain colour
and a grey. It then reads the finished frame. The report goes to the Console and is copied to the clipboard. For each
button it shows:
- the colour in your PNG and the colour on screen at the same spot;
- the same art drawn on its own on top of everything;
- the image colour, button tint, opacity and material;
- anything drawn over that spot.

The last line of the report says where the change happens:
- **On the button:** a tint, a fade, or a layer drawn over it, named in the report.
- **In Unity's drawing:** the art comes out different even on its own.
- **After Unity:** every number matches. Windows (HDR, Night light, Auto colour management, a monitor colour profile),
  the graphics card's colour settings, or comparing with a colour-managed app like Figma then explains the difference.

---

## 3. Versions

- **Save format v23:** saves now include the cards on sale. Games saved before this have no sale and keep their old
  prices.
- **Protocol deckparty-47:** everyone in an online match needs this build.

---

## 4. Calls I made (tell me if you want them changed)

- **Only Random Mix.** It's the only random set. The custom set is the player's own pick, so it has no sale.
- **50% per game, not per shop visit.** You asked for the sale to last the whole game, so it's rolled once, when the
  game's shop is made.
- **"30% rounded down, at least 1"** is read as: the amount off is 30% rounded down, and at least 1. A 5-Cash card
  costs 4. The other reading, the sale price rounded down, would make it 3.
- **Trophy viewers can be on sale.** That's the biggest saving (35 becomes 25). I can leave them out if that's too strong.
- **Loyal Fan, Fish and 1-Cash cards are never on sale.**
- **Endless's added shop cards are never on sale.**
