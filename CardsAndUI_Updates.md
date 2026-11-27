# Cards and UI Updates (27 November 2026)

**Do this first in Unity:**

1. **Deck Party > Setup > Rebuild Scenes and UI Prefabs.** It removes the bonus badge from the viewer prefabs and the
   Lobby News panel from the lobby, and re-centres the lobby. Without it, both are hidden at runtime; nothing else needs it.
2. Nothing here changes the rules or the network protocol, so online players don't all need the new build at once.

---

## 1. Permanent bonuses: no tag on the viewer

- Viewers in chat no longer show the small pink "+1" badge for permanent bonuses (Checkout Code, Gen Z with Job, the
  Power User...).
- The score under the viewer already includes the bonus, so that's all you see during a stream.
- The bonus is in the viewer's **hover pop-up** as one line: *Permanent bonus: +2 Cash · +1 Influence*.

## 2. Lobby News is gone

- The multiplayer lobby no longer has the Lobby News panel. The players list already shows who joined.
- After the Rebuild, the **Players** and **Match settings** panels share the screen half and half.

## 3. Random Mix: at least 2 Trophy viewers

- **What I found:** Random Mix has drawn **3** Trophy viewers since the very first build. Nothing in the code could leave
  it with one.
- **What I added:** a hard minimum of 2 (`ScenarioCatalog.RandomMinTrophies`), so it can't drop below that even if the
  number drawn is ever lowered.
- **If you saw a shop with one Trophy, it was probably one of these:**
  - **Going Live**: the only preset set with a single Trophy viewer (Precocious Youth). Say if you want a second one there.
  - **The end of the shop grid**: Trophy viewers sort last and can sit below the fold. Scroll down, or use the shop
    filter's **Trophies** button.

## 4. Viewers shown as cards everywhere outside the chat

Viewer lists now use **the shop's card**:

- your own prefab (UI Skin > Shop > Card Prefab), or the built-in one;
- with the **price, the pile of card backs, the copies-left count and the sold-out stamp hidden**;
- showing what that copy scores, its permanent bonus included.

| Where | What it shows |
|---|---|
| **The Audience** (the menu bar button next to Menu) | Every card you own. Cards not available this stream (banned, or already left) are greyed out. Teams get two columns. |
| **Viewer pickers** | Remove a Viewer, Shoutout, Absolutely Not, New Attraction and Endless's Add a Viewer to the Shop. Identical copies are grouped as one card with **x2** where the copies-left number goes. |
| **The Temporary Ban picker** | After a deplatform. |
| **The waiting viewer** | The Approve / Deny panel in chat. |
| **The hidden auction's prize** | When it's a card. |

**The 3D tilt:**

- Hover an owned card and it **tilts toward the pointer in 3D**: the side under the pointer sinks away, with real
  perspective.
- It also grows a little, and eases back flat when you leave it.
- The gamepad selector counts as the pointer.
- Tune it in **UI Skin > Shop > Owned cards**: **Tilt** (degrees, 0 = off), **Perspective** (lower = stronger 3D) and
  **Hover growth**.

**Unchanged:** the viewers *in chat* stay round avatars, and so does the Server Down card (it shows the chat). The
character-set preview in the main menu still lists viewers as rows. Say if you want cards there too.

## 5. Greying out a card you can't buy (your question)

**The problem:** the veil is one rectangle over the card. It can't follow the card's rounded shape, and it can't reach
icons that stick out past the border.

**What I built instead:** the card greys out **itself**.

- Every picture and text in the card (portrait, frame, badges, icons, texts and their inline icons) is multiplied by
  one grey tint.
- Each part follows its own shape. Icons outside the border grey out too, and nothing outside the card does.
- It tints through the same channel a button's hover colour uses, so your colours and the UI Skin's are untouched and
  come back exactly when the card can be bought again.

It's the default now: **UI Skin > Shop > When a card can't be bought > Look = Grey Out**.

- **Grey-out tint** sets the colour; a lower alpha fades the card as well.
- **Veil** is still there if you prefer the old look.

**What to do with your card prefab:**

1. **Nothing is required.** In Grey Out mode the **CantBuyVeil** child is simply not shown. Keep it if you might switch
   back to Veil, or delete it.
2. **Parts that should keep their colours** when the card is greyed out (a glow, a coloured stamp, an effect): add the
   component **Deck Party > Grey Out Ignore** to that object (Add Component, search *Grey Out Ignore*). Its children keep
   their colours too. The price (red when you can't afford it), the copies-left number and the sold-out stamp keep
   theirs already.
3. **If you'd rather keep a veil:**
   - give the veil the **same 9-sliced sprite as the card's background**, so it follows the card's shape;
   - stretch it over the card's body only;
   - accept that it can't cover the icons outside the border. That's why Grey Out is the better fit.

## 6. Stretched button pictures

**The cause:**

- An icon drawn with **Image Type = Sliced** (or Tiled) ignores "keep proportions" in Unity.
- Some UI Skin entries had Sliced: entries filled by name, or art with 9-slice borders set in the Sprite Editor.
- Two scripts set the shop buttons' icons, and **whichever ran last** decided whether the art was squeezed. That's why it
  wasn't consistent.

**The fix:**

- **Icons always draw as one picture in their own proportions**: in every UI Skin icon slot, on the shop buttons, and on
  the Go Live Ready icon. They fit inside their square without stretching.
- **Shop button backgrounds (UI Skin > Shop > a button > Background art):**
  - art **with** 9-slice borders stretches cleanly, as before;
  - art **without** borders now keeps its proportions: the button takes the art's shape at the button's height;
  - if you type a **Width** yourself, the button uses it.

**For your art:**

- icons: any shape, transparent background;
- button backgrounds: set 9-slice borders in the Sprite Editor if the button should stretch to fit.

## 7. Checklist for your shop card prefab

The same prefab is now used in the shop **and** as the owned card. To work well in both:

- **Keep the shop-only parts separate:** **Price**, **PileCard 1-3**, **CopiesLeft** and **SoldOut** are switched off
  on owned cards. Don't put anything that must always show (the name, the stats, the portrait) inside those objects.
- **CopiesLeft** also shows **x2** on a picker card grouping two copies. Make sure it reads well with a short number.
- **Give the root a fixed size** (Width and Height with its anchors together, e.g. 180 x 252), as before. That's its
  design size everywhere. The shop's card proportions (UI Skin > Shop > Card Aspect, or the prefab's own) apply to the
  owned cards too.
- **For the 3D tilt:**
  - keep everything as children of the card root;
  - the tilt bends Images, RawImages and TextMeshPro texts (with their inline icons), and your Inner Outline / Colour
    Swipe effects too;
  - a **Mask** or **RectMask2D** inside the card still clips to its flat rectangle, so at a strong tilt the masked art
    can show a straight edge. Keep masks a little inside the card's border, or lower **Tilt**.
- **Don't add a Canvas** to the card or its parts. A nested Canvas draws separately and won't tilt with the card.
- **Grey Out Ignore** on anything that must keep its colours (section 5).
- Check the prefab with the **prefab check in UI Skin > Shop**, as before.

## 8. Try it

- [ ] A Gen Z with Job (or a Power User bought late) in chat shows just its score under it, and its hover pop-up has one
      "Permanent bonus" line.
- [ ] Multiplayer lobby: no Lobby News; after the Rebuild, Players and Settings fill the screen.
- [ ] Random Mix: count the Trophy viewers at the end of the shop: always 3.
- [ ] The Audience: every card looks like a shop card with no price and no pile.
  - [ ] Hovering tilts it in 3D and grows it a little.
  - [ ] During a stream, banned or departed viewers are greyed out.
- [ ] Remove a Viewer and Shoutout show cards; copies are grouped as x2; clicking a card picks it.
- [ ] A deplatform's Temporary Ban picker shows cards.
- [ ] Peek with a Cybersecurity Engineer: the waiting viewer is a card.
- [ ] Shop: a card you can't afford greys out completely, including icons outside the border; its price stays red.
  - [ ] Switch UI Skin > Shop > Look to Veil: the old veil comes back.
- [ ] Shop toolbar: non-square icon art keeps its proportions.

## 9. Where things are

| | |
|---|---|
| Owned cards | `Runtime/UI/Common/OwnedCards.cs`, `CollectionCard.cs`, `ShopItemView.BindOwned` |
| 3D tilt | `Runtime/UI/Common/CardTilt3D.cs`, `CardTiltMesh.cs`; settings in `ShopLook` (ownedCardTilt / Perspective / Lift) |
| Grey-out | `Runtime/UI/Common/CardGreyOut.cs`, `GreyOutIgnore.cs`, `ShopItemView.SetUnavailable`; `ShopLook.cantBuyLook` / `cantBuyTint` |
| Panels using owned cards | `RolodexView`, `GuestPickerView`, `RaidBlameView`, `PartyControlsView.ShowPeeked`, `AuctionView` |
| Icon proportions | `SkinnedImage.Apply` (icons always Simple + preserve aspect), `ShopButtonSkin` (icons, and background art without borders) |
| Bonus badge | Removed in `DeckPartyAssets` (prefab builders), hidden in `GuestCardView.ShowGuest`; tooltip line in `GuestVisuals.Tooltip` |
| Lobby | `MainMenuSceneBuilder` (no news panel, panels half and half), `LobbyScreen.HideLobbyNews` |
| Random Mix | `ScenarioCatalog.RandomMinTrophies` |
