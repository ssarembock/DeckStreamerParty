// Signature-accurate stubs of the Unity Services APIs Deck Party calls (copied from the 2.4.1 / 3.8.0 / 1.18.0 sources).
using System;
using System.Threading.Tasks;
using Unity.Networking.Transport.Relay;

namespace Unity.Services.Core
{
    public enum ServicesInitializationState { Uninitialized, Initializing, Initialized }
    public class InitializationOptions { }
    public static class UnityServices
    {
        public static ServicesInitializationState State => default;
        public static Task InitializeAsync() => Task.CompletedTask;
        public static Task InitializeAsync(InitializationOptions options) => Task.CompletedTask;
    }
}

namespace Unity.Services.Authentication
{
    using Unity.Services.Core;
    public class SignInOptions { }
    public interface IAuthenticationService
    {
        bool IsSignedIn { get; }
        Task SignInAnonymouslyAsync(SignInOptions options = null);
        void SwitchProfile(string profile);
    }
    public static class AuthenticationService { public static IAuthenticationService Instance => null; }
    public static class AuthenticationExtensions
    {
        public static InitializationOptions SetProfile(this InitializationOptions options, string profile) => options;
    }
}

namespace Unity.Services.Relay.Models
{
    public class Allocation { public System.Guid AllocationId { get; } }
    public class JoinAllocation { public System.Guid AllocationId { get; } }
    public static class AllocationUtils
    {
        public static RelayServerData ToRelayServerData(this Allocation allocation, string connectionType) => default;
        public static RelayServerData ToRelayServerData(this JoinAllocation allocation, string connectionType) => default;
    }
}

namespace Unity.Services.Relay
{
    using Unity.Services.Relay.Models;
    public interface IRelayService
    {
        Task<Allocation> CreateAllocationAsync(int maxConnections, string region = null);
        Task<string> GetJoinCodeAsync(Guid allocationId);
        Task<JoinAllocation> JoinAllocationAsync(string joinCode);
    }
    public static class RelayService { public static IRelayService Instance => null; }
}

// Unity Lobby (services.multiplayer 2.x), used by the 4-character join codes (NetworkService.ShortCodes.cs, 2026-11-28).
namespace Unity.Services.Lobbies.Models
{
    using System.Collections.Generic;
    public class DataObject
    {
        public enum VisibilityOptions { Public, Member, Private }
        public enum IndexOptions { S1, S2, S3, S4, S5, N1, N2, N3, N4, N5 }
        public DataObject(VisibilityOptions visibility, string value = default, IndexOptions index = default) { }
        public string Value { get; }
        public VisibilityOptions Visibility { get; }
        public IndexOptions Index { get; }
    }
    public class Lobby
    {
        public string Id { get; }
        public string Name { get; }
        public DateTime Created { get; }
        public Dictionary<string, DataObject> Data { get; }
    }
    public class QueryFilter
    {
        public enum FieldOptions { AvailableSlots, Name, MaxPlayers, Created, LastUpdated, S1, S2, S3, S4, S5, N1, N2, N3, N4, N5 }
        public enum OpOptions { EQ, NE, LT, LE, GT, GE, CONTAINS }
        public QueryFilter(FieldOptions field, string value, OpOptions op) { }
    }
    public class QueryResponse { public List<Lobby> Results { get; } }
}

namespace Unity.Services.Lobbies
{
    using System.Collections.Generic;
    using Unity.Services.Lobbies.Models;
    public class CreateLobbyOptions
    {
        public bool? IsPrivate { get; set; }
        public bool? IsLocked { get; set; }
        public Dictionary<string, DataObject> Data { get; set; }
    }
    public class QueryLobbiesOptions
    {
        public int Count { get; set; }
        public List<QueryFilter> Filters { get; set; }
    }
    public interface ILobbyService
    {
        Task<Lobby> CreateLobbyAsync(string lobbyName, int maxPlayers, CreateLobbyOptions options = default);
        Task<QueryResponse> QueryLobbiesAsync(QueryLobbiesOptions options = default);
        Task SendHeartbeatPingAsync(string lobbyId);
        Task DeleteLobbyAsync(string lobbyId);
    }
    public static class LobbyService { public static ILobbyService Instance => null; }
}
