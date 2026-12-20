# Animated Emojis and Achievement Icons (19 December)

Menu: **Deck Party > Open Animated Emojis and Achievement Icons Guide**. You don't need to run Rebuild or Build Everything for either part.

---

## 1. Animated viewer emojis

The emojis that float up from viewers in the chat can now be the animated emojis from **90 Animated emojis 2D**. Each one plays its own animation while it rises and fades.

### Where

**Deck Party > Select Game Database > Stream Art > Viewer Emojis**. There is one box per mood:

| Mood | When the chat sends it |
|---|---|
| **Peaceful** | Calm streams (no Deplatform Risk) |
| **Argumentative** | Tense streams (some Deplatform Risk). Risky viewers lean this way. |
| **Angry** | One Deplatform Risk from the limit (the chat spams these) |

### Fastest setup (one click)

1. Press **Fill From the Emoji Pack**. It finds `90 Animated emojis 2D/Prefabs/Emojis` and sorts all 92 emojis by name.
2. Confirm the dialog (Peaceful 33, Argumentative 49, Angry 10).
3. Press Play. Your 6 placeholder sprites per mood are no longer used.

The default sort:

| Mood | Emojis |
|---|---|
| Peaceful (33) | angel, beg, cowboy, crazy, happy 01-07, hearts 01-02, hungry, kiss 01-04, party, smile 01-05, smile hands, smile money, smile tongue 01-04, stars, sunglasses, wink |
| Argumentative (49) | clown, cold, cry 01-03, dead, devil smile, exhaling, eyes, eyes spiral, nausea, nerdy face, nose, pocker face 01-02, roll eyes, sad 01-10, sceptic, sick 01-04, silence, sleep 01-02, surprise 01-08, teeth 01, think, tired 01, tricky 01-02, with monocle, zip |
| Angry (10) | angry 01-04, boom head, devil angry, disgust 01, hot, scream, vomit |

Argumentative is the biggest box: it holds 10 sad, 8 surprise and 4 sick faces. Thin it out if tense chats look too gloomy.

### Doing it by hand

- **Add:** drag prefabs from `Prefabs/Emojis` onto a mood box. Select several in the Project window to add them all, or drop the whole folder. A prefab that is already in that box isn't added twice.
- **Find:** click a cell to show the prefab in the Project window. Double-click selects it.
- **Move, copy or remove:** right-click a cell for **Move to …**, **Copy to …** (one emoji can be in two moods), **Remove** and **Select Prefab**. The small **x** removes it too.
- **Fill From Folder...** sorts any folder of UI emoji prefabs the same way.
- **Clear Animated** empties all three boxes, and the still sprites come back.
- Undo works for all of these.

**Use the right prefabs:**
- Use the ones in **Prefabs/Emojis**.
- Not the "Canvas Emoji …" versions in *Emojis in World Space Canvas*: they carry their own Canvas.
- Not the PSDs in *Art/Icons 512*: those are only pictures. The inspector uses them as the thumbnails.

### What the cell colours mean

- **Red:** it can't show and is skipped in game. The prefab is missing, isn't a UI prefab, or is a Canvas version.
- **Yellow:** it shows, but something is off:
  - a script is missing, or
  - it has no Animator, so it won't move.

  Hover the cell for details.

### Still sprites (fallback)

The old sprite lists are under **Still Sprites**. They are used only while all three animated boxes are empty. While any animated emoji is set they're greyed out, so placeholders never mix in with the animated ones.

### Settings

| Setting | What it does |
|---|---|
| **Animation Speed** | Speed of the emojis' own animations (1 = as made). Fast Animations in Settings doubles it, like everything else. |
| **Size** | Emoji size in px at 1080p. Yours is **50.2**, set for the placeholders. The pack's emojis are detailed, so try **64-80**. |
| **Rise / Lifetime** | How far they float and how long they last (unchanged). |
| **Calm / Tense / Heated Interval** | How often the chat sends one (unchanged). |

**FX Library > Viewer Emojis** still turns the effect off completely.

### How they play

- Each emoji starts above a random viewer's head, pops in, sways up and fades.
- Its animation runs the whole time. The pack's loops are about 1.3 s; yours last 1.8 s.
- They never block clicks on the avatars below them.
- Finished emojis are reused rather than rebuilt, so a heated chat stays cheap.
- Only you see them; they are never sent over the network.

### Things to know about the pack

- **Keep `90 Animated emojis 2D/Demo/Scripts/ParentFitter.cs`** if you delete the Demo folder (unity-chan and the demo scenes). Every emoji's Body uses that script. Without it the emojis still work, but Unity warns about a missing script and the cells turn yellow.
- Builds include only the emojis you assign, not the pack's 300 MB.
- The multiplayer emotes (Stream Art > Emotes) are unchanged and still sprites.

---

## 2. Achievement icons: already possible

Each achievement can already have its own icon. Every achievement looks the same right now because none are set yet:
- The UI Skin's achievement icon list is empty.
- **Default Icon** is empty too.

So the game falls back to the trophy it draws itself.

### Where

**Deck Party > Select UI Skin**, then the section **Achievements (icons, pop-up, screen)**. Near its bottom, open **Achievement icons (0 of 57 set)**.

- There is one row per achievement, grouped by section (Getting Started, Puzzles, Big Streams, …).
- Hover a name to see what it asks for and its id.
- **Icon** is the picture once it's unlocked.
- **Locked** is optional and shows before the unlock. Without it, the icon is shown greyed with **Locked Tint**.
- **Default Icon** is used by any row left empty.
- **Hidden Icon** is shown on secret achievements until they unlock (else a question mark).

### Setting all 57 in one go

1. Press **Copy File Names** (new). The clipboard gets one line per achievement, for example `achievement_stream_cash_40  Big Payday`, grouped by section.
2. Name your art files that way. Plain `stream_cash_40.png` or `ach_stream_cash_40.png` also work. Optional locked pictures end in `_locked` (`achievement_stream_cash_40_locked.png`).
3. Put them anywhere under Assets. Set their **Texture Type** to **Sprite (2D and UI)**: only sprites are found.
4. Press **Find by file name**. It fills only the empty rows, so icons you set by hand are kept.

Or drag a sprite onto any row's Icon field by hand.

### Where the icons show

- The unlock pop-up that slides in.
- **Main menu > Achievements**.

To see the pop-up with your icon, use **Deck Party > Achievements and Unlocks Tester** and press Unlock on an achievement.

Steam and Epic don't use these icons. They show the icons you upload to their own dashboards.
