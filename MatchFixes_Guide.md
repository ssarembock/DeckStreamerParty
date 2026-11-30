# Match fixes and Custom Set tweaks (30 November)

Six changes. No Rebuild needed: everything is code, strings and runtime-built UI. Run **Deck Party > Setup > Build
Everything** (or Rebuild) once so the string tables pick up the new text. The network version is unchanged (the changes
are on the host or local), but everyone should use the same build anyway.

## 1. Free For All is the default for competitive multiplayer

- A new Online Competitive lobby starts on **Free For All** (it was Take Turns). The Mode selector lists Free For All
  first, then Take Turns and 2v2, and the multiplayer mode screen's description reads in that order.
- Code: `OnlineCategory.DefaultMode`, `MatchSettings.Default`, `MatchModes.Competitive` (the selector's order).
- Test: Multiplayer > Online Competitive > Host: the Mode selector shows Free For All.

## 2. Custom Set pop-up

- Under the title: **Add or Remove Viewers**.
- Buttons: **Clear All**, **Select All**, **Cancel**, now in their own case (they were in capitals). The auction pop-up's
  buttons keep their capitals.
- The confirm button is the **tick icon** with no words (hover it for "Use This Set", or "Close" on the host's set). It's
  the UI Skin's **Tick icon (Approve, Confirm, Ready)** (your Icon_Check). To use different art, set **UI Skin > Custom set
  pop-up > Tick picture**; **Tick size** sets its height.
- The bottom line is the **viewers icon + number** and the **Trophy icon + number** (hover for the words). A missing
  Trophy viewer still shows the warning in words.

## 3. Deplatformed in a team: the two Audiences apart

- 2v2 and co-op: the Temporary Ban picker now shows each player's viewers in their own column with their name and count
  on top and a line between, like the Audience view. Solo play is unchanged.
- The two-column code is now shared (`TeamColumns`), used by the Audience view and the ban picker.
- Test: a 2v2 or co-op match, get Deplatformed (fill the chat with Risk).

## 4. Pickers show every card

- Remove a Viewer (shop) and every other viewer picker (Shoutout, Absolutely Not, New Attraction, Add a Viewer to the
  Shop...) show **one card per copy**, duplicates included, sorted Trophy viewers first, then by name. There's no more
  "x2" card.
- Test: buy a second Loyal Fan, then Remove a Viewer: both Loyal Fans show.

## 5. End of a multiplayer match: waiting, then the results

- When your season ends before the match does (you reached the Trophy goal, or ran out of streams) you now see
  **WAITING FOR THE OTHER PLAYERS**, with each player as **Finished** (with a tick) or **Still playing · stream N**.
  Nothing on it gives away who won. **Keep Watching** closes it; it opens again with the results.
- The winner and the ranking show only when the host ends the match, once every player has finished their final stream.
  Several players can reach the goal in the same round, and then the earliest stream wins, then the best stream, then
  the most Cash. That's why the first one to reach it isn't announced as the winner any more.
- The mid-match notice in 2v2 said "{team} win" as soon as a team reached the goal. It now says the same as Free For All:
  "{team} pulled off a stream with 3 Trophies! Finishing stream N...". The winner notice comes at the end.
- Co-op is unchanged (no winner; its result shows straight away).

## 6. Every player gets their own random draws

- In a match every player (or team) used the match's single seed, so the same moves drew the same viewers in the same
  order. Now each player's season gets its own seed made from the match seed (`DeterministicRandom.Derive`,
  `DeckPartyNetSession.PlayerSeed`). The one shared shop still comes from the match seed, so a Random Mix shop is the
  same for everyone.
- `PartyEngine.CreateGame(..., shopSeed)` takes the shop's seed separately. Couch and Versus the AI already gave the
  second season its own seed.
- Test: start a Free For All match with two players, both press Add Viewer the same way and compare
  who joins: the viewers and their order differ.
