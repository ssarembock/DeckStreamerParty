using System;
using System.Collections.Generic;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// The Custom Set pop-up (2026-11-29): every viewer card that can be in a shop, in two sections (viewers, then Trophy
    /// viewers). Each click moves a card on through three states (2026-12-30): not picked (darkened), picked, picked and on
    /// discount for the whole game (the card's Discount Badge), then back to not picked. Darkened or not is the only picked
    /// mark (no outline or tick since 2026-12-30). Loyal Fan and Fish are always in (tagged "Always in"; a click puts them on
    /// discount or off it), and Use This Set stays off until at least one Trophy viewer is picked. The set is saved
    /// (<see cref="CustomSetStore"/>) when it's used, so the pop-up opens on it next time, also after a restart.
    /// <para>Opened from the character set screen (the Custom Set entry and its Edit Set button) and from the lobby's
    /// Character Set selector (the host edits; the other players see the host's set, read-only). Built at runtime under the
    /// scene's dialog (no Rebuild), coloured from UI Skin > Custom set pop-up (<see cref="CustomSetLook"/>); the cards are the
    /// shop's card (UI Skin > Shop > Card prefab, or the built-in one) with their hover pop-ups.</para>
    /// </summary>
    public sealed class CustomSetView : MonoBehaviour
    {
        // ================================================================== opening

        static CustomSetView s_Instance;

        public static bool IsOpen => s_Instance != null && s_Instance.m_Open;

        /// <summary>
        /// Opens the pop-up on <paramref name="current"/> to edit it. Use This Set saves the set and calls
        /// <paramref name="onConfirm"/> with it (made playable, with its discounts); Cancel and Esc change nothing.
        /// </summary>
        public static void Edit(CustomSetChoice current, Action<CustomSetChoice> onConfirm)
        {
            var view = Get();
            if (view != null) view.Show(current, onConfirm, false);
        }

        /// <summary>Shows a set without changing it (the host's custom set, seen by the other players in the lobby).</summary>
        public static void View(CustomSetChoice set)
        {
            var view = Get();
            if (view != null) view.Show(set, null, true);
        }

        /// <summary>The set being looked at (read-only) changed, e.g. the host edited it: shows the new one.</summary>
        public static void RefreshView(CustomSetChoice set)
        {
            if (!IsOpen || !s_Instance.m_ReadOnly) return;
            s_Instance.SetPicked(set);
            s_Instance.RefreshAll();
        }

        /// <summary>Closes the pop-up without using the set (Esc, Back, the screen closing). True when it was open.</summary>
        public static bool Cancel()
        {
            if (!IsOpen) return false;
            s_Instance.Close();
            return true;
        }

        static CustomSetView Get()
        {
            if (s_Instance != null) return s_Instance;
            var parent = FindLayer(out int sibling);
            if (parent == null) return null;
            var rect = UiFactory.Rect("CustomSet", parent);
            UiFactory.Stretch(rect);
            if (sibling >= 0) rect.SetSiblingIndex(sibling);
            s_Instance = rect.gameObject.AddComponent<CustomSetView>();
            s_Instance.Build();
            return s_Instance;
        }

        /// <summary>Just under the scene's dialog (so a dialog and the hover pop-ups show above it), or a canvas of its own.</summary>
        static Transform FindLayer(out int sibling)
        {
            sibling = -1;
            var dialog = ModalDialog.Host;
            if (dialog != null && dialog.parent != null)
            {
                sibling = dialog.GetSiblingIndex();
                return dialog.parent;
            }
            var go = new GameObject("CustomSetCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 95;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            return go.transform;
        }

        // ================================================================== state

        const float Padding = 36f;
        const float TitleTop = 24f;
        const float TitleHeight = 56f;
        const float HintHeight = 34f;
        const float HeaderBottom = 128f;
        const float FooterHeight = 112f;
        const float ButtonHeight = 66f;
        const float SectionHeadHeight = 46f;
        /// <summary>The fallback's chip size (no card prefab known yet: a scene from before the menu knew the built-in card).</summary>
        static readonly Vector2 ChipSize = new Vector2(230f, 64f);
        /// <summary>Seconds a short note (Loyal Fan and Fish are always in) replaces the count at the bottom.</summary>
        const float NoteSeconds = 2.4f;
        /// <summary>Room above the first row for the "Always in" tag, which sits over the top edge of Loyal Fan and Fish.</summary>
        const float TagRoom = 18f;

        sealed class Entry
        {
            public GuestType Type;
            public bool Locked;
            public bool CanDiscount;
            public RectTransform Holder;
            public CollectionCard Card;
            public PopUpButton Chip;
            public CanvasGroup ChipGroup;
            /// <summary>"Always in" on Loyal Fan and Fish.</summary>
            public RectTransform Tag;
            public Image TagFill;
            public TMP_Text TagLabel;
            /// <summary>"Sale" on a discounted card whose card prefab has no Discount Badge of its own (and on the name chips).</summary>
            public RectTransform SaleTag;
            public Image SaleTagFill;
            public TMP_Text SaleTagLabel;
        }

        sealed class Section
        {
            public RectTransform Head;
            public TMP_Text Heading;
            public TMP_Text Count;
            public RectTransform Grid;
            public readonly List<Entry> Entries = new List<Entry>();
        }

        bool m_Built;
        bool m_Open;
        bool m_ReadOnly;
        Action<CustomSetChoice> m_OnConfirm;
        readonly HashSet<GuestType> m_Picked = new HashSet<GuestType>();
        /// <summary>Picked viewers on discount for the whole game (2026-12-30; always a subset of the picked ones).</summary>
        readonly HashSet<GuestType> m_Discounted = new HashSet<GuestType>();
        GameObject m_Source;
        bool m_UsesCards;

        RectTransform m_Layer;
        RectTransform m_Card;
        SiteAreaTag m_AreaTag;
        Image m_Backdrop, m_Fill, m_Border, m_TopLine, m_BottomLine;
        TMP_Text m_Title, m_Hint, m_Status;
        TooltipTrigger m_UseTip, m_StatusTip;
        /// <summary>The counts at the bottom in words (the hover pop-up on the icons), or null while a warning shows.</summary>
        string m_StatusWords;
        ScrollRect m_Scroll;
        RectTransform m_Content;
        Image m_ScrollHandle;
        readonly Section[] m_Sections = { new Section(), new Section() };
        PopUpButton m_Clear, m_Everyone, m_Cancel, m_Use;
        float m_NoteUntil;
        string m_Note;

        void OnDestroy()
        {
            UISkin.SkinChanged -= OnSkinChanged;
            if (s_Instance == this) s_Instance = null;
        }

        // ================================================================== showing

        void Show(CustomSetChoice set, Action<CustomSetChoice> onConfirm, bool readOnly)
        {
            m_ReadOnly = readOnly;
            m_OnConfirm = onConfirm;
            m_NoteUntil = 0f;
            EnsureEntries();
            SetPicked(set);

            m_Title.text = Loc.Get(readOnly ? "custom.title_host" : "custom.title");
            m_Hint.text = Loc.Get(readOnly ? "custom.hint_host" : "custom.hint");
            m_Clear.gameObject.SetActive(!readOnly);
            m_Everyone.gameObject.SetActive(!readOnly);
            m_Cancel.gameObject.SetActive(!readOnly);
            // Captions are read on every opening, so a language changed since shows.
            m_Clear.SetCaption(Loc.Get("custom.clear"));
            m_Everyone.SetCaption(Loc.Get("custom.everyone"));
            m_Cancel.SetCaption(Loc.Get("common.cancel"));
            m_Sections[0].Heading.text = Loc.Get("custom.viewers_heading");
            m_Sections[1].Heading.text = Loc.Get("custom.trophies_heading");
            string alwaysIn = Loc.Get("custom.always_in");
            string sale = Loc.Get("shop.sale_tag");
            foreach (var section in m_Sections)
                foreach (var entry in section.Entries)
                {
                    if (entry.TagLabel != null) entry.TagLabel.text = alwaysIn;
                    if (entry.SaleTagLabel != null) entry.SaleTagLabel.text = sale;
                }

            bool wasOpen = m_Open;
            m_Open = true;
            m_Layer.gameObject.SetActive(true);
            KeepUnderDialog();
            // Looking at the host's set, the cards can't be clicked (no press feedback either).
            foreach (var section in m_Sections)
                foreach (var entry in section.Entries)
                    if (entry.Card != null) entry.Card.ShowType(entry.Type, !readOnly);
            Layout();
            Paint();
            RefreshAll();
            m_Scroll.verticalNormalizedPosition = 1f;
            if (!wasOpen) UITween.PopIn(this, m_Card, 0.2f, 0f, 0.92f);
        }

        void Close()
        {
            m_Open = false;
            m_OnConfirm = null;
            TooltipView.Hide();
            if (m_Layer != null) m_Layer.gameObject.SetActive(false);
        }

        void SetPicked(CustomSetChoice set)
        {
            m_Picked.Clear();
            m_Discounted.Clear();
            var playable = CustomSets.Sanitise(set);
            foreach (var type in playable.Viewers) m_Picked.Add(type);
            foreach (var type in playable.Discounted) m_Discounted.Add(type);
        }

        bool IsPicked(Entry entry) => entry.Locked || m_Picked.Contains(entry.Type);

        bool IsDiscounted(Entry entry) => IsPicked(entry) && m_Discounted.Contains(entry.Type);

        /// <summary>The set as it stands in the pop-up: the picked viewers (shop order) and the ones on discount.</summary>
        CustomSetChoice PickedChoice()
        {
            var choice = new CustomSetChoice();
            foreach (var section in m_Sections)
                foreach (var entry in section.Entries)
                {
                    if (!IsPicked(entry)) continue;
                    choice.Viewers.Add(entry.Type);
                    if (IsDiscounted(entry)) choice.Discounted.Add(entry.Type);
                }
            return choice;
        }

        // ================================================================== input

        /// <summary>
        /// A click moves the card on (2026-12-30): not picked -> picked -> picked on discount -> not picked. A card that can't
        /// be discounted (it would cost the same) skips the discount. Loyal Fan and Fish can't leave the set, so they go
        /// picked -> on discount -> picked, with a note that they're in every set.
        /// </summary>
        void Toggle(Entry entry)
        {
            if (m_ReadOnly || entry == null) return;
            var type = entry.Type;
            if (entry.Locked)
            {
                if (entry.CanDiscount && !m_Discounted.Contains(type))
                {
                    m_Discounted.Add(type);
                    UITween.Punch(this, entry.Holder, 0.06f, 0.16f);
                    RefreshAll();
                    return;
                }
                // Back off discount, or nothing to change: Loyal Fan and Fish are in every set, so say so instead of taking
                // them out.
                bool wasDiscounted = m_Discounted.Remove(type);
                if (!wasDiscounted) AudioService.Play(Sfx.Error);
                ShowNote(Loc.Get("custom.locked_note"));
                UITween.Punch(this, entry.Holder, 0.05f, 0.18f);
                if (wasDiscounted) RefreshAll();
                return;
            }

            if (!m_Picked.Contains(type)) m_Picked.Add(type);
            else if (entry.CanDiscount && !m_Discounted.Contains(type)) m_Discounted.Add(type);
            else
            {
                m_Picked.Remove(type);
                m_Discounted.Remove(type);
            }
            UITween.Punch(this, entry.Holder, 0.06f, 0.16f);
            RefreshAll();
        }

        /// <summary>Select All picks every viewer (discounts kept); Clear All takes every one out, discounts too.</summary>
        void PickAll(bool on)
        {
            if (m_ReadOnly) return;
            if (!on)
            {
                m_Picked.Clear();
                m_Discounted.Clear();
            }
            else
                foreach (var section in m_Sections)
                    foreach (var entry in section.Entries) m_Picked.Add(entry.Type);
            RefreshAll();
        }

        void Confirm()
        {
            if (m_ReadOnly)
            {
                Close();
                return;
            }
            var choice = PickedChoice();
            if (!CustomSets.IsValid(choice.Viewers))
            {
                AudioService.Play(Sfx.Error);
                ShowNote(Loc.Get("custom.need_trophy", "count", CustomSets.MinTrophies));
                return;
            }
            choice = CustomSets.Sanitise(choice);
            CustomSetStore.Save(choice);
            var callback = m_OnConfirm;
            Close();
            callback?.Invoke(choice);
        }

        void ShowNote(string note)
        {
            m_Note = note;
            m_NoteUntil = Time.unscaledTime + NoteSeconds;
            RefreshStatus();
        }

        void Update()
        {
            if (!m_Open) return;
            if (m_NoteUntil > 0f && Time.unscaledTime >= m_NoteUntil)
            {
                m_NoteUntil = 0f;
                RefreshStatus();
            }
            if (InputHelper.IsTyping || ModalDialog.IsOpen) return;
            if (InputHelper.Pressed(HotKey.Enter)) Confirm();
        }

        // ================================================================== refreshing

        void RefreshAll()
        {
            var look = CustomSetLook.OrDefault;
            for (int s = 0; s < m_Sections.Length; s++)
            {
                var section = m_Sections[s];
                int picked = 0, shown = 0;
                foreach (var entry in section.Entries)
                {
                    bool on = IsPicked(entry);
                    if (on) picked++;
                    // Looking at the host's set: only the cards in it.
                    bool visible = !m_ReadOnly || on;
                    if (entry.Holder.gameObject.activeSelf != visible) entry.Holder.gameObject.SetActive(visible);
                    if (visible) shown++;
                    PaintEntry(entry, on, look);
                }
                section.Head.gameObject.SetActive(shown > 0);
                section.Grid.gameObject.SetActive(shown > 0);
                section.Count.text = m_ReadOnly ? picked.ToString() : Loc.Get("custom.section_count", "picked", picked, "total", section.Entries.Count);
            }
            RefreshStatus();
        }

        void RefreshStatus()
        {
            var look = CustomSetLook.OrDefault;
            var list = PickedChoice().Viewers;
            bool valid = CustomSets.IsValid(list);
            m_Use.Button.interactable = m_ReadOnly || valid;
            m_StatusWords = null;
            if (m_NoteUntil > 0f)
            {
                m_Status.text = m_Note;
                m_Status.color = look.warningColour;
                return;
            }
            if (!m_ReadOnly && !valid)
            {
                m_Status.text = Loc.Get("custom.need_trophy", "count", CustomSets.MinTrophies);
                m_Status.color = look.warningColour;
                return;
            }
            // Just the icons and the numbers (2026-11-30): viewers in the shop, then Trophy viewers.
            int trophies = CustomSets.CountTrophies(list);
            m_Status.text = $"<size=130%>{GameIcons.AudienceTagIn(look.Text)}</size> {list.Count}        <size=130%>{GameIcons.Tag(ResourceIcon.Plays)}</size> {trophies}";
            m_Status.color = look.Text;
            m_StatusWords = Loc.Get("custom.status", "count", list.Count, "trophies", trophies);
        }

        /// <summary>
        /// A card's state (2026-12-30): not picked = darkened, picked = as it is, on discount = as it is with its Discount Badge
        /// (or this pop-up's "Sale" tag when the card prefab has none). No outline or tick.
        /// </summary>
        void PaintEntry(Entry entry, bool picked, CustomSetLook look)
        {
            entry.Tag.gameObject.SetActive(entry.Locked);
            if (entry.Locked)
            {
                entry.TagFill.color = look.LockedTagFill;
                entry.TagLabel.color = look.LockedTagText;
            }

            bool discounted = picked && IsDiscounted(entry);
            if (entry.Card != null) entry.Card.SetSale(discounted);
            bool ownTag = discounted && (entry.Card == null || !entry.Card.HasSaleBadge);
            entry.SaleTag.gameObject.SetActive(ownTag);
            if (ownTag)
            {
                entry.SaleTagFill.color = look.DiscountTagFill;
                entry.SaleTagLabel.color = look.DiscountTagText;
            }

            // Looking at the host's set, every card shown is in it: nothing is darkened.
            bool faded = !picked && !m_ReadOnly;
            if (entry.Card != null && entry.Card.Item != null) entry.Card.Item.SetDimmed(faded, look.UnpickedTint);
            if (entry.ChipGroup != null) entry.ChipGroup.alpha = faded ? Mathf.Clamp(look.UnpickedTint.a * 0.8f, 0.2f, 1f) : 1f;
        }

        void OnSkinChanged()
        {
            if (!m_Built || this == null) return;
            Paint();
            if (!m_Open) return;
            Layout();
            RefreshAll();
        }

        /// <summary>Colours the pop-up, its texts and buttons from UI Skin > Custom set pop-up (unticked: its Site Colours panel).</summary>
        void Paint()
        {
            if (!m_Built) return;
            var look = CustomSetLook.OrDefault;
            if (m_AreaTag != null && m_AreaTag.Area != look.coloursFrom) m_AreaTag.Area = look.coloursFrom;
            m_Backdrop.color = look.backdrop;
            m_Fill.sprite = look.panelArt != null ? look.panelArt : RuntimeSprites.Rounded;
            m_Fill.type = Image.Type.Sliced;
            m_Fill.color = look.PanelFill;
            m_Border.enabled = look.panelBorder;
            m_Border.color = look.PanelBorder;
            m_TopLine.color = look.Divider;
            m_BottomLine.color = look.Divider;
            m_Title.color = look.Title;
            m_Hint.color = look.SecondaryText;
            if (m_ScrollHandle != null) m_ScrollHandle.color = look.Divider;
            foreach (var section in m_Sections)
            {
                section.Heading.color = look.Section;
                section.Count.color = look.SecondaryText;
            }

            look.ButtonColours(out var fill, out var border, out var text);
            look.MainButtonColours(out var mainFill, out var mainBorder, out var mainText);
            m_Clear.Paint(look.buttons, fill, border, text);
            m_Everyone.Paint(look.buttons, fill, border, text);
            m_Cancel.Paint(look.buttons, fill, border, text);
            m_Use.Paint(look.mainButton, mainFill, mainBorder, mainText);
            PaintConfirmIcon(look, mainText);
            foreach (var section in m_Sections)
                foreach (var entry in section.Entries)
                    if (entry.Chip != null) entry.Chip.Paint(look.buttons, fill, border, text);
        }

        /// <summary>
        /// The confirm button's tick (2026-11-30: no words): UI Skin > Custom set pop-up > Tick picture in its own colours, else
        /// the UI Skin's Tick icon (Approve, Confirm, Ready; its placeholder in the button's caption colour), else a built-in tick.
        /// </summary>
        void PaintConfirmIcon(CustomSetLook look, Color caption)
        {
            float size = Mathf.Clamp(look.confirmIconSize, 16f, ButtonHeight - 8f);
            if (look.confirmIcon != null)
            {
                m_Use.SetIcon(look.confirmIcon, Color.white, size);
                return;
            }
            var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
            var tick = skin != null ? skin.GetSprite(SkinSlot.IconCheck) : null;
            if (tick != null) m_Use.SetIcon(tick, GameIcons.SlotTint(SkinSlot.IconCheck, caption), size);
            else m_Use.SetIcon(RuntimeSprites.Tick, caption, size);
        }

        /// <summary>The pop-up's size (UI Skin, shrunk to fit the screen) and the cards' cell size.</summary>
        void Layout()
        {
            var look = CustomSetLook.OrDefault;
            var area = m_Layer.rect.size;
            var size = new Vector2(Mathf.Max(900f, look.size.x), Mathf.Max(600f, look.size.y));
            if (area.x > 1f && area.y > 1f)
                size = new Vector2(Mathf.Min(size.x, area.x - 40f), Mathf.Min(size.y, area.y - 40f));
            m_Card.sizeDelta = size;

            float spacing = Mathf.Max(8f, look.cardSpacing);
            var cell = m_UsesCards ? OwnedCards.Size(Mathf.Max(60f, look.cardWidth)) : ChipSize;
            // Room above the first row for the "Always in" tag over Loyal Fan's and Fish's top edge.
            int top = Mathf.RoundToInt(Mathf.Max(spacing * 0.6f, TagRoom));
            int side = Mathf.RoundToInt(spacing * 0.6f);
            foreach (var section in m_Sections)
            {
                if (!section.Grid.TryGetComponent<GridLayoutGroup>(out var grid)) continue;
                grid.cellSize = cell;
                grid.spacing = new Vector2(spacing, spacing);
                grid.padding = new RectOffset(side, side, top, Mathf.RoundToInt(spacing));
            }
        }

        // ================================================================== building

        void Build()
        {
            if (m_Built) return;
            m_Built = true;
            var root = (RectTransform)transform;

            m_Layer = UiFactory.Rect("Layer", root);
            UiFactory.Stretch(m_Layer);
            // The dim backdrop catches every click: nothing under the pop-up can be used while it's up.
            m_Backdrop = UiFactory.Image("Backdrop", m_Layer, new Color(0f, 0f, 0f, 0.6f), RuntimeSprites.Square);
            UiFactory.Stretch(m_Backdrop.rectTransform);
            m_Backdrop.raycastTarget = true;

            m_Card = UiFactory.Rect("Card", m_Layer);
            m_Card.anchorMin = m_Card.anchorMax = new Vector2(0.5f, 0.5f);
            m_Card.pivot = new Vector2(0.5f, 0.5f);
            // A Site Colours panel (Pop-ups unless the UI Skin says otherwise), so the cards inside follow the same colours.
            m_AreaTag = m_Card.gameObject.AddComponent<SiteAreaTag>();
            m_AreaTag.Area = CustomSetLook.OrDefault.coloursFrom;
            m_Fill = UiFactory.Image("Fill", m_Card, SitePalette.Surface, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(m_Fill.rectTransform);
            m_Fill.raycastTarget = true;
            m_Border = UiFactory.Image("Border", m_Card, SitePalette.Outline, RuntimeSprites.RoundedFrame, true);
            m_Border.pixelsPerUnitMultiplier = 1.4f;
            UiFactory.Stretch(m_Border.rectTransform);

            m_Title = UiFactory.Text("Title", m_Card, 40f, SitePalette.Text, TextAlignmentOptions.Center, true);
            m_Title.fontStyle = FontStyles.Bold;
            Band(m_Title.rectTransform, TitleTop, TitleHeight);
            m_Hint = UiFactory.Text("Hint", m_Card, 22f, SitePalette.TextDim, TextAlignmentOptions.Center);
            m_Hint.textWrappingMode = TextWrappingModes.Normal;
            Band(m_Hint.rectTransform, TitleTop + TitleHeight, HintHeight + 10f);
            m_TopLine = UiFactory.Image("TopLine", m_Card, SitePalette.Divider, RuntimeSprites.Square);
            Band(m_TopLine.rectTransform, HeaderBottom, 3f);

            BuildScroll();
            for (int i = 0; i < m_Sections.Length; i++) BuildSection(m_Sections[i], i == 1);

            m_BottomLine = UiFactory.Image("BottomLine", m_Card, SitePalette.Divider, RuntimeSprites.Square);
            var bottomLine = m_BottomLine.rectTransform;
            bottomLine.anchorMin = new Vector2(0f, 0f);
            bottomLine.anchorMax = new Vector2(1f, 0f);
            bottomLine.pivot = new Vector2(0.5f, 0f);
            bottomLine.offsetMin = new Vector2(Padding, FooterHeight - 3f);
            bottomLine.offsetMax = new Vector2(-Padding, FooterHeight);

            BuildFooter();

            m_Layer.gameObject.SetActive(false);
            Paint();
            UISkin.SkinChanged += OnSkinChanged;
        }

        void BuildScroll()
        {
            var scrollRect = UiFactory.Rect("Viewers", m_Card);
            scrollRect.anchorMin = Vector2.zero;
            scrollRect.anchorMax = Vector2.one;
            scrollRect.offsetMin = new Vector2(Padding * 0.6f, FooterHeight + 6f);
            scrollRect.offsetMax = new Vector2(-Padding * 0.6f, -(HeaderBottom + 8f));
            // A see-through graphic so the wheel scrolls anywhere over the list, also between cards.
            var hit = scrollRect.gameObject.AddComponent<HitArea>();
            hit.raycastTarget = true;
            m_Scroll = scrollRect.gameObject.AddComponent<ScrollRect>();
            m_Scroll.horizontal = false;
            m_Scroll.vertical = true;
            m_Scroll.movementType = ScrollRect.MovementType.Clamped;
            m_Scroll.scrollSensitivity = 40f;
            m_Scroll.inertia = true;
            m_Scroll.decelerationRate = 0.12f;

            var viewport = UiFactory.Rect("Viewport", scrollRect);
            UiFactory.Place(viewport, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-18f, 0f));
            viewport.gameObject.AddComponent<RectMask2D>();
            m_Content = UiFactory.Rect("Content", viewport);
            m_Content.anchorMin = new Vector2(0f, 1f);
            m_Content.anchorMax = new Vector2(1f, 1f);
            m_Content.pivot = new Vector2(0.5f, 1f);
            m_Content.offsetMin = Vector2.zero;
            m_Content.offsetMax = Vector2.zero;
            var layout = m_Content.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 6f;
            layout.padding = new RectOffset(4, 4, 6, 10);
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            var fit = m_Content.gameObject.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            m_Scroll.viewport = viewport;
            m_Scroll.content = m_Content;

            var bar = UiFactory.Image("Scrollbar", scrollRect, new Color(0f, 0f, 0f, 0f), RuntimeSprites.Rounded, true);
            bar.rectTransform.anchorMin = new Vector2(1f, 0f);
            bar.rectTransform.anchorMax = new Vector2(1f, 1f);
            bar.rectTransform.pivot = new Vector2(1f, 0.5f);
            bar.rectTransform.sizeDelta = new Vector2(10f, 0f);
            bar.raycastTarget = true;
            var sliding = UiFactory.Rect("Sliding Area", bar.rectTransform);
            UiFactory.Stretch(sliding);
            m_ScrollHandle = UiFactory.Image("Handle", sliding, SitePalette.Divider, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(m_ScrollHandle.rectTransform);
            m_ScrollHandle.raycastTarget = true;
            var scrollbar = bar.gameObject.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            scrollbar.handleRect = m_ScrollHandle.rectTransform;
            scrollbar.targetGraphic = m_ScrollHandle;
            var navigation = scrollbar.navigation;
            navigation.mode = Navigation.Mode.None;
            scrollbar.navigation = navigation;
            m_Scroll.verticalScrollbar = scrollbar;
            m_Scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;
        }

        void BuildSection(Section section, bool trophies)
        {
            section.Head = UiFactory.Rect(trophies ? "TrophiesHead" : "ViewersHead", m_Content);
            var element = section.Head.gameObject.AddComponent<LayoutElement>();
            element.minHeight = SectionHeadHeight;
            element.preferredHeight = SectionHeadHeight;
            var row = section.Head.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 14f;
            row.padding = new RectOffset(10, 10, 0, 0);
            row.childAlignment = TextAnchor.LowerLeft;
            row.childControlWidth = true;
            row.childControlHeight = true;
            row.childForceExpandWidth = false;
            row.childForceExpandHeight = true;

            section.Heading = UiFactory.Text("Heading", section.Head, 28f, SitePalette.Text, TextAlignmentOptions.BottomLeft, true);
            // Headings in sentence case (the header font's capitals are for titles).
            section.Heading.fontStyle = FontStyles.Bold;
            section.Heading.enableAutoSizing = false;
            section.Heading.textWrappingMode = TextWrappingModes.NoWrap;
            section.Heading.text = Loc.Get(trophies ? "custom.trophies_heading" : "custom.viewers_heading");
            section.Count = UiFactory.Text("Count", section.Head, 22f, SitePalette.TextDim, TextAlignmentOptions.BottomLeft);
            section.Count.enableAutoSizing = false;
            section.Count.textWrappingMode = TextWrappingModes.NoWrap;
            var countFit = section.Count.gameObject.AddComponent<LayoutElement>();
            countFit.flexibleWidth = 1f;

            section.Grid = UiFactory.Rect(trophies ? "Trophies" : "Viewers", m_Content);
            var grid = section.Grid.gameObject.AddComponent<GridLayoutGroup>();
            grid.childAlignment = TextAnchor.UpperCenter;
            grid.constraint = GridLayoutGroup.Constraint.Flexible;
            grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        }

        void BuildFooter()
        {
            const float side = 190f, main = 170f, gap = 14f;
            float y = (FooterHeight - ButtonHeight) * 0.5f;
            m_Clear = PopUpButton.Create(m_Card, "Clear", Loc.Get("custom.clear"), side, ButtonHeight, () => PickAll(false), 24f, false);
            Anchor(m_Clear.Rect, new Vector2(0f, 0f), new Vector2(Padding, y));
            m_Everyone = PopUpButton.Create(m_Card, "Everyone", Loc.Get("custom.everyone"), side, ButtonHeight, () => PickAll(true), 24f, false);
            Anchor(m_Everyone.Rect, new Vector2(0f, 0f), new Vector2(Padding + side + gap, y));
            // The confirm button is a tick with no words (2026-11-30); its hover pop-up says what it does.
            m_Use = PopUpButton.Create(m_Card, "Use", Loc.Get("custom.use"), main, ButtonHeight, Confirm, 26f, false);
            m_UseTip = m_Use.gameObject.AddComponent<TooltipTrigger>();
            m_UseTip.Provider = () => Loc.Get(m_ReadOnly ? "common.close" : "custom.use");
            Anchor(m_Use.Rect, new Vector2(1f, 0f), new Vector2(-Padding, y));
            m_Cancel = PopUpButton.Create(m_Card, "Cancel", Loc.Get("common.cancel"), side, ButtonHeight, Close, 24f, false);
            Anchor(m_Cancel.Rect, new Vector2(1f, 0f), new Vector2(-(Padding + main + gap), y));
            // Gamepad: the pop-up opens with Use This Set highlighted (above anything on the screen under it).
            PadDefaultFocus.Mark(m_Use.Button, 90);

            m_Status = UiFactory.Text("Status", m_Card, 24f, SitePalette.Text, TextAlignmentOptions.Center);
            m_Status.textWrappingMode = TextWrappingModes.Normal;
            m_Status.fontSizeMin = 16f;
            // The counts are icons and numbers: hovering them says it in words.
            m_Status.raycastTarget = true;
            m_StatusTip = m_Status.gameObject.AddComponent<TooltipTrigger>();
            m_StatusTip.Provider = () => m_StatusWords;
            var status = m_Status.rectTransform;
            status.anchorMin = new Vector2(0f, 0f);
            status.anchorMax = new Vector2(1f, 0f);
            status.pivot = new Vector2(0.5f, 0f);
            float left = Padding + side * 2f + gap * 2f;
            float right = Padding + main + side + gap * 2f;
            status.offsetMin = new Vector2(left, y);
            status.offsetMax = new Vector2(-right, y + ButtonHeight);
        }

        /// <summary>Builds a card (or, with no card prefab known, a chip with the name) for every viewer a set can hold.</summary>
        void EnsureEntries()
        {
            var source = OwnedCards.Source;
            bool haveEntries = m_Sections[0].Entries.Count + m_Sections[1].Entries.Count > 0;
            if (haveEntries && source == m_Source) return;
            // UI Skin > Shop's card changed since: start again with the new one.
            foreach (var section in m_Sections)
            {
                foreach (var entry in section.Entries)
                    if (entry.Holder != null) Destroy(entry.Holder.gameObject);
                section.Entries.Clear();
            }
            m_Source = source;
            m_UsesCards = source != null;

            foreach (var type in CustomSets.Choices())
            {
                var section = m_Sections[CustomSets.IsTrophy(type) ? 1 : 0];
                var entry = m_UsesCards ? MakeCard(section.Grid, type) : MakeChip(section.Grid, type);
                if (entry == null) continue;
                entry.Locked = CustomSets.IsLocked(type);
                entry.CanDiscount = CustomSets.CanDiscount(type);
                AddMarks(entry);
                section.Entries.Add(entry);
            }
        }

        Entry MakeCard(RectTransform grid, GuestType type)
        {
            var card = CollectionCard.Create(grid, type.ToString());
            if (card == null) return null;
            var entry = new Entry { Type = type, Holder = card.Rect, Card = card };
            card.ShowType(type, true);
            card.Clicked += _ => Toggle(entry);
            return entry;
        }

        Entry MakeChip(RectTransform grid, GuestType type)
        {
            var entry = new Entry { Type = type };
            var chip = PopUpButton.Create(grid, type.ToString(), GuestVisuals.DisplayName(type), ChipSize.x, ChipSize.y, () => Toggle(entry), 22f);
            entry.Chip = chip;
            entry.Holder = chip.Rect;
            entry.ChipGroup = chip.gameObject.AddComponent<CanvasGroup>();
            var tooltip = chip.gameObject.AddComponent<TooltipTrigger>();
            tooltip.Provider = () => GuestVisuals.Tooltip(type, catalogue: true, catalogueDiscount: IsDiscounted(entry));
            return entry;
        }

        /// <summary>The "Always in" and "Sale" tags over a card (they don't catch clicks).</summary>
        void AddMarks(Entry entry)
        {
            var holder = entry.Holder;
            entry.Tag = MakeTag(holder, "AlwaysIn", new Vector2(0.5f, 1f), SitePalette.SurfaceAlt, SitePalette.Text, out entry.TagFill, out entry.TagLabel);
            entry.TagLabel.text = Loc.Get("custom.always_in");
            // The fallback discount mark sits on the bottom edge, so it never covers the "Always in" tag.
            entry.SaleTag = MakeTag(holder, "Sale", new Vector2(0.5f, 0f), SitePalette.Danger, Color.white, out entry.SaleTagFill, out entry.SaleTagLabel);
            entry.SaleTagLabel.text = Loc.Get("shop.sale_tag");
        }

        /// <summary>A small rounded tag centred on a point of the card's edge (<paramref name="anchor"/>), hidden until shown.</summary>
        static RectTransform MakeTag(RectTransform holder, string name, Vector2 anchor, Color fillColour, Color textColour, out Image fill, out TMP_Text label)
        {
            var tag = UiFactory.Rect(name, holder);
            tag.anchorMin = tag.anchorMax = anchor;
            tag.pivot = new Vector2(0.5f, 0.5f);
            tag.sizeDelta = new Vector2(132f, 30f);
            fill = UiFactory.Image("Fill", tag, fillColour, RuntimeSprites.Rounded, true);
            fill.pixelsPerUnitMultiplier = 2.6f;
            UiFactory.Stretch(fill.rectTransform);
            fill.raycastTarget = false;
            label = UiFactory.Text("Label", tag, 17f, textColour, TextAlignmentOptions.Center);
            label.fontStyle = FontStyles.Bold;
            label.raycastTarget = false;
            UiFactory.Stretch(label.rectTransform, 4f);
            tag.gameObject.SetActive(false);
            return tag;
        }

        /// <summary>On top of the other overlays, but under the scene's dialog (a dialog opened over the pop-up shows above it).</summary>
        void KeepUnderDialog()
        {
            var dialog = ModalDialog.Host;
            if (dialog == null || dialog.parent != transform.parent || transform.parent == null) return;
            int index = dialog.GetSiblingIndex();
            if (transform.GetSiblingIndex() < index) index--;
            transform.SetSiblingIndex(Mathf.Max(0, index));
        }

        static void Band(RectTransform rect, float top, float height)
        {
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.offsetMin = new Vector2(Padding, -top - height);
            rect.offsetMax = new Vector2(-Padding, -top);
        }

        static void Anchor(RectTransform rect, Vector2 corner, Vector2 position)
        {
            rect.anchorMin = rect.anchorMax = corner;
            rect.pivot = corner;
            rect.anchoredPosition = position;
        }
    }
}
