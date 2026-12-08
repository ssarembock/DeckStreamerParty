using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// The Puzzles tutorial's guidance in the Game scene (2026-12-05): a panel that explains the step (title, text, step count,
    /// Next / Skip), a spotlight that dims the screen round what to press, a pulsing ring round it and a bouncing arrow.
    /// <para>Built at runtime on a canvas of its own just under the scene's overlays (sorting 90; the game's pop-ups, dialogs,
    /// banners and the pad's focus frame stay above it), so it needs no Rebuild. The look is UI Skin > Tutorial
    /// (<see cref="TutorialLook"/>). The steps themselves are run by GameController.Tutorial.cs.</para>
    /// <para>The dim is four rectangles round the target: the hole between them is left empty, so clicks there reach the game
    /// below, and a step that waits for the player blocks clicks everywhere else.</para>
    /// </summary>
    public sealed class TutorialOverlay : MonoBehaviour
    {
        /// <summary>What a step shows.</summary>
        public struct Step
        {
            public string Title;
            public string Body;
            /// <summary>A short line under the text ("Click Add Viewer"), or null.</summary>
            public string Hint;
            /// <summary>What to point at, or null (the panel alone).</summary>
            public RectTransform Target;
            /// <summary>
            /// Several things to point at as one (2026-12-07: the chat's seats), or null: the spotlight wraps all of them.
            /// Used when <see cref="Target"/> is null.
            /// </summary>
            public RectTransform[] Targets;
            /// <summary>Dim the screen round the target (and stop clicks outside it and the panel).</summary>
            public bool Dim;
            /// <summary>The Next button's caption, or null for a step that waits for the player.</summary>
            public string Next;
            /// <summary>A second button beside Next ("Not now"), or null.</summary>
            public string Extra;
            /// <summary>Keep the panel in the bottom-left corner (something else is open in the middle, e.g. the Temporary Ban picker).</summary>
            public bool Corner;
            /// <summary>No Skip Tutorial button (the last step: its own two buttons end the tutorial).</summary>
            public bool HideSkip;
            /// <summary>
            /// Cards to ring as well as the spotlight's target (2026-12-06: the Hype Men in the shop), or null. Marks outside
            /// the spotlight's hole (a card scrolled out of the shop) aren't drawn.
            /// </summary>
            public RectTransform[] Marks;
            /// <summary>
            /// Ring the marks even outside the spotlight (2026-12-07: the Risk icons are spotlit while the Chat Admin and
            /// the trolls are ringed in the chat). The panel keeps off shown marks, as they may need clicking.
            /// </summary>
            public bool MarksOutsideTarget;
            /// <summary>The marks' colour when UI Skin > Tutorial doesn't set one (the community's colour).</summary>
            public Color MarkColour;
            /// <summary>An icon on each mark's corner (the community's icon), or null.</summary>
            public Sprite MarkIcon;
            public int Index;
            public int Count;
        }

        public const int SortingOrder = 90;

        /// <summary>Next was pressed (or Enter / the pad's Confirm on a step that has Next).</summary>
        public event Action NextClicked;
        public event Action ExtraClicked;
        public event Action SkipClicked;

        Canvas m_Canvas;
        RectTransform m_Root;
        CanvasGroup m_Group;
        readonly Image[] m_Dim = new Image[4];
        Image m_Ring;
        /// <summary>The marked cards' rings (pooled under <see cref="m_MarkLayer"/>) and their corner icons.</summary>
        RectTransform m_MarkLayer;
        readonly System.Collections.Generic.List<Image> m_Marks = new System.Collections.Generic.List<Image>();
        readonly System.Collections.Generic.List<Vector2> m_PanelOptions = new System.Collections.Generic.List<Vector2>(8);
        readonly System.Collections.Generic.List<Image> m_MarkIcons = new System.Collections.Generic.List<Image>();
        Image m_Arrow;
        RectTransform m_Panel;
        Image m_PanelFill, m_PanelBorder, m_Stripe;
        RectTransform m_PortraitBox;
        Image m_PortraitRing, m_Portrait;
        TMP_Text m_Counter, m_Title, m_Body, m_Hint;
        PopUpButton m_Next, m_Extra, m_Skip;
        LayoutElement m_HintLayout;

        Step m_Step;
        bool m_Shown;
        bool m_Hidden;
        float m_StepStart;
        float m_Typed;
        /// <summary>The hole on screen (root space) now, and where it glides from.</summary>
        Rect m_Hole, m_HoleFrom;
        float m_HoleMoveStart = -10f;
        bool m_HadHole;
        Sprite m_GuideSprite;

        public bool IsShowing => m_Shown;

        /// <summary>A step's panel is on screen right now (shown, and not hidden for a moment by a pop-up or the scoring).</summary>
        public bool IsVisible => m_Shown && !m_Hidden;

        // ================================================================== creating

        public static TutorialOverlay Create()
        {
            var go = new GameObject("TutorialCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = SortingOrder;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            var overlay = go.AddComponent<TutorialOverlay>();
            overlay.m_Canvas = canvas;
            overlay.Build();
            return overlay;
        }

        void Build()
        {
            m_Root = UiFactory.Rect("Root", transform);
            UiFactory.Stretch(m_Root);
            m_Group = m_Root.gameObject.AddComponent<CanvasGroup>();

            string[] names = { "DimTop", "DimBottom", "DimLeft", "DimRight" };
            for (int i = 0; i < 4; i++)
            {
                m_Dim[i] = UiFactory.Image(names[i], m_Root, Color.black, RuntimeSprites.Square);
                var rect = m_Dim[i].rectTransform;
                rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0f, 0f);
            }

            m_Ring = UiFactory.Image("Ring", m_Root, Color.white, RuntimeSprites.RoundedFrame, true);
            m_Ring.raycastTarget = false;
            m_Ring.rectTransform.anchorMin = m_Ring.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);

            // The marked cards' rings: above the dim, under the arrow and the panel.
            m_MarkLayer = UiFactory.Rect("Marks", m_Root);
            UiFactory.Stretch(m_MarkLayer);

            m_Arrow = UiFactory.Image("Arrow", m_Root, Color.white, RuntimeSprites.Arrow);
            m_Arrow.raycastTarget = false;
            m_Arrow.preserveAspect = true;
            m_Arrow.rectTransform.anchorMin = m_Arrow.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);

            BuildPanel();
            m_Root.gameObject.SetActive(false);
            UISkin.SkinChanged += OnSkinChanged;
        }

        void OnDestroy() => UISkin.SkinChanged -= OnSkinChanged;

        void OnSkinChanged()
        {
            if (m_Shown) Paint();
        }

        void BuildPanel()
        {
            m_Panel = UiFactory.Rect("Panel", m_Root);
            m_Panel.anchorMin = m_Panel.anchorMax = new Vector2(0.5f, 0.5f);
            m_Panel.pivot = new Vector2(0.5f, 0.5f);
            var layout = m_Panel.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(30, 30, 30, 24);
            layout.spacing = 12f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
            var fit = m_Panel.gameObject.AddComponent<ContentSizeFitter>();
            fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            fit.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

            m_PanelFill = UiFactory.Image("Fill", m_Panel, Color.white, RuntimeSprites.Rounded, true);
            Ignore(m_PanelFill.rectTransform);
            UiFactory.Stretch(m_PanelFill.rectTransform);
            m_PanelFill.raycastTarget = true;
            // A click on the panel while the text types shows it all.
            var skipTyping = m_PanelFill.gameObject.AddComponent<Button>();
            skipTyping.transition = Selectable.Transition.None;
            var nav = skipTyping.navigation;
            nav.mode = Navigation.Mode.None;
            skipTyping.navigation = nav;
            skipTyping.onClick.AddListener(FinishTyping);

            m_PanelBorder = UiFactory.Image("Border", m_Panel, Color.white, RuntimeSprites.RoundedFrame, true);
            Ignore(m_PanelBorder.rectTransform);
            UiFactory.Stretch(m_PanelBorder.rectTransform);
            m_PanelBorder.raycastTarget = false;

            m_Stripe = UiFactory.Image("Stripe", m_Panel, Color.white, RuntimeSprites.Rounded, true);
            Ignore(m_Stripe.rectTransform);
            m_Stripe.rectTransform.anchorMin = new Vector2(0f, 1f);
            m_Stripe.rectTransform.anchorMax = new Vector2(1f, 1f);
            m_Stripe.rectTransform.pivot = new Vector2(0.5f, 1f);
            m_Stripe.rectTransform.offsetMin = new Vector2(18f, -10f);
            m_Stripe.rectTransform.offsetMax = new Vector2(-18f, -4f);
            m_Stripe.pixelsPerUnitMultiplier = 6f;
            m_Stripe.raycastTarget = false;

            // Header: the guide's portrait, then the step count over the title.
            var header = UiFactory.Rect("Header", m_Panel);
            var headerLayout = header.gameObject.AddComponent<HorizontalLayoutGroup>();
            headerLayout.spacing = 18f;
            headerLayout.childAlignment = TextAnchor.MiddleLeft;
            headerLayout.childControlWidth = true;
            headerLayout.childControlHeight = true;
            headerLayout.childForceExpandWidth = false;
            headerLayout.childForceExpandHeight = false;

            m_PortraitBox = UiFactory.Rect("Guide", header);
            var portraitLayout = m_PortraitBox.gameObject.AddComponent<LayoutElement>();
            portraitLayout.preferredWidth = portraitLayout.preferredHeight = 112f;
            portraitLayout.minWidth = portraitLayout.minHeight = 112f;
            var mask = UiFactory.Image("Mask", m_PortraitBox, Color.white, RuntimeSprites.Circle);
            UiFactory.Stretch(mask.rectTransform, 5f);
            mask.raycastTarget = false;
            mask.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            m_Portrait = UiFactory.Image("Portrait", mask.rectTransform, Color.white);
            UiFactory.Stretch(m_Portrait.rectTransform);
            m_Portrait.preserveAspect = true;
            m_Portrait.raycastTarget = false;
            m_PortraitRing = UiFactory.Image("Ring", m_PortraitBox, Color.white, RuntimeSprites.Ring);
            UiFactory.Stretch(m_PortraitRing.rectTransform);
            m_PortraitRing.raycastTarget = false;

            var titles = UiFactory.Rect("Titles", header);
            var titlesLayout = titles.gameObject.AddComponent<VerticalLayoutGroup>();
            titlesLayout.spacing = 2f;
            titlesLayout.childControlWidth = true;
            titlesLayout.childControlHeight = true;
            titlesLayout.childForceExpandWidth = true;
            titlesLayout.childForceExpandHeight = false;
            titles.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            m_Counter = UiFactory.Text("Counter", titles, 19f, Color.white, TextAlignmentOptions.MidlineLeft);
            m_Counter.raycastTarget = false;
            m_Title = UiFactory.Text("Title", titles, 34f, Color.white, TextAlignmentOptions.MidlineLeft, true);
            m_Title.textWrappingMode = TextWrappingModes.Normal;
            m_Title.raycastTarget = false;

            m_Body = UiFactory.Text("Body", m_Panel, 25f, Color.white, TextAlignmentOptions.TopLeft);
            m_Body.textWrappingMode = TextWrappingModes.Normal;
            m_Body.lineSpacing = 4f;
            m_Body.raycastTarget = false;

            m_Hint = UiFactory.Text("Hint", m_Panel, 21f, Color.white, TextAlignmentOptions.MidlineLeft);
            m_Hint.fontStyle = FontStyles.Italic | FontStyles.Bold;
            m_Hint.textWrappingMode = TextWrappingModes.Normal;
            m_Hint.raycastTarget = false;
            m_HintLayout = m_Hint.gameObject.AddComponent<LayoutElement>();

            var buttons = UiFactory.Rect("Buttons", m_Panel);
            var buttonsLayout = buttons.gameObject.AddComponent<HorizontalLayoutGroup>();
            buttonsLayout.spacing = 12f;
            buttonsLayout.childAlignment = TextAnchor.MiddleRight;
            buttonsLayout.childControlWidth = true;
            buttonsLayout.childControlHeight = true;
            buttonsLayout.childForceExpandWidth = false;
            buttonsLayout.childForceExpandHeight = false;
            buttons.gameObject.AddComponent<LayoutElement>().preferredHeight = 58f;

            m_Skip = PopUpButton.Create(buttons, "Skip", Loc.Get("tutorial.skip"), 200f, 54f, () => SkipClicked?.Invoke(), 21f, false);
            Fixed(m_Skip.Rect, 200f, 54f);
            var spacer = UiFactory.Rect("Spacer", buttons);
            spacer.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
            m_Extra = PopUpButton.Create(buttons, "Extra", string.Empty, 180f, 54f, () => ExtraClicked?.Invoke(), 21f, false);
            Fixed(m_Extra.Rect, 180f, 54f);
            m_Next = PopUpButton.Create(buttons, "Next", Loc.Get("tutorial.next"), 200f, 54f, OnNext, 23f, false);
            Fixed(m_Next.Rect, 200f, 54f);
            PadDefaultFocus.Mark(m_Next.Button, 5);
        }

        const float ButtonMinWidth = 120f;
        const float ButtonMaxWidth = 240f;
        const float ButtonTextPadding = 44f;
        const float ButtonSpacing = 12f;

        /// <summary>
        /// Sizes the visible buttons to their captions and squeezes them, if needed, so they always fit inside the panel
        /// (2026-12-05: Keep Playing used to stick out of the last step's panel beside Skip and Back to the Map).
        /// </summary>
        void FitButtons()
        {
            var visible = new System.Collections.Generic.List<PopUpButton>(3);
            foreach (var button in new[] { m_Skip, m_Extra, m_Next })
                if (button != null && button.gameObject.activeSelf) visible.Add(button);
            if (visible.Count == 0) return;

            var widths = new float[visible.Count];
            float total = 0f;
            for (int i = 0; i < visible.Count; i++)
            {
                var label = visible[i].Label;
                float wanted = label != null ? label.GetPreferredValues(label.text, float.PositiveInfinity, 54f).x + ButtonTextPadding : 200f;
                widths[i] = Mathf.Clamp(wanted, ButtonMinWidth, ButtonMaxWidth);
                total += widths[i];
            }
            var layout = m_Panel.GetComponent<VerticalLayoutGroup>();
            float room = TutorialLook.OrDefault.panelWidth - (layout != null ? layout.padding.horizontal : 60f) - ButtonSpacing * visible.Count;
            float squeeze = total > room && total > 0f ? room / total : 1f;
            for (int i = 0; i < visible.Count; i++)
            {
                var element = visible[i].GetComponent<LayoutElement>();
                if (element == null) continue;
                element.preferredWidth = element.minWidth = Mathf.Floor(widths[i] * squeeze);
                // A squeezed caption shrinks to fit rather than spilling out.
                var label = visible[i].Label;
                if (label != null)
                {
                    label.enableAutoSizing = squeeze < 1f;
                    if (squeeze < 1f)
                    {
                        label.fontSizeMax = label.fontSize;
                        label.fontSizeMin = 14f;
                    }
                }
            }
        }

        static void Fixed(RectTransform rect, float width, float height)
        {
            var element = rect.gameObject.AddComponent<LayoutElement>();
            element.preferredWidth = element.minWidth = width;
            element.preferredHeight = element.minHeight = height;
        }

        static void Ignore(RectTransform rect) => rect.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;

        // ================================================================== showing

        /// <summary>Shows a step (the panel pops in afresh, the spotlight glides to the new target).</summary>
        public void Show(Step step, Sprite guide)
        {
            m_Step = step;
            m_GuideSprite = guide;
            bool first = !m_Shown;
            m_Shown = true;
            m_Root.gameObject.SetActive(!m_Hidden);
            m_StepStart = Time.unscaledTime;
            m_Typed = 0f;

            m_Counter.text = step.Count > 0 ? Loc.Get("tutorial.step_of", "step", step.Index, "count", step.Count) : string.Empty;
            m_Counter.gameObject.SetActive(step.Count > 0);
            m_Title.text = step.Title ?? string.Empty;
            m_Body.text = step.Body ?? string.Empty;
            m_Body.maxVisibleCharacters = 0;
            m_Hint.text = step.Hint ?? string.Empty;
            m_Hint.gameObject.SetActive(!string.IsNullOrEmpty(step.Hint));
            m_Next.gameObject.SetActive(!string.IsNullOrEmpty(step.Next));
            if (!string.IsNullOrEmpty(step.Next)) m_Next.SetCaption(step.Next);
            m_Extra.gameObject.SetActive(!string.IsNullOrEmpty(step.Extra));
            if (!string.IsNullOrEmpty(step.Extra)) m_Extra.SetCaption(step.Extra);
            m_Skip.gameObject.SetActive(!step.HideSkip);
            m_Skip.SetCaption(Loc.Get("tutorial.skip"));

            // The spotlight glides from where it was (or grows from the target the first time).
            bool hasTarget = TryTargetRect(out var target);
            m_HoleFrom = m_HadHole ? m_Hole : (hasTarget ? Expand(target, 220f) : FullRect());
            m_HoleMoveStart = first && !hasTarget ? -10f : Time.unscaledTime;
            Paint();
            FitButtons();
            LayoutRebuilder.ForceRebuildLayoutImmediate(m_Panel);
            UITween.PopIn(this, m_Panel, UITween.Scaled(TutorialLook.OrDefault.panelPopSeconds), 0f, 0.85f);
            AudioService.Play(Sfx.Notify);
        }

        /// <summary>Takes the overlay off the screen (the tutorial is over or skipped).</summary>
        public void Close()
        {
            m_Shown = false;
            m_HadHole = false;
            if (m_Root != null) m_Root.gameObject.SetActive(false);
        }

        /// <summary>Hides it for a moment (a dialog, the pause menu, the scoring sequence) without losing the step.</summary>
        public void SetHidden(bool hidden)
        {
            if (m_Hidden == hidden) return;
            m_Hidden = hidden;
            if (m_Root != null) m_Root.gameObject.SetActive(m_Shown && !hidden);
            if (!hidden && m_Shown)
            {
                // Back from a pop-up: re-centre on the target straight away.
                m_HadHole = false;
                m_HoleMoveStart = -10f;
            }
        }

        void OnNext()
        {
            if (TypingNow)
            {
                FinishTyping();
                return;
            }
            NextClicked?.Invoke();
        }

        bool TypingNow => m_Body.textInfo != null && m_Body.maxVisibleCharacters < m_Body.textInfo.characterCount;

        void FinishTyping() => m_Typed = 99999f;

        /// <summary>Enter / Space / the pad's Confirm on a step with Next (called by the game's input).</summary>
        public bool TryKeyboardNext()
        {
            if (!m_Shown || m_Hidden || string.IsNullOrEmpty(m_Step.Next)) return false;
            OnNext();
            return true;
        }

        // ================================================================== painting

        void Paint()
        {
            var look = TutorialLook.OrDefault;
            float width = look.panelWidth;
            m_Panel.sizeDelta = new Vector2(width, m_Panel.sizeDelta.y);

            m_PanelFill.sprite = look.panelArt != null ? look.panelArt : RuntimeSprites.Rounded;
            m_PanelFill.color = look.panelFill;
            m_PanelBorder.enabled = look.panelBorderWidth > 0.01f;
            m_PanelBorder.color = look.panelBorder;
            // The frame sprite's line is about 6 px at multiplier 1: thinner lines are a bigger multiplier.
            m_PanelBorder.pixelsPerUnitMultiplier = Mathf.Max(0.4f, 6.4f / Mathf.Max(0.5f, look.panelBorderWidth));
            m_Stripe.enabled = look.accentStripe;
            m_Stripe.color = look.accent;

            var guide = look.guidePortrait != null ? look.guidePortrait : look.useStreamerPortrait ? m_GuideSprite : null;
            m_PortraitBox.gameObject.SetActive(guide != null);
            if (guide != null)
            {
                m_Portrait.sprite = guide;
                var element = m_PortraitBox.GetComponent<LayoutElement>();
                element.preferredWidth = element.preferredHeight = element.minWidth = element.minHeight = look.portraitSize;
                m_PortraitRing.color = look.portraitRing;
            }

            m_Counter.color = look.dimColour;
            m_Title.color = look.titleColour;
            m_Title.fontSize = look.titleSize;
            m_Body.color = look.bodyColour;
            m_Body.fontSize = look.bodySize;
            m_Hint.color = look.accent;
            m_Hint.fontSize = Mathf.Max(14f, look.bodySize * 0.86f);

            m_Next.Paint(look.nextButton, look.nextButton.fill.Or(look.accent), look.nextButton.border.Or(look.accent),
                look.nextButton.text.Or(new Color(0.06f, 0.05f, 0.1f)));
            m_Extra.Paint(look.skipButton, look.skipButton.fill.Or(new Color(1f, 1f, 1f, 0.1f)), look.skipButton.border.Or(look.panelBorder),
                look.skipButton.text.Or(look.bodyColour));
            m_Skip.Paint(look.skipButton, look.skipButton.fill.Or(new Color(1f, 1f, 1f, 0.06f)), look.skipButton.border.Or(new Color(1f, 1f, 1f, 0.2f)),
                look.skipButton.text.Or(look.dimColour));

            m_Ring.color = look.ringColour;
            m_Ring.pixelsPerUnitMultiplier = Mathf.Max(0.4f, 6.4f / Mathf.Max(0.5f, look.ringWidth));
            m_Arrow.sprite = look.arrowArt != null ? look.arrowArt : RuntimeSprites.Arrow;
            m_Arrow.color = look.arrowColour;
            m_Arrow.rectTransform.sizeDelta = new Vector2(look.arrowSize, look.arrowSize);
        }

        // ================================================================== every frame

        void LateUpdate()
        {
            if (!m_Shown || m_Hidden) return;
            var look = TutorialLook.OrDefault;

            // Type the text in.
            int total = m_Body.textInfo != null ? m_Body.textInfo.characterCount : 0;
            if (look.typeSpeed <= 0f) m_Typed = 99999f;
            else m_Typed += Time.unscaledDeltaTime * look.typeSpeed / Mathf.Max(0.05f, AppSettings.AnimationTimeScale);
            m_Body.maxVisibleCharacters = total == 0 ? 99999 : Mathf.Min(99999, Mathf.FloorToInt(m_Typed));

            // The hole follows the target (it can move: layouts, a chat that grows).
            bool hasTarget = TryTargetRect(out var target);
            var goal = hasTarget ? Expand(target, look.ringPadding) : CentreRect();
            float move = UITween.Scaled(look.spotlightMoveSeconds);
            float t = move <= 0f ? 1f : Mathf.Clamp01((Time.unscaledTime - m_HoleMoveStart) / move);
            float e = UITween.EaseOutCubic(t);
            m_Hole = Lerp(m_HoleFrom, goal, e);
            m_HadHole = true;

            bool dim = m_Step.Dim && look.spotlight;
            PlaceDim(dim, hasTarget, look.spotlightDim);

            // The ring round the target, pulsing.
            m_Ring.gameObject.SetActive(hasTarget);
            if (hasTarget)
            {
                float pulse = look.ringPulse > 0f ? (Mathf.Sin((Time.unscaledTime - m_StepStart) * look.ringPulse * Mathf.PI * 2f) + 1f) * 0.5f : 0f;
                float grow = 4f + pulse * 8f;
                var rect = m_Ring.rectTransform;
                rect.anchoredPosition = m_Hole.center;
                rect.sizeDelta = m_Hole.size + new Vector2(grow, grow) * 2f;
                var c = look.ringColour;
                m_Ring.color = new Color(c.r, c.g, c.b, c.a * Mathf.Lerp(1f, 0.55f, pulse));
            }

            UpdateMarks(look, hasTarget);

            // The arrow, bouncing towards the target from the screen's middle side.
            m_Arrow.gameObject.SetActive(hasTarget && look.arrow);
            if (hasTarget && look.arrow)
            {
                var root = m_Root.rect;
                bool below = m_Hole.center.y > root.center.y; // a target high up: the arrow sits under it, pointing up
                float bounce = Mathf.Abs(Mathf.Sin((Time.unscaledTime - m_StepStart) * 4.2f)) * 16f;
                float gap = look.arrowSize * 0.5f + 14f + bounce;
                var at = new Vector2(m_Hole.center.x, below ? m_Hole.yMin - gap : m_Hole.yMax + gap);
                m_Arrow.rectTransform.anchoredPosition = at;
                m_Arrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, below ? 90f : -90f);
            }

            PlacePanel(look, hasTarget);
        }

        /// <summary>
        /// A pulsing ring (and the community's icon) round every card the step marks, fading in once the spotlight has
        /// arrived. A card outside the hole (scrolled out of the shop) gets none.
        /// </summary>
        void UpdateMarks(TutorialLook look, bool hasTarget)
        {
            int shown = 0;
            var marks = m_Step.Marks;
            if (look.markCards && marks != null && marks.Length > 0)
            {
                float since = Time.unscaledTime - Mathf.Max(m_StepStart, m_HoleMoveStart) - UITween.Scaled(look.spotlightMoveSeconds);
                float appear = Mathf.Clamp01(since / 0.3f);
                float pulse = look.markPulse > 0f ? (Mathf.Sin((Time.unscaledTime - m_StepStart) * look.markPulse * Mathf.PI * 2f) + 1f) * 0.5f : 0f;
                var colour = look.markColour.Or(m_Step.MarkColour);
                foreach (var target in marks)
                {
                    if (!MarkShown(target, hasTarget, out var card)) continue;
                    var rect = Expand(card, look.markPadding + pulse * 5f);
                    var ring = MarkAt(shown);
                    ring.rectTransform.anchoredPosition = rect.center;
                    ring.rectTransform.sizeDelta = rect.size;
                    ring.pixelsPerUnitMultiplier = Mathf.Max(0.4f, 6.4f / Mathf.Max(0.5f, look.markWidth));
                    ring.color = new Color(colour.r, colour.g, colour.b, colour.a * Mathf.Lerp(1f, 0.6f, pulse) * appear);

                    var icon = m_MarkIcons[shown];
                    bool showIcon = look.markIcon && m_Step.MarkIcon != null;
                    if (icon.gameObject.activeSelf != showIcon) icon.gameObject.SetActive(showIcon);
                    if (showIcon)
                    {
                        icon.sprite = m_Step.MarkIcon;
                        icon.rectTransform.sizeDelta = new Vector2(look.markIconSize, look.markIconSize);
                        icon.color = new Color(1f, 1f, 1f, appear);
                        // A little pop as it appears.
                        float pop = 1f + (1f - appear) * 0.6f;
                        icon.rectTransform.localScale = new Vector3(pop, pop, 1f);
                    }
                    shown++;
                }
            }
            for (int i = shown; i < m_Marks.Count; i++)
                if (m_Marks[i].gameObject.activeSelf) m_Marks[i].gameObject.SetActive(false);
        }

        /// <summary>
        /// Whether a mark is drawn, and where: on screen, and inside the spotlight's hole unless the step rings marks
        /// outside it (<see cref="Step.MarksOutsideTarget"/>).
        /// </summary>
        bool MarkShown(RectTransform target, bool hasTarget, out Rect card)
        {
            card = default;
            if (target == null || !target.gameObject.activeInHierarchy) return false;
            card = TargetRect(target);
            if (card.width < 1f || card.height < 1f) return false;
            return !hasTarget || m_Step.MarksOutsideTarget || m_Hole.Overlaps(card);
        }

        /// <summary>Whether a panel at <paramref name="panel"/> would cover a shown mark (a card the player may need to click).</summary>
        bool CoversMarks(Rect panel)
        {
            var marks = m_Step.Marks;
            if (marks == null) return false;
            foreach (var target in marks)
                if (MarkShown(target, true, out var card) && panel.Overlaps(card)) return true;
            return false;
        }

        /// <summary>The pooled ring for mark <paramref name="index"/> (made on first use), switched on.</summary>
        Image MarkAt(int index)
        {
            while (m_Marks.Count <= index)
            {
                var ring = UiFactory.Image("Mark" + m_Marks.Count, m_MarkLayer, Color.white, RuntimeSprites.RoundedFrame, true);
                ring.raycastTarget = false;
                ring.rectTransform.anchorMin = ring.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                var icon = UiFactory.Image("Icon", ring.rectTransform, Color.white);
                icon.raycastTarget = false;
                icon.preserveAspect = true;
                icon.type = Image.Type.Simple;
                // On the ring's top-left corner.
                icon.rectTransform.anchorMin = icon.rectTransform.anchorMax = new Vector2(0f, 1f);
                icon.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                icon.rectTransform.anchoredPosition = new Vector2(8f, -8f);
                m_Marks.Add(ring);
                m_MarkIcons.Add(icon);
            }
            var mark = m_Marks[index];
            if (!mark.gameObject.activeSelf) mark.gameObject.SetActive(true);
            return mark;
        }

        void PlaceDim(bool dim, bool hasTarget, Color colour)
        {
            var root = m_Root.rect;
            var hole = hasTarget ? m_Hole : new Rect(root.center, Vector2.zero);
            // Top, bottom, left, right of the hole (root space, centre origin).
            SetDim(0, dim, colour, new Rect(root.xMin, hole.yMax, root.width, root.yMax - hole.yMax));
            SetDim(1, dim, colour, new Rect(root.xMin, root.yMin, root.width, hole.yMin - root.yMin));
            SetDim(2, dim, colour, new Rect(root.xMin, hole.yMin, hole.xMin - root.xMin, hole.height));
            SetDim(3, dim, colour, new Rect(hole.xMax, hole.yMin, root.xMax - hole.xMax, hole.height));
        }

        void SetDim(int index, bool on, Color colour, Rect rect)
        {
            var image = m_Dim[index];
            bool show = on && rect.width > 0.5f && rect.height > 0.5f;
            if (image.gameObject.activeSelf != show) image.gameObject.SetActive(show);
            if (!show) return;
            image.color = colour;
            image.rectTransform.anchoredPosition = rect.position;
            image.rectTransform.sizeDelta = rect.size;
        }

        void PlacePanel(TutorialLook look, bool hasTarget)
        {
            var root = m_Root.rect;
            var size = m_Panel.rect.size;
            float gap = look.panelGap;
            float margin = 24f;
            Vector2 centre;
            var placement = look.placement;
            if (m_Step.Corner && (placement == TutorialPanelPlacement.BesideTarget || placement == TutorialPanelPlacement.Centre))
                placement = TutorialPanelPlacement.BottomLeft;
            if (placement == TutorialPanelPlacement.BesideTarget && !hasTarget) placement = TutorialPanelPlacement.Centre;

            switch (placement)
            {
                case TutorialPanelPlacement.BottomLeft: centre = new Vector2(root.xMin + margin + size.x * 0.5f, root.yMin + margin + size.y * 0.5f); break;
                case TutorialPanelPlacement.BottomRight: centre = new Vector2(root.xMax - margin - size.x * 0.5f, root.yMin + margin + size.y * 0.5f); break;
                case TutorialPanelPlacement.TopLeft: centre = new Vector2(root.xMin + margin + size.x * 0.5f, root.yMax - margin - size.y * 0.5f); break;
                case TutorialPanelPlacement.TopRight: centre = new Vector2(root.xMax - margin - size.x * 0.5f, root.yMax - margin - size.y * 0.5f); break;
                case TutorialPanelPlacement.Centre: centre = root.center; break;
                default: centre = BesideTarget(root, size, gap + (look.arrow ? look.arrowSize * 0.6f : 0f)); break;
            }
            // Always fully on screen.
            centre = OnScreen(centre, root, size);
            var current = m_Panel.anchoredPosition;
            // Glide (no jump when the target moves a little).
            m_Panel.anchoredPosition = Vector2.Lerp(current, centre, 1f - Mathf.Exp(-Time.unscaledDeltaTime * 14f));
            if ((current - centre).sqrMagnitude > 400f * 400f || Time.unscaledTime - m_StepStart < 0.02f) m_Panel.anchoredPosition = centre;
        }

        /// <summary>
        /// Beside the hole: the side with the most room that fits (right, left, below, above), else the bottom right. A spot
        /// that would cover a ringed card (which may need clicking) gives way to the next one that doesn't.
        /// </summary>
        Vector2 BesideTarget(Rect root, Vector2 size, float gap)
        {
            var hole = m_Hole;
            float below = hole.yMin - root.yMin;
            float above = root.yMax - hole.yMax;
            float right = root.xMax - hole.xMax;
            float left = hole.xMin - root.xMin;
            // Prefer the way the arrow doesn't point: a target high up has the arrow under it, so the panel goes beside or further down.
            float needY = size.y + gap + 24f;
            float needX = size.x + gap + 24f;
            float besideY = Mathf.Clamp(hole.center.y, root.yMin + size.y * 0.5f, root.yMax - size.y * 0.5f);
            var toRight = new Vector2(hole.xMax + gap + size.x * 0.5f, besideY);
            var toLeft = new Vector2(hole.xMin - gap - size.x * 0.5f, besideY);

            var options = m_PanelOptions;
            options.Clear();
            if (right >= needX && right >= left) options.Add(toRight);
            if (left >= needX) options.Add(toLeft);
            if (right >= needX && right < left) options.Add(toRight);
            if (below >= needY) options.Add(new Vector2(hole.center.x, hole.yMin - gap - size.y * 0.5f));
            if (above >= needY) options.Add(new Vector2(hole.center.x, hole.yMax + gap + size.y * 0.5f));
            options.Add(new Vector2(root.xMax - 24f - size.x * 0.5f, root.yMin + 24f + size.y * 0.5f));
            options.Add(new Vector2(root.xMin + 24f + size.x * 0.5f, root.yMin + 24f + size.y * 0.5f));

            foreach (var centre in options)
                if (!CoversMarks(new Rect(OnScreen(centre, root, size) - size * 0.5f, size))) return centre;
            return options[0];
        }

        /// <summary>The panel centre clamped fully on screen (as <see cref="PlacePanel"/> does).</summary>
        static Vector2 OnScreen(Vector2 centre, Rect root, Vector2 size)
        {
            const float margin = 24f;
            centre.x = Mathf.Clamp(centre.x, root.xMin + margin + size.x * 0.5f, Mathf.Max(root.xMin + margin + size.x * 0.5f, root.xMax - margin - size.x * 0.5f));
            centre.y = Mathf.Clamp(centre.y, root.yMin + margin + size.y * 0.5f, Mathf.Max(root.yMin + margin + size.y * 0.5f, root.yMax - margin - size.y * 0.5f));
            return centre;
        }

        // ================================================================== rects (root space, origin at the centre)

        /// <summary>
        /// Where the spotlight goes: the step's <see cref="Step.Target"/>, else the box round every visible
        /// <see cref="Step.Targets"/>. False when there's nothing on screen to point at.
        /// </summary>
        bool TryTargetRect(out Rect rect)
        {
            rect = default;
            if (m_Step.Target != null)
            {
                if (!m_Step.Target.gameObject.activeInHierarchy) return false;
                rect = TargetRect(m_Step.Target);
                return true;
            }
            if (m_Step.Targets == null) return false;
            bool any = false;
            foreach (var target in m_Step.Targets)
            {
                if (target == null || !target.gameObject.activeInHierarchy) continue;
                var one = TargetRect(target);
                if (one.width < 1f || one.height < 1f) continue;
                rect = any ? Rect.MinMaxRect(Mathf.Min(rect.xMin, one.xMin), Mathf.Min(rect.yMin, one.yMin),
                    Mathf.Max(rect.xMax, one.xMax), Mathf.Max(rect.yMax, one.yMax)) : one;
                any = true;
            }
            return any;
        }

        Rect TargetRect(RectTransform target)
        {
            var corners = new Vector3[4];
            target.GetWorldCorners(corners);
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            var cam = TargetCamera(target);
            for (int i = 0; i < 4; i++)
            {
                // The target may sit on another canvas (another scale): through screen space to ours.
                var screen = RectTransformUtility.WorldToScreenPoint(cam, corners[i]);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Root, screen, null, out var local);
                min = Vector2.Min(min, local);
                max = Vector2.Max(max, local);
            }
            if (!(max.x > min.x) || !(max.y > min.y)) return CentreRect();
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }

        static Camera TargetCamera(RectTransform target)
        {
            var canvas = target.GetComponentInParent<Canvas>();
            if (canvas == null) return null;
            canvas = canvas.rootCanvas;
            return canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        }

        Rect FullRect() => m_Root.rect;
        Rect CentreRect() => new Rect(m_Root.rect.center, Vector2.zero);

        static Rect Expand(Rect rect, float by) => Rect.MinMaxRect(rect.xMin - by, rect.yMin - by, rect.xMax + by, rect.yMax + by);

        static Rect Lerp(Rect a, Rect b, float t) =>
            Rect.MinMaxRect(Mathf.Lerp(a.xMin, b.xMin, t), Mathf.Lerp(a.yMin, b.yMin, t), Mathf.Lerp(a.xMax, b.xMax, t), Mathf.Lerp(a.yMax, b.yMax, t));
    }
}
