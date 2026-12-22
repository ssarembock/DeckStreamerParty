# New Streamers, Select Screen and Hover Pop-ups (20 December)

Menu: **Deck Party > Open New Streamers, Select Screen and Pop-ups Guide**.

**Run once:** **Deck Party > Setup > Build Everything**. It imports the new text, updates the three replaced streamers' Game Database rows, renames their stream setups and moves the Full Roster achievement to 17. You don't need a Rebuild: the new select screen parts are built when the screen opens.

---

## 1. Hover pop-ups

Every viewer pop-up (shop, chat, Audience, character sets, How to Play) now starts the same way:

| Before | Now |
|---|---|
| Description with "Action: ..." inside it, then a separate "Action: Remove From Chat" tag lower down | **[action icon] Remove From Chat: what it does** as the first line. The lower tag is gone. |
| A viewer without an action | Just its description (unchanged) |

- Text said before the action (for example a Trophy viewer's note) stays as its own line above the action line.
- A community action (a Boomer's Early Retirement, a Copy Pasta card's Copy Paste) comes after the card's own description, with the same icon line.
- The line under it still lists Trophy / Risk / Shield / brings and the communities.

**Shop pop-up:**
- No "When scored" caption. The Cash / Influence / Risk icons and values are a plain row.
- No "You own N" line. The last line is just **"X Remaining"** (or "Unlimited").
- The price is in the title (only where the card is for sale).

**Chat pop-up (a viewer in your stream):**
- No price in the title, and no "Now: ..." sentence. You get the same icon row with what the viewer scores right now, then this stream's modifiers (doubled, muted, immune...), only when there are any.
- Copy Pasta copies, permanent bonuses, Hate-Watcher, strikes and "temporary" lines are unchanged.

---

## 2. The new streamers

The three replaced streamers keep their slots in the code, so their Game Database rows, Puzzles levels and saves carry over.

| Slot | Was | Now | Active | Price | Cooldown |
|---|---|---|---|---|---|
| 3 | Shinobi | **Alcohol Arms** (motivational podcaster) | **Uncancellable** (next stream): ignores **2** Risk | 3, 4, 5... Influence | 2 |
| 7 | Soft Hard Body Man | **The Black Knight** (chess streamer) | **Castling** (next stream): if deplatformed, you still bank half the stream's Cash | 1, 2, 3... | none |
| 11 | Rude Radiologist | **The Lipstick Emperor** (live-shopping host) | **OMG, Buy It!** (instant): the next viewer you buy in this shop costs **4 Cash** less | 1, 2, 3... | none |
| 18 | (new, No Streamer's tile) | **Jinny Tea** (IRL travel streamer) | **IRL World Tour** (next stream): **3** random viewers from your shop join your queue for that stream only | 2, 3, 4... | 1 |

- **Die Hard Fan:** its effect was also called Uncancellable. It's now **Safe-House** and works the same.
- **No Streamer is gone.** Random is the bottom-right tile (17 streamers + Random = two rows of 9). A player who never picks plays a random streamer.
- **OMG, Buy It!:** the shop shows the struck-out old price. The discount is lost if you go live without buying. It can't be used again while a discount waits. Once it's spent, it can be used again in the same shop at the higher price.
- **IRL World Tour:** three different viewers from your shop, never Trophy viewers. They're temporary copies: they score, act and carry their Risk like your own, then leave when the stream ends. A banner says how many joined. In a team they join your side of the chat.
- **Puzzles:** Alcohol Arms plays Going Live and the Lipstick Emperor plays Birds of a Feather until those levels are beaten (the discount helps buy the whole flock). The Black Knight and Jinny Tea are unlocked from the start.
- The AI uses all four like any other active.

### What Build Everything does to your Game Database

For Alcohol Arms, the Black Knight and the Lipstick Emperor, once:

| Kept | Reset to the new streamer's |
|---|---|
| Portrait, animated prefab, animator, unlock condition | Quotes (the new catchphrase), platform, colour (back to built-in) |

- **Their old portraits stay until you replace them**, so Shinobi's art shows on Alcohol Arms until then.
- **Stream setups:** `Data/Venues/Venue_stage_shinobi.asset` becomes `Venue_stage_alcoholarms.asset` (same for `softhardbodyman` → `blackknight` and `ruderadiologist` → `lipstickemperor`). It's the same asset, so the database link and any background you dropped in stay. The name, description and drawn colours change to the new streamer's.
- Jinny Tea gets a new row and a new stream setup, `Venue_stage_jinnytea` ("Somewhere New").

### Where to put the new art

**Deck Party > Select Game Database > Streamers**, then each streamer's row:
- **Portrait**: the select screen, shop, facecam and map picture.
- **More...**: the animated prefab and animator, the stream setup (background) and the colour.

Auto-assign by file name also works. Name the files `Streamer_AlcoholArms`, `Streamer_BlackKnight`, `Streamer_LipstickEmperor` and `Streamer_JinnyTea`; `Streamer_ChaiBiceps` and `Streamer_DarkKnight` (their names for a few hours), `Streamer_Alcohol`, `Streamer_Chai`, `Streamer_Lipstick` and `Streamer_Jinny` work too. Old file names (`Streamer_Shinobi`...) no longer match anything.

Names, titles, powers and descriptions are in the strings CSV (`streamer.AlcoholArms.name` and so on, 5 languages). Quotes are in each Game Database row.

---

## 3. The select screen

The streamer being picked fills its side with the full details. The other side shows who it's against.

| Mode | Left | Right |
|---|---|---|
| Puzzles, Endless, Free Play | Your pick | **The Algorithm** |
| Versus the AI: your pick | Your pick | The Algorithm ("You'll pick its streamer next") |
| Versus the AI: the AI's pick | **You** and your streamer | The AI's pick, in full (mirrored) |
| Couch: Player 1 | Player 1's pick | Player 2 |
| Couch: Player 2 | Player 1 and their streamer | Player 2's pick, in full |
| Online Take Turns / Free For All | Your pick | Every rival: one big card for one rival, a column for 2-5 |
| Online 2v2 | Your pick, plus **your teammate's card** in the bottom-left corner | The other team (column) |
| Online Co-Op Endless | Your pick, plus your teammate's card | The Algorithm |

- **The Algorithm's picture:** **Game Database > Streamers**, the first box ("The Algorithm") > **Picture**. Empty = a gold "A" circle.
- **Rival column:** rows share the height (5 rows still fit), each with the player's name in their colour and "Choosing..." or "Locked in."
- **Rivals' streamers stay hidden** ("?") until the match starts, so nobody can counter-pick.
- **Teammate card:** shows their streamer once they lock it in. Until then it shows "Choosing...".
- In the lobby and the online pick, the column updates as players join, leave and lock in.

---

## 4. Checklist

1. Run Build Everything. In the Game Database, the Streamers section starts with The Algorithm box and lists Alcohol Arms, The Black Knight, The Lipstick Emperor and Jinny Tea with their new quotes.
2. Hover a shop card with an action (Chat Admin): the first line is [icon] Remove From Chat: kick one viewer..., the last line is "N Remaining", and there's no "When scored" or "You own".
3. Hover a viewer in chat: the score row, then modifiers only when there are any.
4. Single player select: Random is bottom right, there's no No Streamer, and The Algorithm is on the right (try adding a picture).
5. Versus the AI: pick yours, then the AI's. Your streamer waits on the left and the AI's details are on the right.
6. Lipstick Emperor: use OMG, Buy It! in the shop. Prices drop by 4 with the old price struck out, the first purchase uses it, and the power works again at 2.
7. Jinny Tea: use IRL World Tour, go live. The banner says 3 joined, the queue has them, and they're gone after the stream.
8. Alcohol Arms: the next stream's Risk tooltip shows "Ignored this stream: -2".
9. Online (two editors or a build): rivals in the right column switch from Choosing... to Locked in. In 2v2, the teammate card is bottom left.

---

## 5. My calls (change any of them)

- **Names, titles, quotes and powers** are my drafts, written to be all-ages satire. The Chinese streamer is a parody of the famous live-shopping "Lipstick King": his catchphrase became the power, which replaces X-Ray Vision.
- **Alcohol Arms costs 3** (Smoke Bomb was 2) because it ignores twice the Risk.
- **The Black Knight kept Soft Landing's rule**: castling tucks the king away safe, which fits "keep half your Cash".
- **Jinny Tea's World Tour** (3 shop viewers for one stream) is new. `StreamerCatalog.WorldTourGuests` and `FlashSaleDiscount` are the numbers to tune.
- **Rivals' streamers are hidden** on the select screen. Tell me if you'd rather see them as they lock in, fighting-game style.
- The three replaced streamers' **old portraits are kept** until you replace them, rather than cleared.

**Versions:** network protocol `deckparty-45`, so online players must all update. Saves are unchanged.

---

## 6. Later the same day: two new names and the Puzzles map backgrounds

**Names.** The Dark Knight is now **The Black Knight** and Chai Biceps is now **Alcohol Arms**, in the game, the code (`StreamerType.BlackKnight` / `AlcoholArms`, same slots 7 and 3) and the text keys (`streamer.BlackKnight.*`, `streamer.AlcoholArms.*`).

| Streamer | English | 简体中文 | Русский | Español | Português |
|---|---|---|---|---|---|
| Slot 7 | The Black Knight | 黑骑士 | Чёрный Конь | El Caballo Negro | O Cavalo Negro |
| Slot 3 | Alcohol Arms | 酒精臂膀 | Руки-Рюмки | Brazos Borrachos | Braços Bêbados |

- The initials on their tiles (before the art is in) are **BK** and **AA**.
- **Build Everything** moves their stream setups to `Venue_stage_blackknight.asset` / `Venue_stage_alcoholarms.asset`, whichever earlier name they have, and keeps their Game Database links.
- **Art file names:** `Streamer_BlackKnight` and `Streamer_AlcoholArms` (`Streamer_Alcohol` works too). Files named after the in-between names still match.

**Puzzles map backgrounds were zoomed in.** Each area's picture was stretched over the oversized backdrop that covers ultrawide screens (about 5,960 × 2,880 layout pixels), so only its middle third showed, out of shape. Now the picture keeps its own shape and is sized to the screen you can see:

- **UI Skin > Puzzles map > Background Fit** (new, at the top of the section; applies to every area and the map's Background Art):
  - **Fill Screen** (default): the picture just covers the screen. A 16:9 picture shows whole on a 16:9 screen; on other shapes a little is cut from two edges.
  - **Whole Picture**: all of the picture always shows; the area's Top / Bottom colours fill any bars.
- **Background Zoom** (new, 1 = none): extra zoom with Fill Screen. The drift between areas (**Area Parallax**) only moves into picture that's off screen, so a picture that fits exactly stays put during a slide. A zoom of about 1.1 gives it room to drift again.
- Your four area pictures (1671 × 941, in Art/Backgrounds) are 16:9, so they now show whole on a 16:9 screen. They are scaled up a little on a 1080p screen; 1920 × 1080 or larger would be sharper (their Max Size 2048 is fine). Changes show straight away on an open map.
