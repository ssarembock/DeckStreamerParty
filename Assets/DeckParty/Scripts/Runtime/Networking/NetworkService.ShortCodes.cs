using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
#if DECKPARTY_RELAY
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
#endif

namespace DeckParty.Networking
{
    /// <summary>
    /// Four-character join codes (2026-11-28). Unity Relay's own join codes are six characters and their length can't be
    /// changed, so the host also registers a short code that points at its Relay code: a small public entry in Unity Lobby
    /// (in the same Multiplayer Services package as Relay), found by its indexed short-code field. Players type the short code;
    /// the game looks the Relay code up and joins with it. The full six-character Relay code still works too.
    /// <list type="bullet">
    /// <item>Codes use <see cref="ShortCodeAlphabet"/>: no vowels (so no words), and none of the look-alikes 0/O, 1/I/L.
    /// That leaves 27 characters, about 530,000 codes; a code already in use is never handed out twice.</item>
    /// <item>The host keeps its entry alive with a heartbeat (Unity Lobby hides entries after 30 seconds without one) and
    /// deletes it when the session ends. A host that crashes leaves an entry that disappears from searches within 30 seconds.</item>
    /// <item>Unity Lobby must be switched on for the project in the Unity Cloud dashboard (Multiplayer &gt; Lobby). Without it,
    /// or if it can't be reached, the lobby simply shows the six-character Relay code as before.</item>
    /// </list>
    /// </summary>
    public sealed partial class NetworkService
    {
        /// <summary>Characters in a short join code.</summary>
        public const int ShortCodeLength = 4;

        /// <summary>The characters short codes are made of (no vowels, no 0/O, 1/I/L).</summary>
        public const string ShortCodeAlphabet = "BCDFGHJKMNPQRSTVWXZ23456789";

        const string ShortCodeKey = "dp_short";
        const string RelayCodeKey = "dp_relay";
        const string CodeVersionKey = "dp_ver";
        /// <summary>Seconds between the host's heartbeats (Unity Lobby hides entries after 30 seconds without one).</summary>
        const float ShortCodeHeartbeatSeconds = 15f;
        /// <summary>New codes tried when one is already in use.</summary>
        const int ShortCodeAttempts = 6;
        /// <summary>How long hosting waits for the short code before showing the Relay code instead.</summary>
        const int ShortCodeTimeoutMs = 8000;

        /// <summary>The host's short-code entry in Unity Lobby (null when it has none).</summary>
        string m_ShortCodeEntry;
        float m_NextShortCodeHeartbeat;

        /// <summary>Whether <paramref name="text"/> is a four-character short join code (any case).</summary>
        public static bool LooksLikeShortCode(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            text = text.Trim().ToUpperInvariant();
            if (text.Length != ShortCodeLength) return false;
            foreach (char c in text)
                if (ShortCodeAlphabet.IndexOf(c) < 0) return false;
            return true;
        }

        static string NewShortCode()
        {
            var chars = new char[ShortCodeLength];
            for (int i = 0; i < chars.Length; i++) chars[i] = ShortCodeAlphabet[UnityEngine.Random.Range(0, ShortCodeAlphabet.Length)];
            return new string(chars);
        }

        void Update() => TickShortCode();

        void OnApplicationQuit() => ReleaseShortCode();

        /// <summary>The host's heartbeat for its short code.</summary>
        void TickShortCode()
        {
#if DECKPARTY_RELAY
            if (m_ShortCodeEntry == null || Time.unscaledTime < m_NextShortCodeHeartbeat) return;
            m_NextShortCodeHeartbeat = Time.unscaledTime + ShortCodeHeartbeatSeconds;
            HeartbeatShortCode(m_ShortCodeEntry);
#endif
        }

        /// <summary>The session is over (or a new one starts): the host's short code goes.</summary>
        void ReleaseShortCode()
        {
#if DECKPARTY_RELAY
            string entry = m_ShortCodeEntry;
            m_ShortCodeEntry = null;
            if (entry != null) DeleteShortCode(entry);
#endif
        }

#if DECKPARTY_RELAY
        /// <summary>
        /// Registers a short code for this host's Relay code. Returns it, or null (Unity Lobby isn't set up, can't be reached
        /// or is slow): the lobby then shows the Relay code.
        /// </summary>
        async Task<string> TryRegisterShortCodeAsync(string relayCode)
        {
            ReleaseShortCode();
            if (string.IsNullOrEmpty(relayCode)) return null;
            var registering = RegisterShortCodeAsync(relayCode);
            var finished = await Task.WhenAny(registering, Task.Delay(ShortCodeTimeoutMs));
            if (finished != registering)
            {
                Debug.LogWarning("[DeckParty] The 4-character join code took too long (Unity Lobby). The lobby shows the 6-character Relay code.");
                DeleteWhenDone(registering);
                return null;
            }
            var (code, entry) = await registering;
            if (entry == null) return null;
            // The session ended while the code was being made: it goes at once.
            if (Manager == null || !Manager.IsListening)
            {
                DeleteShortCode(entry);
                return null;
            }
            m_ShortCodeEntry = entry;
            m_NextShortCodeHeartbeat = Time.unscaledTime + ShortCodeHeartbeatSeconds;
            return code;
        }

        static async Task<(string code, string entry)> RegisterShortCodeAsync(string relayCode)
        {
            try
            {
                await EnsureSignedInAsync();
                for (int attempt = 0; attempt < ShortCodeAttempts; attempt++)
                {
                    string code = NewShortCode();
                    // In use by another host right now: try another.
                    if (await FindShortCodeAsync(code) != null) continue;
                    var options = new CreateLobbyOptions
                    {
                        IsPrivate = false,
                        IsLocked = false,
                        Data = new Dictionary<string, DataObject>
                        {
                            [ShortCodeKey] = new DataObject(DataObject.VisibilityOptions.Public, code, DataObject.IndexOptions.S1),
                            [RelayCodeKey] = new DataObject(DataObject.VisibilityOptions.Public, relayCode),
                            [CodeVersionKey] = new DataObject(DataObject.VisibilityOptions.Public, ProtocolVersion),
                        },
                    };
                    // Two places so the entry still counts as having a free seat (searches only list those); nobody joins it.
                    var lobby = await LobbyService.Instance.CreateLobbyAsync("dp-" + code, 2, options);
                    return (code, lobby != null ? lobby.Id : null);
                }
                Debug.LogWarning("[DeckParty] No free 4-character join code found. The lobby shows the 6-character Relay code.");
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[DeckParty] No 4-character join code (Unity Lobby: {e.Message}). The lobby shows the 6-character Relay code; " +
                                 "switch Lobby on in the Unity Cloud dashboard (Multiplayer > Lobby) for short codes.");
            }
            return (null, null);
        }

        /// <summary>The newest live entry with this short code, or null.</summary>
        static async Task<Lobby> FindShortCodeAsync(string code)
        {
            var options = new QueryLobbiesOptions
            {
                Count = 5,
                Filters = new List<QueryFilter> { new QueryFilter(QueryFilter.FieldOptions.S1, code, QueryFilter.OpOptions.EQ) },
            };
            var found = await LobbyService.Instance.QueryLobbiesAsync(options);
            if (found == null || found.Results == null) return null;
            Lobby newest = null;
            foreach (var lobby in found.Results)
                if (lobby != null && (newest == null || lobby.Created > newest.Created)) newest = lobby;
            return newest;
        }

        /// <summary>A short code to the Relay code it points at; or null and the reason (an error key) when it can't be used.</summary>
        static async Task<(string relayCode, string error)> ResolveShortCodeAsync(string code)
        {
            try
            {
                await EnsureSignedInAsync();
                var lobby = await FindShortCodeAsync(code.Trim().ToUpperInvariant());
                if (lobby == null || lobby.Data == null || !lobby.Data.TryGetValue(RelayCodeKey, out var relay) || string.IsNullOrEmpty(relay.Value))
                    return (null, "net.code_not_found");
                if (lobby.Data.TryGetValue(CodeVersionKey, out var version) && version.Value != ProtocolVersion) return (null, "net.version_mismatch");
                return (relay.Value, null);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[DeckParty] Could not look up the join code (Unity Lobby): {e}");
                return (null, FriendlyServicesError(e, hosting: false));
            }
        }

        static async void HeartbeatShortCode(string entry)
        {
            try
            {
                await LobbyService.Instance.SendHeartbeatPingAsync(entry);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[DeckParty] Join code heartbeat failed (Unity Lobby): {e.Message}");
            }
        }

        static async void DeleteShortCode(string entry)
        {
            try
            {
                await LobbyService.Instance.DeleteLobbyAsync(entry);
            }
            catch (Exception e)
            {
                // Not fatal: an entry without heartbeats drops out of searches within 30 seconds.
                Debug.LogWarning($"[DeckParty] Could not remove the join code (Unity Lobby): {e.Message}");
            }
        }

        /// <summary>A registration that came back after hosting stopped waiting: its entry goes at once.</summary>
        static async void DeleteWhenDone(Task<(string code, string entry)> registering)
        {
            try
            {
                var (_, entry) = await registering;
                if (entry != null) DeleteShortCode(entry);
            }
            catch (Exception)
            {
                // Registration failed: nothing to remove.
            }
        }
#endif
    }
}
