# Puzzle Map and Staff Guide (9 December 2026, second batch)

What changed in this batch, how to check it in Unity, and where to tune it. Menu: **Deck Party > Open Puzzle Map and
Staff Guide**.

## 0. Before you test

1. Open the project and let it compile.
2. Run **Deck Party > Setup > Build Everything**. It does four things:
   - Imports the strings: 20 new rows, 4 changed, 13 removed (the intro pop-up texts and the card's old lines).
   - Moves the Puzzle Library to revision 3: the ten levels, each with its combo and key viewers. Lock Progression and
     the level pictures are kept. Other edits you made to the levels are reset, as with the last revision.
   - Updates the Game Database's communities to revision 15: the Producer joins the Hype Men. Your other community
     edits are kept.
   - Moves the UI Skin's level card width from 560 to 504, once. This only happens if it was still 560; a width you
     set yourself stays.
3. No Rebuild is needed.
4. Online: the protocol is now `deckparty-42`, so every player needs this build. The save format hasn't changed.
5. Puzzles progress is kept:
   - Corporate Synergy is put in as level 9, before Copy That.
   - A level you've already completed always counts as open, so nothing you've beaten locks again.
   - If you haven't beaten Copy That yet, it now opens after Corporate Synergy.

## 1. The Producer is a Hype Man

- **Communities:** Staff + Hype Men.
- **Shoutout:** you pick any viewer in the queue to join chat, if there's room. That viewer now scores right away,
  once plus once more per Hype Men point, the same as the Evangelist's 2-for-1!. It also counts towards the Hype Men
  chip in Community Beats (x2 to x4).
- **Look in play:** the viewer arrives and scores with the same paced beat and donation pop-up as other Hype Men's
  guests.
- **Price:** 5 → **10**, from the pricing model. The viewer it fetches scoring on arrival adds +3, and having two
  communities adds +2.
  - The Evangelist goes 35 → **38** through the same new pricing line, because it's also a Hype Man with a fetch.
  - PricingModel.md has the new line and both rows.
- **Card text:** "...if there's room. They score once right away." (all 5 languages)
- **Where:**
  - `GuestCatalog` (the Producer's communities)
  - `GameDatabase.CommunityDefaultsRevision` 15
  - `GuestPricing` ("fetched viewer scores on arrival (Hype Men)")

## 2. Revolving Door: Gen-Z and Gatekeepers only

- **Out:** every Mod (Chat Admin, Bot Detector, Tech Admin, Platform Owner).
- **Gatekeepers:** there are only two in the game, the PR Manager and the Distraught Cat. Both were already in the set,
  so none were missing.
- **In:**
  - **Junior PR Manager** (Staff + Gen-Z; also sends viewers back to the queue)
  - **Affiliate** (Gen-Z)
  - **Normie** (my pick): with no Mods left to kick the starting Ineffective Trolls, its Shield is the set's only
    answer to their Risk.
  - **Evangelist** (my pick, Trophy): it takes the Platform Owner's place. It's a Hype Man that can fetch a grown Gen-Z
    viewer back out of the queue.
- **Shop now:**
  - Normie, Distraught Cat, Gen Z with Job, Junior PR Manager, PR Manager, Doomer, Binge Bunny, Affiliate.
  - Trophy viewers: Precocious Youth, Evangelist.
  - Loyal Fan and Fish, as in every set.
- **Communities it can reach:** Gen-Z 3, Core Fanbase 4, Gatekeepers 1, Staff 1, Troll Army 1.
- **Stars:** unchanged. Grow a Gen Z with Job to 9 Cash, and grow a Binge Bunny to 9 Influence.

## 3. New level: Corporate Synergy (the Staff)

- **What it is:**
  - Set 16, level id `corporate_synergy`.
  - It's level 9 of 10 on the map, at the start of the top row, in lime green.
- **The idea:**
  - Staff draw a salary: every Staff card in the set scores **−1 Influence**.
  - The Staff community pays it back, +1 Cash and +1 Influence per point, up to 3 points (4 different Staff in chat).
  - So a full department costs 4 Influence a stream and earns back 3 Influence and 3 Cash.
  - The map card's blurb and the set's description both say this.
- **Shop:**
  - Producer, Chat Admin, Junior PR Manager, Marketing Manager, Account Manager, Chat Arbitrator, Influential Troll.
  - Trophy viewers: Clippo The Clanker, Senior Marketing Manager.
  - Loyal Fan and Fish.
- **Why each card is there:**
  - Seven different Staff cards, so the community can max out in more than one way.
  - The Producer and the Marketing Manager are the Hype Men pair.
  - The Influential Troll is the Influence source (+4). Its Risk is what the Chat Arbitrator calms.
  - Clippo is a Boomer, so it has Early Retirement.
- **Stars:**
  1. Win.
  2. **Max out Staff in a scored stream** (4 different Staff in chat).
     - This uses the new goal `CommunityMaxed`, which works for any community.
     - In the Puzzle Library, set the goal's Community. A target of 0 means the community's cap.
  3. **Never miss payroll:** win without your Influence ever running short at scoring.
     - This uses the new goal `NeverShortOfInfluence`.
- **Achievement:** "Content Machine" (all Puzzles levels) now needs 10.
- **Puzzle Progression Tester:** simulates both new goals. With "feats" unticked, Simulate Win adds a shortfall, so
  the third star stays unearned.

## 4. The level card on the map

**What it shows:**
1. **Title.**
2. **Blurb:** one short, slightly cheeky line per level. It names the communities without giving the solution away
   (CSV `puzzles.blurb.<level id>`).
3. **Combo:** the level's communities as coloured pills joined by "+". Each pill has the community's icon on a white
   disc, as on the chat avatars. Hover a pill for its rules.
4. **Key viewers:** three round faces in the level's colour, with their community badges along the ring and their
   names. Hover a face for the viewer's card. A level can list 3, 6 or 9 key viewers; with 6 or 9, the three spots
   swap in the next three every few seconds (section 9). Random Mix shows three "?" faces instead.
5. **Star goals.**
6. **Buttons:** Play / Continue, Restart, Skip Tutorial.

**Removed:** the "Level 3" label, the tagline, the long rules text, the best stream / plays line, the "Goals" header
and the old row of preview faces.

**Width:** 504 (it was 560).
- UI Skin > Puzzles map > Card size sets it.
- The new **Key viewer size** sets the largest face size (default 92).

**Nothing leaks past the card's edges:**
- The pills' text shrinks together until the row fits, from 21 down to 15. If it still doesn't fit, the names end
  in "...".
- The faces are sized from the card's width.
- Names wrap onto two lines and shrink.

**To edit a level** (Puzzle Library):
- **Focus:** the combo's communities (up to 3 are shown).
- **Key Viewers:** 3, 6 or 9 (up to 9), most important first. Leave it empty to show the set's Trophy viewers.
- **Blurb:** the CSV row `puzzles.blurb.<id>`. A level without one shows its set's description.
- **Preview:** the level's picture still shows when you set one (now 100 px tall).

## 5. No intro pop-up

- The pop-up at the start of each Puzzles level (the one with Never Show This Again) is gone, and its text rows are
  deleted. The map card replaces it.
- The other puzzle tips (Hype Men, Sub Cap, salary and so on) still show, with Never Show This Again.
- The salary tip now mentions that different Staff in chat pay some of the salary back.

## 6. The map

- **Layout:** ten levels in three rows that snake from the bottom left to the top. Corporate Synergy starts the top
  row, then Copy That, then the bonus Random Mix.
- **Positions:** set them in the Puzzle Library (Map Position, 0 to 1 across the map area).
- **More room:**
  - The map area is wider: the card is thinner, and the gap to it is 34 (it was 40).
  - There's less empty margin round the edges, so the levels spread over more of the area.
  - The margins are 0.62 of a node at the sides (was 0.8), 0.82 at the top (was 0.9) and 1.05 at the bottom
    (was 1.2).

## 7. My calls (tell me if you want them different)

1. **Your request was cut off:** "Also include the..." ended mid-sentence. I took it to mean the Producer, which is now
   a Hype Man in the Staff level. Tell me what you meant if it was something else.
2. **Revolving Door:** the Normie and the Evangelist were my picks (section 2).
3. **The Evangelist's price** went 35 → 38 with the same pricing line as the Producer.
4. **The payroll maths:** a maxed Staff community still leaves you 1 Influence down a stream (−4 +3), plus 3 Cash. The
   text says the community "soon makes up for the payroll", counting the Cash too.
5. **Star goals stay on the card** (one short line each). Without the pop-up, they're the only place they show
   before you play.
6. **The new level has no icon:** set it in UI Skin > Puzzles map > Level icons, set 16. Until then the node shows
   its number.
7. **Corporate Synergy uses the studio stream setup.**
8. **The card underneath the map** (Card on right unticked) is tight with everything on it. The right-hand layout is
   the one I sized for.

## 8. Where it is in code

| What | Where |
|---|---|
| The card | `PuzzleMapScreen.BuildCard` / `BuildCombo` / `BuildKeyViewers` / `PaintCard` / `PaintCombo` / `PaintKeyViewers` |
| Card look | `PuzzleMapLook.cardSize` / `keyViewerSize` / `EnsureRevision` (called by `UISkin.EnsureAllSlots`) |
| Levels | `PuzzleLibrary.Defaults`, `PuzzleLevel.focus` / `keyViewers` / `Blurb()`, `CurrentRevision` 3 |
| New goals | `PuzzleGoalKind.CommunityMaxed` 15 / `NeverShortOfInfluence` 16, `PuzzleGoal.community` |
| Season feats | `SeasonFeat.MostCommunityPoints` 10 / `InfluenceShortfalls` 11 (`SeasonFeats.StreamScored`, `ShortOfInfluence`) |
| Unlocks | `PuzzleProgress.IsUnlocked` (a completed level counts as open) |
| The set | `ScenarioCatalog.CorporateSynergyScenarioId` 16, `PresetCount` 9 |
| No intro pop-up | `GameController.PuzzleTips.cs` (the Intro tip removed) |

## 9. Later on 9 December: rotating key viewers and a quicker walk

**Before you test:** run **Build Everything** again. It changes two assets and keeps your other edits:
- **Puzzle Library (revision 4):** each level's key viewers grow to the new 3, 6 or 9. A list you changed yourself is
  left alone.
- **UI Skin:** the single hop goes from 0.42 to 0.36 seconds, but only if it was still 0.42.

**Key viewers, 3 / 6 / 9:**

| Level | Key viewers (in order; each line is one set of three) |
|---|---|
| Tutorial (3) | Chat Admin, Normie, Precocious Youth |
| Going Live (3) | Whale, Die Hard Fan, Internet Starpower |
| Hype Train (6) | Generous Donator, Online Journalist, Evangelist / Tabloid Reporter, Bigger Star, Normie |
| Birds of a Feather (6) | Dancing Jen, Crypto Bro, Cybersecurity Engineer / Social Media Manager, Data Broker, Mainstream Celebrity |
| Revolving Door (6) | Gen Z with Job, Binge Bunny, PR Manager / Distraught Cat, Junior PR Manager, Precocious Youth |
| Generational Trauma (6) | Big Boomer, Legacy Media Mogul, Senior Marketing Manager / Boomer Troll, Billionaire Isolationist, Crypto Bro |
| Ghost Town (6) | Forever Alone, Terminally Online, Chat Admin / Bot Detector, Tech Admin, Platform Owner |
| Exchange Programme (3) | Burner Account, Degen Dog, Whale |
| Corporate Synergy (9) | Producer, Account Manager, Chat Arbitrator / Clippo The Clanker, Marketing Manager, Chat Admin / Junior PR Manager, Senior Marketing Manager, Influential Troll |
| Copy That (6) | Parody Account, Clip Reuploader, Bigger Star / Precocious Youth, Internet Starpower, Whale |
| Random Mix | three "?" faces (no list) |

- **Which levels get how many:** the small, focused levels keep 3. Most get 6. Corporate Synergy gets 9, the whole
  department.
- **The swap:**
  - Every few seconds the three spots swap, one after another from left to right.
  - Each face fades, shrinks a touch and drifts up. The next viewer fades in, rising from just below.
  - After the last three it goes back to the first three.
- **Timing:**
  - Every 4 seconds by default (UI Skin > Puzzles map > **Key viewer seconds**).
  - One face's swap takes 0.5 s (**Key viewer fade**).
  - The swap waits while the pointer (or the pad's selector) is on a face, so a viewer's pop-up never changes under
    you.
- **Starting over:** picking another level starts it at its first three. Opening the map starts again too.
- **Odd-length lists:** a list that isn't 3, 6 or 9 still works. A short last set sits in the middle.

**The marker's walk:**
- **One smooth run:** walking several levels is now one run that eases in and out. Before, it stopped and started
  again at every level. It still hops at each level it passes, and each landing bounces the node.
- **Speed:**
  - One hop takes 0.36 s (UI Skin > Puzzles map > **Hop seconds**).
  - A longer walk takes the hop time × the square root of its length:

    | Levels walked | Before | Now |
    |---|---|---|
    | 2 | 0.84 s | 0.51 s |
    | 4 | 1.7 s | 0.72 s |
    | 9 | 3.8 s | 1.1 s |

  - Nothing takes longer than **Longest walk** (1.1 s).
- **Lower hops:** quicker hops are a bit lower.
- **A new pick mid-walk** carries on from where the marker is: turning round, or running on further without slowing
  down. Before, it snapped back to the last level it had passed.
- **Where:** `PuzzleMapScreen.Walk`, `PuzzleMapLook.WalkSeconds` / `HopHeight`.

**Code:**
- `PuzzleMapScreen.PaintKeyViewers` / `PaintKeyPage` / `AnimateKeyViewers` (`KeySlots` 3, `MaxKeyViewers` 9).
- `PuzzleLibrary.UpgradeKeyViewers` (`CurrentRevision` 4).
- `PuzzleMapLook` `Revision` 2: `keyViewerSeconds`, `keyViewerFade`, `markerMaxWalkSeconds`.

## 10. Later still: the Random Mix win streak and the Has Active filter

**Before you test:** run **Build Everything** to import the strings (8 new rows). No Rebuild is needed, and nothing
online has changed (the protocol is still `deckparty-42`).

### Random Mix win streak (the map's last level)

**What it shows:** the Random Mix card has a box under the three "?" faces:

```
[flame]  3   WIN STREAK
             Best: 5
```

- **The count:** Random Mix seasons won in a row. It counts wins in Puzzles and in Free Play, since both play the same
  set.
- **Best:** your longest streak. When the streak you're on *is* your best, the Best line lights up in the streak colour.
  With no win yet it says "Win a season to start one".
- **The flame:** orange and flickering gently while a streak is going; grey with no glow at 0.
- **Hover the box** for what counts.
- **Where it shows:** only on the Random Mix card, and only once the level is open.
- **The "?" faces:** to make room, they no longer show "Surprise!" under them while the streak box is on. Hovering a face
  still shows its note.

**What ends a streak:**
- Losing a Random Mix season.
- **Starting over a Random Mix season still in progress.** This applies to Restart on the map card and to Restart on
  Free Play's set screen. Otherwise a losing run could be restarted to keep the streak.
  - The Restart dialog says so in bold: "Starting over ends your 3-win streak."
  - The streak only ends when the new season actually starts. Backing out of the streamer select costs nothing.
- **What doesn't end it:**
  - Save & Quit (the run is still in progress).
  - Endless, Versus the AI and couch play (they don't count either way).

**The roll:** the map remembers the streak it last showed. When you come back to the card after a change, the box starts
at the old count and rolls to the new one. It waits for any star celebration and for the marker to arrive.
- **Up:** the count goes up one win at a time (coin sound per step, a chime on the last). Each step pops the number and
  the flame and flares the glow. When the count passes your old best, the Best line follows it and lights up.
- **Down (a loss):** the count shivers sideways, cools from orange to grey and drops to 0.
- It plays once. Leaving the card mid-roll skips the rest.

**Look (UI Skin > Puzzles map > Random Mix win streak):**

| Setting | What it does |
|---|---|
| **Show streak** | The box on or off. |
| **Streak icon** | Your own picture instead of the built-in flame. |
| **Streak icon keeps colours** | Ticked: your picture keeps its colours (greyed at 0). Unticked: it takes the two colours below. |
| **Streak colour** | The flame, count and glow while a streak is going. |
| **Streak cold colour** | The same at 0. |
| **Streak box** | The box behind it. |
| **Streak step seconds** | Time per step of the roll up. A long roll is sped up to at most 1.3 s. |

**Testing (Deck Party > Puzzle Progression Tester > Puzzles > Random Mix win streak):**
- **Win (+1)** and **Win 3 in a row:** the card rolls up.
- **Lose:** it rolls down.
- **Replay the roll:** rolls from 0 to the current streak again.
- **Reset best** and **Set streak:** change the numbers at once, with no roll.
- **Simulate win** on the Random Mix level also counts.
- With the map open in Play Mode, the roll plays straight away.

### Has Active filter (shop and How to Play)

- **The new option:** the filter tray (the shop's, and How to Play > Viewers') has a sixth option after Risk, Shield
  and Trophies: **Has Active**.
- **What it keeps:** viewers with an action to use in a stream. This is the same as the card's Action tag, so the
  actions a community gives also count (the Boomers' Early Retirement, Copy Pasta's copy).
- **The icon:** the UI Skin's **Action button icon** entry, the same picture as the streamer active button and the
  Players panel's active badge. While that entry is empty it's a pink star.
- **Like the other options:** it shows how many viewers match and is greyed out when none do.

### Where it is in code

- **Streak data:** `ProgressStore`:
  - `RandomStreak`, `BestRandomStreak`.
  - New: `RandomStreakShown`, `BestRandomStreakShown`, `RandomStreakChanged`, `MarkRandomStreakShown`,
    `AbandonRandomRun`, `RestartStreakWarning`.
  - Tester helpers: `SetRandomStreak`, `SetRandomStreakShown`, `ResetBestRandomStreak`.
- **Starting over:** `GameController.EndAbandonedRandomStreak`, called from `StartLocal` before the new season replaces
  the save.
- **The box:** `PuzzleMapScreen` `BuildStreak`, `PaintStreak`, `SetStreak`, `AnimateStreak`, `Flicker`.
- **The flame:** `RuntimeSprites.Flame`.
- **The filter:** `ShopFilterKind.Active` (5), `ShopFilterView` (icon from `PlayerRowView.ActiveIcon`).
- **Strings:**
  - `puzzles.streak_title`, `puzzles.streak_best`, `puzzles.streak_none`, `puzzles.streak_now`, `puzzles.streak_tip`,
    `puzzles.streak_restart`.
  - `shop.filter_active`, `shop.filter_active_tip`.
