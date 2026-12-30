# Ready toggle, shop stacks, 20-stream puzzles and button art (30 December)

Menu: **Deck Party > Open Ready, Shop Stacks, Puzzles and Buttons Guide**.

What changed:

1. **Ban Speedrunner's pop-up** now says what it does: remove it from your Audience with Remove a Viewer and you get
   2x the Influence you spent as Cash.
2. **Ready in the shop toggles.** Online, press Ready again to take it back and keep shopping. Single player, Versus the
   AI and Take Turns never show the Ready look.
3. **Shop stacks** are the single-player stack + 2 for every other player (the AI counts). Dancing Jen and the Crypto
   Bro start at 5, the number that maxes out their table.
4. **Every Puzzles level is 20 streams, won with 3 Trophies**, like competitive multiplayer.
5. **Greyed-out shop cards stay solid.** Icons on top of the card no longer show the card through them.
6. **Deplatform Risk pips** can use your own "empty" picture (new UI Skin entry).
7. **Inactive buttons** can use your own picture instead of fading (new UI Skin entry). This covers the shop toolbar
   and Add Viewer.
8. **Puzzles map:** an area icon takes you to the level next to it. Going on, that's the first level of the new area.

**In Unity:** run **Deck Party > Setup > Build Everything** once. It does three things:
- imports the strings;
- updates the Puzzle Library (revision 6). Until then the map uses the built-in levels;
- adds the two new UI Skin entries. Opening the UI Skin inspector also adds them.

No Rebuild is needed. The network protocol is now **deckparty-49**, so every player needs the new build.

---

## 1. Ban Speedrunner

The effect, **Viral Ban Clip**, works as before. Only its explanation changed, in all 8 languages:

> Remove it from your Audience with Remove a Viewer and you get 2x the {Influence} you spent as {Cash}.

Example: Remove a Viewer costs 10 Influence, so you get 20 Cash.

**Test:** no preset set sells it, so play the Custom Game with the Ban Speedrunner picked (or Open Lobby). Hover it in the
shop. Then buy one, use Remove a Viewer on it, and check you get 2x the price as Cash.

## 2. Ready in the shop

**Online Free For All, 2v2 and co-op:**
- Press Go Live (or Space) and you're **Ready**: the button shows its Ready look, and the rest of the shop locks.
- Press it again to **cancel Ready**: the shop opens again and you can keep buying.
- The next stream starts the moment everyone is ready at once.
- The tooltip while you're ready says "Ready! Press again to cancel and keep shopping."
- Each change shows on the other players' Streamers panel straight away.

**Single player, Versus the AI and Take Turns (online or couch):** Go Live just goes live, or ends your turn. It never
shows the Ready look, not even while you hold it down, and it doesn't toggle. Nobody else is waiting on you there.

### Setting up the Ready look (UI Skin > Shop > Go Live)

The Ready look now has its own section, **Ready look**, so it can show a cancel button with its own hover and pressed
pictures:

| Field | What it is | Suggested art |
|---|---|---|
| Ready background art | The button while you're ready | `Button_Cancel` (moved here for you, see below) |
| Ready hover art | Ready, with the pointer over it | `Button_Cancel_Hover` |
| Ready pressed art | Ready, held down | `Button_Cancel_selected` |
| Ready icon art / colour, Ready inside colour, Ready opacity | As before | |

**Your skin was updated once:** Go Live's old *Pressed background art* (`Button_Cancel`) was the Ready picture, so it
moved into *Ready background art*. *Pressed background art* is now empty. It is only the "held down" picture again, so
you can give it `Button_Ready+selected`.

**Test:** start an online Free For All with two players (MPPM is fine), and play a stream on each.
1. In the shop, press Ready. The Ready art shows and the shop locks.
2. Hover the button: the Ready hover art. Hold it down: the Ready pressed art.
3. Press it again. The normal Go Live art is back, and you can buy again.
4. Mark both players ready: the next stream starts.
5. In single player and Versus the AI, hold Go Live down: no Ready art, and the stream starts.

## 3. Shop stacks

Every card's stack is **its single-player stack + 2 for each other player**. The AI counts as a player, and so do
teammates.

| Card | 1 player | 2 (Versus the AI, couch, online) | 3 | 4 (2v2) |
|---|---|---|---|---|
| Most cards | 4 | 6 | 8 | 10 |
| Dancing Jen, Crypto Bro | **5** (maxes their table) | 7 | 9 | 11 |
| Loyal Fan, Fish | 4 more than you start with | 6 | 8 | 10 |
| Power User | 4 | 6 (was 8) | 8 (was 12) | 10 (was 16) |
| Trophy viewers | unlimited | unlimited | unlimited | unlimited |

Before this change, stacks were 2 per player with at least 4, so a 2-player match had 4 of most cards. It now has 6.

**Test:** in Versus the AI, hover a shop card. The last line says "6 Remaining" (7 on Dancing Jen and the Crypto Bro).
In single player it says 4 (5 on them).

## 4. Puzzles: 20 streams, 3 Trophies

- Every Puzzles level lasts **20 streams** and is won with **3 Trophy viewers in one stream**.
- This includes the tutorial, Random Mix and the Custom Game.
- The map card's "Win with 3 Trophies" line, the character set screen's stream count, the title tagline and How to
  Play's goal rule all follow.

**Saved games:** a level saved before the change carries on with the new rules: 3 Trophies, and 20 streams. If it's
already past stream 20, it ends at the stream it's on.

**"Win by stream" stars came forward.** Wins come sooner with 3 Trophies, so every "win by stream" star moved to
about 4/5 of its old stream:

| Level | Was | Now |
|---|---|---|
| Going Live | by stream 20 | by stream **16** |
| Hype Train | 18 | **14** |
| Exchange Programme | 18 | **14** |
| Copy That | 14 | **11** |
| Random Mix | 16 | **13** |

Build Everything changes these in your Puzzle Library. It only touches a star that still has its old built-in number,
or one set past stream 20. The other stars (Never Deplatformed, copies in a stream, and so on) are unchanged.

**Not changed:**
- **Versus the AI** is still 25 streams and 4 Trophies. Say if it should be 20 and 3 too. (Changed on 30 December:
  20 and 3. See CampaignAndStreamButtons_Guide.md.)
- **Endless** is unchanged.

**Test:** play any level and open the pause menu or the stream count: 20 streams. Get 3 Trophy viewers into one stream
and end it: you win.

## 5. Greyed-out shop cards

A card you can't afford is still greyed out. Each part of the card used to be multiplied by a tint whose alpha was 0.9,
so every picture turned a little see-through. An icon sitting on top of the card (the Trophy badge, the community
icons) then showed the card underneath.

Now every part stays **fully solid**. The tint's alpha makes the colours darker instead of see-through:
- 0.9 is 10% darker;
- on the dark pages it looks the same as before, minus the see-through icons.

The same goes for the Custom Set pop-up's unpicked cards.

Change the colour in **UI Skin > Shop > When it can't be bought > Grey-out tint**.

**Test:** in the shop, with too little Cash for a Trophy viewer, look at its Trophy and community icons. The card's art no
longer shows through them.

## 6. Deplatform Risk pips: your own empty pip

New UI Skin entry **"Deplatform Risk pip: empty"** (Stream section): the picture for a Risk point that isn't lit yet.
- **Set:** unlit pips show your art in its own colours. Tick Override Colour to tint it.
- **Empty:** the old look (the Risk icon, greyed out).

Lit pips keep the Risk icon (**Risk** entry, `Icon_Trouble`) in their warning colours.

**Test:** give the entry art, start a stream, and look at the Risk meter in the Stream Chat title. Unlit pips show your
picture. Add a risky viewer: the first pip turns into the lit Risk icon.

## 7. Inactive buttons

New UI Skin entry **"Inactive button"** (Shop section): one generic background for a button that can't be used right
now.

**Where it shows:**
- **Shop toolbar:** the streamer active, Sub Cap +1, Remove a Viewer, Go Live, and Endless's Add a Stream / Add a
  Viewer to the Shop. It replaces the background while the button can't be used (not enough Influence, not your turn...).
- **Add Viewer** in the stream: while it can't be pressed. That's a full chat, an empty queue, or watching someone
  else's stream.

**How it looks:**
- The picture is fully solid, in its own colours. Tick Override Colour to tint it.
- The button's icon stays on top, unchanged.
- Leave the entry empty for the old fade. Each shop button's *Unavailable opacity* still sets that fade.
- Use a 9-slice sprite, or art drawn at the button's size: the shop buttons are 209 x 96 with your art, and Add Viewer
  is 480 x 88.

The Ready look is never replaced. End the Stream doesn't use the Inactive button picture; say if it should.

**Test:** give the entry art. In the shop, with too little Influence for Sub Cap +1, that button shows the picture with its
icon. In a stream, fill the chat to the Sub Cap: Add Viewer shows it.

## 8. Puzzles map: area icons

The round icons on the road lead to the next and previous areas. Clicking one now takes you to **the level next to it,
on the other side**:
- **Going on:** the first level of the new area. It used to be the area's furthest open level, or the one you picked
  there last time.
- **Going back:** the last open level of the previous area, the one just before the icon.

New unlocks still walk to the level that just opened, as before.

**Test:** with two areas open and a few levels done in the second, go back to the first area, then click the icon leading
on. The streamer walks to the second area's first level.

---

## Calls made (say if you want them the other way)

- Ready shows only **online** in Free For All, 2v2 and co-op. Couch play has no Ready (it's Take Turns).
- **Versus the AI** stays at 25 streams and 4 Trophies (20 and 3 since 30 December).
- "Win by stream" stars came forward by about 4/5.
- The **Speedrunner** achievement (win a single-player season by stream 10) is easier with 3 Trophies.
- The **Power User** now follows the general rule (4 + 2 per other player) instead of 4 per player.
- **Loyal Fan and Fish** stacks: 4 in single player, as before, + 2 per other player.
- Going back through an area icon lands on the **last open level** of the previous area.
- The Inactive button picture also covers Add Viewer while you **watch** someone or wait for your turn, not only when
  the chat is full. End the Stream doesn't use it.
