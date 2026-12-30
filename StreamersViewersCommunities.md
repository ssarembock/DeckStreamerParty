# Audience Capture: Streamers, Viewers and Communities

**Current rules (30 December 2026: Dancing Jen and the Crypto Bro swapped resources, see the end of this paragraph; later that day, Puzzles levels became 20 streams won with 3 Trophies and shop stacks +2 per other player, section 1; 20 December: section 2 has the four new streamers).** Everything below is what the game does today, including the card edits of 16
November (Mods and the new Gatekeepers, Hype Men spare seats, Boomer levels, the Boomer Troll and the two
Isolationists, and Loyal Fan and Fish in every shop) and of 18 November (the **Lurkers** community and five **risky
variants**, section 3.4), two new streamers that start **locked** (Kai Sonnet and Train Wrex, section 2), and the
minor changes (a risky viewer added to every set, Random Mix rules, 3 Trophies and 20 streams in competitive
multiplayer, a 30-seat chat, no maximum prices) and the team fixes (every team player picks their own streamer, 40
seats a player in a team, Remove a Viewer now 5 Influence then 5 more each time), the UI updates (Sub Cap up to 40, 50 a
player in a team, Endless 20 streams) and the **community updates** (every Boomer has the action **Early Retirement**,
Boomers and Millennials score up to 2 points, Core Fanbase up to 5, Boomers with an action of their own left the
Boomers, and a new Boomer, the **Legacy Media Mogul**), and the later small changes (removed and retired
viewers are out of the game and don't go back to the shop, and Staff also pays +1 Cash per point). On 19 November every Boomer got 4 Cash dearer and Clippo The
Clanker became a Boomer; a retiring Boomer now takes its seat with it (Sub Cap -1 permanently), and so does every copy of
the same card in chat; MrShark's active costs 5, 10, 15, 20... On 26 November: the **Power User** (4 per player in the match since
29 November; it grows with every copy bought, one per player each shop; in Clickbait Roulette and Brand Deal Wishlist since 27
November), the two **special event cards** won at the multiplayer
**hidden auction** (section 3.5), every viewer that brings others in is a **Hype Man** (the Marketing Manager joined),
and the shop's stacks are shared with **no copy limit per player** (online, Couch Competitive and Versus the AI). The
communities are the built-in ones: the Game Database takes them once after the next
Setup, and your edits there rule after that. On **5 December**: two new locked streamers (**xQueue** and **Ludwig van
Streamhoven**) and the tutorial-only **The Student** (section 2), two new viewers (**Ban Speedrunner** and **Burner
Account**, in Monetization Meeting and Algorithm Magic), and Palmane's Pal Sphere without a price limit. On **6
December**: a new community, **Copy Pasta** (section 4), with two new viewers (**Parody Account** and **Clip
Reuploader**, section 3.2, in Brand Deal Wishlist and Algorithm Magic); every Hype Man's brought-in viewers now **score
once immediately** as well as at the end of the stream; and the tutorial set swaps the Producer for the Online Journalist
and the Chat Admin for the Binge Bunny. On **7 December**: the Hype Men's spare seats are gone, and instead every Hype
Men point makes the viewers they bring in **score once more on arrival** (up to 3 more, section 4); a new streamer,
**AsmonPyrite** (Unclean The Room, section 2); and the tutorial set is now Chat Admin, Marketing Manager, Die Hard Fan,
Online Journalist and Precocious Youth (section 5). Later on **7 December**: the **Mods' kicks** send viewers back to a
random spot in the queue, so they can join again in the same stream, and so does a Voyeur's Deny after a peek
(section 3); after a Deplatform you can
**Temporarily Ban any viewer in your Audience** (section 1); the **Data Broker** left the Staff and lost its −1
Influence; and the tutorial is won with **3** Trophy viewers. On **9 December** (the puzzle rework): the **Loyal Fan
and Fish swapped** (Fish +1 Cash, Loyal Fan +1 Influence; you start with 4 Fish and 2 Loyal Fans), the **Whale** scores
+4 Cash, the **Billionaire Benefactor** is Core Fanbase again (no Early Retirement), the **Burner Account** banks a flat
+10 Influence, a **Copy Pasta copy of a Trophy viewer is permanent** too, and the **character sets are the nine Puzzles
levels** (section 5): Going Live, Hype Train, Birds of a Feather, Revolving Door, Generational Trauma, Ghost Town,
Exchange Programme, Copy That and Random Mix. Clickbait Roulette, Brand Deal Wishlist, Monetization Meeting and
Algorithm Magic are gone. Later on **9 December**: the **Producer is a Hype Man** too (its fetched viewer scores on
arrival; cost 10), **Revolving Door** has no Mods (Gen-Z and Gatekeepers only), and a tenth level, **Corporate
Synergy** (16), is about the Staff: their salaries against the Staff community's bonus. On **30 December**: **Dancing Jen** scores Influence and the
**Crypto Bro** Cash, with the same tables (their prices follow: 12 and 5); every Hype Man's description says that the
viewers it brings in score **immediately**, with how many times in brackets; and two pairs of identical effects share one
name: **No Bad Press** (Executive PR and Master of Currency) and **Login Streak** (Binge Bunny and Gen Z with Job).
Later on **30 December**: **Soviet Softball** replaces Ludwig van Streamhoven in the same slot (Easy Interview takes one
random viewer's Risk away permanently, section 2), and Ethical F**kboi is now called **Ethical Playboy**.

**Changing it:**
- Rewrite any rule, number, community list or name directly.
- To add a viewer, copy a block and mark it **NEW**.
- To remove one, write **REMOVE** under it.
- Leave the `code id` in each heading as it is; that's how I find the card.
- Anything that needs explaining can go in a *Note for Claude:* line.

When you hand the file back, I compare it with this version to see exactly what changed.

**Terms used below:**

| Term | Meaning |
|---|---|
| **Cash** | What viewers earn and what you recruit with. Called Clout until 15 November 2026 (Gifted Subs before that). In the code: `Cash` (`PlayerState.Cash`, `ResourceIcon.Cash`); in text: `{icon:cash}`. |
| **Influence** | Pays for Sub Cap upgrades, streamer actives, viewer fees and Remove a Viewer. Called Cash until 15 November 2026. In the code: `Influence` (`PlayerState.Influence`, `ResourceIcon.Influence`); in text: `{icon:influence}`. |
| **Risk** | Deplatform Risk. |
| **Trophy viewer** | One of the star viewers; you need 4 of them in one stream to win (3 in competitive multiplayer). |
| **Audience** | All the viewer cards you own. |
| **Queue** | Your Audience, shuffled, waiting to join this stream. |
| **Chat** | Who's in the stream right now. |

---

## 1. The rules the cards plug into

### Streams and scoring

- **A stream.**
  - Viewers join chat from the queue one at a time (**Add Viewer**).
  - **End the Stream** scores everyone in chat: each viewer earns its Cash and Influence, then community rolls happen.
  - Each viewer's **action** can be used once per stream, unless a community gives extra uses.
- **Sub Cap.**
  - The number of seats in chat: starts at 6, maximum **40** (the chat's 4 rows of 10; since the 18 November UI
    updates, it was 30 and before that 34). Three-Hour Episode's extra seat never takes the Sub Cap past 40. (The Hype
    Men's spare seats, which went past it, were removed on 7 December.) In a team each player has their own **50** (5
    rows of 10 on their side of the chat; it was 40).
  - Raising it costs 2 Influence, then 1 more for each raise after that, with no maximum price (it stopped at 12
    until 18 November).
  - **Server Down:** if chat goes over the Sub Cap, the stream ends and pays nothing.
- **Deplatformed.**
  - Each viewer marked "Risk 1" adds 1 Risk; "cancels 1 Risk" viewers take 1 away.
  - At 3 net Risk the stream is deplatformed: it pays nothing, and you give one viewer a **Temporary Ban**: it sits
    out your next stream. Only the viewers **in this stream's chat** when it was deplatformed are offered (on
    7 December the whole Audience was; on 8 December it went back to the chat). Returned temporary copies can't be
    banned. A turn that runs out of time bans one at random, and the AI bans a risky or cheap one.
- **Fees.**
  - Negative Influence (a viewer's "−1 Influence") is paid from your bank.
  - Every Influence you can't pay costs 7 Cash.
- **Winning.** **3** Trophy viewers in one stream that gets scored win. Every **Campaign level** (called Puzzles until
  30 December; tutorial, Random Mix and the Custom Game included) lasts **20** streams and needs 3 (since 30 December; it
  was 25 streams and 4). So does **Versus the AI** (since 30 December; it was 25 and 4) and **competitive multiplayer**
  (online Take Turns, Free For All and 2v2, and Couch Competitive; since 18 November; online lobbies offer 10, 15, 20,
  25 or 30 streams, 20 by default).

### Your Audience and the shop

- **Starting Audience:** 4 Fish, 2 Loyal Fan, 5 Ineffective Troll (since 9 December; it was 4 Loyal Fan, 2 Fish).
- **Always in the shop:** Loyal Fan and Fish are sold in every shop, whatever the set (Random Mix included), except
  that **Exchange Programme** doesn't sell the Loyal Fan (ScenarioDefinition.NotSold).
- **Recruiting.** Viewers cost Cash.
- **One stack per viewer, shared (since 26 November).** Every viewer in the shop has one stack for the whole match, and
  every player buys from it: whoever buys first gets the copy, and a stack that runs out for one player has run out for
  everyone. **Nobody has a copy limit of their own** any more (there used to be one, so a player could hit their limit
  while the others could still buy). This applies online, in **Couch Competitive** and **Versus the AI** (couch play and
  the AI never shared the shop before).
  - **Stack size (since 30 December):** the single-player stack + **2 for every other player** in the match (the AI and
    teammates count). Single-player stacks: 4 of a regular viewer, **5** of Dancing Jen and the Crypto Bro (the copies
    that max out their table), 4 more Loyal Fans and Fish than you start with, 4 Power Users. So a regular viewer has
    4 / 6 / 8 / 10 for one to four players, the group cards 5 / 7 / 9 / 11. (Before: 4 for one or two players, then 2
    per player; the Power User had 4 per player.)
  - **Unlimited:** Trophy viewers never run out.
- **Gone permanently.** A card that leaves your Audience permanently (Remove a Viewer, a retired Boomer, the This Is Fine
  Dog) is out of the game for the rest of the season: its copy doesn't go back to the shop's stock (since the
  small changes; it used to). Solo seasons too.
- **Remove a Viewer** (shop): **5** Influence, then **5** more each use (5, 10, 15, 20...), with no maximum (since the
  small changes; it was 3, +2, and 2, +1 before that). It can't take your Audience below 5 viewers. Since 7 December the
  game remembers each card removed this way: AsmonPyrite's **Unclean The Room** brings them back for one stream
  (cards removed before that build, and cards gone any other way, aren't remembered).

### How communities score

- **Points.** A community scores **1 point for every different member in chat after the first.** Two different
  members score 1 point, three score 2, and so on.
- **Copies.** Two copies of the same card count once.
- **Leaving.** A member who leaves chat takes its point away.
- **Caps.** Some communities stop counting at a maximum.

---

## 2. Streamers

Each player picks one streamer, or **Random** (the bottom-right tile). **No Streamer** was removed on 20 December:
Jinny Tea took its place on the select screen, and a player who never picks plays a random streamer.

**20 December:** Shinobi, Soft Hard Body Man and the Rude Radiologist were replaced by **Alcohol Arms**, **The Black Knight**
and **The Lipstick Emperor** (same code slots, so their Game Database rows carry over), and **Jinny Tea** is new.

In the team modes (2v2, co-op) each player also picks their own streamer (since 18 November; a team used to play one),
and teammates can't pick the same one. Each player's active has its own price, cooldown and armed state, paid from the
team's shared Influence. In a team, Giveaway, Bark at Chat, Double Move, Three-Hour Episode, Pal Sphere and IRL World Tour
work on the player's own side of the chat; Uncancellable, Castling, OMG Buy It!, Subathon, Double or Nothing, Beautiful
Sequence and the rival powers work for the whole team.

**How the powers work:**
- **Actives** are bought in the shop with Influence. Each use costs 1 more than the last, with no maximum (it stopped
  at 12 until 18 November). (Boomers made them cheaper in the next shop until the 18 November community updates.)
- **Next stream** powers take effect in your next stream.
- **Rival** powers hit another player and only exist in multiplayer.
- **Cooldown 2** means the power can't be used again in the shops of the next 2 streams. It does not keep the power
  active: a power that affects a future stream only applies to the next one.

**Every streamer has an active** (since 15 November 2026). Bro Jogan, IRunFast, Soft Hard Body Man and Manim Maketh
Man had passives until then; their actives below are first drafts, so change them freely.

The platform only changes the animated logo in the menu bar.

**Locked streamers** (since 18 November 2026): a streamer can need an achievement first. Set it in the Game
Database > Streamers > **Unlock Condition** (None = unlocked from the start; see AchievementsAndUnlocks_Guide.md).
Kai Sonnet, Train Wrex, xQueue and Soviet Softball start locked; every other streamer starts unlocked (AsmonPyrite
included).

### Fate · `Fate`
- **Title:** The Debate Lord · **Platform:** Lookout
- **Power: Raid** (active, rival, multiplayer only). Costs 1 Influence (+1 per use), cooldown 2.
- **Rule:** pick a rival. Their next stream starts with +1 Risk. Raids alone can't push a stream past 2 Risk.
- **Quote:** "Debate me, bro."

### Bro Jogan · `BroJogan`
- **Title:** The Three-Hour Podcaster · **Platform:** Tunes
- **Power: Three-Hour Episode** (active, next stream). Costs 2 Influence (+1 per use), cooldown 2.
- **Rule:** your next stream has +1 Sub Cap (that stream only), never past the 30-seat chat: at a Sub Cap of 30 it
  can't be used. Was a passive until 15 November (+1 Sub Cap from the
  start, Sub Cap upgrades cost 1 Influence more).
- **Quote:** "Jamie, pull that up."

### Alcohol Arms · `AlcoholArms` (NEW 20 December, replaced Shinobi)
- **Parody of:** a motivational podcaster (the name is an alliterative drink pun on his arms; it was Chai Biceps for a few hours on 20 December). **Title:** The 4 AM Mindset Podcaster · **Platform:** Cough
- **Power: Uncancellable** (active, next stream). Costs 3 Influence (+1 per use), cooldown 2.
- **Rule:** your next stream ignores 2 Risk (Shinobi's Smoke Bomb ignored 1 for 2 Influence). Die Hard Fan's effect,
  which was also called Uncancellable, is now **Safe-House**.
- **Puzzles:** plays Going Live until it's beaten.
- **Quote:** "Bro, what's your morning routine? Mine started yesterday."

### IRunFast · `IRunFast`
- **Title:** The Human Siren · **Platform:** Cough
- **Power: Bark at Chat** (active, next stream). Costs 2 Influence (+1 per use), cooldown 2.
- **Rule:** in your next stream, every viewer carrying Risk earns +2 Cash when scored. Was a passive until 15
  November (+1 Cash every stream).
- **Quote:** "SIUUUUUUU!"

### MrShark · `MrShark`
- **Title:** The Giveaway King · **Platform:** Cough
- **Power: $10,000 Giveaway** (active, next stream). Costs 5 Influence, then 5 more per use (5, 10, 15, 20...; since 19
  November, it was 3, +1), cooldown 2.
- **Rule:** in your next stream, every viewer earns +1 Cash.
- **Quote:** "Last viewer to leave chat wins!"

### Ethical Playboy · `EthicalFboi` (called Ethical F**kboi until 30 December)
- **Title:** The Mansion Socialist · **Platform:** Stomp
- **Power: Wealth Tax** (active, rival, multiplayer only). Costs 1 Influence (+1 per use), cooldown 2.
- **Rule:** pick a rival (with only one rival, it's picked for you). They pay you up to 2 Influence. The pick list shows each
  rival's Influence, and a rival with no Influence can't be picked. If no pick reaches the host, the rival with the
  most Influence pays.
- **Quote:** "Eat the rich. Not me, though."

### The Black Knight · `BlackKnight` (NEW 20 December, replaced Soft Hard Body Man)
- **Parody of:** a chess streamer (all ages). **Title:** International Master of Clickbait · **Platform:** Cough
- **Power: Castling** (active, next stream). Costs 1 Influence (+1 per use), no cooldown (once per turn).
- **Rule:** if your next stream gets deplatformed, you still bank half of that stream's Cash (the king tucked away
  safe; Soft Hard Body Man's Soft Landing, unchanged).
- **Quote:** "Ladies and gentlemen, that is a BRILLIANT move. Probably."

### Strategic Abomination · `StrategicAbomination`
- **Title:** Two Heads, Zero Chill · **Platform:** Post
- **Power: Double Move** (active, next stream). Costs 2 Influence (+1 per use), cooldown 2.
- **Rule:** in your next stream, the first viewer action you use can be used again.
- **Quote:** "The rook! THE ROOK!"

### Palmane · `Palmane`
- **Title:** Gotta Catch 'Em (Legally) · **Platform:** Swipe
- **Power: Pal Sphere** (active, instant). Costs 2 Influence (+1 per use), cooldown 3.
- **Rule:** catch a random viewer from your shop for free: any price (since 5 December; it was only viewers costing 6
  or less), never a Trophy viewer, and only viewers still in stock; the copy comes out of the shared stock.
- **Quote:** "Hiii chat, who wants to be my pal?"

### Manim Maketh Man · `ManimMakethMan`
- **Title:** The Animated Proof · **Platform:** Post
- **Power: Beautiful Sequence** (active, instant). Costs 1 Influence (+1 per use), cooldown 2.
- **Rule:** gain +1 Cash for each great (scored) stream in a row, up to +5, straight away in the shop. Needs a
  streak of at least 1; a failed stream resets the streak. Using it doesn't reset the streak. Was a passive until 15
  November (each scored stream in a row earned +1, +2, +3... Cash, max +5).
- **Quote:** "Let's visualize that."

### The Lipstick Emperor · `LipstickEmperor` (NEW 20 December, replaced the Rude Radiologist)
- **Parody of:** a Chinese live-shopping host (all ages). **Title:** Sold Out in Three, Two, One... · **Platform:** Swipe
- **Power: OMG, Buy It!** (active, instant). Costs 1 Influence (+1 per use), no cooldown.
- **Rule:** the next viewer you buy in this shop costs 4 Cash less (never below 0; Trophy viewers too). The discount is
  lost if you go live without buying, and the power can't be used again while a discount waits; once it's spent, it can
  be used again in the same shop at the higher price. The shop shows the struck-out old price.
- **Puzzles:** plays Birds of a Feather until it's beaten (the discount helps buy the whole flock).
- **Quote:** "Oh my god! Buy it, buy it, buy it!"
- X-Ray Vision left with the Rude Radiologist (its code is kept, but nothing turns it on).

### Kai Sonnet · `KaiSonnet` (NEW 18 November, locked)
- **Title:** The Subathon King · **Platform:** Lookout
- **Unlock:** finish your first Endless run (achievement `first_endless`, "24/7 Stream").
- **Power: Subathon** (active, next stream). Costs 2 Influence (+1 per use), cooldown 2.
- **Rule:** in your next stream, the first viewer who would cause a Server Down goes back to the queue instead and
  the stream goes on (once). Whoever that viewer would have brought stays in the queue.
- **Quote:** "We are NOT ending stream, chat."

### Train Wrex · `TrainWrex` (NEW 18 November, locked)
- **Title:** The High Roller · **Platform:** Stomp
- **Unlock:** finish your first single-player game (achievement `first_single_player`, "Going Live").
- **Power: Double or Nothing** (active, next stream). Costs 1 Influence (+1 per use), cooldown 2.
- **Rule:** if your next stream pays out, its Cash is paid a second time (up to +10). If it fails (deplatformed or
  Server Down), you lose 2 Influence (never below 0).
- **Quote:** "Let it ride, chat."

### xQueue · `XQueue` (NEW 5 December, locked)
- **Title:** Professional Reactor · **Platform:** Stomp
- **Unlock:** finish the Puzzles tutorial (achievement `tutorial_complete`, "Stream School").
- **Power: React Content** (active, next stream). Costs 2 Influence (+1 per use), cooldown 2.
- **Rule:** if your next stream pays out, the last viewer to join the chat scores a second time (its Cash and
  Influence, with its permanent bonus; group cards add their share again). Comes before Double or Nothing, so Train
  Wrex's doubling sees it. Nothing if the stream fails or the chat is empty.
- **Quote:** "Wait wait wait, pause it. PAUSE IT."

### Soviet Softball · `SovietSoftball` (NEW 30 December, replaced Ludwig van Streamhoven; locked)
- **Title:** No Hard Questions · **Platform:** Cough
- **Unlock:** clear three Campaign levels (achievement `three_puzzles`, "Hat Trick"); in single player, beat Ghost Town,
  the Campaign level it streams.
- **Power: Easy Interview** (active, instant, in the shop). Costs **10** Influence, then **5** more each use (10, 15, 20,
  25...), once per shop.
- **Rule:** one random viewer in your Audience that carries Risk loses it **permanently**: it never adds Risk again, in
  any stream, for the rest of the game. A Hate-Watcher counts (it carries Risk every other stream). A temporary copy
  doesn't. In a team, it picks from your own cards. Can't be used when no card in your Audience carries Risk.
- **Shows:** a notice naming the viewer, a Stream Log line, no Risk badge on the card in the Audience and pickers, Risk 0
  in its icon row, and an "Easy Interview" line in its hover pop-up. Remove it and bring it back with AsmonPyrite's
  Unclean The Room, and it's still clean.
- **Side effects:** the Troll Army pays per Risk, so a cleaned troll pays the Troll Army less. A cleaned card is no longer
  the one the AI bans first, and it counts as clean for Random Mix's "no risky viewer" star.
- **Quote:** "Great answer. Next question: why are you so great?"

### AsmonPyrite · `AsmonPyrite` (NEW 7 December)
- **Title:** Lord of the Messy Room · **Platform:** Lookout
- **Unlock:** none (unlocked from the start).
- **Power: Unclean The Room** (active, next stream). Costs **5** Influence, then **5** more each use (5, 10, 15...), no
  cooldown (the price is the limit). Not on the last stream (there's no next one).
- **Rule:** every card any player removed with the shop's **Remove a Viewer** (yours included) comes back to its owner's
  Audience for that player's next stream, then leaves again when it ends. The cards come back as they were removed
  (permanent bonuses, a Copy Pasta's permanent copy, action uses). Cards gone any other way (a retired Boomer, This Is
  Fine Dog) don't come back. A returned card is temporary: it can't be removed, banned or burned, a returned Boomer that
  retires doesn't take a seat, and nothing it gains is kept.
- **Who it reaches:** every season in the match (online: every player or team; Couch Competitive: the other player;
  Versus the AI: the AI). In single player it only brings back your own. The trick is to remove nothing yourself and
  use it when your rivals have thinned their Audiences.
- **AI:** Versus the AI's opponent only uses it when it has removed nothing itself.
- **Quote:** "I'm not cleaning it. It's a lifestyle."

### The Student · `TheStudent` (NEW 5 December, tutorial only)
- **Title:** Learning on Stream · **Platform:** Lookout
- **Not playable:** only the Puzzles tutorial uses it (never on the streamer select, never Random). Its art and quotes
  are set in the Game Database like any streamer's (marked "tutorial only").
- **Power: Student Discount** (active, instant). Costs **0** the first time, then 5 more each use (0, 5, 10, 15...),
  no cooldown (once per shop, so it's back in the next shop).
- **Rule:** your next viewer from the shop is free (any card, Trophy viewers included). The free buy waits until you
  use it, even into a later shop, and Student Discount can't be used again while one is waiting.
- **Quote:** "Okay chat, I read the rules twice. Let's go!"

### Jinny Tea · `JinnyTea` (NEW 20 December, in No Streamer's place)
- **Parody of:** a Korean IRL travel streamer (all ages). **Title:** Live From Somewhere New · **Platform:** Lookout
- **Unlock:** none (unlocked from the start).
- **Power: IRL World Tour** (active, next stream). Costs 2 Influence (+1 per use), cooldown 1.
- **Rule:** in your next stream, 3 different random viewers from your shop (never Trophy viewers) join your queue as
  temporary copies, for that stream only. They score and act like your own, carry their Risk, and leave when it ends.
  In a team they join your side of the chat.
- **Quote:** "New city, new chat, same power bank."

### Random · `Random`
- **Title:** Let chat decide
- **Rule:** one of the streamers above is picked at random when the match starts, from the ones the player has
  unlocked (in multiplayer the host picks from each player's own unlocks). It's the bottom-right tile.

---

## 3. Viewers (61 cards in the game, plus 2 special event cards)

Each block lists:

- **Cost**, in Cash.
- **Scores**: what the viewer earns when the stream is scored.
- **Risk**: what it adds to or cancels from Deplatform Risk.
- **Action**: once per stream.
- **Effect**: anything else it does.
- **Communities**.
- **Sets**: the preset character sets whose shop sells it.

Since 21 December, viewers with exactly the same action or effect share one name: **Kick** (Chat Admin, Tech Admin, Platform Owner, Power-Tripping Mod), **Peek** (Cybersecurity Engineer, Social Media Manager, Data Broker), **Shoutout** (Producer, Evangelist), **Safe-House** (Normie, Die Hard Fan, Internet Starpower), **Viral Moment** (Marketing Manager, Bigger Star), **Unwanted Guests** (Online Journalist, Tabloid Reporter) and **You Shall Not Watch!** (Billionaire Isolationist, Influential Isolationist, Bunker Billionaire). Actions whose rules differ keep their own names.

Every viewer also appears in **Open Lobby**, and every buyable one can appear in **Random Mix** (Loyal Fan and Fish,
13 random regular viewers, at least 3 of them carrying Risk, and 3 random Trophy viewers).

### 3.1 Starting viewers

#### Loyal Fan · `LoyalFan`
- **Cost** 3 (9 December; was 2) · **Scores** +1 Influence (9 December: it swapped with the Fish; it scored +1 Cash)
- **Effect:** a basic starting viewer who pays for your first Sub Cap upgrades.
- **Communities:** Core Fanbase
- **Sets:** starting Audience (2 copies, it was 4), and sold in every shop but **Exchange Programme** (you can buy 4 more)

#### Fish · `Fish`
- **Cost** 2 (9 December; was 3) · **Scores** +1 Cash (9 December: it swapped with the Loyal Fan; it scored +1 Influence)
- **Effect:** a basic starting viewer. Always shows up. Called Whale until 10 November.
- **Communities:** Core Fanbase
- **Sets:** starting Audience (4 copies, it was 2), and sold in **every** shop (you can buy 4 more)

#### Ineffective Troll · `IneffectiveTroll`
- **Cost** can't be bought · **Scores** +2 Cash · **Risk** 1
- **Effect:** starting viewer only. Lots of noise, a little Risk.
- **Communities:** Core Fanbase, Troll Army
- **Sets:** starting Audience (5 copies)

### 3.2 Regular viewers (by cost)

#### Producer · `Producer`
- **Cost** 10 (9 December, second batch: a Hype Man now; was 5) · **Scores** +2 Cash, −1 Influence
- **Action · Shoutout:** choose any viewer in the queue to join chat, if there's room. Trophy viewers included: this is
  the same action as the Evangelist's. As a Hype Man (since 9 December, second batch), the viewer it fetches **scores
  once immediately**, plus once more per Hype Men point (section 4). Its description says so, with the number of
  times in brackets (30 December).
- **Communities:** Staff, Hype Men
- **Sets:** Corporate Synergy

#### Ban Speedrunner · `BanSpeedrunner` (NEW 5 December)
- **Cost** 1 (pricing model since 8 December; was 4) · **Scores** +1 Influence · **Risk** 1
- **Effect · Viral Ban Clip:** when you remove it from your Audience with the shop's **Remove a Viewer**, you get **2x** the
  Influence you spent as **Cash** (since 8 December; spend 10 Influence removing it, get 20 Cash; the pop-up says it this way
  since 30 December). Only Remove a Viewer pays; other ways out (Gatekeepers sending it back, a Temporary Ban) don't.
- **Communities:** Troll Army
- **Sets:** none (Random Mix, Open Lobby and the custom set only)

#### Influential Troll · `InfluentialTroll`
- **Cost** 6 (pricing model since 8 December; was 5) · **Scores** +4 Influence · **Risk** 1
- **Effect:** lots of Influence, but trouble follows.
- **Communities:** Troll Army
- **Sets:** Corporate Synergy

#### Boomer Troll · `BoomerTroll`
- **Cost** 13 (9 until 19 November) · **Scores** +3 Cash, +2 Influence · **Risk** 1
- **Effect:** lots of Cash, but trouble follows. (New on 16 November.)
- **Action · Early Retirement** (every Boomer has it, since 18 November): the whole chat scores right now and the
  stream goes on; then this Boomer and every copy of it in chat retire (each leaves your Audience permanently and takes its seat: Sub Cap -1 each).
  With the Boomers' point (2 different Boomers in chat) the seats stay: an empty seat takes each one's place (since
  8 December; before, a Boomer could stay in chat 50% / 25% of the time).
- **Communities:** Troll Army, Boomers
- **Sets:** Generational Trauma

#### Chat Admin · `ChatAdmin`
- **Cost** 4 · **Scores** +1 Cash, −1 Influence
- **Action · Kick:** kick one viewer back to a random spot in the queue (it can kick itself). They can join
  again later in the same stream (since 7 December; before, they were out for the rest of the stream). A kicked Mod
  that joins again can't use its action a second time that stream.
- **Communities:** Staff, Mods (Mods points give extra uses)
- **Sets:** Ghost Town, Corporate Synergy, Tutorial

#### Normie · `Normie`
- **Cost** 8 (pricing model since 8 December; was 4) · **Scores** +1 Cash · **Risk** cancels 1
- **Effect · Safe-House:** cancels 1 Risk while in chat (named on 21 December, like Die Hard Fan and Internet Starpower: one name per identical effect).
- **Communities:** Core Fanbase
- **Sets:** Hype Train, Birds of a Feather, Revolving Door, Generational Trauma, Ghost Town, Exchange Programme, Copy That, Tutorial

#### Cybersecurity Engineer · `CybersecurityEngineer`
- **Cost** 7 (pricing model since 8 December; was 4) · **Scores** +3 Cash, −1 Influence
- **Action · Peek:** look at the next viewer in the queue, then let them in or send them back to a random spot in
  the queue, where they can be drawn again this stream (since 7 December; before, they sat out the rest of the stream).
- **Communities:** Staff, Voyeurs (Voyeurs points give extra uses)
- **Sets:** Birds of a Feather

#### Paid Sponsorship · `PaidSponsorship`
- **Cost** 2 (pricing model since 8 December; was 14) · **Scores** +4 Cash · **Risk** 1
- **Effect:** pays very well, but the sponsor brings Risk.
- **Communities:** Troll Army (since 8 December; it was a Boomer)
- **Sets:** none (Random Mix, Open Lobby and the custom set only)

#### Influential Isolationist · `InfluentialIsolationist`
- **Cost** 11 (pricing model since 8 December; was 7) · **Scores** +1 Influence
- **Effect · You Shall Not Watch!:** +1 Influence for every empty seat in chat when scored.
- **Communities:** Core Fanbase, Lurkers
- **Sets:** none (Random Mix, Open Lobby and the custom set only)
- Called **Gatekeeper** until 16 November (it keeps that card's art); the Gatekeepers are now a community.

#### Billionaire Isolationist · `BillionaireIsolationist`
- **Cost** 13 (pricing model since 8 December; was 10) · **Scores** +1 Cash
- **Effect · You Shall Not Watch!:** +1 Cash for every empty seat in chat when scored. (New on 16 November.)
- **Action · Early Retirement** (every Boomer has it, since 18 November): the whole chat scores right now and the
  stream goes on; then this Boomer and every copy of it in chat retire (each leaves your Audience permanently and takes its seat: Sub Cap -1 each).
  With the Boomers' point (2 different Boomers in chat) the seats stay: an empty seat takes each one's place (since
  8 December; before, a Boomer could stay in chat 50% / 25% of the time).
- **Communities:** Boomers, Lurkers (left the Core Fanbase on 8 December)
- **Sets:** Generational Trauma

#### Mildly Risky Collaborator · `MildlyRiskyCollaborator`
- **Cost** 6 (pricing model since 8 December; was 9) · **Scores** +3 Cash, +2 Influence · **Risk** 1
- **Communities:** Troll Army (since 8 December; it was a Boomer)
- **Sets:** Going Live

#### Junior PR Manager · `JuniorPrManager`
- **Cost** 5 · **Scores** +2 Cash, −1 Influence
- **Action · Situation Defusal:** send 1 random viewer in chat back to the queue (they can join again). Each copy
  sends one more every time it's used, permanently: 1, then 2, then 3... Actions already used stay used.
- **Communities:** Staff, Gen-Z
- **Sets:** Revolving Door, Corporate Synergy

#### Marketing Manager · `MarketingManager`
- **Cost** 9 (pricing model since 8 December; was 5) · **Scores** +4 Cash, −1 Influence
- **Effect · Viral Moment:** brings the next viewer from the queue along when joining, who scores immediately (banked;
  since 6 December, every Hype Man's guests do; once more per Hype Men point since 7 December) and again with the
  stream. This can push chat over the Sub Cap.
- **Communities:** Staff, Hype Men (since 26 November: every viewer that brings others in is a Hype Man)
- **Sets:** Corporate Synergy

#### Promo Code User · `PromoCodeUser`
- **Cost** 7 (pricing model since 8 December; was 5) · **Scores** +1 Cash, and +3 Influence only if chat is full when scored
- **Communities:** Core Fanbase
- **Sets:** none (Random Mix, Open Lobby and the custom set only)

#### Account Manager · `AccountManager`
- **Cost** 6 (pricing model since 8 December; was 5) · **Scores** +3 Cash, −1 Influence
- **Action · Upsell:** a viewer in chat permanently earns +1 Influence more (up to 9 Influence printed).
- **Communities:** Staff
- **Sets:** Corporate Synergy

#### Generous Donator · `GenerousDonator`
- **Cost** 8 (pricing model since 8 December; was 5) · **Scores** +1 Cash, +1 Influence
- **Effect · Give to the Rich!:** when joining, brings in the next viewer from the queue and scores them immediately
  (once, plus once more per Hype Men point since 7 December). That score is banked, so it's kept even if the stream
  fails.
- **Communities:** Hype Men
- **Sets:** Hype Train

#### Binge Bunny · `BingeBunny`
- **Cost** 13 (pricing model since 8 December; was 5) · **Scores** +1 Cash
- **Effect · Login Streak** (named Algorithmic Rabbit Hole until 30 December, when it took the name of Gen Z with Job's
  identical effect; since 8 December; it was +1 Cash per Loyal Fan): permanently gains +1
  Influence every time it joins chat (up to 9 Influence printed), even if the stream then fails. This was Gen Z with
  Job's effect.
- **Communities:** Core Fanbase, Gen-Z (Gen-Z since 8 December)
- **Sets:** Revolving Door

#### Hate-Watcher · `HateWatcher`
- **Cost** 5 · **Scores** +4 Cash · **Risk** 1 on alternate entrances
- **Effect:** switches mood every time they join chat. Hate-watching (Risk 1) on the first entrance, harmless on the
  next, and so on. The mood is remembered between streams.
- **Communities:** Troll Army
- **Sets:** Ghost Town

#### Crypto Bro · `CryptoEnthusiast`
- **Cost** 5 (30 December, now that it scores Cash; 7 from 8 December, 6 before) · **Scores** as a group (below) · **Copies** up to 5
- **Effect · To the Moon:** all Crypto Bros in chat score Cash together: 0 / 1 / 4 / 9 / 16 Cash in total for
  1 / 2 / 3 / 4 / 5 of them (Influence until 30 December). The total is split between the copies, with the remainder on
  the first one in chat. The card says **+X** Cash; the hover pop-up lists X for 1 to 5 in chat. Named Crypto Bro since 2026-11-28 (it was
  Crypto Enthusiast; the code id is unchanged).
- **Communities:** Millennials
- **Sets:** Birds of a Feather, Generational Trauma

#### Power User · `PowerUser` (NEW 26 November)
- **Cost** 8 (set by hand on 10 December: buying one helps your rivals, who can still buy the next, stronger copy that shop;
  the pricing model gives 15; was 6) · **Scores** +3 Cash, +3 Influence, **plus 1 Cash and 1 Influence for every Power User bought before it** in
  the match (by anyone). The first one scores +3/+3, the next +4/+4, then +5/+5... The bonus is stamped on the copy for
  good when it's bought (the shop card shows what the next one gets).
- **Effect · Levels Up:** the shop holds **4 in single player and 2 more for each other player** (6 in a 2-player match,
  10 in 2v2; since 30 December, it was 4 per player, and unlimited before 29 November). Each player can buy **one, then
  skips a shop** (since 30 December: one bought in a shop means none in the next shop and another in the shop after; it
  used to be one per shop). Other players can still buy theirs in the same round; in a team each player can buy one and
  waits on their own. Removed and retired copies stay out of the stack.
- **Communities:** Core Fanbase
- **Sets:** none (Random Mix, Open Lobby and the custom set only)

#### PR Manager · `PrManager`
- **Cost** 7 (pricing model since 8 December; was 6) · **Scores** +3 Cash, −1 Influence
- **Action · Damage Control:** send random viewers in chat back to the queue (they can join again): **3** at 0
  Gatekeepers points, **6** at 1 point, **everyone else** at 2 points. Never itself. Actions already used stay used.
- **Communities:** Staff, Gatekeepers
- **Sets:** Revolving Door

#### Highly Risky Collaborator · `HighlyRiskyCollaborator`
- **Cost** 8 (pricing model since 8 December; was 6) · **Scores** +4 Influence · **Risk** 1
- **Effect · #NotHimToo?:** big money, big Risk.
- **Communities:** Millennials, Troll Army (Troll Army since 8 December)
- **Sets:** Generational Trauma

#### Die Hard Fan · `DieHardFan`
- **Cost** 13 (pricing model since 8 December; was 7) · **Scores** +2 Cash, +1 Influence · **Risk** cancels 1
- **Effect · Safe-House** (called Uncancellable until 20 December; that name went to Alcohol Arms' active): the name only; it works exactly like Normie's cancel.
- **Communities:** Core Fanbase
- **Sets:** Going Live, Copy That, Tutorial

#### Chat Arbitrator · `ChatArbitrator`
- **Cost** 7 · **Scores** −1 Influence
- **Action · Keep the Peace:** clear the Risk of every risky viewer in chat for the rest of the stream, even if they
  leave and come back.
- **Communities:** Staff
- **Sets:** Corporate Synergy

#### Risky Orbiter · `RiskyOrbiter`
- **Cost** 9 (pricing model since 8 December; was 7) · **Scores** +2 Cash, +3 Influence · **Risk** 1
- **Communities:** Lurkers (since 18 November), Troll Army (since 8 December)
- **Sets:** none (Random Mix, Open Lobby and the custom set only)

#### Distraught Cat · `DistraughtCat`
- **Cost** 15 (pricing model; 5 while the gain lasted one stream, 7 before 8 December) · **Scores** nothing printed
- **Effect · Everyone Leaves Me:** permanently gains +1 Cash or +1 Influence (at random) whenever another viewer
  leaves chat or is removed, until its printed Cash and Influence add up to 9 (`GameRules.DistraughtCatCap`). Until
  22 December the gain lasted only that stream.
- **Communities:** Gatekeepers (adds to the PR Manager's send-back, and profits from it)
- **Sets:** Revolving Door

#### Dancing Jen · `DancingJen`
- **Cost** 12 (30 December, now that it scores Influence; 8 from 8 December, 7 before) · **Scores** as a group (below) · **Copies** up to 5
- **Effect · Dance Break:** all Dancing Jens in chat score Influence together: 1 / 4 / 9 / 16 / 25 Influence in total for
  1 / 2 / 3 / 4 / 5 of them (Cash until 30 December). The total is split between the copies, with the remainder on the
  first one in chat. The card says **+X** Influence; the hover pop-up lists X for 1 to 5 in chat (since 2026-11-28).
- **Communities:** Millennials
- **Sets:** Birds of a Feather, Exchange Programme

#### Degen Dog · `DegenDog`
- **Cost** 6 (pricing model since 8 December; was 7) · **Scores** +1 Cash
- **Effect · Such Synergy:** +1 Cash for each different community in chat (max +5). Other Degen Dogs don't count.
- **Communities:** none
- **Sets:** Exchange Programme

#### Doomer · `Doomer`
- **Cost** 12 (pricing model since 8 December; was 7) · **Scores** +1 Cash
- **Effect · Doomscroll:** +2 Cash per Risk in the stream (net Risk, after cancels).
- **Communities:** Troll Army, Gen-Z (since 8 December; it was a Millennial)
- **Sets:** Revolving Door

#### Affiliate · `Affiliate`
- **Cost** 11 (pricing model since 8 December; was 8) · **Scores** +1 Cash
- **Effect · Checkout Code:** when the stream is scored, a random viewer in chat permanently earns +1 Influence more (up
  to 9 Influence printed). The game picks the viewer (it can be the Affiliate itself), and the +1 already counts in that
  stream.
- **Communities:** Gen-Z (since 8 December)
- **Sets:** Revolving Door

#### Bot Detector · `BotDetector`
- **Cost** 7 (pricing model since 8 December; was 8) · **Scores** +1 Cash
- **Action · Bot Removal:** kick two viewers sitting next to each other in chat back to random spots in the queue (the
  Bot Detector can be one of them). They can join again later in the same stream (since 7 December).
- **Communities:** Mods (Mods points give extra uses)
- **Sets:** Ghost Town

#### Social Media Manager · `SocialMediaManager`
- **Cost** 7 (pricing model since 8 December; was 8) · **Scores** +3 Cash, −1 Influence
- **Action · Peek:** look at the next viewer in the queue, then let them in or send them back to a random spot in
  the queue (since 7 December; before, they sat out the rest of the stream). This is the same action as the
  Cybersecurity Engineer's.
- **Communities:** Staff, Voyeurs (Voyeurs points give extra uses)
- **Sets:** Birds of a Feather

#### Master of Currency · `MasterOfCurrency`
- **Cost** 15 (pricing model since 8 December; was 12) · **Scores** +1 Influence
- **Effect · No Bad Press** (named Chaos Ladder until 30 December, when it took the name of the Executive PR's identical
  effect): +2 Influence for every viewer in chat who carries Risk (cancelled Risk still counts).
- **Communities:** Troll Army (left the Boomers on 8 December)
- **Sets:** none (Random Mix, Open Lobby and the custom set only)

#### Whale · `Whale`
- **Cost** 8 (9 December; was 12) · **Scores** +4 Cash (9 December; it scored +4 Influence)
- **Effect:** none. It just scores a lot of Cash.
- **Communities:** Core Fanbase
- **Sets:** Going Live, Ghost Town, Exchange Programme, Copy That

#### Forever Alone · `ForeverAlone`
- **Cost** 13 (pricing model since 8 December; was 8) · **Scores** +1 Cash
- **Effect · Table for One:** +1 Cash per empty seat when scored, and +10 Cash more if only Lurkers are left in
  chat (since 8 December; before, +10 only when alone, otherwise the per-seat Cash).
- **Communities:** Millennials, Lurkers
- **Sets:** Ghost Town

#### Billionaire Benefactor · `BillionaireBenefactor`
- **Cost** 12 (9 December; was 17) · **Scores** +4 Influence
- **Effect:** none (9 December: no longer a Boomer, so no Early Retirement). Old money, big Influence.
- **Communities:** Core Fanbase (again since 9 December; Boomers only on 8 December)
- **Sets:** Going Live

#### Tech Admin · `TechAdmin`
- **Cost** 8 (pricing model since 8 December; was 9) · **Scores** +2 Cash
- **Action · Kick:** kick one viewer back to a random spot in the queue (it can kick itself); they can join
  again later in the same stream (since 7 December).
- **Communities:** Mods (Mods points give extra uses)
- **Sets:** Ghost Town, Exchange Programme

#### Online Journalist · `OnlineJournalist`
- **Cost** 19 (pricing model since 8 December; was 11) · **Scores** +2 Cash, +3 Influence
- **Effect · Unwanted Guests:** brings the next two viewers from the queue along when joining, who each score
  immediately (since 6 December; once more per Hype Men point since 7 December) and again with the stream. This can push chat
  over the Sub Cap. (Called Online Scandal until 10 November.)
- **Communities:** Hype Men
- **Sets:** Hype Train

#### Executive PR · `ExecutivePr`
- **Cost** 13 (pricing model since 8 December; was 15) · **Scores** +1 Cash, −1 Influence
- **Effect · No Bad Press:** +2 Cash for every viewer in chat who carries Risk (cancelled Risk still counts).
- **Action · Early Retirement** (every Boomer has it, since 18 November): the whole chat scores right now and the
  stream goes on; then this Boomer and every copy of it in chat retire (each leaves your Audience permanently and takes its seat: Sub Cap -1 each).
  With the Boomers' point (2 different Boomers in chat) the seats stay: an empty seat takes each one's place (since
  8 December; before, a Boomer could stay in chat 50% / 25% of the time).
- **Communities:** Staff, Boomers
- **Sets:** Generational Trauma

#### Gen Z with Job · `GenZWithJob`
- **Cost** 6 (pricing model since 8 December; was 12) · **Scores** nothing printed at first
- **Effect · Login Streak** (named Secure The Bag until 30 December, when it took the Binge Bunny's name for the same
  rule; since 8 December it grows Cash; Binge Bunny took the Influence growth): permanently
  gains +1 Cash every time they join chat (up to 9 Cash printed), even if the stream then fails.
- **Communities:** Gen-Z
- **Sets:** Revolving Door

#### Legacy Media Mogul · `LegacyMediaMogul` (NEW 18 November)
- **Cost** 22 (pricing model since 8 December; was 16) · **Scores** +4 Cash, +3 Influence
- **Effect:** bought a channel to stay relevant. No extra effect: its numbers are the point, and its Early Retirement
  cashes them out twice.
- **Action · Early Retirement** (every Boomer has it, since 18 November): the whole chat scores right now and the
  stream goes on; then this Boomer and every copy of it in chat retire (each leaves your Audience permanently and takes its seat: Sub Cap -1 each).
  With the Boomers' point (2 different Boomers in chat) the seats stay: an empty seat takes each one's place (since
  8 December; before, a Boomer could stay in chat 50% / 25% of the time).
- **Communities:** Boomers
- **Sets:** Generational Trauma

#### Burner Account · `BurnerAccount` (NEW 5 December)
- **Cost** 10 (9 December; was 3) · **Scores** +1 Cash · **Risk** 1
- **Action · Burn It:** you bank **+10 Influence** straight away (9 December: a fixed amount,
  GameRules.BurnerAccountInfluence; before, its price), then the card leaves your Audience **permanently** (it doesn't go
  back to the shop). Used from chat during a stream: it leaves chat at once (its Risk goes with it and it doesn't
  score). Asks first. Can't take your Audience below 5 viewers (like Remove a Viewer).
- **Communities:** Troll Army, Lurkers
- **Sets:** Exchange Programme

#### Clip Reuploader · `ClipReuploader` (NEW 6 December)
- **Cost** 13 (9 December; was 8) · **Scores** +2 Cash · **Risk** 1
- **Action · Copy Paste** (every Copy Pasta viewer has it, from the community): see Copy Pasta in section 4. It turns
  into another viewer in chat for this stream, or permanently while Copy Pasta has its point (a Trophy viewer too, since
  9 December).
- **Communities:** Copy Pasta
- **Sets:** Copy That

#### Parody Account · `ParodyAccount` (NEW 6 December)
- **Cost** 17 (9 December; was 12) · **Scores** +1 Cash, +2 Influence · **Risk** 1
- **Action · Copy Paste** (every Copy Pasta viewer has it): as the Clip Reuploader.
- **Communities:** Copy Pasta
- **Sets:** Copy That
- *Prices:* the Copy Pasta cards cost more since 9 December because a permanent copy can now be a Trophy viewer.

### 3.3 Trophy viewers

Four of these in one stream that gets scored wins the season. There's no copy limit, and the shop never runs out of
them.

#### Big Boomer · `BigBoomer`
- **Cost** 32 (pricing model since 8 December; was 29) · **Scores** +1 Influence · **Risk** 1
- **Effect · Opinion Express:** adds 1 Risk.
- **Action · Early Retirement** (every Boomer has it, since 18 November): the whole chat scores right now and the
  stream goes on; then this Boomer and every copy of it in chat retire (each leaves your Audience permanently and takes its seat: Sub Cap -1 each).
  With the Boomers' point (2 different Boomers in chat) the seats stay: an empty seat takes each one's place (since
  8 December; before, a Boomer could stay in chat 50% / 25% of the time).
- **Communities:** Boomers
- **Sets:** Generational Trauma

#### Clippo The Clanker · `ClippoTheClanker`
- **Cost** 28 (pricing model since 8 December; was 25) · **Scores** −2 Cash, −1 Influence
- **Effect · Market Collapse:** costs 1 Influence and 2 Cash when scored.
- **Action · Early Retirement** (a Boomer since 19 November): the whole chat scores right now and the
  stream goes on; then this Boomer and every copy of it in chat retire (each leaves your Audience permanently and takes its seat: Sub Cap -1 each).
  With the Boomers' point (2 different Boomers in chat) the seats stay: an empty seat takes each one's place (since
  8 December; before, a Boomer could stay in chat 50% / 25% of the time).
- **Communities:** Staff, Boomers (Boomers since 19 November)
- **Sets:** Corporate Synergy

#### Bigger Star · `BiggerStar`
- **Cost** 33 (pricing model since 8 December; was 35) · **Scores** nothing
- **Effect · Viral Moment:** brings the next viewer from the queue along when joining, who scores immediately (since 6
  December; once more per Hype Men point since 7 December) and again with the stream.
- **Communities:** Hype Men
- **Sets:** Hype Train, Copy That

#### Precocious Youth · `PrecociousYouth`
- **Cost** 30 (pricing model since 8 December; was 35) · **Scores** nothing
- **Effect:** none.
- **Communities:** Gen-Z
- **Sets:** Revolving Door, Exchange Programme, Copy That, Tutorial

#### Internet Starpower · `InternetStarpower`
- **Cost** 36 (pricing model since 8 December; was 45) · **Scores** nothing · **Risk** cancels 1
- **Effect · Safe-House:** cancels 1 Risk while in chat.
- **Communities:** Millennials (since 8 December)
- **Sets:** Going Live, Birds of a Feather, Ghost Town, Exchange Programme, Copy That

#### Platform Owner · `PlatformOwner`
- **Cost** 43 (pricing model since 8 December; was 45) · **Scores** +3 Influence
- **Action · Kick:** kick one viewer back to a random spot in the queue (it can kick itself); they can join
  again later in the same stream (since 7 December).
- **Communities:** Mods (Mods points give extra uses; no longer a Boomer since 18 November, it has its own action)
- **Sets:** Ghost Town

#### Mainstream Celebrity · `MainstreamCelebrity`
- **Cost** 41 (pricing model since 8 December; was 54) · **Scores** +4 Cash, +1 Influence
- **Effect · Mass Appeal:** no extra effect.
- **Communities:** Millennials (since 8 December; it was a Boomer)
- **Sets:** Birds of a Feather

#### Senior Marketing Manager · `SeniorMarketingManager`
- **Cost** 38 (pricing model since 8 December; was 50) · **Scores** +5 Cash, −1 Influence
- **Effect · Product Placement:** no extra effect.
- **Communities:** Staff, Millennials
- **Sets:** Generational Trauma, Exchange Programme, Corporate Synergy

#### Evangelist · `Evangelist`
- **Cost** 38 (9 December; was 35) · **Scores** nothing
- **Action · Shoutout:** choose any viewer in the queue to join chat, even another Trophy viewer; they score immediately
  (since 6 December, as a Hype Man's guest; once more per Hype Men point since 7 December) and again with the stream.
  It needs a free seat (until 7 December a Hype Men spare seat also counted).
- **Communities:** Hype Men
- **Sets:** Hype Train, Revolving Door

### 3.4 Risky variants (new on 18 November)

Each one copies an existing card that has no Risk. It has a new name, **Risk 1** and costs **3 less**, and it keeps the
original's stats, rules (effect or action) and communities (exception since 7 December: the **Data Broker** has no
Staff and no −1 Influence, unlike its Social Media Manager). In code, `GuestCatalog.VariantOf` names the original
and the engine runs the variant's rule as that card's (its own printed stats and communities count). A variant shows its original's art until you give it its own in the
Game Database. It isn't in any preset set yet: it shows up in **Open Lobby** and can come up in **Random Mix**.

#### Bunker Billionaire · `BunkerBillionaire`
- **Variant of** Billionaire Isolationist
- **Cost** 7 (pricing model since 8 December; also 7 before) · **Scores** +1 Cash · **Risk** 1
- **Effect · You Shall Not Watch!:** +1 Cash for every empty seat in chat when scored.
- **Action · Early Retirement** (every Boomer has it, since 18 November): the whole chat scores right now and the
  stream goes on; then this Boomer and every copy of it in chat retire (each leaves your Audience permanently and takes its seat: Sub Cap -1 each).
  With the Boomers' point (2 different Boomers in chat) the seats stay: an empty seat takes each one's place (since
  8 December; before, a Boomer could stay in chat 50% / 25% of the time).
- **Communities:** Boomers, Lurkers (left the Core Fanbase on 8 December)
- **Sets:** none (Random Mix, Open Lobby and the custom set only)

#### Terminally Online · `TerminallyOnline`
- **Variant of** Forever Alone
- **Cost** 12 (pricing model since 8 December; was 5) · **Scores** +1 Cash · **Risk** 1
- **Effect · Never Logs Off** (since 8 December): +2 Cash per empty seat when scored, and +15 Cash more if only
  Lurkers are left in chat. **Can't be removed:** no kick of any kind, no Remove a Viewer, no Temporary Ban (the
  pickers show it greyed out). If the only viewers that could be banned are ones like it, there's no Temporary Ban.
- **Communities:** Millennials, Lurkers
- **Sets:** Ghost Town

#### Power-Tripping Mod · `PowerTrippingMod`
- **Variant of** Tech Admin
- **Cost** 2 (pricing model since 8 December; was 6) · **Scores** +2 Cash · **Risk** 1
- **Action · Kick:** kick one viewer back to a random spot in the queue (it can kick itself, taking its Risk out
  of chat with it). Since 7 December the kicked viewer can join again later in the same stream, Risk and all.
- **Communities:** Mods (Mods points give extra uses)
- **Sets:** none (Random Mix, Open Lobby and the custom set only)

#### Data Broker · `DataBroker`
- **Variant of** Social Media Manager (since 7 December it no longer matches it exactly: no Staff, no −1 Influence)
- **Cost** 3 (pricing model since 8 December; was 5) · **Scores** +3 Cash · **Risk** 1 (the −1 Influence was removed on 7 December)
- **Action · Peek:** look at the next viewer in the queue, then let them in or send them back to a random spot in
  the queue (since 7 December; before, they sat out the rest of the stream).
- **Communities:** Voyeurs (Voyeurs points give extra uses). It left the Staff on 7 December.
- **Sets:** Birds of a Feather

#### Tabloid Reporter · `TabloidReporter`
- **Variant of** Online Journalist
- **Cost** 13 (pricing model since 8 December; was 8) · **Scores** +2 Cash, +3 Influence · **Risk** 1
- **Effect · Unwanted Guests:** brings the next two viewers from the queue along when joining, who each score
  immediately (since 6 December; once more per Hype Men point since 7 December) and again with the stream. This can push chat
  over the Sub Cap.
- **Communities:** Hype Men
- **Sets:** Hype Train

### 3.5 Special event cards (NEW 26 November)

These two are never sold: no shop, set, Random Mix, Open Lobby or Endless offer has them. The only way to get one is
to win it at the **hidden auction**, a special event of competitive multiplayer (online Take Turns, Free For All and
2v2, and Couch Competitive; never single player or co-op):

- **When:** once a match, and only after someone has bought a Trophy viewer. From then on each shop has a **10%**
  chance to open it (Take Turns and Couch: the shop of the player whose stream just ended; Free For All and 2v2: the
  shop everyone opens together).
- **The reward** (one of four, at random): the **Angel Investor**, the **Internet Darling**, **+2 Risk for everyone
  else** (every other player's next 2 streams start with +2 Risk, never enough to start deplatformed), or **+2 Shield
  for you** (your next 2 streams start with 2 Risk cancelled).
- **Bidding:** everyone sees the reward and bids Cash in secret (online 45 seconds; a team bids once; Couch passes
  the controls between the two bids). The shop and its timer wait until everyone has bid.
- **Result:** the highest bid wins and pays; everyone else keeps their Cash. A tie is a coin toss. A bid of 0 is a
  pass: if nobody bids, nobody wins. The bids are shown to everyone afterwards.
- Rules in code: `Core/SpecialEvents.cs` (chance, amounts, streams) and `PartyEngine.AwardAuction`.

#### Angel Investor · `AngelInvestor`
- **Cost** won at the auction · **Scores** +6 Cash, +1 Influence · **Risk** cancels 1 (a Shield badge, like Normie)
- **Communities:** none
- **Sets:** none (the hidden auction only)

#### Internet Darling · `InternetDarling`
- **Cost** won at the auction · **Scores** +1 Cash, +8 Influence
- **Communities:** none
- **Sets:** none (the hidden auction only)

---

## 4. Communities (12 in the game)

**Points:** the number of different members in chat, minus 1, up to the cap.

The member lists are worked out from the viewer blocks above. To move a viewer, edit its block; you don't need to
update both places.

**16 November:** the old Gatekeepers rule (extra removal uses) is now the **Mods**, and **Gatekeepers** are the random
kickers. The Mods' own old rule (a chance to cancel 1 Risk next stream) is gone.

### Core Fanbase · `CoreFanbase`
- **Rule:** each point gives every Core Fanbase viewer a **10% chance to score twice** when the stream ends. A viewer
  who scores twice plays its scoring animation twice. It also applies to a Boomer's Early Retirement scoring.
- **Cap:** 5 points (50%; 6 different Core Fanbase viewers in chat). It was 3 points (30%) until 18 November.
- **Members (13):** Loyal Fan, Fish, Whale, Ineffective Troll, Normie, Influential Isolationist, Billionaire
  Isolationist, Promo Code User, Binge Bunny, Die Hard Fan, Billionaire Benefactor (since 18 November; a Boomer on 8
  December only), Bunker Billionaire, Power User (since 26 November).

### Staff · `Staff`
- **Rule:** each point adds **+1 Influence** and **+1 Cash** when the stream is scored (the Cash since the small changes). It's
  a flat reward, and it flies from the Staff chip in Community Beats.
- **Cap:** 3 points (+3 Influence and +3 Cash).
- **Members (12):** Producer, Chat Admin, Cybersecurity Engineer, Junior PR Manager, Marketing Manager, Account
  Manager, PR Manager, Chat Arbitrator, Social Media Manager, Executive PR, Clippo The Clanker, Senior Marketing
  Manager. (The Data Broker left on 7 December.)
- **The salary trade (the Corporate Synergy level):** nearly every Staff card scores −1 Influence. Four different Staff
  in chat cost 4 Influence a stream and the maxed community pays back +3 Influence and +3 Cash, so the department
  roughly pays for itself; the level's third star asks you never to run short of Influence.

### Boomers · `Boomer`
- **Rule (18 November):** every Boomer has the action **Early Retirement** (unless it has an action of its own). When
  used, **the whole chat scores right now**, as if the stream ended: every viewer's Cash and Influence with the
  community rolls (Core Fanbase scoring twice), then Staff, Troll Army and Lurkers. It's banked at once (fees too) and
  plays the scoring animation; **the stream goes on** and scores again when it ends. Trophies, the stream's pot,
  investments, Double or Nothing and Checkout Codes wait for the real end.
- **Retirement (8 December):** then the Boomer **always retires: it leaves your Audience permanently**. (From 18 November
  to 8 December the points gave it a 50% / 25% chance to stay.) The game asks first, with the numbers.
- **Its seat (19 November, changed 8 December):** without the Boomers' point, a Boomer that retires takes its seat with
  it: its owner's Sub Cap drops by 1 permanently (never below 1). **With the point** (2 different Boomers in chat when the
  action is used), the seat stays: the Boomer and its seat leave the chat, the chat closes up, and a new empty seat
  pops in at the end. The confirm dialog, toast, log, stream summary and Community Beats chip ("Seat stays" /
  "-1 seat") say which. Buying a lost seat back is a normal Sub Cap upgrade at the next price.
- **Every copy goes (19 November):** when the Boomer retires, every other copy of the **exact same card** in chat retires
  with it, each taking its seat (or leaving an empty one with the point) and each leaving a Millennial an inheritance.
  Other Boomers stay, and so does a risky variant of the card (it's a different card). The chat still scores only once.
  In a team, copies on both sides go, each seat from its own side. Copies in the queue or not drawn this stream stay
  in your Audience.
- **Cap (8 December):** 1 point: the community is on or off. It was 2 points (3 different Boomers).
- **Gone:** the levels (2 and 4 Boomers), the shop discount on Sub Cap upgrades and the streamer's active, and the 10%
  chance to retire after every scored stream.
- **Who has the action:** a card's own action wins. So the Boomers with an action of their own left the Boomers on 18
  November, and Platform Owner stayed a Mod. Billionaire Benefactor was a Boomer on 8 December only; since 9 December
  it's Core Fanbase again, with no action. A card you make a Boomer in the Game Database gets Early Retirement if it
  has no action of its own.
- **Members (7, since 9 December):** Billionaire Isolationist, Bunker Billionaire, Boomer Troll, Executive PR, Legacy
  Media Mogul, Clippo The Clanker, Big Boomer. Paid Sponsorship, Mildly Risky Collaborator, Master of Currency and
  Mainstream Celebrity left on 8 December, the Billionaire Benefactor on 9 December.

### Millennials · `Millennial`
- **Rule:** each time a Boomer retires, a random Millennial you own **permanently earns +1 Cash**, and **+1 Cash and
  +1 Influence more per point** (Influence since 8 December; before, only +1 Cash per point).
- **Cap:** 2 points (+3 Cash +2 Influence; 3 different Millennials in chat when the Boomer retires). You need a
  Millennial in your Audience; it doesn't have to be in chat. Printed values stop growing at 9.
- **Members (8, since 8 December):** Crypto Bro, Dancing Jen, Highly Risky Collaborator, Forever Alone, Terminally
  Online, Senior Marketing Manager, Internet Starpower (joined), Mainstream Celebrity (joined). Doomer left for Gen-Z.

### Gen-Z · `GenZ`
- **Rule:** when the stream is scored, each Gen-Z viewer in chat **permanently gains +1 Cash or +1 Influence** (at
  random), once per point. Since 8 December this happens **before** the chat scores, so the growth already counts in
  that stream (it used to come after).
- **Cap:** 2 points. Printed values stop growing at 9.
- **Members (6, since 8 December):** Junior PR Manager, Gen Z with Job, Precocious Youth, Affiliate (joined), Doomer
  (joined), Binge Bunny (joined).

### Mods · `Mods`
- **Rule:** each point gives **one more use of a Mod's removal action** this stream. The extra uses are shared between
  all Mods in chat. (This was the Gatekeepers' rule until 16 November.)
- **Kicks (7 December):** a Mod's kick sends the viewer back to a **random spot in the queue**, so it can join again
  later in the same stream (until then it was out for the rest of the stream). The difference from the Gatekeepers:
  Mods choose who goes; Gatekeepers send random viewers.
- **Which actions count:** Kick (Chat Admin, Tech Admin, Platform Owner, Power-Tripping Mod), Bot Removal (and sending
  viewers back, if a Mod ever has that action).
- **Cap:** none.
- **Members (5):** Chat Admin, Bot Detector, Tech Admin, Platform Owner, Power-Tripping Mod.

### Gatekeepers · `Gatekeepers`
- **Rule:** a Gatekeeper's action sends **random** other viewers in chat back to the queue (Mods pick who to kick;
  Gatekeepers don't): **3** at 0 points, **6** at 1 point, **everyone else** at 2 points. It never sends itself.
- **Which actions count:** Damage Control (PR Manager). Distraught Cat has no action: it adds to the points and gains
  from every viewer who leaves.
- **Cap:** 2 points.
- **Members (2):** PR Manager, Distraught Cat. *Two members means 1 point at most (6 viewers).*

### Hype Men · `HypeMen`
- **Rule (7 December):** every viewer **a Hype Man brings in** scores **immediately, once plus once more per point**
  (1 point = twice, 2 = three times, 3 = four times). Those arrival scores are banked straight away, so they're kept
  even if the stream then fails. The guest also scores normally when the stream is scored.
- **What counts as "brought in by a Hype Man":** the viewers Marketing Manager (since 26 November), Online Journalist,
  Tabloid Reporter and Bigger Star bring along, the viewer Generous Donator brings in, and the viewer the Evangelist's
  or (since 9 December, second batch) the Producer's Shoutout fetches. Since 30 December any viewer a Hype Man brings
  into chat scores this way, whichever way it comes in (`PartyEngine.BringIn`), and every Hype Man's description says
  so: "They score (1) time immediately", the bracket showing the number right now for a Hype Man in chat
  (`card.hype_scores`, the `{hype}` placeholder; a card you take out of the Hype Men in the Game Database drops the line). Every viewer that brings others in as it joins is a Hype Man (26 November;
  `GuestCatalog.BringsOnJoin`, Game Database communities revision 11 adds it to your edits once).
- **Details:** a guest who isn't still in chat once its own arrival is over (it crashed the server, for example)
  doesn't score. The number of arrival scorings is read when the guest arrives, so a Hype Man who joins and lifts the
  points scores its own guests at the new level. `PartyEngine.ScoreBroughtIn` / `HypeArrivalScorings`,
  `Communities.HypeArrivalScorings`; it follows the Hype Men membership in the Game Database. The Community Beats
  chip shows "x2", "x3" or "x4".
- **Cap:** 3 points (4 different Hype Men in chat), so up to 4 arrival scorings.
- **Members (7):** Marketing Manager (since 26 November), Generous Donator, Online Journalist, Bigger Star, Evangelist,
  Tabloid Reporter, Producer (since 9 December, second batch; Game Database communities revision 15 adds it to your
  edits once).
- **Old rules:** from 16 November to 7 December each point gave one **spare seat past the Sub Cap** (2 at most) that
  only a Hype Man's guest could take, shown as a grey dotted seat; the Evangelist could fetch into one. Removed on 7
  December (`GuestInstance.HypeSeat` stays in the save format but is never set). On 6 December the guests started
  scoring once on arrival.

### Lurkers · `Lurkers` (new on 18 November)
- **Rule:** when the stream is scored, each point earns **+1 Cash and +1 Influence for every empty seat** in chat
  (Influence since 8 December; the same empty seats the Isolationists count; both halves of a team chat). It flies
  from the Lurkers chip in Community Beats.
- **Example:** Sub Cap 8, 5 viewers in chat (3 empty seats), 3 different Lurkers among them (2 points): +6 Cash +6
  Influence.
- **Cap:** 2 points (+2 Cash +2 Influence per empty seat).
- **Members (7):** Influential Isolationist, Billionaire Isolationist, Risky Orbiter, Forever Alone, Bunker
  Billionaire, Terminally Online, Burner Account.

### Troll Army · `Trolls`
- **Rule (8 December):** a scored stream earns **+X Cash and +X Influence for every point of Risk** in it, where X is
  the community's points. Cancelled Risk counts too. It flies from the Troll Army chip. Deplatformed streams aren't
  scored, so they get nothing. (Before 8 December: a flat +2 Cash per Risk from the first point.)
- **Cap:** 5 points (6 different Troll Army viewers in chat): +5 Cash +5 Influence per Risk.
- **Members (12, since 8 December):** Ineffective Troll, Ban Speedrunner, Paid Sponsorship (joined), Burner Account,
  Hate-Watcher, Influential Troll, Mildly Risky Collaborator (joined), Highly Risky Collaborator (joined), Risky Orbiter
  (joined), Doomer, Boomer Troll, Master of Currency.

### Voyeurs · `Voyeurs`
- **Rule:** each point gives **one more use of a Voyeur's peek action** this stream (shared): Peek (Cybersecurity Engineer,
  Social Media Manager, Data Broker).
- **Deny (7 December):** a Voyeur's Deny sends the peeked viewer back to a **random spot in the queue**, so they can
  join again later in the same stream, like a Mod's kick. It used to keep them out for the rest of the stream.
- **Cap:** 1 point.
- **Members (3):** Cybersecurity Engineer, Social Media Manager, Data Broker.

### Copy Pasta · `CopyPasta` (NEW 6 December)
- **Rule:** every Copy Pasta viewer has the action **Copy Paste**: pick another viewer in chat and the Copy Pasta card
  **turns into that viewer** for this stream. It scores, acts (its new action is ready to use straight away) and counts
  for communities as that viewer, carries that viewer's Risk, and **stops being Copy Pasta**. It turns back when it
  leaves chat or the stream ends.
- **With its point (2 different Copy Pasta viewers in chat):** the copy is **permanent**: the card stays that viewer in
  every later stream (the game asks first). Because the copier stops counting for Copy Pasta, the community drops back
  to 0 points at once, so **only one of the two** can copy permanently; the other copies for this stream only (unless a
  third different Copy Pasta viewer keeps the point). Decided while the copier still counts.
- **Trophy viewers (9 December):** can be copied, and with the point the copy is **permanent** like any other
  (`Communities.CopyPastaKeepsTrophies = true`): two Copy Pasta cards can mint a permanent Trophy viewer. From 6 to 8
  December a Trophy copy always lasted one stream. The Copy Pasta cards' prices went up to match.
- **Can't copy:** another Copy Pasta viewer, a viewer it already is, a viewer wider than one seat, or a temporary token.
  A temporary card (a token) never copies permanently.
- **Under the hood:** a copy permanently is `GuestInstance.Mimic` (the card's bought `Type` stays, so the shop's stock and
  "gone permanently" are right); a copy for this stream is the same `Disguise` the Rickroll uses. A permanent copy's card
  shows a small **copy badge** (UI Skin > Copy Pasta copy badge, `IconCopied`), and its hover pop-up names what it was
  bought as.
- **Cap:** 1 point.
- **Members (2):** Parody Account, Clip Reuploader.

**No community:** Affiliate, Degen Dog, Internet Starpower.

### Retired communities (in the code, nobody belongs to them)

These left the game on 10 November (the first six) or in V5 (the rest). Their rules are kept so they can come back:
give a viewer one of them and say so. "Put-aside members" are viewers from section 7 that still carry the tag. The
Mods are back in the game (section 4) with a new rule; their old rule is kept below.

#### Content · `Content` (retired 10 November)
- **Rule:** each point gave **every viewer outside the Core Fanbase**, not only Content viewers, a **30% chance to
  score twice**.
- **Cap:** 3 points (90%).
- **Put-aside members:** Pepe, This Is Fine Dog, Wojak, Grumpy Cat, Nyan Cat, Pop Cat, Big Chungus, Hide the Pain
  Harold, Success Kid, Bad Luck Brian, Tung Tung Tung Sahur, Tralalero Tralala, Ballerina Cappuccina, Distracted
  Boyfriend, Drakeposting, Side Eye Chloe, Roll Safe, Dancing Baby.

#### The Mods' old rule (retired 10 November; the Mods came back with a new rule on 16 November)
- **Rule:** when the stream was scored, each point gave a **10% chance your next stream starts with 1 Risk
  cancelled**.
- **Cap:** 2 points (20%).

#### Hype Men's old rule (replaced 16 November)
- **Rule:** if the server went down, each point gave a **10% chance the stream still scored** (20% at 2 points).

#### Full Stream · `FullStream` (retired 10 November)
- **Rule:** bonuses that need a full chat counted chat as full with **up to 1 empty seat per point**.
- **Cap:** 3 points.

#### Marketers · `Marketers` (retired 10 November)
- **Rule:** each point gave **one more use of a Marketer's recruit action** this stream (shared).
- **Cap:** 3 points.

#### Shop Control · `ShopControl` (retired 10 November)
- **Rule:** when the stream was scored, each point made **your first recruit in the next shop cost 1 Cash less**.
- **Cap:** 5 points.

#### Saboteurs · `Saboteurs` (retired 10 November, multiplayer)
- **Rule:** when the stream was scored, each point made **every rival's first recruit in their next shop cost 1 Cash
  more**.
- **Cap:** 5 points.

#### Techspertise · `Techspertise` (retired)
- **Rule:** if the server goes down, the stream may still score: **20% / 40% / 50%** at 1 / 2 / 3 points.
- **Cap:** 3 points.
- **Put-aside members:** NPC Wojak, Keyboard Cat, Bongo Cat.

#### Finance Bros · `FinanceBros` (retired)
- **Rule:** each point gives every viewer a **10% chance to score its Influence twice**.
- **Cap:** 9 points (90%).
- **Put-aside members:** Gigachad, Stonks Guy, Sigma Male, Confused Math Lady.

#### Doomsdayers · `Doomsdayers` (retired, multiplayer)
- **Rule:** after your scored stream, each point gives every viewer in your rivals' next stream a **4% chance to score
  nothing**.
- **Cap:** 5 points (20%).
- **Put-aside members:** none.

#### Zoomer · `Zoomer` (retired; Gen-Z replaced it)
- **Rule:** when the stream is scored, two separate rolls, each **20% per point**: one for **+6 Cash**, one for
  **−3 Influence**.
- **Cap:** 4 points (80%).
- **Put-aside members:** Gigachad, Cheems, Chad vs Virgin, Bongo Cat, Pop Cat, Big Chungus, Ugandan Knuckles,
  Tung Tung Tung Sahur, Tralalero Tralala, Bombardiro Crocodilo, Ballerina Cappuccina, Skibidi Toilet, Sigma Male,
  Side Eye Chloe.

#### Armchair Activists · `ArmchairActivists` (retired)
- **Rule:** each point gives every Armchair Activist in chat a **10% chance to score nothing**. Other viewers aren't
  affected.
- **Cap:** 5 points (50%).
- **Put-aside members:** NPC Wojak, Karen, Roll Safe.

#### Clout · `Clout` (retired community; it has nothing to do with the resource that was called Clout, now Cash)
- **Rule:** each viewer outside the Core Fanbase has a **10% chance per point to bring +1 Cash more** every time it
  scores.
- **Cap:** 4 points (40%).
- **Put-aside members:** none.

#### Memetics Division · `MemeticsDivision` (retired)
- **Rule:** each point gives a **1% chance that the whole stream scores a second time**: every viewer and every
  community reward, rolled again.
- **Cap:** 10 points (10%).
- **Put-aside members:** none (Degen Dog came back without it).

#### Bots · `Bots` (retired, multiplayer)
- **Rule:** when your stream is scored, each Bots viewer in chat has a **10% chance per point to send a Bot** into the
  next player's next stream. A Bot takes a seat and earns nothing.
- **Cap:** 4 points (40%).
- **Put-aside members:** none.

---

## 5. Character sets

**The Puzzles sets (9 December, the puzzle rework; Corporate Synergy added later that day).** The character sets are the Puzzles map's levels, in its
order, each built around one idea; every one sells Loyal Fan and Fish (Exchange Programme leaves the Loyal Fan out)
and has at least one Trophy viewer. **Clickbait Roulette (1), Brand Deal Wishlist (2), Monetization Meeting (3) and
Algorithm Magic (4) are gone**: their ids aren't reused, so their old saves and cleared marks don't count for the new
levels. Each level's star goals are in `PuzzleLibrary.Defaults` (see PuzzleRework_Guide.md).

| Level | Set (id) | Idea | Viewers in the shop (plus Loyal Fan and Fish) | Trophy viewers |
|---|---|---|---|---|
| 1 | **Going Live** (0) | A starter: no actions, a little Risk, good resources | Mildly Risky Collaborator, Whale, Billionaire Benefactor, Die Hard Fan | Internet Starpower |
| 2 | **Hype Train** (9) | Hype Men and Server Down | Generous Donator, Normie, Tabloid Reporter, Online Journalist | Bigger Star, Evangelist |
| 3 | **Birds of a Feather** (10) | Group scoring, with peekers to line the group up | Data Broker, Crypto Bro, Cybersecurity Engineer, Social Media Manager, Dancing Jen, Normie | Internet Starpower, Mainstream Celebrity |
| 4 | **Revolving Door** (11) | Gen-Z cards that grow on every entrance; the Gatekeepers send them round again (no Mods since 9 December, second batch) | Normie, Distraught Cat, Gen Z with Job, Junior PR Manager, PR Manager, Doomer, Binge Bunny, Affiliate | Precocious Youth, Evangelist |
| 5 | **Generational Trauma** (12) | Boomers retire early, Millennials inherit | Crypto Bro, Highly Risky Collaborator, Normie, Billionaire Isolationist, Boomer Troll, Executive PR, Legacy Media Mogul | Big Boomer, Senior Marketing Manager |
| 6 | **Ghost Town** (13) | Lurkers-only streams, Mods to empty the chat | Chat Admin, Hate-Watcher, Bot Detector, Whale, Normie, Tech Admin, Forever Alone, Terminally Online | Platform Owner, Internet Starpower |
| 7 | **Exchange Programme** (14) | Influence is scarce (no Loyal Fan on sale); the Burner Account turns Cash into it | Degen Dog, Whale, Normie, Dancing Jen, Tech Admin, Burner Account (**no Loyal Fan**) | Precocious Youth, Internet Starpower, Senior Marketing Manager |
| 8 | **Corporate Synergy** (16, new 9 December, second batch) | Staff salaries (−1 Influence each) against the Staff community's bonus; two Staff Hype Men | Producer, Chat Admin, Junior PR Manager, Marketing Manager, Account Manager, Chat Arbitrator, Influential Troll | Clippo The Clanker, Senior Marketing Manager |
| 9 | **Copy That** (15) | Copy Pasta, permanent Trophy copies | Normie, Whale, Clip Reuploader, Die Hard Fan, Parody Account | Precocious Youth, Bigger Star, Internet Starpower |
| 10 (bonus) | **Random Mix** (5) | Unchanged | see below | 3 random |

**Communities per new set** (the most each can reach with the set's viewers, the starting Audience included):

| Set | Strong communities |
|---|---|
| Going Live | Core Fanbase (5 points), Troll Army (1) |
| Hype Train | Hype Men (3: guests score 4 times on arrival), Core Fanbase (3) |
| Birds of a Feather | Millennials (3), Voyeurs (2), Core Fanbase (3), Staff (1) |
| Revolving Door | Gen-Z (3), Core Fanbase (4), Gatekeepers (1), Staff (1), Troll Army (1) |
| Generational Trauma | Boomers (on), Millennials (2), Troll Army (2), Staff (1) |
| Ghost Town | Mods (3), Core Fanbase (4), Millennials (2), Lurkers (1) |
| Exchange Programme | Core Fanbase (3), Millennials (2), Troll Army (1) |
| Corporate Synergy | Staff (3), Core Fanbase (2), Hype Men (1), Troll Army (1) |
| Copy That | Core Fanbase (5), Copy Pasta (1) |

Viewers in no set any more (Open Lobby, Random Mix and the custom set only; since Corporate Synergy, 9 December second
batch): Ban Speedrunner, Paid Sponsorship, Influential Isolationist, Promo Code User, Power User, Risky Orbiter, Master
of Currency, Bunker Billionaire and Power-Tripping Mod.

**How shops work:**
- **Every shop** sells **Loyal Fan and Fish**, on top of what's listed (Random Mix included; Exchange Programme sells
  no Loyal Fan).
- **Preset sets:** each one's shop sells the viewers listed.
- **Random Mix:** sells Loyal Fan, Fish, 13 random regular viewers (at least 3 of them carrying Risk) and 3 random
  Trophy viewers, picked again every season. Until 18 November it was 12 regular viewers with no Risk rule.
  - **Sales** (29 December): in half of all Random Mix games, some of the set's own picks are on sale for the whole
    game, 30% off (rounded down, at least 1 Cash off). Out of 100 games: 50 have no sale, 39 have one card on sale, 10
    have two and 1 has three. Trophy viewers can be on sale; Loyal Fan, Fish and 1-Cash cards never are. Every player in a
    match gets the same sale (`ShopDiscounts.cs`, `PartyEngine.ShopPrice`).
- **Open Lobby:** sells every buyable viewer.
- **Custom Set** (7, added 29 November): sells the viewers the player picks in the Custom Set pop-up (any buyable viewers,
  at least one Trophy viewer; Loyal Fan and Fish are always in). The last set used is saved between runs. In a lobby the
  host picks it and the others see it. Like Open Lobby, it doesn't count toward progress. Rules: `Core/CustomSet.cs`.

**The tutorial's set, and the sets before 9 December** (Going Live's old list and the four retired sets are kept
for reference; the history notes below are about them):

| Set | Viewers in the shop (plus Loyal Fan and Fish) | Trophy viewers |
|---|---|---|
| **Going Live** (0) | Producer, Chat Admin, Normie, Junior PR Manager, Paid Sponsorship, Mildly Risky Collaborator, Marketing Manager, Promo Code User, Dancing Jen, Billionaire Benefactor, Influential Troll, Whale, **Data Broker** | Precocious Youth |
| **Clickbait Roulette** (1) | Risky Orbiter, Die Hard Fan, Social Media Manager, Junior PR Manager, Cybersecurity Engineer, Master of Currency, Gen Z with Job, Boomer Troll, Highly Risky Collaborator, Hate-Watcher, Influential Troll, Doomer, **Tabloid Reporter**, **Power User** | Mainstream Celebrity, Bigger Star |
| **Brand Deal Wishlist** (2) | Mildly Risky Collaborator, Affiliate, Chat Arbitrator, PR Manager, Crypto Bro, Binge Bunny, Online Journalist, Executive PR, Normie, Generous Donator, Boomer Troll, Degen Dog, **Paid Sponsorship**, **Power User**, **Parody Account**, **Clip Reuploader** | Evangelist, Big Boomer |
| **Monetization Meeting** (3) | Social Media Manager, PR Manager, Chat Admin, Affiliate, Crypto Bro, Cybersecurity Engineer, Die Hard Fan, Account Manager, Paid Sponsorship, Highly Risky Collaborator, Billionaire Isolationist, Whale, **Mildly Risky Collaborator**, **Ban Speedrunner**, **Burner Account** | Clippo The Clanker, Senior Marketing Manager |
| **Algorithm Magic** (4) | Billionaire Benefactor, Online Journalist, Generous Donator, Bot Detector, Influential Isolationist, Billionaire Isolationist, PR Manager, Die Hard Fan, Chat Admin, Tech Admin, Distraught Cat, Forever Alone, **Risky Orbiter**, **Ban Speedrunner**, **Burner Account**, **Parody Account**, **Clip Reuploader** | Platform Owner, Internet Starpower |
| *Tutorial* (8, hidden) | Chat Admin, Normie, Die Hard Fan (since 9 December; the Marketing Manager and the Online Journalist left with the Hype Men, whose pop-ups are puzzle tips now). The Puzzles tutorial's own set (not listed anywhere). Its first four streams start with fixed queues, the rest shuffled: stream 1 Fish, Loyal Fan, Fish, Ineffective Troll, Fish, Loyal Fan (exactly 5 Cash, 2 Influence, 1 Risk); stream 2 Ineffective Troll, Loyal Fan, Ineffective Troll, Ineffective Troll (ending early is locked, so it's Deplatformed: the Deplatform and Temporary Ban lesson); stream 3 Chat Admin, two Ineffective Trolls (the Chat Admin kicks one to the back of the queue), then Fish and Loyal Fans; stream 4 two Ineffective Trolls, the Normie (its Shield cancels one), then safe viewers, and its Core Fanbase scores twice for certain. The steps buy the Chat Admin (shop 1), nothing (shop 2), the Normie after the communities lesson (shop 3), then Remove a Viewer on an Ineffective Troll, Trophy viewers and the Student Discount's free Precocious Youth (shop 4). The Sub Cap stays 6 through the guided part; raising it is a pop-up afterwards. Won with **3** Trophy viewers in one stream. | Precocious Youth |

**What changed on 6 December:** the **Parody Account** and the **Clip Reuploader** (Copy Pasta) joined **Brand Deal
Wishlist** and **Algorithm Magic**, the two sets with two Trophy viewers worth copying for a stream (Evangelist / Big
Boomer, Platform Owner / Internet Starpower), and with Hype Men to bring them in. The tutorial set lost the Producer
(for the **Online Journalist**, a second Hype Man that brings two) and the Chat Admin (for the **Binge Bunny**).

**What changed on 5 December:** the **Ban Speedrunner** and the **Burner Account** joined the last two preset sets
(the latest Puzzles levels), because both turn the economy around (Remove a Viewer that pays you back in Cash, and a
card you cash out for Influence). Monetization Meeting is about money and Algorithm Magic already has the Lurkers the
Burner Account belongs to.

**What changed on 27 November:** the **Power User** joined the two sets built on permanent growth. In **Clickbait
Roulette** it grows alongside Gen Z with Job and gives a risky set a safe, steady engine; in **Brand Deal Wishlist** it
sits with the Affiliate's Checkout Codes (permanent bonuses again) and the set's strong Core Fanbase.

**What changed on 18 November, and why** (one viewer carrying Risk added to each set, in bold above). A risky variant
whose original is already in a set was left out of it: it shows the original's art until it has its own, so the two
would look the same.

| Set | In | Why |
|---|---|---|
| Going Live | Data Broker | Cheap staff for the set about staff running the room (its original, the Social Media Manager, isn't in this set). |
| Clickbait Roulette | Tabloid Reporter | Clickbait journalism; another Risk carrier for the Master of Currency to profit from. |
| Brand Deal Wishlist | Paid Sponsorship | The brand deal itself, and one more Boomer. |
| Monetization Meeting | Mildly Risky Collaborator | A third Boomer, whose log-off lets a Millennial inherit. (The Data Broker would look like the set's Social Media Manager.) |
| Algorithm Magic | Risky Orbiter | The set had no Risk at all; a fourth Lurker for the empty-seat engine. (Power-Tripping Mod would look like the set's Tech Admin.) |

**What changed on 16 November, and why:**

| Set | Out | In | Why |
|---|---|---|---|
| Going Live | Cybersecurity Engineer | Junior PR Manager | The Precocious Youth is Gen-Z now; the Junior PR Manager is its Gen-Z partner. |
| Clickbait Roulette | Tech Admin | Boomer Troll | More Troll Army and Boomers for a risky set. Tech Admin was its only Mod. |
| Brand Deal Wishlist | Tech Admin, Hate-Watcher | Generous Donator, Boomer Troll | A third Hype Man (spare seats then; extra arrival scorings since 7 December), and a fourth Boomer for level 2 (with the Big Boomer). |
| Monetization Meeting | Risky Orbiter | Billionaire Isolationist | A second Boomer for level 1, and another Boomer who can log off so a Millennial inherits. |
| Algorithm Magic | Normie, Gen Z with Job, Gatekeeper | Influential Isolationist (the old Gatekeeper), Billionaire Isolationist, PR Manager | Kicking (Mods, and the Gatekeepers with the Distraught Cat) leaves empty seats, which the Isolationists and Forever Alone profit from. |

**Communities per set** (the most each can reach with that set's viewers, Loyal Fan and Fish included; Ineffective
Trolls from the starting Audience count too):

| Set | Strong communities |
|---|---|
| Going Live | Staff, Core Fanbase, Boomers (1 point), Troll Army, Gen-Z (1 point) |
| Clickbait Roulette | Troll Army, Boomers (2 points), Millennials, Gen-Z (1 point), Voyeurs, Staff |
| Brand Deal Wishlist | Boomers (2 points), Hype Men (2 points: guests score 3 times on arrival), Staff, Core Fanbase, Troll Army |
| Monetization Meeting | Staff, Millennials, Boomers (2 points), Voyeurs, Core Fanbase |
| Algorithm Magic | Mods (3 points), Gatekeepers (1 point), Hype Men (1 point: guests score twice on arrival), Lurkers (2 points), Core Fanbase (its only Boomer is the Billionaire Isolationist since 18 November) |

---

## 6. Things you may want to decide

These are how the game behaves today. They look unintended or unfinished:

1. **Streamer actives:** Bro Jogan, IRunFast, Soft Hard Body Man (now the Black Knight) and Manim Maketh Man got first-draft actives on 15
   November (see section 2). Change them if you have better ideas.
2. **Gatekeepers** have only two members (PR Manager, Distraught Cat), so they top out at 1 point: the PR Manager
   sends 3 or 6 viewers back, never "everyone else". A third Gatekeeper would unlock that.
3. **Troll Army** only needs 1 point; more points don't add more Cash. Say so if you want it to scale with points.
4. **Staff** stops at 3 points (+3 Influence), as before. It has 13 members, so the cap is easy to reach.
5. **Distraught Cat** is a Gatekeeper but has no action. It only adds to the Gatekeepers' points (and gains from the
   PR Manager's send-back).
6. **Producer's Shoutout** can already pull Trophy viewers from the queue, the same as the Evangelist's action, which
   is described as the one that can.
7. **Die Hard Fan's "Safe-House"** (Uncancellable until 20 December) is only a name: it behaves exactly like Normie.
8. **Crypto Bro** still has an unused action name ("Rug Pull") in the strings, left from before it lost its
   action.
9. **Wealth Tax's in-game description** says "the most influential rival pays you", but the player picks the rival
   (see section 2). The description could say "a rival you pick" instead.
10. **The Mods have no icon yet.** The Gatekeepers icon stays on the Gatekeepers (the new random kickers). Give the
    Mods one in Game Database > Communities; until then they show a placeholder.
11. **The Lurkers have no icon yet** (the placeholder is two eyes peeking over a wall). Give them one in Game Database >
    Communities.
12. **The five risky variants** (section 3.4) show their original's art until you give them their own in the Game
    Database, so in chat (where names are hidden) only the Risk badge tells them apart. Three are in sets since 9
    December (Tabloid Reporter in Hype Train, Data Broker in Birds of a Feather, Terminally Online in Ghost Town); the
    others only come up in Open Lobby, Random Mix and the custom set.
13. **Ghost Town's Lurkers** are only Forever Alone and Terminally Online (1 point). A Lurkers-only stream needs the
    chat emptied of everyone else first (the Mods only send viewers back to the queue).
14. **Nine viewers are in no set** since Corporate Synergy (9 December, second batch; section 5): Ban Speedrunner, Paid
    Sponsorship, Power User, Master of Currency... They only come up in Open Lobby, Random Mix and the custom set.
15. **Trophy Boomers** (Big Boomer, Mainstream Celebrity) have Early Retirement too, so using it can cost a Trophy
    viewer permanently. The rule only took Boomers with an action of their own out of the Boomers.
16. **Exchange Programme** still gives Influence through the two starting Loyal Fans, the Troll Army (its Influence per
    Risk) and the Burner Account; only the shop's Loyal Fans are gone.
17. **The Power User** left the sets with Clickbait Roulette and Brand Deal Wishlist (9 December). It gets strong in a
    long season (the 10th copy scores +12/+12), so it's only in Random Mix, Open Lobby and custom sets now.
18. **Hidden auction: a bid of 0 is a pass**, so if nobody bids the reward goes to nobody (the rule said only that the
    highest bid wins). Say if you'd rather a 0-0 tie went to a coin toss for free.
19. **The special event cards have no community.** Give them one in Game Database > Special Event if you like.
20. **Copy Pasta and Trophy viewers (9 December):** with the point a Trophy copy is permanent, so two Copy Pasta cards
    can mint a permanent Trophy viewer (Copy That's star asks for 3 permanent copies in one stream).
    `Communities.CopyPastaKeepsTrophies` switches it back.
21. **Copy Pasta's new action is ready straight away:** a Copy Pasta card that copies a viewer with an action (a Chat
    Admin, a Boomer's Early Retirement...) can use it the same stream, as a Rickrolled viewer can. Using Copy Paste
    doesn't count as a use for cards that grow with uses (Junior PR Manager).
22. **Copy Pasta has no icon yet** (the placeholder is two overlapping pages). Give it one in Game Database >
    Communities, and the copy badge one in UI Skin > Copy Pasta copy badge.

---

## 7. Viewers put aside (in the code, not in the game)

These 36 meme viewers were taken out in V4.2 (Degen Dog, Doomer and Forever Alone came back on 10 November). They keep
their rules, art and communities. To bring one back, write **BRING BACK** under it (and change anything you like); it
then joins section 3. Some of their communities are retired; those are marked.

#### Trollface · `Trollface`
- **Cost** 9 · **Scores** nothing printed · **Risk** 1
- **Action · U Mad?:** send another viewer back to the queue (they can join again). Gains +2 Cash for every time that
  viewer has been trolled, this time included.
- **Communities:** Troll Army, Millennials

#### Pepe · `Pepe`
- **Cost** 8 · **Scores** nothing printed
- **Action · Mood Swing:** choose Happy (+3 Cash), Sad (+3 Influence) or Angry (+6 Cash and +1 Risk) for the rest of the
  stream.
- **Communities:** Content (retired), Millennials

#### Gigachad · `Gigachad`
- **Cost** 19 · **Scores** +5 Cash
- **Effect · Alpha Energy:** +3 Cash if he's the only viewer in chat with 5+ printed Cash. Each extra Gigachad gives
  every Gigachad −2 Cash.
- **Communities:** Finance Bros (retired), Zoomer (retired)

#### This Is Fine Dog · `ThisIsFineDog`
- **Cost** 12 · **Scores** +1 Cash
- **Effect · Denial:** the first time Risk would reach 3, the deplatforming is called off and all Risk is cleared. This
  copy then leaves your Audience permanently.
- **Communities:** Content (retired), Millennials

#### Wojak · `Wojak`
- **Cost** 5 · **Scores** +1 Cash
- **Effect · Shared Suffering:** +2 Cash for every other viewer who is suffering (carries Risk, has negative stats,
  is infected, zeroed or penalised), max +6.
- **Communities:** Content (retired), Millennials

#### Grumpy Cat · `GrumpyCat`
- **Cost** 9 · **Scores** +2 Cash
- **Action · Absolutely Not:** look at the next 3 viewers in the queue. Reject one for the stream and choose who joins
  next.
- **Communities:** Content (retired), Millennials

#### Nyan Cat · `NyanCat`
- **Cost** 14 · **Scores** +1 Cash
- **Effect · Rainbow Trail:** every viewer without Risk who joins after her in an unbroken row earns +1, +2, +3...
  Cash (max +6 each). A risky viewer joining breaks the chain.
- **Communities:** Content (retired), Millennials

#### Stonks Guy · `StonksGuy`
- **Cost** 8 · **Scores** +1 Influence
- **Action · Market Manipulation:** invest 2 Cash or 1 Influence. If the stream is scored you get triple back; if it
  fails, it's gone.
- **Communities:** Finance Bros (retired)

#### Cheems · `Cheems`
- **Cost** 5 · **Scores** +2 Cash
- **Effect · Don't Bonk Me:** with a Degen Dog in chat, cancels 1 Risk and both get +2 Cash. Without one, −1 Cash
  per Risk.
- **Communities:** Core Fanbase, Zoomer (retired)

#### Chad vs Virgin · `ChadVsVirgin`
- **Cost** 10 · **Scores** +2 Cash
- **Action · Know Your Place:** compare printed Cash with another viewer. If theirs is lower, they permanently give
  Chad 1. If higher, Chad permanently loses 1.
- **Communities:** Troll Army, Zoomer (retired)

#### NPC Wojak · `NpcWojak`
- **Cost** 6 · **Scores** nothing printed
- **Effect · Current Thing:** on joining, copies the printed Cash and Influence of the viewer who joined just before him.
  Not their action, Risk or Trophy.
- **Communities:** Techspertise (retired), Armchair Activists (retired)

#### Me Gusta · `MeGusta`
- **Cost** 8 · **Scores** +1 Cash
- **Effect · I Like That:** +2 Cash whenever another viewer adds Risk, and +1 Influence for each Risk removed.
- **Communities:** Troll Army, Millennials

#### Keyboard Cat · `KeyboardCat`
- **Cost** 7 · **Scores** +1 Cash
- **Action · Play Him Off:** remove another viewer. +2 Cash if they had Risk, otherwise +1 Influence. Their leaving effects
  still happen.
- **Communities:** Techspertise (retired), Millennials

#### Bongo Cat · `BongoCat`
- **Cost** 11 · **Scores** +1 Cash
- **Effect · The Beat Goes On:** every third viewer to join after Bongo Cat gives Bongo Cat and every viewer sharing
  one of its communities +2 Cash for the stream.
- **Communities:** Techspertise (retired), Zoomer (retired)

#### Pop Cat · `PopCat`
- **Cost** 9 · **Scores** nothing printed
- **Effect · Pop Pop Pop:** +1 Cash whenever any viewer uses an action. Every third action also earns +1 Influence.
- **Communities:** Content (retired), Zoomer (retired)

#### Big Chungus · `BigChungus`
- **Cost** 16 · **Scores** +7 Cash · **Takes** 3 seats
- **Effect · Absolute Chungus:** +1 Cash for each point of Sub Cap above 10 (max +5).
- **Communities:** Content (retired), Zoomer (retired)

#### Ugandan Knuckles · `UgandanKnuckles`
- **Cost** 9 · **Scores** +1 Cash
- **Effect · Follow Me:** on joining, adds a temporary copy of himself to the queue (copies don't make more copies).
  +1 Cash per other Knuckles in chat.
- **Communities:** Troll Army, Zoomer (retired)

#### Overly Attached Girlfriend · `OverlyAttachedGirlfriend`
- **Cost** 8 · **Scores** +1 Cash
- **Effect · Forever Yours:** on joining, attaches to the best other viewer. Their Cash is doubled and they can't be
  removed while she's in chat. If they're forced out, she leaves too.
- **Communities:** Core Fanbase, Millennials

#### Disaster Girl · `DisasterGirl`
- **Cost** 13 · **Scores** +2 Cash
- **Action · Accidental Fire:** another viewer gets +1 Risk and +3 Cash, and she gets +2 Cash. Can't be used if it
  would get the stream deplatformed.
- **Communities:** Troll Army

#### Hide the Pain Harold · `HideThePainHarold`
- **Cost** 10 · **Scores** +2 Cash
- **Effect · Smile Through It:** viewers in chat can't drop below their printed Cash. Gains +1 Cash for each drop he
  prevents (max +5).
- **Communities:** Content (retired), Boomers

#### Success Kid · `SuccessKid`
- **Cost** 12 · **Scores** +1 Cash
- **Action · Against All Odds:** reroll the last viewer who joined (they go back to the queue and someone new joins),
  or peek at the next viewer and decide whether to let them in.
- **Communities:** Content (retired), Millennials

#### Bad Luck Brian · `BadLuckBrian`
- **Cost** 6 · **Scores** +4 Cash · **Risk** 1
- **Effect · What Could Go Wrong?:** once per stream, the first attempt to remove him or clear his Risk fails, and he
  permanently gains +1 Cash.
- **Communities:** Content (retired), Millennials

#### Tung Tung Tung Sahur · `TungTungTungSahur`
- **Cost** 12 · **Scores** +2 Cash
- **Action · Three Strikes:** strike another viewer. 1st strike: +2 Cash. 2nd: clears their Risk. 3rd: removes them
  and Tung Tung permanently gains +1 Cash. Strikes are remembered between streams.
- **Communities:** Content (retired), Zoomer (retired)

#### Tralalero Tralala · `TralaleroTralala`
- **Cost** 11 · **Scores** +3 Cash
- **Action · Tralalero Shuffle:** swap two viewers' places in the joining order. Position-based bonuses update; joining
  effects don't replay.
- **Communities:** Content (retired), Zoomer (retired)

#### Bombardiro Crocodilo · `BombardiroCrocodilo`
- **Cost** 15 · **Scores** +5 Cash · **Risk** 1
- **Action · Bombardment:** remove up to 3 other viewers and replace each one with a random viewer from the queue.
  Joining and leaving effects happen normally.
- **Communities:** Troll Army, Zoomer (retired)

#### Ballerina Cappuccina · `BallerinaCappuccina`
- **Cost** 10 · **Scores** +2 Cash
- **Action · Pirouette:** two viewers swap their printed Cash for the rest of the stream.
- **Communities:** Content (retired), Zoomer (retired)

#### Skibidi Toilet · `SkibidiToilet`
- **Cost** 13 · **Scores** +2 Cash · **Risk** 1
- **Effect · Skibidi Invasion:** on joining, infects another viewer (+2 Cash, +1 Risk). Every time another viewer
  joins, the infection spreads to one more. Ends after the stream.
- **Communities:** Troll Army, Zoomer (retired)

#### Sigma Male · `SigmaMale`
- **Cost** 14 · **Scores** +3 Cash
- **Effect · The Grindset:** +1 Cash per empty seat (max +8). −1 Cash for every other Sigma Male in chat.
- **Communities:** Finance Bros (retired), Zoomer (retired)

#### Karen · `Karen`
- **Cost** 8 · **Scores** nothing printed · **Risk** 1
- **Action · I Demand a Refund:** remove another viewer for the stream and earn half their cost as Cash (max 8).
- **Communities:** Troll Army, Armchair Activists (retired). (It was a Boomer too; it left on 18 November because it has its own action.)

#### Rickroll · `Rickroll`
- **Cost** 11 · **Scores** +2 Cash
- **Action · Surprise!:** another viewer (not a Trophy viewer) temporarily becomes a random different character from
  the queue, with its stats and action. Back to normal after the stream.
- **Communities:** Troll Army, Millennials

#### Distracted Boyfriend · `DistractedBoyfriend`
- **Cost** 9 · **Scores** +2 Cash
- **Effect · New Attraction:** on joining, reveals 3 viewers in the queue. You may swap one viewer in chat for one of
  them; the replaced viewer sits out the stream.
- **Communities:** Content (retired), Millennials

#### Drakeposting · `Drakeposting`
- **Cost** 10 · **Scores** +1 Cash
- **Action · I Prefer This:** pick two viewers. The first earns nothing this stream; the second doubles their printed
  Cash or Influence.
- **Communities:** Content (retired), Millennials

#### Confused Math Lady · `ConfusedMathLady`
- **Cost** 12 · **Scores** +1 Cash
- **Action · The Numbers Don't Add Up:** for this stream, convert a viewer's Cash into Influence (2 Cash = 1 Influence) or
  their Influence into Cash (1 Influence = 2 Cash).
- **Communities:** Finance Bros (retired)

#### Side Eye Chloe · `SideEyeChloe`
- **Cost** 7 · **Scores** +1 Cash
- **Effect:** while she's in chat you can see the next viewer in the queue.
- **Action · Side Eye:** send that viewer to the back of the queue.
- **Communities:** Content (retired), Zoomer (retired)

#### Roll Safe · `RollSafe`
- **Cost** 9 · **Scores** +2 Cash
- **Action · Can't Lose If You Don't Play:** a viewer becomes immune to further action effects this stream, good or
  bad. What they already have stays.
- **Communities:** Content (retired), Armchair Activists (retired)

#### Dancing Baby · `DancingBaby`
- **Cost** 10 · **Scores** +1 Cash
- **Effect · Looping Animation:** whenever two actions in a row are the same type, gains +3 Cash (max +9 per stream).
- **Communities:** Content (retired), Millennials
