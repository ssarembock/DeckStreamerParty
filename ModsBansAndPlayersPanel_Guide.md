# Mods, Temporary Bans and the Players Panel (7 December 2026, third batch)

What changed in this batch, where to tweak it, and how to try each part in Unity. Open this file from **Deck Party >
Open Mods, Bans and Players Panel Guide**. Section 10 covers the fourth batch from the same day: the tutorial's new
Deplatform stream.

## 0. Before you play

1. **Deck Party > Setup > Build Everything.** It imports the strings (15 rows rewritten and 6 new, in all 5
   languages). It also runs Game Database communities revision **12**, which takes the Staff off the Data Broker in your
   Database edits once and leaves your other edits alone.
2. **Rebuild Scenes and UI Prefabs** isn't needed. Everything new is built at runtime: the player cards, the alert and
   the streamer grid. A Rebuild only saves the streamer select's 9 columns into the scene.
3. Versions: network protocol **deckparty-38**, because the Data Broker's numbers changed, so everyone in a lobby needs
   this build. The save format is unchanged (21).

## 1. Mods kick viewers back to the queue

The Mods' removal actions no longer take a viewer out for the rest of the stream. The viewer goes back to a **random
spot in the queue** and can join again later in the same stream:

| Card | Action | Kicks |
|---|---|---|
| Chat Admin | Remove From Chat | 1 viewer (can kick itself) |
| Tech Admin | Admin Rights | 1 viewer (can kick itself) |
| Platform Owner | Free The Speech! | 1 viewer (can kick itself) |
| Power-Tripping Mod | Ban Hammer | 1 viewer (can kick itself) |
| Bot Detector | Bot Removal | 2 viewers sitting next to each other (can include itself) |

- **How it plays:** kicking a risky viewer now only **buys time**: it lowers your Risk now, but you may draw it again
  before the stream ends. That makes kicks a timing tool: use them late in a stream, or when a big viewer is next.
- **An action can't be used twice in one stream.** A viewer whose action was already used keeps it used if it comes
  back. A Mod that kicked itself can join again but can't kick again that stream. Mods points still give extra uses
  as before.
- **Risk comes back with the viewer.** The Power-Tripping Mod that kicks itself takes its Risk out of chat, and brings
  it back if it is drawn again.
- **Mods vs Gatekeepers:** both now send viewers back to the queue. Mods choose who goes; Gatekeepers send random
  viewers.
- **Activity log:** "X was kicked back to the queue by Y."
- **Updated texts:** the card descriptions, the targeting prompt, and the tutorial's Chat Admin texts ("kick it back
  to the queue; it might join again later").
- **The Voyeurs' peek works the same way (follow-up the same day).** The Cybersecurity Engineer (Read Access), Social
  Media Manager (Sneak Peek) and Data Broker (Harvest Data) look at the next viewer in the queue. **Deny** now sends that
  viewer back to a random spot in the queue, where they can be drawn again this stream; before, they sat out the rest
  of the stream. The Deny button's hover text and the log ("X is denied and goes back to the queue") say so. A random
  spot can be the very next place, so a denied viewer may come straight back.
- **Unchanged:** the shop's **Remove a Viewer** still removes a card for good.
- **Tutorial stream 2:** the kicked Ineffective Troll goes back into the queue. If it comes back while you fill the
  chat, that's at most Risk 2 (the limit is 3), so the stream can't be deplatformed.

**Try it:** start Algorithm Magic (it has every Mod). Kick a viewer with the Chat Admin, then keep adding viewers. The
kicked viewer can join again, and the Chat Admin's own action stays used.

## 2. The Deplatform Temporary Ban: any card in your Audience

> **Changed back on 8 December:** the picker offers only the viewers in this stream's chat again (see
> `PacingDonationsAndSetLocks_Guide.md`, section 2). The rest of this section describes the 7 December version.

**What it used to do (checked in the code):** the ban picker only offered the viewers who were **in chat when the
stream was deplatformed** (risky or not). That's why it never showed your whole collection.

**Now:**
- Every viewer card in your Audience is offered. The viewers that were in chat come first, then the rest of your
  Audience.
- Temporary returned copies (AsmonPyrite's Unclean The Room) aren't offered. They leave after the stream anyway.
- The banned card sits out your next stream, as before.
- The picker scrolls, so a large Audience fits. In 2v2 it still shows the two players' cards in two columns.
- If the online turn timer runs out, a random card from the whole Audience is banned.
- The AI in Versus the AI bans a viewer carrying Risk if it has one, else a card that isn't a Trophy viewer, the
  cheapest first. Before, it took the first viewer from chat. With the whole Audience to choose from, that could have
  been a Trophy viewer.

**Try it:** in any set, add risky viewers until the stream is deplatformed. The picker now lists your whole Audience.

## 3. Data Broker

- **Communities:** Voyeurs only (it was Staff and Voyeurs).
- **Influence:** 0 (it was −1).
- Unchanged: cost 5, +3 Cash, Risk 1, the Harvest Data action, the Going Live set.
- It is still the Social Media Manager's risky variant (it uses that card's art until it has its own), but it no
  longer matches it exactly.
- The Game Database: revision 12 takes the Staff off the Data Broker in your Database edits once. If you want it back
  in the Staff, add it again in the Database after the Build Everything.

## 4. Tutorial

- **The stream pop-up comes first.** Every stream's rolling "Stream n" pop-up plays before the tutorial's panel. While
  the pop-up is on screen no tutorial panel shows, and a panel that was already up hides until it has faded. The first
  stream gets the pop-up too (the tutorial used to skip it).
- **New one-time pop-up "You can win right now!".** After Keep Playing, it appears the first time the chat holds enough
  Trophy viewers to win. It points at End the Stream and says that ending now wins the set. If something else is
  showing first and the chance has passed by its turn (the stream ended, a viewer left), it's skipped.
- **The tutorial is won with 3 Trophy viewers** (`GameRules.TutorialTrophiesToWin`). The other Puzzles levels and
  single player still need 4. The menu bar ("n/3"), the Trophy tooltips, the welcome line in the log, the tutorial's
  Trophy texts, the game-over text and the tutorial's goal on the Puzzles map all show 3.
- The texts are in the CSV: `tutorial.info_trophy_goal.title` / `.body`.

## 5. Streamer select: two even rows

The select screen has 18 tiles (16 streamers, None and Random), so it now shows **two rows of 9** instead of 10 and 8.
The number of columns is half the tiles, rounded up, so the rows stay even as streamers are added. With an odd number
of tiles, the second row is one shorter. Older scenes switch at runtime.

## 6. The Players panel: one card per player

Multiplayer, couch play and Versus the AI show each player in the left column as a short card (reworked the same day
to half the first version's height):

```
 ┌──────────────────────────────────────────────┐
 │  [portrait]✓                                 │
 │                 💰 12   ✦ 5   🏆 2   [⚠]   🔇 │
 │ • Player Name    (small line: turn/presence)  │
 └──────────────────────────────────────────────┘
```

- **Left:** the streamer's portrait (46 px; 38 px with more than 4 players) with the player's name under it and their
  colour dot beside the name. Only the name: no streamer name and no "(you)" (the lobby still shows "(you)").
- **Height:** the portrait and name plus 6 px of padding above and below (82 px, 72 px with more than 4 players).
- **Right:** the row of icons, centred in the space beside the portrait: Cash, Influence and Trophy viewers owned.
  After a stream that ends **Deplatformed** (or **Server Down**), a 4th icon is added. It stays until that player's
  next stream starts, and hovering it says what happened.
- **No host crown** on these cards (the lobby still shows it).
- **Ready tick:** on the portrait's top-right corner. **Rank** (when shown): top-left corner. **Mute button:** at the
  card's right end, on other players' cards only.
- **Small line under the icons**, on the right: turn notes, what a player is looking at, and the AI's last stream. Take
  Turns, couch and Versus keep room for it, so the cards don't jump.
- **Your name now shows.** In the first version the name's text box was shorter than one line of text, and TextMesh
  Pro's "…" truncation then hides the whole line. The box is now taller than the text.
- **Colours:** UI Skin > Players and emotes (rows) and Text Colours > Player rows, as before.
- **Emotes:** a player's emote first appears in the **middle of their card**, then floats as before.

## 7. The Deplatformed / Server Down alert

The alert still drops in at the top of the Players panel, with the player's name and **DEPLATFORMED!** / **SERVER
DOWN!**, shakes and holds. Then its words and background **fade where they are**, while **only the icon** flies on an
arc, shrinking, into the 4th icon spot on that player's card.

**What happens on the card when the icon lands** (reworked the same day; no effects behind the icon):
1. The card shakes slightly side to side and settles back in place, with a soft thud. At the same time the
   Deplatformed / Server Down icon pops into its spot on the right.
2. **DEPLATFORMED** or **SERVER DOWN** (in the outcome's colour) shows just left of the icon, over the Cash / Influence
   / Trophy icons, which are hidden completely meanwhile.
3. After 2 seconds the words fade away and the three icons fade back in underneath.
4. The card ends as before: the three icons with their values, and the 4th icon added.

With the alert switched off (or for your own stream, unless "Alert for you" is on), the card does the same as soon as
the stream ends. If the player's next stream starts during it, the words go at once and the icon is removed.

UI Skin > Players panel alerts:
- **Row Shake** (it was Row Flash; your setting is kept) turns the card's shake and thud on or off.
- **Shake** sets how hard the alert shakes; the card shakes at about half of it.
- **Reason Seconds** (new, default 2) is how long the words stay. 0 means no words: the icon is just added.

- UI Skin > Players panel alerts: colours, height, hold time, shake and row flash work as before.
- **Badge height** and **Show words** now only apply to list-style rows, and the game no longer uses any. The cards size
  the badge to their row of icons and show only the icon.

## 8. Calls I made (tell me if you want them the other way)

1. **Server Down also gets the 4th icon**, not only Deplatformed (the badge always covered both).
2. **The badge on the card is icon only**, with no "Deplatformed" word. The hover text names it.
3. **The host crown is gone from the in-game cards only.** The lobby's player list keeps it.
4. **Every peek's Deny sends the viewer back to the queue,** including the put-aside Success Kid's peek (it shares the
   same Deny). The put-aside Grumpy Cat's "deny one of the next 3 for the night" still keeps that viewer out.
5. **The AI's Temporary Ban** picks a risky viewer first, else a cheap non-Trophy one. With the whole Audience on
   offer, its old "first in the list" could have been a Trophy viewer. Turn timeouts online still ban at random.
6. **The tutorial's first stream** now also shows the stream pop-up before the Welcome panel.

## 9. Where it lives (for later changes)

(The tutorial's Deplatform stream is in section 10.)

| What | Where |
|---|---|
| Kicks back to the queue | `PartyEngine.Boot` / `BootPair` (`LeaveReason.SentOutside`) |
| Peek Deny back to the queue | `PartyEngine.RejectPeeked` (`ReturnToPool`; `GuestRejected` with A = 1, log `log.denied_queue`) |
| Ban picker list | `PartyEngine.CheckRaid` (`RaidSuspects`: chat first, then the Audience); AI `SimpleAI.BestBan` |
| Data Broker | `GuestCatalog` (stats, communities); `GameDatabase.CommunityDefaultsRevision` 12 |
| Tutorial pop-up order and the Trophy goal pop-up | `GameController.Tutorial.cs` (`UpdateTutorial`, `InfoTrophyGoal`); `BannerView.IsBusy` / `IsShowingStreamCount` |
| Tutorial goal | `GameRules.TutorialTrophiesToWin`, set in `PartyEngine.CreateGame` |
| Streamer grid | `StreamerSelectScreen.FitGrid`, `StreamerSelectBuilder` |
| Player cards | `PlayerRowView` (`CardLayout`, `FitCard`, `LayoutCard`), `OpponentsView` |
| Alert | `PlayersPanelAlert` (Body fades, Icon flies) |
| Emote start | `PlayerRowView.EmoteOrigin`, `EmoteView.Show` |

## 10. Tutorial: the Deplatform stream (fourth batch, same day)

The guided part now has a Deplatform lesson as **stream 2 and shop 2**. Everything after it moved up one: the Chat Admin
stream is stream 3, the communities / Hype Men shop is shop 3 and the Marketing Manager stream is stream 4. Shop 1 is
unchanged; stream 1's steps are too, but its queue now has one Ineffective Troll instead of two (see below).

Try it with **Deck Party > Setup > Build Everything** first (it imports the 16 new tutorial rows). Then play the tutorial
from the Puzzles map or How to Play.

**Stream 2 (Keep them coming).** The queue is Ineffective Troll, Loyal Fan, Ineffective Troll, Ineffective Troll
(`PartyEngine.TutorialDeplatformStream`). Only Add Viewer works; End the Stream gets the "follow the tutorial" notice.

1. *Keep them coming*: add viewers and watch the Risk. The panel stays while the first three come in.
2. *One more and you're out*: at 2 Risk the Risk icons are spotlit and Add Viewer is ringed. The text says that in a
   real stream this is when you'd end it, but this time add one more to see what happens.
3. The third Ineffective Troll gets you Deplatformed. After the DEPLATFORMED splash, *Deplatformed!* explains that nothing
   in the chat scores (no Cash, no Influence) and that your viewers stay in your Audience. The ban picker waits under it
   and can't be used until you press Next.
4. *Temporary Ban*: the viewers who carry Risk (the Ineffective Trolls) are ringed in the picker, and only they can be
   banned. This keeps the Chat Admin, the Loyal Fans and the Fish free for stream 3's fixed queue.

**Shop 2 (Nothing to spend).** The shop is spotlit, with every card greyed out, and your Cash and Influence in the menu
bar are ringed. The text says the Deplatformed stream paid nothing, so you only have 1 Cash and 0 Influence, which isn't
enough for any viewer or upgrade. Then *Go live again* (your banned viewer sits the next stream out).

**The free-play Deplatform pop-up is gone.** After Keep Playing, the first Deplatform no longer shows a pop-up. The other
one-time pop-ups are unchanged: Core Fanbase, first Trophy viewer, You can win right now!, Remove a Viewer and Server
Down. The CSV rows `tutorial.info_deplatformed.*` were deleted.

**Two changes so "you can't afford anything" is always true.** Without them it usually wasn't:

- **No luck in the tutorial's first three streams** (`GameRules.TutorialSteadyStreams` = 3,
  `PartyEngine.SteadyTutorialStream`). The Core Fanbase's chance to score twice is off until shop 3 explains
  communities. Before, a lucky double score in stream 1 often left 3 to 6 Cash after the Chat Admin. From stream 4 on,
  the communities roll as usual.
- **Stream 1 pays exactly 5 Cash** (`PartyEngine.TutorialOpening`). Its queue is now Loyal Fan, Fish, Ineffective
  Troll, Fish, Loyal Fan, Loyal Fan: the second Ineffective Troll (2 Cash) became a Loyal Fan (1 Cash). That's 5 Cash,
  2 Influence and 1 Risk. The Chat Admin (4) leaves **1 Cash** and the Sub Cap raise (2) leaves 0 Influence. In shop 2
  the Loyal Fan (2) and the Fish (3) stay on sale but can't be bought, the Sub Cap raise costs 3 Influence and Remove a
  Viewer 5.

As a safety net, if something is affordable after all, shop 2 says "keep it for later" instead of "can't afford". Buying
is still locked there.

Stream 3 still pays at least 6 Cash, so shop 3 (7 Cash or more) can always afford the Marketing Manager (5).

| What | Where |
|---|---|
| Fixed queues | `PartyEngine.TutorialOpening`, `TutorialDeplatformStream`, `TutorialAdminStream`, `TutorialHypeStream` (applied in `BeginParty` by stream number) |
| No luck in streams 1-3 | `GameRules.TutorialSteadyStreams`, `PartyEngine.SteadyTutorialStream` (checked in `RollCommunityBonuses`) |
| Steps | `GameController.Tutorial.cs`: `RiskyStream`, `RiskWarning`, `DeplatformLesson`, `TempBan`, `NothingToBuy`, `GoLiveBroke`; ban lock `TutorialBlocksBan` |
| Rings in the ban picker | `RaidBlameView.FindCards` |
| Text | CSV `tutorial.risky_stream.*`, `one_more_risk.*`, `deplatform_lesson.*`, `temp_ban.*`, `nothing_to_buy.*` (`.body_some` = the safety net), `go_live_broke.*` |

No Rebuild, protocol or save change: the tutorial is single player and isn't saved.
