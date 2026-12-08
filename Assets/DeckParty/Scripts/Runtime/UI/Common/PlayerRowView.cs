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
            // The in-game cards have no host crown (2026-12-07); the lobby keeps it.
            hostIcon.SetActive(host && !CardLayout);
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
            // The card shows the streamer's portrait only, not their name (2026-12-07).
            if (m_Streamer != StreamerType.None && !CardLayout) text += $"  <size=75%>{StreamerVisuals.NameTag(m_Streamer)}</size>";
            // The in-game card shows the name alone (2026-12-07, user request): no "(you)" (the lobby keeps it).
            if (m_IsLocal && !CardLayout) text += $"  <size=70%><color=#B9AED6>{Loc.Get("players.you")}</color></size>";
            nameLabel.text = text;
        }

        void RefreshStatus()
        {
            if (statusLabel == null) return;
            string presence = string.IsNullOrEmpty(m_Presence) ? null : $"<i><color=#FF9AD5>{m_Presence}</color></i>";
            if (!CardLayout)
            {
                statusLabel.text = presence == null ? m_Status : m_Status + "\n" + presence;
                return;
            }
            // The card: the first line is the row of icons; anything after it (a turn note, the AI's last stream) and the
            // presence line go on the small line under it.
            string status = m_Status ?? string.Empty;
            int cut = status.IndexOf('\n');
            statusLabel.text = cut < 0 ? status : status.Substring(0, cut);
            string rest = cut < 0 ? null : status.Substring(cut + 1).Replace('\n', ' ');
            m_ExtraLine = string.IsNullOrEmpty(rest) ? presence : presence == null ? rest : rest + "  " + presence;
            if (m_Extra != null) m_Extra.text = m_ExtraLine ?? string.Empty;
            m_CardDirty = true;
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

        // ================================================================== the in-game card (2026-12-07)

        /// <summary>
        /// The in-game Players panel shows each player as a short card (2026-12-07, user request; reworked the same day to
        /// half the height): on the left, the streamer's portrait with the player's name under it (their colour dot beside
        /// it, no streamer name); on the right, one row of icons: Cash, Influence and Trophy viewers owned, and a 4th, the
        /// Deplatformed / Server Down icon, after a stream that ended so. The card is just taller than the portrait and name,
        /// for a little padding above and below. No host crown. The ready tick sits on the portrait's top-right corner, the
        /// mute button at the card's right end. Lobby and results rows keep the line layout. Built from the row's own pieces
        /// at runtime (no Rebuild). Set before <see cref="Set"/>.
        /// </summary>
        public bool CardLayout { get; set; }

        /// <summary>More players than this make the cards shorter (a smaller portrait), so six still fit the left column.</summary>
        const int CompactAbove = 4;

        TMP_Text m_Extra;
        LayoutElement m_Element;
        string m_ExtraLine;
        int m_CardPlayers;
        bool m_CardReserve;
        bool m_CardDirty;
        float m_LaidWidth = -1f;
        float m_BadgeSize = 26f;

        /// <summary>Where a sent emote first appears (2026-12-07): the middle of the player's row.</summary>
        public RectTransform EmoteOrigin => (RectTransform)transform;

        /// <summary>
        /// Lays the row out as a card. <paramref name="players"/> = rows in the panel (more than <see cref="CompactAbove"/>
        /// makes it shorter); <paramref name="reserveExtraLine"/> keeps room for the small line under the icons (Take Turns'
        /// presence, a couch turn note, the AI's last stream) so the cards don't jump as it comes and goes. Call after
        /// <see cref="Set"/>, <see cref="SetStreamer"/>, <see cref="SetMute"/> and <see cref="SetOutcome"/>.
        /// </summary>
        public void FitCard(int players, bool reserveExtraLine)
        {
            CardLayout = true;
            m_CardPlayers = players;
            m_CardReserve = reserveExtraLine;
            RefreshName();
            RefreshStatus();
            LayoutCard();
        }

        // A width change (the left column resized, the first layout pass) lays the card out again, after the layout pass.
        void OnRectTransformDimensionsChange()
        {
            if (CardLayout && Mathf.Abs(((RectTransform)transform).rect.width - m_LaidWidth) > 0.5f) m_CardDirty = true;
        }

        void LateUpdate()
        {
            if (m_CardDirty && CardLayout) LayoutCard();
        }

        void LayoutCard()
        {
            m_CardDirty = false;
            var self = (RectTransform)transform;
            float width = self.rect.width;
            if (width < 60f && self.parent is RectTransform parent) width = parent.rect.width;
            if (width < 60f) width = 300f;
            m_LaidWidth = self.rect.width;

            bool compact = m_CardPlayers > CompactAbove;
            // Left: the portrait with the name under it. The card is that tall plus a little padding above and below.
            const float padY = 6f, padX = 6f, nameGap = 2f;
            float portrait = compact ? 38f : 46f;
            float nameBand = compact ? 20f : 22f;
            float height = padY + portrait + nameGap + nameBand + padY;
            float column = Mathf.Clamp(width * 0.34f, portrait + 16f, 124f);
            float columnX = padX + column * 0.5f;

            if (m_Element == null && !TryGetComponent(out m_Element)) m_Element = gameObject.AddComponent<LayoutElement>();
            m_Element.minHeight = height;
            m_Element.preferredHeight = height;

            // The portrait (or, with no streamer, the colour swatch as the avatar).
            var frame = streamerPortrait != null ? streamerPortrait.transform.parent as RectTransform : null;
            bool hasPortrait = frame != null && frame.gameObject.activeSelf;
            if (hasPortrait) PlaceAt(frame, columnX, padY + portrait * 0.5f, portrait, portrait);
            if (platformAvatar != null) platformAvatar.gameObject.SetActive(false);
            if (hostIcon != null) hostIcon.SetActive(false);

            // The name under it, the colour dot just left of the text. The text box is taller than the band: TextMesh Pro's
            // "…" truncation hides a whole line that is taller than its box (why the name vanished in the first version).
            const float dotSize = 10f, dotGap = 4f;
            float nameY = padY + portrait + nameGap + nameBand * 0.5f;
            float nameWidth = Mathf.Max(30f, column - (hasPortrait ? dotSize + dotGap : 0f));
            float nameUsed = nameWidth;
            if (nameLabel != null)
            {
                nameLabel.alignment = TextAlignmentOptions.Center;
                nameLabel.textWrappingMode = TextWrappingModes.NoWrap;
                nameLabel.overflowMode = TextOverflowModes.Ellipsis;
                nameLabel.enableAutoSizing = false;
                float size = compact ? 14f : 16f;
                nameLabel.fontSize = size;
                float preferred = nameLabel.GetPreferredValues(nameLabel.text, 9999f, 100f).x;
                if (preferred > nameWidth && preferred > 0f)
                {
                    nameLabel.fontSize = Mathf.Max(10f, size * nameWidth / preferred);
                    preferred = nameLabel.GetPreferredValues(nameLabel.text, 9999f, 100f).x;
                }
                nameUsed = Mathf.Min(nameWidth, preferred);
                float shift = hasPortrait ? (dotSize + dotGap) * 0.5f : 0f;
                PlaceAt(nameLabel.rectTransform, columnX + shift, nameY, nameWidth, Mathf.Max(nameBand, nameLabel.fontSize * 1.7f));
            }
            if (colorSwatch != null)
            {
                var dot = colorSwatch.rectTransform;
                if (hasPortrait)
                {
                    float shift = (dotSize + dotGap) * 0.5f;
                    PlaceAt(dot, columnX + shift - nameUsed * 0.5f - dotGap - dotSize * 0.5f, nameY, dotSize, dotSize);
                }
                else PlaceAt(dot, columnX, padY + portrait * 0.5f, portrait * 0.8f, portrait * 0.8f);
            }

            // The ready tick on the portrait's top-right corner; the rank (results) in the card's top-left corner.
            if (readyIcon != null && readyIcon.activeSelf)
            {
                const float tick = 22f;
                PlaceAt((RectTransform)readyIcon.transform, columnX + portrait * 0.5f, padY + tick * 0.3f, tick, tick);
            }
            if (rankLabel != null && rankLabel.gameObject.activeSelf) PlaceAt(rankLabel.rectTransform, 4f + 16f, 3f + 10f, 32f, 20f);

            // Right: the mute button at the card's end (other players' rows), the row of icons centred in what's left.
            bool mute = muteButton != null && muteButton.gameObject.activeSelf;
            float muteSize = compact ? 26f : 30f;
            if (mute) PlaceAt((RectTransform)muteButton.transform, width - padX - muteSize * 0.5f, height * 0.5f, muteSize, muteSize);
            float left = padX + column + 8f;
            float right = width - padX - (mute ? muteSize + 6f : 0f);
            float area = Mathf.Max(40f, right - left);
            float centreX = left + area * 0.5f;

            bool extra = m_CardReserve || !string.IsNullOrEmpty(m_ExtraLine);
            float iconsHeight = compact ? 24f : 28f;
            const float extraHeight = 18f;
            // With the small line under the icons, the two share the card's height; alone, the icons sit in the middle.
            float iconsY = extra ? height * 0.38f : height * 0.5f;
            float extraY = height * 0.76f;

            // The row of icons: Cash, Influence, Trophy viewers (the status's first line), then the outcome icon.
            bool badge = m_Badge != null && m_Badge.gameObject.activeSelf;
            // 2026-12-08: the streamer active's icon comes after the outcome's.
            bool active = m_ActiveBadge != null && m_ActiveBadge.gameObject.activeSelf;
            m_BadgeSize = iconsHeight;
            const float badgeGap = 6f;
            float badgeSpace = (badge ? badgeGap + m_BadgeSize : 0f) + (active ? badgeGap + m_BadgeSize : 0f);
            float available = Mathf.Max(30f, area - badgeSpace);
            float textWidth = 0f;
            if (statusLabel != null)
            {
                statusLabel.enableAutoSizing = false;
                statusLabel.textWrappingMode = TextWrappingModes.NoWrap;
                statusLabel.overflowMode = TextOverflowModes.Overflow;
                statusLabel.alignment = TextAlignmentOptions.Center;
                float size = compact ? 16f : 18f;
                statusLabel.fontSize = size;
                float preferred = statusLabel.GetPreferredValues(statusLabel.text, 9999f, 100f).x;
                if (preferred > available && preferred > 0f)
                {
                    statusLabel.fontSize = Mathf.Max(10f, size * available / preferred);
                    preferred = statusLabel.GetPreferredValues(statusLabel.text, 9999f, 100f).x;
                }
                textWidth = Mathf.Min(available, preferred);
            }
            float groupLeft = centreX - (textWidth + badgeSpace) * 0.5f;
            if (statusLabel != null)
                PlaceAt(statusLabel.rectTransform, groupLeft + textWidth * 0.5f, iconsY, Mathf.Max(textWidth, 1f) + 2f, iconsHeight);
            if (badge)
            {
                SizeBadge(m_BadgeSize, false);
                m_Badge.anchorMin = m_Badge.anchorMax = new Vector2(0f, 1f);
                m_Badge.pivot = new Vector2(0.5f, 0.5f);
                m_Badge.anchoredPosition = new Vector2(groupLeft + textWidth + badgeGap + m_BadgeSize * 0.5f, -iconsY);
            }
            if (active)
            {
                SizeActiveBadge(m_BadgeSize);
                m_ActiveBadge.anchorMin = m_ActiveBadge.anchorMax = new Vector2(0f, 1f);
                m_ActiveBadge.pivot = new Vector2(0.5f, 0.5f);
                float after = groupLeft + textWidth + (badge ? badgeGap + m_BadgeSize : 0f);
                m_ActiveBadge.anchoredPosition = new Vector2(after + badgeGap + m_BadgeSize * 0.5f, -iconsY);
            }

            // The reason ("DEPLATFORMED" / "SERVER DOWN") while it shows: from the start of the right side up to just left of
            // the icon, over the three icons (hidden meanwhile), the words pushed against the icon.
            if (m_Reason != null)
            {
                float reasonRight = groupLeft + textWidth;
                float reasonLeft = Mathf.Min(left, reasonRight - 30f);
                m_Reason.fontSizeMax = compact ? 16f : 18f;
                PlaceAt(m_Reason.rectTransform, (reasonLeft + reasonRight) * 0.5f, iconsY, reasonRight - reasonLeft, iconsHeight + 6f);
            }

            // The small line under the icons (turn notes, what the player is looking at, the AI's last stream).
            if (extra) EnsureExtra();
            if (m_Extra != null)
            {
                m_Extra.gameObject.SetActive(extra);
                PlaceAt(m_Extra.rectTransform, centreX, extraY, area, extraHeight);
                m_Extra.text = m_ExtraLine ?? string.Empty;
            }
        }

        void EnsureExtra()
        {
            if (m_Extra != null) return;
            var colour = statusLabel != null ? statusLabel.color : Color.white;
            m_Extra = UiFactory.Text("Extra", transform, 14f, colour, TextAlignmentOptions.Center);
            m_Extra.textWrappingMode = TextWrappingModes.NoWrap;
            m_Extra.overflowMode = TextOverflowModes.Ellipsis;
            m_Extra.enableAutoSizing = true;
            m_Extra.fontSizeMin = 10f;
            m_Extra.fontSizeMax = 13f;
            m_Extra.raycastTarget = false;
            m_Extra.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            if (statusLabel != null) m_Extra.font = statusLabel.font;
        }

        /// <summary>Centred on (<paramref name="x"/>, <paramref name="y"/>), measured from the card's top-left corner (y down).</summary>
        static void PlaceAt(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, -y);
        }

        // ================================================================== Deplatformed / Server Down badge (2026-12-05)

        RectTransform m_Badge;
        Image m_BadgeFill;
        Image m_BadgeIcon;
        TMP_Text m_BadgeLabel;
        TooltipTrigger m_BadgeTip;
        Core.PartyOutcome m_Outcome;
        int m_OutcomeNight;
        Coroutine m_BadgeRoutine;

        /// <summary>The badge's place on screen (the alert flies into it), or null when no badge shows.</summary>
        public RectTransform OutcomeBadge => m_Badge != null && m_Badge.gameObject.activeSelf ? m_Badge : null;

        /// <summary>
        /// The player's stream <paramref name="night"/> ended Deplatformed or Server Down (<paramref name="outcome"/>; anything
        /// else hides the badge). The badge stays until their next stream starts. <paramref name="burst"/> plays the row's flash
        /// and shake and pops the badge in (it just happened); <paramref name="popLater"/> keeps the badge hidden until
        /// <see cref="PopOutcomeBadge"/> (the panel's alert icon flies into it first). On a card (<see cref="CardLayout"/>) the
        /// badge is the icon after the Cash / Influence / Trophy icons; the card lays it out on its next frame.
        /// </summary>
        public void SetOutcome(Core.PartyOutcome outcome, int night, bool burst, bool popLater = false)
        {
            bool show = outcome == Core.PartyOutcome.Raid || outcome == Core.PartyOutcome.FireMarshal;
            if (!show)
            {
                m_Outcome = Core.PartyOutcome.None;
                // Their next stream started: stop a reveal still running (the words go, the three icons come back).
                if (m_BadgeRoutine != null)
                {
                    StopCoroutine(m_BadgeRoutine);
                    m_BadgeRoutine = null;
                }
                EndReveal();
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
            if (m_BadgeTip != null)
                m_BadgeTip.Text = Loc.Get(raid ? "players.badge_deplatformed_tip" : "players.badge_server_down_tip", "player", m_Name ?? string.Empty, "night", night);

            // The card (2026-12-07): just the icon, the 4th in the row of icons (the tooltip still names it).
            if (CardLayout) SizeBadge(m_BadgeSize, false);
            else SizeBadge(look.badgeHeight, look.badgeWords);
            m_Badge.gameObject.SetActive(true);
            if (CardLayout) m_CardDirty = true;

            if (!changed && !burst) return;
            // Just happened: the card takes the hit (shake, flash, punch) and only then does the icon pop in (2026-12-07).
            // With the panel's alert, its icon flies here first and calls PopOutcomeBadge when it lands.
            if (popLater || burst) m_Badge.localScale = Vector3.zero;
            if (popLater) return;
            if (burst) PopOutcomeBadge();
            else m_Badge.localScale = Vector3.one;
        }

        /// <summary>The badge's size: an icon <paramref name="height"/> tall, with the words after it when <paramref name="words"/>.</summary>
        void SizeBadge(float height, bool words)
        {
            if (m_Badge == null) return;
            float icon = height - 6f;
            m_BadgeIcon.rectTransform.sizeDelta = new Vector2(icon, icon);
            m_BadgeIcon.rectTransform.anchoredPosition = new Vector2(height * 0.5f, 0f);
            m_BadgeLabel.gameObject.SetActive(words);
            float width = height;
            if (words)
            {
                m_BadgeLabel.fontSize = Mathf.Max(11f, height * 0.5f);
                float wordsWidth = Mathf.Min(150f, m_BadgeLabel.GetPreferredValues(m_BadgeLabel.text).x);
                m_BadgeLabel.rectTransform.sizeDelta = new Vector2(wordsWidth, height);
                m_BadgeLabel.rectTransform.anchoredPosition = new Vector2(height - 2f + wordsWidth * 0.5f, 0f);
                width = height + wordsWidth + 6f;
            }
            m_Badge.sizeDelta = new Vector2(width, height);
        }

        /// <summary>
        /// The Deplatformed / Server Down reveal (2026-12-07, reworked at the user's request): the card shakes slightly and
        /// settles while the 4th icon pops in at the right. The reason ("DEPLATFORMED" / "SERVER DOWN") shows just left of
        /// the icon, over the Cash / Influence / Trophy icons, which are hidden meanwhile. Then the words fade away and the
        /// three icons fade back in, so the card ends as it was with the 4th icon added. No effects behind the icon. Called
        /// when the panel's alert icon lands here, or at once when there is no alert. UI Skin > Players panel alerts: Row
        /// Shake, Shake, Reason Seconds (0 = no words).
        /// </summary>
        public void PopOutcomeBadge()
        {
            if (m_Badge == null) return;
            if (m_BadgeRoutine != null)
            {
                StopCoroutine(m_BadgeRoutine);
                m_BadgeRoutine = null;
            }
            EndReveal();
            if (!isActiveAndEnabled) return;
            m_BadgeRoutine = StartCoroutine(RevealOutcome());
        }

        System.Collections.IEnumerator RevealOutcome()
        {
            var look = StreamAlertLook.OrDefault;
            bool raid = m_Outcome == Core.PartyOutcome.Raid;
            var colour = raid ? look.deplatformColour : look.serverDownColour;
            bool words = CardLayout && look.reasonSeconds > 0f;
            m_Badge.localScale = Vector3.zero;
            if (words)
            {
                EnsureReason();
                m_Reason.text = Loc.Get(raid ? "players.badge_deplatformed" : "players.badge_server_down");
                m_Reason.color = new Color(colour.r, colour.g, colour.b, 0f);
                m_Reason.gameObject.SetActive(true);
                m_Reason.transform.SetAsLastSibling();
                m_Badge.SetAsLastSibling();
                SetStatusAlpha(0f);
                m_CardDirty = true; // places the words left of the icon this frame
            }
            float shake = look.rowShake ? look.shake : 0f;
            if (look.rowShake) AudioService.Play(Sfx.Boot, 0.6f);

            // Together: a slight side-to-side shake that settles, the icon popping in, the words appearing.
            yield return UITween.Run(0.45f, t =>
            {
                SetShake(new Vector2(Mathf.Sin(t * Mathf.PI * 10f) * (1f - t) * shake * 0.45f, 0f));
                m_Badge.localScale = Vector3.one * Mathf.LerpUnclamped(0f, 1f, UITween.EaseOutBack(Mathf.Clamp01(t / 0.7f)));
                if (words) m_Reason.alpha = Mathf.Clamp01(t / 0.35f);
            });
            SetShake(Vector2.zero);
            m_Badge.localScale = Vector3.one;

            if (words)
            {
                float end = Time.unscaledTime + UITween.Scaled(look.reasonSeconds);
                while (Time.unscaledTime < end) yield return null;
                // The words fade away and the three icons come back underneath.
                yield return UITween.Run(0.4f, t =>
                {
                    m_Reason.alpha = 1f - t;
                    SetStatusAlpha(t);
                });
            }
            EndReveal();
            m_BadgeRoutine = null;
        }

        /// <summary>The card as it ends: in place, the icon at full size, the three icons showing, no words.</summary>
        void EndReveal()
        {
            SetShake(Vector2.zero);
            if (m_Badge != null) m_Badge.localScale = Vector3.one;
            if (m_Reason != null) m_Reason.gameObject.SetActive(false);
            SetStatusAlpha(1f);
        }

        TMP_Text m_Reason;
        CanvasGroup m_StatusGroup;

        void EnsureReason()
        {
            if (m_Reason != null) return;
            m_Reason = UiFactory.Text("OutcomeReason", transform, 16f, Color.white, TextAlignmentOptions.MidlineRight, true);
            m_Reason.fontStyle = FontStyles.Bold;
            m_Reason.textWrappingMode = TextWrappingModes.NoWrap;
            m_Reason.overflowMode = TextOverflowModes.Overflow;
            m_Reason.enableAutoSizing = true;
            m_Reason.fontSizeMin = 9f;
            m_Reason.fontSizeMax = 18f;
            m_Reason.raycastTarget = false;
            m_Reason.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            m_Reason.gameObject.SetActive(false);
        }

        /// <summary>Hides or shows the Cash / Influence / Trophy icons without touching their colours (a canvas group).</summary>
        void SetStatusAlpha(float alpha)
        {
            if (statusLabel == null) return;
            if (m_StatusGroup == null)
            {
                if (alpha >= 1f && !statusLabel.TryGetComponent(out m_StatusGroup)) return;
                if (m_StatusGroup == null) m_StatusGroup = statusLabel.gameObject.AddComponent<CanvasGroup>();
            }
            m_StatusGroup.alpha = alpha;
        }

        Vector2 m_ShakeOffset;
        Vector2 m_ShakeExpected;
        bool m_Shaken;

        /// <summary>
        /// Offsets the card by <paramref name="offset"/> from where its layout group put it. If the layout moved the card since
        /// the last frame, its new place is the base; zero puts it back exactly.
        /// </summary>
        void SetShake(Vector2 offset)
        {
            if (!m_Shaken && offset == Vector2.zero) return;
            var rect = (RectTransform)transform;
            var position = rect.anchoredPosition;
            var basePosition = m_Shaken && (position - m_ShakeExpected).sqrMagnitude < 0.01f ? position - m_ShakeOffset : position;
            m_ShakeOffset = offset;
            m_ShakeExpected = basePosition + offset;
            m_Shaken = offset != Vector2.zero;
            rect.anchoredPosition = basePosition + offset;
        }

        void OnDisable()
        {
            EndReveal();
            m_Shaken = false;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
            m_BadgeRoutine = null;
            if (m_ActiveBadge != null) m_ActiveBadge.localScale = Vector3.one;
            m_ActiveRoutine = null;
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

        // ================================================================== streamer active badge (2026-12-08)

        RectTransform m_ActiveBadge;
        Image m_ActiveFill;
        Image m_ActiveIcon;
        TooltipTrigger m_ActiveTip;
        Coroutine m_ActiveRoutine;

        /// <summary>The active badge's place on screen (the panel's alert icon flies into it), or null when it isn't shown.</summary>
        public RectTransform ActiveBadge => m_ActiveBadge != null && m_ActiveBadge.gameObject.activeSelf ? m_ActiveBadge : null;

        /// <summary>
        /// The player used their streamer's active (multiplayer, 2026-12-08): an icon in the streamer's colour after the row's
        /// other icons, until their next stream is over. <paramref name="popLater"/> keeps it hidden until
        /// <see cref="PopActiveBadge"/> (the panel's alert icon flies into it first).
        /// </summary>
        public void SetActiveBadge(bool show, StreamerType streamer, bool popLater = false)
        {
            if (!show)
            {
                if (m_ActiveRoutine != null)
                {
                    StopCoroutine(m_ActiveRoutine);
                    m_ActiveRoutine = null;
                }
                if (m_ActiveBadge != null && m_ActiveBadge.gameObject.activeSelf)
                {
                    m_ActiveBadge.gameObject.SetActive(false);
                    if (CardLayout) m_CardDirty = true;
                }
                return;
            }
            EnsureActiveBadge();
            var look = StreamAlertLook.OrDefault;
            m_ActiveFill.color = ActiveColour(streamer);
            m_ActiveIcon.sprite = ActiveIcon();
            m_ActiveIcon.color = ActiveIconTint(look.textColour);
            if (m_ActiveTip != null)
                m_ActiveTip.Text = Loc.Get("players.active_tip", ("player", m_Name ?? string.Empty), ("power", StreamerVisuals.PowerName(streamer)),
                    ("streamer", StreamerVisuals.Name(streamer)), ("desc", StreamerVisuals.PowerDescription(streamer)));
            float size = CardLayout && m_BadgeSize > 0f ? m_BadgeSize : look.badgeHeight;
            SizeActiveBadge(size);
            bool appeared = !m_ActiveBadge.gameObject.activeSelf;
            m_ActiveBadge.gameObject.SetActive(true);
            if (CardLayout) m_CardDirty = true;
            if (popLater) m_ActiveBadge.localScale = Vector3.zero;
            else if (appeared) m_ActiveBadge.localScale = Vector3.one;
        }

        /// <summary>The active badge pops in (the panel's alert icon just landed, or at once without an alert).</summary>
        public void PopActiveBadge()
        {
            if (m_ActiveBadge == null) return;
            if (m_ActiveRoutine != null) StopCoroutine(m_ActiveRoutine);
            m_ActiveRoutine = null;
            if (!isActiveAndEnabled)
            {
                m_ActiveBadge.localScale = Vector3.one;
                return;
            }
            m_ActiveRoutine = StartCoroutine(PopActive());
        }

        System.Collections.IEnumerator PopActive()
        {
            AudioService.Play(Sfx.Notify, 0.5f);
            yield return UITween.Run(0.4f, t =>
                m_ActiveBadge.localScale = Vector3.one * Mathf.LerpUnclamped(0f, 1f, UITween.EaseOutBack(t)));
            m_ActiveBadge.localScale = Vector3.one;
            m_ActiveRoutine = null;
        }

        void SizeActiveBadge(float height)
        {
            if (m_ActiveBadge == null) return;
            float icon = height - 8f;
            m_ActiveIcon.rectTransform.sizeDelta = new Vector2(icon, icon);
            m_ActiveBadge.sizeDelta = new Vector2(height, height);
        }

        void EnsureActiveBadge()
        {
            if (m_ActiveBadge != null) return;
            m_ActiveBadge = UiFactory.Rect("ActiveBadge", transform);
            m_ActiveBadge.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            m_ActiveBadge.anchorMin = m_ActiveBadge.anchorMax = new Vector2(0f, 1f);
            m_ActiveBadge.pivot = new Vector2(0.5f, 0.5f);
            m_ActiveFill = UiFactory.Image("Fill", m_ActiveBadge, Color.white, RuntimeSprites.Circle);
            UiFactory.Stretch(m_ActiveFill.rectTransform);
            m_ActiveFill.raycastTarget = true;
            m_ActiveIcon = UiFactory.Image("Icon", m_ActiveBadge, Color.white);
            m_ActiveIcon.preserveAspect = true;
            m_ActiveIcon.raycastTarget = false;
            var icon = m_ActiveIcon.rectTransform;
            icon.anchorMin = icon.anchorMax = new Vector2(0.5f, 0.5f);
            icon.pivot = new Vector2(0.5f, 0.5f);
            icon.anchoredPosition = Vector2.zero;
            m_ActiveTip = m_ActiveBadge.gameObject.AddComponent<TooltipTrigger>();
            m_ActiveBadge.gameObject.SetActive(false);
        }

        /// <summary>The active badge's fill: the streamer's colour, a little darker so a white icon reads on it.</summary>
        public static Color ActiveColour(StreamerType streamer) => Color.Lerp(StreamerVisuals.Color(streamer), Color.black, 0.15f);

        /// <summary>The active's icon: UI Skin > the action icon (the shop's Active), else a built-in star.</summary>
        public static Sprite ActiveIcon()
        {
            var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
            var art = skin != null ? skin.GetSprite(SkinSlot.IconAction) : null;
            return art != null ? art : RuntimeSprites.Star;
        }

        /// <summary>Your own art keeps its colours (unless the entry overrides them); the built-in star takes <paramref name="placeholder"/>.</summary>
        public static Color ActiveIconTint(Color placeholder)
        {
            var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
            if (skin != null && skin.GetSprite(SkinSlot.IconAction) != null) return GameIcons.SlotTint(SkinSlot.IconAction, placeholder);
            return placeholder;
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
