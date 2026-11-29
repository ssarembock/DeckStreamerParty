# UI Colour Audit (29 November 2026)

**Reference:** the stream and shop colours in **UI Skin > Site Colours**:

| | Fill | Text |
|---|---|---|
| Stream Chat, Waiting viewer, Community Beats, Shop, Side panel, Pop-ups, Tooltips | `#1A1A1E` (very dark grey) | white |
| Menu bar | `#121214` | white |

Everything below shows white panels, black text, or otherwise doesn't match that dark look. I found these by reading the
Game and MainMenu scenes, the prefabs, the UI Skin asset and the code that builds UI at runtime.

**Where each fix lives decides whether it lasts.** **Rebuild Scenes and UI Prefabs** regenerates the scenes and the
built-in prefabs, so a change made by hand on a scene object, or in ChatAvatar / ShopItem / GuestCard, is lost at the next
Rebuild. Each entry says where its fix lives:

- **UI Skin**: `Data/UISkin.asset`. Survives every Rebuild; the best place.
- **Your prefab**: `Prefabs/Custom/ShopCardTemplate.prefab`. Rebuild never touches it.
- **Builder**: made by the scene builder. Editable in the scene, but reset by the next Rebuild.
- **Code**: built at runtime. Not in any scene, so it can't be edited in Unity at all.

---

## A. UI Skin settings (change these first)

### A1. The shared Site Colours don't match each other
**Where:** UI Skin > Site Colours, the top block (used by anything not inside a named area).

**What's wrong:** Page, Panel fill and Panel border are dark (`#17171A`), but the rest are still the old light-theme
values:
- Text `#0E0E10` (near-black)
- Secondary text `#53535F` (dark grey)
- Faint text `#9A9AA6`
- Divider `#E3E3E8` (near-white)
- Soft fill `#EFEFF1` (near-white)

**Effect:** anything that isn't inside a named area, or inside an area that sets nothing of its own, gets dark panels with
near-black text and near-white lines and soft fills. Little uses them today (the page behind everything and the facecam
border), but every new or untagged part falls back to them.

**Suggested values:**
- Text: white
- Secondary text: about `#B4B4BE`
- Faint text: about `#7A7A86`
- Divider: about `#33333A`
- Soft fill: about `#26262C`

### A2. Shop Tiles area sets nothing
**Where:** UI Skin > Site Colours > Shop Tiles (none of Fill / Border / Text ticked).

**What's wrong:** it falls back to the shared colours above: a dark tile with near-black text.

**Effect:** only the **built-in** shop card uses this area, and it's only used while UI Skin > Shop > Card Prefab is empty.
Your own card (section B) doesn't use it yet. Set it if you make your card follow Site Colours (see B, option 2).

### A3. Pop-ups and Tooltips borders
**Where:** UI Skin > Site Colours > Pop-ups, and Tooltips (Border not ticked).

**What's wrong:** the border falls back to the shared border, which is almost the same dark as the fill. Pop-ups and hover
pop-ups have no visible edge against the dimmed screen.

**Suggested:** tick Border on both and pick a lighter grey (about `#3A3A42`), or keep it as it is if you like them
borderless.

### A4. Avatar Ring
**Where:** UI Skin > slot **Avatar Ring** (your ring art, Override Colour off).

**What's wrong:** without Override Colour, the ring keeps the builder's near-black colour, which multiplies your art.

**Effect:** the rings nearly vanish on the dark panels:
- around viewers in chat;
- around the streamer portrait on the shop's active button;
- around the avatars in the stream summary and the Free For All gate.

**Fix:** tick **Override Colour** and pick white or a light grey.

### A5. Team Divider
**Where:** UI Skin > slot **Team Divider** (no art, Override Colour off).

**What's wrong:** it's the builder's near-black.

**Effect:** the line between the two halves of the chat in 2v2 and Co-op Endless is invisible on the dark chat.

**Fix:** tick **Override Colour** and pick a light grey.

### A6. Endless shop buttons
**Where:** UI Skin > Shop > **Add a Stream** and **Add a Viewer to the Shop** (nothing set).

**What's wrong:** they still have the built-in look: a white fill, black border, black "+1" and black icon. Raise Sub Cap,
Remove a Viewer, Go Live and the active have their own colours.

**Effect:** two white buttons in the dark shop, Endless only.

**Fix:** set Fill, Border, Text colour and Icon colour, as for the other buttons.

### A7. Prices: "too expensive" is the same colour as normal
**Where:** UI Skin > Shop > Cost colour and Cost (too expensive).

**What's wrong:** both are the same light blue (`#41B2E6`), so a price you can't afford doesn't stand out. Not white or
black, but it breaks the shop's "red when short" cue.

**Fix:** set Cost (too expensive) to a red if you want the warning back.

### A8. The hidden auction pop-up (new UI Skin section)
**Where:** UI Skin > **Hidden auction pop-up** (a new section, below Players and emotes).

**What changed:** the auction card used to be built in code with fixed light colours (section D). It now takes every
colour from this section, and nothing is ticked at first. Each colour you leave unticked comes from the Site Colours panel
in **Colours from**, which is **Pop-ups** by default. So without any changes the card matches your other pop-ups: a
`#1A1A1E` card, white texts, slightly lighter boxes and bid buttons, and a green Place Bid. Changes show straight away,
even on an open auction.

**What you can set:**

| Group | Settings | Unticked default |
|---|---|---|
| Colours from | the Site Colours panel the unticked colours below come from | Pop-ups |
| Card | Backdrop (the dimmed screen behind the card) | black at 55% |
| | Inside colour and an optional 9-sliced Inside picture | the panel's fill |
| | Border on or off, and its colour | on, the panel's border |
| | Prize picture box, Bid amount box | the panel's soft fill |
| Texts | Title ("Hidden auction!", "Auction over") | the panel's text |
| | Main text (prize name and description, the bid amount, the result) | the panel's text |
| | Small text (the rule under the title, your Cash, who's still bidding) | the panel's secondary text |
| | Time left | red |
| Bid buttons (-5, -1, +1, +5, Max, Pass) | Inside, optional Picture, Border on/off and colour, Caption, Hover, Pressed, "Can't use" opacity | the panel's soft fill, border and text; hover and pressed a little lighter on a dark button, or darker on a light one |
| Main button (Place Bid, Close, Ready) | the same settings | green, the panel's border, white text |

**What to check:**
- The card border uses the Pop-ups border, which is almost invisible today (see A3). Tick **Border colour** here, or
  set the Pop-ups border.
- A picture set as Inside or on a button is tinted by its inside colour. To show the picture's own colours, tick that
  colour and set it to white.
- The prize card inside the auction is your shop card prefab (section B), so it follows whatever you do there.
- The banner and the Risk / Shield prize pictures stay in **Game Database > Special Event: Hidden Auction**.
- On a light card, the light colours in names and numbers (player colours, for example) are darkened so they stay
  readable. On a dark card they're left as they are.

**To see it:** Deck Party > Testing > Hidden Auction > Open at the Next Shop (the chance is still at the 100% testing value).
No Rebuild needed.

---

## B. Your shop card prefab

**Where:** `Prefabs/Custom/ShopCardTemplate.prefab` (the UI Skin's Card Prefab). It's used in the shop and for every owned
card: the Audience, the viewer pickers, the Temporary Ban picker, the waiting viewer and the auction prize.

**What's wrong:** none of its parts use Site Colours, so they keep the colours saved in the prefab. The card's face is
your **Card_Regular** art, so whether a part looks wrong depends on that art:

| Part | Colour now | What it is | Check |
|---|---|---|---|
| Body > **Background** | your Card_Regular art, at its own colours | the card's face | Fine as long as the art is the look you want. |
| Body > **Frame** | Card_Regular tinted black | the card's outline | A black outline; on the dark shop it barely shows. |
| Body > **PictureFrame** | `#EFEFF1` near-white, no art | the box behind the viewer's picture | Shows as a near-white box. |
| Body > **Name** | near-black | the viewer's name | Readable only where your art is light behind it. |
| Body > **Description** (switched off) | `#53535F` dark grey | the rule text, if you switch it on | Same as Name. |
| Body > **Stats > Cash / Influence** | white | the numbers the viewer scores | The game never recolours them; readable only where the art is dark behind them. |
| Pile > PileCard 1-3 > **Inside** | white | the card backs peeking above a shop card | White strips above every shop card. |
| Body > **CantBuyVeil** | white, 62% | only used with UI Skin > Shop > When a card can't be bought = Veil | Only if you switch to Veil. |

The Price sits above the card, on the dark shop panel, and the game colours it from UI Skin > Shop, so it's fine.

**Fix, option 1 (simplest):** open the prefab and change those colours by hand.

**Fix, option 2 (follows the UI Skin from then on):**
1. Add **Site Area Tag** to the prefab's root, with Area = Shop Tiles.
2. Add **Site Colour** to each part you want to follow the skin, with:
   - Role = Soft Fill for PictureFrame, or Panel Fill for the piles' Inside;
   - Panel Border for Frame;
   - Text for Name and the Stats numbers, and Secondary Text for Description.

   Leave **Background** alone: a Site Colour would tint your Card_Regular art with the fill colour.
3. Set the Shop Tiles colours in UI Skin > Site Colours (A2).

---

## C. Built by the scene builder (reset by Rebuild)

These are the **website buttons**, which keep a fixed look: Light = white fill with a black border and black text; Dark =
black fill with white text. The UI Skin has no entry for them. Their labels are listed in **UI Skin > Text Colours**, so
you can recolour the words there, but not the button itself.

| What the player sees | Scene object | Now | On |
|---|---|---|---|
| Menu bar: Audience and Menu buttons | GameCanvas > BarFrame > TopBar > Fill > Content > Right > RolodexSlot > Rolodex > **Fill**, and MenuSlot > Menu > **Fill** | white squares inside the frames | the dark menu bar |
| Waiting viewer: **Deny** button | …Party > StreamChat > Window > Fill > Peek > Fill > **Reject** (+ its Fill) | white with a black border | the dark waiting-viewer panel |
| "Pick a viewer" banner: **Cancel** | …Party > **Targeting** > Root > **Cancel** (+ Fill) | white | the dark banner |
| Viewer picker: **Cancel [Esc]** | OverlayCanvas > GuestPicker > Root > Panel > **Cancel** (+ Fill, Label) | white with black text | the dark pop-up |
| Dialogs: **Cancel** | OverlayCanvas > ModalDialog > Root > Panel > Buttons > **Cancel** (+ Fill, Label) | white with black text | the dark dialog |
| Dialogs: **OK / Confirm** | OverlayCanvas > ModalDialog > … > Buttons > **Confirm** | black, white text | the dark dialog: the button's shape disappears |
| Audience: **Close [A]** | OverlayCanvas > Rolodex > Root > Panel > **Close** | black | the dark pop-up (same problem) |
| Round summary: **Close** | OverlayCanvas > RoundSummary > Root > Panel > **Close** | black | the dark pop-up |
| Stream summary: **Continue** | OverlayCanvas > StreamRecap > Root > Panel > **Continue** | black | the dark pop-up |

Also built this way, but already dark (it uses the old menu palette, a purple-tinted dark, not your neutral dark):

| What | Scene object | Note |
|---|---|---|
| The Temporary Ban screen after a deplatform | GameCanvas > Root > MainArea > **RaidBlame** | Uses UI Skin slot **Panel** (purple-black) and its own scrollbar. Readable, but a different dark from the stream. You can change it with the Panel slot's Override Colour (that slot also colours the main menu's panels). |
| Activity log and chat scrollbars | SidePanel > Feed > … > **Scrollbar** | Purple-black track (menu palette). |

---

## D. Built in code at runtime (can't be edited in Unity)

| What the player sees | Built by | Now |
|---|---|---|
| ~~The hidden auction pop-up~~ | `AuctionView` | **Done:** it now follows UI Skin > Hidden auction pop-up (see A8). |
| Shop: "No viewers match this filter" | `PlanningView` (FilterEmpty) | Dark grey text on the dark shop. |
| **Audience: the viewer count under "Your Audience"**, and "No communities in this Audience yet" | `RolodexView` | Dark grey (`#53535F`) on the dark pop-up. My mistake from today's change. |
| Audience in a team: "N viewers" beside each player's name | `RolodexView` | Dark grey on dark. |
| Multiplayer shop summary (bottom of the left column): the stream number after the title, each player's streamer name, the zero values | `GameController.Recap`, `ShopRecapPanelView` | Dark grey (`#53535F`, zeros `#8A8A96`) on the dark side panel. |
| Stream summary: "Nothing bought" and the small labels after the numbers | `GameController.Recap` | Dark grey on the dark pop-up. |
| Players panel: the **mute** button on each player | `PlayerRowView` | White fill while not muted. |
| Server Down summary: the arrows between viewers | `ServerDownStrip` | Dark grey arrows on the dark pop-up (small). |

---

## E. Main menu (not driven by Site Colours)

**Fixed on 29 November, needs one Rebuild.** The main menu's three website-style pop-ups used to be built without Site
Colours, so they stayed white while your in-game ones were dark. The main menu builder now builds them the same way as
the Game scene, so after the next **Rebuild Scenes and UI Prefabs** they follow the UI Skin:

| What | Scene object | Set it in |
|---|---|---|
| Dialogs ("Start a new season?", Reset Progress, Quit, errors...) | MainMenu > OverlayCanvas > **ModalDialog** | UI Skin > Site Colours > **Pop-ups** (inside, border, text; the line under the title is derived from them) |
| Notices | MainMenu > OverlayCanvas > **Toast** | UI Skin > Site Colours > **Pop-ups** |
| Hover pop-ups | MainMenu > OverlayCanvas > **Tooltip** | UI Skin > Site Colours > **Tooltips** |

The dialog's **Cancel** (white) and **Confirm** (black) buttons are the fixed website Light / Dark buttons, the same as
the in-game dialog's (section C), so they keep their look.

---

## F. Already matching (no action)

**In the stream:**
- the Stream Chat window and its title band;
- the waiting-viewer panel (except Deny);
- Community Beats;
- the menu bar (except the two button fills);
- the side panel, Players and Emotes;
- the "pick a viewer" banner panel;
- the deplatform warning (a deliberate red panel).

**In the shop:**
- the shop panel;
- the toolbar buttons you skinned (Raise Sub Cap, Remove a Viewer, Go Live, the active);
- the prices;
- the shop filter (it repaints itself from Site Colours);
- the shop timer;
- the Free For All gate and its summaries.

**In-game pop-ups:** the dialog panel, the viewer picker, the Audience (apart from D), the round summary, the stream
summary panel, notices, the banner and hover pop-ups, and the hidden auction pop-up (since 29 November, see A8).

**Deliberately fixed:**
- Add Viewer green and End the Stream red;
- the LIVE badge;
- the dimmed backgrounds behind pop-ups;
- the pause menu and the game-over screen (the dark menu style).

---

## G. If you'd rather I fix C and D

I can move the rest of **C** and **D** onto Site Colours in one pass (the auction card, A8, and the main menu's pop-ups,
E, are already done):
- the website buttons get Pop-ups-coloured fills, or a new UI Skin entry for Light and Dark buttons;
- the grey texts use the panel's own text colours.

From then on, the UI Skin controls all of them, and Rebuild keeps them.
