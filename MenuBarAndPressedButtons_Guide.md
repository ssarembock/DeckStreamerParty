# Menu Bar, Pressed Buttons and Streamers Panel Guide (9 December 2026, fifth batch)

What changed, how to check it in Unity, and where to change it in the UI Skin. Menu: **Deck Party > Open Menu Bar,
Pressed Buttons and Streamers Panel Guide**.

## 0. Before you test

1. Open the project and let it compile.
2. Run **Deck Party > Setup > Build Everything**. It imports the strings ("Streamers", the Sub Cap in the Players
   panel line, and the deleted puzzle map hint) and adds the five new UI Skin entries.
   - Opening the UI Skin inspector also adds the entries.
3. A Rebuild isn't needed. The game fixes older scenes when it starts:
   - The platform logo and the two button bases are hidden.
   - The pressed backgrounds are added to the buttons.
   - The Streamers title row is built.
   A **Rebuild** removes the logo and the bases from the scene for good. After it, the Add Viewer / End the Stream
   backgrounds also show your art in the editor, not only in Play mode.
4. Online: the protocol is now `deckparty-43` (each player's own Sub Cap travels with the player summary), so every
   player needs this build. The save format hasn't changed.

## 1. Menu bar: no platform logo

- The animated platform logo at the top-left of the menu bar is gone, along with the short line after it.
- The stream icon and the "stream / streams" count now start where the logo started.
- Nothing else on the bar moves. Cash, Influence and Trophies stay centred, and Audience and Menu stay on the right,
  because each group is pinned on its own.
- **Check:** start any game. The bar's left end shows the stream counter's frame, icon and "1/25".
- **Where:**
  - `GameSceneBuilder.BuildHud` no longer builds `PlatformLogo` / `Sep1`.
  - `HudView.RetirePlatformLogo` hides them in older scenes.
  - The `PlatformLogoView` script is kept, unused.
  - Game Database > Platforms is still there; only the menu bar stopped showing it.

## 2. Add Viewer and End the Stream: no bases, pressed backgrounds

- The two rounded sprites under the buttons are gone. The buttons stay exactly where they were.
- Each button's **background** (the shape around the icon) and its **pressed** background are now UI Skin entries.
  You'll find them in the UI Skin's **Stream** section, and in Game Database > UI Icons:

  | UI Skin entry | What it is |
  |---|---|
  | **Add Viewer button** | The background at rest. Empty: the built-in green rounded rectangle. |
  | **Add Viewer button: pressed** | The background while the button is held down. |
  | **End the Stream button** | The background at rest. Empty: the built-in red rounded rectangle. |
  | **End the Stream button: pressed** | The background while the button is held down. |

- **How they behave:**
  - **The icon's art never changes.** It keeps its own entry (Add Viewer button icon / End the Stream button icon);
    only the background swaps. Where the icon sits is the entries' **Icon offset** (section 6).
  - **Your art shows in its own colours.** Tick **Override Colour** on the entry to tint it. With no art, Override
    Colour recolours the built-in shape.
  - **The pressed entry is empty:** you get the old look, where the button darkens a little while held.
  - **The pressed entry has art, or only Override Colour ticked:** that is the press, and the darkening is switched off.
  - **Shape:** a 9-slice sprite keeps its corners. Other art is stretched to the 480 x 88 button.
  - **While the button can't be pressed:** it still fades, as before.
  - **WIN pulse:** with 4 Trophies in chat, End the Stream pulses red over the built-in shape, or with a warm glow over
    your own art. The pulse pauses while you hold the button.
- **Keyboard and controller:**
  - Space / E and the pad shortcuts have no "held" moment, so they flash the pressed background for 0.14 s
    (`ButtonPressState.FlashSeconds`).
  - A mouse press shows it for as long as you hold the button down on it. Sliding off lets go, and sliding back on
    presses it again.
- **Where:**
  - `MainButtonSkin` (Runtime/UI/Game) sits on each button.
  - `ButtonPressState` (Runtime/UI/Common) tracks the press.
  - `PartyControlsView` adds both to older scenes and hides their bases.
- **The old entries:** "Add Viewer button base" and "End the Stream button base" are under **Not shown at the
  moment** now. Nothing uses them.

## 3. Shop toolbar buttons: pressed state

- Every shop toolbar button has a **Pressed state (while held down)** block in **UI Skin > Shop > Toolbar buttons >
  (the button)**, under its Shape settings. The buttons are:
  - Streamer active
  - Raise Sub Cap
  - Remove a Viewer
  - Go Live
  - Add a Stream and Add a Viewer to the Shop (the Endless buttons). These two always followed UI Skin > Shop but had
    no section in the inspector until now.
- **The settings:**
  - **Pressed background art:** the background while the button is held. It uses the button's **Corner scale**, and
    a 9-slice sprite works best.
  - **Pressed inside colour:** tick it to colour the inside while held. Unticked, it uses the button's usual
    **Inside colour**; white shows your pressed art in its own colours.
- Only the background changes. The icon, the text and the price above the button keep their look. Where the icon sits
  is **Icon offset** / **Pressed icon offset** (section 6).
- **Leave both empty** for the old look (the button darkens a little). With either one set, the darkening is off.
- **Go Live's Ready (locked) look** (Free For All, 2v2, co-op) is separate and wins while you're Ready. Its header
  in the inspector is now "Ready (locked) look", so it isn't confused with the pressed state.
- **Keyboard and controller:** as in section 2, Space on Go Live and the pad shortcuts flash the pressed background,
  and so does the controller selector's Confirm.
- **Where:**
  - `ShopLook.ShopButtonLook.pressedShape` / `pressedShapeFill`.
  - `ShopButtonSkin.Held` / `ApplyShape` / `ApplyTints`.
  - `ShopLook.Revision` 3 starts the pressed colour at white on older skins.

## 4. The Players panel is "Streamers" (multiplayer)

- **Title:** "Players" is now **Streamers** in all 5 languages (zh 主播, ru Стримеры, es/pt Streamers), and nothing
  else (follow-up the same day).
  - The mode tag that followed it (FFA, Turns...) is gone.
  - Couch play and Versus the AI show **Streamers** too, instead of "Couch 1v1" / "Versus" (those CSV rows are deleted).
- **Title icon:** the UI Skin entry **Streamers title icon** (Players section, `IconPlayersTitle`) sits left of the
  title. Icon and title are **centred in the panel as one group**.
  - With the entry empty there's no icon, and the title alone is centred.
  - Your art keeps its colours unless Override Colour is ticked.
- **Line under the title:** a thin line between the title and the player cards. It stops short of the panel's left
  and right edges.
- **Settings:** UI Skin > **Players and emotes** > **Panel title ("Streamers")**. You can also set the title icon there.

  | Setting | Built-in |
  |---|---|
  | Title icon size | 34 px |
  | Gap after the icon | 10 px |
  | Line under the title | on |
  | Line: own colour | unticked = Site Colours > **Players** > divider |
  | Line thickness | 2 px |
  | Line: space at each end | 24 px from each edge of the panel |

- **Sub Cap on each card:** the row of icons on every player card now ends with the Sub Cap. It uses the same
  picture as the shop's **Raise Sub Cap** button:
  - UI Skin > Shop > Raise Sub Cap > Icon art when that's set, else the **Sub Cap icon** entry.
  - Your art keeps its colours. The built-in placeholder takes the text colour (Text Colours > Player rows).
  - Hovering the icon says what the Sub Cap is.
  - The order is Cash, Influence, Trophy viewers, Sub Cap, then the Deplatformed / Server Down and active icons when
    they show.
  - In team modes, each player shows their own side's Sub Cap.
  - During a stream the number includes Three-Hour Episode's extra seat, because that's the Sub Cap right now.
  - Couch play and Versus the AI rows use the same line, so they show the Sub Cap too.
- **Check:** start an online match, or Couch Competitive, or Versus the AI.
  - The panel says "Streamers", has the line under it, and shows a fourth icon with the Sub Cap on each card.
  - Raise the Sub Cap in the shop: your number goes up.
- **Where:**
  - `OpponentsView.EnsureHeader` / `PaintHeader` (built at runtime, so the UI Skin's Find button finds nothing for
    the title icon in the scene).
  - `SidePanelLook.title*`.
  - `GameIcons.SubCapTag` (`{icon:subcap}`).
  - `OpponentsView.PanelLine` (online and local).
  - `NetPlayer.SubCap`.
  - CSV `players.title` and `players.panel_line`.

## 5. Puzzles map: no controls hint

- The line along the bottom of the Puzzles map ("Arrow keys to choose · Enter to play · Esc to go back") is gone.
  The keys still work.
- The CSV row `puzzles.hint` was deleted. Where: `PuzzleMapScreen.BuildFooter` / `PaintCard`.

## 6. Icon offsets (up / down), at rest and pressed

Button art with a raised face, a lip or a shadow needs the icon higher or lower than the middle, and the right height
differs from button to button and between the resting and pressed art. Each button now has two numbers:

| Buttons | Where | At rest | While held down |
|---|---|---|---|
| Add Viewer | UI Skin > **Stream** section (also Game Database > UI Icons > Frames and button backgrounds) | **Add Viewer button** > Icon offset | **Add Viewer button: pressed** > Icon offset while pressed |
| End the Stream | the same places | **End the Stream button** > Icon offset | **End the Stream button: pressed** > Icon offset while pressed |
| Every shop toolbar button | UI Skin > **Shop** > Toolbar buttons > (the button) | Icon > **Icon offset** | Pressed state > **Pressed icon offset** |

- **The numbers:**
  - Pixels of the game's **1920x1080 layout**.
  - **+ moves the icon up, - moves it down.**
  - Decimals are fine.
  - 0 is the built-in place (the middle).
- **Each number is measured from the middle.** The pressed offset isn't added to the resting one: same place while held = the
  same number in both.
- **When the pressed offset is used:**
  - While the button is held, whenever that button has a pressed look (pressed art, or a pressed colour / Override
    Colour).
  - With no pressed look, 0 means "don't move". Any other number still moves the icon while held, so the icon can dip
    without new art.
  - Keys and the controller flash the pressed offset for 0.14 s, together with the pressed background.
- **Shop buttons:** the text and the streamer picture beside the icon move with it, so the group stays in line. The
  price above the button doesn't move.
- **Go Live's Ready (locked) look** uses the resting Icon offset, because its background is the resting one. The Ready
  icon now takes the icon's place in the row, so a Go Live with text no longer overlaps it.
- **Editor preview:** the offsets apply as you type, in Play mode and in the Scene / Game view.
  - Shop: switch the Planning object on to see the buttons, and off again before saving.
  - Stream buttons: they preview outside Play mode only in a scene rebuilt since this fifth batch, because it carries
    their button skin. Older scenes show them in Play mode.

**Does a pixel offset look the same at every resolution? Yes. Your reasoning is right, with one clarification.**

- Every game canvas uses Canvas Scaler **Scale With Screen Size**, reference **1920x1080**, **Expand**, no pixel
  perfect (checked in the Game scene).
- The stream and the shop sit inside the fixed 16:9 design frame, and the buttons have fixed sizes in that layout
  (Add Viewer / End the Stream 480 x 88, shop buttons 96 tall, Go Live 104).
- So the whole layout, buttons and offsets together, is scaled by one factor to fit the screen. 10 px is 10 px at
  1920x1080, 20 real pixels at 4K and about 6.7 at 720p. That is exactly how much the button grows or shrinks, so the
  icon lands on the same spot of your art everywhere.
- On other shapes (ultrawide, 16:10) the frame keeps 16:9 and only the space around it grows, so nothing changes there
  either.
- **The clarification:** the pixels are the layout's pixels, not your PNG's pixels and not the monitor's.
  - Measure on the button as it is drawn in the game (88 px tall for the stream buttons, 96 / 104 in the shop).
  - Example: a 352 px tall PNG shown on the 88 px button is drawn at a quarter of its size. Moving the icon 40 px on
    the PNG is 10 here.
- **One thing an offset doesn't follow:** the button's own size. If you later change a shop button's **Size** in the
  UI Skin, the offset stays the same number of pixels, so re-check it. The stream buttons' size is fixed.

- **Where:**
  - `SkinEntry.iconOffset` (the four main-button entries only; the inspector shows the field just for them).
  - `MainButtonSkin.icon` / `iconRestPosition` / `PlaceIcon`. The built place is stored once, so the offset never adds
    up.
  - `ShopButtonLook.iconOffset` / `pressedIconOffset` / `IconOffset(held)`.
  - `ShopButtonSkin.IconOffset` / `Arrange`.
  - No Rebuild, no Build Everything and no protocol change needed. Older scenes find the "Icon" child at runtime.

## 7. Your button art in its own colours (10 December)

Your artist's button sprites have their colours drawn in, so the game no longer changes them. This covers every shop
toolbar button (Use, Sub Cap +1, Remove a Viewer, Go Live, and Endless's Add a Stream / Add a Viewer to the Shop) and
the stream's Add Viewer / End the Stream.

**What used to change the colours, and what happens now** (only when the button has background art of your own):

| What | Before | Now |
|---|---|---|
| Use and Go Live at rest | tinted with the site's accent colour | your art's own colours |
| White shop buttons with Border width -1 | a black copy of the art behind it, 2.5 px larger | no built-in border (set a width above 0 for one) |
| Hovering | darkened a little | no change (it still grows a little) |
| Held down with no pressed art | darkened | no change (it still shrinks a little) |
| Can't be used (not enough Influence, not your turn...) | greyed and faded | **only faded**: see **Unavailable opacity** below |
| Go Live while Ready (locked) | tinted green | shows your **Pressed background art** (or the Background art), in its own colours |
| End the Stream with a win in chat (WIN) | glowed warm | the **icon** on it grows and shrinks; the art keeps its colours |

- **A colour you tick yourself still applies.** Inside colour, Pressed inside colour, Ready inside colour and the
  stream entries' Override Colour all multiply the art, as before. Leave them unticked for the true colours.
- **Unavailable opacity:** how solid the art stays while the button can't be used. 0 means the built-in 0.5 (half
  see-through). 1 means it never fades, and only the red price says you can't afford it.
  - Shop buttons: UI Skin > Shop > (button) > Shape > **Unavailable opacity** (shown once Background art is set).
  - Add Viewer / End the Stream: the **Add Viewer button** / **End the Stream button** entries, under Icon offset.
- **Ready shows the pressed art**, so its icon uses the **Pressed icon offset** too. With no pressed art, Ready shows
  the Background art at the resting offset.
- **Buttons without your art** keep the built-in look: accent / green / red fills, black borders and the old tints.
- **How to check:** play a stream and a shop, then compare each button with its sprite in the Project window. Hover
  them, hold them, run out of Influence, and press Ready in Free For All.
- **Where in code:**
  - `ShopButtonSkin.ApplyShape` / `ApplyPressed` / `ApplyTints` / `ReadyShowsPressedArt`.
  - `ShopButtonLook.HasArt` / `unavailableOpacity`.
  - `MainButtonSkin.HasArt` / `ApplyTint` / `SetIconPulse`, `SkinEntry.unavailableOpacity`.
  - `PartyControlsView.Update` (the WIN pulse).
- **No Rebuild or Build Everything needed** for this part.

**Same day: the Power User costs 8.** The formula gives 15, but buying one helps your rivals: they can still buy the
next, stronger copy that shop and you can't. See `PricingModel.md` (section 4) and `GuestPricing.s_SetPrices`.
Online, the protocol is now `deckparty-44`, so every player needs this build.

**Same day: divider line colours.** The thin lines in the stream and shop follow **UI Skin > Site Colours**:

- **Shared colours > Dividers** only reaches panels without their own inside colour. Every one of your stream
  panels has its own inside colour, so each one worked its lines out on its own: 11% of the way from its inside
  towards its text colour. That's why changing Dividers did nothing there.
- **New: Own dividers** on every panel under **Panels**. Tick it, or just pick a colour, to set that panel's lines
  yourself. Unticked, the row shows the colour in use and says "auto" when it's worked out.
- **Which panel holds which lines:**

  | Lines | Panel |
  |---|---|
  | Under the Stream Chat title (beside the Risk pips) | Stream Chat window |
  | Under the Communities title | Community Beats |
  | The short upright lines between the menu-bar groups | Menu bar |
  | Under the shop title, and the upright lines between toolbar buttons | Shop |
  | Under the Streamers title (multiplayer) | Players, or Side panel. UI Skin > Players and emotes > Panel title colour wins if ticked |

- **The line between the two sides of a team chat** (2v2, co-op) isn't a divider. It's the **Team divider** entry
  in the UI Skin's icon list: give it art, or tick Override Colour.
- No Rebuild needed. The colour shows straight away in the open Game scene.
- **Where in code:** `SiteAreaColours.overrideDivider` / `divider`, `SiteColourSet.Get` / `WorkedOutDivider`, and the
  `UISkinEditor.DrawArea` row.

## 8. Calls I made (tell me if you want them different)

1. **Your button art isn't tinted.** On Add Viewer / End the Stream, your background art shows in its own colours,
   not tinted green / red. Tick Override Colour to tint it.
2. **Pressed art turns off the darkening.** A pressed look of your own replaces the old darkening while held. Without
   one, the darkening stays.
3. **Short flash for keys and pads.** Keys and pad buttons flash the pressed look for 0.14 s.
4. **Sub Cap is last in the row.** It's added at the end of the row (after the Trophy viewers). In teams it is the
   player's own side's Sub Cap.
5. **Narrow cards shrink the row.** With four icons, the numbers on narrow cards shrink a little to fit (as they
   already did with the badges).
6. **No placeholder title icon.** It stays hidden until you give it art.
7. **Every panel says "Streamers".** Since the same-day follow-up, Couch and Versus show it too, with no mode name.
8. **Shop offsets move the whole group.** On the shop buttons the text and the streamer picture move with the icon,
   so they stay in line with it. Say if you want only the icon to move.
9. **Pressed offsets are measured from the middle**, not added to the resting offset, so each number means the same
   thing.
10. **A pressed offset works without pressed art.** With no pressed look, 0 means "stay put" and any other number
    still moves the icon while held.
11. **Ready keeps the resting offset** on the built-in shape. With your own art and a pressed background (10 December),
    Ready shows the pressed art and uses the Pressed icon offset.
12. **Unavailable buttons still fade** (10 December). Your art's colours never change, but at half opacity you can see
    the button can't be used. Set Unavailable opacity to 1 to keep it fully solid.
13. **WIN grows the icon** (10 December). On your own End the Stream art the win signal is the icon pulsing 12% bigger
    instead of a warm glow.
14. **Power User at 8 is a hand-set price** (10 December). The other cards keep the formula. Its breakdown shows the
    formula's 15 and one line taking it to 8.
