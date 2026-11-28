# Changes Summary (28 November 2026)

**Do this first:**

1. **Deck Party > Setup > Rebuild Scenes and UI Prefabs.** It builds the shop timer in its new place and removes the old
   Server Down card. Without it the game still works: the old timer moves itself at start, and the old card is an empty
   object.
2. **For 4-character join codes:** switch **Lobby** on for the project in the Unity Cloud dashboard (Multiplayer > Lobby).
   Until then, the lobby shows the 6-character code as before.
3. **Still on for testing:** the hidden auction opens at 100% and with one player
   (`SpecialEvents.AuctionChancePercent` / `AuctionMinPlayers`, both marked TESTING). Say when to put them back to 10%
   and 2 players.

No rules or network protocol changed, so this build plays with players on the previous one. The exception is the short
codes: they only work on builds that have them, and the 6-character code still works everywhere.

---

## 1. Stream timer and shop timer

- **Stream timer:** shown only on the streamer's facecam, beside the LIVE badge, as a countdown (1:30, 0:09). It turns
  red and ticks in the last seconds.
  - No stream timer in the match: no number at all (the old count-up timer is gone).
  - The countdown over the Stream Chat is gone.
- **Shop timer:** a small pill just above the Go Live / Ready button. It follows the button if the UI Skin resizes it.
- **Take Turns:** the timers show on the active player's board, so you see them on your own turn, or while watching
  theirs.
- **Free For All:** one timer for everyone, so it shows on every board.

## 2. Join codes: 4 characters

**Yes, it's possible.** Unity Relay's own codes are always 6 characters, so the host also registers a 4-character code
in Unity Lobby that points to it. Players type the short code, and the game looks up the Relay code and joins with it.

- **Characters:** no vowels (so codes never spell words) and no look-alikes (0/O, 1/I/L). That gives about 530,000
  codes, and a code already in use is never handed out.
- **Steam and Epic lobbies:** they get a short code too. Invited friends see it, so they can pass it on.
- **The 6-character code still works.**
- **If Lobby isn't switched on or can't be reached:** the lobby shows the 6-character code, and the Console says why.
- **Lifetime:** the host keeps its code alive while hosting and deletes it when the session ends. After a crash, the
  code stops working within 30 seconds.

## 3. Dancing Jen and Crypto Bro

- **On the cards (shop tiles, owned cards, your custom card prefab's Cash / Influence texts):** just **+X**, no longer
  1/4/9/16/25.
- **In the hover pop-up:** a new section lists X for 1 to 5 in chat (*1: +1 · 2: +4 · 3: +9 · 4: +16 · 5: +25*). In chat,
  the current step is highlighted.
- **In chat:** a viewer's avatar still shows its real share of the total.
- **The descriptions** now say "score X together, and X grows with every Jen / Bro".
- **Crypto Enthusiast is now Crypto Bro** in all 5 languages: 币圈老哥, Криптобро, Criptobro (es), Criptobro (pt).
  - The code id stays `CryptoEnthusiast`, so its art and Game Database entry are unchanged.
  - Art files named either way still match.

## 4. Removed and retired viewers never return to the shop

**What I found:** the rules already handled this correctly.

- A removed or retired copy stays counted as taken from the shared stack, so it never goes back on sale.
- I checked Remove a Viewer, Early Retirement (every copy), This Is Fine Dog, saves, the online host, couch play and
  Versus the AI.
- The copies you still see in the shop are the stack's **other** copies, the ones nobody has bought yet. A stack starts
  with 4 (2 per player in bigger matches).

**What changed:**

- **One code path:** every permanent removal now goes through a single helper (`PartyEngine.LeaveForGood`), so a future
  removal can't forget the bookkeeping.
- **The shop hover pop-up says it:** *"2 of yours left the game for good (removed or retired), so they never come back
  to the shop."*

If you saw a stack's number actually go **up**, tell me the card and what happened; that would be a different bug.

## 5. Players are independent in multiplayer (audit)

**Already safe:**

- The host applies every move only to the player who sent it, and checks it against their own state.
- Your screen sends moves only from your own board, and in Take Turns only on your turn. Watching someone else is
  read-only: their ban picker, their Approve / Deny and their gate have no buttons for you.
- **Ending a stream:** your End Stream ends only your stream. In 2v2 and co-op it ends only your side; the team's
  stream is scored once both sides have ended.
- **Free For All:** the round moves on only when every stream is over and everyone is ready.
- **By design:** the stream timer running out ends every stream still running, since it's one timer for everyone.

**Fixed:**

1. **A rival's scoring sequence carried over to your board.** If you switched boards while it played, it kept counting
   their numbers into your menu bar. When it finished, it played their results (banners, sounds) as if they were yours,
   and your board didn't redraw until it ended.
   - Now a sequence belongs to the board it started on, and switching boards stops it.
2. **Your confirm dialogs could outlive their moment.** This covers End an empty stream, Early Retirement, Remove a
   Viewer, picking a rival, and an action's options.
   - They now close by themselves when you switch boards, your stream ends or starts, or your turn passes.
   - The Leave Game dialog and the couch hand-over are never touched.

## 6. Server Down information in the end-of-stream panel

The separate "last viewers in" card that popped up after the crash screen is gone. The same information now sits in the
panel that appears when the stream ends that way, under the summary lines:

- **Single player, couch and Take Turns:** the stream summary pop-up (titled Server Down) gets a wider column with the
  last four viewers in.
  - The one that crashed the server glows red.
  - Arrows join a Hype Man to the viewer it brought in.
  - Each viewer has a caption: from the queue, brought in by whom, how many it brought, or that it crashed the server.
- **Free For All:** the panel over the shop shows it.
  - While others are still streaming, the panel now shows your own stream's summary straight away.
  - Once every stream is over, it shows everyone's, each crashed column with its own smaller strip.

## 7. Watching a player whose stream is over (Free For All)

Clicking a player whose stream is over now shows **what they see**: their "Waiting for other streamers" or "Every
stream is over!" panel, with the same summaries. Before, it showed their shop.

- **Read-only:** it has no Ready button, plus a line saying whose screen you're watching.
- Once the shop opens for everyone, you go back to your own board as before.

## 8. Try it

- [ ] An online match with a 60 s stream timer: the facecam shows 1:00 counting down beside LIVE, red at the end.
  - [ ] With timers off: LIVE only, no number.
  - [ ] Nothing over the Stream Chat.
- [ ] With a shop timer: the pill sits just above Go Live / Ready.
- [ ] Host online: the lobby shows a 4-character code (after switching Lobby on). A second player joins with it; the
      6-character code still works.
- [ ] Shop: Dancing Jen and Crypto Bro show +X. The hover pop-up lists X 1-5; in chat, with 3 Jens, step 3 is
      highlighted.
- [ ] Retire a Boomer, then hover its shop tile: the pop-up says one left the game for good, and the copies left didn't
      go up.
- [ ] Server Down in single player: the summary shows the last four viewers in, the crasher glowing red, and no
      separate card.
- [ ] Free For All: crash your stream while another player streams. Your own summary and its strip are on the waiting
      panel right away.
- [ ] Free For All: click a player who has finished. You see their waiting panel, not their shop.
- [ ] Multiplayer: switch boards while a rival's stream scores. Your menu bar shows your own numbers at once.
- [ ] Open the End an empty stream dialog and let your stream timer run out: the dialog closes by itself.

## 9. Where things are

| | |
|---|---|
| Stream countdown on the facecam | `Runtime/UI/Game/StreamOverlayView.cs`; fed by `GameController.UpdateTurnTimer` (GameController.Presence.cs) |
| Shop timer above Go Live | `PlanningView.shopTimer` / `AdoptShopTimer`, `Runtime/UI/Common/PinAbove.cs`, `GameSceneBuilder.BuildShopTimer` |
| 4-character codes | `Runtime/Networking/NetworkService.ShortCodes.cs`; used by `HostRelayAsync`, `HostPlatformAsync`, `JoinWithCodeAsync` |
| +X and the step table | `GuestVisuals.ScoringIcons` / `CashValue` / `InfluenceValue` / `GroupSteps`; `PartyEngine.CopiesInChat`; CSV `card.x_value`, `card.group_steps`, `card.group_step` |
| Crypto Bro name | CSV `char.CryptoEnthusiast.name` / `.desc`; fallback in `GuestCatalog` |
| Removals | `PartyEngine.LeaveForGood`; shop pop-up line CSV `shop.tip_gone` |
| Scoring sequence per board | `GameController.StopScoring` (GameController.Juice.cs), called from `ShowBoard` |
| Stale confirm dialogs | `GameController.TrackActionDialog` / `CloseStaleActionDialog`; `ModalDialog.CurrentSerial` |
| Server Down strip | `Runtime/UI/Game/ServerDownStrip.cs`; tracked per player in `GameController.Recap` (StreamRecord.Follow); `RecapColumnView.ShowLastIn`, `RecapView.Show` |
| Watching a finished player | `PlanningView.Render` / `RenderGate`, `GameController.FillShopGate` / `OwnStreamEntry` (GameController.Rounds.cs); CSV `gate.watching` |
