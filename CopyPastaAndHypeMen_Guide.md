# Copy Pasta, Hype Men and Tutorial Changes (6 December 2026)

What changed in this batch, where to tweak it, and how to try each part in Unity. Open this file from **Deck Party >
Open Copy Pasta, Hype Men and Tutorial Guide**.

## 0. Before you play

1. **Deck Party > Setup > Build Everything.** It imports the strings (about 40 new or rewritten rows in 5 languages),
   adds the two new viewers to the Game Database, makes the Copy Pasta community's icon entry, and adds the UI Skin
   entry **Copy Pasta copy badge**.
2. **Rebuild Scenes and UI Prefabs** is optional. How to Play's viewer filter is also made at runtime in older scenes.
   A Rebuild bakes it into the MainMenu scene.
3. Versions: save format **20** (older saves still load) and network protocol **deckparty-36**, so everyone in a lobby
   needs this build.

## 1. Tutorial

### The tutorial set

| Out | In | Why |
|---|---|---|
| Producer | **Online Journalist** | A second Hype Man, and one that brings **two**: the tutorial's warning example. |
| Chat Admin | **Binge Bunny** | As you asked. |

The set is now: Online Journalist, Normie, Binge Bunny, Marketing Manager, Die Hard Fan, Mildly Risky Collaborator, and
Precocious Youth (Trophy). The code is `ScenarioCatalog`, set 8. The first stream's fixed queue is unchanged.

### New and changed steps (17 steps now)

| Step | What changed |
|---|---|
| **Mind the Sub Cap** (5) | Hype Men bring friends, even into a full chat. You can't add viewers to a full chat yourself, but a Hype Man can push it past the Sub Cap and crash the server. |
| **Communities** (7) | Ends by telling you to watch for the Hype Men in the shop. (They aren't in your Audience yet, so the Community Beats panel can't show them during the first stream.) |
| **End the stream**, full chat (10) | You can't add anyone; only a viewer who brings friends could still push the chat over. |
| **Server Down** (if it happens) | It was the Hype Men's friends. End sooner, or get 2 different Hype Men in chat: their spare seats catch the extra viewers. |
| **Meet the Hype Men** (12, NEW) | Comes straight after The Shop. The spotlight covers the shop and every Hype Man for sale gets a pulsing ring with the Hype Men icon on its corner. The panel covers three things. They bring friends who score at once. Their points are spare seats, your insurance against Server Down. Some bring more than one (it names the Online Journalist). Skipped if no Hype Man is on sale. |
| **Your streamer's active** (13) | Now says every streamer has their own unique active. |

The text is in the CSV under `tutorial.*`. The new keys are `tutorial.hype_men.title/body/hint` and
`tutorial.back_to_howto`. The code is in `GameController.Tutorial.cs`: the `HypeMen` step, `HypeMenOnSale`, and
`TutorialOverlay.Step.Marks` for the rings.

**Look:** UI Skin > Tutorial > **Marked cards**:
- Mark Cards (on/off);
- Mark Colour (unticked = the community's colour);
- width, padding and pulse;
- the corner icon on/off and its size.

### Playing the tutorial from How to Play

How to Play > **Play the Tutorial** now comes back to **How to Play** when you quit, skip or finish it. The last
panel's button and the game-over button say **Back to How to Play**. Started from the Puzzles map, it still goes back to
the map.

Code: `SinglePlayerLaunch.FromHowToPlay`, `SceneFlow.GoToHowToPlay` and `GameController.GoHome`.

### The streamer on the Puzzles map

The marker above the selected level now shows:
- **The Student** on the tutorial level;
- on any other level, the streamer who **last played that level**;
- your **last-picked streamer** on a level nobody has played yet.

It changes with a little pop as you move between levels. The map remembers who played each level from now on, so
levels played before this build show your last-picked streamer until you play them again.

UI Skin > Puzzles map > **Marker Follows Level** switches this off (always your last-picked streamer). Code:
`PuzzleProgress.NoteStreamer` / `TryLastStreamer` and `PuzzleMapScreen.PaintMarkerPortrait`.

## 2. Hype Men: brought-in viewers score straight away

**Every** viewer a Hype Man brings in now scores **once on arrival** (banked at once, kept even if the stream then
fails) and **again** when the stream is scored. Until now only the Generous Donator did this. I checked every bringer:

| Hype Man | Brings | Scores on arrival now |
|---|---|---|
| Marketing Manager | 1 when joining | yes (new) |
| Online Journalist | 2 when joining | yes, each (new) |
| Tabloid Reporter | 2 when joining | yes, each (new) |
| Bigger Star | 1 when joining | yes (new) |
| Evangelist | its 2-for-1! action | yes (new) |
| Generous Donator | 1 when joining | yes (as before) |

The Producer's Shoutout isn't a Hype Man (Staff), so its viewer doesn't score early. If you put a card in the Hype Men
in the Game Database, its guests score early too. A guest that isn't still in chat once its own arrival is over (it
crashed the server, for example) doesn't score.

The scoring chips fly from the Hype Man, with the Generous Donator's shine. Code: `PartyEngine.ScoreBroughtIn`, called
from `Arrive` and the Fetch action. The card texts and the Hype Men community text say it too.

## 3. How to Play: viewer filter

How to Play > Viewers has the **shop's filter** above the list. It is the same control: All, every community, Risk,
Shield, Trophies, each with how many viewers in the game match. Picking one hides the rest of the list.

**Look:** UI Skin > **How to Play viewer filter**:
- Show;
- **Colours From**, the Site Colours panel (default **Shop**, so it matches the shop exactly);
- height, button width, filter size, and the gap above the list.

The funnel icon is the same UI Skin entry as the shop's (Shop Filter).

## 4. New community: Copy Pasta

| Card | Cost | Scores | Risk |
|---|---|---|---|
| **Clip Reuploader** (`ClipReuploader`, 99) | 10 | +2 Cash | 1 |
| **Parody Account** (`ParodyAccount`, 98) | 12 | +1 Cash, +2 Influence | 1 |

They're in **Brand Deal Wishlist** and **Algorithm Magic** (the two sets with two Trophy viewers worth copying, and
Hype Men to bring them in), plus Random Mix and Open Lobby.

**The rule:**
- Both have the community action **Copy Paste**. Pick another viewer in chat and the card **becomes** that viewer for
  this stream: its numbers, its Risk, its communities, and its action, which is ready to use at once. It turns back
  when it leaves chat or the stream ends.
- With **2 different Copy Pasta viewers in chat** the community has its 1 point (its cap), and Copy Paste is **for
  good**: the card stays that viewer from then on. A dialog asks first.
- A transformed card is **no longer Copy Pasta**, so the point drops at once and the second Copy Pasta viewer can only
  copy for this stream. This is your "only one of them gets the permanent copy".

**Calls I made:**
- **A copied Trophy viewer always lasts one stream**, even with the point. A copy can be your 4th Trophy for that
  stream and win the season, but two cheap cards can't become a permanent Trophy. To change it, set
  `Communities.CopyPastaKeepsTrophies = true` in `Core/Community.cs`.
- Copy Paste can't target another Copy Pasta viewer, a viewer it already is, a two-seat viewer or a temporary token.
- Using Copy Paste doesn't count toward use-based growth (Junior PR Manager).
- With Collab Symphony armed, one Copy Pasta viewer counts as 2 members, so its copy is permanent.
- Versus the AI's opponent copies the most valuable viewer (a Trophy first).

**How it looks:**
- A card in a copied form shows the new viewer's face, plus a small **copy badge** on its top-left corner. The badge
  is UI Skin > **Copy Pasta copy badge**, also listed in Game Database > UI Icons; empty = the Copy Pasta community
  icon.
- Its hover pop-up names what it really is ("Copy Pasta: it's really Parody Account").
- A floating "COPIED: Fish" or "COPIED FOR GOOD: Whale" appears, and the Stream Log has a line.
- The Community Beats chip says **1 stream** or **For good**.
- Copy Pasta has no icon art yet (the placeholder is two overlapping pages): give it one in Game Database >
  Communities.

**Under the hood:**
- A permanent copy is stored in `GuestInstance.Mimic`; the bought `Type` stays, so shop stock and "gone for good" are
  right.
- A copy for this stream uses the same `Disguise` as the Rickroll.
- Engine: `PartyEngine.CopyPaste`, `CanCopy`, `CopiesForGood`. Event `CopyPasted` (103).

## 5. Where everything is configured

| What | Where |
|---|---|
| Hype Men step's card rings | UI Skin > Tutorial > Marked cards |
| Puzzles map marker per level | UI Skin > Puzzles map > Marker Follows Level |
| How to Play viewer filter | UI Skin > How to Play viewer filter |
| Copy badge picture / colour | UI Skin > Copy Pasta copy badge (also Game Database > UI Icons) |
| Copy Pasta icon | Game Database > Communities (after Build Everything) |
| New viewers' art, quotes, communities | Game Database > Viewers (Parody Account, Clip Reuploader) |
| Card prices and numbers | `Core/GuestCatalog.cs` (never stored in the Game Database) |
| Copy Pasta rules | `Core/Community.cs` (`CopyPastaMaxPoints`, `CopyPastaKeepsTrophies`) |
| Tutorial set | `Core/ScenarioCatalog.cs` (set 8) |
| Text (5 languages) | `Resources/Localization/AudienceCapture_Strings.csv` |

## 6. Trying it out

1. **Tutorial:** How to Play > Play the Tutorial.
   - Read Mind the Sub Cap.
   - Finish the first stream and enter the shop: The Shop, then **Meet the Hype Men** with the Marketing Manager and
     Online Journalist ringed.
   - Next shows your streamer's active.
   - Skip the tutorial: you land back on How to Play.
2. **Puzzles map:**
   - Select the tutorial: The Student appears.
   - Play level 2 with some streamer and come back: that streamer shows on level 2.
   - Select level 3 (not played): your last-picked streamer.
3. **Hype Men:** in Brand Deal Wishlist or Open Lobby, buy an Online Journalist. When it joins, its two guests each
   show a scoring chip and your Cash / Influence in the menu bar go up at once.
4. **How to Play filter:** How to Play > Viewers > the funnel > Hype Men: only the Hype Men stay.
5. **Copy Pasta:** Open Lobby.
   - Buy a Parody Account and a Clip Reuploader.
   - In a stream with both in chat, click the Parody Account and copy a Fish: the dialog asks, and the card is a Fish
     for good (copy badge).
   - The Clip Reuploader can now only copy for this stream (its targeting line says so).
   - Copy a Trophy viewer: it lasts this stream only.
