using System;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>A player entry for the lobby, the in-game opponents panel and the results table.</summary>
    public sealed class PlayerRowView : MonoBehaviour
    {
        [SerializeField] internal Image background;
        [SerializeField] internal Image colorSwatch;
        [SerializeField] internal TMP_Text nameLabel;
        [SerializeField] internal TMP_Text statusLabel;
        [SerializeField] internal TMP_Text rankLabel;
        [SerializeField] internal GameObject readyIcon;
        [SerializeField] internal GameObject hostIcon;
        [Tooltip("Optional: the player's streamer portrait.")]
        [SerializeField] internal Image streamerPortrait;
        [SerializeField] internal Image streamerPlaceholder;
        [SerializeField] internal TMP_Text streamerInitials;
        [Tooltip("Optional (in-game Players panel): mutes this player's emotes on your screen. Hidden on your own row.")]
        [SerializeField] internal Button muteButton;
        [Tooltip("The mute button's white fill; it turns red while the player is muted.")]
        [SerializeField] internal Image muteFill;
        [SerializeField] internal TooltipTrigger muteTooltip;
        [Tooltip("Optional (lobby, online platforms): the player's Steam avatar, where the rank sits in the results.")]
        [SerializeField] internal RawImage platformAvatar;

        public event Action Clicked;
        /// <summary>The mute button was pressed (the Players panel toggles that player's emotes).</summary>
        public event Action MuteClicked;

        /// <summary>The player's avatar: their streamer portrait, or the colour swatch for players without a streamer (emotes pop up from here).</summary>
        public RectTransform AvatarRect
        {
            get
            {
                if (streamerPortrait != null && streamerPortrait.transform.parent.gameObject.activeInHierarchy)
                    return (RectTransform)streamerPortrait.transform.parent;
                return colorSwatch != null ? colorSwatch.rectTransform : (RectTransform)transform;
            }
        }

        Button m_Button;
        Outline m_Outline;
        string m_Name;
        string m_Status;
        bool m_IsLocal;
        StreamerType m_Streamer;
        string m_Presence;

        /// <summary>
        /// The in-game Players panel (2026-11-18): the row takes its colours from UI Skin > Players and emotes (row, your row,
        /// the stream on screen, hover). The lobby and results rows keep the built-in dark look.
        /// </summary>
        public bool UseSkinColours { get; set; }

        public void Set(string playerName, string status, Color color, bool ready, bool host, int rank = 0, bool isLocal = false)
        {
            m_Name = playerName;
            m_Status = status;
            m_IsLocal = isLocal;
            RefreshName();
            RefreshStatus();
            colorSwatch.color = color;
            readyIcon.SetActive(ready);
            hostIcon.SetActive(host);
            rankLabel.gameObject.SetActive(rank > 0);
            rankLabel.text = rank > 0 ? "#" + rank : string.Empty;
            if (background != null)
                background.color = UseSkinColours ? SidePanelLook.OrDefault.RowColour(color, isLocal, false)
                    : isLocal ? Color.Lerp(UIPalette.PanelAlt, color, 0.15f) : UIPalette.PanelAlt;
            ApplyButtonTints();
        }

        /// <summary>Shows the player's streamer (portrait if the row has one, otherwise after the name).</summary>
        public void SetStreamer(StreamerType streamer)
        {
            m_Streamer = streamer;
            bool show = streamer != StreamerType.None;
            if (streamerPortrait != null)
            {
                var sprite = show ? StreamerVisuals.Portrait(streamer) : null;
                streamerPortrait.transform.parent.gameObject.SetActive(show);
                streamerPortrait.enabled = sprite != null;
                streamerPortrait.sprite = sprite;
                if (streamerPlaceholder != null)
                {
                    streamerPlaceholder.gameObject.SetActive(sprite == null);
                    streamerPlaceholder.color = StreamerVisuals.Color(streamer);
                }
                if (streamerInitials != null) streamerInitials.text = show ? StreamerVisuals.Initials(streamer) : string.Empty;
            }
            RefreshName();
        }

        /// <summary>The player's platform avatar (Steam) in the lobby; null hides it (no platform, or still downloading).</summary>
        public void SetPlatformAvatar(Texture texture)
        {
            if (platformAvatar == null) return;
            platformAvatar.texture = texture;
            platformAvatar.gameObject.SetActive(texture != null);
        }

        /// <summary>Multiplayer presence: what the player is doing right now, shown under their status. Null clears it.</summary>
        public void SetPresence(string line)
        {
            if (line == m_Presence) return;
            m_Presence = line;
            RefreshStatus();
        }

        void RefreshName()
        {
            if (nameLabel == null || m_Name == null) return;
            string text = m_Name;
            if (m_Streamer != StreamerType.None) text += $"  <size=75%>{StreamerVisuals.NameTag(m_Streamer)}</size>";
            if (m_IsLocal) text += $"  <size=70%><color=#B9AED6>{Loc.Get("players.you")}</color></size>";
            nameLabel.text = text;
        }

        void RefreshStatus()
        {
            if (statusLabel == null) return;
            statusLabel.text = string.IsNullOrEmpty(m_Presence) ? m_Status : m_Status + $"\n<i><color=#FF9AD5>{m_Presence}</color></i>";
        }

        /// <summary>Turns the row into a button (the in-game Players panel uses it to watch someone's stream).</summary>
        public void MakeClickable()
        {
            if (m_Button != null || background == null) return;
            if (!TryGetComponent(out m_Button)) m_Button = gameObject.AddComponent<Button>();
            background.raycastTarget = true;
            m_Button.targetGraphic = background;
            var colors = m_Button.colors;
            var look = UseSkinColours ? SidePanelLook.OrDefault : null;
            colors.highlightedColor = look != null ? look.rowHoverTint : Color.Lerp(Color.white, UIPalette.Teal, 0.35f);
            colors.pressedColor = look != null ? look.rowPressedTint : Color.Lerp(Color.white, UIPalette.Teal, 0.6f);
            colors.selectedColor = Color.white;
            m_Button.colors = colors;
            var navigation = m_Button.navigation;
            navigation.mode = Navigation.Mode.None;
            m_Button.navigation = navigation;
            m_Button.onClick.AddListener(() => Clicked?.Invoke());
        }

        /// <summary>The in-game rows follow UI Skin > Players and emotes for their hover and press tints (live while playing).</summary>
        void ApplyButtonTints()
        {
            if (m_Button == null || !UseSkinColours) return;
            var look = SidePanelLook.OrDefault;
            var colors = m_Button.colors;
            if (colors.highlightedColor == look.rowHoverTint && colors.pressedColor == look.rowPressedTint) return;
            colors.highlightedColor = look.rowHoverTint;
            colors.pressedColor = look.rowPressedTint;
            m_Button.colors = colors;
        }

        bool m_MuteHooked;

        /// <summary>
        /// Shows the mute button (other players' rows in the in-game Players panel) and whether that player is muted: a red
        /// fill while their emotes are hidden. <paramref name="available"/> false hides it (your own row, the lobby, results).
        /// </summary>
        public void SetMute(bool available, bool muted)
        {
            if (muteButton == null) return;
            if (!m_MuteHooked)
            {
                m_MuteHooked = true;
                muteButton.onClick.AddListener(() => MuteClicked?.Invoke());
            }
            muteButton.gameObject.SetActive(available);
            if (!available) return;
            if (muteFill != null) muteFill.color = muted ? SitePalette.Danger : SitePalette.Surface;
            if (muteTooltip != null) muteTooltip.Text = Loc.Get(muted ? "players.unmute" : "players.mute", "player", m_Name ?? string.Empty);
        }

        /// <summary>
        /// The in-game Players panel (narrower since 2026-11-18, three quarters of its old width): packs the row from both
        /// ends so the name and status get every pixel the visible pieces leave. Left: the rank (only when shown), a smaller
        /// colour dot and the streamer; right: the mute button, the ready tick and the host crown, only those showing.
        /// Call after <see cref="Set"/>, <see cref="SetStreamer"/> and <see cref="SetMute"/>.
        /// </summary>
        public void FitCompact()
        {
            const float edge = 8f;
            const float gap = 6f;
            float left = edge;
            if (rankLabel != null && rankLabel.gameObject.activeSelf)
            {
                PlaceLeft(rankLabel.rectTransform, left, 40f, 40f);
                left += 40f + gap;
            }
            if (colorSwatch != null)
            {
                PlaceLeft(colorSwatch.rectTransform, left, 18f, 18f);
                left += 18f + gap;
            }
            var streamerFrame = streamerPortrait != null ? streamerPortrait.transform.parent as RectTransform : null;
            if (streamerFrame != null && streamerFrame.gameObject.activeSelf)
            {
                PlaceLeft(streamerFrame, left, 46f, 46f);
                left += 46f + gap + 2f;
            }

            float right = edge;
            if (muteButton != null && muteButton.gameObject.activeSelf)
            {
                PlaceRight((RectTransform)muteButton.transform, right, 38f);
                right += 38f + gap;
            }
            // Deplatformed / Server Down this stream (2026-12-05): the badge sits right of the name, before the ticks.
            if (m_Badge != null && m_Badge.gameObject.activeSelf)
            {
                m_Badge.anchorMin = m_Badge.anchorMax = new Vector2(1f, 0.5f);
                m_Badge.pivot = new Vector2(1f, 0.5f);
                m_Badge.anchoredPosition = new Vector2(-right, 0f);
                right += m_Badge.sizeDelta.x + gap;
            }
            if (readyIcon != null && readyIcon.activeSelf)
            {
                PlaceRight((RectTransform)readyIcon.transform, right, 30f);
                right += 30f + gap;
            }
            if (hostIcon != null && hostIcon.activeSelf)
            {
                PlaceRight((RectTransform)hostIcon.transform, right, 28f);
                right += 28f + gap;
            }

            if (nameLabel != null)
            {
                nameLabel.rectTransform.offsetMin = new Vector2(left, nameLabel.rectTransform.offsetMin.y);
                nameLabel.rectTransform.offsetMax = new Vector2(-right, nameLabel.rectTransform.offsetMax.y);
                nameLabel.enableAutoSizing = true;
                nameLabel.fontSizeMin = 16f;
                nameLabel.fontSizeMax = 24f;
            }
            if (statusLabel != null)
            {
                statusLabel.rectTransform.offsetMin = new Vector2(left, statusLabel.rectTransform.offsetMin.y);
                statusLabel.rectTransform.offsetMax = new Vector2(-right, statusLabel.rectTransform.offsetMax.y);
            }
        }

        static void PlaceLeft(RectTransform rect, float x, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 0.5f);
            rect.pivot = new Vector2(0f, 0.5f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, 0f);
        }

        static void PlaceRight(RectTransform rect, float inset, float size)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 0.5f);
            rect.pivot = new Vector2(1f, 0.5f);
            rect.sizeDelta = new Vector2(size, size);
            rect.anchoredPosition = new Vector2(-inset, 0f);
        }

        // ================================================================== Deplatformed / Server Down badge (2026-12-05)

        RectTransform m_Badge;
        Image m_BadgeFill;
        Image m_BadgeIcon;
        TMP_Text m_BadgeLabel;
        TooltipTrigger m_BadgeTip;
        Image m_Flash;
        Core.PartyOutcome m_Outcome;
        int m_OutcomeNight;
        Coroutine m_BadgeRoutine;

        /// <summary>The badge's place on screen (the alert flies into it), or null when no badge shows.</summary>
        public RectTransform OutcomeBadge => m_Badge != null && m_Badge.gameObject.activeSelf ? m_Badge : null;

        /// <summary>
        /// The player's stream <paramref name="night"/> ended Deplatformed or Server Down (<paramref name="outcome"/>; anything
        /// else hides the badge). The badge stays until their next stream starts. <paramref name="burst"/> plays the row's flash
        /// and shake and pops the badge in (it just happened); <paramref name="popLater"/> keeps the badge hidden until
        /// <see cref="PopOutcomeBadge"/> (the panel's alert flies into it first). Call before <see cref="FitCompact"/>.
        /// </summary>
        public void SetOutcome(Core.PartyOutcome outcome, int night, bool burst, bool popLater = false)
        {
            bool show = outcome == Core.PartyOutcome.Raid || outcome == Core.PartyOutcome.FireMarshal;
            if (!show)
            {
                m_Outcome = Core.PartyOutcome.None;
                if (m_Badge != null) m_Badge.gameObject.SetActive(false);
                return;
            }
            EnsureBadge();
            var look = StreamAlertLook.OrDefault;
            bool changed = outcome != m_Outcome || night != m_OutcomeNight;
            m_Outcome = outcome;
            m_OutcomeNight = night;
            bool raid = outcome == Core.PartyOutcome.Raid;
            var colour = raid ? look.deplatformColour : look.serverDownColour;
            m_BadgeFill.color = colour;
            m_BadgeIcon.sprite = OutcomeIcon(raid);
            m_BadgeIcon.color = OutcomeIconTint(raid, look.textColour);
            m_BadgeLabel.color = look.textColour;
            m_BadgeLabel.text = Loc.Get(raid ? "players.badge_deplatformed" : "players.badge_server_down");
            m_BadgeLabel.gameObject.SetActive(look.badgeWords);
            if (m_BadgeTip != null)
                m_BadgeTip.Text = Loc.Get(raid ? "players.badge_deplatformed_tip" : "players.badge_server_down_tip", "player", m_Name ?? string.Empty, "night", night);

            float height = look.badgeHeight;
            float icon = height - 6f;
            m_BadgeIcon.rectTransform.sizeDelta = new Vector2(icon, icon);
            m_BadgeIcon.rectTransform.anchoredPosition = new Vector2(height * 0.5f, 0f);
            float width = height;
            if (look.badgeWords)
            {
                m_BadgeLabel.fontSize = Mathf.Max(11f, height * 0.5f);
                float words = Mathf.Min(150f, m_BadgeLabel.GetPreferredValues(m_BadgeLabel.text).x);
                m_BadgeLabel.rectTransform.sizeDelta = new Vector2(words, height);
                m_BadgeLabel.rectTransform.anchoredPosition = new Vector2(height - 2f + words * 0.5f, 0f);
                width = height + words + 6f;
            }
            m_Badge.sizeDelta = new Vector2(width, height);
            m_Badge.gameObject.SetActive(true);

            if (!changed && !burst) return;
            if (popLater)
            {
                m_Badge.localScale = Vector3.zero;
                if (burst) PlayRowBurst(colour, look);
                return;
            }
            if (burst)
            {
                PlayRowBurst(colour, look);
                PopOutcomeBadge();
            }
            else m_Badge.localScale = Vector3.one;
        }

        /// <summary>The badge pops in (the alert has just landed on it), then pulses for a few seconds.</summary>
        public void PopOutcomeBadge()
        {
            if (m_Badge == null || !isActiveAndEnabled) return;
            if (m_BadgeRoutine != null) StopCoroutine(m_BadgeRoutine);
            m_BadgeRoutine = StartCoroutine(BadgePop());
        }

        System.Collections.IEnumerator BadgePop()
        {
            yield return UITween.Run(0.32f, t => m_Badge.localScale = Vector3.one * Mathf.LerpUnclamped(0f, 1f, UITween.EaseOutBack(t)));
            float until = Time.unscaledTime + 3f;
            while (Time.unscaledTime < until && m_Badge != null)
            {
                float pulse = 1f + Mathf.Sin((Time.unscaledTime - until) * 9f) * 0.07f * Mathf.Clamp01((until - Time.unscaledTime) / 3f);
                m_Badge.localScale = Vector3.one * pulse;
                yield return null;
            }
            if (m_Badge != null) m_Badge.localScale = Vector3.one;
            m_BadgeRoutine = null;
        }

        /// <summary>The row flashes the alert's colour, punches and wobbles (layout groups own the position, not scale or tilt).</summary>
        void PlayRowBurst(Color colour, StreamAlertLook look)
        {
            if (!isActiveAndEnabled || !look.rowFlash) return;
            if (m_Flash == null)
            {
                m_Flash = UiFactory.Image("OutcomeFlash", transform, Color.clear, background != null ? background.sprite : null, background != null && background.type == Image.Type.Sliced);
                UiFactory.Stretch(m_Flash.rectTransform);
                m_Flash.raycastTarget = false;
                var element = m_Flash.gameObject.AddComponent<LayoutElement>();
                element.ignoreLayout = true;
            }
            m_Flash.transform.SetAsLastSibling();
            if (m_Badge != null) m_Badge.SetAsLastSibling();
            float shake = look.shake;
            StartCoroutine(UITween.Run(0.7f, t =>
            {
                if (m_Flash != null) m_Flash.color = new Color(colour.r, colour.g, colour.b, 0.65f * (1f - t));
                float wobble = Mathf.Sin(t * Mathf.PI * 7f) * (1f - t) * shake * 0.35f;
                transform.localRotation = Quaternion.Euler(0f, 0f, wobble);
                transform.localScale = Vector3.one * (1f + Mathf.Sin(t * Mathf.PI) * 0.05f);
            }));
        }

        void OnDisable()
        {
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
            if (m_Flash != null) m_Flash.color = Color.clear;
            if (m_Badge != null) m_Badge.localScale = Vector3.one;
            m_BadgeRoutine = null;
        }

        void EnsureBadge()
        {
            if (m_Badge != null) return;
            m_Badge = UiFactory.Rect("OutcomeBadge", transform);
            var element = m_Badge.gameObject.AddComponent<LayoutElement>();
            element.ignoreLayout = true;
            m_BadgeFill = UiFactory.Image("Fill", m_Badge, Color.red, RuntimeSprites.Rounded, true);
            UiFactory.Stretch(m_BadgeFill.rectTransform);
            m_BadgeFill.pixelsPerUnitMultiplier = 2.2f;
            m_BadgeFill.raycastTarget = true;
            m_BadgeIcon = UiFactory.Image("Icon", m_Badge, Color.white);
            m_BadgeIcon.preserveAspect = true;
            m_BadgeIcon.raycastTarget = false;
            var icon = m_BadgeIcon.rectTransform;
            icon.anchorMin = icon.anchorMax = new Vector2(0f, 0.5f);
            icon.pivot = new Vector2(0.5f, 0.5f);
            m_BadgeLabel = UiFactory.Text("Label", m_Badge, 14f, Color.white, TextAlignmentOptions.Center);
            m_BadgeLabel.fontStyle = FontStyles.Bold;
            m_BadgeLabel.textWrappingMode = TextWrappingModes.NoWrap;
            m_BadgeLabel.raycastTarget = false;
            var label = m_BadgeLabel.rectTransform;
            label.anchorMin = label.anchorMax = new Vector2(0f, 0.5f);
            label.pivot = new Vector2(0.5f, 0.5f);
            m_BadgeTip = m_Badge.gameObject.AddComponent<TooltipTrigger>();
        }

        /// <summary>The badge's icon: UI Skin > Deplatformed / Server Down badge icon, else the Risk icon / a built-in plug.</summary>
        public static Sprite OutcomeIcon(bool deplatformed)
        {
            var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
            var art = skin != null ? skin.GetSprite(deplatformed ? SkinSlot.IconDeplatformed : SkinSlot.IconServerDown) : null;
            if (art != null) return art;
            if (deplatformed)
            {
                var risk = GameIcons.Sprite(ResourceIcon.Risk);
                if (risk != null) return risk;
            }
            return RuntimeSprites.Plug;
        }

        /// <summary>Your own art keeps its colours (unless the entry overrides them); the built-in shapes take <paramref name="placeholder"/>.</summary>
        public static Color OutcomeIconTint(bool deplatformed, Color placeholder)
        {
            var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
            var slot = deplatformed ? SkinSlot.IconDeplatformed : SkinSlot.IconServerDown;
            if (skin != null && skin.GetSprite(slot) != null) return GameIcons.SlotTint(slot, placeholder);
            return deplatformed ? Color.white : placeholder;
        }

        /// <summary>Outlines the row whose stream is on screen. Call after <see cref="Set"/>.</summary>
        public void SetViewed(bool viewed, Color color)
        {
            if (background == null) return;
            if (m_Outline == null)
            {
                if (!viewed) return;
                if (!TryGetComponent(out m_Outline)) m_Outline = gameObject.AddComponent<Outline>();
                m_Outline.effectDistance = new Vector2(3f, -3f);
            }
            var skin = UseSkinColours ? SidePanelLook.OrDefault : null;
            m_Outline.enabled = viewed && (skin == null || skin.watchedOutline);
            m_Outline.effectColor = skin != null && skin.watchedOutlineColour.use ? skin.watchedOutlineColour.colour : color;
            if (viewed) background.color = skin != null ? skin.RowColour(color, m_IsLocal, true) : Color.Lerp(UIPalette.PanelAlt, color, 0.3f);
        }
    }
}
