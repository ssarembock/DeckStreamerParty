using System;
using System.Collections.Generic;
using DeckParty.Platforms;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>
    /// The lobby's Invite Friends panel (online platforms only): your online friends, playing this game first, each with
    /// an Invite button, a name filter, and a button for the platform's own invite dialog (the Steam overlay). Works in
    /// the Editor too, where the Steam overlay doesn't show. On Epic the platform button opens the Epic overlay's friends list.
    /// </summary>
    public sealed class FriendsInviteView : MonoBehaviour
    {
        [SerializeField] internal GameObject root;
        [SerializeField] internal TMP_Text statusLabel;
        [SerializeField] internal TMP_InputField searchInput;
        [SerializeField] internal RectTransform list;
        [Tooltip("An inactive row under the list, copied for each friend.")]
        [SerializeField] internal FriendRowView rowTemplate;
        [SerializeField] internal Button overlayButton;
        [SerializeField] internal TMP_Text overlayLabel;
        [SerializeField] internal Button closeButton;

        /// <summary>
        /// Seconds before a friend can be invited again (2026-12-05): a missed invite can be sent once more, but not spammed.
        /// The row counts down ("Invited 12") and then says Invite Again.
        /// </summary>
        public const float ResendSeconds = 20f;

        readonly List<FriendRowView> m_Rows = new List<FriendRowView>();
        /// <summary>Friends invited to the current lobby, with when (unscaled time); cleared when the lobby changes.</summary>
        readonly Dictionary<string, float> m_Invited = new Dictionary<string, float>();
        string m_InvitedLobby;
        IOnlinePlatform m_Platform;
        /// <summary>The countdown second last drawn (rows are re-drawn once a second while one is counting down).</summary>
        int m_LastTick = -1;

        public bool IsOpen => root != null && root.activeSelf;

        void Awake()
        {
            if (rowTemplate != null) rowTemplate.gameObject.SetActive(false);
            if (root != null) root.SetActive(false);
            closeButton.onClick.AddListener(Close);
            overlayButton.onClick.AddListener(OpenOverlay);
            if (searchInput != null) searchInput.onValueChanged.AddListener(_ => Refresh());
        }

        void OnDestroy() => Unsubscribe();

        public void Open()
        {
            m_Platform = OnlinePlatforms.Current;
            if (m_Platform == null) return;

            if (m_InvitedLobby != m_Platform.CurrentLobbyId)
            {
                m_InvitedLobby = m_Platform.CurrentLobbyId;
                m_Invited.Clear();
            }

            root.SetActive(true);
            if (searchInput != null) searchInput.text = string.Empty;
            if (overlayLabel != null) overlayLabel.text = Loc.Get("platform.open_overlay", "platform", m_Platform.DisplayName);
            overlayButton.gameObject.SetActive((m_Platform.Features & PlatformFeatures.InviteOverlay) != 0);
            m_Platform.FriendsChanged += Refresh;
            m_Platform.AvatarLoaded += OnAvatarLoaded;
            Refresh();
        }

        public void Close()
        {
            Unsubscribe();
            if (root != null) root.SetActive(false);
        }

        void Unsubscribe()
        {
            if (m_Platform == null) return;
            m_Platform.FriendsChanged -= Refresh;
            m_Platform.AvatarLoaded -= OnAvatarLoaded;
            m_Platform = null;
        }

        void Refresh()
        {
            if (m_Platform == null || !IsOpen) return;
            var friends = m_Platform.GetFriends();
            string filter = searchInput != null ? searchInput.text.Trim() : string.Empty;

            int offline = 0;
            var shown = new List<PlatformFriend>();
            foreach (var friend in friends)
            {
                if (friend.Status == PlatformFriendStatus.Offline)
                {
                    offline++;
                    continue;
                }
                if (filter.Length > 0 && (friend.Name ?? string.Empty).IndexOf(filter, StringComparison.OrdinalIgnoreCase) < 0) continue;
                shown.Add(friend);
            }
            // Playing this game first, then online, then away / busy; alphabetical within each.
            shown.Sort((a, b) =>
            {
                int rankA = Rank(a.Status), rankB = Rank(b.Status);
                return rankA != rankB ? rankA.CompareTo(rankB) : string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
            });

            for (int i = 0; i < shown.Count; i++)
            {
                if (i >= m_Rows.Count)
                {
                    var row = Instantiate(rowTemplate, list);
                    row.InviteClicked += Invite;
                    m_Rows.Add(row);
                }
                var f = shown[i];
                m_Rows[i].gameObject.SetActive(true);
                m_Rows[i].Set(f, m_Invited.ContainsKey(f.Id), ResendWait(f.Id), m_Platform.GetAvatar(f.Id));
            }
            for (int i = shown.Count; i < m_Rows.Count; i++) m_Rows[i].gameObject.SetActive(false);

            int online = friends.Count - offline;
            statusLabel.text = online == 0
                ? Loc.Get("platform.no_friends_online")
                : Loc.Get("platform.friends_count", "online", online, "offline", offline);
        }

        static int Rank(PlatformFriendStatus status)
        {
            switch (status)
            {
                case PlatformFriendStatus.InThisGame: return 0;
                case PlatformFriendStatus.Online: return 1;
                default: return 2;
            }
        }

        /// <summary>Whole seconds before this friend can be invited again (0 = now, never invited included).</summary>
        int ResendWait(string friendId)
        {
            if (string.IsNullOrEmpty(friendId) || !m_Invited.TryGetValue(friendId, out float sentAt)) return 0;
            return Mathf.Max(0, Mathf.CeilToInt(sentAt + ResendSeconds - Time.unscaledTime));
        }

        /// <summary>The rows' countdowns, once a second while one is running.</summary>
        void Update()
        {
            if (!IsOpen || m_Platform == null || m_Invited.Count == 0) return;
            int tick = Mathf.FloorToInt(Time.unscaledTime);
            if (tick == m_LastTick) return;
            m_LastTick = tick;
            bool counting = false;
            foreach (var row in m_Rows)
                if (row.gameObject.activeSelf && row.IsCountingDown)
                {
                    counting = true;
                    break;
                }
            if (counting) Refresh();
        }

        void Invite(FriendRowView row)
        {
            if (m_Platform == null) return;
            // Still counting down (the button is off, but a pad or a double click can get here).
            if (ResendWait(row.FriendId) > 0) return;
            bool again = m_Invited.ContainsKey(row.FriendId);
            if (m_Platform.InviteToLobby(row.FriendId))
            {
                m_Invited[row.FriendId] = Time.unscaledTime;
                ToastView.Show(Loc.Get(again ? "platform.invite_resent" : "platform.invite_sent", "name", row.FriendName), ToastKind.Success);
            }
            else
            {
                ToastView.Show(Loc.Get("platform.invite_failed", "name", row.FriendName), ToastKind.Warning);
            }
            Refresh();
        }

        void OnAvatarLoaded(string id)
        {
            if (m_Platform == null) return;
            foreach (var row in m_Rows)
                if (row.gameObject.activeSelf && row.FriendId == id) row.SetAvatar(m_Platform.GetAvatar(id));
        }

        void OpenOverlay()
        {
            if (m_Platform == null) return;
            if (!m_Platform.OpenInviteOverlay())
                ToastView.Show(Loc.Get("platform.overlay_off", "platform", m_Platform.DisplayName), ToastKind.Warning);
        }
    }
}
