# Puzzle Areas and Achievements Guide (18 December 2026)

What changed, how to check it in Unity, and where to change it. Menu: **Deck Party > Open Puzzle Areas and
Achievements Guide**.

**Updated 19 December:** the tabs along the bottom of the map are gone. Each area's road now ends at a map icon that
leads on to the next area and starts at one that leads back (section 1). The **Free Play** button is gone too
(section 1, "No Free Play"). Run **Build Everything** once more for the new strings.

## 0. Before you test

1. Open the project and let it compile.
2. Run **Deck Party > Setup > Build Everything**. It:
   - imports the strings (area names, the Custom Game, the map card's streamer lines, 49 new achievements, the
     Achievements screen);
   - updates the **Puzzle Library** to revision 5: adds the four areas, puts every built-in level in its area with
     its new map position and fixed streamer, and inserts the **Custom Game** level after Random Mix. Your other edits
     (pictures, star goals, key viewers, levels you added) are kept;
   - adds the new achievements to the **Achievement Library** and gives every achievement its section. Achievements
     you had already are kept as they are.
3. A Rebuild isn't needed. The main menu gets its **Achievements** button at runtime, as a copy of How to Play just
   under it. A **Rebuild** bakes the button into the scene.
4. Online: no protocol or save format change.
5. Existing progress counts once at start-up: Puzzles stars and areas, the Random Mix streak, the best Endless run,
   Versus wins and streamers you already have. On the first launch you may get a few achievement pop-ups in a row.
   Beaten Puzzles levels also unlock their streamers for single player, so you may see one "New streamer unlocked"
   notice per beaten level.

## 1. The Puzzles map in four areas

The map now shows **one area at a time**, each with its own background. Clicking an area icon on the map (or walking
to a level in another area with the keys) slides the map sideways to that area. The old background fades into the new
one, drifting a little slower than the road (parallax). A banner with the area's name and tagline slides in.

| # | Area | Levels (fixed streamer until beaten) |
|---|---|---|
| 1 | **The Basement**: "A webcam, a dream and your parents' wifi." | Tutorial (The Student), Going Live (Shinobi), Hype Train (Bro Jogan), Birds of a Feather (Rude Radiologist) |
| 2 | **The Studio Apartment**: "You moved out. The rent is mostly paid." | Revolving Door (xQueue), Generational Trauma (Palmane), Ghost Town (Ludwig van Streamhoven) |
| 3 | **The Big Leagues**: "Sponsors, staff and a lot to lose." | Exchange Programme (Train Wrex), Corporate Synergy (MrShark), Copy That (AsmonPyrite) |
| 4 | **The Afterparty**: "Random sets and your own rules." | Random Mix (Manim Maketh Man), **Custom Game** (any streamer) |

"The Studio Apartment" (mild success) and "The Afterparty" (random and custom) are my placeholder names. Change them
in the CSV (`puzzles.section.<id>.name` / `.tagline`), in all 5 languages.

- **Unlocking is unchanged:** each level opens the next. An area opens when its first level does.
- **Area icons on the map (19 December; they replace the tabs):** these are the only way between areas with the
  mouse.
  - Each area's road runs on past its last level to a round icon near the map's right edge: **Next area** over the
    next area's name. A small arrow beside it nudges towards the edge.
  - Each area after the first starts with an icon near the left edge: **Previous area** over the name of the area
    before.
  - The icons take the colours of the area they lead to. They show an arrow, or that area's **Icon** if you give it
    one in the UI Skin.
  - **Clicking one** slides the map to that area. Your streamer walks along the road (through the icons) to the
    level you last picked there, else its furthest open level.
  - **Next area is locked** until that area's first level opens. It shows a padlock and shakes when clicked; its
    pop-up says which level opens it.
  - It wears **NEW** while the next area has a level you haven't played.
  - Hovering an icon shows the area's name, tagline and stars (the stars the tabs used to show).
  - The levels of an area keep clear of its icons, so each page's road has room to reach them.
- **Header:** "Area 2 of 4", the area's name and its tagline replace the old map title.
- **New area:** when a win opens the next area, the road lights up to the Next area icon and its padlock breaks. The
  map then slides over ("New area unlocked!"), the road lights up from the Previous area icon, the level's padlock
  breaks and your streamer walks in.
- **Keys:** Left / Right (and Up / Down, the same way) walk to the level before or after. At the end of an area that's
  the next area's first level: the map slides along with your streamer. Up / Down no longer jump between areas.
  Enter plays, Esc goes back. A gamepad works the same way.
- **No Free Play (19 December):** the Free Play button at the map's bottom right is gone. A beaten level is replayed
  from the map with any streamer you have, and its set opens in Endless and Versus the AI.
  - A Free Play season you'd left unfinished can't be continued any more. Its save stays on disk until Settings >
    Reset progress.
- **Check:** open Single Player > Puzzles. With the tutorial done, the Basement's Next area icon is locked until you
  beat Birds of a Feather. Use the Progression Tester (Puzzles page) to unlock everything and click across all four.

### Where to change the look: UI Skin > Puzzles map

- **Area blocks** (at the end of the section, above Level icons): one block per area.
  - An area with no entry shows its built-in colours:
    - The Basement: warm and dim.
    - The Studio Apartment: teal.
    - The Big Leagues: black and gold.
    - The Afterparty: neon.
  - Drop a picture on **Background** (or press **Customise colours and art**). That makes the area's entry and shows
    all of its settings:

    | Setting | What it does |
    |---|---|
    | **Background** + **Background Tint** | The picture over the whole screen. It keeps its shape and just covers the screen (see **Background Fit** at the top of the Puzzles map, 20 December), so a 16:9 picture shows whole. |
    | **Top** / **Bottom** | The colours behind the picture. Unticked: the map's Background Top / Bottom. |
    | **Map Art** + tint | Art behind this area's part of the road. It slides with the levels. |
    | **Accent** | The area's banner name, the lit road, and the ring and words of the icons leading to it. |
    | **Icon** | A picture on the map icons leading to this area (empty: an arrow). It shows in its own colours. |
    | **Sparkles** | The colour of the floating sparkles in this area. |

  - **Back to the built-in look** removes the entry.
- Settings for every area (under the **Areas** header, higher up in the same section):

  | Setting | What it does |
  |---|---|
  | **Area Slide Seconds** | How long the map takes to slide to another area. |
  | **Area Fade Seconds** | How long the backgrounds take to crossfade. |
  | **Area Parallax** | How far the background drifts during a slide. It only drifts into picture that is off screen, so a picture that fits exactly stays put unless you raise **Background Zoom**. |
  | **Area Banner** / **Area Banner Seconds** / **Area Banner Band** | The name banner: on or off, how long it stays, and its band colour. |
  | **Gate Scale** | The size of the area icons against a level's node (0.84 = a little smaller). |
  | **Gate Art** | The area icons' round badge (empty: the level nodes' picture). |
  | **Gate Arrow** | The arrow on the area icons, drawn pointing right; it's turned round for Previous area. Empty: a built-in arrow. |
  | **Gate Nudge** | The small arrow beside each area icon, nudging towards the edge. |
  | **Edge Fade** | The soft edge where the road slides out of view. The area icons always sit just inside it. |
  | **Custom Icon** | The Custom Game's node (empty: a pencil). |

- **Level icons** no longer lists the Custom Game (it uses Custom Icon).
- The **reset** button keeps your area entries and level icons.

### Where to change the areas: the Puzzle Library

**Deck Party > Select Puzzle Library**:

- **Sections** lists the areas: their ids, and the fallback names and taglines used until the CSV has them.
- Each level has:
  - **Section**: the id of its area. An empty or unknown Section joins the area of the level before it. Areas only
    go forward along the road.
  - **Map Position**: where the level sits on its area's page (0-1 across and down). Across is measured between the area icons on a page that has them.
  - **Streamer**: the level's fixed streamer (None = any). See section 2.
  - **Custom**: the Custom Game level (section 4).
- To add an area:
  - Add a Section with a new id.
  - Set the first level of the area to that id.
  - Add CSV rows `puzzles.section.<id>.name` / `.tagline`.
  - Give it a look in UI Skin > Puzzles map > Areas.

## 2. Fixed streamers per level

- **Until a level is beaten** you play it with its own streamer (the table above):
  - Play goes straight into the level. There's no streamer select.
  - The level card shows the streamer's face: "Streamer: Shinobi", and under it "Win to unlock Shinobi and this set
    in other modes."
  - The map marker shows that streamer too.
- **Once it's beaten** you pick any streamer you have for a replay ("Streamer: your pick"). The card then says
  "Shinobi and this set unlocked".
- The tutorial is always The Student. The Custom Game has no fixed streamer.
- I left out **Fate** and **Ethical F**kboi**: their actives hit another player, so they do nothing in a solo level.
- **Change a level's streamer:** Puzzle Library > the level > **Streamer**. None makes the level "any streamer" from
  the start. Its card then says "Win to unlock this set in other modes".

### Streamers unlocked by Puzzles (single player)

- Beating a level **unlocks its streamer in single player**: Puzzles replays, Endless and Versus the AI.
  Versus the AI's rival is also drawn from the streamers you have.
- Until then, the streamer select shows them locked with "Beat Going Live in Puzzles to play them in single player."
- A brand-new player has these streamers in single player:
  - IRunFast, Soft Hard Body Man and Strategic Abomination;
  - Fate and Ethical F**kboi (their actives need another player);
  - Kai Sonnet once they finish an Endless run (its achievement condition, as before).
- The other ten come from the Puzzles levels.
- **Online and Couch Competitive are unchanged.** Streamers there still unlock through the achievement conditions in
  Game Database > Streamers. You said "in single player", so I kept multiplayer as it was. If you want the Puzzles
  rule online too, it's one switch (`Unlocks.IsStreamerUnlocked(type, singlePlayer)`).
- **Achievement conditions still count in single player** for streamers with no Puzzles level (Kai Sonnet). For a
  streamer with a level, beating the level is the only rule in single player.

## 3. Sets in the other single-player modes

- A level's set is unlocked in **Endless and Versus the AI once the level is beaten** (Free Play was removed on
  19 December). Before this change, a set opened when its level was *reached*.
- The character set screen shows the others locked, with "Beat Going Live in Puzzles to unlock it."
- Custom Set and Open Lobby still open with a Random Mix win.
- This means **a new player has no sets in Endless or Versus the AI until they beat Going Live.** That follows your
  rule. I can open Going Live from the start if you'd rather.
- Online lobbies are unaffected.

## 4. The Custom Game (The Afterparty)

- The last node, after Random Mix (it opens when Random Mix is beaten).
- **Play** opens the Custom Set pop-up with your saved set. **Use This Set** goes to the streamer select (any
  streamer you have), then the game.
- The card shows faces from your saved set (Trophy viewers first, without the Loyal Fan / Fish everyone has).
- It has **no stars** and doesn't count toward "levels done". A win counts toward the House Rules achievement, and
  it has its own save (Continue / Restart work as for other levels).

## 5. The achievements (57)

The built-in suite is 57 achievements: the 8 earlier ones plus 49 new. They're listed in the Achievement Library in
the order below, each with its **Section** (the Achievements screen's grouping). The store ids (Steam / Epic) are the
id in capitals (`STREAM_CASH_40`); create achievements with those API names on Steam and Epic before release.

| Section | id: name: what to do |
|---|---|
| Getting Started | `first_single_player` Going Live: finish a single-player game · `first_win` First Paycheck: win a single-player season · `wins_10` Content Creator: win 10 · `streams_100` Hundred Stream Club: end 100 streams with a score · `streams_500` No Days Off: 500 |
| Puzzles | `tutorial_complete` Stream School · `three_puzzles` Hat Trick: clear 3 levels · `area_basement` Moving Out / `area_studio_apartment` Paid the Rent / `area_big_leagues` Made It: clear every level in that area · `all_puzzles` Content Machine: clear all 10 · `stars_15` Rising Star: 15 stars · `stars_all` Platinum Plaque: every star · `perfect_level` Flawless: 3 stars on one level |
| Big Streams | `stream_cash_40` Big Payday / `stream_cash_100` Money Printer: Cash in one stream · `stream_influence_15` Influencer · `stream_trophies_5` Trophy Cabinet: 5 Trophy viewers in a scored chat · `chat_25` Packed House: 25 viewers in a scored chat · `sub_cap_40` Stadium Tour · `influence_held_40` Power Broker: 40 Influence banked · `streak_8` On a Roll / `streak_15` Unstoppable: scored streams in a row |
| Ways to Win | `clean_win` Terms of Service: no Deplatform or Server Down · `fast_win` Speedrunner: by stream 10 · `last_stream_win` Down to the Wire · `custom_win` House Rules · `random_streak_3` Hot Streak · `streamers_5` Versatile: wins with 5 different streamers |
| Mishaps | `first_deplatform` Community Guidelines · `deplatform_25` Repeat Offender · `first_server_down` Server Meltdown · `edge_stream` Living on the Edge: score one Risk from the limit · `payroll_problems` Payroll Problems (secret): run short of Influence for fees |
| Viewers and Actions | `viewers_100` Big Spender · `trophies_25` Trophy Hunter · `actions_200` Hands-On Host · `actives_50` Main Character Energy · `remove_viewer` Spring Cleaning · `retirements_10` Retirement Plan · `copy_forever` Ctrl+C, Ctrl+V · `kicks_50` Bouncer: Mods kick 50 · `hype_25` Hype Squad: Hype Men's guests score on arrival 25 times · `community_max` Community Pillar · `communities_6` Melting Pot |
| Streamers and Unlocks | `first_streamer_unlock` New Talent · `all_streamers` Full Roster: all 16 in single player · `first_emote_unlock` Emote-Only Mode |
| Game Modes | `first_endless` 24/7 Stream · `endless_30` Marathon Stream / `endless_50` Forever Live: streams lasted in one Endless run · `versus_win` Beat the Algorithm · `first_multiplayer` Collab Stream · `mp_win` Top of the Charts: competitive win (online or couch) · `team_win` Tag Team: 2v2 · `coop_25` Better Together · `auction_win` Going Once, Going Twice (secret) |

- **What counts:**
  - Only your own moves count. Watching another player counts nothing. In 2v2 and co-op, your teammate's recruits
    and actions are theirs, while shared results (streams, Deplatforms) count for both.
  - "Single-player season" means Puzzles or Versus the AI (the tutorial and Endless don't win).
  - Couch Competitive: a game with a winner counts as a competitive win for this PC, whichever seat won. A draw
    doesn't.
  - Online wins count when the results screen shows you (or your team) first.
- **Secret achievements** show "Secret Achievement" and a question mark until they're unlocked.
- **Counters:** they go up as you play, are saved every 3 seconds and when the game closes. An unlock is saved
  straight away.
- **The new counters** are appended to `AchievementStat` (8-48). For your own achievements, pick any stat and a
  target. **Key** is only for Puzzle Area Cleared: the area's id.
- **Two targets follow the content:**
  - `all_puzzles` counts 10 levels.
  - `all_streamers` counts 16 streamers.
  - Change their **Target** if you add levels or streamers.
  - `stars_all` works out the total itself.

## 6. UI Skin > Achievements

A new section below the Puzzles ones.

- **Achievement icons:**
  - One row per achievement, grouped by section.
  - **Icon** is the picture once it's unlocked. **Locked** (optional) is shown before. Without it, the icon is drawn
    in **Locked Tint** (grey and see-through).
  - **Find by file name** fills empty rows with sprites named after the id: `stream_cash_40`,
    `Achievement_stream_cash_40`, and `..._locked` for Locked.
  - An empty row uses **Default Icon**, else a trophy the game draws (gold once unlocked). Secret ones use
    **Hidden Icon**, else a question mark.
- **Icons:** Icon Plate (the round plate behind icons) and the unlocked / locked plate colours.
- **Colours:**
  - **Colours From** is the Site Colours panel (Pop-ups by default) that fills every unticked colour.
  - **Accent** (gold) is used for "Achievement unlocked", the progress bars and the unlocked card edges.
  - Inside, border, name and description colours.
- **Pop-up when one unlocks:**
  - **Pop-up** off brings back the old small notice.
  - **Corner** (Top Right by default, below the menu bar) and **Offset** place it.
  - **Width**, **Icon Size** and **Seconds** (it stays 4 s; several queue up).
  - **Art** is a 9-sliced card picture. **Shine** is the light sweep.
- **Achievements screen:**
  - Backdrop (dims the menu background).
  - Card width / height / icon size. The list fits as many columns as there's room for: 3 at the defaults.
  - Locked card fill and the progress track.
  - Show Progress ("12 / 25" with a bar) and Show Date (the unlock date in the player's language).
  - **Buttons** colours the section buttons and Back. The open section takes the Accent.
- **Check:** Deck Party > Achievements and Unlocks Tester > Achievements > **Unlock** on any row, in Play mode. The
  pop-up slides in.

## 7. The Achievements screen

Main menu > **Achievements**:

- The title, "23 of 57 unlocked (40%)" and a bar.
- Down the left, the sections with their counts ("Puzzles 4/12"). **All** lists every section under its header.
- The cards show the icon, the name, what to do, then progress for counters past 1, or the unlock date.
- Esc or Back returns to the main menu.
- The gamepad walks the section buttons and the cards, and the list scrolls to keep the selected card in view.

## 8. Tester changes

Deck Party > Achievements and Unlocks Tester:

- Each achievement's counter line shows its key (areas) and its section.
- **Counters** has one row per Puzzles area for Puzzle Area Cleared.
- **Streamers** shows, for streamers with a Puzzles level, whether they're unlocked in single player and which level
  unlocks them.

## 9. Calls I made (tell me if you want them otherwise)

1. Puzzle streamer locks are **single player only**. Online and couch keep the achievement conditions (section 2).
2. Endless and Versus the AI have **no sets until Going Live is beaten** (section 3).
3. The streamer per level: my picks, matched to each level's theme. Fate and Ethical F**kboi are left out.
4. Placeholder names: **The Studio Apartment** and **The Afterparty**.
5. The Custom Game opens after Random Mix and has no stars.
6. All 49 new achievement names and descriptions are drafts in all 5 languages (CSV status `draft`).
7. Store ids are the ids in capitals. Nothing is created on Steam or Epic until you add them there.

## 10. Where in code

| What | Where |
|---|---|
| Areas and levels (sections, fixed streamers, Custom Game, revision 5 upgrade) | `Runtime/Progression/PuzzleLibrary.cs` |
| The map (strip of pages, backgrounds, banner, area icons, streamer row, Custom Game launch) | `Runtime/UI/Menu/PuzzleMapScreen.cs` |
| Area looks | `Runtime/Data/PuzzleMapLook.cs` (`PuzzleAreaLook`); inspector `Editor/UISkinEditor.Puzzles.cs` (`DrawAreas`) |
| Fixed streamer launch | `SinglePlayerLaunch.FixedStreamer` (`SceneFlow.cs`), `GameController.StartLocal` |
| Single-player streamer unlocks | `Runtime/Progression/Unlocks.cs` (`IsStreamerUnlocked(type, singlePlayer)`, `StreamerMask`, `RequirementText`) |
| Set unlocks | `Runtime/Progression/SetUnlocks.cs` |
| Achievement list, sections, counters | `AchievementLibrary.cs`, `AchievementDefinition.cs` (`AchievementStat`, `AchievementCategory`), `Achievements.cs` |
| Counting from play | `Runtime/Progression/AchievementTracker.cs` (fed by `GameController.OnPlayerState` / `ReportGameFinished` / `ReportMatchResult`), `Core/SeasonFeats.cs` (chat size, communities, edge streams), `PuzzleProgress.UpdateAchievementCounter` |
| Pop-up, saving, sync at start | `Runtime/UI/Common/AchievementPopUp.cs`, `Runtime/Progression/AchievementRunner.cs` |
| Achievements screen and menu button | `Runtime/UI/Menu/AchievementsScreen.cs`, `MainMenuScreen.EnsureAchievementsButton`, `MainMenuSceneBuilder.BuildMainScreen` |
| Look and icons | `Runtime/Data/AchievementLook.cs`, `Runtime/Visuals/AchievementVisuals.cs`, `Editor/UISkinEditor.Achievements.cs` |
