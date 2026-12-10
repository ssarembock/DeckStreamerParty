using System;
using System.Collections.Generic;
using DeckParty.Core;
using DeckParty.Networking;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>Live summary of every player in a multiplayer season. Click a player to watch their stream.</summary>
    public sealed class OpponentsView : MonoBehaviour
    {
        [SerializeField] internal TMP_Text titleLabel;
        [SerializeField] internal RectTransform list;
        [SerializeField] internal PlayerRowView rowPrefab;

        public event Action<ulong> PlayerClicked;
        /// <summary>A player's mute button was pressed (toggle their emotes on this screen).</summary>
        public event Action<ulong> MuteToggled;
        /// <summary>Whether this player's emotes are muted on this screen (set by the game screen).</summary>
        public Func<ulong, bool> IsMuted;

        readonly List<PlayerRowView> m_Rows = new List<PlayerRowView>();
        readonly List<ulong> m_RowIds = new List<ulong>();

        // The last render, repeated when the UI Skin changes (row colours are edited live while playing).
        DeckPartyNetSession m_LastSession;
        ulong m_LastViewed = DeckPartyNetSession.NoPlayer;
        string m_LastTitle;
        IReadOnlyList<LocalRow> m_LastRows;

        void Awake()
        {
            // Scenes built before 2026-11-18 tagged this card as the Side panel: it has its own Site Colours entry now
            // (Players, which takes anything it doesn't set from the Side panel).
            if (TryGetComponent<SiteAreaTag>(out var tag) && tag.Area == SiteArea.SidePanel) tag.Area = SiteArea.Players;
            EnsureHeader();
        }

        void OnEnable()
        {
            UISkin.SkinChanged += OnSkinChanged;
            PaintHeader();
        }

        void OnDisable() => UISkin.SkinChanged -= OnSkinChanged;

        void OnSkinChanged()
        {
            PaintHeader();
            if (m_LastSession != null) Render(m_LastSession, m_LastViewed);
            else if (m_LastRows != null) RenderLocal(m_LastTitle, m_LastRows);
        }

        // ================================================================== the title (2026-12-09)

        const string TitleRowName = "TitleRow";
        const string TitleIconName = "TitleIcon";
        const string TitleDividerName = "TitleDivider";

        RectTransform m_TitleRow;
        Image m_TitleIcon;
        LayoutElement m_TitleIconLayout;
        HorizontalLayoutGroup m_TitleRowLayout;
        LayoutElement m_DividerLayout;
        Image m_Divider;

        /// <summary>
        /// The panel's title row (2026-12-09): an optional icon (UI Skin entry "Streamers title icon") left of the title, the
        /// two centred in the panel as one group, and a thin line under it that stops short of the panel's sides (UI Skin >
        /// Players and emotes > Panel title). Built here for every scene: the header text moves into a row with the icon, the
        /// line goes between it and the list.
        /// </summary>
        void EnsureHeader()
        {
            if (titleLabel == null || m_TitleRow != null) return;
            var header = titleLabel.rectTransform;
            var parent = header.parent as RectTransform;
            if (parent == null) return;

            // The row: [icon] [title], centred as one group, the height the title had.
            var rowObject = new GameObject(TitleRowName, typeof(RectTransform));
            m_TitleRow = (RectTransform)rowObject.transform;
            m_TitleRow.SetParent(parent, false);
            m_TitleRow.SetSiblingIndex(header.GetSiblingIndex());
            m_TitleRowLayout = rowObject.AddComponent<HorizontalLayoutGroup>();
            m_TitleRowLayout.childAlignment = TextAnchor.MiddleCenter;
            m_TitleRowLayout.childControlWidth = true;
            m_TitleRowLayout.childControlHeight = true;
            m_TitleRowLayout.childForceExpandWidth = false;
            m_TitleRowLayout.childForceExpandHeight = false;
            var rowLayout = rowObject.AddComponent<LayoutElement>();
            float height = header.TryGetComponent<LayoutElement>(out var headerLayout) && headerLayout.preferredHeight > 0f ? headerLayout.preferredHeight : 36f;
            rowLayout.minHeight = height;
            rowLayout.preferredHeight = height;

            var iconObject = new GameObject(TitleIconName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            iconObject.transform.SetParent(m_TitleRow, false);
            m_TitleIcon = iconObject.GetComponent<Image>();
            m_TitleIcon.raycastTarget = false;
            m_TitleIcon.preserveAspect = true;
            m_TitleIconLayout = iconObject.AddComponent<LayoutElement>();

            header.SetParent(m_TitleRow, false);
            if (headerLayout == null) headerLayout = header.gameObject.AddComponent<LayoutElement>();
            // The title takes only its text's width, so the row's centring centres icon + title together.
            headerLayout.flexibleWidth = 0f;
            headerLayout.preferredWidth = -1f;
            titleLabel.alignment = TextAlignmentOptions.Midline;
            headerLayout.minHeight = height;
            headerLayout.preferredHeight = height;

            // The line under the row, inset from the panel's sides.
            var dividerObject = new GameObject(TitleDividerName, typeof(RectTransform));
            var divider = (RectTransform)dividerObject.transform;
            divider.SetParent(parent, false);
            divider.SetSiblingIndex(m_TitleRow.GetSiblingIndex() + 1);
            m_DividerLayout = dividerObject.AddComponent<LayoutElement>();
            var lineObject = new GameObject("Line", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            lineObject.transform.SetParent(divider, false);
            m_Divider = lineObject.GetComponent<Image>();
            m_Divider.raycastTarget = false;
            PaintHeader();
        }

        /// <summary>The title icon, the gap and the line from the UI Skin (live while playing).</summary>
        void PaintHeader()
        {
            if (m_TitleRow == null) return;
            var look = SidePanelLook.OrDefault;
            var skin = GameDatabase.Instance != null ? GameDatabase.Instance.skin : null;
            var art = skin != null ? skin.GetSprite(SkinSlot.IconPlayersTitle) : null;
            bool icon = art != null;
            m_TitleIcon.gameObject.SetActive(icon);
            if (icon)
            {
                m_TitleIcon.sprite = art;
                m_TitleIcon.type = Image.Type.Simple;
                m_TitleIcon.color = GameIcons.SlotTint(SkinSlot.IconPlayersTitle, Color.white);
                float size = Mathf.Max(8f, look.titleIconSize);
                m_TitleIconLayout.minWidth = m_TitleIconLayout.preferredWidth = size;
                m_TitleIconLayout.minHeight = m_TitleIconLayout.preferredHeight = size;
            }
            m_TitleRowLayout.spacing = icon ? Mathf.Max(0f, look.titleIconGap) : 0f;

            var divider = (RectTransform)m_DividerLayout.transform;
            divider.gameObject.SetActive(look.titleDivider);
            float thickness = Mathf.Max(1f, look.titleDividerThickness);
            m_DividerLayout.minHeight = m_DividerLayout.preferredHeight = thickness;
            // The panel's own padding already keeps the list off its sides: the line reaches past it or stops inside it so
            // that each end sits the inset in from the panel's edges.
            var padding = TryGetComponent<HorizontalOrVerticalLayoutGroup>(out var panelLayout) ? panelLayout.padding : null;
            float left = look.titleDividerInset - (padding != null ? padding.left : 0);
            float right = look.titleDividerInset - (padding != null ? padding.right : 0);
            var line = m_Divider.rectTransform;
            line.anchorMin = new Vector2(0f, 0.5f);
            line.anchorMax = new Vector2(1f, 0.5f);
            line.pivot = new Vector2(0.5f, 0.5f);
            line.offsetMin = new Vector2(left, -thickness * 0.5f);
            line.offsetMax = new Vector2(-right, thickness * 0.5f);
            m_Divider.color = look.titleDividerColour.use ? look.titleDividerColour.colour : SiteColours.Get(SiteColourRole.Divider, line);
        }

        public void Render(DeckPartyNetSession session, ulong viewedId = DeckPartyNetSession.NoPlayer)
        {
            if (session == null || !session.IsSpawned) return;
            m_LastSession = session;
            m_LastViewed = viewedId;
            var players = session.PlayersSnapshot();
            var mode = session.Settings.Mode;
            // Just "Streamers" (2026-12-09): the mode tag (FFA, Turns...) that followed it is gone.
            titleLabel.text = Loc.Get("players.title");

            for (int i = 0; i < players.Count; i++)
            {
                if (i >= m_Rows.Count)
                {
                    var row = Instantiate(rowPrefab, list);
                    row.UseSkinColours = true;
                    row.CardLayout = true;
                    int index = m_Rows.Count;
                    row.MakeClickable();
                    row.Clicked += () => OnRowClicked(index);
                    row.MuteClicked += () => { if (index < m_RowIds.Count) MuteToggled?.Invoke(m_RowIds[index]); };
                    m_Rows.Add(row);
                    m_RowIds.Add(0);
                }
                var p = players[i];
                var color = UIPalette.PlayerColor(p.ColorIndex);
                m_RowIds[i] = p.ClientId;
                m_Rows[i].gameObject.SetActive(true);
                m_Rows[i].Set(p.DisplayName, PanelLine(p), color,
                    (p.ReadyNextNight || (MatchModes.UsesRounds(mode) && session.Stage != RoundStage.Shopping && p.ReadyForShop)),
                    false, p.Rank, p.ClientId == session.LocalClientId); // no host crown in the panel (2026-12-07)
                m_Rows[i].SetStreamer((StreamerType)p.Streamer);
                m_Rows[i].SetViewed(p.ClientId == viewedId, color);
                m_Rows[i].SetPresence(PresenceLine != null ? PresenceLine(p.ClientId) : null);
                bool other = p.ClientId != session.LocalClientId && p.Connected;
                m_Rows[i].SetMute(other, other && IsMuted != null && IsMuted(p.ClientId));
                // Deplatformed / Server Down this stream (2026-12-05): the row's badge, and the panel's alert when it just happened.
                // Teams share one season: their two rows get the badge, the alert plays once for the pair.
                bool alerted = session.IsTeamMode && alertedTeams.Contains(p.Team);
                bool yours = p.ClientId == session.LocalClientId || session.SameTeam(p.ClientId, session.LocalClientId);
                if (TrackOutcome(p.ClientId, p.Connected ? StreamOutcomeOf(p.GamePhase, (PartyOutcome)p.LastOutcome) : PartyOutcome.None, p.Night,
                        yours, alerted, m_Rows[i], p.DisplayName, color))
                    alertedTeams.Add(p.Team);
                // Their streamer's active (2026-12-08): an alert above the card, the icon in the card until their next stream is over.
                TrackActive(p.ClientId, p.Connected ? p.PowerUses : 0, p.Night, p.GamePhase, p.ClientId == session.LocalClientId,
                    m_Rows[i], p.DisplayName, color, (StreamerType)p.Streamer);
                // A card (2026-12-07); Take Turns keeps room for the presence line under the icons.
                m_Rows[i].FitCard(players.Count, mode == MatchMode.Turns);
            }
            for (int i = players.Count; i < m_Rows.Count; i++) m_Rows[i].gameObject.SetActive(false);
            alertedTeams.Clear();
        }

        // ================================================================== Deplatformed / Server Down (2026-12-05)

        /// <summary>The last stream outcome seen per player (key: night * 4 + outcome; 0 = none). Missing = not seen yet.</summary>
        readonly Dictionary<ulong, int> m_SeenOutcome = new Dictionary<ulong, int>();
        readonly HashSet<byte> alertedTeams = new HashSet<byte>();

        /// <summary>
        /// The outcome to badge for a player: their last stream's, once it's over (during a stream the last outcome is the one
        /// before, so no badge). Only Deplatformed and Server Down get one.
        /// </summary>
        public static PartyOutcome StreamOutcomeOf(GamePhase phase, PartyOutcome last)
        {
            if (phase == GamePhase.Party) return PartyOutcome.None;
            return last == PartyOutcome.Raid || last == PartyOutcome.FireMarshal ? last : PartyOutcome.None;
        }

        /// <summary>
        /// Shows the badge on <paramref name="row"/> and, when the outcome is new since the last render (not on the first sight
        /// of a player, so joining late or a scene load doesn't replay old news), plays the alert. True when an alert was queued.
        /// </summary>
        bool TrackOutcome(ulong id, PartyOutcome outcome, int night, bool isLocal, bool suppressAlert, PlayerRowView row, string name, Color colour)
        {
            int key = outcome == PartyOutcome.None ? 0 : night * 4 + (int)outcome;
            bool fresh = m_SeenOutcome.TryGetValue(id, out int seen) && seen != key && key != 0;
            m_SeenOutcome[id] = key;
            var look = StreamAlertLook.OrDefault;
            bool alert = fresh && look.alert && !suppressAlert && (!isLocal || look.alertForYou) && isActiveAndEnabled;
            row.SetOutcome(outcome, night, fresh, alert);
            if (alert) PlayersPanelAlert.On((RectTransform)transform).Play(name, colour, outcome == PartyOutcome.Raid, row);
            return alert;
        }

        // ================================================================== streamer actives (2026-12-08)

        /// <summary>Active uses seen per player, and the stream number they last used it at (the shop after that stream).</summary>
        readonly Dictionary<ulong, int> m_SeenUses = new Dictionary<ulong, int>();
        readonly Dictionary<ulong, int> m_ActiveNight = new Dictionary<ulong, int>();

        /// <summary>
        /// A player's streamer active: when their use count goes up since the last render (not on the first sight of them), the
        /// panel's alert pops up above their card and its icon lands in the card's row of icons. The icon stays through the
        /// shop it was used in and their next stream, which is when it takes effect; it goes once that stream is over.
        /// Your own uses get the icon without the alert (you just pressed the button).
        /// </summary>
        void TrackActive(ulong id, int uses, int night, GamePhase phase, bool isLocal, PlayerRowView row, string name, Color colour, StreamerType streamer)
        {
            bool known = m_SeenUses.TryGetValue(id, out int seen);
            m_SeenUses[id] = uses;
            bool fresh = known && uses > seen;
            if (fresh) m_ActiveNight[id] = night;

            bool show = false;
            if (m_ActiveNight.TryGetValue(id, out int used))
            {
                // Used in the shop after stream "used": shown in that shop and through stream used + 1.
                show = (night == used && phase != GamePhase.Party) || (night == used + 1 && phase == GamePhase.Party);
                if (!show && night > used) m_ActiveNight.Remove(id);
            }
            var look = StreamAlertLook.OrDefault;
            bool alert = fresh && show && look.alert && !isLocal && isActiveAndEnabled;
            row.SetActiveBadge(show, streamer, alert);
            if (alert) PlayersPanelAlert.On((RectTransform)transform).PlayActive(name, colour, streamer, row);
            else if (fresh && show) row.PopActiveBadge();
        }

        /// <summary>Multiplayer presence: what a player is doing right now ("choosing Trollface's target..."), or null.</summary>
        public Func<ulong, string> PresenceLine;

        /// <summary>One row of the panel without a network session (Versus the AI: you and the AI).</summary>
        public struct LocalRow
        {
            public string Name;
            public string Line;
            public Color Color;
            public StreamerType Streamer;
            public bool IsLocal;
            /// <summary>Shown as a ready tick (the AI has finished its turn, or its season is over).</summary>
            public bool Done;
            /// <summary>The badge (2026-12-05): Deplatformed or Server Down when the row's last stream ended so and is over
            /// (see <see cref="StreamOutcomeOf"/>), else None.</summary>
            public PartyOutcome Outcome;
            /// <summary>The stream that outcome belongs to.</summary>
            public int Night;
            /// <summary>Times the row's streamer active has been used (2026-12-08: the active alert and icon).</summary>
            public int PowerUses;
            /// <summary>The row's season phase (the active icon goes when the stream after the use is over).</summary>
            public GamePhase Phase;
        }

        /// <summary>Versus the AI (2026-11-16): the panel lists you and the AI from local states (no network session).</summary>
        public void RenderLocal(string title, IReadOnlyList<LocalRow> rows)
        {
            m_LastTitle = title;
            m_LastRows = rows;
            titleLabel.text = title;
            for (int i = 0; i < rows.Count; i++)
            {
                if (i >= m_Rows.Count)
                {
                    var created = Instantiate(rowPrefab, list);
                    created.UseSkinColours = true;
                    created.CardLayout = true;
                    m_Rows.Add(created);
                    m_RowIds.Add(0);
                }
                var row = rows[i];
                m_Rows[i].gameObject.SetActive(true);
                m_Rows[i].Set(row.Name, row.Line, row.Color, row.Done, false, 0, row.IsLocal);
                m_Rows[i].SetStreamer(row.Streamer);
                m_Rows[i].SetViewed(row.IsLocal, row.Color);
                m_Rows[i].SetPresence(null);
                m_Rows[i].SetMute(false, false);
                // Couch play and Versus the AI: the same badge and alert as online (keyed by the row's place).
                TrackOutcome(LocalRowKey + (ulong)i, row.Outcome, row.Night, row.IsLocal, false, m_Rows[i], row.Name, row.Color);
                TrackActive(LocalRowKey + (ulong)i, row.PowerUses, row.Night, row.Phase, row.IsLocal, m_Rows[i], row.Name, row.Color, row.Streamer);
                // A card (2026-12-07), with room for the turn note / the AI's last stream under the icons.
                m_Rows[i].FitCard(rows.Count, true);
            }
            for (int i = rows.Count; i < m_Rows.Count; i++) m_Rows[i].gameObject.SetActive(false);
        }

        /// <summary>Local rows' ids for the outcome tracking (far from any network client id).</summary>
        const ulong LocalRowKey = ulong.MaxValue - 16;

        public PlayerRowView RowFor(ulong clientId)
        {
            for (int i = 0; i < m_RowIds.Count && i < m_Rows.Count; i++)
                if (m_RowIds[i] == clientId && m_Rows[i].gameObject.activeSelf) return m_Rows[i];
            return null;
        }

        void OnRowClicked(int index)
        {
            if (index < m_RowIds.Count && m_Rows[index].gameObject.activeSelf) PlayerClicked?.Invoke(m_RowIds[index]);
        }

        /// <summary>
        /// The in-game Players panel's line under a name: just the player's Cash and Influence, how many Trophy viewers they own
        /// (the Trophy icon and a number) and their Sub Cap (the shop's Raise Sub Cap icon and a number; 2026-12-09). No stream
        /// number, status or record (watch a stream to see what they're doing).
        /// </summary>
        public static string PanelLine(NetPlayer p)
        {
            if (!p.Connected) return $"<color=#B9AED6>{Loc.Get("players.left")}</color>";
            return Loc.Get("players.panel_line", ("cash", GuestVisuals.CashBankedText(p.Cash)),
                ("influence", $"<color=#6BE38B>{GameIcons.Amount(ResourceIcon.Influence, p.Influence)}</color>"), ("owned", p.DiamondsOwned),
                ("subcap", p.SubCap));
        }

        /// <summary>
        /// The same line for a local season (couch play, Versus the AI): Cash, Influence, Trophy viewers owned and the Sub Cap,
        /// then <paramref name="extra"/> on a line of its own (dimmed) when given.
        /// </summary>
        public static string PanelLine(PlayerState s, string extra)
        {
            string line = Loc.Get("players.panel_line", ("cash", GuestVisuals.CashBankedText(s.Cash)),
                ("influence", $"<color=#6BE38B>{GameIcons.Amount(ResourceIcon.Influence, s.Influence)}</color>"), ("owned", s.DiamondsOwned()),
                ("subcap", s.Capacity));
            return string.IsNullOrEmpty(extra) ? line : line + "\n" + GuestVisuals.Colored(extra, UIPalette.TextDim);
        }

        /// <summary>The longer status (game over table): stream, what the player is doing, resources and their record.</summary>
        /// <param name="stage">Free For All: where the round is.</param>
        public static string Status(NetPlayer p, MatchMode mode, bool activeTurn, RoundStage stage = RoundStage.Shopping)
        {
            if (!p.Connected) return $"<color=#B9AED6>{Loc.Get("players.left")}</color>";
            string streaming = Loc.Get("players.live_detail", ("viewers", p.Guests), ("cap", p.Capacity),
                ("diamonds", $"<color=#FFC94A>{Terms.DiamondCount(p.DiamondsInHouse)}</color>"), ("risk", p.Trouble));
            string phase;
            if (mode == MatchMode.Turns && !p.Finished)
            {
                if (activeTurn)
                {
                    phase = p.GamePhase == GamePhase.Party ? $"<color=#FF4F8B>{Loc.Get("players.streaming_now")}</color> {streaming}"
                        : p.GamePhase == GamePhase.RaidBlame ? $"<color=#FF5A5A>{Terms.Raid}</color>"
                        : $"<color=#FF4F8B>{Loc.Get("players.shopping_now")}</color>";
                }
                else
                {
                    phase = p.ReadyNextNight ? $"<color=#6BE38B>{Loc.Get("players.done_tonight")}</color>" : Loc.Get("players.waiting_turn");
                }
            }
            else if (MatchModes.UsesRounds(mode) && !p.Finished)
            {
                switch (p.GamePhase)
                {
                    case GamePhase.Party: phase = $"<color=#FF4F8B>{Loc.Get("players.streaming")}</color>"; break;
                    case GamePhase.RaidBlame: phase = $"<color=#FF5A5A>{Terms.Raid}</color>"; break;
                    default:
                        phase = p.ReadyNextNight ? $"<color=#6BE38B>{Loc.Get("players.ready")}</color>"
                            : stage == RoundStage.Shopping ? $"<color=#FFC94A>{Loc.Get("players.shopping_now")}</color>"
                            : p.ReadyForShop ? $"<color=#6BE38B>{Loc.Get("players.ready_for_shop")}</color>"
                            : Loc.Get("players.stream_over");
                        break;
                }
            }
            else
            {
                bool sync = MatchModes.UsesRounds(mode);
                switch (p.GamePhase)
                {
                    case GamePhase.Party: phase = Loc.Get("players.streaming") + " " + streaming; break;
                    case GamePhase.RaidBlame: phase = $"<color=#FF5A5A>{Terms.Raid}</color>"; break;
                    case GamePhase.Planning: phase = sync && p.ReadyNextNight ? $"<color=#6BE38B>{Loc.Get("players.ready")}</color>" : Loc.Get("players.planning"); break;
                    case GamePhase.Victory: phase = $"<color=#FFC94A>{Loc.Get("players.won", "night", p.WinNight)}</color>"; break;
                    default: phase = Loc.Get("players.season_over"); break;
                }
            }
            return Loc.Get("players.night", "night", p.Night) + "  -  " + phase + "\n" +
                   Loc.Get("players.wallet", ("cash", GuestVisuals.CashBankedText(p.Cash)), ("influence", $"<color=#6BE38B>{GameIcons.Amount(ResourceIcon.Influence, p.Influence)}</color>"),
                       ("owned", p.DiamondsOwned), ("best", p.BestDiamonds));
        }
    }
}
