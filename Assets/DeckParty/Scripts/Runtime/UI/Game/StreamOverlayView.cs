using DeckParty.Core;
using DeckParty.Networking;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Stream overlay dressing on the facecam (top-left): a pulsing LIVE badge during a stream and, when the match has a
    /// stream timer, the time left beside it (2026-11-28: the stream timer lives only here; it used to count the stream's
    /// running time up). Without a stream timer there's no number at all. The last few seconds turn red and tick.
    /// Fills this RectTransform. Everything is built at runtime, so older scenes need no Rebuild.
    /// </summary>
    public sealed class StreamOverlayView : MonoBehaviour
    {
        const float BadgeWidth = 108f;
        const float IconSize = 24f;
        const float IconGap = 10f;

        Image m_Badge;
        Image m_Dot;
        TMP_Text m_Live;
        Image m_Icon;
        TMP_Text m_Timer;
        TooltipTrigger m_TimerTip;
        bool m_Built;
        bool m_Streaming;
        float m_Seconds = -1f;
        int m_LastSecond = -1;

        void Build()
        {
            if (m_Built) return;
            m_Built = true;
            m_Badge = UiFactory.Image("Badge", transform, new Color(0.85f, 0.1f, 0.2f, 0.95f), RuntimeSprites.Rounded, true);
            UiFactory.Place(m_Badge.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f), Vector2.zero, new Vector2(BadgeWidth, 0f));
            m_Dot = UiFactory.Image("Dot", m_Badge.transform, Color.white, RuntimeSprites.Circle);
            UiFactory.Place(m_Dot.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(12f, -8f), new Vector2(28f, 8f));
            m_Live = UiFactory.Text("Live", m_Badge.transform, 22f, Color.white, TextAlignmentOptions.MidlineLeft, true);
            SkinnedText.Attach(m_Live, TextColourIds.FacecamLive);
            UiFactory.Place(m_Live.rectTransform, Vector2.zero, Vector2.one, new Vector2(34f, 0f), new Vector2(-6f, 0f));

            // The stream timer: the hourglass (UI Skin > IconTimer) and the time left, on the facecam's dark screen.
            m_Icon = UiFactory.Image("Hourglass", transform, Color.white, null);
            m_Icon.preserveAspect = true;
            var iconRect = m_Icon.rectTransform;
            iconRect.anchorMin = iconRect.anchorMax = new Vector2(0f, 0.5f);
            iconRect.pivot = new Vector2(0f, 0.5f);
            iconRect.anchoredPosition = new Vector2(BadgeWidth + IconGap, 0f);
            iconRect.sizeDelta = new Vector2(IconSize, IconSize);
            m_Timer = UiFactory.Text("Timer", transform, 22f, UIPalette.Text, TextAlignmentOptions.MidlineLeft, true);
            SkinnedText.Attach(m_Timer, TextColourIds.FacecamTime);
            UiFactory.Place(m_Timer.rectTransform, Vector2.zero, Vector2.one, new Vector2(BadgeWidth + IconGap + IconSize + 6f, 0f), Vector2.zero);
            m_Timer.enableAutoSizing = true;
            m_Timer.fontSizeMin = 14f;
            m_Timer.fontSizeMax = 22f;
            m_Timer.textWrappingMode = TextWrappingModes.NoWrap;
            m_Timer.raycastTarget = true;
            m_TimerTip = m_Timer.gameObject.AddComponent<TooltipTrigger>();
            ApplyIcon();
            UISkin.SkinChanged += ApplyIcon;
            Refresh();
        }

        void Awake() => Build();

        void OnDestroy() => UISkin.SkinChanged -= ApplyIcon;

        void ApplyIcon()
        {
            if (m_Icon == null) return;
            var skin = GameDatabase.Instance.skin;
            m_Icon.sprite = skin != null ? skin.GetSprite(SkinSlot.IconTimer) : null;
            Refresh();
        }

        /// <summary>The board on screen: the badge shows during its stream.</summary>
        public void Render(PlayerState s)
        {
            Build();
            m_Streaming = s != null && s.Phase == GamePhase.Party;
            m_Live.text = Loc.Get("overlay.live");
            Refresh();
        }

        /// <summary>
        /// The stream timer for the stream on screen (call every frame). Negative hides the number: no stream timer in this
        /// match, or the timer running belongs to another player's stream.
        /// </summary>
        /// <param name="tip">What hovering the number says.</param>
        /// <param name="mine">Your own stream: the last seconds tick audibly.</param>
        public void SetCountdown(float seconds, string tip, bool mine)
        {
            Build();
            m_Seconds = m_Streaming ? seconds : -1f;
            if (m_TimerTip != null) m_TimerTip.Text = tip;
            Refresh();
            if (m_Seconds < 0f)
            {
                m_LastSecond = -1;
                return;
            }

            int whole = Mathf.CeilToInt(m_Seconds);
            m_Timer.text = Format(whole);
            bool warning = whole <= TurnTimers.WarningSeconds;
            var ink = warning ? UIPalette.Red : UIPalette.Text;
            m_Timer.color = ink;
            m_Icon.color = GameIcons.SlotTint(SkinSlot.IconTimer, ink);
            if (warning && whole != m_LastSecond && whole > 0)
            {
                Fx.Play(FxCue.CounterPunch, m_Timer.transform, 0.5f);
                if (mine) AudioService.PlayPitched(Sfx.Click, 1.6f, 0.8f);
            }
            m_LastSecond = whole;
        }

        /// <summary>"1:05", "0:09".</summary>
        static string Format(int seconds)
        {
            seconds = Mathf.Max(0, seconds);
            return $"{seconds / 60}:{seconds % 60:00}";
        }

        void Refresh()
        {
            if (!m_Built) return;
            // The LIVE badge is dressing (FX Library > Stream Overlay can switch it off); the timer always shows when there is one.
            bool badge = m_Streaming && FxLibrary.Current.streamOverlay;
            bool timer = m_Streaming && m_Seconds >= 0f;
            m_Badge.gameObject.SetActive(badge);
            m_Timer.gameObject.SetActive(timer);
            m_Icon.gameObject.SetActive(timer && m_Icon.sprite != null);
            // Without the badge the timer moves into its place.
            float x = badge ? BadgeWidth + IconGap : 0f;
            var iconPosition = new Vector2(x, 0f);
            if (m_Icon.rectTransform.anchoredPosition != iconPosition) m_Icon.rectTransform.anchoredPosition = iconPosition;
            float textX = x + (m_Icon.sprite != null ? IconSize + 6f : 0f);
            var offset = new Vector2(textX, m_Timer.rectTransform.offsetMin.y);
            if (m_Timer.rectTransform.offsetMin != offset) m_Timer.rectTransform.offsetMin = offset;
        }

        void Update()
        {
            if (!m_Built || m_Dot == null || !m_Dot.gameObject.activeInHierarchy) return;
            m_Dot.color = Color.white.WithAlpha(0.5f + 0.5f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 2.5f)));
        }
    }
}
