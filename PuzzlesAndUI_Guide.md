# Puzzles map, tutorial and small UI changes (5 December)

What changed:

- **Single Player > Puzzles** now opens a level-select map with unlocks, stars and an interactive tutorial as the first level.
- **Deck Party > Puzzle Progression Tester** controls the unlocks.
- Four smaller UI changes:
  - no Go Live button on the streamer select;
  - Deplatformed / Server Down alerts in the Players panel;
  - the new next-stream pop-up;
  - Free Play, for the old set list.

**What to run:**

- Run **Deck Party > Setup > Build Everything** once. It imports the new text and creates the **Puzzle Library** asset.
- A Rebuild is optional:
  - The map, the tutorial panels, the alerts and the pop-up are all built at runtime.
  - The streamer select hides its old Go Live button at runtime. A Rebuild removes it from the scene for good.
- The network protocol and save format haven't changed.

Menus:

- **Deck Party > Puzzle Progression Tester**: unlocks, stars, the tutorial and simulated wins.
- **Deck Party > Achievements and Unlocks Tester**: the same window, opened on its Achievements page.
- **Deck Party > Select Puzzle Library**: the levels (it's created if it doesn't exist yet).
- **Deck Party > Open Puzzles and UI Guide**: this file.

---

## 1. The Puzzles map

### Where it is

- Main menu > **Single Player** > **Puzzles** opens the map.
- The Puzzles button shows your progress: levels done and stars.
- **Back** (or Esc) returns to the Single Player mode screen.
- When a puzzle season ends, the game-over screen's main-menu button reads **Back to the Map** and takes you there.
  - Quitting mid-season goes to the map too.
  - Play Again stays on the same level.
- A saved season of a map level also returns to the map when you continue it.

### The levels (built-in order)

| # | Level | Set | Stars |
|---|---|---|---|
| 1 | **Tutorial** | its own small set (always dealt the same) | none (it only unlocks level 2) |
| 2 | Going Live | preset 0 | 3 |
| 3 | Clickbait Roulette | preset 1 | 3 |
| 4 | Brand Deal Wishlist | preset 2 | 3 |
| 5 | Monetization Meeting | preset 3 | 3 |
| 6 | Algorithm Magic | preset 4 | 3 |
| 7 | **Random Mix** (bonus level) | Random Mix | 3 |

**Unlocking:**

- A level opens when the level before it is done.
- The tutorial is done when you finish it or skip it.
- A set level is done when you win it.

**Stars per level:**

1. **Cleared**: win the set.
2. **Fast**: win by stream *N*. N is the level's `fastWinStream`: 20 / 18 / 18 / 17 / 16 / 16 by default. Set it to 0 to turn this star off.
3. **Clean**: win with no Deplatform and no Server Down. Turn it off per level with `cleanRunStar`.

**Earlier wins:**

- Sets you won before this update count as cleared, with the first star.
- Wins of the same set from **Free Play** also count.

### Using it

- **Arrow keys, the D-pad or a click** move the selection. The streamer marker hops along the road.
  - It only stops on open levels.
  - A locked level shakes, and its card says what opens it.
- **Enter, A, or a click on the selected level** plays it. The card's **Play** button does the same.
  - **Set levels** go to the streamer select (fighting-game order, as before). Back on the streamer select returns to the map.
  - **The tutorial** starts straight away. It uses your last streamer, or Fate.
- The **card** beside the map shows:
  - the level number;
  - the name and tagline;
  - the set's viewers (or the level's preview picture);
  - the three goals, ticked when earned;
  - your best win.
- **Skip Tutorial** is on the card while the tutorial is selected. It asks first, then opens level 2 without a star.
- **Free Play** (bottom bar, or the Menu pad button) opens the old character-set list:
  - every set whose map level is open, plus Open Lobby and Custom;
  - Back from there returns to the map.

### Celebrations

These play once, when you come back to the map after earning something:

- New stars pop into the level's star row.
- The road to the next level lights up dot by dot.
- The padlock shakes and breaks, the level opens with a burst and a **NEW** tag, and the marker walks over.
- Any key or click skips the celebration.

### Editing the levels: the Puzzle Library asset

`Assets/DeckParty/Resources/PuzzleLibrary.asset` (Deck Party > Select Puzzle Library).

**Lock Progression:**

- Unticked, every level is open (for a demo build or a "play anything" mode).
- Ticked, the normal unlock rules apply.

**Levels, in map order.** Each level has:

| Field | Meaning |
|---|---|
| `id` | The save key. Don't rename it after release, or players lose that level's stars. |
| `scenarioId` | Which set it plays: 0-4 presets, 5 Random Mix, 8 Tutorial. |
| `tutorial` | Marks the interactive tutorial. Keep exactly one, first. |
| `bonus` | Shows a star icon instead of a number. |
| `preview` | Optional picture on the card, in place of the viewer faces. |
| `colour` | The node's accent colour. |
| `mapPosition` | Where the node sits on the map: 0-1 across, 0-1 up. The road is drawn through the nodes in list order. |
| `fastWinStream` | The Fast star. 0 means the level has no Fast star. |
| `cleanRunStar` | The Clean star. |

If the asset is missing or empty, the game uses the built-in list above.

### The map's look: UI Skin > Puzzles map

Every colour, size, sprite and timing. Empty sprites use the built-in shapes.

| Group | Settings |
|---|---|
| Background | top/bottom gradient colours, optional art + tint, map art drawn behind the road, sparkle count/colour |
| Text | title and body colours, star colours (earned / empty), optional star art |
| Road | colours (open / locked), dot size and spacing, curve amount, optional dot art |
| Nodes | size, accent, fills (open / locked), locked ring, text, cleared badge, NEW tag, optional node / ring / padlock art, tutorial icon, selected scale, NEW pulse |
| Marker | on/off, size, ring colour, hop time and height |
| Card | right or left side, width, fill, border, optional art, title/text/dim colours, goal-done colour, Play button and small buttons (fill, border, text) |
| Timing | road fill per dot, star pop, bursts on/off and their colour |

---

## 2. The interactive tutorial

### What it does

A guided first stream with its own cheap set (always the same seed). One panel at a time:

- The panel shows the streamer's portrait, the step title, typed-out text, and a hint saying what to do.
- A **spotlight** dims everything except the thing to press.
- A **ring and a bouncing arrow** point at it.
- The panel sits beside the target.

The steps follow what you actually do, not a fixed script:

1. **Welcome**: Next.
2. **Add a Viewer**: press Add Viewer.
3. **Your chat**: explains the chat and the arriving viewer.
4. **Risk**: the Deplatform Risk pips.
5. **Sub Cap**: the seat limit.
6. **Add more**: add two more viewers.
7. **End the Stream**: press it to score.
   - If the stream ended **Deplatformed** or **Server Down** instead, a step explains what happened.
   - After a Deplatform, the **Temporary Ban** step comes next (its panel moves to the bottom-left corner so the ban picker stays clear).
8. **The shop**: buying viewers.
9. **Buy one**: press a card. **Not now** moves on without buying.
   - If you can't afford one, the text says so and Next carries on.
10. **Influence**: raising the Sub Cap.
11. **Trophies**: the win condition.
12. **Go Live**: start the next stream.
13. **Done**: the tutorial is complete and level 2 opens.
    - **Keep Playing** finishes the season.
    - **Back to the Map** leaves now.

**Controls:**

- **Next** (Enter / A) moves on where no action is needed.
- Clicking the panel finishes the typing.
- **Skip** (any step) asks, then marks the tutorial skipped and returns to the map.
- A step never shows over scoring, the stream summary, a dialog, the pause menu, the outcome splash or the auction. It waits until they close.
- The tutorial season isn't saved.

### Editing its look: UI Skin > Tutorial

| Group | Settings |
|---|---|
| Panel | placement (beside the target, or a fixed corner), width, gap to the target, fill, border colour and width, optional panel art, accent stripe and colour |
| Guide | portrait sprite (or **Use Streamer Portrait**), portrait size and ring colour |
| Text | title colour and size, body colour and size, dim (hint) colour, typing speed (0 = instant) |
| Spotlight | on/off, dim colour, ring colour, width, padding and pulse; arrow on/off, colour, size, optional art |
| Buttons | Next and Skip (fill, border, text) |
| Timing | panel pop time, spotlight move time |

### Editing its words

The steps' text is in the strings CSV:

- `tutorial.<step>.title` / `.body` / `.hint`, for example `tutorial.add_viewer.body`.
- Placeholders such as `{cap}`, `{risk}`, `{trophies}` and `{streams}` are filled from the real numbers.
- Button captions are `tutorial.next`, `tutorial.skip`, `tutorial.keep_playing` and `tutorial.back_to_map`.

---

## 3. Progression Tester (Deck Party > Puzzle Progression Tester)

One window with two pages: **Puzzles** and **Achievements**. The Achievements page is the old Achievements and Unlocks Tester, unchanged.

It works in Edit Mode, where changes are saved for the next Play, and in Play Mode, where an open map updates at once.

**Unlocks:**

- **Unlock every level (testing)** overrides the locks without touching your progress. It only works in the editor and development builds.
- **Progression lock** is the Puzzle Library's Lock Progression switch. It's undoable.
- **Complete every level** and **Mark everything as seen** (which skips the pending celebrations).

**Levels.** Each level shows its state (locked / open / done / skipped) and has these controls:

- the three star toggles, **All stars** and **Not done**;
- **Simulate win**: plays a real season record through the same path as a game. It awards stars, the matching achievements and the map celebration. Set its stream and the Clean switch at the top;
- **Replay unlock**: shows that level's celebration again on the next map visit;
- the tutorial: **Complete** / **Skip** / **Not done**.

**Play Mode:**

- **Open the Puzzles map** and **Start the tutorial** jump straight there.

**Reset all puzzle progress on this PC** clears only the map's progress. Set wins in the main progress are kept.

**Testing the achievements.** The Achievements page still simulates games, unlocks and locks achievements, edits counters and syncs the stores. There are two new achievements:

- **Stream School** (`tutorial_complete`): finish the tutorial.
- **Content Machine** (`all_puzzles`): clear every puzzle level (6). Its counter is the number of levels done.

Both are added to your Achievement Library on the next Build Everything. Set their Steam and Epic ids there.

---

## 4. Streamer select: no Go Live button

- The bottom-right Go Live button is gone.
- Choosing a streamer (click, Enter or A) goes straight on, as it did once everyone had picked.
- The hint at the bottom now reads "Arrow keys or point to choose · Click or Enter to go live · Esc to go back" (`select.hint`).

---

## 5. Players panel: Deplatformed and Server Down

When another player's stream ends **Deplatformed** or **Server Down**:

- **An alert** drops in at the top of the Players panel: their name and DEPLATFORMED! / SERVER DOWN! over a burst of rays, with a shake.
  - It holds, then shrinks and flies into their row.
  - Several alerts play one after another.
- **Their row** flashes the alert colour and wobbles.
- **A badge** pops in on the row: an icon plus DEPLATFORMED / SERVER DOWN. Hover it for the stream number.
  - The badge stays until that player's next stream starts.

This covers online Turns, Free For All and 2v2 (a teammate's alert plays once per team), Couch Competitive and Versus the AI. Your own stream shows only the badge unless you tick **Alert For You**.

**Look: UI Skin > Players panel alerts (Deplatformed / Server Down):**

- alert on/off and Alert For You;
- the Deplatform and Server Down colours, and the text colour;
- alert height and time on screen;
- badge height, and words on the badge (off = icon only);
- row flash on/off, and shake strength.

**Badge icons:** UI Skin slots **Deplatformed badge icon** (73) and **Server Down badge icon** (74). Without art they use the Risk icon and a built-in plug.

---

## 6. The next-stream pop-up

When a stream starts, the pop-up shows:

- the **menu bar's stream icon**;
- **previous / total**, for example **9 / 20**;
- after a short pause, the 9 slides up and out while **10** slides in from below with a little bounce;
- the number lands with a punch, holds, and the pop-up leaves.

In multiplayer and couch play, a line under it says whose stream it is.

**Look: UI Skin > Next stream pop-up:**

- **Enabled** (off = the old "Stream 10 / 10 streams left" banner);
- icon size and colour;
- number size and colour, total size and colour, gap;
- roll delay, roll time, bounce, landing punch, hold time;
- show whose stream.

---

## 7. Choices I made (change any of them)

- **The tutorial skips the streamer pick.** It uses your last streamer, or Fate if that one is locked.
- **Skipping the tutorial** opens level 2 but gives no star. The tutorial has no stars at all.
- **Free Play** only lists sets whose map level is open, so the map stays the way to progress.
- **Locked levels** can be selected by clicking, to read what opens them, but the marker and the arrow keys skip them.
- **Random Mix** is the bonus level after the five sets.
- **Celebrations** play on the map after the season, not on the game-over screen.
- **New-level text** is all in the strings CSV in 5 languages. Spanish and Portuguese call the mode Desafíos / Desafios, as the Puzzles button already did.

**Reminder, still TEMPORARY:** the hidden auction is set to always open (`SpecialEvents.AuctionChancePercent = 100`, and `AuctionMinPlayers = 1`). Put them back to 10 and 2 before a release.
