# Deck Party / Audience Capture

A Unity 6000.0.73f1 game (Party House rules re-themed to streaming), single player and multiplayer (NGO 2.13.3 + Relay).
The player-facing title is **Audience Capture**. The user works on it from two PCs, so the project's Claude context
lives in this repo.

## Shared context (both PCs)

The project memory is kept in `.claude/memory/` and imported here, so every session on either PC starts with it:

@.claude/memory/user-tests-in-unity.md
@.claude/memory/github-repo.md
@.claude/memory/deck-party-project.md

- **Keep `.claude/memory/` current.** Whenever you save or update a memory for this project, also write the same file
  (and its line in `.claude/memory/MEMORY.md`) here in the repo, so the other PC gets it with the next pull.
- **Session transcripts** travel through `.claude/sessions/` (gzipped). Run `.claude/sync-claude.ps1 -Save` before
  committing when the user is switching PCs. After pulling on the other PC, run `-Load` once; then `claude --resume`
  (or the VS Code session list) shows the earlier sessions.
- Shared permissions are in `.claude/settings.json`; `.claude/settings.local.json` is per-PC and not committed.

## Working on the project

- Build the scenes and prefabs with **Deck Party > Setup > Rebuild Scenes and UI Prefabs** (the user runs it in Unity).
- Compile check, no tests: `bash .claude/tools/compile/build.sh`. It needs Unity 6000.0.73f1 at the default Hub path
  (or set `UnityData`) and the project opened in Unity once, so `Library/ScriptAssemblies` exists.
- All player-facing text goes through `Assets/DeckParty/Resources/Localization/AudienceCapture_Strings.csv`
  (5 languages). Never name the real streaming sites the platforms parody.
- Guides for the user live in the repo root (`INSTRUCTIONS.md`, `UIGuide.md`, `ShopCardPrefab_Guidelines.md`, `GameModesGuide.md`, `BugFixReport.md`, `ControllerAndMultiplayerGuide.md`, `V1`-`V4Instructions.md`,
  `NewUIGuidelines.md`, `Streamworks_Guidelines.md` (Steam), `EpicOnlineServices_Guidelines.md` (Epic and cross-platform join codes), `AchievementsAndUnlocks_Guide.md`
  (achievements, unlock conditions, the tester window), `change_guidelines.md` (26 November: shop Ready lock and
  its pressed look, Community Beats title, the hidden auction special event, Power User, Hype Men fix, shared shop),
  `CardsAndUI_Updates.md` (27 November: owned cards with the 3D tilt, the card grey-out, no bonus tag, no Lobby News,
  Random Mix Trophies, icon proportions), `changes_summary.md` (28 November: stream countdown on the facecam, shop
  timer above Go Live, 4-character join codes, +X on Dancing Jen / Crypto Bro, removals, multiplayer independence,
  Server Down in the stream summary, watching a finished player shows their gate), `QuickFixGuide.md` (29 November: shop filter
  tray, the 16:9 design frame and the window-resize crash guard, How to Play Communities tab, Settings layout), `UIColour.md` (29 November: audit of
  everything that doesn't follow the dark stream / shop Site Colours, grouped by UI Skin / card prefab / builder / code; the hidden auction pop-up now in UI Skin > Hidden auction pop-up), `CustomSets_Guide.md` (29 November: the character set screen's
  viewer cards, the Custom Set pop-up and its UI Skin section, the lobby's custom set, Audience community names and title icon), `MatchFixes_Guide.md` (30 November: Free For All by default, Custom Set pop-up captions
  and tick, team columns in the Temporary Ban picker, every copy in viewer pickers, the waiting screen before match results,
  per-player random seeds), `PuzzlesAndUI_Guide.md` (5 December: the Puzzles level-select map with unlocks and stars, the
  Puzzle Library asset, the interactive tutorial and its UI Skin section, the Puzzle Progression Tester, Free Play, no Go
  Live on the streamer select, Deplatformed / Server Down alerts in the Players panel, the rolling next-stream pop-up)),
  `TutorialSavesAndStreamers_Guide.md` (5 December, second batch: The Student and the reworked tutorial steps, Play the
  Tutorial in How to Play, one save per Puzzles level / Free Play set / Endless run with Continue and Restart, no main menu
  Continue or streaks, Ban Speedrunner and Burner Account, Palmane without a price cap, invite resend, xQueue and Ludwig van
  Streamhoven, Puzzles level icons in the UI Skin), `CopyPastaAndHypeMen_Guide.md` (6 December: the Copy Pasta community
  and its two cards, Hype Men guests score on arrival, the tutorial's Hype Men step and set swap, the tutorial returning to
  How to Play, the Puzzles map marker per level, the How to Play viewer filter), `TutorialHypeMenAsmonPyrite_Guide.md`
  (7 December: Hype Men points give extra arrival scorings instead of spare seats, the tutorial spread over three streams
  with forced moves, communities and the Hype Men in the second shop, the Sub Cap in the third stream, one-time pop-ups
  for Core Fanbase / first Trophy / Remove a Viewer / Deplatform / Server Down, struck-out prices under Student
  Discount, the new streamer AsmonPyrite and Unclean The Room), `ModsBansAndPlayersPanel_Guide.md` (7 December, third
  batch: Mods' kicks and the Voyeurs' peek Deny send viewers back to a random spot in the queue, the Deplatform
  Temporary Ban offers the whole Audience (back to the chat on 8 December),
  Data Broker in Voyeurs only with 0 Influence, the stream pop-up before tutorial panels, the "You can win right now!"
  pop-up, a 3-Trophy tutorial, even streamer-select rows, player cards in the Players panel, the alert icon flying
  into the card; section 10, fourth batch: the tutorial's forced Deplatform stream 2 with the Temporary Ban, the
  nothing-to-buy shop 2 (stream 1 pays exactly 5 Cash, 1 left after the Chat Admin), no luck in tutorial streams 1-3,
  no free-play Deplatform pop-up), `PacingDonationsAndSetLocks_Guide.md` (8 December: tutorial moves wait for their
  panel, Skip only on the first panel, the one-time Shield pop-up, the Temporary Ban back to this stream's chat, paced
  brought-in guests and a beat before DEPLATFORMED (FX Library > Pacing), mid-stream scorings fly to the menu bar, the
  Hype Men donation pop-up in the warning panel (UI Skin > Donation pop-up), character sets locked outside Puzzles
  until reached on the map), `PricingCommunitiesAndActives_Guide.md` (8 December, second batch: no donation pop-up
  over the Risk warning, shorter Deplatform beat and no Deplatform / Server Down pictures, community moves (DB revision
  13), Troll Army / Lurkers / Millennials pay Cash and Influence, Boomers on/off with the seat kept, Gen-Z grows at
  scoring, Terminally Online can't be removed, the tutorial's free Marketing Manager, the active badge on Players panel
  cards, rival Raid / Wealth Tax / Unclean banners at your next stream, the How to Play price sorter),
  `PricingModel.md` (how every card's price is computed, GuestPricing.cs, the full price table) and
  `PuzzleRework_Guide.md` (9 December: Loyal Fan / Fish swap, Whale +4 Cash, Billionaire Benefactor Core Fanbase,
  Burner Account +10 Influence, permanent Trophy copies, no Deplatformed / Server Down pop-ups, the tutorial over four
  guided streams, the nine Puzzles levels with themed star goals (SeasonFeats, PuzzleGoal), puzzle tips with Never Show
  This Again, the tester's feats toggle) and `PuzzleMapAndStaff_Guide.md` (9 December, second batch: the Producer a Hype
  Man, Revolving Door without Mods, the Staff level Corporate Synergy, the simpler map card with combo pills and key
  viewers, no intro pop-up, the wider map; section 9: 3 / 6 / 9 key viewers cycling three at a time, the quicker walk; section 10: the Random Mix win streak on
  the map card, the Has Active shop / How to Play filter) and `MenuBarAndPressedButtons_Guide.md` (9 December, fifth batch: no
  platform logo in the menu bar, no bases under Add Viewer / End the Stream, pressed backgrounds for those buttons and
  the shop toolbar, the "Streamers" panel title (centred with its icon, no mode tag) and line, the Sub Cap on Players panel cards, no puzzle map
  controls hint; section 6: icon offsets up/down at rest and pressed for those buttons; section 7 (10 December): your button art in its own colours, Unavailable opacity, the Power User at 8, and Own dividers in Site Colours) and `PuzzleAreasAndAchievements_Guide.md` (18 December: the Puzzles map in four areas (The Basement, The Studio Apartment, The Big Leagues, The Afterparty) with their own backgrounds in UI Skin > Puzzles map > Areas, a fixed streamer per level until it's beaten, beaten levels unlocking their streamer in single player and their set in the other modes, the Custom Game level, 57 achievements in 8 sections with the Achievements screen, the unlock pop-up and UI Skin > Achievements; updated 19 December: map icons on the road lead to the next and previous area instead of the tabs, and the Free Play button is gone) and `AnimatedEmojisAndAchievementIcons_Guide.md` (19 December: animated viewer emojis from the 90 Animated emojis 2D pack in Game Database > Stream Art > Viewer Emojis with Fill From the Emoji Pack, and how to give each achievement its own icon in UI Skin > Achievements) and `NewStreamersAndPopUps_Guide.md` (20 December: viewer hover pop-ups open with the action icon line, the shop one ends with "X Remaining" and no "When scored", the chat one shows a score icon row; Alcohol Arms / The Black Knight / The Lipstick Emperor replace Shinobi / Soft Hard Body Man / the Rude Radiologist in their slots, Jinny Tea takes No Streamer's tile, Random bottom right, Die Hard Fan's effect is Safe-House; the select screen's left / right lineup with rivals, teammate and The Algorithm's picture in Game Database > Streamers; section 6: the Black Knight and Alcohol Arms names, Puzzles map backgrounds that keep their shape with UI Skin > Puzzles map > Background Fit / Background Zoom) and `ActionNamesAndLanguages_Guide.md` (21 December: one name per identical viewer action or effect (Kick, Peek, Shoutout, Safe-House, Viral Moment, Unwanted Guests, You Shall Not Watch!), no description on plain starter cards and shorter ones elsewhere, no Risk / Shield / Brings tags in the pop-up, the unused stamp rows deleted; Korean, Hindi and Tamil with their Noto fonts, no Pseudo English, what TextMeshPro can and can't draw in Hindi and Tamil; updated 22 December: a viewer with an action shows only its action line, viewers explain only their basic power (community scaling stays in the community pop-ups), the CSV import deletes keys no longer in the CSV) and `ViewerPopUps_Guide.md` (22 December, second batch: action and effect names as bold titles over their explanation in UI Skin > Viewer pop-ups colours, char.<Viewer>.effect rows, numbers in brackets that show their live value in chat (PR Manager, Junior PR, Generous Donator, Early Retirement, Copy Paste), "permanently" instead of "for good" everywhere, the Distraught Cat's gain now permanent, up to 9 in all, price 15, protocol deckparty-46) and `ShopSalesAndButtons_Guide.md` (29 December: Random Mix sales (half the games put 1-3 cards 30% off for the whole game,
  ShopDiscounts.cs, the Discount Badge / Discount Text card parts, Deck Party > Testing > Random Mix Sales, state v23,
  protocol deckparty-47) and one size for every shop toolbar button (UI Skin > Shop > Toolbar buttons > Button size)) and
  `GroupCardsNamesAndHypeMen_Guide.md` (30 December: Dancing Jen scores Influence and the Crypto Bro Cash with the same
  tables (prices 12 and 5), the "+0" under a viewer in chat shows its own resource, No Bad Press and Login Streak as shared
  effect names, every Hype Man's description says its guests score immediately with a bracket (card.hype_scores, the
  {hype} placeholder), PartyEngine.BringIn, "immediately" instead of "right away", protocol deckparty-48) and
  `ReadyStockPuzzlesAndButtons_Guide.md` (30 December, second batch: Ban Speedrunner's pop-up says 2x the Influence spent
  as Cash, the shop's Ready toggles online (CancelNextNightRpc) and never shows in single player / Versus / Take Turns, the
  Go Live Ready look's own background / hover / pressed art, shop stacks = single-player stack + 2 per other player,
  Puzzles levels 20 streams and 3 Trophies (win-by stars x0.8, Puzzle Library revision 6), solid grey-out, UI Skin entries
  "Deplatform Risk pip: empty" and "Inactive button" (shop toolbar + Add Viewer), area icons go to the next level,
  protocol deckparty-49) and `CampaignAndStreamButtons_Guide.md` (30 December: the stream's own "Inactive button: Add
  Viewer (stream)" UI Skin entry (SkinSlot.InactiveStreamButton 83, seeded from the shop's), "Puzzles" shown as
  "Campaign" in all 8 languages (code and editor names unchanged), Add Viewer / End the Stream widen with the chat window
  in single player (MainButtonsFit, ContentFrame.SideSpace), Versus the AI 20 streams and 3 Trophies) and
  `DiscountsPowerUserAndEndless_Guide.md` (30 December, fourth batch: discounts never name their rate (no "30% off" line or
  struck price in the shop pop-up, badge text "Sale"), the Power User skips a shop after a purchase (PlayerState.ShopWaits,
  GameRules.PowerUserShopCooldown, state v24), custom set cards cycle not picked / picked / discounted with no outline or
  tick (CustomSetChoice, MatchSettings.CustomDiscounts, protocol deckparty-50), Endless asks Continue or New Run in a
  pop-up instead of the New Run button) and `SovietSoftballAndEthicalPlayboy_Guide.md` (30 December, fifth batch: Soviet
  Softball replaces Ludwig van Streamhoven in slot 16 (StreamerType.SovietSoftball; Easy Interview, instant, 10 +5
  Influence, once per shop: a random risky Audience card gets GuestInstance.RiskFree, state v25, protocol deckparty-51;
  GameDatabase.StreamerDefaultsRevision 2, stage_streamhoven -> stage_sovietsoftball), Ethical F**kboi renamed Ethical
  Playboy (name only, enum EthicalFboi kept)).
