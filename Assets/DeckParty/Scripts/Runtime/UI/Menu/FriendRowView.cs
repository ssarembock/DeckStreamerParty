using System;
using DeckParty.Platforms;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DeckParty.UI
{
    /// <summary>A friend in the lobby's Invite Friends panel: avatar, name, status and an Invite button.</summary>
    public sealed class FriendRowView : MonoBehaviour
    {
        [SerializeField] internal RawImage avatar;
        [Tooltip("Shown while the avatar downloads (or for friends without one).")]
        [SerializeField] internal Image avatarPlaceholder;
        [SerializeField] internal TMP_Text nameLabel;
        [SerializeField] internal TMP_Text statusLabel;
        [SerializeField] internal Button inviteButton;
        [SerializeField] internal TMP_Text inviteLabel;

        public string FriendId { get; private set; }
        public string FriendName { get; private set; }
        /// <summary>Invited a moment ago: the button counts down to Invite Again.</summary>
        public bool IsCountingDown { get; private set; }
        public event Action<FriendRowView> InviteClicked;

        void Awake()
        {
            if (inviteButton != null) inviteButton.onClick.AddListener(() => InviteClicked?.Invoke(this));
        }

        /// <param name="invited">Invited to this lobby already.</param>
        /// <param name="resendIn">Seconds before they can be invited again (2026-12-05; 0 = Invite Again now).</param>
        public void Set(PlatformFriend friend, bool invited, int resendIn, Texture avatarTexture)
        {
            FriendId = friend.Id;
            FriendName = friend.Name;
            nameLabel.text = friend.Name;
            statusLabel.text = StatusText(friend);
            SetAvatar(avatarTexture);

            IsCountingDown = !friend.InYourLobby && invited && resendIn > 0;
            inviteButton.interactable = !friend.InYourLobby && !IsCountingDown;
            inviteLabel.text = friend.InYourLobby ? Loc.Get("platform.in_lobby")
                : IsCountingDown ? Loc.Get("platform.invited_wait", "seconds", resendIn)
                : invited ? Loc.Get("platform.invite_again")
                : Loc.Get("platform.invite");
        }

        public void SetAvatar(Texture texture)
        {
            if (avatar != null)
            {
                avatar.texture = texture;
                avatar.enabled = texture != null;
            }
            if (avatarPlaceholder != null) avatarPlaceholder.enabled = texture == null;
        }

        static string StatusText(PlatformFriend friend)
        {
            switch (friend.Status)
            {
                case PlatformFriendStatus.InThisGame: return $"<color=#6BE38B>{Loc.Get("platform.status_in_game")}</color>";
                case PlatformFriendStatus.Away: return $"<color=#FFC94A>{Loc.Get("platform.status_away")}</color>";
                case PlatformFriendStatus.Busy: return $"<color=#FF9A3D>{Loc.Get("platform.status_busy")}</color>";
                case PlatformFriendStatus.Offline: return $"<color=#8E84A8>{Loc.Get("platform.status_offline")}</color>";
                default: return $"<color=#3DDBD9>{Loc.Get("platform.status_online")}</color>";
            }
        }
    }
}
