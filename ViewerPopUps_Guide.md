# Viewer pop-ups: titles, numbers in brackets, "permanently" (22 December)

Menu: **Deck Party > Open Viewer Pop-ups Guide (titles, brackets, permanently)**. After pulling, run **Deck Party > Setup > Build Everything** once. It
imports the strings CSV and deletes the old descriptions from Unity's string tables. Until then the old text is still in
those tables, though the game hides the old "Name:" in front of it. No Rebuild needed.

## 1. Names are titles now

Every viewer pop-up (shop cards, chat avatars, the Audience, the Custom Set pop-up, How to Play) shows what the viewer does as
a **title with the explanation underneath**, with no colon between them.

| Kind | Title | Example |
|---|---|---|
| **Action** (the viewer has a button) | action icon + name, bold, purple | ✦ **Kick** / Send one viewer in chat (itself included) back to a random spot in the queue... |
| **Effect** (works on its own) | name, bold, blue, no icon | **Safe-House** / Cancels 1 Risk while in chat. |
| Unnamed power or flavour text | no title | Promo Code User: "+3 Influence if chat is full when scored." |

- A Boomer with a power of its own shows two blocks: first the **Early Retirement** action, then its effect (Executive
  PR's **No Bad Press**, the Billionaires' **You Shall Not Watch!**).
- Colours and the icon are in **UI Skin > Viewer pop-ups (action and effect names)**: Action Colour, Action Icon, Effect
  Colour, Changed Colour and Colour Changed. The section is at the end of the UI Skin, after the Donation pop-up.
- The same titles show on How to Play's viewer rows. On your shop card prefab, the Description part shows them too. If the
  card also has an Action part, the Description part leaves out the action's name, because the Action part shows it.

**Where the words live (strings CSV, all 8 languages):**

- `char.<Viewer>.action`: the action's name (unchanged).
- `char.<Viewer>.effect`: **new**, the effect's name. 25 viewers have one. Leave it out or empty for no title.
- `char.<Viewer>.desc`: the explanation only. It no longer starts with "Action:" or "Safe-House:".

## 2. Numbers in brackets

A number that can change is in brackets, as in Hearthstone. On a shop card or anywhere outside a stream it shows the
card's normal value. On a viewer in chat it shows **the value right now**, in Changed Colour (green) when that differs
from the normal value.

| Viewer | Text | What changes it |
|---|---|---|
| PR Manager | "Send **(3)** other random viewers..." | Gatekeepers: (6), then everyone else in chat (the number shown is how many that is right now) |
| Junior PR Manager | "Send **(1)** random viewer... Each use permanently adds 1 more." | Its own uses (permanent). An owned card shows its current number everywhere, not only in chat |
| Generous Donator | "They score **(1)** time right away." | Hype Men points: (2), (3), (4) |
| Every Boomer: Early Retirement | "...lowers your Sub Cap by **(1)**, permanently." | (0) while the Boomers have their point, or for a temporary copy |
| Copy Pasta: Copy Paste | "Turn into another viewer in chat **(for this stream)**." | **(permanently)** while Copy Pasta has its point |

Copy Paste's bracket holds words instead of a number, because the duration is the part the community changes. Say if
you'd rather it had no bracket.

**Adding a bracket to another card:** put one of these placeholders in its `char.<Viewer>.desc`: `{sendback}`, `{times}`,
`{seats}`, `{duration}`. Use `{n:plural:viewer|viewers}` for a word that follows the number. The values are worked out
in `GuestVisuals.BracketArgs`, so a new kind of number also needs a few lines there.

The community pop-ups still explain how each community scales its viewers. This only shows the current number on the
viewer itself.

## 3. "Permanently" instead of "for good"

- Every "for good" in game text now says **permanently**: viewer descriptions, community pop-ups, logs, confirm dialogs,
  the tutorial, tips, achievements. The other languages use their own word for permanent: 永久, навсегда,
  permanentemente, 영구히, स्थायी रूप से, நிரந்தரமாக.
- **How to Play > Rules** has a rewritten section, **Actions and effects** (it was the outdated "Actions and families").
  It explains actions and effects and the numbers in brackets. It also says **"Permanently" means until the end of this
  game**: permanent changes stay on that viewer card for the rest of the game, and nothing carries over to the next game.
- Every card that changes permanently now says so:
  - **Binge Bunny** and **Gen Z with Job** permanently gain +1 each time they join chat.
  - **Account Manager** (Upsell) and **Affiliate** (Checkout Code) permanently give a viewer +1 Influence.
  - **Junior PR Manager** sends one more per use, permanently.
  - **Power User** permanently gives the next copy +1/+1.
  - **Burner Account** permanently leaves your Audience.
  - **Distraught Cat** permanently gains +1 Cash or Influence when a viewer leaves (section 4).
  - **Early Retirement** permanently removes the Boomer and the Sub Cap it takes.
- A card in your Audience that has grown also shows its "Permanent bonus" line, as before.

## 4. The Distraught Cat is permanent now

At first I only relabelled it, because its +1 went into that stream's score alone. At your request the gain is now
**permanent**:

- Each time another viewer leaves chat (a kick, a send-back, Remove a Viewer during the stream...), the Cat permanently
  gains +1 Cash or +1 Influence at random. It counts in this stream's score too, and stays even if the stream fails.
- It stops growing once its Cash and Influence **add up to 9** (`GameRules.DistraughtCatCap`), the same limit the other
  growing cards use. Without a cap it could grow very large in Revolving Door, where the Gatekeepers send viewers away in
  bulk.
- Its pop-up says: "**Everyone Leaves Me** / Permanently gains +1 Cash or +1 Influence (at random) each time another viewer
  leaves chat (up to 9 in all)." Once it has grown, its "Permanent bonus" line shows the total. The log reads "permanently
  gains +1 Cash (now +3)" or "now earns +2 Influence more permanently".
- **Price: 15 Cash** (it was 5). The pricing model counts two leavers at the average of Cash and Influence, times 3 for
  being permanent, the same rule as Binge Bunny and Gen Z with Job (PricingModel.md). If 15 feels too steep for Revolving
  Door, I can set a price by hand, as for the Power User.
- Online play needs the new version on every PC (protocol deckparty-46). Saves are unchanged.

## 5. Notes

- **Promo Code User** and **Hate-Watcher** have powers without names, so they show no title. Give them a
  `char.<Viewer>.effect` row (or ask me to) if you want one.
- The Korean, Hindi and Tamil explanations were split the same way, and their new wording follows the existing
  translations. They still need the native-speaker review mentioned in the languages guide.
- `card.action_line` (the old one-line "icon Name: text" template) was deleted from the CSV. Build Everything removes it
  from the tables.
