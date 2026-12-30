# Campaign, stream buttons and Versus the AI (30 December)

Menu: **Deck Party > Open Campaign, Stream Buttons and Versus Guide**.

Four changes. **In Unity:** run **Deck Party > Setup > Build Everything** once. It imports the new text and adds the new
UI Skin entry (opening the UI Skin inspector adds the entry too). No Rebuild is needed. The network version didn't
change.

## 1. Two inactive button pictures (shop and stream)

The UI Skin's **Shop** section now has two entries, one under the other:

- **Inactive button: shop**: the background of any shop toolbar button you can't use right now (the streamer active,
  Sub Cap +1, Remove a Viewer, Go Live and the two Endless buttons). This was "Inactive button".
- **Inactive button: Add Viewer (stream)**: new. The background of Add Viewer in the Stream Chat window while it can't
  be pressed: the chat is full, the queue is empty, you're watching someone else, or it isn't your turn.

The new entry starts as a **copy of your shop art** (`AddViewer_Button_Inactive`), so nothing looks different until
you drop your stream picture into it. Clearing it makes Add Viewer fade instead (its Unavailable opacity), like an
empty shop entry. End the Stream never uses either entry.

**To check:**
1. Put different art in the two entries.
2. In the shop, with too little Influence for Remove a Viewer, it shows the shop art.
3. In a stream, fill the chat: Add Viewer shows the stream art.

## 2. "Puzzles" is now "Campaign"

Everywhere the player sees it, in all 8 languages:

- the single-player mode button;
- the map's title;
- the Achievements screen section and the achievement descriptions ("Clear every Campaign level", "Earn 15 stars in
  the Campaign"...);
- the "how to unlock" lines for sets and streamers ("Beat Going Live in the Campaign to unlock it.");
- the tutorial's Skip message ("...from the Campaign map").

| Language | Word |
|---|---|
| 简体中文 | 战役 |
| Русский | Кампания |
| Español | Campaña |
| Português | Campanha |
| 한국어 | 캠페인 |
| हिन्दी | अभियान |
| தமிழ் | கேம்பெயின் |

The Tamil word is the English word in Tamil letters, which is common for game modes. Ask a native speaker if a Tamil word
would read better.

**Not renamed:** the editor names stay as they are, so the earlier guides still match: the Puzzle Library asset,
UI Skin > Puzzles map, the Puzzle Progression Tester, and the code. Saves, stars and unlocks carry on unchanged.

## 3. Add Viewer and End the Stream in single player

The buttons' size and spacing next to multiplayer's Players panel stay exactly as they were. Without that panel (the
Campaign and Endless), the Stream Chat window is about 1,500 px wide instead of about 1,150. The buttons' **width** and
**how far they sit from the middle** now grow by the same factor (about 1.3), so they take the same share of the window
as in multiplayer:

| | Button width | Gap between them |
|---|---|---|
| Multiplayer (also couch and Versus the AI) | 480 | 40 |
| Single player (Campaign, Endless) | about 627 | about 52 |

Their **height** (88) and the band they sit in don't change, so nothing above them moves. It works at runtime: no
Rebuild needed.

**Your button art:** `AddViewer_Idle` and `Stop_Idle` are 1348 × 314 pictures without 9-slice borders. They're already
drawn a bit wider than their shape at 480 × 88, and the wider single-player buttons stretch them further sideways. If the
round ends look stretched, either:

- set 9-slice borders on those sprites in the Sprite Editor (the ends then keep their shape at any width, but they'll
  also look slightly different in multiplayer); or
- ask me to grow the buttons' height too in single player (keeps the picture's shape, but the buttons get about
  27 px taller).

**To check:** start a Campaign level, then a Versus the AI game. Each pair of buttons should take the same share of its
chat window.

## 4. Versus the AI: 20 streams and 3 Trophies

Versus the AI now lasts **20 streams** and needs **3 Trophies** in one scored stream, like the Campaign and competitive
multiplayer (it was 25 and 4). The AI's season copies yours.

The texts follow:

- the Versus mode button ("First to 3 Trophies in one stream wins");
- the stream count on the character set screen (20);
- How to Play's goal rule (the "Versus the AI: 4 by the 25th" note is gone).

The Campaign mode button also said 4 Trophies; it now says 3.

Versus the AI isn't saved, so no old games need updating.

## Calls made

- **Stream inactive art with nothing in it:** Add Viewer fades. It doesn't fall back to the shop art, so the two
  stay separate.
- **The new entry sits in the Shop section,** right under the shop's entry, as asked, even though it's a stream
  button. Its description says so.
- **Single-player buttons grow sideways only:** width and spacing, not height (see section 3 about the art).
- **"Campaign" is player-facing only;** the editor and the code keep "Puzzles". Ask if the UI Skin and tester names
  should change too.
