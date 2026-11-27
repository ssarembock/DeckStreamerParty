# Change Guidelines (26 November 2026)

What changed, where to set things in Unity, and how to try each change. The changes are:

1. Ready in the shop locks once pressed, with its own pressed look.
2. The Community Beats title: a half-size icon left of the word "Communities".
3. A special event for competitive multiplayer: the hidden auction (experimental).
4. A new card: the Power User.
5. Hype Men fix: every viewer that brings others in is a Hype Man.
6. The shop is truly shared between competing players, with no copy limit per player.

## 0. Do this first in Unity

1. **Deck Party > Setup > Build Everything.** It does three things:
   - imports the new strings (5 languages);
   - adds the Game Database entries for the three new cards;
   - adds the Marketing Manager to the Hype Men once (your other community edits are kept).
2. **Deck Party > Setup > Rebuild Scenes and UI Prefabs.** It builds:
   - the new Community Beats title;
   - the Go Live button's own Ready icon;
   - the auction pop-up's place in the scene.

   Older scenes still work without it: the auction pop-up and the Ready look are added at runtime. The new title needs
   the Rebuild.
3. Online, **every player needs this build**: the network protocol is now `deckparty-32` (saves: state format v18).

---

## 1. Ready in the shop: locked once pressed, and its pressed look

**What changed.** In Free For All, 2v2 and co-op, the shop's last button (Go Live) is **Ready for the next stream**.
Pressing it again used to cancel. Now:

- once you press it, the button switches to its **pressed (Ready) look**: a Ready icon on a green fill;
- it stays **locked** until the next stream starts;
- the lock is solid, not faded, so it reads as pressed rather than broken;
- the host refuses a cancel too, so it can't be undone from an old build.

The tooltip says *"Ready! It can't be taken back..."* (CSV `shop.ready_locked`).

**Where to set the pressed image.** Before this change the Ready state used the general tick icon (`IconCheck`), which is
shared with Approve, Confirm and the player rows, so there was nowhere to give Ready its own art. There are now two places:

| What | Where |
|---|---|
| **The Ready icon (the pressed image)** | **Deck Party > Select UI Skin**, then the entry **"Go Live button: Ready (pressed) icon"** (`IconGoLiveReady`, in the Shop area; type *Ready* in the inspector's search box). The same entry is in **Deck Party > Select Game Database > UI Icons (stream and shop)**, just under "Go Live button icon". Drop your sprite in **Sprite**. Left empty, the built-in tick shows. |
| **The pressed button's colours** | **UI Skin > Shop > Buttons > Go Live > "Pressed (Ready) look"**: **Ready icon art** (an override of the entry above, for this button only), **Ready icon colour** (unticked: white, or your art's own colours), **Ready inside colour** (unticked: the site green) and **Ready opacity** (1 = solid). |

The normal (not pressed) Go Live icon is still **"Go Live button icon"** (`IconGoLive`). The rest of the button's look is
in UI Skin > Shop > Go Live.

**Unchanged on purpose.** The shop gate's **Go to the Shop** button (Free For All, after your stream and before the
shop opens) can still be taken back. Only the shop's Ready is locked. Say if you want the gate locked too.

**Try it.** Free For All with two players:

1. Finish both streams and open the shop.
2. Press Ready on one player: the button turns green, shows the Ready icon and can't be pressed again.
3. Press Space or the pad's Go Live button: nothing happens.
4. The next stream starts once the other player is ready, and the button is back to Go Live.

## 2. The Community Beats title: icon and "Communities"

**What changed.** The title band at the top of the Community Beats panel now shows:

- the icon at **half its old size** (60 px, it was 120);
- the icon **on the left** of the word **"Communities"**;
- both centred together;
- a band of 84 px (it was 136), so the community chips get more room.

The word is translated in all 5 languages (CSV `beats.communities_title`: 社群 / Сообщества / Comunidades / Comunidades).
Hovering the title shows a short explanation (CSV `beats.title_tip`).

**Uploading your new icon:**

1. **Import it:**
   - Put the PNG with your other icons (for example `Assets/DeckParty/Art/UI/Icons/PNGS`).
   - In its import settings, set **Texture Type** to **Sprite (2D and UI)**.
   - Use square art with a transparent background, 128-256 px. It's drawn at 60 x 60 and keeps its proportions.
   - If you use an SVG, import it as **Textured Sprite**.
2. **Assign it:** in the UI Skin entry **"Community Beats title"** (`IconCommunityBeats`), or in Game Database > UI Icons
   (the same entry). Your art shows in its own colours. Tick **Override Colour** in the entry to tint it.
3. **Rebuild** (step 0) once if you haven't since this change.

**Adjusting it.** Everything is in `GameSceneBuilder.cs`; Rebuild after changing any of these:

- `BeatsTitleIcon`: the icon size (60);
- `BeatsTitleSize`: the word's font size (34);
- `BeatsTitleGap`: the gap between icon and word (12);
- `BeatsHeaderHeight`: the band (84).

The word's colour is in **UI Skin > Text Colours** (its id ends in `Header/Title/Label`).

## 3. Special event: the hidden auction (experimental)

**When it happens:**

- **Competitive multiplayer only:** online Take Turns, Free For All and 2v2, and **Couch Competitive**. Never single
  player, Versus the AI or co-op.
- **Once a match**, and only after someone in the match has **bought a Trophy viewer**.
- From then on, **each shop has a 10% chance** to open it:
  - Take Turns and Couch: the shop of the player whose stream just ended;
  - Free For All and 2v2: the shop everyone opens together.

**The rewards** (one of the four, at random):

| Reward | What the winner gets |
|---|---|
| **Angel Investor** (special card) | Joins the winner's Audience for good: +6 Cash, +1 Influence, cancels 1 Risk (Shield badge). |
| **Internet Darling** (special card) | Joins the winner's Audience for good: +1 Cash, +8 Influence. |
| **+2 Risk for everyone else** | Every other player's **next 2 streams** start with +2 Risk. It never makes a stream start at the limit: with a rival's Raid on top it stops one under. |
| **+2 Shield for you** | The winner's **next 2 streams** start with 2 Risk cancelled. |

The two cards are never sold: no shop, set, Random Mix, Open Lobby or Endless offer has them. Once won they're normal
viewers.

**How bidding works:**

- A pop-up in the middle of the screen shows the reward and its picture, with **-5 / -1 / +1 / +5 / Max**, **Pass**
  and **Place Bid**.
  - Keyboard: Up and Down change the bid, Enter places it.
  - Controllers: the selector moves over the buttons.
- **Bids are secret** and can't be changed once placed. A bid of **0 is a pass**. You can bid up to the Cash you have.
- **Online:**
  - everyone still in the season has **45 seconds**;
  - the pop-up lists who it's still waiting for;
  - a team bids once (the first of the two players to bid speaks for both);
  - shop orders and the shop timer wait until bidding is over; the shop timer then starts again in full;
  - a stream summary that's still open steps aside, because the bidding clock is running.
- **Couch Competitive:**
  - no clock;
  - a hand-over screen asks the other player to look away before each bid ("Player 2, look away! Player 1, take the
    controls...");
  - the player whose shop opened it bids first.
- **Result:**
  - the highest bid wins and pays;
  - everyone else keeps their Cash;
  - a tie is a coin toss;
  - if nobody bids, nobody wins;
  - every bid is shown to everyone for 8 seconds (or until Close);
  - the Activity log and the round summary record it.
- When a stream starts with the auction's Risk or Shield, a banner says so, and the Risk tooltip in the menu bar names it.

**Where to put the art.** **Deck Party > Select Game Database > "Special Event: Hidden Auction"** (a new foldout under
Viewers). It holds:

| Field | What it's for |
|---|---|
| **+2 Risk For Everyone Else (picture)** | The Risk reward's picture on the auction card. Empty: the Deplatform Risk icon. |
| **+2 Shield For You (picture)** | The Shield reward's picture. Empty: the Shield icon. |
| **Pop-up Banner (optional)** | A picture across the top of the pop-up (a gavel, a banner...). Empty: just the title. |
| **Angel Investor** and **Internet Darling** rows | Portrait, chat avatar, communities and animation, like any viewer. The auction shows the card as a chat avatar. |

Use square art for the two pictures; they're shown up to 220 px. Card art can also be auto-assigned by file name:
`angel_investor.png`, `internet_darling.png` (see Deck Party > Art > Log Expected File Names).

**Tuning:**

- **The rules:** `Assets/DeckParty/Scripts/Core/SpecialEvents.cs`:
  - `AuctionChancePercent` 10;
  - `AuctionSeconds` 45;
  - `RivalRisk` 2, `WinnerShield` 2;
  - `EffectStreams` 2;
  - the list of rewards.
- **The two cards' stats:** `GuestCatalog.cs`, near the end.
- **The text:** CSV keys `auction.*`, `mp.auction_*` and `log.auction_*`.

**Testing it** (10% once a match is hard to wait for):

- Use **Deck Party > Testing > Hidden Auction > Open at the Next Shop**: a random reward, or pick one of the four.
- It works before or during Play, on the editor that hosts (the main editor with Multiplayer Play Mode) or in Couch
  Competitive.
- It skips the chance, the Trophy condition and the once-a-match rule, and it's used once.
- **Cancel** undoes it.

## 4. New card: the Power User

| | |
|---|---|
| **Cost** | 6 Cash |
| **Scores** | +3 Cash, +3 Influence, **+1 Cash and +1 Influence more for every Power User bought before it** in the match, by anyone. The first scores +3/+3, the next +4/+4, then +5/+5... The bonus is stamped on the copy when it's bought, for good. |
| **Stack** | Never runs out (no "x4" count on the tile). |
| **Limit** | **One per player per shop** (per turn). Players who haven't bought theirs this shop can still buy one. In a team, each player can buy one. |
| **Community** | Core Fanbase |
| **Sets** | **Clickbait Roulette** and **Brand Deal Wishlist** (since 27 November), plus Random Mix (it can be drawn like any regular viewer) and Open Lobby. |

The shop tile and its tooltip show what the **next** copy scores. The tooltip also says how many were bought so far and
the one-per-shop rule. A second purchase in the same shop is refused with *"Power User: one per player each shop"*. An owned
Power User shows its bonus in its tooltip, like other permanent bonuses. Palmane's Pal Sphere can catch one too, as
strong as a bought one.

**Art:** Game Database > Viewers > **Power User** (file name `power_user.png` for auto-assign).

**Rules in code:** `GuestCatalog.cs` (`unlimitedStock`, `onePerShop`, `growthPerPurchase: 1`). Its sets are in
`ScenarioCatalog.cs`.

**Why these two sets.** Both are built on permanent growth, which is what the Power User does:

- **Clickbait Roulette:** Gen Z with Job grows every time it joins, and the Power User gives this risky set a safe,
  steady engine.
- **Brand Deal Wishlist:** the Affiliate's Checkout Codes add permanent bonuses, and the set's strong Core Fanbase
  gives the Power User more double scores ("be careful what you wish for": the next one is always better, if you get
  there first).

## 5. Hype Men fix: every viewer that brings others in is a Hype Man

I checked every viewer that brings others in as it joins:

- **Already Hype Men:** Online Journalist, Tabloid Reporter, Bigger Star, Generous Donator.
- **Was missing:** the **Marketing Manager** (Viral Moment). It's now **Staff and Hype Men**, so:
  - it counts toward the Hype Men's points;
  - the viewer it brings along can take a Hype Men spare seat instead of crashing the server.
- The Evangelist also stays a Hype Man (it fetches with its action rather than on joining).

Your Game Database edits are kept. Database revision 11 only adds Hype Men to bringers that don't have it, once, at the
next Build Everything. Check it in Game Database > Viewers > Marketing Manager > Communities.

From now on `GuestCatalog.BringsOnJoin` is the test for "brings others in". Give a new bringer the Hype Men in its
communities.

## 6. One shared shop, no copy limit per player

**What was wrong:**

- **Online**, each player also had a **personal copy limit** (4 of each viewer) on top of the shared stack. In a game
  of three or more, one player could hit their limit and see "0 left" while the others could still buy from the same
  stack.
- **Couch Competitive and Versus the AI never shared the shop at all**: each side had its own full stack of every viewer.

**What happens now:**

- Every viewer in the shop has **one stack for the whole match**. Whoever buys first gets the copy, and when it runs out
  it's out for everyone.
- **Nobody has a limit of their own.** If you want all four copies, buy them before the others do.
- **Stack sizes:**
  - **4** of each regular viewer for one or two players, then **2 per player** (6 for three, 8 for four, 12 for six);
  - Dancing Jen and Crypto Enthusiast: always at least 5;
  - Loyal Fan and Fish: at least 4 on top of everyone's starting copies;
  - Trophy viewers and the Power User: never run out.
- **Cards that leave for good** stay out of the stack: removed ones, retired Boomers and the This Is Fine Dog.
- It works the same online (the host checks every purchase in order, so two players can't buy the last copy at once),
  in **Couch Competitive** and in **Versus the AI**.
- In single player nothing changes: the stack is how many you can buy, as before.

The shop tile's **x3** and the tooltip's *"You can recruit 3 more"* now always mean copies left in the shared stack.

**Try it.** Couch Competitive (or online Free For All with three players):

1. Player 1 buys every copy of one viewer.
2. When Player 2 opens the shop, that viewer is **SOLD OUT** for them too.

---

## 7. Testing checklist

- [ ] Free For All / 2v2 / co-op: Ready locks, shows the Ready icon (your art from the UI Skin once set) and stays green
  until the next stream.
- [ ] The Community Beats title: a small icon, then "Communities", centred; your new icon shows in its own colours.
- [ ] Power User:
  - [ ] in the Clickbait Roulette and Brand Deal Wishlist shops (and no others among the presets), with no stack count;
  - [ ] a second one in the same shop is refused;
  - [ ] the next player's copy shows +4/+4 after one was bought;
  - [ ] its tooltip counts the copies bought.
- [ ] Marketing Manager is in the Hype Men (Game Database), and its guest takes a spare seat when one is free.
- [ ] Couch Competitive: a viewer emptied by one player is sold out for the other.
- [ ] Versus the AI: the AI's purchases come out of your stacks.
- [ ] Hidden auction, forced from Deck Party > Testing > Hidden Auction, for each reward:
  - [ ] online Take Turns: both players bid, and the shop timer pauses then restarts;
  - [ ] online Free For All;
  - [ ] Couch: the hand-over screens appear, and the first bid stays hidden;
  - [ ] the winner pays and the others don't;
  - [ ] a tie: run it a few times and both sides win sometimes;
  - [ ] both pass: nobody wins;
  - [ ] the card joins the winner's Audience;
  - [ ] Risk shows on the rivals' next 2 streams (banner and Risk tooltip);
  - [ ] Shield shows on the winner's next 2 streams.
- [ ] Hidden auction, not forced: it never opens before someone owns a Trophy viewer, and never twice in a match.

## 8. Calls I made (check these)

1. **The Power User's sets** (27 November): Clickbait Roulette and Brand Deal Wishlist (see section 4 for why). It gets
   strong in a long season (the 10th copy scores +12/+12).
2. **"One per player per turn"** is one per visit to the shop: Take Turns, Couch, and every Free For All round. In a
   team, each player has their own one.
3. **Auction: a bid of 0 is a pass**, so if nobody bids the reward goes to nobody. The alternative was that a 0-0 tie
   goes to a coin toss for free.
4. **A bid is final** (sealed, one per player or team). A team's first bid speaks for both players.
5. **"After the first player has obtained a Trophy viewer"** means: someone in the match owns (has bought) a Trophy
   viewer. Scoring Trophies in a stream isn't required.
6. **"Next 2 turns"** for the Risk and the Shield means each affected player's next 2 streams.
7. **The auction's Risk is capped** so a stream never starts already deplatformed (at most one under the limit).
8. **Angel Investor's "+1 safety"** is a Shield: it cancels 1 Risk while in chat, like the Normie.
9. **The special cards have no community.** Give them some in Game Database > Special Event if you like.
10. **The bids are revealed** to everyone with the result. The rule only asked for hidden bidding.
11. **Online bidding lasts 45 seconds.** The shop opens while the stream's scoring may still be playing, so this leaves
    room for it.
12. **The shop gate's Go to the Shop** (Free For All, before the shop opens) can still be taken back. Only the shop's
    Ready is locked.

## 9. Versions and where things are

| | |
|---|---|
| Network protocol | `deckparty-32` (every online player needs this build) |
| Save / state format | v18: the auction's Risk and Shield, and the one-per-shop purchases |
| New cards | `GuestType` 93 Power User, 94 Angel Investor, 95 Internet Darling |
| New events | `GameEventType` 92-95 (auction won, Risk received, Risk applied, Shield applied) |
| New UI Skin entry | `SkinSlot.IconGoLiveReady` = 72 |
| Game Database | Communities revision 11 (bringers become Hype Men); new fields `auctionRiskImage`, `auctionShieldImage`, `auctionBanner` |
| Auction rules | `Core/SpecialEvents.cs`, `Core/PartyEngine.Events.cs` (awards, effects, the shared shop sync) |
| Online auction | `Runtime/Networking/DeckPartyNetSession.Auction.cs` (host), `NetTypes.cs` (`AuctionNet`) |
| Couch auction | `Runtime/Session/LocalGameSession.Auction.cs` |
| Auction pop-up | `Runtime/UI/Game/AuctionView.cs`, `GameController.Auction.cs` |
| Ready look | `Runtime/UI/Game/ShopButtonSkin.cs` (`SetPressed`), `PlanningView.RenderNextButton`, `Runtime/Data/ShopLook.cs` |
| Testing menu | `Editor/SpecialEventsTestMenu.cs` (Deck Party > Testing > Hidden Auction) |
| Card rules | `StreamersViewersCommunities.md` (sections 1, 3.2, 3.5, 4 and 6) |
