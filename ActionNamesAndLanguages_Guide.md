# Action Names, Shorter Pop-ups and New Languages (21 December)

Menu: **Deck Party > Open Action Names and Languages Guide**.

**Run once:** **Deck Party > Setup > Build Everything**. It:
- imports the three new fonts and makes their font assets;
- adds them as fallbacks to every game font and to the TextMeshPro settings;
- creates the Korean, Hindi and Tamil locales and their string tables;
- imports the new text.

You don't need a Rebuild.

---

## 1. One name for one action

Viewers that do exactly the same thing now share one name, in all 8 languages.

| Name | What it does | Viewers |
|---|---|---|
| **Kick** (action) | Sends one viewer in chat (itself included) back to a random spot in the queue | Chat Admin, Tech Admin, Platform Owner, Power-Tripping Mod |
| **Peek** (action) | Look at the next viewer in the queue, then let them in or send them back | Cybersecurity Engineer, Social Media Manager, Data Broker |
| **Shoutout** (action) | Bring any viewer from the queue into chat (needs a free seat) | Producer, Evangelist |
| **Safe-House** (effect) | Cancels 1 Risk while in chat | Normie, Die Hard Fan, Internet Starpower |
| **Viral Moment** (effect) | Brings 1 random viewer when joining | Marketing Manager, Bigger Star |
| **Unwanted Guests** (effect) | Brings 2 random viewers when joining | Online Journalist, Tabloid Reporter |
| **You Shall Not Watch!** (effect) | Earns per empty seat | Billionaire Isolationist, Bunker Billionaire, Influential Isolationist |

Old names that are gone:
- Actions: Admin Rights, Remove From Chat, Ban Hammer, Free The Speech!, Read Access, Sneak Peek, Harvest Data, 2-for-1!.
- Effects: Can Do No Wrong, Uplifting, Exclusive Scoop, Doomsday Bunker. Normie's cancel had no name before.

**These keep their own names because their rules differ:**

| Name | Viewer | How it differs |
|---|---|---|
| Situation Defusal | Junior PR Manager | Random viewers, one more each use |
| Damage Control | PR Manager | 3, 6 or everyone, by the Gatekeepers' points |
| Bot Removal | Bot Detector | Two neighbours at once |
| Keep the Peace | Chat Arbitrator | Takes Risk away for the stream |
| Upsell | Account Manager | Permanent +1 Influence on a viewer |
| Burn It | Burner Account | Banks Influence, then leaves for good |
| Give to the Rich! | Generous Donator | Its guest always scores on arrival, even if you take it out of the Hype Men in the Game Database (Viral Moment guests score only through the Hype Men). Otherwise it plays like Viral Moment: say if you want it renamed to that. |

Where they live:
- Names: CSV `char.<Viewer>.action` (and `GuestCatalog` `abilityName` as the English fallback).
- Descriptions: CSV `char.<Viewer>.desc`.

## 2. Shorter viewer pop-ups

- **No description on the plain cards.** These cards now have none, because their icon row already says everything: Loyal Fan, Fish, Ineffective Troll, Whale, Precocious Youth, Senior Marketing Manager, Influential Troll, Mainstream Celebrity, Big Boomer, Boomer Troll, Legacy Media Mogul, Clippo the Clanker, Billionaire Benefactor, Mildly / Highly Risky Collaborator, Risky Orbiter, Paid Sponsorship, Parody Account, Clip Reuploader.
  - Copy Pasta's and the Boomers' community actions still show their action line.
  - Example: the Loyal Fan pop-up no longer explains that it supplies your first Sub Cap upgrades.
- **Every other description was cut down** to what the card does: one short sentence after the effect or action name. Repeated rules text was removed ("for the rest of the season", where the viewer comes from, and so on).
- **The tag line under the icons** now shows only the Trophy, a two-seat size and the communities. Risk and Shield are already in the icon row, and "Brings N" is in the effect line, so those tags are gone from the pop-up. Other places that list tags (the How to Play rows) keep them.
- **Shop pop-up:**
  - The Power User's growth line now says "{count} bought so far.".
  - The one-per-shop line says "One per player each shop.".
- **Deleted from the CSV:** the 43 unused `stamp.*` rows (action stamps were turned off on 21 November).

### Update, 22 December: one explanation per viewer

The 21 December version showed some action explanations twice. The cause and the fixes:

- **Old text stayed in the string tables.** Build Everything added and updated keys but never deleted them. The descriptions removed from the CSV stayed in the Unity string tables, and the tables win over the CSV in game. So Parody Account and Clip Reuploader still showed their old "Copy Paste: turns into..." text above the new Copy Paste line. The same kind of leftover old text showed on the Legacy Media Mogul and the starter cards.
  - **Fix 1:** the import now deletes every string table key that is no longer in the CSV. The Console says how many keys it removed.
  - **Fix 2:** the game ignores any table text whose key isn't in the CSV, so the old text is already gone before you re-import.
  - The CSV is the master copy. A key you add only in Unity's Localization Tables window is now deleted by the next import, so export it to the CSV first.
- **A viewer with an action shows only the action line:** **[action icon] Kick: send one viewer...**. Nothing is shown above it.
  - Executive PR, Billionaire Isolationist and Bunker Billionaire also have their own, different power (No Bad Press, You Shall Not Watch!). It shows under the Early Retirement line, because it says something the action line doesn't.
  - A description that only repeats the action (it names it) is never shown.
- **No community scaling on viewers.** Each viewer explains only its basic power. What more members of a community add is in that community's own pop-up (the community icons on the card, the Community Beats chips, the Audience view):

  | Viewer text | Now says | No longer says (the community's pop-up explains it) |
  |---|---|---|
  | Early Retirement (every Boomer) | The chat scores now, then this Boomer and its copies retire, each taking its seat (Sub Cap -1) | The seats stay with 2 different Boomers |
  | Copy Paste (Copy Pasta cards) | Turn into another viewer in chat for this stream | For good with 2 different Copy Pasta viewers |
  | PR Manager | Send 3 other random viewers back to the queue | 6 or everyone, by the Gatekeepers' points |
  | Producer, Evangelist (Shoutout) | Bring any viewer from the queue into chat (needs a free seat) | The viewer scores right away (that's the Hype Men's rule) |
  | Marketing Manager, Bigger Star, Online Journalist, Tabloid Reporter | Bring 1 or 2 random viewers when joining; can push chat over the Sub Cap | They score right away (Hype Men) |

  The Generous Donator still says its guest scores right away, because that is its own rule. It works even outside the Hype Men.

All 8 languages are updated. **Run Build Everything** to re-import the text; that also deletes the leftover keys.

## 3. Korean, Hindi and Tamil

Settings > Language now offers:

> English, 简体中文, Русский, Español (Latinoamérica), Português (Brasil), **한국어**, **हिन्दी**, **தமிழ்**

- **Pseudo English is gone.** English is the only English and stays the default. A player who had picked Pseudo gets their system language (or English) the next time the game starts.
- **First start:** a Korean, Hindi or Tamil system language picks that language automatically.
- **CSV:** three new columns, 한국어, हिन्दी and தமிழ், between Português (Brasil) and Status. An empty cell shows the English text.
- **Fonts** (in `Assets/DeckParty/Fonts`, SIL Open Font Licence, licence files beside them):
  - Noto Sans KR (Korean);
  - Noto Sans Devanagari (Hindi);
  - Noto Sans Tamil (Tamil).

  They come after the Chinese font in every fallback list, so Chinese text never borrows Korean shapes.
- **Korean line breaks:** lines break between words, as Korean is written. Build Everything turns on TextMeshPro's modern Hangul rules in the TMP Settings, and the game turns them on at start-up as well.
- **Plurals:**
  - Korean has one form (like Chinese).
  - Hindi and Tamil have two.

### What stays in English

These rows have no translation, so English shows:
- The put-aside cards (the meme viewers no set or shop uses).
- The descriptions of retired communities.

Everything a player can reach is translated (2,092 rows per language).

### Hindi and Tamil: what TextMeshPro can draw

TextMeshPro has no full shaping engine for Indian scripts, so the game helps it:
- **Vowel signs written before the letter** are moved into place before drawing (`Runtime/Localization/IndicText.cs`):
  - Hindi ि;
  - Tamil ெ ே ை, and the split forms of ொ ோ ௌ.
- The font's ligature and mark features are switched on for Hindi and Tamil text (`ComplexScriptText.cs`).

**Still not perfect:**
- **Hindi:** some consonant clusters show as a half letter or with a visible virama (्) instead of the joined form. The reph (र् on top) is placed only when the font has it.
- **Tamil:** the u / uu vowel forms after some consonants can look separate.

The text stays readable. A native speaker would notice, though.

**For shop-quality rendering** you would need a shaping library such as HarfBuzz, or pre-shaped text. Tell me if you want that.

### Translation notes

The translations were written for this game's tone. They use these fixed terms:

| English | 한국어 | हिन्दी | தமிழ் |
|---|---|---|---|
| Audience | 팬덤 | ऑडियंस | ரசிகர் கூட்டம் |
| Stream | 방송 | स्ट्रीम | ஸ்ட்ரீம் |
| Cash / Influence | 현금 / 영향력 | कैश / प्रभाव | பணம் / செல்வாக்கு |
| DEPLATFORMED! | 방송 정지 | चैनल बैन | சேனல் தடை |
| Server Down | 서버 다운 | सर्वर डाउन | சர்வர் டவுன் |
| Sub Cap | 인원 한도 | दर्शक सीमा | இருக்கை வரம்பு |
| Kick / Peek / Shoutout | 강퇴 / 엿보기 / 샤라웃 | निकालें / झाँकें / शाउटआउट | வெளியேற்று / எட்டிப்பார் / ஷவுட்அவுட் |

- Streamer handles stay in Latin letters: IRunFast, MrShark, Palmane, Manim Maketh Man, xQueue, AsmonPyrite. The other streamer names are translated, e.g. Alcohol Arms = 알코올 팔뚝 / शराबी बाजू / சாராயக் கைகள்.
- Please have a native speaker check the text before release. Use the CSV columns, then **Deck Party > Localization > Import CSV into String Tables**.

## 4. Old rules text I noticed (not changed)

These English How to Play texts were already out of date, and the new languages copy them as they are:
- `rules.goal.body` says "25 by default".
- `rules.money.body` says "at most 4 of each".
- `rules.streamers.body` mentions No Streamer.
- `rules.multiplayer.body` mentions Race and Synchronized.

Say if you want them rewritten.
