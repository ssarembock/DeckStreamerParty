using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// The pop-up when an achievement unlocks (2026-12-18): a card slides in from a corner of the screen (UI Skin >
    /// Achievements > Pop-up), its icon pops onto a plate with a ring burst, a light sweeps across it, it stays a few seconds
    /// and slides away. Several unlocks queue one after another. It has its own canvas above everything (menus, the game, the
    /// tutorial, the gamepad selector) and never takes clicks. Built at runtime; lives across scenes.
    /// </summary>
    [AddComponentMenu("")]
    public sealed class AchievementPopUp : MonoBehaviour
    {
        const int SortingOrder = 170;
        const float Padding = 20f;
        const float SlideIn = 0.45f;
        const float SlideOut = 0.32f;
        const float Gap = 0.18f;

        static AchievementPopUp s_Instance;

        readonly Queue<AchievementDefinition> m_Queue = new Queue<AchievementDefinition>();
        RectTransform m_Root;
        RectTransform m_Card;
        CanvasGroup m_Group;
        Image m_Fill;
        Image m_Border;
        Image m_Stripe;
        Image m_Plate;
        Image m_Icon;
        Image m_Burst;
        Image m_Shine;
        TextMeshProUGUI m_Kicker;
        TextMeshProUGUI m_Name;
        TextMeshProUGUI m_Description;
        Coroutine m_Running;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => s_Instance = null;

        /// <summary>Shows the pop-up for an achievement (queued behind any showing now).</summary>
        public static void Show(AchievementDefinition definition)
        {
            if (definition == null) return;
            if (s_Instance == null) Create();
            s_Instance.m_Queue.Enqueue(definition);
            if (s_Instance.m_Running == null) s_Instance.m_Running = s_Instance.StartCoroutine(s_Instance.RunQueue());
        }

        static void Create()
        {
            var go = new GameObject("[AchievementPopUp]", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            DontDestroyOnLoad(go);
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = SortingOrder;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            s_Instance = go.AddComponent<AchievementPopUp>();
            s_Instance.Build();
        }

        void OnDestroy()
        {
            if (s_Instance == this) s_Instance = null;
        }

        void Build()
        {
            m_Root = (RectTransform)transform;
            m_Card = UiFactory.Rect("Card", m_Root);
            m_Group = m_Card.gameObject.AddComponent<CanvasGroup>();
            m_Group.blocksRaycasts = false;
            m_Group.interactable = false;
            m_Group.alpha = 0f;
            // Keeps the shine inside the card.
            m_Card.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(6, 6);

            m_Fill = UiFactory.Image("Fill", m_Card, Color.white, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(m_Fill.rectTransform);
            m_Stripe = UiFactory.Image("Stripe", m_Card, Color.white, RuntimeSprites.Square);
            UiFactory.Place(m_Stripe.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 10f), new Vector2(7f, -10f));
            m_Shine = UiFactory.Image("Shine", m_Card, new Color(1f, 1f, 1f, 0f), RuntimeSprites.Glow);
            m_Shine.rectTransform.anchorMin = m_Shine.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            m_Shine.rectTransform.sizeDelta = new Vector2(160f, 420f);
            m_Shine.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -18f);
            m_Border = UiFactory.Image("Border", m_Card, Color.white, RuntimeSprites.RoundedFrame, true);
            UiFactory.Stretch(m_Border.rectTransform);

            var iconHolder = UiFactory.Rect("IconHolder", m_Card);
            iconHolder.anchorMin = iconHolder.anchorMax = new Vector2(0f, 0.5f);
            iconHolder.pivot = new Vector2(0.5f, 0.5f);
            m_Burst = UiFactory.Image("Burst", iconHolder, new Color(1f, 1f, 1f, 0f), RuntimeSprites.Ring);
            UiFactory.Stretch(m_Burst.rectTransform);
            m_Plate = UiFactory.Image("Plate", iconHolder, Color.white, RuntimeSprites.Circle);
            UiFactory.Stretch(m_Plate.rectTransform);
            m_Icon = UiFactory.Image("Icon", iconHolder, Color.white);
            UiFactory.Stretch(m_Icon.rectTransform, 10f);

            m_Kicker = UiFactory.Text("Kicker", m_Card, 18f, Color.white, TextAlignmentOptions.BottomLeft, true);
            m_Name = UiFactory.Text("Name", m_Card, 30f, Color.white, TextAlignmentOptions.Left);
            m_Name.fontStyle = FontStyles.Bold;
            m_Name.overflowMode = TextOverflowModes.Ellipsis;
            m_Description = UiFactory.Text("Description", m_Card, 20f, Color.white, TextAlignmentOptions.TopLeft);
            m_Description.fontSizeMin = 14f;
        }

        IEnumerator RunQueue()
        {
            while (m_Queue.Count > 0)
            {
                var definition = m_Queue.Dequeue();
                yield return Play(definition);
                yield return new WaitForSecondsRealtime(Gap);
            }
            m_Running = null;
        }

        IEnumerator Play(AchievementDefinition definition)
        {
            var look = AchievementLook.OrDefault;
            Paint(definition, look, out Vector2 rest, out Vector2 hidden);
            AudioService.Play(Sfx.StarArrive);

            var holder = (RectTransform)m_Icon.transform.parent;
            holder.localScale = Vector3.zero;
            m_Card.anchoredPosition = hidden;
            m_Group.alpha = 0f;

            // Slide in (a little overshoot).
            float t = 0f;
            bool iconPopped = false;
            while (t < SlideIn)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / SlideIn);
                m_Card.anchoredPosition = Vector2.LerpUnclamped(hidden, rest, UITween.EaseOutBack(k));
                m_Group.alpha = Mathf.Clamp01(k * 2.5f);
                if (!iconPopped && k > 0.45f)
                {
                    iconPopped = true;
                    StartCoroutine(PopIcon(holder, look));
                }
                yield return null;
            }
            m_Card.anchoredPosition = rest;
            m_Group.alpha = 1f;
            if (!iconPopped) StartCoroutine(PopIcon(holder, look));
            if (look.popUpShine) StartCoroutine(Shine());

            float hold = Mathf.Max(1f, look.popUpSeconds);
            float waited = 0f;
            while (waited < hold)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }

            // Slide back out.
            t = 0f;
            while (t < SlideOut)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / SlideOut);
                m_Card.anchoredPosition = Vector2.Lerp(rest, hidden, k * k);
                m_Group.alpha = 1f - k;
                yield return null;
            }
            m_Group.alpha = 0f;
        }

        IEnumerator PopIcon(RectTransform holder, AchievementLook look)
        {
            const float duration = 0.42f;
            var burst = m_Burst.rectTransform;
            var colour = look.accent;
            float t = 0f;
            while (t < duration * 1.6f)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / duration);
                holder.localScale = Vector3.one * Mathf.LerpUnclamped(0.2f, 1f, UITween.EaseOutBack(k));
                float b = Mathf.Clamp01(t / (duration * 1.6f));
                burst.localScale = Vector3.one * Mathf.Lerp(1f, 1.9f, UITween.EaseOutCubic(b));
                m_Burst.color = new Color(colour.r, colour.g, colour.b, (1f - b) * 0.85f);
                yield return null;
            }
            holder.localScale = Vector3.one;
            m_Burst.color = new Color(colour.r, colour.g, colour.b, 0f);
        }

        IEnumerator Shine()
        {
            const float duration = 0.75f;
            var rect = m_Shine.rectTransform;
            float width = m_Card.rect.width;
            float t = 0f;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / duration);
                rect.anchoredPosition = new Vector2(Mathf.Lerp(-120f, width + 120f, UITween.EaseInOut(k)), 0f);
                m_Shine.color = new Color(1f, 1f, 1f, Mathf.Sin(k * Mathf.PI) * 0.28f);
                yield return null;
            }
            m_Shine.color = new Color(1f, 1f, 1f, 0f);
        }

        /// <summary>Fills the card for an achievement and works out where it rests and where it slides from.</summary>
        void Paint(AchievementDefinition definition, AchievementLook look, out Vector2 rest, out Vector2 hidden)
        {
            float icon = look.popUpIconSize;
            float width = look.popUpWidth;
            float height = Mathf.Max(132f, icon + Padding * 2f);
            m_Card.sizeDelta = new Vector2(width, height);

            // The corner.
            bool right = look.popUpCorner == AchievementPopUpCorner.TopRight || look.popUpCorner == AchievementPopUpCorner.BottomRight;
            bool left = look.popUpCorner == AchievementPopUpCorner.TopLeft || look.popUpCorner == AchievementPopUpCorner.BottomLeft;
            bool top = look.popUpCorner == AchievementPopUpCorner.TopRight || look.popUpCorner == AchievementPopUpCorner.TopCentre ||
                       look.popUpCorner == AchievementPopUpCorner.TopLeft;
            var anchor = new Vector2(right ? 1f : left ? 0f : 0.5f, top ? 1f : 0f);
            m_Card.anchorMin = m_Card.anchorMax = anchor;
            m_Card.pivot = anchor;
            var offset = look.popUpOffset;
            rest = new Vector2(right ? -offset.x : left ? offset.x : 0f, top ? -offset.y : offset.y);
            // Side corners slide in sideways; the centre ones drop in (or rise).
            if (right) hidden = rest + new Vector2(width + offset.x + 60f, 0f);
            else if (left) hidden = rest - new Vector2(width + offset.x + 60f, 0f);
            else hidden = rest + new Vector2(0f, top ? height + offset.y + 60f : -(height + offset.y + 60f));

            // Card colours and art.
            m_Fill.sprite = look.popUpArt != null ? look.popUpArt : RuntimeSprites.Rounded;
            m_Fill.type = Image.Type.Sliced;
            m_Fill.color = look.Fill;
            m_Border.color = look.Border;
            m_Border.gameObject.SetActive(look.popUpArt == null);
            m_Stripe.color = look.accent;

            // Icon.
            var holder = (RectTransform)m_Icon.transform.parent;
            holder.sizeDelta = new Vector2(icon, icon);
            holder.anchoredPosition = new Vector2(Padding + 10f + icon * 0.5f, 0f);
            AchievementVisuals.PaintIcon(m_Plate, m_Icon, definition, true, look);
            if (!look.iconPlate) m_Plate.gameObject.SetActive(false);

            // Texts.
            float textLeft = Padding + 10f + icon + 22f;
            m_Kicker.text = Loc.Get("achievements.popup_kicker");
            m_Kicker.color = look.accent;
            UiFactory.Place(m_Kicker.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(textLeft, -40f), new Vector2(-Padding, -14f));
            m_Name.text = Achievements.Name(definition);
            m_Name.color = look.Title;
            UiFactory.Place(m_Name.rectTransform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(textLeft, -80f), new Vector2(-Padding, -40f));
            m_Description.text = Achievements.Description(definition, true);
            m_Description.color = look.Text;
            UiFactory.Place(m_Description.rectTransform, new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(textLeft, 12f), new Vector2(-Padding, -82f));
        }
    }
}
