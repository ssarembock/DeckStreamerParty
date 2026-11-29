# Quick Fix Guide (29 November 2026)

**Do this first:** **Deck Party > Setup > Rebuild Scenes and UI Prefabs** (it also re-imports the strings).

- **Needed for:** the bigger Settings panels with Apply in its own row, and the labels that shrink to fit.
- **Works without it:** the 16:9 frame, the crash guard, the filter tray and the new How to Play tab all set themselves
  up at start in older scenes too.

No rules or network changes.

---

## 1. Shop filter tray

**Before:** the tray was 56 px tall with 46 px icons, leaving 5 px above and below. Its border line is about 5 px thick,
and the counts hung 6 px below and 5 px to the right of their icons. So the last icon's count ran into the border, and
the bottom of every count was cut off by the tray's edge.

**Now:**
- **Size:** the tray and the button are 64 px tall, and each filter stays 9 px clear of the border.
- **Edges:** 14 px of padding at the ends, so the last icon no longer touches the border.
- **Counts:** they sit inside their filter's square, under the icon, which sits a little higher.
- **Border:** the tray's mask stops inside the border line, so nothing can draw over it.

## 2. Ultrawide and window-resizing crash

**What I found (the cause):**
- **ContentFrame**, which sizes the game screen to the window, resized itself from inside its own "my size changed"
  callback. Unity fires that callback halfway through a resize, so the code ran again from inside itself, read a
  half-changed rectangle, set it again, and repeated until the stack overflowed.
- It only happened when the frame had a margin, which used to mean screens or windows wider than 21:9: your ultrawide
  and resize cases. A built game dies on a stack overflow without writing a log, which is why nothing was logged.
- The first version of this fix made it worse: with the 16:9 frame, every other screen shape has a margin, including the
  editor's Game view, so the Rebuild hit it and logged a stack trace per overflow. That was the very slow Rebuild.
  ContentFrame now ignores calls that come from inside itself and sets its rectangle in one go.
- A second, smaller risk is also fixed: dragging a window down to zero height (or width) makes Unity's canvas scaling
  divide by zero, so every UI rectangle becomes infinite or NaN. The game's own size checks (`width <= 1`) didn't catch
  NaN.

**What I changed:**

1. **The game is designed at 16:9.**
   - Every layout now runs inside a **16:9 design frame**: the largest 16:9 rectangle in the middle of the screen. With
     the canvas settings already used, that is always exactly 1920 x 1080 units.
   - On any other shape the 16:9 view stays in the centre and the screen is padded: at the sides on wider screens, above
     and below on taller ones (16:10, 4:3, any window size).
   - **What fills the padding:** the page background, and the menu bar, which stretches across the full width and up to
     the screen's top edge.
   - **What stays inside the frame:** the menu bar's items and everything else.
   - Keep designing for 1920 x 1080; nothing else needs to change.
2. **A canvas scale guard.** While the window has no size, every canvas keeps its last good scale, so the UI keeps its
   last layout until the window has a size again.
3. **NaN-proof size checks** in the frame, the chat layout and the shop grid.

**Where:**
- The game screen's content: Root > **ContentFrame**.
- The menu bar: **BarFrame** > TopBar > Fill > **Content**, plus an **ExtendUp** strip above it.
- The main menu: MenuCanvas > **Screens**.
- The component: `Runtime/UI/Common/DesignFrame.cs`. Each axis is set to **Frame** (the 16:9 extent) or **Extend**
  (the whole parent).
- The guard: `CanvasScaleGuard.cs`. It installs itself.

**Your text colours:** the menu bar's items moved in the hierarchy. A one-time rename (Text Colours revision 2) keeps
any colours you set for them.

**If it still crashes:** send me these straight after a crash:
- `%USERPROFILE%\AppData\LocalLow\Gremlin Games\Deck Party\Player.log`
- the newest folder in `%TEMP%\Gremlin Games\Deck Party\Crashes`

## 3. How to Play: Communities tab

The main menu's How to Play now has three tabs: **Rules**, **Viewers** and **Communities**.

- **The Communities tab:**
  - It opens with a short paragraph on how communities score (two different viewers start a community, copies count once).
  - Then every community in the game: its icon and name, its rule with the real numbers (the same text as its hover
    pop-up), and the viewers in it.
  - It's built from the live data, so it follows your Game Database community edits and the language.
- **The Viewers tab:** it now counts the roster itself ("All {count} Viewers"). It used to say a fixed 59, out of date since the roster changed.
- **Code:** `HowToPlayScreen` and `RulesText.Communities`. CSV `howto.communities_tab`, `howto.communities_intro`,
  `howto.community_members`, `howto.community_no_members`; `howto.viewers_tab` now has `{count}`.

## 4. Settings menu

**What was wrong:**
- **Labels didn't fit:** row labels were a fixed 28 pt and never wrapped or shrank, so longer languages ran into their
  controls. For example, Spanish "Mostrar registro de actividad (partidas en línea)" ran under its ON/OFF switch, and
  "Sacudida de pantalla" was wider than its label column.
- **Apply covered a corner:** it floated over the Display panel's bottom-right corner, only 8 px from the last setting.
- **The hint was cramped:** the full-screen hint had a one-line slot.

**Now:**
- **Labels:** toggle labels shrink (down to 18 pt), then wrap onto a second line. Slider and name labels shrink to fit
  their column.
- **Apply:** it has its own row at the bottom right of the Display panel, inside the layout, so it can't cover a setting.
  The in-game menu's Display card does the same.
- **Hint:** it wraps, and its row grows with it.
- **Panels:** both Settings panels are 760 px tall (they were 720), centred between the title and Back.

## 5. Try it

- [ ] Shop filter: open the tray. Every count reads in full, and the last icon (Trophies) is clear of the border.
- [ ] Windowed mode: drag the window to odd shapes, very wide, very tall, and down to nothing, then back. No crash; the
      UI stays 16:9 in the middle.
  - [ ] On an ultrawide screen the padding is at the sides; the menu bar strip spans the screen with its items in the
        middle.
- [ ] Main menu > How to Play > Communities: every community with its rule and viewers. The Viewers tab shows the real number of roster cards.
- [ ] Settings in Spanish, Portuguese and Russian: nothing overlaps; Apply sits in its own row at the bottom right.
