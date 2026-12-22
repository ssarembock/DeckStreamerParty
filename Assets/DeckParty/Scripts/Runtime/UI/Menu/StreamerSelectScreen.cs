using System;
using System.Collections;
using System.Collections.Generic;
using DeckParty.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    public enum StreamerSelectMode
    {
        SinglePlayer,
        Multiplayer,
        /// <summary>Changing your streamer from the lobby.</summary>
        Lobby,
        /// <summary>Versus the AI: your own streamer (rival powers work, there's a rival).</summary>
        VersusAi,
        /// <summary>Versus the AI: the streamer the AI plays as.</summary>
        Opponent,
        /// <summary>
        /// Multiplayer, once everyone is ready and the host starts: every player picks at once against a real countdown, then
        /// waits for the others. There's no going back (unless someone leaves and the pick is called off).
        /// </summary>
        MatchPick,
    }

    /// <summary>
    /// "SELECT YOUR STREAMER": a fighting-game style character select. The roster grid sits at the bottom (the streamers, then
    /// Random in the bottom-right corner). The streamer being picked fills its side in full (name, power, a random quote from
    /// the Game Database): you on the left, the other side on the right (2026-12-20, <see cref="SelectLineup"/>): THE ALGORITHM
    /// with its Game Database picture when you play alone or together, Player 2 on the couch, the AI in Versus, and online
    /// up to five rivals in a column; your teammate stands in the bottom-left corner. When you pick the AI's (or Player 2's)
    /// streamer, the details move to the right and your own pick waits on the left. Arrow keys or the mouse to choose, Enter to
    /// go live, Esc to go back.
    /// </summary>
    public sealed class StreamerSelectScreen : UIScreen
    {
        const int Columns = 7;

        [Header("Header")]
        [SerializeField] internal TMP_Text titleLabel;
        [SerializeField] internal TMP_Text subtitleLabel;
        [SerializeField] internal TMP_Text timerLabel;
        [SerializeField] internal TMP_Text hintLabel;

        [Header("Roster")]
        [SerializeField] internal RectTransform grid;
        [SerializeField] internal StreamerTileView tilePrefab;

        [Header("Player 1")]
        [SerializeField] internal RectTransform p1Root;
        [SerializeField] internal Image p1Portrait;
        [SerializeField] internal Image p1Placeholder;
        [SerializeField] internal TMP_Text p1Initials;
        [SerializeField] internal TMP_Text p1Name;
        [SerializeField] internal TMP_Text p1Title;
        [SerializeField] internal TMP_Text p1Kind;
        [SerializeField] internal TMP_Text p1Power;
        [SerializeField] internal TMP_Text p1Description;
        [SerializeField] internal TMP_Text p1Cost;
        [SerializeField] internal TMP_Text p1Quote;
        [SerializeField] internal TMP_Text p1Warning;

        [Header("Opponent")]
        [SerializeField] internal RectTransform p2Root;
        [SerializeField] internal Image p2Placeholder;
        [SerializeField] internal TMP_Text p2Initials;
        [SerializeField] internal TMP_Text p2Name;
        [SerializeField] internal TMP_Text p2Sub;
        [SerializeField] internal TMP_Text vsLabel;

        [Header("Buttons and effects")]
        [Tooltip("The old Go Live button (removed 2026-12-05: picking a streamer moves on by itself). Scenes built before still " +
                 "have it; it's hidden at start.")]
        [SerializeField] internal Button confirmButton;
        [SerializeField] internal TMP_Text confirmLabel;
        [SerializeField] internal Button backButton;
        [SerializeField] internal TMP_Text announcerLabel;
        [SerializeField] internal Image flash;

        readonly List<StreamerTileView> m_Tiles = new List<StreamerTileView>();
        MainMenuController m_Menu;
        StreamerSelectMode m_Mode;
        Action<byte> m_OnConfirmed;
        Action m_OnBack;
        int m_Index;
        bool m_Locked;
        /// <summary>Multiplayer pick: the confirm callback, kept so a pick the host turns down (teammate took it) can be redone.</summary>
        Action<byte> m_MatchConfirm;
        /// <summary>Team modes: the streamer your teammate has locked in (you can't pick it), or None.</summary>
        StreamerType m_Taken;
        bool m_PickHooked;
        float m_Timer = 99f;
        /// <summary>The figures on both sides of the pick (built at runtime on first show).</summary>
        SelectLineup m_Lineup;
        /// <summary>The detailed pick's layout as built (the left half), restored when it comes back from the right.</summary>
        readonly List<(RectTransform rect, Vector2 min, Vector2 max, Vector2 offsetMin, Vector2 offsetMax, Vector2 pivot)> m_PickRects =
            new List<(RectTransform, Vector2, Vector2, Vector2, Vector2, Vector2)>();
        readonly List<(TMP_Text text, TextAlignmentOptions alignment)> m_PickTexts = new List<(TMP_Text, TextAlignmentOptions)>();
        readonly List<(HorizontalOrVerticalLayoutGroup layout, TextAnchor anchor)> m_PickLayouts = new List<(HorizontalOrVerticalLayoutGroup, TextAnchor)>();
        bool m_PickOnRight;
        float m_NextLineupRefresh;

        // The quote is re-rolled each time a streamer is highlighted (avoiding the one they said last) and kept
        // through language changes.
        int m_QuotePick = -1;
        string m_Quote;
        readonly Dictionary<byte, string> m_LastQuotes = new Dictionary<byte, string>();

        public void Init(MainMenuController menu) => m_Menu = menu;

        void Awake()
        {
            // No Go Live button any more (2026-12-05): a click on a streamer (hover highlights it), Enter or the pad's A picks it.
            if (confirmButton != null) confirmButton.gameObject.SetActive(false);
            if (backButton != null) backButton.onClick.AddListener(Back);
            // The grid moves with the D-pad itself (MenuPressed), so the general selector stands aside here.
            if (GetComponent<PadSelfNavigation>() == null) gameObject.AddComponent<PadSelfNavigation>();
            Loc.Changed += OnLanguageChanged;
        }

        protected override void OnDestroy()
        {
            Loc.Changed -= OnLanguageChanged;
            base.OnDestroy();
        }

        void OnLanguageChanged()
        {
            if (!IsVisible) return;
            foreach (var tile in m_Tiles) tile.Bind(tile.Pick);
            ApplyStatic();
            Highlight(m_Index, false);
        }

        /// <summary>Versus the AI: the streamer you picked, shown on the right while you pick the AI's.</summary>
        public byte PlayerPick { get; set; }

        /// <summary>
        /// Couch Competitive (2026-11-17): the Versus the AI picks become Player 1's (<see cref="StreamerSelectMode.VersusAi"/>)
        /// and Player 2's (<see cref="StreamerSelectMode.Opponent"/>), with titles to match.
        /// </summary>
        public bool Couch { get; set; }

        /// <summary>Opens the select screen. <paramref name="onConfirmed"/> receives the pick (a real streamer).</summary>
        public void Open(StreamerSelectMode mode, Action<byte> onConfirmed, Action onBack)
        {
            m_Mode = mode;
            m_OnConfirmed = onConfirmed;
            m_MatchConfirm = mode == StreamerSelectMode.MatchPick ? onConfirmed : null;
            m_OnBack = onBack;
            Show();
        }

        protected override void OnShow()
        {
            m_Locked = false;
            m_Taken = StreamerType.None;
            foreach (var tile in m_Tiles) tile.SetTaken(false);
            HookPick(m_Mode == StreamerSelectMode.MatchPick);
            m_QuotePick = -1;
            BuildTiles();
            RefreshLocks();
            ApplyStatic();
            if (announcerLabel != null) announcerLabel.gameObject.SetActive(false);
            if (flash != null) flash.gameObject.SetActive(false);

            byte last = AppSettings.LastStreamer;
            int start = m_Tiles.FindIndex(t => t.Pick == last);
            Highlight(start >= 0 ? start : 0, false);
            AudioService.Play(Sfx.Notify);
            Fx.Play(FxCue.MenuIn, p1Root);
            if (m_Lineup != null) Fx.Play(FxCue.MenuIn, m_PickOnRight ? m_Lineup.Left : m_Lineup.Right);
        }

        void BuildTiles()
        {
            if (m_Tiles.Count > 0) return;
            var picks = new List<byte>();
            foreach (var type in StreamerCatalog.Roster) picks.Add((byte)type);
            // Random last, so it's the bottom-right tile (2026-12-20: No Streamer is gone; Jinny Tea took its place).
            picks.Add(StreamerCatalog.RandomPick);

            foreach (var pick in picks)
            {
                var tile = Instantiate(tilePrefab, grid);
                tile.name = "Tile " + pick;
                tile.gameObject.SetActive(true);
                tile.Bind(pick);
                tile.Hovered += t => Highlight(m_Tiles.IndexOf(t), true);
                tile.Clicked += t =>
                {
                    int index = m_Tiles.IndexOf(t);
                    if (index == m_Index) Confirm();
                    else Highlight(index, true);
                };
                m_Tiles.Add(tile);
            }
            FitGrid();
        }

        /// <summary>
        /// Two rows of the same length, however many streamers there are (2026-12-07: 18 tiles are 9 + 9, not 10 + 8): the
        /// columns are half the tiles, rounded up; when that's wider than the scene was built for, the tiles narrow to fit.
        /// </summary>
        void FitGrid()
        {
            var layout = grid != null ? grid.GetComponent<GridLayoutGroup>() : null;
            if (layout == null || layout.constraint != GridLayoutGroup.Constraint.FixedColumnCount) return;
            int needed = Mathf.Max(1, Mathf.CeilToInt(m_Tiles.Count / 2f));
            if (layout.constraintCount == needed) return;
            if (layout.constraintCount > needed)
            {
                layout.constraintCount = needed;
                return;
            }
            float width = grid.rect.width - layout.padding.horizontal;
            if (width <= 0f) width = layout.constraintCount * layout.cellSize.x + (layout.constraintCount - 1) * layout.spacing.x;
            float cell = Mathf.Floor((width - (needed - 1) * layout.spacing.x) / needed);
            layout.constraintCount = needed;
            layout.cellSize = new Vector2(Mathf.Min(layout.cellSize.x, cell), layout.cellSize.y);
        }

        /// <summary>Columns in the roster grid (for moving up and down with the arrows).</summary>
        int GridColumns
        {
            get
            {
                var layout = grid != null ? grid.GetComponent<GridLayoutGroup>() : null;
                return layout != null && layout.constraint == GridLayoutGroup.Constraint.FixedColumnCount ? Mathf.Max(1, layout.constraintCount) : Columns;
            }
        }

        /// <summary>Streamers still locked (their unlock achievement not earned) show a lock; Random never does.</summary>
        void RefreshLocks()
        {
            foreach (var tile in m_Tiles)
            {
                bool streamer = tile.Pick != StreamerCatalog.RandomPick && tile.Pick != (byte)StreamerType.None;
                tile.SetLocked(streamer && !Unlocks.IsStreamerUnlocked((StreamerType)tile.Pick, SinglePlayerLocks));
            }
        }

        /// <summary>A pick that can't be confirmed: still locked, or your teammate's streamer.</summary>
        bool Unavailable(byte pick) => IsLockedPick(pick) || IsTakenPick(pick);

        bool IsTakenPick(byte pick) => m_Taken != StreamerType.None && pick == (byte)m_Taken;

        bool IsLockedPick(byte pick) =>
            pick != StreamerCatalog.RandomPick && pick != (byte)StreamerType.None && !Unlocks.IsStreamerUnlocked((StreamerType)pick, SinglePlayerLocks);

        /// <summary>
        /// Single player (Puzzles replays, Free Play, Endless, Versus the AI, including the AI's streamer): a Puzzles level's
        /// streamer is locked until that level is beaten (2026-12-18). Online and couch play keep the unlock conditions.
        /// </summary>
        bool SinglePlayerLocks => !Couch && (m_Mode == StreamerSelectMode.SinglePlayer || m_Mode == StreamerSelectMode.VersusAi || m_Mode == StreamerSelectMode.Opponent);

        void ApplyStatic()
        {
            ApplyLineup();
            if (Couch && (m_Mode == StreamerSelectMode.VersusAi || m_Mode == StreamerSelectMode.Opponent))
            {
                ApplyCouch(m_Mode == StreamerSelectMode.Opponent);
                return;
            }
            bool rivalPick = m_Mode == StreamerSelectMode.Opponent;
            if (titleLabel != null) titleLabel.text = Loc.Get(rivalPick ? "select.title_rival" : "select.title");
            string subtitle = m_Mode == StreamerSelectMode.SinglePlayer ? "select.subtitle_single"
                : m_Mode == StreamerSelectMode.VersusAi ? "select.subtitle_versus"
                : m_Mode == StreamerSelectMode.MatchPick ? (TeamPick ? "select.subtitle_team" : "select.subtitle_match")
                : rivalPick ? "select.subtitle_rival" : "select.subtitle_multi";
            if (subtitleLabel != null) subtitleLabel.text = Loc.Get(subtitle);
            if (hintLabel != null) hintLabel.text = Loc.Get(m_Mode == StreamerSelectMode.MatchPick ? "select.hint_match" : "select.hint");
            if (vsLabel != null) vsLabel.text = Loc.Get("select.vs");
            if (backButton != null) backButton.gameObject.SetActive(m_Mode != StreamerSelectMode.MatchPick);
            if (confirmLabel != null) confirmLabel.text = Loc.Get(rivalPick ? "select.confirm_rival" : "select.confirm");
            // The figures on either side (The Algorithm, the AI, rivals, your teammate...) are the lineup's (ApplyLineup).
        }

        /// <summary>Couch play: "PLAYER 1 / PLAYER 2: SELECT YOUR STREAMER" (the lineup shows the other player).</summary>
        void ApplyCouch(bool second)
        {
            if (titleLabel != null) titleLabel.text = Loc.Get("select.title_couch", "player", second ? 2 : 1);
            if (subtitleLabel != null) subtitleLabel.text = Loc.Get(second ? "select.subtitle_couch_second" : "select.subtitle_couch");
            if (hintLabel != null) hintLabel.text = Loc.Get("select.hint");
            if (vsLabel != null) vsLabel.text = Loc.Get("select.vs");
            if (backButton != null) backButton.gameObject.SetActive(true);
            if (confirmLabel != null) confirmLabel.text = Loc.Get("select.confirm");
        }

        // ------------------------------------------------------------------ the two sides (2026-12-20)

        /// <summary>
        /// Builds the lineup once and hides the old opponent placeholder (its circle, name and line), which the lineup replaces.
        /// Also records the detailed pick's layout so it can be mirrored onto the right half and back.
        /// </summary>
        void EnsureLineup()
        {
            if (m_Lineup != null || p1Root == null) return;
            var parent = p1Root.parent as RectTransform;
            if (parent == null) return;
            m_Lineup = new SelectLineup(parent, p2Root != null ? p2Root : p1Root);
            if (p2Placeholder != null) p2Placeholder.gameObject.SetActive(false);
            if (p2Name != null) p2Name.gameObject.SetActive(false);
            if (p2Sub != null) p2Sub.gameObject.SetActive(false);

            Record(p1Root);
            foreach (RectTransform child in p1Root) Record(child);
            foreach (var text in p1Root.GetComponentsInChildren<TMP_Text>(true)) m_PickTexts.Add((text, text.alignment));
            foreach (var layout in p1Root.GetComponentsInChildren<HorizontalOrVerticalLayoutGroup>(true)) m_PickLayouts.Add((layout, layout.childAlignment));
        }

        void Record(RectTransform rect) => m_PickRects.Add((rect, rect.anchorMin, rect.anchorMax, rect.offsetMin, rect.offsetMax, rect.pivot));

        /// <summary>
        /// Puts the detailed pick on the left half as built, or mirrors it onto the right half (portrait on the outer edge, text
        /// reading towards the middle) for the AI's or Player 2's pick.
        /// </summary>
        void MirrorPick(bool right)
        {
            m_PickOnRight = right;
            foreach (var r in m_PickRects)
            {
                if (r.rect == null) continue;
                if (!right)
                {
                    r.rect.anchorMin = r.min;
                    r.rect.anchorMax = r.max;
                    r.rect.pivot = r.pivot;
                    r.rect.offsetMin = r.offsetMin;
                    r.rect.offsetMax = r.offsetMax;
                    continue;
                }
                r.rect.anchorMin = new Vector2(1f - r.max.x, r.min.y);
                r.rect.anchorMax = new Vector2(1f - r.min.x, r.max.y);
                r.rect.pivot = new Vector2(1f - r.pivot.x, r.pivot.y);
                r.rect.offsetMin = new Vector2(-r.offsetMax.x, r.offsetMin.y);
                r.rect.offsetMax = new Vector2(-r.offsetMin.x, r.offsetMax.y);
            }
            foreach (var t in m_PickTexts)
                if (t.text != null) t.text.alignment = right ? MirrorAlignment(t.alignment) : t.alignment;
            foreach (var l in m_PickLayouts)
                if (l.layout != null) l.layout.childAlignment = right ? MirrorAnchor(l.anchor) : l.anchor;
        }

        static TextAlignmentOptions MirrorAlignment(TextAlignmentOptions alignment)
        {
            // TMP packs the horizontal part in the low byte: Left 0x1, Right 0x4 (Center, Justified... stay).
            int value = (int)alignment;
            int horizontal = value & 0xFF;
            if (horizontal == 0x1) horizontal = 0x4;
            else if (horizontal == 0x4) horizontal = 0x1;
            return (TextAlignmentOptions)((value & ~0xFF) | horizontal);
        }

        static TextAnchor MirrorAnchor(TextAnchor anchor)
        {
            switch (anchor)
            {
                case TextAnchor.UpperLeft: return TextAnchor.UpperRight;
                case TextAnchor.UpperRight: return TextAnchor.UpperLeft;
                case TextAnchor.MiddleLeft: return TextAnchor.MiddleRight;
                case TextAnchor.MiddleRight: return TextAnchor.MiddleLeft;
                case TextAnchor.LowerLeft: return TextAnchor.LowerRight;
                case TextAnchor.LowerRight: return TextAnchor.LowerLeft;
                default: return anchor;
            }
        }

        /// <summary>The AI's or Player 2's pick: the details move to the right, and the streamer picked first waits on the left.</summary>
        bool PickingTheOtherSide => m_Mode == StreamerSelectMode.Opponent;

        void ApplyLineup()
        {
            EnsureLineup();
            if (m_Lineup == null) return;
            MirrorPick(PickingTheOtherSide);
            RefreshLineup(force: true);
        }

        /// <summary>Fills both sides. Online they follow the players (who joined, who's locked in), so this runs a few times a second.</summary>
        void RefreshLineup(bool force = false)
        {
            if (m_Lineup == null) return;
            if (!force && Time.unscaledTime < m_NextLineupRefresh) return;
            m_NextLineupRefresh = Time.unscaledTime + 0.2f;

            if (PickingTheOtherSide)
            {
                m_Lineup.Set(false, new[] { FirstPickFigure() });
                m_Lineup.Set(true, null);
            }
            else
            {
                m_Lineup.Set(false, null);
                m_Lineup.Set(true, OpponentFigures());
            }
            var partner = PartnerFigure();
            m_Lineup.SetPartner(partner, Loc.Get("select.taken"));
        }

        /// <summary>The streamer picked first (yours in Versus, Player 1's on the couch), shown on the left while the other is picked.</summary>
        SelectLineup.Figure FirstPickFigure()
        {
            bool random = PlayerPick == StreamerCatalog.RandomPick;
            var type = random ? StreamerType.None : (StreamerType)PlayerPick;
            string streamer = random ? Loc.Get("streamer.Random.name") : StreamerVisuals.Name(type);
            string name = Couch
                ? Loc.Get("couch.player_streamer", "player", Loc.Get("couch.player", "number", 1), "streamer", streamer)
                : Loc.Get("select.you", "streamer", streamer);
            string sub = Loc.Get(Couch ? "select.couch_p1_sub" : "select.you_sub");
            var colour = random ? UIPalette.Purple : StreamerVisuals.Color(type);
            return SelectLineup.Figure.Make(name, sub, random ? null : StreamerVisuals.Portrait(type),
                random ? "?" : StreamerVisuals.Initials(type), colour, random ? UIPalette.Text : colour);
        }

        /// <summary>
        /// Who you're up against: The Algorithm alone or together (Puzzles, Endless, Free Play, Co-Op Endless) and in Versus
        /// before you pick its streamer; Player 2 on the couch; online, the rivals in a column (their streamers stay hidden
        /// until the match starts), or the old "challenger approaching" card while nobody else is there.
        /// </summary>
        List<SelectLineup.Figure> OpponentFigures()
        {
            var figures = new List<SelectLineup.Figure>();
            if (Couch && m_Mode == StreamerSelectMode.VersusAi)
            {
                var p2 = SelectLineup.Figure.Make(Loc.Get("couch.player", "number", 2), Loc.Get("select.couch_p2_sub"), null, "2",
                    UIPalette.PlayerColor(1), UIPalette.PlayerColor(1));
                figures.Add(p2);
                return figures;
            }

            var net = Net;
            bool online = m_Mode == StreamerSelectMode.MatchPick || m_Mode == StreamerSelectMode.Multiplayer || m_Mode == StreamerSelectMode.Lobby;
            bool coop = online && net != null && net.Settings.Mode == Networking.MatchMode.CoopEndless;
            if (!online || coop)
            {
                figures.Add(AlgorithmFigure(m_Mode == StreamerSelectMode.VersusAi ? "select.opponent_versus_sub" : "select.opponent_algorithm_sub"));
                return figures;
            }

            if (net != null && net.IsSpawned)
            {
                foreach (var rival in net.PickRivals(net.LocalClientId))
                {
                    if (figures.Count >= SelectLineup.MaxGroup) break;
                    var colour = UIPalette.PlayerColor(rival.ColorIndex);
                    string status = Loc.Get(rival.StreamerLocked ? "select.you_sub" : "select.choosing");
                    figures.Add(SelectLineup.Figure.Make(rival.DisplayName, status, null, "?", colour, colour));
                }
            }
            if (figures.Count == 0)
                figures.Add(SelectLineup.Figure.Make(Loc.Get("select.opponent_unknown"), Loc.Get("select.opponent_unknown_sub"), null, "?",
                    UIPalette.TextDim, UIPalette.Text));
            return figures;
        }

        static SelectLineup.Figure AlgorithmFigure(string subKey)
        {
            var db = GameDatabase.Instance;
            var figure = SelectLineup.Figure.Make(Loc.Get("select.opponent_algorithm"), Loc.Get(subKey), db != null ? db.algorithmPortrait : null, "A",
                UIPalette.Gold, UIPalette.Text);
            figure.InitialsColour = UIPalette.Night;
            return figure;
        }

        /// <summary>Team modes: the teammate, with their streamer once they've locked one in (null without a teammate).</summary>
        SelectLineup.Figure? PartnerFigure()
        {
            var net = Net;
            bool online = m_Mode == StreamerSelectMode.MatchPick || m_Mode == StreamerSelectMode.Multiplayer || m_Mode == StreamerSelectMode.Lobby;
            if (!online || net == null || !net.IsSpawned || !net.IsTeamMode) return null;
            var mates = net.PickTeammates(net.LocalClientId);
            if (mates.Count == 0) return null;
            var mate = mates[0];
            var colour = UIPalette.PlayerColor(mate.ColorIndex);
            var streamer = (StreamerType)mate.Streamer;
            bool shown = mate.StreamerLocked && mate.Streamer != StreamerCatalog.RandomPick && streamer != StreamerType.None && StreamerCatalog.IsValid(streamer);
            if (!shown)
            {
                string status = Loc.Get(mate.StreamerLocked ? "select.you_sub" : "select.choosing");
                return SelectLineup.Figure.Make(mate.DisplayName, status, null, "?", colour, colour);
            }
            var figure = SelectLineup.Figure.Make(mate.DisplayName, GuestVisuals.Colored(StreamerVisuals.Name(streamer), StreamerVisuals.Color(streamer)),
                StreamerVisuals.Portrait(streamer), StreamerVisuals.Initials(streamer), StreamerVisuals.Color(streamer), colour);
            return figure;
        }

        void Highlight(int index, bool feedback)
        {
            if (m_Locked || index < 0 || index >= m_Tiles.Count) return;
            bool changed = index != m_Index;
            m_Index = index;
            for (int i = 0; i < m_Tiles.Count; i++) m_Tiles[i].SetSelected(i == m_Index);
            ShowPick(m_Tiles[m_Index].Pick);
            if (feedback && changed)
            {
                AudioService.Play(Sfx.Hover);
                Fx.Play(FxCue.CardHover, m_Tiles[m_Index].animRoot != null ? m_Tiles[m_Index].animRoot : (RectTransform)m_Tiles[m_Index].transform);
                Fx.Play(FxCue.CounterPunch, p1Root);
            }
        }

        void ShowPick(byte pick)
        {
            bool random = pick == StreamerCatalog.RandomPick;
            var type = random ? StreamerType.None : (StreamerType)pick;
            var sprite = random ? null : StreamerVisuals.Portrait(type);

            if (p1Portrait != null)
            {
                p1Portrait.enabled = sprite != null;
                p1Portrait.sprite = sprite;
            }
            if (p1Placeholder != null)
            {
                p1Placeholder.gameObject.SetActive(sprite == null);
                p1Placeholder.color = random ? UIPalette.Purple : StreamerVisuals.Color(type);
            }
            if (p1Initials != null) p1Initials.text = random ? "?" : StreamerVisuals.Initials(type);

            if (pick != m_QuotePick)
            {
                m_QuotePick = pick;
                m_LastQuotes.TryGetValue(pick, out var previous);
                m_Quote = random ? null : StreamerVisuals.PickQuote(type, previous);
                if (m_Quote != null) m_LastQuotes[pick] = m_Quote;
            }

            if (random)
            {
                Set(p1Name, Loc.Get("streamer.Random.name"));
                Set(p1Title, Loc.Get("streamer.Random.title"));
                Set(p1Kind, string.Empty);
                Set(p1Power, string.Empty);
                Set(p1Description, Loc.Get("streamer.Random.desc"));
                Set(p1Cost, string.Empty);
                Set(p1Quote, string.Empty);
            }
            else
            {
                Set(p1Name, GuestVisuals.Colored(StreamerVisuals.Name(type), StreamerVisuals.Color(type)));
                Set(p1Title, Loc.Get($"streamer.{type}.title"));
                Set(p1Kind, StreamerVisuals.KindLabel(type));
                Set(p1Power, type == StreamerType.None ? string.Empty : Loc.Get("select.power") + ": " + StreamerVisuals.PowerName(type));
                Set(p1Description, StreamerVisuals.PowerDescription(type));
                Set(p1Cost, StreamerVisuals.CostRules(type));
                string quote = StreamerVisuals.QuoteText(type, m_Quote);
                Set(p1Quote, quote.Length > 0 ? $"<i>\"{quote}\"</i>" : string.Empty);
            }

            // Rival powers need a rival: none in a solo season, and none in co-op (both players are one team).
            bool noRival = m_Mode == StreamerSelectMode.SinglePlayer ||
                           (m_Mode == StreamerSelectMode.MatchPick && Net != null && Net.Settings.Mode == Networking.MatchMode.CoopEndless);
            bool rivalWarning = !random && noRival && StreamerCatalog.Get(type).NeedsRival;
            string warning = rivalWarning ? Loc.Get("select.rival_warning") : string.Empty;
            // Locked: what unlocks them (the power above still shows, as a teaser).
            if (IsLockedPick(pick)) warning = Loc.Get("select.locked_requirement", "requirement", Unlocks.RequirementText(type, SinglePlayerLocks));
            else if (IsTakenPick(pick)) warning = Loc.Get("select.taken_by", "player", Net != null ? Net.TeammateName(Net.LocalClientId) ?? string.Empty : string.Empty);
            Set(p1Warning, warning);
            if (confirmButton != null) confirmButton.interactable = !Unavailable(pick);
        }

        static void Set(TMP_Text label, string text)
        {
            if (label != null) label.text = text;
        }

        void Update()
        {
            if (!IsVisible) return;

            if (m_Mode == StreamerSelectMode.MatchPick)
            {
                UpdateMatchPick();
                return;
            }

            // The decorative fighting-game clock. It never runs out: chat always gets more time.
            m_Timer -= Time.unscaledDeltaTime;
            if (m_Timer < 10f) m_Timer = 99f;
            if (timerLabel != null) timerLabel.text = Mathf.CeilToInt(m_Timer).ToString("00");
            RefreshLineup();

            if (m_Locked || InputHelper.IsTyping || ModalDialog.IsOpen) return;
            if (InputHelper.MenuPressed(HotKey.Left)) Move(-1, 0);
            else if (InputHelper.MenuPressed(HotKey.Right)) Move(1, 0);
            else if (InputHelper.MenuPressed(HotKey.Up)) Move(0, -1);
            else if (InputHelper.MenuPressed(HotKey.Down)) Move(0, 1);
            else if (InputHelper.MenuPressed(HotKey.Enter) || InputHelper.MenuPressed(HotKey.Space)) Confirm();
            else if (InputHelper.MenuPressed(HotKey.Escape)) Back();
        }

        static Networking.DeckPartyNetSession Net => Networking.DeckPartyNetSession.Instance;

        /// <summary>Team modes: this player picks the team's streamer (their teammate waits).</summary>
        bool TeamPick => Net != null && Net.IsTeamMode;

        void HookPick(bool on)
        {
            var net = Net;
            if (on == m_PickHooked || (on && net == null)) return;
            m_PickHooked = on;
            if (net == null) return;
            if (on) net.StreamerPickTaken += OnPickTaken;
            else net.StreamerPickTaken -= OnPickTaken;
        }

        protected override void OnHide() => HookPick(false);

        protected override void OnUnloaded() => HookPick(false);

        /// <summary>
        /// Team modes: your teammate's locked-in streamer shows as taken. If they lock in the one you're on, the details
        /// say so and Confirm stays off until you move.
        /// </summary>
        void RefreshTaken(Networking.DeckPartyNetSession net)
        {
            var taken = net.IsTeamMode ? net.TeammateLockedStreamer(net.LocalClientId) : StreamerType.None;
            if (taken == m_Taken) return;
            m_Taken = taken;
            foreach (var tile in m_Tiles) tile.SetTaken(IsTakenPick(tile.Pick));
            if (!m_Locked && m_Index >= 0 && m_Index < m_Tiles.Count) ShowPick(m_Tiles[m_Index].Pick);
        }

        /// <summary>The host turned your pick down: your teammate locked that streamer in first. Pick again.</summary>
        void OnPickTaken(StreamerType streamer)
        {
            if (!IsVisible || m_Mode != StreamerSelectMode.MatchPick) return;
            StopAllCoroutines();
            if (flash != null) flash.gameObject.SetActive(false);
            if (announcerLabel != null) announcerLabel.gameObject.SetActive(false);
            m_Locked = false;
            m_OnConfirmed = m_MatchConfirm;
            m_Taken = StreamerType.None;
            if (Net != null) RefreshTaken(Net);
            if (m_Taken == StreamerType.None) m_Taken = streamer;
            foreach (var tile in m_Tiles) tile.SetTaken(IsTakenPick(tile.Pick));
            if (hintLabel != null) hintLabel.text = Loc.Get("select.hint_match");
            if (m_Index >= 0 && m_Index < m_Tiles.Count) ShowPick(m_Tiles[m_Index].Pick);
            AudioService.Play(Sfx.Error);
            Fx.Play(FxCue.CounterPunch, p1Root);
        }

        /// <summary>
        /// Multiplayer pick: the clock is the real pick timer (anyone not locked in when it runs out plays a random streamer);
        /// once you've locked in, the hint says how many players are still choosing. If the pick is called off (someone
        /// left), back to the lobby.
        /// </summary>
        void UpdateMatchPick()
        {
            var net = Net;
            if (net == null || !net.IsSpawned || net.Phase == Networking.MatchPhase.Lobby)
            {
                if (!m_Locked) Back();
                else if (m_OnBack != null) m_OnBack();
                m_OnBack = null;
                return;
            }
            if (timerLabel != null) timerLabel.text = Mathf.CeilToInt(net.PickSecondsLeft).ToString("00");
            RefreshTaken(net);
            RefreshLineup();
            if (m_Locked)
            {
                if (hintLabel != null) hintLabel.text = Loc.Get("select.waiting_players", "count", net.PlayersStillPicking);
                return;
            }
            if (InputHelper.IsTyping || ModalDialog.IsOpen) return;
            if (InputHelper.MenuPressed(HotKey.Left)) Move(-1, 0);
            else if (InputHelper.MenuPressed(HotKey.Right)) Move(1, 0);
            else if (InputHelper.MenuPressed(HotKey.Up)) Move(0, -1);
            else if (InputHelper.MenuPressed(HotKey.Down)) Move(0, 1);
            else if (InputHelper.MenuPressed(HotKey.Enter) || InputHelper.MenuPressed(HotKey.Space)) Confirm();
            // No Esc: the match is starting.
        }

        void Move(int dx, int dy)
        {
            int count = m_Tiles.Count;
            int index = m_Index;
            if (dx != 0) index = (index + dx + count) % count;
            if (dy != 0)
            {
                index += dy * GridColumns;
                if (index < 0 || index >= count) index = m_Index;
            }
            Highlight(index, true);
        }

        void Confirm()
        {
            if (m_Locked || m_Tiles.Count == 0) return;
            byte pick = m_Tiles[m_Index].Pick;
            if (Unavailable(pick))
            {
                // Locked (or your teammate's): the details say why instead.
                AudioService.Play(Sfx.Error);
                Fx.Play(FxCue.CounterPunch, p1Root);
                return;
            }
            if (pick == StreamerCatalog.RandomPick)
            {
                // Random only lands on streamers you've unlocked.
                var pool = Unlocks.UnlockedRoster(SinglePlayerLocks);
                // Team modes: never your teammate's streamer.
                if (m_Taken != StreamerType.None) pool.Remove(m_Taken);
                pick = pool.Count > 0 ? (byte)pool[UnityEngine.Random.Range(0, pool.Count)] : (byte)StreamerType.None;
                ShowPick(pick);
            }
            // The AI's pick isn't remembered as yours.
            if (m_Mode != StreamerSelectMode.Opponent) AppSettings.LastStreamer = m_Tiles[m_Index].Pick;
            StartCoroutine(ConfirmRoutine(pick));
        }

        IEnumerator ConfirmRoutine(byte pick)
        {
            m_Locked = true;
            var type = (StreamerType)pick;
            AudioService.Play(Sfx.StarArrive);
            Fx.Play(FxCue.SelectConfirm, p1Root);
            Fx.Shake(10f);

            if (flash != null)
            {
                flash.gameObject.SetActive(true);
                flash.color = AppSettings.ReduceFlashing ? Color.white.WithAlpha(0.15f) : Color.white.WithAlpha(0.7f);
                StartCoroutine(FadeFlash());
            }
            if (announcerLabel != null)
            {
                announcerLabel.gameObject.SetActive(true);
                announcerLabel.text = type == StreamerType.None ? Loc.Get("select.confirm") : Loc.Get("select.announce", "streamer", StreamerVisuals.Name(type));
                announcerLabel.color = type == StreamerType.None ? UIPalette.Text : StreamerVisuals.Color(type);
                UITween.PopIn(this, announcerLabel.transform, 0.3f, 0f, 1.6f);
            }

            yield return new WaitForSecondsRealtime(1.1f * AppSettings.AnimationTimeScale);
            var callback = m_OnConfirmed;
            m_OnConfirmed = null;
            callback?.Invoke(pick);
        }

        IEnumerator FadeFlash()
        {
            float start = flash.color.a;
            for (float t = 0f; t < 0.35f; t += Time.unscaledDeltaTime)
            {
                flash.color = flash.color.WithAlpha(Mathf.Lerp(start, 0f, t / 0.35f));
                yield return null;
            }
            flash.gameObject.SetActive(false);
        }

        void Back()
        {
            if (m_Locked) return;
            // The multiplayer pick has no way back while it's on (the match is starting).
            if (m_Mode == StreamerSelectMode.MatchPick && Net != null && Net.PickingStreamers) return;
            var callback = m_OnBack;
            m_OnBack = null;
            if (callback != null) callback();
            else m_Menu.ShowMain();
        }
    }
}
