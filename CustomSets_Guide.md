# Custom character sets, set cards and Audience tweaks (29 November)

What changed, how to try it, and where to adjust it. Run **Deck Party > Setup > Rebuild Scenes and UI Prefabs** once
(it also re-imports the strings). Most of it works without a Rebuild, but the Rebuild gives the proper Edit Set button,
the built-in card in the menu and the Audience title icon.

## 1. The character set screen shows cards

- Click a set: its viewers show on the right as **the shop's card** (UI Skin > Shop > Card Prefab, or the built-in card),
  in a scrolling grid. Hover a card for its pop-up (what it does, its communities, how it scores) and for the 3D tilt.
- Random Mix still says "13 random viewers + 3 random Trophies" (nothing to show before the season).
- Card size and spacing: **UI Skin > Custom set pop-up > Character set screen** (Card width 150, Space between cards 24).

## 2. The Custom Set

- A new last entry in the list, **Custom Set** ("Pick your own viewers - 18 viewers"). Clicking it opens the
  **Custom Set pop-up**; **Edit Set** (top right of the viewers) opens it again.
- The pop-up: every viewer card that can be in a shop, in two sections (**Viewers**, **Trophy viewers**), with
  "12 of 41 picked" beside each heading.
  - **One click** puts a card in the set or takes it out (faded). (Updated 30 December: each click moves a card on
    through not picked (darkened), picked, and picked on discount (its Discount Badge), with no outline or tick. See
    `DiscountsPowerUserAndEndless_Guide.md`.)
  - **Loyal Fan and Fish** are tagged **Always in**: clicking them says so instead (since 30 December a click puts
    them on discount or takes them off it).
  - Under the title: "Add or Remove Viewers" (since 30 December: "Click a viewer to add it, again to discount it, and
    again to remove it."). The confirm button is a **tick** (no words; hover it for "Use This Set").
    It stays off until at least **1 Trophy viewer** is picked; the line at the bottom says why.
  - The bottom line is the viewers icon with the number in the shop, then the Trophy icon with the number of Trophy
    viewers (hover it for the words).
  - **Clear All** keeps only Loyal Fan and Fish; **Select All** picks every card; **Cancel** / Esc changes nothing
    (the captions are in their own case since 30 November, not capitals).
  - Keyboard Enter = the tick (use the set). Gamepad: move the selector over a card and press it to pick it.
- **Saved between runs** (PlayerPrefs `dp.customSet.v1`). The first time, it starts from Going Live's viewers.
  Play Again and a quick start in the Game scene use the saved set too.
- Like Open Lobby, a custom set **doesn't count toward progress** (no "cleared" mark). Achievements still count games
  finished, as before.
- Works in every single-player mode: Puzzles, Endless, Versus the AI and Couch (one shared shop).

**Multiplayer:** the lobby's Character Set selector lists Custom Set too. After its arrows there's a button:
- **Host:** **Custom Set...** (or **Edit Set** while it's the custom set) opens the pop-up with your saved set. Using a
  set switches the lobby to it and sends it to everyone. Cycling through the selector onto Custom Set uses your saved set
  without opening the pop-up.
- **Other players:** while the lobby plays a custom set, **See the Set** shows the host's set (read-only, only the cards in
  it; it updates as the host edits it). The summary under the settings says "Custom set: 18 viewers, 2 Trophy viewers".
- The host checks every set it's sent (Loyal Fan and Fish added, a Trophy viewer guaranteed). Protocol **deckparty-34**
  (everyone needs this build).

## 3. UI Skin > Custom set pop-up

Every colour you leave unticked comes from the Site Colours panel in **Colours from** (Pop-ups by default), so with
nothing set it matches your other pop-ups.

| Group | Settings |
|---|---|
| Pop-up | Backdrop, Size (1640 x 960), Inside colour and picture, Border on/off and colour, Lines |
| Texts | Title, Headings, Main text (the count at the bottom), Small text, Warning (no Trophy yet) |
| Cards | Card width, Space between cards, Not picked tint (its alpha = how faded), "Always in" tag colour (the picked outline and badge settings are gone since 30 December; the discounted "Sale" tag colours are new) and text |
| Buttons | Clear All / Select All / Cancel, and the confirm (tick) button: inside, picture, border, caption, hover, pressed, can't-use opacity; the tick's picture (empty = the UI Skin's Tick icon) and size |
| Character set screen | Card width and spacing of the set's cards |

Changes show straight away, also on an open pop-up. **Reset** puts it back to the built-in look. (The auction pop-up's
button settings use the same block, now called Pop-up Button Look; your values are kept.)

## 4. Audience view

- Community names show in their own case ("Core Fanbase", "Hype Men"), not all capitals. The English names in the CSV
  are already Title Case. Spanish and Portuguese keep their sentence case ("Núcleo de fans"), as those languages write it.
- The **Communities** title has the community icon on its left (40 px), the UI Skin's **Community Beats icon**, the same
  art as the stream's Community Beats title.

## 5. Calls I made (tell me to change any)

1. In the lobby, the custom set button sits **after the selector's arrows**, not on a row of its own, so the settings
   don't run past the panel when the timers show. The pop-up doesn't open when you cycle onto Custom Set, only from the
   button.
2. A brand-new custom set starts from **Going Live's** viewers rather than empty.
3. Other players in a lobby only see the host's set; they can't suggest changes.
4. The minimum is 1 Trophy viewer (`CustomSets.MinTrophies` in `Core/CustomSet.cs`). Random Mix keeps its minimum of 2.

## 6. Where it lives (code)

- Rules and the 32-byte set mask: `Core/CustomSet.cs` (`CustomSets`, `GuestSetMask`); the set: `ScenarioCatalog.CustomScenarioId` (7).
- Saved set: `Runtime/App/CustomSetStore.cs`. Look: `Runtime/Data/CustomSetLook.cs` (UISkin.customSet).
- Pop-up: `Runtime/UI/Menu/CustomSetView.cs` (built at runtime), buttons: `Runtime/UI/Common/PopUpButton.cs`.
- Cards outside a season: `ShopItemView.BindCatalogue`, `CollectionCard.ShowType`.
- Lobby: `LobbyScreen` (custom set button), `MatchSettings.CustomSet`.
