# Tutorial, Hype Men and AsmonPyrite (7 December 2026)

What changed in this batch, where to tweak it, and how to try each part in Unity. Open this file from **Deck Party >
Open Tutorial, Hype Men and AsmonPyrite Guide**.

## 0. Before you play

1. **Deck Party > Setup > Build Everything.** It imports the strings (about 75 new or rewritten rows in 5 languages
   across both batches, 25 old ones removed), adds AsmonPyrite's row to Game Database > Streamers, and makes his stream
   setup (`stage_asmonpyrite`, "The Messy Room").
2. **Rebuild Scenes and UI Prefabs** is optional. The streamer select is now built as two rows of 10. Older scenes
   widen the grid at runtime, so AsmonPyrite shows up without a Rebuild.
3. Versions: save format **21** (older saves still load) and network protocol **deckparty-37**, so everyone in a lobby
   needs this build.

## 1. Hype Men: extra arrival scorings instead of spare seats

The spare seats are gone. Instead, **every viewer a Hype Man brings in scores right away once, plus once more per
Hype Men point**:

| Hype Men in chat (different cards) | Points | A brought-in viewer scores on arrival |
|---|---|---|
| 1 | 0 | once (as on 6 December) |
| 2 | 1 | twice |
| 3 | 2 | 3 times |
| 4 or more | 3 (cap) | 4 times |

- The arrival scores are banked at once, so they're kept even if the stream then fails. The guest still scores
  normally when the stream is scored.
- The count is read when the guest arrives. A Hype Man who joins and adds a point therefore scores its own guests at
  the new level.
- Who's a Hype Man is unchanged: Marketing Manager, Generous Donator, Online Journalist, Tabloid Reporter, Bigger Star
  and Evangelist (2-for-1!), plus any card you put in the Hype Men in the Game Database.
- The Community Beats chip shows **x2 / x3 / x4**. The community's hover text, the How to Play rules and the card texts
  say the same.
- **What the spare seats used to do and no longer do:**
  - A Hype Man's guest can push the chat past the Sub Cap and crash the server again.
  - The Evangelist's 2-for-1! needs a free seat.
  - No grey dotted seats or rings.

Code: `Communities.HypeArrivalScorings` / `HypeExtraScorings` and `HypeMenMaxPoints` (3) in `Core/Community.cs`;
`PartyEngine.ScoreBroughtIn` and `HypeArrivalScorings`. `GuestInstance.HypeSeat` stays in the save format but is
never set.

## 2. The tutorial, spread over three streams

(Second batch, same day: communities moved to the second shop, the Sub Cap to the third stream, Core Fanbase became a
pop-up, a step on what each viewer earns, three more one-time pop-ups, and struck-out prices under Student Discount.)

### The set

Chat Admin, Marketing Manager, Die Hard Fan, Online Journalist, and Precocious Youth (Trophy). **Normie, Binge Bunny
and Mildly Risky Collaborator are gone.** Code: `ScenarioCatalog`, set 8.

All three guided streams deal a fixed queue, so every step reads true:
- **Stream 1:** Loyal Fan, Fish, Ineffective Troll, Fish, Ineffective Troll, Loyal Fan (`PartyEngine.TutorialOpening`).
- **Stream 2:** Chat Admin, Ineffective Troll, Ineffective Troll, Loyal Fan, Fish, Loyal Fan, Fish, Loyal Fan
  (`PartyEngine.TutorialSecondStream`).
- **Stream 3:** Marketing Manager, then the Loyal Fan it brings in (`PartyEngine.TutorialThirdStream`). The rest of
  the queue is shuffled as usual.

### The steps

The panel counts steps per part ("Step 3 of 7").

| Part | Step | What you must do |
|---|---|---|
| **Stream 1** (7) | Welcome, Bring in a viewer, Your Stream Chat, Watch the Risk | Read, add the first viewer. |
| | **Fill the chat** | Add viewers until the chat is full. **End the Stream is locked until then.** |
| | **What they earn** (NEW) | The seats are spotlit and the Cash / Influence under every viewer gets a gold ring: that's what each one earns when the stream is scored. |
| | End the stream | End it. The panel now adds: you don't have to wait for a full chat; when it looks too risky, bank what you've got and end early. |
| **Shop 1** (5) | The Shop | Read. |
| | Your first purchase | Buy the **Chat Admin**. It's the only card you can buy; the spotlight is on its card. |
| | Raise your Sub Cap | Click **Sub Cap +1**. The text now says what the Sub Cap is (how many viewers fit in your chat). |
| | Trophy viewers win | Read. |
| | Go live again | Go Live is the only move. |
| **Stream 2** (6) | Back on air | Bring in the Chat Admin (first in the queue). |
| | Viewers with actions | The Chat Admin is spotlit: its action pulses and you click the viewer to use it. |
| | Who's next? | Add two viewers: both are **Ineffective Trolls** (2 Risk). |
| | Too risky! | The spotlight is on the Risk icons at the top of the Stream Chat; the Chat Admin and the trolls get gold rings in the chat, and the panel keeps clear of them. **Use the Chat Admin on a troll** (any other target or move is refused). |
| | Fill it up | Fill the chat (now 7 seats). End the Stream stays locked until it's full. |
| | End the stream | End it. You have enough Cash for a Marketing Manager. |
| **Shop 2** (6) | **Communities** (moved here) | A gentle start: every viewer belongs to communities (the icons on their card, ringed in gold on every shop card), and more *different* viewers from one community in chat means a bigger bonus. |
| | **Meet the Hype Men** (shorter) | Every Hype Man on sale is ringed. "A community that loves your stream so much they bring in extra viewers and score them immediately. The more different Hype Men in chat, the more those viewers score." |
| | Buy a Hype Man | Buy the **Marketing Manager**. |
| | Your streamer's active | The Student Discount button is spotlit. **Use it.** Its price now reads **0** (it said "Free"). |
| | Everything is free! | Every card shows **0**, with its normal price struck out beside it. Buy the **Online Journalist**. |
| | **Go live again** (NEW) | Go Live is the only move. |
| **Stream 3** (2, NEW) | **Hype Men, live** | Bring in the Marketing Manager (first in the queue). It brings the Loyal Fan in, who scores right away. |
| | **Mind the Sub Cap** (moved here) | Shows 1.6 s after the guest arrives, so you see its score first. The spotlight is now **just the seats** (filled and empty), not the whole chat panel. The text ties it to the Hype Men: you can't add viewers to a full chat yourself, but Hype Men still bring friends, and past the Sub Cap the server crashes. |
| **End** | You're a streamer now! | Shows in the middle of the third stream. **Keep Playing** (the rest of the stream and everything else is yours) or **Back to the Map** / **Back to How to Play**. |

The old stream-1 steps **Mind the Sub Cap**, **Keep it going**, **Communities** and **Your first community point** are
gone from there (the first two moved, the last became a pop-up).

**Blocked moves:** during a guided step anything else you try is refused with a short notice ("Follow the tutorial for
now: everything unlocks at the end."). The notice shows at most once every 1.5 s. Peeks, attraction choices and the
Temporary Ban picker always work. The block lives in `GameController.Submit` (`TutorialBlocks` / `NudgeTutorial`), so
the keyboard, the controller and the mouse all go through it.

**Safety nets:** if a forced move can't be done (you somehow can't afford the card, the Sub Cap raise or the active),
that step shows **Next** instead of waiting. If a guided stream still goes wrong, the old Deplatformed / Server Down /
Temporary Ban steps take over. Then the tutorial carries on in the shop. With no Hype Man in your Audience, the third
stream opens straight on the Sub Cap.

### After Keep Playing: one-time pop-ups

Small panels with a **Got It** button (no Skip, nothing dimmed, the game stays playable). Each shows **once per
tutorial run**, the first time its moment comes. When two come at once they queue, one after the other.

| Pop-up | When | Points at |
|---|---|---|
| **Your first community point!** (was a guided step) | A viewer joins and Core Fanbase has its first point (2 different members in chat). | The Core Fanbase chip in the Communities panel. |
| **Your first Trophy viewer!** (NEW) | A Trophy viewer joins the chat for the first time. It congratulates you and says how many in one stream win. | That viewer's seat. |
| **Remove a Viewer** (NEW) | You hover Remove a Viewer, focus it with the controller, or press it (button or pad shortcut) in the shop. It explains the removal is for good, the price now, +5 each time and the 5-viewer minimum. | The Remove a Viewer button. |
| **Deplatformed!** | The first time a stream hits the Risk limit (the Temporary Ban picker is up). | Bottom-left corner. |
| **Server Down!** | The first time the chat goes past the Sub Cap. | Bottom-left corner. |

The Core Fanbase and Trophy pop-ups wait 0.9 s so the arrival plays first. Events during the guided part don't count
(Core Fanbase has a point in streams 1 and 2, but its pop-up waits for after Keep Playing). A Deplatform or Server Down
during the guided part is explained by its guided step, so its pop-up doesn't come later.

### The struck-out prices

While Student Discount is waiting to be used, every shop card shows **0** with the price it would normally cost struck
out and faded beside it (`ShopItemView.BindShopParts`). The same code already showed a struck price for discounts and
surcharges, but in a small price box (your custom card's Price is narrow) the text could wrap and hide the second
number. The price now never breaks onto a second line (it shrinks instead), and the struck number is bigger (90 %) and
faded. The streamer active's own price shows **0** instead of "Free" (`StreamerVisuals.PriceText`; CSV
`streamer.free` removed).

Text: CSV `tutorial.*`. New keys this batch: `score_values`, `end_stream.early`, `third_stream`, `info_trophy`,
`info_remove_viewer`. Rewritten: `fill_chat.body`, `raise_sub_cap.body`, `communities.body`, `hype_men.body`,
`sub_cap.body`, `core_fanbase.*`, `done.body`. Removed: `add_more.*`. Code: `GameController.Tutorial.cs`,
`TutorialOverlay.Step.Targets` (a spotlight round several things at once), `GuestCardView.StatsRect`,
`PointerEnterSignal` + `PlanningView.RemoveHovered`.

## 3. New streamer: AsmonPyrite

| | |
|---|---|
| Name / title | **AsmonPyrite**, "Lord of the Messy Room" (`StreamerType.AsmonPyrite` = 17) |
| Active | **Unclean The Room** (next stream). Costs **5 Influence, +5 per use** (5, 10, 15...). No cooldown. |
| Unlock | None: unlocked from the start. Set one in Game Database > Streamers > Unlock Condition if you want. |
| Colour / initials | Olive "fool's gold" (`StreamerVisuals`), AP |
| Stream setup | `stage_asmonpyrite`, The Messy Room |
| Quote | "I'm not cleaning it. It's a lifestyle." (edit it in the Game Database) |

**What it does:**
- Every card a player has taken out with the shop's **Remove a Viewer** comes back to **that player's** Audience for
  their next stream. It joins the queue like any other viewer.
- This covers every player, **yours included**, and every removal made this match.
- When that stream ends, the cards leave again; they're still removed.
- The cards come back exactly as they left: permanent bonuses, a permanent Copy Pasta copy, action uses.
- **Other ways out don't come back:** a retired Boomer, This Is Fine Dog, Burn It.

**Notices:**
- The user sees "Unclean The Room! N removed viewers are back..."; each rival sees "<name> used Unclean The Room: N
  of your removed viewers are back...".
- Online, a headline goes to everyone.
- When the stream starts: "The room's a mess again: N removed viewers are back for this stream."
- The Stream Log gets lines too.

**Where it reaches:** every season in an online match (each team once), the other couch player, and the AI in Versus
the AI. In single player it affects only you.

**Calls I made:**
- "All players" includes the player who uses it. Removing your own weak cards and then using it on a rival who removed
  a lot is the trade-off, so you pay for your own removals too.
- Returned cards are **temporary** copies:
  - they can't be banned, burned or removed again;
  - a returned Boomer that retires doesn't cost you a seat (it was already gone);
  - they don't count as owned copies in the shop.
- Removals made **before this build** weren't recorded, so an old save starts with an empty list.
- Versus the AI deals its stream before you see it. If you use the active while the AI's stream has been dealt but
  nobody has joined yet, the AI's removed cards join that stream's queue right away, at random places.
- The Versus AI uses Unclean The Room only when it hasn't removed anything itself.

**Under the hood:**
- `PlayerState.ShopRemoved` (filled by Remove a Viewer) and `IncomingUnclean`.
- `PartyEngine.UncleanRoomPending`, `ReturnShopRemoved` (in BeginParty) and `ReceiveUncleanRoom`.
- `StreamerCatalog.ReachesEveryone`.
- Events `UncleanReceived` (104) and `RoomUncleaned` (105).
- Spread by `DeckPartyNetSession.ServerSpreadToEveryone`, `LocalGameSession` (Versus) and `LocalGameSession.Couch`.

**Art:** AsmonPyrite has placeholder art (colour + initials) until you give him a portrait, animations and a platform
in Game Database > Streamers. His platform defaults to Lookout (change it in the same row).

## 4. Where everything is configured

| What | Where |
|---|---|
| Hype Men extra scorings, cap | `Core/Community.cs` (`HypeMenScoringsPerPoint`, `HypeMenMaxPoints`) |
| Tutorial set | `Core/ScenarioCatalog.cs` (set 8) |
| Tutorial fixed queues | `Core/PartyEngine.cs` (`TutorialOpening`, `TutorialSecondStream`, `TutorialThirdStream`) |
| Tutorial steps and what each allows | `Runtime/UI/Game/GameController.Tutorial.cs` |
| Pauses before the Sub Cap step / arrival pop-ups | `GameController.Tutorial.cs` (`SubCapDelay` 1.6 s, `ArrivalPopUpDelay` 0.9 s) |
| Tutorial panel look, marked cards | UI Skin > Tutorial |
| AsmonPyrite's price | `Core/StreamerCatalog.cs` (`influence: 5, influenceStep: 5`) |
| AsmonPyrite's art, quotes, platform, unlock | Game Database > Streamers |
| AsmonPyrite's stream setup | `Runtime/Data/VenuePresets.cs` (`stage_asmonpyrite`) |
| Text (5 languages) | `Resources/Localization/AudienceCapture_Strings.csv` |

## 5. Trying it out

1. **Tutorial:** How to Play > Play the Tutorial.
   - In stream 1, try End the Stream before the chat is full: it's refused. Once full, **What they earn** rings the
     numbers under each viewer, and End the stream mentions ending early.
   - In shop 1, try buying the Die Hard Fan: refused. Buy the Chat Admin, raise the Sub Cap, then Go Live.
   - In stream 2, add the Chat Admin, then the two trolls.
     - Try using the Chat Admin on a non-troll: refused.
     - Remove a troll, then fill the chat.
   - In shop 2: Communities (icons ringed on the cards), Meet the Hype Men, buy the Marketing Manager, use Student
     Discount (its price reads 0; every card then shows 0 with the old price struck out), buy the Online Journalist,
     Go Live.
   - In stream 3, add the Marketing Manager: its Loyal Fan scores, then Mind the Sub Cap spotlights just the seats.
   - At the last panel, press **Keep Playing**. Then:
     - keep adding viewers until a Fish or Die Hard Fan joins: the Core Fanbase pop-up;
     - in the shop, hover Remove a Viewer: its pop-up (hovering it again later shows nothing);
     - buy the Precocious Youth and bring it in: the Trophy pop-up;
     - push a stream into Deplatform or Server Down: those pop-ups.
2. **Hype Men:** Brand Deal Wishlist or Open Lobby. Get 2 different Hype Men in chat, then let a third bring someone in.
   - The guest's scoring chips fly 3 times (2 points).
   - The Community Beats chip says x3.
3. **AsmonPyrite:** Open Lobby with AsmonPyrite.
   - Remove a Viewer twice in the shop, then use Unclean The Room: the notice says 2 are back.
   - Go Live: the two removed cards are in the queue.
   - After the stream, open your Audience: they're gone again.
4. **AsmonPyrite in Versus the AI / couch:** remove a card on both sides and use the active. Both players get their
   removed cards back for their next stream.
