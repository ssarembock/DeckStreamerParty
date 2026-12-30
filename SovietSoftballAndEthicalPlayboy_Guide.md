# Soviet Softball and Ethical Playboy (30 December, fifth batch)

Menu: **Deck Party > Open Soviet Softball and Ethical Playboy Guide**.

**In Unity:** run **Deck Party > Setup > Build Everything** once. It imports the new text, renames the stream setup and
resets the slot's quotes, platform and colour (more below). No Rebuild is needed.

The network version is now **deckparty-51** and the save format **v25**. Old saves still load. Everyone in an online
match needs this build.

## 1. Soviet Softball replaces Ludwig van Streamhoven

Same slot, new streamer, the way Alcohol Arms replaced Shinobi on 20 December. Everything tied to the slot carries over:
its place on the select screen, the Ghost Town Campaign level it streams, its unlock (the "Hat Trick" achievement online,
beating Ghost Town in single player), saves, and any art you gave Ludwig.

| | |
|---|---|
| Name | **Soviet Softball** |
| Title | No Hard Questions |
| Active | **Easy Interview**, used in the shop (instant) |
| Price | **10** Influence, then 5 more each use: 10, 15, 20, 25... |
| Limit | Once per shop |
| Quote | "Great answer. Next question: why are you so great?" |
| Stream setup | Interview Couch (two armchairs, a ring light, softball-yellow and red) |
| Colour | Softball optic yellow (placeholder initials "SB") |

**Easy Interview:** one random viewer in your Audience that carries Risk loses it **permanently**. For the rest of the game
that card never adds Risk, in any stream.

- **Who it can pick:** any card of yours printed with Risk: the starting Ineffective Trolls, risky variants, Troll Army
  cards, Terminally Online (which nothing can remove, kick or ban). A Hate-Watcher counts too, since it carries Risk every
  other stream. A temporary copy doesn't. In a team, it picks from your own cards.
- **When it can't be used:** when no card in your Audience carries Risk. The button greys out and its pop-up says why.
- **What you see:** a notice naming the viewer ("Easy Interview! Ineffective Troll loses its Risk permanently."), a line
  in the Stream Log, and the Audience button gives a little bump. After that, the card has no Risk badge in the Audience
  view or the pickers, its icon row shows Risk 0, and its hover pop-up says "Easy Interview: its Risk is gone permanently."
  In chat it never adds to the Risk meter.
- **Removed and brought back:** remove a cleaned card with Remove a Viewer, and if AsmonPyrite's Unclean The Room brings
  it back, it's still clean.
- **AI:** Versus the AI uses it like any other active when it's playing Soviet Softball.

**What happens to Ludwig's things:**
- **Game Database > Streamers:** the row keeps its portrait and animations until you assign new ones. Its quotes, platform
  and colour go back to Soviet Softball's built-in ones once (Build Everything does it). Your other streamers' rows aren't
  touched.
- **Stream setup:** the asset `Venue_stage_streamhoven` becomes `Venue_stage_sovietsoftball` with the new look; the
  Database's link to it is kept.
- **Art file names:** files with "softball" or "soviet" in their name now land on this streamer when art is
  auto-assigned. Files named after Streamhoven no longer match anyone.
- **Collab Symphony** (+1 viewer per community) is gone from the game.

## 2. Ethical F**kboi is now Ethical Playboy

Only the name changed, in all 8 languages: 道德花花公子, Этичный Плейбой, Playboy Ético (es and pt), 윤리적 플레이보이,
नैतिक प्लेबॉय, நெறியான பிளேபாய். The title (The Mansion Socialist), Wealth Tax, the quote and the stream setup are
unchanged. Inside the code and the Game Database he's still `EthicalFboi`, so his art, unlocks and saves are untouched.
Art files named "playboy" or "ethicalplayboy" now land on him too.

## To check

1. Run Build Everything, then open the streamer select: Soviet Softball is in Ludwig's tile, Ethical Playboy has his new
   name.
2. Play Ghost Town on the Campaign map (Soviet Softball is its fixed streamer). In the first shop, use Easy Interview for
   10 Influence: a notice names the cleaned viewer, and the button now says 15.
3. Open the Audience view: that card has no Risk badge, and its pop-up has the Easy Interview line.
4. Add it in a stream: the Risk meter doesn't move for it.

Testing tip: **Deck Party > Achievements and Unlocks Tester** can unlock Soviet Softball for online play, and the
**Puzzle Progression Tester** can mark Ghost Town beaten for single player.

## Calls I made

- **Once per shop:** you didn't mention a cooldown, so it can be used once in every shop, with the rising price as the
  limit (like AsmonPyrite's 5, 10, 15...).
- **Only cards with Risk are picked,** never a card that has nothing to lose, so a use is never wasted.
- **Hate-Watchers can be picked.** Say if you'd rather leave them out.
- **Troll Army:** it pays per Risk, so cleaning a troll lowers that payout. That's the trade-off of the power.
- **Name, title, quote, setup and colour are drafts.** Change the quote and colour in the Game Database, the rest in the
  strings CSV. I kept the placeholder initials "SB" rather than "SS".
- **Unlock kept from Ludwig's slot** ("Hat Trick" online, Ghost Town in single player). Change it in Game Database >
  Streamers > Unlock Condition.
- **Ethical Playboy is a rename only** (like the Crypto Bro), so the code name `EthicalFboi` stays.
