# Puzzle Rework Guide (9 December 2026)

What changed in this batch, how to check it in Unity, and where to tune it. Menu: **Deck Party > Open Puzzle Rework
Guide**.

## 0. Before you test

1. Open the project and let it compile.
2. Run **Deck Party > Setup > Build Everything**. It imports the strings (64 new rows, 12 removed), moves the Puzzle
   Library to the nine new levels and updates the Game Database's communities (revision 14: the Billionaire Benefactor
   leaves the Boomers). No Rebuild is needed.
3. Old saves:
   - Puzzles saves and cleared marks of the four removed sets (Clickbait Roulette, Brand Deal Wishlist, Monetization
     Meeting, Algorithm Magic) no longer count for anything.
   - A Random Mix third star earned before today is taken back once: that star means something else now (section 5).
   - Saved games from before today still load (state format 22 reads the old ones).
4. Online: the protocol is `deckparty-41`, so every player needs this build.

## 1. Card changes

| Card | Now | Before |
|---|---|---|
| **Fish** | +1 Cash, cost 2. You start with **4**. | +1 Influence, cost 3, you started with 2 |
| **Loyal Fan** | +1 Influence, cost 3. You start with **2**. | +1 Cash, cost 2, you started with 4 |
| **Whale** (the shark card) | **+4 Cash**, cost 8 | +4 Influence, cost 12 |
| **Billionaire Benefactor** | Core Fanbase, +4 Influence, no action, cost 12 | a Boomer with Early Retirement, cost 17 |
| **Burner Account** | cost **10**; **Burn It** scores **+10 Influence** on the spot (it flies from the card like a mid-stream scoring), then the card leaves your Audience for good | cost 3; Burn It banked its own price |
| **Copy Pasta** (Parody Account, Clip Reuploader) | with the point, a copy of a **Trophy viewer is for good** too. Costs 17 and 13. | a Trophy copy lasted one stream; costs 12 and 8 |

- Prices come from the pricing model (`GuestPricing`, see PricingModel.md). Two pricing lines are new:
  - Copying a Trophy viewer for good is worth +10.
  - Burn It's one-off +10 Influence is worth +7, which puts the Burner Account at the 10 you asked for.
- Where to tune:
  - Burn It's amount: `GameRules.BurnerAccountInfluence`.
  - Permanent Trophy copies: `Communities.CopyPastaKeepsTrophies`.
- The tutorial's money still works out exactly with the swap (section 3).

## 2. No pop-ups on Deplatformed or Server Down

- **Deplatformed:** the DEPLATFORMED! banner no longer shows, because it covered the Temporary Ban picker. The picker
  opens straight away; its title already says DEPLATFORMED!. The board still shakes and flashes.
- **Server Down:** no banner either. The stream summary shows it, with the last viewers who came in.
- Rivals' Deplatforms and Server Downs still show on their Players panel card.

## 3. The tutorial

- There are four guided streams and four shops, with fixed queues, and the money works out exactly.
- Each idea only comes up when the game needs it:

| Part | What happens |
|---|---|
| **Stream 1** | Adding viewers, the chat, filling it (End the Stream waits until it's full), what each viewer earns, End the Stream. One Ineffective Troll comes in, but Risk isn't explained yet. Pays exactly 5 Cash and 2 Influence. |
| **Shop 1** | What the shop is, buy the **Chat Admin**, Go Live. |
| **Stream 2** | The Deplatform lesson: at 2 Risk, Deplatform Risk is explained and you add one more anyway. Deplatformed, then the Temporary Ban, where only a viewer carrying Risk can be picked. |
| **Shop 2** | Nothing is affordable (1 Cash; a Fish costs 2). Go Live. |
| **Stream 3** | The Chat Admin's action: two Ineffective Trolls come in and the Chat Admin kicks one. In the guided streams a kicked viewer goes to the back of the queue, so nothing else risky comes in. Fill the chat and end it. |
| **Shop 3** | Communities and the Core Fanbase (their cards ringed). Buy the **Normie** and see its Shield. Go Live. |
| **Stream 4** | Two Ineffective Trolls, one away from a Deplatform, then the Normie's Shield cancels one. Fill the chat safely and end it. Its Core Fanbase scores twice for certain, which pays for the next shop. |
| **Shop 4** | **Remove a Viewer** on an Ineffective Troll, Trophy viewers and the win, The Student's **Student Discount**, and the free **Precocious Youth**. Go Live, then **Keep Playing** or go back. |

- The tutorial set is Chat Admin, Normie, Die Hard Fan and Precocious Youth.
  - The Hype Men left the tutorial: they get their own puzzle level and tips.
  - The Sub Cap stays 6 for the whole guided part. Raising it is a pop-up after Keep Playing.
- After Keep Playing, these one-time pop-ups remain:
  - the first Trophy viewer in chat
  - the Trophy goal reached
  - the first Server Down
  - the Sub Cap, in the first shop after the guided part
- Where it lives:
  - Code: `GameController.Tutorial.cs`.
  - Queues: `PartyEngine.TutorialOpening` / `TutorialDeplatformStream` / `TutorialAdminStream` / `TutorialFanbaseStream`.
  - Rules: `GameRules.TutorialGuidedStreams` / `TutorialFanbaseStream`.
  - Text: CSV `tutorial.*`.

## 4. The nine Puzzles levels

The character sets are now the Puzzles map's levels, in its order. Each one is built around one idea.

| # | Level (set id) | The idea | Star 2 | Star 3 |
|---|---|---|---|---|
| 1 | **Going Live** (0) | Starter: no actions, a little Risk, good resources | Win by stream 20 | Never Deplatformed |
| 2 | **Hype Train** (9) | Hype Men and Server Down | Win by stream 18 | Never Server Down |
| 3 | **Birds of a Feather** (10) | Group scoring, with peekers to line the group up | 5 Dancing Jens in one scored stream | 5 Crypto Bros in one scored stream |
| 4 | **Revolving Door** (11) | Gen-Z grows on every entrance; Mods and Gatekeepers send viewers round again | One Gen Z with Job grows to 9 Cash | One Binge Bunny grows to 9 Influence |
| 5 | **Generational Trauma** (12) | Boomers retire early, Millennials inherit | Use Early Retirement 3 times | The same Millennial inherits 3 times |
| 6 | **Ghost Town** (13) | Lurkers and empty seats, Mods to clear the chat | 2 scored streams with only Lurkers in chat | Kick 5 viewers back to the queue in one stream |
| 7 | **Exchange Programme** (14) | Influence is scarce (no Loyal Fan on sale); the Burner Account turns Cash into it | Win by stream 18 | Hold 20 Influence at once |
| 8 | **Copy That** (15) | Copy Pasta, permanent Trophy copies | Copy 3 viewers for good in one stream | Win by stream 14 |
| 9 | **Random Mix** (5), bonus | Unchanged | Win by stream 16 | Win with no viewer carrying Risk left in your Audience |

- Star 1 is always the win (4 Trophy viewers in one scored stream).
- Each set's viewers are in StreamersViewersCommunities.md section 5.
- Every set sells Loyal Fan and Fish, except that Exchange Programme leaves the Loyal Fan out (`ScenarioDefinition.NotSold`).
- Every set has at least one Trophy viewer.
- Code: `ScenarioCatalog`, set ids 9-15. The old ids 1-4 aren't reused.

## 5. How the star goals work

- **Stars count only when you win the level.** A goal met in a run you then lose gives nothing.
- The level card and the intro pop-up list the goals.
- Each goal is a `PuzzleGoal` (kind, number, viewer) on the level's `secondStar` / `thirdStar` in the **Puzzle Library**
  (Deck Party > Select Puzzle Library). You can change the numbers and kinds there.
- If you clear a goal (kind None), that level has one star fewer.
- The kinds:

| Kind | Met when (in a won run) |
|---|---|
| WinBy | You won on or before stream N |
| NeverDeplatformed / NeverServerDown / CleanRun | No Deplatform / no Server Down / neither |
| CopiesInStream | A stream was scored with N copies of the viewer in chat |
| CashReached / InfluenceReached | One card of the viewer reached N printed Cash / Influence (its own plus what it grew) |
| EarlyRetirements | Early Retirement was used N times |
| SameHeir | One Millennial card inherited N times |
| LurkerStreams | N streams were scored with nothing but Lurkers in chat |
| KicksInStream | Mods' kicks sent N viewers back to the queue in one stream |
| InfluenceHeld | You had N Influence banked at once |
| PermanentCopiesInStream | Copy Paste made N copies for good in one stream |
| NoRiskyAudience | No card carrying Risk was left in your Audience when you won |

- **Under the hood:**
  - The season keeps its feats in `PlayerState.Feats` (`Core/SeasonFeats.cs`), saved with the game (state format 22).
    The engine updates them as you play: stream scored, kicks, permanent copies, inheritances, Early Retirements,
    Influence banked, and card growth at the end of every stream.
  - A new goal kind only needs a new feat there and a line in `PuzzleGoal.MetBy`. The save format doesn't change.
- **Changing the level list:**
  - If you edit the Puzzle Library asset, your edits stay.
  - When the built-in list changes in code (`PuzzleLibrary.CurrentRevision`, now 2), Build Everything resets the asset
    to it. It keeps your "lock progression" setting and the preview pictures (by level id).
- **Level icons:** the new levels have no UI Skin level icons yet, so the map shows their numbers. Add icons in UI Skin
  > Puzzles map > Level icons.
- Achievement **Content Machine** (`all_puzzles`) now needs all 9 levels.

## 6. Puzzle tips

- Puzzles levels show short tips, in the tutorial's pop-up style, with The Student as the guide, the first time
  something happens in a run.
- They don't show in the tutorial, Free Play or other modes.
- Each pop-up has two buttons:
  - **Got It** closes it. It shows again in your next run of that level.
  - **Never Show This Again** hides that tip on that level for good.
- Settings > Reset progress shows every tip again. So does the tester (section 7).
- Tips wait for scoring, dialogs, summaries and the stream pop-up to finish, and one queued after another waits its
  turn. A stream tip whose stream ended before it could show is dropped.
- Enter, Space or Esc (or the pad's Confirm / Back) works as Got It.

| Tip | When it shows |
|---|---|
| **Level intro** | The first stream of every level: the level's idea and its star goals (title = the level's name) |
| **Hype Men** | The first time a Hype Man brings someone in (the guest is ringed) |
| **One seat left** | One seat left while a Hype Man is still in the queue: the next one could take the server down |
| **On the payroll** | The first viewer in chat who costs Influence when scored (Staff on a salary) |
| **Sneak peek** | The first peek at the queue (Approve / Deny) |
| **Better together** | Two copies of Dancing Jen or Crypto Bro in chat |
| **Back in the queue** | The first viewer kicked back to the queue |
| **Early Retirement** | The first Boomer with Early Retirement in chat |
| **Lurkers** | Forever Alone or Terminally Online in chat |
| **Burn It** | A Burner Account in chat |
| **Copy Pasta** | A Copy Pasta viewer in chat |

- Code: `GameController.PuzzleTips.cs`.
- "Never show" list: `PuzzleTipsStore`, PlayerPrefs `dp.tips.never.v1`.
- Text: CSV `tip.*` (intros are `tip.intro.<level id>`). A level you add to the Puzzle Library without an intro string
  uses its set's description.
- Look: UI Skin > Tutorial (tips use the tutorial's overlay).

## 7. Testing tools

Open **Deck Party > Puzzle Progression Tester**:

- Per level: tick stars by their goal, Simulate win, replay a celebration.
- **level's feats done** (a toggle beside Simulate win, on by default): a simulated win also fills the feats the
  level's star goals need (copies in a stream, kicks, inheritances...), so they count as met.
- **Show every puzzle tip again** clears the "never show" list (it says how many are hidden).

## 8. Calls I made (change any of them)

1. **Stars need a win.** A goal met in a lost run doesn't count.
2. **Going Live has one Trophy viewer** (Internet Starpower), as in your list. It's also a Shield, with the Die Hard
   Fan.
3. **"Random Selection"** kept the name Random Mix. Its third star used to be the clean run and is now "no risky
   viewer left in your Audience" (Remove a Viewer on every risky card).
4. **Exchange Programme:**
   - It sells no Loyal Fan, but you still start with 2.
   - Influence also comes from the Troll Army's points (Burner Account and the Ineffective Trolls are both in it).
   - Its goal is "hold 20 Influence at once".
5. **Revolving Door** has no Shield card.
6. **Goal numbers I picked:** Early Retirement 3 times, the same heir 3 times, 2 Lurkers-only streams, 5 kicks in one
   stream, 3 permanent copies in one stream.
7. **Fifteen viewers are in no set any more:** Producer, Ban Speedrunner, Power User, Clippo The Clanker... (list in
   StreamersViewersCommunities.md section 5). They only come up in Random Mix, Open Lobby and the custom set.
8. **The "On the payroll" tip** shows for any viewer that costs Influence. The first one is in Birds of a Feather (the
   Cybersecurity Engineer or Social Media Manager). The Marketing Manager isn't in any level now.
9. **The tutorial's Server Down pop-up** can't come up during the tutorial any more, because it has no Hype Men left.
   It can still come up after Keep Playing if the chat goes over.
10. **Copy Pasta prices went up** (17 and 13) because a permanent Trophy copy is now possible.
