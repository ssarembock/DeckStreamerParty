# Shop look and your own shop card prefab

How to restyle the shop with **UI Skin > Shop**, and how to set up your own viewer card prefab.

Run **Deck Party > Setup > Rebuild Scenes and UI Prefabs** once first. It builds the new shop toolbar (prices above
the buttons) and connects the buttons to the UI Skin.

---

## 1. Where the settings are

Select the UI Skin (**Deck Party > Select UI Skin**) and open **Shop (buttons, prices, viewer cards)**.

The section has three parts:

- **Toolbar buttons:** one block per button (Streamer active, Raise Sub Cap, Remove a Viewer, Go Live). The contents of each button are centred together. The Streamer active button, at the left end, shows the streamer's portrait and the active's icon, with no text by default.
- **Prices above the buttons.**
- **Viewer cards:** your own card prefab, the card sizes, the built-in card's shape and piles, and the card colours.

Anything left empty, at 0 (or -1 where noted) or unticked keeps the built-in look. To undo a change, clear it.

Colour settings are a tick plus a colour box. Picking a colour ticks the box. Unticked means the game's own colour
applies.

---

## 2. Toolbar buttons

Each button block has a **Find** button that selects the button in the open Game scene. The shop panel (`Planning`) is
switched off in the scene. Switch it on to see the buttons while you work, and off again before you save.

| Setting | What it does |
|---|---|
| **Icon > Art** | Replaces the icon on this button only. Empty uses the icon entry further down the UI Skin. That entry may be shared with other places in the game. |
| **Icon > Colour** | Tints the icon. Unticked, your own art keeps its colours. |
| **Icon > Size** | The icon's width and height in pixels. |
| **Text > Shows** | **Built In:** the game's numbers (+1 on Raise Sub Cap, -1 on Remove a Viewer; nothing on the Streamer active and Go Live). **Words:** a short word in the player's language ("Use", "Sub Cap +1", "Remove", "Go Live"). **Custom:** your own text, the same in every language. **None:** only the icon, centred. |
| **Text > Colour / Font size** | The button's text. |
| **Shape > Background art** | The button's shape. Use a 9-slice sprite (set its borders in the Sprite Editor) so the corners don't stretch. |
| **Shape > Inside colour / Border colour / Border width** | The button's colours and outline. To show background art exactly as drawn, set Inside colour to white (ticked) and Border width to 0. |
| **Hover state** | Since 29 December: **Hover background art**, **Hover inside colour** and **Hover icon offset**, used while the pointer or the controller selector is over a button that can be used. See `ShopSalesAndButtons_Guide.md`, section 2. |
| **Shape > Size** | The button's width and height. Since 29 December this is greyed out while **Button size > Same size for every button** (at the top of Toolbar buttons) is ticked, which it is by default: every button then takes that one size. Untick it to size buttons one by one again. The Streamer active button holds the streamer's 76 px portrait as well as the icon, so keep it at least about 170 px wide. |

The Streamer active and Go Live buttons are filled with the site accent colour and have no border. Tick their Inside colour to change it. The portrait's ring is the **Avatar ring** entry in the UI Skin.

The **Words** text for each button is in `Resources/Localization/AudienceCapture_Strings.csv`. The keys are
`shopbtn.power`, `shopbtn.raise_cap`, `shopbtn.remove` and `shopbtn.go_live`. Edit the word in
all five languages.

## 3. Prices above the buttons

The Streamer active, Raise Sub Cap and Remove a Viewer show their Influence price just above the button. The price turns red when you can't
afford it.

| Setting | What it does |
|---|---|
| **Font size** | The price's size (built-in 26). |
| **Gap above the button** | Pixels between the price and its button (built-in 6). |
| **Colour** | The price's colour (built-in: the shop's text colour). |
| **Colour when too expensive** | The colour when you're short of Influence (built-in red). |

The price texts are also listed in **UI Skin > Text Colours** (Shop > ... > Cost). A colour set there wins over these
settings, including the red.

---

## 4. Viewer cards: sizes, built-in card, colours

| Setting | What it does |
|---|---|
| **Narrowest / Widest** | The card width range. The shop fits as many columns as it can (built-in 160 to 196 px). |
| **Height / width** | The card's proportions. Built-in is 1.4; 0 with your own prefab uses that prefab's proportions. |
| **Space between** | The gap between cards, across and down (built-in 38 x 36). |
| **Extra space between rows** | Added between one row of cards and the next, on top of the space down, so the card piles above each card don't crowd the row above. -1 = built-in (32 px); 0 = none. |
| **Space above the first row** | The gap between the top of the card area and the first row (the first row's card piles peek into it). -1 = built-in (30 px plus the extra space between rows, so the first row gets the same extra room as the others); 0 = none. |
| **Hover growth** | How much a card grows under the pointer (built-in 1.04; 1 = not at all). |
| **Shape** *(built-in card)* | A 9-slice sprite for the card's outline and inside, for example rounded corners. It's also used for the card backs in the pile. |
| **Border width** *(built-in card)* | The card's outline (built-in 3; 0 = none). |
| **Hide the card piles / Pile step** *(built-in card)* | Hides the card backs stacked above each card, or changes how far each one peeks out (built-in 7). |
| **Trophy card border, Price, Price too expensive, Copies left, Last copy, Sold out, Can't-buy veil** | Colours for any card, yours included. |

The built-in card's inside, border and text colours are in **Site Colours > Shop tiles** and **Text Colours > Shop
tiles**.

---

## 5. Your own card prefab

### Quick start

1. Make the template: **Deck Party > Shop > Create Shop Card Template**, or **Make a template prefab** in UI Skin >
   Shop. It's saved to `Assets/DeckParty/Prefabs/Custom/ShopCardTemplate.prefab`. Each new one gets its own name, so
   it never overwrites an earlier one.
2. Open it (double-click) and design your card. Move, resize, restyle and replace anything. Keep each part's object
   name or its **Shop Card Part** component, so the game knows what it is.
3. Drop the prefab on **UI Skin > Shop > Viewer cards > Card prefab**. Under the field, the inspector lists the parts
   it found and warns about anything a card needs.
4. Press Play and open the shop.

To go back to the built-in card, clear the **Card prefab** field.

You can also duplicate `Assets/DeckParty/Prefabs/UI/ShopItem.prefab` (the built-in card, already wired up) into
`Prefabs/Custom` and edit the copy. Don't edit `ShopItem.prefab` itself: a rebuild regenerates it. Your prefabs in
`Prefabs/Custom` are never touched by a rebuild.

### Cards made from the older template

Templates made before 12 November have **Stats** as one text, with icons for Cash, Influence and Risk. New templates split
it into two numbers with no icons: a **Cash** text and a **Influence** text inside a **Stats** group. Risk is left out,
because the Risk Badge already shows it.

To change an older card, either:
- select the prefab in the Project window and choose **Deck Party > Shop > Split Stats into Cash and Influence**; or
- press **Split Stats into Cash and Influence** under the **Card prefab** field in UI Skin > Shop. The button only shows
  when the card has the old Stats text.

Stats keeps its place and size and becomes the group. The two new texts copy your old Stats text's font, size, colour
and bold, and each fills half the group. Your other changes to the card stay as they are. If the prefab is open in
Prefab Mode, the change is made there (Ctrl+Z undoes it): save the prefab afterwards.

### Rules for the card's root

- The root needs a **RectTransform**, anchors in the **middle**, and a fixed **Width** and **Height**. That's the size
  you design at. The template is 180 x 252.
- The shop scales the whole card, as one piece, to fit its slot in the grid. Your texts and pictures keep their
  proportions, and the card's Width/Height ratio sets the grid's proportions (unless you set Height / width in the
  skin).
- If the root's anchors stretch, the card is treated as 180 x 252.
- **No Canvas** inside the card: it lives in the shop's canvas.
- Use **TextMeshPro** texts. The price and stats contain small icons, which only TextMeshPro can show. Use the
  project's fonts (`Assets/DeckParty/Fonts`), which include Chinese and Russian.
- The game adds what a card needs if it's missing: the click (Button), the hover growth and the hover tooltip with the
  viewer's details.

### How the game finds each part

Each part is found in one of two ways:
- **A Shop Card Part component** on the object (Add Component > Shop Card Part, then pick its **Part**). This is the
  safest way.
- **The object's name**, exactly the part's name (case doesn't matter).

Whatever you type or place is a placeholder. The game replaces it for each viewer when the shop draws. Objects that
aren't parts (decorations, extra labels, backgrounds) are left as you made them.

| Part | Put it on | What the game does | Other names it accepts |
|---|---|---|---|
| **Background** | Image | The card's inside. It's what you click, so leave **Raycast Target** on. **Required** (or an Image on the root). | |
| **Frame** | Image | The card's outline. The game turns it gold on Trophy viewers. | |
| **Portrait** | Image | The viewer's picture or animation. Put it inside its own frame object: the purchase flourish flies from that parent. **Recommended.** | Art |
| **Placeholder** | Image | Shown instead of the picture while a viewer has no art, tinted in the viewer's colour. | |
| **Initials** | Text | The viewer's initials, shown on the placeholder. | |
| **Name** | Text | The viewer's name. | ViewerName |
| **Description** | Text | What the viewer does (the card description; it can be long). | |
| **Stats** | Text | What the viewer scores on one line, with icons: Cash, Influence and Risk. The template doesn't use it (see Cash and Influence below). | |
| **Cash** / **Influence** | Text | Just the number the viewer scores, no icon (+2, +1, 0). Group cards (Dancing Jen's Cash, Crypto Bro's Influence) show **+X** since 2026-11-28; their steps are in the hover pop-up. Auto Size still helps for big numbers. In the template they sit in a group named **Stats**: Cash on the left, Influence on the right. The group itself is just a holder. | |
| **Action** | Text | The name of the viewer's action; empty when it has none. | |
| **Price** | Text | The Cash icon and the price. The game colours it: your text colour if you can afford it, red if you can't. **Recommended.** | Cost |
| **Copies Left** | Text | How many are left to buy ("×3"); empty for Trophy viewers, which never run out. Turns orange on the last copy and red when sold out. | Left, Copies |
| **Communities** | An empty object | Its child Images become the community icons, in order (three is plenty). Unused ones hide. Hovering one explains the community. | |
| **Trophy Badge** | Any object | Shown only on Trophy viewers. | Trophy |
| **Risk Badge** | Any object | Shown only on viewers that add Deplatform Risk. | |
| **Shield Badge** | Any object | Shown only on viewers that cancel Deplatform Risk (negative Risk), for example a shield icon. The template puts it in the Risk Badge's spot, since no viewer has both. | Shield, CancelsRiskBadge |
| **Action Badge** | Any object | Shown only on viewers with an action. | |
| **Cant Buy Veil** | Image | Laid over the card while you can't buy it. Leave the Image switched off; the game switches it on. The colour can be set in the skin. | Veil, Dim |
| **Sold Out** | Any object | Shown when none are left. Leave it switched off. | |
| **Discount Badge** | Any object | Shown only on cards on sale for the whole game (Random Mix shops, since 29 December). The Price already strikes the old price through by itself; this is the extra "on sale" tag. Leave it switched off. See `ShopSalesAndButtons_Guide.md`. | Discount, Discounted, Sale, SaleBadge |
| **Discount Text** | Text | How much is off ("-30%", from the CSV row `shop.sale_tag`). Put it inside the Discount Badge. Optional: leave it out if your badge art already says it. | SaleText, DiscountLabel |
| **Pile Card** | Any object | One card back of the pile behind the card. Give each an **Order** (1 = nearest the card). The game shows one per copy left after the top card, so the pile shrinks as the shop runs out. Place them yourself, and put them before the card's body in the hierarchy so they draw behind it. | PileCard1, PileCard2... (by name) |
| **Anim Root** | Any object | The part that bounces when you buy the card. Default: the whole card. If you have piles, use a "Body" object holding everything except the piles (as the template does). | |

Every part is optional except Background. A part you leave out simply doesn't show (for example, no Name means no
name on the card; it's still in the hover tooltip).

### Wiring by hand (optional)

You can also add a **Shop Item View** component to the card's root and drag objects into its fields. The game only
looks up parts for the fields you leave empty.

### Action outline (the inner outline on viewers with an action)

A glowing line just inside the card's edge that lights up (fading in) only on viewers that have an action. It comes
from an **Inner Outline** component (its own shader, `DeckParty/UI/Inner Outline`) on an object called
`ActionOutline`.

- **New templates** already have it, in the Body above the card's content and under the can't-buy veil.
- **Cards you already made:** select the prefab and choose **Deck Party > Shop > Add Action Outline**, or press **Add
  the action outline** under the Card prefab field in UI Skin > Shop. It follows your Frame's place and size and goes
  under the veil. If the prefab is open in Prefab Mode, save it afterwards.
- **By hand:** add an empty object covering the card (or its frame), above the content, and give it **Add Component >
  Deck Party > Inner Outline**.

Select the ActionOutline object in the prefab editor to adjust it. Changes show live while **Preview In Editor** is on. The pulse and the rotating colours only move in the Scene view while it redraws: turn on **Always Refresh** in the Scene view's effects menu (the picture icon in its toolbar) to watch them.

| Setting | What it does |
|---|---|
| **Show When** | **Viewer Has Action** (shop cards: only on viewers with an action) or **Always**. |
| **Preview In Editor** | Keeps it lit while you edit, so you can see your changes. It doesn't affect the game. |
| **Fade Time** | Seconds to fade in or out. |
| **Outline Colour** | The line's colour. It's an HDR colour: raise the intensity above 1 for a brighter line. |
| **Width** | The line's thickness, in card pixels. |
| **Inset** | How far inside the edge the line starts, in card pixels (for example your frame's border width). |
| **Corner Radius** | The roundness of the corners, in card pixels. Match it to your frame art. |
| **Softness** | 0: a crisp line. 1: the line fades out across its whole width. |
| **Opacity** | The strength of the whole effect. |
| **Glow Width / Glow Strength** | A soft light that fades further into the card (Glow Width 0 = no glow). |
| **Pulse Speed / Pulse Amount** | A slow breathing pulse: pulses per second, and how much it dims (0 = steady). |
| **Rotating Colours** | Tick it to fade the outline between **Outline Colour** and **Second Colour** in a wave that travels round the border. |
| **Second Colour** | The colour the wave fades to (HDR, like Outline Colour). |
| **Rotation Speed** | Turns round the border per second. Negative: the other way. 0: the colours stay still. |
| **Colour Repeats** | How many times the two colours repeat round the border (1 to 8). |
| **Colour Sharpness** | 0: one long smooth fade between the colours. 1: almost hard bands of colour. |
| **Border Size** | How far in from the edge the effect reaches, in card pixels (from where the line starts, after the Inset). Everything closer to the centre stays clear, so the rotating colours only show along the border. It follows the card's shape, so the border is equally thick all the way round. 0: no limit. |
| **Border Fade** | How softly the effect fades out at the border's inner edge, in card pixels (0: a hard edge). |
| **Color** | Tints the whole effect (white keeps the Outline Colour as it is). |

The outline is drawn over whatever is below it in the hierarchy, so keep the object above the card's content. Several
outlines on one card all follow the same rule (for example a second one set to Always).

### Colour swipe (a band or wipe of colour across the card)

A swipe of colour across the card, from a **Colour Swipe** component (its own shader, `DeckParty/UI/Colour Swipe`). It
has two styles:

- **Band:** a stripe crosses the card, like a shine passing over it.
- **Wipe:** the colour sweeps across and fills the card, holds, then fades.

You choose which cards it's on (**Show When**) and when it plays (**Play Mode**).

- **Add one:** select the prefab and choose **Deck Party > Shop > Add Colour Swipe**, or press **Add a colour swipe**
  under the Card prefab field in UI Skin > Shop. It makes an `ActionSwipe` object over your Frame, above the content and
  under the can't-buy veil. You can add several (say a slow wipe and a quick shine).
- **By hand:** add an object covering the card (or only the part to swipe, such as the name banner) above the content,
  and give it **Add Component > Deck Party > Colour Swipe**.

While you edit the prefab it loops so you can see it, whatever its Play Mode. As with the outline, turn on **Always
Refresh** in the Scene view to watch it move.

| Setting | What it does |
|---|---|
| **Show When** | **Viewer Has Action** (shop cards: only on viewers with an action) or **Always** (every card). |
| **Play Mode** | When it plays. **Loop:** again and again, with Repeat Delay between swipes. **Once When Shown:** one swipe when the card shows a viewer it's on. **On Hover:** one swipe each time the mouse, or the controller selector, moves onto the card. **Loop While Hovered:** loops while it's on the card. |
| **Swipe Time** | Seconds one swipe takes to cross the card. Bigger is slower. |
| **Repeat Delay** | Loops: seconds of rest between one swipe ending and the next. |
| **Start Delay** | Once When Shown and On Hover: seconds to wait before the swipe starts. |
| **Stagger Cards** | Loop: each card starts at a different moment, so the shop's cards don't all swipe together. |
| **Preview In Editor** | Keeps it looping while you edit. It doesn't affect the game. |
| **Fade Time** | Seconds to fade in or out when it turns on or off. |
| **Style** | **Band** or **Wipe** (see above). |
| **Colour** | The swipe's colour. Its alpha is how strong it is, and it's an HDR colour, so raise the intensity above 1 for a brighter swipe. |
| **Use Second Colour / Second Colour** | Blends from Second Colour to Colour: across the band (Second Colour on its trailing edge), or across the card for a wipe (Second Colour where it starts). |
| **Add Light** | On: the swipe adds light, like a shine (best on dark or coloured cards). Off: it paints its colour over the card (use this on white cards). |
| **Angle** | The direction it travels, in degrees: 0 left to right, 90 bottom to top, 180 right to left, -90 top to bottom. 30 is a slight diagonal. |
| **Band Width** | Band: how wide the stripe is. Wipe: how soft its moving front is. A share of the card: 0.25 is a quarter. |
| **Softness** | Band only. 0: a hard-edged stripe. 1: it fades out from its centre. |
| **Ease In Out** | Speeds up at the start and slows at the end of each swipe. Off: constant speed. |
| **Wipe Hold / Wipe Fade Out** | Wipe only: seconds the colour stays on the whole card, then seconds it takes to fade. |
| **Opacity** | The strength of the whole effect. |
| **Inset / Corner Radius** | Keep the swipe inside the card's rounded shape, in card pixels. Match them to your frame art (like the outline's). |
| **Color** | Tints the whole effect (white keeps Colour as it is). |

### Action colour (a text or image that changes colour on viewers with an action)

Add **Add Component > Deck Party > Action Colour** to any text or image on the card. On viewers with an action, that
text or image turns **Colour** (white unless you change it), fading over **Fade Time**. On other viewers it keeps its own
colour.

- Only the colour changes; its transparency stays as it is.
- It shows in play only: while you edit the prefab, the text keeps the colour you gave it.

Your card (`Prefabs/Custom/ShopCardTemplate`) has one on its **Name** text, so the name turns white on viewers with an
action. New templates don't have one, because the template's name sits on a white card.

### Tips

- **Animated viewers** work in the Portrait part as they do on the built-in card. Give the Portrait image a square-ish
  space with Preserve Aspect on.
- **Editing the prefab while playing:** cards already in the shop don't change. Stop and press Play again, or change
  any UI Skin > Shop setting to rebuild them.
- **Text Colours:** texts inside your own prefab aren't listed in UI Skin > Text Colours. Colour them in the prefab
  itself, except Price and Copies Left, which the game colours (use the skin's card colours for those).
- **Multiplayer:** nothing to do. Every player sees their own UI Skin.

## 6. Since 27 November: owned cards and the grey-out

Your card prefab is now also the **owned card**: the Audience, the viewer pickers, the Temporary Ban picker, the waiting
viewer and the auction prize show it with the price, pile, copies left and sold-out stamp hidden, and it tilts in 3D
under the pointer. A card you can't buy **greys out as a whole** (every part follows its own shape, icons past the
border included) instead of using the rectangular veil: UI Skin > Shop > When a card can't be bought. Add **Grey Out
Ignore** to parts that must keep their colours. The checklist for the prefab is in **CardsAndUI_Updates.md** (sections
5 and 7).
