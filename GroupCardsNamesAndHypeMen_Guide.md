# Group cards, power names and the Hype Men (30 December)

Menu: **Deck Party > Open Group Cards, Names and Hype Men Guide**.

What changed:

1. **Dancing Jen and the Crypto Bro swapped resources.** Dancing Jen now scores Influence and the Crypto Bro scores Cash. Their tables are the same as before.
2. **The number under a viewer in chat is fixed.** A viewer that scores nothing used to show "+0" with the Cash icon, even on an Influence card.
3. **One name per power.** Two pairs of viewers had the same effect under different names. Each pair now shares one name.
4. **Hype Men.** Every Hype Man's description now says that the viewers it brings in score **immediately**, with how many times in brackets. The game text says "immediately" instead of "right away".

**In Unity:** run **Deck Party > Setup > Build Everything** once. It imports the new and changed strings, and until then the
pop-ups show the old descriptions. No Rebuild is needed.

---

## 1. Dancing Jen and the Crypto Bro

The copies of a group card in chat score one total together. The total depends on how many copies are in chat, and it's
split between them. When it doesn't split evenly, the first copy in chat gets what's left over.

| Copies in chat | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|
| **Dancing Jen**: total Influence (was Cash) | 1 | 4 | 9 | 16 | 25 |
| each Jen gets | 1 | 2 + 2 | 3 each | 4 each | 5 each |
| **Crypto Bro**: total Cash (was Influence) | 0 | 1 | 4 | 9 | 16 |
| each Bro gets | 0 | 1 + 0 | 2 + 1 + 1 | 3 + 2 + 2 + 2 | 4 + 3 + 3 + 3 + 3 |

**Prices.** The pricing model prices a group card at one copy's share with 4 copies in chat:

| Card | Before | Now | Why |
|---|---|---|---|
| Dancing Jen | 8 | **12** | A share of 4 Influence, at 3 per Influence. |
| Crypto Bro | 7 | **5** | A share of 2.25 Cash, at 2 per Cash. |

**Everything else follows the new resource:**
- the shop card's **+X** sits on the other resource now;
- the hover pop-up's table of X shows the new icon;
- the descriptions say the new resource in all 8 languages;
- Birds of a Feather's description says Jens dance for Influence and Bros pump Cash.

**In the code:**
- `GameRules.DancingJenInfluence` / `CryptoBroCash`, and the helpers `IsGroupCard`, `GroupScoresInfluence` and `GroupTotal`.
- Scoring happens in `PartyEngine.ApplyPassive`.
- Prices are in `GuestPricing`.

**Puzzle levels to check:** the Crypto Bro is in Birds of a Feather and Generational Trauma. Dancing Jen is in Birds of a
Feather and **Exchange Programme**. Exchange Programme is the level where Influence is scarce, and its second star is
"hold 20 Influence at once". A set of Jens now pays up to 25 Influence in one stream, so that level and star are easier
than before. I haven't changed the sets. Swapping the two cards between the sets would give each level the resource it
had before: the Crypto Bro (now Cash) into Exchange Programme, Dancing Jen (now Influence) into Generational Trauma.

---

## 2. The number under a viewer in chat

**The bug.** A viewer in chat shows what it would score right now. When that was nothing, it always showed "+0" with the
**Cash** icon. A Crypto Bro on its own scores nothing. With two Bros, the group's 1 point goes to the first copy and the
second copy gets nothing. So a lone Bro, or the second of two, read as "+0 Cash" on a card that scored Influence.

**The fix.** A viewer scoring nothing now shows "+0" on the resource it normally earns:
- a group card's resource (Influence for Dancing Jen, Cash for the Crypto Bro);
- otherwise Influence for a card that prints Influence and no Cash (Loyal Fan, for example);
- otherwise Cash.

Each copy of a group card still shows its own share, so the numbers under the copies add up to the group's total.

**To test:**
- **Crypto Bros.** Put 1 in chat: it shows +0 Cash. Put in a second: the first shows +1 Cash and the second +0 Cash. With
  3, they show +2, +1 and +1 Cash.
- **Dancing Jens.** 1 shows +1 Influence, 2 show +2 Influence each, and 3 show +3 Influence each.
- **The hover pop-up** of a group card in chat highlights the step for the number in chat now.

The code is `GuestVisuals.LiveStats`.

---

## 3. One name per power

I checked every viewer in the game (the roster, not the put-aside meme cards). Two pairs had the same rule under two
names, differing only in the resource they pay. That's the same case as the Isolationists, who already shared You Shall
Not Watch!. Each pair now has one name, in all 8 languages:

| New shared name | Viewers | The rule | Old names |
|---|---|---|---|
| **No Bad Press** | Executive PR (Cash), Master of Currency (Influence) | +2 per viewer in chat with Risk (cancelled Risk counts) | Master of Currency's was **Chaos Ladder** |
| **Login Streak** | Gen Z with Job (Cash), Binge Bunny (Influence) | permanently +1 each time they join chat (up to 9) | **Secure The Bag** and **Algorithmic Rabbit Hole** |

"Login Streak" is a new name because neither old one fitted both cards. To rename either power, edit the
`char.<Viewer>.effect` rows in the strings CSV (both cards' rows).

**Already shared:**

| Name | Kind | Viewers |
|---|---|---|
| Kick | action | Chat Admin, Tech Admin, Platform Owner, Power-Tripping Mod |
| Peek | action | Cybersecurity Engineer, Social Media Manager, Data Broker |
| Shoutout | action | Producer, Evangelist |
| Safe-House | effect | Normie, Die Hard Fan, Internet Starpower |
| Viral Moment | effect | Marketing Manager, Bigger Star |
| Unwanted Guests | effect | Online Journalist, Tabloid Reporter |
| You Shall Not Watch! | effect | Influential Isolationist, Billionaire Isolationist, Bunker Billionaire |

**Kept separate, because the rules differ:**

| Names | What differs |
|---|---|
| Dance Break / To the Moon | Different tables (1-25 against 0-16), not only a different resource. |
| Situation Defusal / Damage Control | The Junior PR Manager's count grows with each use. The PR Manager's comes from the Gatekeepers. |
| Table for One / Never Logs Off | The Terminally Online pays more and can't be removed. |
| Give to the Rich! / Viral Moment | The Generous Donator brings the **next** viewer, and its guest scores even outside the Hype Men. Viral Moment brings a random one. |
| Checkout Code / Upsell | The Affiliate's is automatic, on a random viewer. The Account Manager's is an action on a viewer you pick. |

The Promo Code User and the Hate-Watcher still have no effect name. Their rule shows as plain text.

---

## 4. The Hype Men

### Every guest a Hype Man brings in scores immediately

The rule is unchanged. A viewer a Hype Man brings in scores on arrival once, plus once more per Hype Men point (up to 4
times), and again when the stream is scored.

It now covers every way a Hype Man can bring a viewer in. All of them go through one place in the code,
`PartyEngine.BringIn`:
- Viral Moment;
- Unwanted Guests;
- Give to the Rich!;
- Shoutout;
- the put-aside cards that swap viewers in. They aren't in the game, but they now follow the rule if you ever make one a
  Hype Man.

### The descriptions

Every Hype Man's description has the same sentence, in brackets like the other numbers that can change:

> **Viral Moment**
> Brings 1 random viewer from the queue when joining. They score (1) time immediately. Can push chat over the Sub Cap.

- In the shop, on the set screen and in How to Play, the bracket shows **(1)**.
- On a Hype Man in chat, it shows how many times its guests score right now: **(2)**, **(3)** or **(4)**, in the UI Skin's
  changed colour (UI Skin > Viewer pop-ups).
- The sentence is one CSV row, `card.hype_scores`, so every Hype Man words it the same way. The descriptions hold a
  `{hype}` placeholder where it goes.
- **It follows the Game Database.** If you take a card out of the Hype Men there, its description drops the sentence,
  because its guests no longer score on arrival. The Generous Donator always keeps the sentence: its guest scores once
  even outside the Hype Men.

The Hype Men are the same 7 as before: Producer, Marketing Manager, Bigger Star, Evangelist, Generous Donator, Online
Journalist and Tabloid Reporter. Your Game Database has the same members.

### "Immediately" instead of "right away"

These texts now say "immediately":
- the Hype Men community pop-up;
- the Communities rules text;
- the Hype Men puzzle tip;
- the Early Retirement log line;
- the new Hype Men sentence (in every language, using that language's word for "immediately").

The design docs say it too (StreamersViewersCommunities.md, viewers.csv).

**To test:**
- **Shop.** Hover a Marketing Manager: "They score (1) time immediately."
- **In chat.** With one Hype Man in chat, let a second, different one join. The guest it brings scores twice on arrival.
  Hover either Hype Man: its sentence says "(2)", in the changed colour.
- **Game Database.** Take the Bigger Star out of the Hype Men. Its pop-up loses the sentence, and its guest no longer
  scores on arrival.

---

## 5. Versions

- **Protocol `deckparty-48`.** The rules changed, so every player in an online match needs this build.
- **No save format change.** Saved games keep their viewers. Jens and Bros in a saved game score the new way from the next
  stream.
- **Build Everything** once, for the strings: the new `card.hype_scores` row and the changed descriptions and names.
