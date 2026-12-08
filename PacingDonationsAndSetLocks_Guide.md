# Pacing, Donations and Set Locks (8 December 2026)

What changed in this batch, where to tweak it, and how to try each part in Unity. Open this file from **Deck Party >
Open Pacing, Donations and Set Locks Guide**.

## 0. Before you play

1. **Deck Party > Setup > Build Everything.** It imports the strings: 3 rows rewritten and 10 new, in all 5 languages.
2. **Rebuild Scenes and UI Prefabs** isn't needed. The donation pop-up, the padlocks on locked sets and the Shield
   pop-up are all built at runtime.
3. Versions: network protocol **deckparty-39**, because the Temporary Ban list changed. Everyone in a lobby needs this
   build. The save format is unchanged (21).

## 1. Tutorial

### Moves wait for their panel

Before, you could make a step's move before its panel appeared, for example while the panel was still on its way after
a pause. Now:

- The move a step asks for is blocked until its panel is on screen.
- The panel has to be up for a moment first: 0.35 s, shorter with Fast Animations.
- The panel can be late or hidden: after a pause, behind the stream pop-up or a splash, or while a move plays out
  (section 3). In all these cases the move waits.
- No "follow the tutorial" notice shows while you wait for a panel. It only shows once the panel is up and you try
  something else.
- Decisions the game is waiting on still go through at any time: a peek's Approve / Deny, and an attraction choice.
  The guided Temporary Ban also waits for its panel (with the rings) before you can ban.

### Skip only on the first panel

**Skip the Tutorial** is now only on the first panel (Welcome). No other panel has it. Skip Tutorial on the Puzzles
map's level card is unchanged.

### New one-time pop-up: the Shield

After the guided part (once you press Keep Playing), the first time you do any of these with the **Die Hard Fan**:
- hover it in the shop or in the chat (the pad's selector counts as hovering);
- buy it.

The pop-up explains the Shield: while the Die Hard Fan is in the chat, it cancels 1 Risk. Every viewer with a Shield
takes 1 off your Risk, so you can add a few more viewers before you're Deplatformed. It spotlights the card's Shield
badge in the shop, or the card in the chat. It shows once per tutorial run, like the other one-time pop-ups.

**Try it:** play the tutorial to the end, press Keep Playing, then hover the Die Hard Fan in the shop.

### Two small fixes

- **"You can win right now!"** used to block End the Stream until you pressed Got It. It doesn't any more.
- **The Sub Cap step** in the last guided stream now comes 2.8 s after the Hype Man's guest arrives (it was 1.6 s).
  The guest now arrives a beat later (section 3), and this keeps the order right.

## 2. The Temporary Ban is back to the chat

The Deplatform ban offers **only the viewers in this stream's chat** again, as before 7 December:

- Temporary copies (returned cards, Bots) still can't be banned.
- With nobody else in chat, there's no ban.
- The AI bans a viewer from chat: one carrying Risk if it has one, else the cheapest that isn't a Trophy viewer.
- An online turn that runs out of time bans one viewer from chat at random.

Three texts now say "this stream's chat" instead of "your Audience":
- the ban picker's line (`ban.choose`);
- the tutorial's fallback ban panel (`tutorial.ban.body`);
- the guided Temporary Ban panel (`tutorial.temp_ban.body`).

## 3. Slower moments in a stream

The engine resolves a whole move at once. Before, the board jumped straight to the end. Now a move that holds something
worth watching plays back step by step.

| Setting (FX Library > Pacing) | Default | What it does |
|---|---|---|
| Brought In Pause | 0.5 s | The wait before each guest a viewer brings in (Hype Men, Producer, Generous Donator, Fetch). Guests arrive one after another instead of all at once. |
| Arrival Score Pause | 0.35 s | The wait between a guest popping into the chat and their take flying to the menu bar. |
| Deplatform Pause | 1 s | After a move pushes the Risk to the limit, the chat stays on screen with the full meter and the sweating streamer for this long before DEPLATFORMED. |

- Two viewers coming in from the door in one move are 0.15 s apart.
- Fast Animations shortens every pause.
- Setting a pause to 0 turns that part off.
- The Deplatform pause only plays when something happened in the move first, such as a viewer coming in or a mood
  flipping. A Deplatform at the very start of a stream (a rival's Raid) is unchanged.

While a move plays out:
- Your moves wait, as during the end-of-stream scoring.
- A click, Space, Enter, Esc, or the pad's Confirm / Back skips to the end. The click or key press that made the move
  doesn't count as a skip.
- Players watching your board see the same pacing.
- Online, if a newer move arrives for the same board (a teammate's, or a watched player's), the rest of the last move
  plays at once and the new one starts from its end.

**Try it:** in Going Live or Algorithm Magic, get a Hype Man (Marketing Manager, Generous Donator...) into the chat. Its
guests come in one at a time. Then fill a stream with risky viewers until it's deplatformed: the full meter stays up
for a second first.

## 4. Hype Men: the donation pop-up

When a viewer scores in the middle of a stream (a Hype Man's guest on arrival, a Crypto Bro...), it now gets the
end-of-stream treatment:
- The card plays its Score animation and shines.
- Each resource flies to its own icon in the menu bar: Cash to Cash, Influence to Influence.
- The menu bar counts up as the chips land.
- A Hype Man's guest scores once more per Hype Men point. Each extra scoring is marked x2, x3... and follows 0.3 s later.

When the scorer is a **guest scoring for the viewer who brought them in**, the panel at the bottom of the Stream Chat
becomes a **donation pop-up**. This is the same panel that warns "one more Risk and you're deplatformed".

- **Top:** the guests' faces (one per kind of viewer, up to 5, then "+2"). Next to them, "Loyal Fan donated +2 Cash!",
  or with several guests "3 viewers donated +6 Cash +2 Influence!". The amounts add up the extra Hype Men scorings.
- **Left:** your streamer, celebrating (their Celebrate animation if they have one).
- **Bottom,** where "... is sweating" goes: **"Thanks for the Donation!"**
- It updates as each guest arrives in the same move. It stays 2.2 s after the last one, then fades away.
- **If the Deplatform warning was showing,** the donation replaces it, then fades back to the warning.
- **Nothing shakes while the donation shows.** The panel doesn't jolt, the screen doesn't shake and the portrait doesn't
  tremble or sweat. The warning's shakes start again 0.6 s after it comes back.
- Switching to another player's board ends the pop-up.

A Crypto Bro's own scoring flies its chips and counts up the menu bar, but opens no pop-up. Nobody brought it in.

**UI Skin > Donation pop-up (Hype Men):** show or hide it, the panel's fill and border, header and quote colours, face
size, most faces, face ring colour, seconds to stay, fade time, and whether the streamer celebrates. Unticked colours
use the Hype Men community's colour.

**Try it:** set FX Library > Pacing > Brought In Pause to 1 to watch it slowly. Then get a Hype Man in while the stream
is at 2 Risk, to see the warning step aside and come back.

## 5. Character sets in Free Play, Endless, Versus the AI and Couch

These four modes only play the sets you've reached on the **Puzzles map**. The character set screen still lists every
set. A set you haven't reached shows like this:

- it's faded, with a padlock on the right, and "Locked" before its tagline;
- hovering it shows its name and how to open it, such as "Win Going Live in Puzzles to unlock it.";
- clicking it shows its details on the right, including its viewers, with the same "Locked:" line. Start is greyed out,
  and there's no Continue or Restart. If a key or the pad reaches Start anyway, a notice says why it can't start.
- Clicking the Custom Set while it's locked doesn't open its pop-up.
- The screen opens on a set you can play.

| Set | Opens when |
|---|---|
| A preset set (a Puzzles level) | its level is unlocked on the map: the level before it is won. For the first set, the tutorial is finished or skipped. |
| Random Mix | its level is reached on the map (the level before it is won) |
| Custom Set and Open Lobby | Random Mix's level is won |

- Free Play wins count, as they do on the map.
- **Free Play used to hide** the sets you hadn't reached. It now shows them locked, like the other modes.
- **Online multiplayer has no locks:** every set, Random Mix and the Custom Set stay open in lobbies. Couch Competitive
  is locked like the single-player modes.
- **To open everything while testing:** tick "Unlock every level (testing)" in the Puzzle Progression Tester, or turn
  off Lock Progression in the Puzzle Library.

**Try it:** Deck Party > Puzzle Progression Tester > "Reset all puzzle progress on this PC". Then open Single Player >
Endless. Every set is locked until the tutorial is done or skipped; after that, only the first preset set is open.

## 6. Calls I made (tell me if you want them the other way)

1. **Open Lobby is locked with the Custom Set** (both open after a Random Mix win). The brief didn't mention it, and it
   isn't a Puzzles level.
2. **A locked set can still be clicked,** to see its viewers and how to open it. Only Start is blocked.
3. **Every brought-in guest is paced,** not only the Hype Men's: the Producer's and a Fetch's too.
4. **Every mid-stream scoring gets the end-of-stream chips and count-up,** including the Crypto Bro's. Only guests
   scoring for the viewer who brought them open the donation pop-up.
5. **Server Down has no pause** before its splash; only the Deplatform does. I can add the same beat if you want.
6. **A click skips a paced move to its end,** like the scoring sequence.
7. **In 2v2, the thanks come from the streamer on the guest's side** of the chat.

## 7. Where it lives (for later changes)

| What | Where |
|---|---|
| Moves wait for their panel | `GameController.Tutorial.cs`: `TutorialPanelSeen`, `TutorialReadSeconds`, `TutorialBlocks`, `TutorialStepIsFree` |
| Skip only on Welcome | `GameController.ShowTutorialStep` (`step.HideSkip`) |
| Shield pop-up | `TutorialStep.InfoShield`, `TutorialShieldTouched`, `ShieldTarget`; CSV `tutorial.info_shield.*` |
| Ban list | `PartyEngine.CheckRaid` (`RaidSuspects` = chat only); AI `SimpleAI.BestBan` |
| Pacing | `GameController.Staging.cs` (`TryStageSnapshot`, `StagedSnapshot`, `FinishStaging`); settings in `FxLibrary` (Pacing) |
| Mid-stream chips | `GameController.PlayStagedScore`, `FlyResources`, `HudView.BeginTally` / `Tally` |
| Donation pop-up | `StreamerAnxietyView.ShowDonation` / `EndDonation`; look `DonationLook` (UI Skin > Donation pop-up); CSV `donation.*` |
| Set locks | `SetUnlocks` (Runtime/Progression), `SinglePlayerScreen` (`Gated`, `Locked`, `RefuseLocked`), `ScenarioItemView.SetLocked`; CSV `sets.*` |
