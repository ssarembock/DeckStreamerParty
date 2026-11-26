using System.Collections.Generic;
using DeckParty.Networking;
using DeckParty.Platforms;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// Host or join a game. With an online platform running (Steam, Epic), the platform card replaces the join-code card:
    /// host a lobby (friends only, public or invite only), Quick Match, Find Games, or join any lobby by its code (every
    /// online lobby has one, whatever platform made it). Otherwise online play uses Unity Relay join codes. The one card sits
    /// in the middle of the screen: the Direct IP / LAN card was removed on 2026-11-21. While Epic is still signing in, the
    /// platform card says so.
    /// </summary>
    public sealed class MultiplayerScreen : UIScreen
    {
        [SerializeField] internal TMP_InputField nameInput;
        [SerializeField] internal Button hostOnlineButton;
        [SerializeField] internal TMP_InputField codeInput;
        [SerializeField] internal Button joinOnlineButton;
        [SerializeField] internal TMP_Text onlineNote;
        [SerializeField] internal TMP_Text statusLabel;
        [SerializeField] internal Button backButton;

        [Header("Online platform (Steam)")]
        [Tooltip("The name row: hidden when players are named after their Steam name.")]
        [SerializeField] internal GameObject nameRow;
        [Tooltip("The Unity Relay join-code card (hidden while a platform runs multiplayer).")]
        [SerializeField] internal GameObject onlineCard;
        [Tooltip("Scenes built before 2026-11-21 only: the Direct IP / LAN card (always hidden now; the join-code card takes the middle).")]
        [SerializeField] internal GameObject lanCard;
        [SerializeField] internal GameObject platformCard;
        [SerializeField] internal TMP_Text platformTitle;
        [SerializeField] internal TMP_Text platformNote;
        [SerializeField] internal OptionSelector visibilitySelector;
        [SerializeField] internal Button hostPlatformButton;
        [SerializeField] internal Button quickMatchButton;
        [SerializeField] internal Button findGamesButton;
        [SerializeField] internal LobbyBrowserView lobbyBrowser;

        [Header("Join codes on the platform card (2026-11-18)")]
        [Tooltip("Join any lobby by its code (Unity Relay), from any platform. Optional in scenes built before 2026-11-18.")]
        [SerializeField] internal GameObject platformCodeRow;
        [SerializeField] internal TMP_InputField platformCodeInput;
        [SerializeField] internal Button platformJoinCodeButton;

        static readonly LobbyVisibility[] s_Visibilities = { LobbyVisibility.FriendsOnly, LobbyVisibility.Public, LobbyVisibility.InviteOnly };

        /// <summary>Width of the one card on screen (the join-code card, or the Steam / Epic card in its place).</summary>
        public const float CardWidth = 1100f;

        MainMenuController m_Menu;
        bool m_Busy;

        public void Init(MainMenuController menu) => m_Menu = menu;

        /// <summary>
        /// The join-code card and the platform card share the middle of the screen (2026-11-21: the LAN card that sat on the
        /// right is gone). Scenes built before had them on the left half: this centres and widens them.
        /// </summary>
        void CenterCards()
        {
            if (lanCard != null) lanCard.SetActive(false);
            foreach (var card in new[] { onlineCard, platformCard })
            {
                if (card == null) continue;
                var rect = (RectTransform)card.transform;
                rect.anchoredPosition = new Vector2(0f, rect.anchoredPosition.y);
                if (rect.sizeDelta.x < CardWidth) rect.sizeDelta = new Vector2(CardWidth, rect.sizeDelta.y);
            }
        }

        void Awake()
        {
            hostOnlineButton.onClick.AddListener(HostOnline);
            joinOnlineButton.onClick.AddListener(JoinOnline);
            backButton.onClick.AddListener(Back);
            CenterCards();
            nameInput.onEndEdit.AddListener(value => AppSettings.PlayerName = value);
            codeInput.onSubmit.AddListener(_ => JoinOnline());

            if (hostPlatformButton != null) hostPlatformButton.onClick.AddListener(HostPlatform);
            if (quickMatchButton != null) quickMatchButton.onClick.AddListener(QuickMatch);
            if (findGamesButton != null) findGamesButton.onClick.AddListener(() => lobbyBrowser?.Open());
            if (lobbyBrowser != null) lobbyBrowser.JoinRequested += JoinPlatformLobby;
            if (visibilitySelector != null) visibilitySelector.Changed += index => AppSettings.LastLobbyVisibility = (int)VisibilityAt(index);
            if (platformJoinCodeButton != null) platformJoinCodeButton.onClick.AddListener(() => JoinByCode(platformCodeInput));
            if (platformCodeInput != null) platformCodeInput.onSubmit.AddListener(_ => JoinByCode(platformCodeInput));
            Loc.Changed += OnLanguageChanged;
        }

        protected override void OnDestroy()
        {
            Loc.Changed -= OnLanguageChanged;
            base.OnDestroy();
        }

        void OnLanguageChanged()
        {
            if (IsVisible) ApplyPlatform();
        }

        protected override void OnShow()
        {
            nameInput.text = AppSettings.PlayerName;
            codeInput.text = AppSettings.LastJoinCode;
            if (platformCodeInput != null) platformCodeInput.text = AppSettings.LastJoinCode;

            // Steam may have been started since the game launched: try the platform again before drawing.
            OnlinePlatforms.RetryIfNeeded();
            ApplyPlatform();

            DeckPartyNetSession.Spawned += OnSessionSpawned;
            NetworkService.Instance.SessionEnded += OnSessionEnded;
            OnlinePlatforms.StatusChanged += ApplyPlatform;
            SetBusy(NetworkService.Instance.IsBusy, null);
            if (!m_Busy && string.IsNullOrEmpty(statusLabel.text)) SetStatus(null, false);
        }

        protected override void OnHide()
        {
            DeckPartyNetSession.Spawned -= OnSessionSpawned;
            if (NetworkService.HasInstance) NetworkService.Instance.SessionEnded -= OnSessionEnded;
            OnlinePlatforms.StatusChanged -= ApplyPlatform;
            if (lobbyBrowser != null) lobbyBrowser.Close();
        }

        protected override void OnUnloaded() => OnHide();

        /// <summary>Esc: closes Find Games first. Returns true when it did.</summary>
        public bool CloseOverlay()
        {
            if (lobbyBrowser == null || !lobbyBrowser.IsOpen) return false;
            lobbyBrowser.Close();
            return true;
        }

        /// <summary>Shows the platform card (Steam, Epic) or the join-code card, and the notes that go with them.</summary>
        void ApplyPlatform()
        {
            var platform = OnlinePlatforms.Current;
            bool signingIn = OnlinePlatforms.SigningIn && platformCard != null;
            bool blocked = OnlinePlatforms.OnlineBlocked;
            bool usePlatform = (platform != null || signingIn) && platformCard != null;
            var settings = OnlinePlatformSettings.Current;
            // Every online lobby has a Relay join code, so the platform card can join any of them, whoever hosts.
            if (platformCodeRow != null) platformCodeRow.SetActive(usePlatform && NetworkService.RelaySupported);

            if (platformCard != null) platformCard.SetActive(usePlatform || (blocked && platformCard != null));
            if (onlineCard != null) onlineCard.SetActive(!usePlatform && !blocked);
            // No Direct IP / LAN card any more (2026-11-21): scenes built before keep theirs hidden.
            if (lanCard != null) lanCard.SetActive(false);
            if (nameRow != null) nameRow.SetActive(!(usePlatform && OnlinePlatforms.UsePlatformNames));

            if (usePlatform && platform == null)
            {
                // Epic is still signing the player in (maybe in a browser window): say so; join codes already work.
                string name = OnlinePlatforms.Pending != null ? OnlinePlatforms.Pending.DisplayName : OnlinePlatforms.DisplayName(OnlinePlatforms.Selected);
                if (platformTitle != null) platformTitle.text = Loc.Get("mp.platform_header", "platform", name);
                if (platformNote != null) platformNote.text = Loc.Get("platform.signing_in", "platform", name);
                if (quickMatchButton != null) quickMatchButton.gameObject.SetActive(false);
                if (findGamesButton != null) findGamesButton.gameObject.SetActive(false);
                if (hostPlatformButton != null) hostPlatformButton.gameObject.SetActive(false);
                if (visibilitySelector != null) visibilitySelector.gameObject.SetActive(false);
            }
            else if (usePlatform)
            {
                bool lobbies = (platform.Features & PlatformFeatures.Lobbies) != 0;
                if (platformTitle != null) platformTitle.text = Loc.Get("mp.platform_header", "platform", platform.DisplayName);
                if (platformNote != null)
                    platformNote.text = Loc.Get(NetworkService.RelaySupported && settings.crossPlatformCodes ? "mp.platform_note_codes" : "mp.platform_note",
                        "name", $"<color=#3DDBD9>{platform.LocalUser.Name}</color>", "platform", platform.DisplayName);
                if (quickMatchButton != null) quickMatchButton.gameObject.SetActive((platform.Features & PlatformFeatures.QuickMatch) != 0);
                if (findGamesButton != null) findGamesButton.gameObject.SetActive((platform.Features & PlatformFeatures.LobbySearch) != 0);
                if (hostPlatformButton != null) hostPlatformButton.gameObject.SetActive(lobbies);
                FillVisibility();
            }
            else if (blocked)
            {
                // The project says "this platform only" and it isn't running: say why, offer nothing online.
                if (platformTitle != null) platformTitle.text = Loc.Get("mp.platform_header", "platform", OnlinePlatforms.DisplayName(OnlinePlatforms.Selected));
                if (platformNote != null) platformNote.text = $"<color=#FF9A3D>{Loc.Error(OnlinePlatforms.Problem)}</color>";
                if (quickMatchButton != null) quickMatchButton.gameObject.SetActive(false);
                if (findGamesButton != null) findGamesButton.gameObject.SetActive(false);
                if (hostPlatformButton != null) hostPlatformButton.gameObject.SetActive(false);
                if (visibilitySelector != null) visibilitySelector.gameObject.SetActive(false);
            }

            if (!usePlatform && !blocked)
            {
                string note = NetworkService.RelaySupported ? Loc.Get("mp.online_note") : $"<color=#FF9A3D>{Loc.Get("net.no_services")}</color>";
                // A platform was selected but couldn't start: say so above the join-code fallback.
                if (OnlinePlatforms.Selected != OnlinePlatformKind.Default && !string.IsNullOrEmpty(OnlinePlatforms.Problem))
                    note = $"<color=#FF9A3D>{Loc.Error(OnlinePlatforms.Problem)}</color>\n" + note;
                onlineNote.text = note;
            }
            SetBusy(m_Busy, null);
        }

        void FillVisibility()
        {
            if (visibilitySelector == null) return;
            visibilitySelector.gameObject.SetActive(true);
            visibilitySelector.SetTitle(Loc.Get("mp.visibility"));
            var labels = new List<string>();
            foreach (var visibility in s_Visibilities) labels.Add(VisibilityLabel(visibility));
            int saved = AppSettings.LastLobbyVisibility;
            var current = saved >= 0 ? (LobbyVisibility)saved : OnlinePlatformSettings.Current.DefaultVisibility(OnlinePlatforms.CurrentKind);
            visibilitySelector.SetOptions(labels, IndexOf(current));
        }

        public static string VisibilityLabel(LobbyVisibility visibility)
        {
            switch (visibility)
            {
                case LobbyVisibility.Public: return Loc.Get("platform.visibility_public");
                case LobbyVisibility.InviteOnly: return Loc.Get("platform.visibility_invite");
                default: return Loc.Get("platform.visibility_friends");
            }
        }

        static LobbyVisibility VisibilityAt(int index) => s_Visibilities[Mathf.Clamp(index, 0, s_Visibilities.Length - 1)];

        static int IndexOf(LobbyVisibility visibility)
        {
            for (int i = 0; i < s_Visibilities.Length; i++)
                if (s_Visibilities[i] == visibility) return i;
            return 0;
        }

        public void SetStatus(string message, bool error)
        {
            if (!string.IsNullOrEmpty(message)) message = Loc.Error(message);
            statusLabel.text = string.IsNullOrEmpty(message) ? string.Empty : (error ? $"<color=#FF5A5A>{message}</color>" : message);
        }

        void SetBusy(bool busy, string message)
        {
            m_Busy = busy;
            hostOnlineButton.interactable = !busy && NetworkService.RelaySupported;
            joinOnlineButton.interactable = !busy && NetworkService.RelaySupported;
            bool platform = OnlinePlatforms.Active;
            if (hostPlatformButton != null) hostPlatformButton.interactable = !busy && platform;
            if (quickMatchButton != null) quickMatchButton.interactable = !busy && platform;
            if (findGamesButton != null) findGamesButton.interactable = !busy && platform;
            if (visibilitySelector != null) visibilitySelector.Interactable = !busy && platform;
            if (lobbyBrowser != null) lobbyBrowser.SetInteractable(!busy && platform);
            if (platformJoinCodeButton != null) platformJoinCodeButton.interactable = !busy && NetworkService.RelaySupported;
            if (message != null) SetStatus(message, false);
        }

        string PlayerName()
        {
            AppSettings.PlayerName = nameInput.text;
            return AppSettings.PlayerName;
        }

        // ------------------------------------------------------------------ online platform (Steam, Epic)

        async void HostPlatform()
        {
            if (m_Busy || !OnlinePlatforms.Active) return;
            var visibility = visibilitySelector != null ? VisibilityAt(visibilitySelector.Index) : OnlinePlatformSettings.Current.DefaultVisibility(OnlinePlatforms.CurrentKind);
            AppSettings.LastLobbyVisibility = (int)visibility;
            SetBusy(true, Loc.Get("platform.creating", "platform", OnlinePlatforms.Current.DisplayName));
            var result = await NetworkService.Instance.HostPlatformAsync(PlayerName(), visibility);
            if (this == null) return;
            SetBusy(false, null);
            if (!result.Ok) SetStatus(result.Error, true);
        }

        async void QuickMatch()
        {
            if (m_Busy || !OnlinePlatforms.Active) return;
            SetBusy(true, Loc.Get("platform.quick_matching"));
            var result = await NetworkService.Instance.QuickMatchAsync(PlayerName());
            if (this == null) return;
            if (!result.Ok)
            {
                SetBusy(false, null);
                SetStatus(result.Error, true);
                return;
            }
            // Joined someone's game (waiting for the host) or opened our own (the lobby screen shows right away).
            if (!NetworkService.Instance.IsHost) SetStatus(Loc.Get("platform.connecting"), false);
            else SetBusy(false, null);
        }

        /// <summary>Joins a platform lobby: from Find Games, a pasted lobby id or code, or a friend's invite (the main menu calls this).</summary>
        public async void JoinPlatformLobby(string lobbyId)
        {
            if (m_Busy || string.IsNullOrEmpty(lobbyId)) return;
            // Find Games' "join by id" box takes join codes too.
            if (NetworkService.LooksLikeJoinCode(lobbyId))
            {
                if (lobbyBrowser != null) lobbyBrowser.Close();
                JoinWithCode(lobbyId);
                return;
            }
            if (!OnlinePlatforms.Active)
            {
                SetStatus("platform.offline", true);
                return;
            }
            if (lobbyBrowser != null) lobbyBrowser.Close();
            SetBusy(true, Loc.Get("platform.joining"));
            var result = await NetworkService.Instance.JoinPlatformLobbyAsync(lobbyId, PlayerName());
            if (this == null) return;
            if (!result.Ok)
            {
                SetBusy(false, null);
                SetStatus(result.Error, true);
                return;
            }
            SetStatus(Loc.Get("platform.connecting"), false);
        }

        // ------------------------------------------------------------------ Unity Relay

        async void HostOnline()
        {
            if (m_Busy) return;
            SetBusy(true, Loc.Get("mp.creating"));
            var result = await NetworkService.Instance.HostRelayAsync(PlayerName());
            if (this == null) return;
            SetBusy(false, null);
            if (!result.Ok) SetStatus(result.Error, true);
        }

        void JoinOnline() => JoinByCode(codeInput);

        /// <summary>The code box on either card: any lobby's join code (or, on Steam / Epic, a pasted lobby id).</summary>
        void JoinByCode(TMP_InputField input)
        {
            if (m_Busy || input == null) return;
            JoinWithCode(input.text);
        }

        async void JoinWithCode(string text)
        {
            if (m_Busy) return;
            var code = (text ?? string.Empty).Trim();
            if (NetworkService.LooksLikeJoinCode(code)) code = code.ToUpperInvariant();
            AppSettings.LastJoinCode = code;
            if (codeInput != null) codeInput.text = code;
            if (platformCodeInput != null) platformCodeInput.text = code;
            SetBusy(true, Loc.Get("mp.joining", "code", code));
            var result = await NetworkService.Instance.JoinWithCodeAsync(code, PlayerName());
            if (this == null) return;
            if (!result.Ok)
            {
                SetBusy(false, null);
                SetStatus(result.Error, true);
                return;
            }
            SetStatus(Loc.Get(NetworkService.Instance.Mode == ConnectionMode.Platform ? "platform.connecting" : "mp.connected_relay"), false);
        }

        void OnSessionSpawned(DeckPartyNetSession session)
        {
            SetBusy(false, string.Empty);
            m_Menu.ShowLobby();
        }

        void OnSessionEnded(string reason)
        {
            SetBusy(false, null);
            if (!string.IsNullOrEmpty(reason)) SetStatus(reason, true);
        }

        void Back()
        {
            if (NetworkService.Instance.IsActive) NetworkService.Instance.Leave();
            SetBusy(false, string.Empty);
            m_Menu.BackFromConnect();
        }
    }
}
