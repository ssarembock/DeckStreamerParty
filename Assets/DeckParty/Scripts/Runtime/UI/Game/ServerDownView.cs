using System.Collections;
using System.Collections.Generic;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Server Down (2026-11-21): once the crash screen has gone, a card at the bottom shows the last four viewers who came into chat
    /// as round chat avatars, in joining order. Each says how it got there: from the queue, brought in by another viewer (a
    /// Hype Man), how many it brought in, and which one crashed the server. That way the player can see which viewer brought
    /// in the extra viewers and who pushed the chat over its limit. It stays a few seconds (the stream summary waits for it);
    /// click it to close it sooner.
    /// Everything is built in code on this object's RectTransform (stretch it over the overlay, just after the crash screen
    /// so it draws above it and below the dialogs).
    /// </summary>
    public sealed class ServerDownView : MonoBehaviour, IPointerClickHandler
    {
        /// <summary>One avatar on the card.</summary>
        public struct Entry
        {
            public GuestInstance Guest;
            /// <summary>The viewer who brought this one in (its id, -1 = it came from the queue).</summary>
            public int BroughtBy;
            public GuestType BroughtByType;
            /// <summary>How many of the viewers this stream it brought in.</summary>
            public int Brought;
            /// <summary>The arrival that crashed the server.</summary>
            public bool CrashedIt;
        }

        /// <summary>Most avatars on the card.</summary>
        public const int MaxShown = 4;

        [Tooltip("Seconds the card stays (the Fast Animations setting shortens it, never below 3.5). Click it to close it sooner.")]
        public float holdSeconds = 5f;
        [Tooltip("Seconds between the crash screen going (or the crash banner, without crash art) and the card coming up.")]
        public float delaySeconds = 0.35f;
        [Tooltip("Distance from the bottom of the screen.")]
        public float bottomMargin = 60f;

        const float SlotWidth = 220f;
        const float SlotGap = 34f;
        const float AvatarScale = 0.86f;
        const float Padding = 34f;
        const float TitleBand = 64f;
        const float CaptionHeight = 62f;

        sealed class Slot
        {
            public RectTransform Root;
            public GuestCardView Avatar;
            public Image Glow;
            public TMP_Text Caption;
            public Image Arrow;
        }

        readonly List<Slot> m_Slots = new List<Slot>();
        bool m_Built;
        RectTransform m_Card;
        CanvasGroup m_Group;
        TMP_Text m_Title;
        GuestCardView m_Prefab;
        Coroutine m_Routine;

        public bool IsShowing => m_Card != null && m_Card.gameObject.activeSelf;

        void Build()
        {
            if (m_Built) return;
            m_Built = true;
            var root = (RectTransform)transform;

            m_Card = UiFactory.Rect("Card", root);
            m_Card.anchorMin = m_Card.anchorMax = new Vector2(0.5f, 0f);
            m_Card.pivot = new Vector2(0.5f, 0f);
            m_Group = m_Card.gameObject.AddComponent<CanvasGroup>();
            // The website look: a white card with a black border (every pop-up on the stream is light).
            var fill = UiFactory.Image("Fill", m_Card, SitePalette.Surface, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(fill.rectTransform);
            fill.raycastTarget = true;
            var border = UiFactory.Image("Border", m_Card, SitePalette.Outline, RuntimeSprites.RoundedFrame, true);
            border.pixelsPerUnitMultiplier = 1.4f;
            UiFactory.Stretch(border.rectTransform);
            m_Title = UiFactory.Text("Title", m_Card, 30f, SitePalette.Text, TextAlignmentOptions.Center, true);
            UiFactory.Place(m_Title.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(Padding, -TitleBand), new Vector2(-Padding, -12f));
            m_Card.gameObject.SetActive(false);
        }

        /// <param name="entries">The last viewers in, oldest first (at most <see cref="MaxShown"/> are shown).</param>
        /// <param name="avatarPrefab">The chat avatar (the stream's own, so they look exactly as they did in chat).</param>
        /// <param name="after">The crash screen: the card waits until it's gone (it covers the middle and bottom of the screen).</param>
        public void Show(IReadOnlyList<Entry> entries, GuestCardView avatarPrefab, PlayerState state, OutcomeSplashView after = null)
        {
            if (entries == null || entries.Count == 0 || avatarPrefab == null || !isActiveAndEnabled) return;
            Build();
            m_Prefab = avatarPrefab;
            int count = Mathf.Min(entries.Count, MaxShown);
            int first = entries.Count - count;
            EnsureSlots(count);

            var avatarSize = avatarPrefab.DesignSize * AvatarScale;
            float width = Padding * 2f + count * SlotWidth + (count - 1) * SlotGap;
            float height = TitleBand + avatarSize.y + CaptionHeight + Padding;
            m_Card.sizeDelta = new Vector2(width, height);
            m_Card.anchoredPosition = new Vector2(0f, bottomMargin);
            m_Title.text = Loc.Get("server_down.title");

            for (int i = 0; i < m_Slots.Count; i++)
            {
                var slot = m_Slots[i];
                bool used = i < count;
                slot.Root.gameObject.SetActive(used);
                if (!used) continue;
                var entry = entries[first + i];
                float x = Padding + i * (SlotWidth + SlotGap) + SlotWidth * 0.5f - width * 0.5f;
                slot.Root.anchoredPosition = new Vector2(x, -TitleBand);
                slot.Root.sizeDelta = new Vector2(SlotWidth, avatarSize.y + CaptionHeight);

                var avatarRect = (RectTransform)slot.Avatar.transform;
                avatarRect.sizeDelta = avatarSize;
                slot.Avatar.SetScale(AvatarScale);
                slot.Avatar.ShowGuest(entry.Guest, state, false);
                slot.Avatar.SetClickable(false);
                slot.Avatar.SetHighlight(CardHighlight.None);
                // The one that crashed the server glows red.
                slot.Glow.enabled = entry.CrashedIt;
                slot.Caption.text = Caption(entry);
                // An arrow from a Hype Man to the viewer it brought in, when they sit side by side.
                bool linked = i > 0 && entry.BroughtBy >= 0 && entries[first + i - 1].Guest != null && entries[first + i - 1].Guest.Id == entry.BroughtBy;
                slot.Arrow.enabled = linked;
            }

            if (m_Routine != null) StopCoroutine(m_Routine);
            m_Routine = StartCoroutine(Play(after));
        }

        static string Caption(Entry entry)
        {
            var lines = new List<string>(2);
            if (entry.CrashedIt) lines.Add(TipText.Colour(Loc.Get("server_down.crashed"), SitePalette.Danger));
            if (entry.Brought > 0)
                lines.Add(entry.Brought == 1 ? Loc.Get("server_down.brought_one") : Loc.Get("server_down.brought_many", "count", entry.Brought));
            if (entry.BroughtBy >= 0) lines.Add(Loc.Get("server_down.brought_by", "viewer", GuestVisuals.NameTag(entry.BroughtByType)));
            if (lines.Count == 0) lines.Add(Loc.Get("server_down.from_queue"));
            if (lines.Count > 2) lines.RemoveRange(2, lines.Count - 2);
            return string.Join("\n", lines);
        }

        void EnsureSlots(int count)
        {
            while (m_Slots.Count < count)
            {
                var root = UiFactory.Rect("Viewer" + (m_Slots.Count + 1), m_Card);
                root.anchorMin = root.anchorMax = new Vector2(0.5f, 1f);
                root.pivot = new Vector2(0.5f, 1f);

                var glow = UiFactory.Image("CrashGlow", root, new Color(SitePalette.Danger.r, SitePalette.Danger.g, SitePalette.Danger.b, 0.55f), RuntimeSprites.Glow);
                var avatarSize = m_Prefab.DesignSize * AvatarScale;
                glow.rectTransform.anchorMin = glow.rectTransform.anchorMax = new Vector2(0.5f, 1f);
                glow.rectTransform.sizeDelta = avatarSize * 1.45f;
                glow.rectTransform.anchoredPosition = new Vector2(0f, -avatarSize.y * 0.5f);

                var avatar = Instantiate(m_Prefab, root);
                avatar.name = "Avatar";
                var avatarRect = (RectTransform)avatar.transform;
                avatarRect.anchorMin = avatarRect.anchorMax = new Vector2(0.5f, 1f);
                avatarRect.pivot = new Vector2(0.5f, 1f);
                avatarRect.anchoredPosition = Vector2.zero;
                avatarRect.localScale = Vector3.one;

                var caption = UiFactory.Text("Caption", root, 19f, SitePalette.Text, TextAlignmentOptions.Top);
                caption.textWrappingMode = TextWrappingModes.Normal;
                caption.fontSizeMin = 13f;
                UiFactory.Place(caption.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(-10f, 0f), new Vector2(10f, CaptionHeight));
                // Rich text on a white card: pale colours are darkened so they stay readable.
                caption.gameObject.AddComponent<ReadableOnLight>();

                var arrow = UiFactory.Image("BroughtArrow", root, SitePalette.TextDim, RuntimeSprites.Arrow);
                arrow.rectTransform.anchorMin = arrow.rectTransform.anchorMax = new Vector2(0f, 1f);
                arrow.rectTransform.sizeDelta = new Vector2(SlotGap + 18f, 16f);
                arrow.rectTransform.anchoredPosition = new Vector2(-(SlotGap * 0.5f), -avatarSize.y * 0.5f);
                arrow.enabled = false;

                m_Slots.Add(new Slot { Root = root, Avatar = avatar, Glow = glow, Caption = caption, Arrow = arrow });
            }
        }

        IEnumerator Play(OutcomeSplashView after)
        {
            m_Card.gameObject.SetActive(true);
            m_Group.alpha = 0f;
            // Waiting, it's invisible and lets clicks through; the stream summary waits for it (IsShowing).
            m_Group.blocksRaycasts = false;
            while (after != null && after.IsShowing) yield return null;
            yield return new WaitForSecondsRealtime(UITween.Scaled(delaySeconds));
            yield return UITween.Run(0.25f, t =>
            {
                m_Group.alpha = t;
                m_Card.localScale = Vector3.one * Mathf.LerpUnclamped(0.85f, 1f, UITween.EaseOutBack(t));
            });
            m_Group.blocksRaycasts = true;
            yield return new WaitForSecondsRealtime(Mathf.Max(3.5f, UITween.Scaled(holdSeconds)));
            yield return FadeOut();
        }

        IEnumerator FadeOut()
        {
            float from = m_Group.alpha;
            yield return UITween.Run(0.35f, t => m_Group.alpha = Mathf.Lerp(from, 0f, t));
            m_Card.gameObject.SetActive(false);
            m_Routine = null;
        }

        /// <summary>Closes the card (another board on screen, the next stream started).</summary>
        public void Hide()
        {
            if (m_Routine != null) StopCoroutine(m_Routine);
            m_Routine = null;
            if (m_Card != null) m_Card.gameObject.SetActive(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsShowing) return;
            if (m_Routine != null) StopCoroutine(m_Routine);
            m_Routine = StartCoroutine(FadeOut());
        }

        void OnDisable() => Hide();
    }
}
