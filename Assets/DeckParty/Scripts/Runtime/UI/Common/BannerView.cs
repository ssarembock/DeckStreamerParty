using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>Big centre-screen callout ("POLICE RAID!", "NIGHT 7", "VICTORY!").</summary>
    public sealed class BannerView : MonoBehaviour
    {
        [SerializeField] internal CanvasGroup group;
        [SerializeField] internal RectTransform panel;
        [SerializeField] internal Image background;
        [SerializeField] internal TMP_Text titleLabel;
        [SerializeField] internal TMP_Text subtitleLabel;
        [Tooltip("Website look: a white card with a black border; the callout's colour goes on this stripe and (darkened to " +
                 "read on white) on the title, instead of tinting the whole panel.")]
        [SerializeField] internal Image accent;
        [SerializeField] internal bool siteStyle;

        Coroutine m_Routine;

        /// <summary>A callout is on screen (couch play waits for it before the hand-over).</summary>
        public bool IsShowing => m_Routine != null && group != null && group.alpha > 0.01f;

        /// <summary>
        /// A callout is playing, from its very first frame (still transparent then, so <see cref="IsShowing"/> is false) until
        /// it has faded out (2026-12-07: the tutorial waits on this, so its panel never appears over a callout).
        /// </summary>
        public bool IsBusy => m_Routine != null;

        /// <summary>The next stream pop-up (<see cref="ShowStreamCount"/>) is playing, first frame to fade-out.</summary>
        public bool IsShowingStreamCount => m_Routine != null && m_CountPlaying;

        bool m_CountPlaying;

        struct Queued
        {
            public string title, subtitle;
            public Color color;
            public float hold;
        }

        /// <summary>Callouts waiting for the one on screen (<see cref="ShowAfter"/>), in order.</summary>
        readonly Queue<Queued> m_Queue = new Queue<Queued>();

        void Awake()
        {
            group.alpha = 0f;
            group.blocksRaycasts = false;
        }

        // A callout cut short by the banner switching off (its coroutine stops with it) is over: nothing waits on it for ever.
        void OnDisable()
        {
            m_Routine = null;
            m_CountPlaying = false;
            m_Queue.Clear();
            if (group != null) group.alpha = 0f;
        }

        public void Show(string title, string subtitle, Color color, float hold = 1.3f)
        {
            if (!isActiveAndEnabled) return;
            if (m_Routine != null) StopCoroutine(m_Routine);
            m_CountPlaying = false;
            m_Routine = StartCoroutine(Play(title, subtitle, color, hold));
        }

        /// <summary>
        /// Like <see cref="Show"/>, but a callout already on screen (the next stream pop-up, say) plays to its end first
        /// (2026-12-08: a rival's Raid / Wealth Tax / Unclean The Room is announced after the stream count, not over it).
        /// </summary>
        public void ShowAfter(string title, string subtitle, Color color, float hold = 1.3f)
        {
            if (!isActiveAndEnabled) return;
            if (m_Routine == null)
            {
                Show(title, subtitle, color, hold);
                return;
            }
            m_Queue.Enqueue(new Queued { title = title, subtitle = subtitle, color = color, hold = hold });
        }

        /// <summary>A callout ended: the next queued one starts (else the banner rests).</summary>
        void Finished()
        {
            m_Routine = null;
            m_CountPlaying = false;
            if (m_Queue.Count == 0 || !isActiveAndEnabled) return;
            var next = m_Queue.Dequeue();
            m_Routine = StartCoroutine(Play(next.title, next.subtitle, next.color, next.hold));
        }

        IEnumerator Play(string title, string subtitle, Color color, float hold)
        {
            ShowCountRow(false);
            titleLabel.text = title;
            subtitleLabel.text = siteStyle ? LightText.AdaptOn(subtitleLabel.transform, subtitle ?? string.Empty) : subtitle ?? string.Empty;
            subtitleLabel.gameObject.SetActive(!string.IsNullOrEmpty(subtitle));
            if (siteStyle)
            {
                titleLabel.color = LightText.ReadableOn(titleLabel.transform, color);
                if (accent != null) accent.color = color;
            }
            else
            {
                titleLabel.color = color;
                if (background != null) background.color = new Color(color.r * 0.25f, color.g * 0.25f, color.b * 0.25f, 0.88f);
            }

            group.alpha = 0f;
            panel.localScale = Vector3.one * 0.6f;
            yield return UITween.Run(0.25f, t =>
            {
                group.alpha = t;
                panel.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, UITween.EaseOutBack(t));
            });

            float end = Time.unscaledTime + UITween.Scaled(hold);
            while (Time.unscaledTime < end) yield return null;

            yield return UITween.Run(0.25f, t =>
            {
                group.alpha = 1f - t;
                panel.localScale = Vector3.one * (1f + t * 0.08f);
            });
            group.alpha = 0f;
            Finished();
        }

        // ================================================================== the stream count (2026-12-05)

        RectTransform m_CountRow;
        Image m_CountIcon;
        RectTransform m_Digits;
        TMP_Text m_OldNumber;
        TMP_Text m_NewNumber;
        TMP_Text m_Total;
        TMP_Text m_Whose;
        Vector2 m_PanelSize;
        bool m_PanelSized;

        /// <summary>
        /// A stream starts (UI Skin > Next stream pop-up): the stream icon and "<paramref name="from"/>/<paramref name="total"/>",
        /// then <paramref name="from"/> slides up and out as <paramref name="to"/> slides up into its place. <paramref name="whose"/>
        /// (optional) names whose stream it is in multiplayer and couch play.
        /// </summary>
        public void ShowStreamCount(int from, int to, int total, string whose, Sprite icon, Color iconColour, Color accentColour)
        {
            if (!isActiveAndEnabled) return;
            if (m_Routine != null) StopCoroutine(m_Routine);
            m_CountPlaying = true;
            m_Routine = StartCoroutine(PlayCount(from, to, total, whose, icon, iconColour, accentColour));
        }

        IEnumerator PlayCount(int from, int to, int total, string whose, Sprite icon, Color iconColour, Color accentColour)
        {
            var look = StreamPopUpLook.OrDefault;
            EnsureCountRow();
            ShowCountRow(true);
            titleLabel.gameObject.SetActive(false);
            if (accent != null) accent.color = accentColour;
            else if (!siteStyle && background != null) background.color = new Color(accentColour.r * 0.25f, accentColour.g * 0.25f, accentColour.b * 0.25f, 0.88f);

            // Colours: the UI Skin's when ticked, otherwise the banner card's own text colours.
            var text = siteStyle ? SiteColours.Get(SiteColourRole.Text, panel) : Color.white;
            var dim = siteStyle ? SiteColours.Get(SiteColourRole.SecondaryText, panel) : UIPalette.TextDim;
            var numberColour = look.numberColour.Or(text);
            m_OldNumber.color = numberColour;
            m_NewNumber.color = numberColour;
            m_Total.color = look.totalColour.Or(dim);

            m_CountIcon.gameObject.SetActive(icon != null);
            if (icon != null)
            {
                m_CountIcon.sprite = icon;
                m_CountIcon.color = look.iconColour.Or(iconColour);
                float aspect = icon.rect.height > 0f ? icon.rect.width / icon.rect.height : 1f;
                m_CountIcon.rectTransform.sizeDelta = new Vector2(look.iconSize * aspect, look.iconSize);
            }

            m_OldNumber.fontSize = look.numberSize;
            m_NewNumber.fontSize = look.numberSize;
            m_Total.fontSize = look.totalSize;
            m_OldNumber.text = Mathf.Max(0, from).ToString();
            m_NewNumber.text = Mathf.Max(0, to).ToString();
            m_Total.text = "/" + Mathf.Max(0, total);

            // The digits box fits the wider of the two numbers; the row is centred in the card.
            float digitsWidth = Mathf.Max(m_OldNumber.GetPreferredValues(m_OldNumber.text).x, m_NewNumber.GetPreferredValues(m_NewNumber.text).x) + 6f;
            float digitsHeight = look.numberSize * 1.05f;
            float totalWidth = m_Total.GetPreferredValues(m_Total.text).x + 4f;
            float iconWidth = icon != null ? m_CountIcon.rectTransform.sizeDelta.x : 0f;
            float gap = icon != null ? look.gap : 0f;
            float rowWidth = iconWidth + gap + digitsWidth + totalWidth;
            float rowHeight = Mathf.Max(icon != null ? look.iconSize : 0f, digitsHeight);
            m_CountRow.sizeDelta = new Vector2(rowWidth, rowHeight);
            float x = -rowWidth * 0.5f;
            if (icon != null)
            {
                m_CountIcon.rectTransform.anchoredPosition = new Vector2(x + iconWidth * 0.5f, 0f);
                x += iconWidth + gap;
            }
            m_Digits.sizeDelta = new Vector2(digitsWidth, digitsHeight);
            m_Digits.anchoredPosition = new Vector2(x + digitsWidth * 0.5f, 0f);
            x += digitsWidth;
            m_Total.rectTransform.sizeDelta = new Vector2(totalWidth, digitsHeight);
            // The total sits on the number's baseline (lower than centred, like a fraction written inline).
            m_Total.rectTransform.anchoredPosition = new Vector2(x + totalWidth * 0.5f, -(look.numberSize - look.totalSize) * 0.28f);

            bool showWhose = look.showWhose && !string.IsNullOrEmpty(whose);
            m_Whose.gameObject.SetActive(showWhose);
            subtitleLabel.gameObject.SetActive(false);
            if (showWhose)
            {
                m_Whose.text = siteStyle ? LightText.AdaptOn(m_Whose.transform, whose) : whose;
                m_Whose.color = dim;
            }

            // The card fits the row (its built size comes back for the other callouts).
            if (!m_PanelSized)
            {
                m_PanelSize = panel.sizeDelta;
                m_PanelSized = true;
            }
            float whoseHeight = showWhose ? 46f : 0f;
            panel.sizeDelta = new Vector2(Mathf.Max(460f, rowWidth + 140f), rowHeight + 64f + whoseHeight);
            m_CountRow.anchoredPosition = new Vector2(0f, whoseHeight * 0.5f);
            m_Whose.rectTransform.anchoredPosition = new Vector2(0f, -(rowHeight * 0.5f) + 2f);

            m_OldNumber.rectTransform.anchoredPosition = Vector2.zero;
            m_NewNumber.rectTransform.anchoredPosition = new Vector2(0f, -digitsHeight);
            m_OldNumber.alpha = 1f;
            m_NewNumber.alpha = 0f;
            m_CountRow.localScale = Vector3.one;

            group.alpha = 0f;
            panel.localScale = Vector3.one * 0.6f;
            yield return UITween.Run(0.25f, t =>
            {
                group.alpha = t;
                panel.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, UITween.EaseOutBack(t));
            });

            float wait = Time.unscaledTime + UITween.Scaled(look.rollDelay);
            while (Time.unscaledTime < wait) yield return null;

            // The roll: the old number slides up and out, the new one slides up into its place (overshooting a little).
            float bounce = look.rollBounce;
            yield return UITween.Run(look.rollSeconds, t =>
            {
                float outT = UITween.EaseOutCubic(Mathf.Clamp01(t * 1.25f));
                m_OldNumber.rectTransform.anchoredPosition = new Vector2(0f, digitsHeight * outT);
                m_OldNumber.alpha = 1f - outT;
                float inT = bounce > 0f ? EaseOutBackBy(t, bounce * 6f) : UITween.EaseOutCubic(t);
                m_NewNumber.rectTransform.anchoredPosition = new Vector2(0f, Mathf.LerpUnclamped(-digitsHeight, 0f, inT));
                m_NewNumber.alpha = Mathf.Clamp01(t * 2.2f);
            });
            m_NewNumber.rectTransform.anchoredPosition = Vector2.zero;
            m_NewNumber.alpha = 1f;
            m_OldNumber.alpha = 0f;

            // It lands: a pop, and the number flashes the callout's colour.
            if (look.landPunch > 0f)
            {
                float punch = look.landPunch;
                yield return UITween.Run(0.28f, t =>
                {
                    float s = 1f + Mathf.Sin(t * Mathf.PI) * punch;
                    m_CountRow.localScale = Vector3.one * s;
                    m_NewNumber.color = Color.Lerp(numberColour, accentColour, Mathf.Sin(t * Mathf.PI) * 0.7f);
                });
                m_CountRow.localScale = Vector3.one;
                m_NewNumber.color = numberColour;
            }

            float end = Time.unscaledTime + UITween.Scaled(look.holdSeconds);
            while (Time.unscaledTime < end) yield return null;

            yield return UITween.Run(0.25f, t =>
            {
                group.alpha = 1f - t;
                panel.localScale = Vector3.one * (1f + t * 0.08f);
            });
            group.alpha = 0f;
            Finished();
        }

        static float EaseOutBackBy(float t, float overshoot)
        {
            float c3 = overshoot + 1f;
            return 1f + c3 * Mathf.Pow(t - 1f, 3f) + overshoot * Mathf.Pow(t - 1f, 2f);
        }

        /// <summary>The counter row is built once, in the card, at runtime (no Rebuild needed).</summary>
        void EnsureCountRow()
        {
            if (m_CountRow != null) return;
            m_CountRow = UiFactory.Rect("StreamCount", panel);
            m_CountRow.anchorMin = m_CountRow.anchorMax = new Vector2(0.5f, 0.5f);
            m_CountRow.pivot = new Vector2(0.5f, 0.5f);

            m_CountIcon = UiFactory.Image("Icon", m_CountRow, Color.white);
            m_CountIcon.preserveAspect = true;
            m_CountIcon.raycastTarget = false;
            Centre(m_CountIcon.rectTransform);

            m_Digits = UiFactory.Rect("Digits", m_CountRow);
            Centre(m_Digits);
            m_Digits.gameObject.AddComponent<RectMask2D>();
            m_OldNumber = Number("Old", m_Digits);
            m_NewNumber = Number("New", m_Digits);

            m_Total = UiFactory.Text("Total", m_CountRow, 70f, Color.black, TMPro.TextAlignmentOptions.Left, true);
            m_Total.textWrappingMode = TextWrappingModes.NoWrap;
            m_Total.raycastTarget = false;
            Centre(m_Total.rectTransform);

            m_Whose = UiFactory.Text("Whose", panel, 26f, Color.black, TMPro.TextAlignmentOptions.Center);
            m_Whose.raycastTarget = false;
            var whose = m_Whose.rectTransform;
            whose.anchorMin = whose.anchorMax = new Vector2(0.5f, 0.5f);
            whose.pivot = new Vector2(0.5f, 1f);
            whose.sizeDelta = new Vector2(900f, 40f);
        }

        static TMP_Text Number(string name, RectTransform parent)
        {
            var text = UiFactory.Text(name, parent, 120f, Color.black, TMPro.TextAlignmentOptions.Center, true);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.raycastTarget = false;
            UiFactory.Stretch(text.rectTransform);
            return text;
        }

        static void Centre(RectTransform rect)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
        }

        /// <summary>The counter row (stream count) or the usual title; the card's built size comes back with the title.</summary>
        void ShowCountRow(bool on)
        {
            if (m_CountRow != null) m_CountRow.gameObject.SetActive(on);
            if (m_Whose != null) m_Whose.gameObject.SetActive(false);
            if (on) return;
            titleLabel.gameObject.SetActive(true);
            if (m_PanelSized)
            {
                panel.sizeDelta = m_PanelSize;
                m_PanelSized = false;
            }
        }
    }
}
