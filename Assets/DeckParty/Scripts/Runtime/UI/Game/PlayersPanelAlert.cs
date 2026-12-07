using System.Collections;
using System.Collections.Generic;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Multiplayer's Players panel (2026-12-05): when another player's stream ends Deplatformed or Server Down, an alert drops
    /// in at the top of the panel (their name and DEPLATFORMED! / SERVER DOWN! over a burst of rays, with a shake) and holds.
    /// Then (2026-12-07) the words fade away where they are while only the icon flies on an arc, shrinking, into the spot
    /// beside the player's row of icons. When it lands the card shakes slightly, the icon is added there and the reason
    /// shows beside it for a moment (<see cref="PlayerRowView.PopOutcomeBadge"/>). Several at once play one after another. Built at runtime on
    /// the Players card (no Rebuild); colours and timing in UI Skin > Players panel alerts.
    /// </summary>
    public sealed class PlayersPanelAlert : MonoBehaviour
    {
        struct Pending
        {
            public string Name;
            public Color PlayerColour;
            public bool Deplatformed;
            public PlayerRowView Row;
        }

        readonly Queue<Pending> m_Queue = new Queue<Pending>();
        Coroutine m_Routine;

        RectTransform m_Root;
        CanvasGroup m_Group;
        CanvasGroup m_BodyGroup;
        Image m_Fill;
        Image m_Rays;
        Image m_Icon;
        TMP_Text m_Title;
        TMP_Text m_Name;

        public static PlayersPanelAlert On(RectTransform panel)
        {
            if (panel == null) return null;
            if (!panel.TryGetComponent<PlayersPanelAlert>(out var alert)) alert = panel.gameObject.AddComponent<PlayersPanelAlert>();
            return alert;
        }

        /// <summary>Queues an alert for <paramref name="name"/>'s stream; it ends flying into <paramref name="row"/>'s badge.</summary>
        public void Play(string name, Color playerColour, bool deplatformed, PlayerRowView row)
        {
            m_Queue.Enqueue(new Pending { Name = name, PlayerColour = playerColour, Deplatformed = deplatformed, Row = row });
            if (m_Routine == null && isActiveAndEnabled) m_Routine = StartCoroutine(Run());
        }

        void OnDisable()
        {
            // Anything still waiting lands at once (its badge shows), so nothing is left hidden.
            while (m_Queue.Count > 0)
            {
                var pending = m_Queue.Dequeue();
                if (pending.Row != null) pending.Row.PopOutcomeBadge();
            }
            if (m_Root != null) m_Root.gameObject.SetActive(false);
            m_Routine = null;
        }

        IEnumerator Run()
        {
            while (m_Queue.Count > 0)
            {
                var next = m_Queue.Dequeue();
                yield return PlayOne(next);
            }
            m_Routine = null;
        }

        IEnumerator PlayOne(Pending alert)
        {
            Build();
            var look = StreamAlertLook.OrDefault;
            var colour = alert.Deplatformed ? look.deplatformColour : look.serverDownColour;
            var panel = (RectTransform)transform;

            m_Root.gameObject.SetActive(true);
            m_Root.SetAsLastSibling();
            float height = look.alertHeight;
            float width = Mathf.Max(200f, panel.rect.width - 16f);
            m_Root.sizeDelta = new Vector2(width, height);
            var rest = new Vector2(0f, -8f);
            m_Root.anchoredPosition = rest;
            m_Root.localScale = Vector3.one;
            m_Root.localRotation = Quaternion.identity;

            m_BodyGroup.alpha = 1f;
            m_Icon.rectTransform.localScale = Vector3.one;
            m_Fill.color = colour;
            m_Rays.color = new Color(1f, 1f, 1f, 0.35f);
            m_Icon.sprite = PlayerRowView.OutcomeIcon(alert.Deplatformed);
            m_Icon.color = PlayerRowView.OutcomeIconTint(alert.Deplatformed, look.textColour);
            float iconSize = height - 14f;
            m_Icon.rectTransform.sizeDelta = new Vector2(iconSize, iconSize);
            m_Icon.rectTransform.anchoredPosition = new Vector2(10f + iconSize * 0.5f, 0f);
            m_Rays.rectTransform.sizeDelta = new Vector2(iconSize * 2.4f, iconSize * 2.4f);
            m_Rays.rectTransform.anchoredPosition = m_Icon.rectTransform.anchoredPosition;

            m_Title.text = alert.Deplatformed ? Terms.Raid : Loc.Get("term.overload");
            m_Title.color = look.textColour;
            m_Title.fontSizeMax = height * 0.42f;
            m_Name.text = GuestVisuals.Colored(alert.Name ?? string.Empty, Color.Lerp(alert.PlayerColour, Color.white, 0.55f));
            m_Name.color = look.textColour;
            m_Name.fontSize = height * 0.27f;
            float textLeft = 20f + iconSize;
            Place(m_Name.rectTransform, textLeft, height * 0.5f, width - textLeft - 10f, height * 0.42f);
            Place(m_Title.rectTransform, textLeft, -height * 0.02f - height * 0.06f, width - textLeft - 10f, height * 0.52f);

            AudioService.Play(alert.Deplatformed ? Sfx.Raid : Sfx.FireMarshal);

            // Drop in from above the panel with a little overshoot, then shake.
            float shake = look.shake;
            yield return UITween.Run(0.34f, t =>
            {
                m_Group.alpha = Mathf.Clamp01(t * 3f);
                m_Root.anchoredPosition = rest + new Vector2(0f, Mathf.LerpUnclamped(height * 1.4f, 0f, UITween.EaseOutBack(t)));
                m_Root.localScale = Vector3.one * Mathf.LerpUnclamped(1.25f, 1f, UITween.EaseOutCubic(t));
            });
            yield return UITween.Run(0.45f, t =>
            {
                float s = Mathf.Sin(t * Mathf.PI * 9f) * (1f - t) * shake;
                m_Root.anchoredPosition = rest + new Vector2(s, 0f);
                m_Root.localRotation = Quaternion.Euler(0f, 0f, s * 0.25f);
            });
            m_Root.anchoredPosition = rest;
            m_Root.localRotation = Quaternion.identity;

            // Hold, the rays turning behind the icon.
            float end = Time.unscaledTime + UITween.Scaled(look.alertSeconds);
            while (Time.unscaledTime < end)
            {
                m_Rays.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -Time.unscaledTime * 60f);
                float glow = 0.25f + Mathf.Sin(Time.unscaledTime * 6f) * 0.1f;
                m_Rays.color = new Color(1f, 1f, 1f, glow);
                yield return null;
            }

            // 2026-12-07: the words stay where they are and fade away; only the icon flies, shrinking, into the badge in the
            // player's row of icons (or everything just fades when the row has gone).
            var badge = alert.Row != null ? alert.Row.OutcomeBadge : null;
            if (badge != null && badge.gameObject.activeInHierarchy)
            {
                var icon = m_Icon.rectTransform;
                var from = icon.position;
                float startSize = icon.sizeDelta.y * icon.lossyScale.y;
                yield return UITween.Run(0.5f, t =>
                {
                    float e = UITween.EaseInOut(t);
                    m_BodyGroup.alpha = 1f - Mathf.Clamp01(t / 0.6f);
                    var target = badge.TransformPoint(badge.rect.center);
                    // An arc: up a little before diving in.
                    var mid = Vector3.Lerp(from, target, 0.5f) + Vector3.up * (height * 0.6f * m_Root.lossyScale.y);
                    icon.position = Vector3.Lerp(Vector3.Lerp(from, mid, e), Vector3.Lerp(mid, target, e), e);
                    // Down to the badge icon's size as it lands (the badge itself is at scale 0 until it pops, so its row's scale).
                    float rowScale = badge.parent != null ? badge.parent.lossyScale.y : 1f;
                    float landSize = Mathf.Max(1f, (badge.rect.height - 6f) * rowScale);
                    icon.localScale = Vector3.one * Mathf.Lerp(1f, landSize / Mathf.Max(1f, startSize), e);
                    m_Group.alpha = 1f - Mathf.Clamp01((t - 0.85f) / 0.15f);
                });
                alert.Row.PopOutcomeBadge();
            }
            else
            {
                if (alert.Row != null) alert.Row.PopOutcomeBadge();
                yield return UITween.Run(0.25f, t => m_Group.alpha = 1f - t);
            }
            m_Root.gameObject.SetActive(false);
        }

        static void Place(RectTransform rect, float left, float y, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 0.5f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.anchoredPosition = new Vector2(left, y * 0.5f);
            rect.sizeDelta = new Vector2(width, height);
        }

        void Build()
        {
            if (m_Root != null) return;
            m_Root = UiFactory.Rect("StreamAlert", transform);
            m_Root.anchorMin = m_Root.anchorMax = new Vector2(0.5f, 1f);
            m_Root.pivot = new Vector2(0.5f, 1f);
            m_Root.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            m_Group = m_Root.gameObject.AddComponent<CanvasGroup>();
            m_Group.blocksRaycasts = false;
            m_Group.interactable = false;

            // Everything but the icon sits in Body, so the words can fade where they are while the icon flies on its own.
            var body = UiFactory.Rect("Body", m_Root);
            UiFactory.Stretch(body);
            m_BodyGroup = body.gameObject.AddComponent<CanvasGroup>();
            m_BodyGroup.blocksRaycasts = false;
            m_BodyGroup.interactable = false;

            m_Fill = UiFactory.Image("Fill", body, Color.red, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(m_Fill.rectTransform);
            m_Fill.pixelsPerUnitMultiplier = 1.4f;
            m_Fill.raycastTarget = false;
            var shine = UiFactory.Image("Shine", body, new Color(1f, 1f, 1f, 0.16f), RuntimeSprites.Rounded, true);
            shine.rectTransform.anchorMin = new Vector2(0f, 0.5f);
            shine.rectTransform.anchorMax = new Vector2(1f, 1f);
            shine.rectTransform.offsetMin = new Vector2(4f, 0f);
            shine.rectTransform.offsetMax = new Vector2(-4f, -4f);
            shine.pixelsPerUnitMultiplier = 2f;
            shine.raycastTarget = false;

            m_Rays = UiFactory.Image("Rays", body, Color.white, RuntimeSprites.Rays);
            m_Rays.raycastTarget = false;
            Left(m_Rays.rectTransform);

            m_Name = UiFactory.Text("Name", body, 18f, Color.white, TextAlignmentOptions.MidlineLeft);
            m_Name.fontStyle = FontStyles.Bold;
            m_Name.textWrappingMode = TextWrappingModes.NoWrap;
            m_Name.overflowMode = TextOverflowModes.Ellipsis;
            m_Name.raycastTarget = false;
            m_Title = UiFactory.Text("Title", body, 28f, Color.white, TextAlignmentOptions.MidlineLeft, true);
            m_Title.textWrappingMode = TextWrappingModes.NoWrap;
            m_Title.enableAutoSizing = true;
            m_Title.fontSizeMin = 12f;
            m_Title.fontSizeMax = 40f;
            m_Title.raycastTarget = false;

            // Last, so it flies over the fading words.
            m_Icon = UiFactory.Image("Icon", m_Root, Color.white);
            m_Icon.preserveAspect = true;
            m_Icon.raycastTarget = false;
            Left(m_Icon.rectTransform);
            m_Root.gameObject.SetActive(false);
        }

        static void Left(RectTransform rect)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
        }
    }
}
