using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Multiplayer.Game.Lobby;
using MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;
using STS2RitsuLib;
using STS2RitsuLib.Networking.Sidecar;

namespace CharacterModIsolation;

/// <summary>
/// Host-side policy handshake and client-side application. The service never
/// writes settings. A missing or rejected policy blocks the run instead of
/// silently falling back to each client's local settings.
/// </summary>
internal static class MultiplayerPolicyService
{
    private const string ModuleId = Plugin.ModId;
    private const string PolicyKey = "run_policy_v2";
    private const string AckKey = "run_policy_ack_v2";
    private const string AbortKey = "run_policy_abort_v2";
    private const string AbortAckKey = "run_policy_abort_ack_v2";
    private const string HelloKey = "run_policy_session_hello_v2";
    private const string HelloReplyKey = "run_policy_session_hello_reply_v2";
    private const int ProtocolSchema = 2;
    private const int TimeoutMilliseconds = 10000;
    private const int AbortRetryMilliseconds = 250;
    private const int HelloRetryMilliseconds = 500;
    private const int HelloAttemptsPerBurst = 20;
    private const int MaxDeferredPolicies = 8;

    private sealed class PolicyEnvelope
    {
        public int SchemaVersion { get; set; } = ProtocolSchema;
        public string HostSessionId { get; set; } = string.Empty;
        public long Sequence { get; set; }
        public string AttemptId { get; set; } = string.Empty;
        public RunPolicy Policy { get; set; } = new();
    }

    private sealed class Ack
    {
        public int SchemaVersion { get; set; } = ProtocolSchema;
        public string HostSessionId { get; set; } = string.Empty;
        public long Sequence { get; set; }
        public string AttemptId { get; set; } = string.Empty;
        public string PolicyHash { get; set; } = string.Empty;
        public bool Accepted { get; set; }
        public string ErrorCode { get; set; } = string.Empty;
        public string ErrorDetail { get; set; } = string.Empty;
    }

    private sealed class Abort
    {
        public int SchemaVersion { get; set; } = ProtocolSchema;
        public string HostSessionId { get; set; } = string.Empty;
        public long Sequence { get; set; }
        public string AttemptId { get; set; } = string.Empty;
        public string PolicyHash { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }

    private sealed class AbortAck
    {
        public int SchemaVersion { get; set; } = ProtocolSchema;
        public string HostSessionId { get; set; } = string.Empty;
        public long Sequence { get; set; }
        public string AttemptId { get; set; } = string.Empty;
        public string PolicyHash { get; set; } = string.Empty;
    }

    private sealed class SessionHello
    {
        public int SchemaVersion { get; set; } = ProtocolSchema;
        public string Nonce { get; set; } = string.Empty;
    }

    private sealed class SessionHelloReply
    {
        public int SchemaVersion { get; set; } = ProtocolSchema;
        public string Nonce { get; set; } = string.Empty;
        public string HostSessionId { get; set; } = string.Empty;
        public ulong HostNetId { get; set; }
    }

    private sealed class PendingAbort
    {
        public string HostSessionId { get; init; } = string.Empty;
        public long Sequence { get; init; }
        public string AttemptId { get; init; } = string.Empty;
        public string PolicyHash { get; init; } = string.Empty;
        public string Reason { get; init; } = string.Empty;
        public HashSet<ulong> Peers { get; } = new();
        public long QueuedAt { get; set; }
    }

    private sealed class DeferredPolicy
    {
        public PolicyEnvelope Envelope { get; init; } = new();
        public ulong Sender { get; init; }
        public bool HostIngest { get; init; }
        public long Generation { get; init; }
    }

    private sealed class LoadOutcome
    {
        public string HostSessionId { get; init; } = string.Empty;
        public long Sequence { get; init; }
        public string AttemptId { get; init; } = string.Empty;
        public string PolicyHash { get; init; } = string.Empty;
        public object Lobby { get; init; } = null!;
        public HashSet<ulong> Peers { get; init; } = new();
        public long Generation { get; init; }
        public bool Started { get; set; }
        public bool TaskAttached { get; set; }
    }

    private static readonly RitsuLibSidecarMessageDescriptor<PolicyEnvelope> PolicyDescriptor =
        new(ModuleId, PolicyKey,
            static envelope => JsonSerializer.SerializeToUtf8Bytes(envelope),
            static bytes => JsonSerializer.Deserialize<PolicyEnvelope>(bytes) ??
                            throw new InvalidOperationException("empty policy payload"));

    private static readonly RitsuLibSidecarMessageDescriptor<Ack> AckDescriptor =
        new(ModuleId, AckKey,
            static ack => JsonSerializer.SerializeToUtf8Bytes(ack),
            static bytes => JsonSerializer.Deserialize<Ack>(bytes) ??
                           throw new InvalidOperationException("empty ack payload"));

    private static readonly RitsuLibSidecarMessageDescriptor<Abort> AbortDescriptor =
        new(ModuleId, AbortKey,
            static abort => JsonSerializer.SerializeToUtf8Bytes(abort),
            static bytes => JsonSerializer.Deserialize<Abort>(bytes) ??
                           throw new InvalidOperationException("empty abort payload"));

    private static readonly RitsuLibSidecarMessageDescriptor<AbortAck> AbortAckDescriptor =
        new(ModuleId, AbortAckKey,
            static ack => JsonSerializer.SerializeToUtf8Bytes(ack),
            static bytes => JsonSerializer.Deserialize<AbortAck>(bytes) ??
                           throw new InvalidOperationException("empty abort ack payload"));

    private static readonly RitsuLibSidecarMessageDescriptor<SessionHello> HelloDescriptor =
        new(ModuleId, HelloKey,
            static hello => JsonSerializer.SerializeToUtf8Bytes(hello),
            static bytes => JsonSerializer.Deserialize<SessionHello>(bytes) ??
                           throw new InvalidOperationException("empty session hello payload"));

    private static readonly RitsuLibSidecarMessageDescriptor<SessionHelloReply> HelloReplyDescriptor =
        new(ModuleId, HelloReplyKey,
            static reply => JsonSerializer.SerializeToUtf8Bytes(reply),
            static bytes => JsonSerializer.Deserialize<SessionHelloReply>(bytes) ??
                           throw new InvalidOperationException("empty session hello reply payload"));

    private static readonly object Gate = new();
    private static bool _initialized;
    private static bool _resuming;
    private static bool _waiting;
    private static RunPolicy? _waitingPolicy;
    private static HashSet<ulong> _waitingPeers = new();
    private static HashSet<ulong> _sentPeers = new();
    private static Action? _resume;
    private static System.Threading.Timer? _timeout;
    private static System.Threading.Timer? _retry;
    private static string _waitKind = string.Empty;
    private static object? _waitingLobby;
    private static string _waitAttempt = string.Empty;
    private static long _waitSequence;
    private static long _attemptSequence;
    private static string _clientAttemptId = string.Empty;
    private static long _clientAttemptSequence;
    private static long _sessionGeneration;
    private static INetGameService? _sessionNet;
    private static long _sessionEpoch;
    private static string _hostSessionId = string.Empty;
    private static INetGameService? _hostSessionNet;
    private static string _clientHostSessionId = string.Empty;
    private static string _clientHelloNonce = string.Empty;
    private static System.Threading.Timer? _helloTimer;
    private static int _helloAttemptsRemaining;
    private static bool _helloLogged;
    private static readonly List<PendingAbort> _pendingAborts = new();
    private static readonly List<DeferredPolicy> _deferredPolicies = new();
    private static System.Threading.Timer? _abortRetry;
    private static LoadOutcome? _pendingLoad;

    public static void Initialize()
    {
        if (_initialized)
            return;
        _initialized = true;

        try
        {
            RitsuLibSidecarTypedMessageRegistry.Subscribe(PolicyDescriptor, OnPolicyReceived);
            RitsuLibSidecarTypedMessageRegistry.Subscribe(AckDescriptor, OnAckReceived);
            RitsuLibSidecarTypedMessageRegistry.Subscribe(AbortDescriptor, OnAbortReceived);
            RitsuLibSidecarTypedMessageRegistry.Subscribe(AbortAckDescriptor, OnAbortAckReceived);
            RitsuLibSidecarTypedMessageRegistry.Subscribe(HelloDescriptor, OnHelloReceived);
            RitsuLibSidecarTypedMessageRegistry.Subscribe(HelloReplyDescriptor, OnHelloReplyReceived);
            RitsuLibSidecarEvents.OnSessionBound(OnSessionBound);
            RitsuLibSidecarEvents.OnSessionUnbound(_ => OnSessionUnbound());
            RitsuLibFramework.SubscribeLifecycle<RunEndedEvent>(_ => OnRunEnded());
            Plugin.Logger.Info("[multiplayer] policy service ready");
        }
        catch (Exception ex)
        {
            Plugin.Logger.Error($"[multiplayer] policy service failed to initialize: {ex}");
        }
    }

    public static bool GateStart(StartRunLobby lobby, MethodBase original)
    {
        if (_resuming || !ShouldGateStart(lobby))
            return false;

        if (!TryBuildFromStart(lobby, out var policy, out var errorCode, out var detail))
        {
            ShowError(errorCode, detail);
            return true;
        }

        BindSession(lobby.NetService);
        var resume = () => InvokeOriginal(original, lobby, null);
        Action? immediate = null;
        lock (Gate)
        {
            if (!BeginWait(policy, PeerIds(lobby.NetService, lobby.Players, static player => player.id), resume,
                    "start", lobby))
                return true;

            PolicyStore.SetHostPolicy(policy);
            if (_waitingPeers.Count == 0)
            {
                immediate = _resume;
                ClearWaitLocked();
            }
            else
            {
                TrySendPending(lobby.NetService);
            }
        }

        if (immediate is not null)
            Resume(immediate);
        return true;
    }

    public static void InvalidatePending(string reason)
    {
        lock (Gate)
            InvalidatePendingLocked(reason);
    }

    public static void OnStartCharacterChanged(StartRunLobby lobby, Action retryOriginal)
    {
        var invalidated = false;
        lock (Gate)
        {
            if (_waiting && string.Equals(_waitKind, "start", StringComparison.Ordinal) &&
                ReferenceEquals(_waitingLobby, lobby))
            {
                InvalidatePendingLocked("lobby-character-changed");
                invalidated = true;
            }
        }

        if (!invalidated)
            return;

        Plugin.Logger.Info("[multiplayer] start policy invalidated by character change; rechecking lobby");
        retryOriginal();
    }

    private static bool InvalidatePendingLocked(string reason)
    {
        if (!_waiting)
            return false;
        var clearPolicy = _waitKind is "start" or "load";
        var policyHash = _waitingPolicy?.PolicyHash ?? string.Empty;
        Plugin.Logger.Info($"[multiplayer] pending policy invalidated reason={reason} kind={_waitKind}");
        if (clearPolicy)
            QueueAbortLocked(policyHash, reason);
        ClearWaitLocked();
        if (clearPolicy)
            PolicyStore.ClearAll();
        return true;
    }

    public static void PlayerJoined(object lobby, ulong hostNetId, IEnumerable<ulong> playerIds)
    {
        lock (Gate)
        {
            if (!_waiting || _waitKind is not ("start" or "load") ||
                !ReferenceEquals(_waitingLobby, lobby))
                return;
            if (!playerIds.Any(peerId => peerId != hostNetId &&
                                         !_waitingPeers.Contains(peerId) &&
                                         !_sentPeers.Contains(peerId)))
                return;
            InvalidatePending("lobby-player-joined");
        }
    }

    /// <summary>
    /// A peer disappeared while the host was waiting for policy acknowledgements.
    /// A start policy is a snapshot of the lobby, so a departure invalidates it:
    /// rebuild from the current lobby and make every remaining peer acknowledge
    /// the new hash. A load policy is derived from the saved run, which still
    /// contains the departed player, so it does not need a rebuild.
    /// </summary>
    public static void PeerLeft(object? sourceLobby, ulong peerId, string reason)
    {
        Action? resume = null;
        var rejoin = false;
        var rebuild = false;
        var abandon = false;
        object? lobby = null;
        RunPolicy? oldPolicy = null;
        var kind = string.Empty;
        var attemptId = string.Empty;
        lock (Gate)
        {
            RemovePeerFromCleanupLocked(peerId);
            if (!_waiting || !ReferenceEquals(sourceLobby, _waitingLobby))
                return;

            var inPolicy = _waitingPolicy?.Players.Any(player => player.NetId == peerId) == true;
            var waitingPeer = _waitingPeers.Contains(peerId);
            if (waitingPeer)
                _waitingPeers.Remove(peerId);
            _sentPeers.Remove(peerId);
            if (!ShouldHandlePeerLeft(_waitKind, waitingPeer, inPolicy))
                return;

            kind = _waitKind;
            attemptId = _waitAttempt;
            Plugin.Logger.Info($"[multiplayer] peer left during handshake peer={peerId} reason={reason} " +
                               $"remaining={_waitingPeers.Count} kind={kind}");
            var hasRemotePeers = HasRemotePlayers(sourceLobby);
            if (string.Equals(kind, "rejoin", StringComparison.Ordinal))
            {
                rejoin = true;
            }
            else if (string.Equals(kind, "start", StringComparison.Ordinal) && inPolicy)
            {
                if (!hasRemotePeers)
                {
                    abandon = true;
                }
                else
                {
                    rebuild = true;
                    lobby = _waitingLobby;
                    oldPolicy = _waitingPolicy;
                }
            }
            else if (_waitingPeers.Count == 0)
            {
                if (!hasRemotePeers || !CanResumeWaitingLobby(sourceLobby, kind))
                {
                    abandon = true;
                }
                else
                {
                    resume = _resume;
                    ClearWaitLocked();
                }
            }

            if (abandon)
            {
                if (kind is "start" or "load")
                    QueueAbortLocked(_waitingPolicy?.PolicyHash ?? string.Empty, reason);
                ClearWaitLocked();
                PolicyStore.ClearAll();
            }
        }

        if (abandon)
        {
            Plugin.Logger.Info($"[multiplayer] handshake abandoned with no remote peers kind={kind} " +
                               $"peer={peerId} reason={reason} attempt={attemptId}");
            return;
        }

        if (rejoin)
        {
            InvalidatePending(reason);
            return;
        }

        if (rebuild)
        {
            RebuildAfterPeerLeft(lobby, oldPolicy, peerId, reason);
            return;
        }

        if (resume is not null)
            Resume(resume);
    }

    private static bool ShouldHandlePeerLeft(string kind, bool waitingPeer, bool inPolicy) =>
        waitingPeer || (string.Equals(kind, "start", StringComparison.Ordinal) && inPolicy);

    private static bool HasRemotePlayers(object? lobby)
    {
        return lobby switch
        {
            StartRunLobby start => PeerIds(start.NetService, start.Players, static player => player.id).Any(),
            LoadRunLobby load => PeerIds(load.NetService, load.Players, static player => player.id).Any(),
            _ => false,
        };
    }

    private static bool CanResumeWaitingLobby(object? lobby, string kind)
    {
        if (string.Equals(kind, "rejoin", StringComparison.Ordinal))
            return true;
        try
        {
            return lobby switch
            {
                StartRunLobby start => HasRemotePlayers(start) && start.IsAboutToBeginGame(),
                LoadRunLobby load => HasRemotePlayers(load) && load.IsAboutToBeginGame(),
                _ => false,
            };
        }
        catch
        {
            return false;
        }
    }

    private static void RebuildAfterPeerLeft(object? lobby, RunPolicy? oldPolicy, ulong peerId, string reason)
    {
        if (lobby is not StartRunLobby startLobby)
        {
            FailWait("peer-left-rebuild", $"No start lobby is available after peer {peerId} left.");
            return;
        }

        RunPolicy policy;
        string errorCode;
        string detail;
        try
        {
            if (!TryBuildFromStart(startLobby, out policy, out errorCode, out detail, peerId))
            {
                FailWait(errorCode, detail);
                return;
            }
        }
        catch (Exception ex)
        {
            FailWait("peer-left-rebuild", $"Could not rebuild the policy after peer {peerId} left: {ex.Message}");
            return;
        }

        Action? resume = null;
        var waiting = false;
        lock (Gate)
        {
            if (!_waiting || !ReferenceEquals(_waitingLobby, lobby) ||
                !ReferenceEquals(_waitingPolicy, oldPolicy))
                return;

            var remaining = PeerIds(startLobby.NetService,
                startLobby.Players.Where(player => player.id != peerId),
                static player => player.id).ToArray();
            var callback = _resume;
            if (callback is null || remaining.Length == 0)
            {
                QueueAbortLocked(oldPolicy?.PolicyHash ?? string.Empty, reason);
                ClearWaitLocked();
                PolicyStore.ClearAll();
                Plugin.Logger.Info($"[multiplayer] handshake abandoned after rebuild had no remote peers " +
                                   $"peer={peerId} reason={reason}");
                return;
            }
            QueueAbortLocked(oldPolicy?.PolicyHash ?? string.Empty, reason);
            PolicyStore.SetHostPolicy(policy);
            ClearWaitLocked();
            if (!BeginWait(policy, remaining, callback, "start", startLobby))
            {
                FailWaitLocked("peer-left-rebuild",
                    $"Could not restart the policy handshake after peer {peerId} left.");
                return;
            }

            if (_waitingPeers.Count == 0)
            {
                resume = _resume;
                ClearWaitLocked();
            }
            else
            {
                waiting = true;
            }
        }

        Plugin.Logger.Info($"[multiplayer] policy rebuilt after peer left peer={peerId} reason={reason} " +
                           $"hash={policy.PolicyHash} peers=[{string.Join(",", policy.Players.Select(static p => p.NetId))}]");
        if (resume is not null)
            Resume(resume);
        else if (waiting)
            TrySendPending(startLobby.NetService);
    }

    public static bool GateLoad(LoadRunLobby lobby, MethodBase original)
    {
        if (_resuming || !ShouldGateLoad(lobby))
            return false;

        if (!TryBuildFromLoad(lobby, out var policy, out var errorCode, out var detail))
        {
            ShowError(errorCode, detail);
            return true;
        }

        BindSession(lobby.NetService);
        var resume = () => InvokeOriginal(original, lobby, null);
        Action? immediate = null;
        lock (Gate)
        {
            if (!BeginWait(policy, PeerIds(lobby.NetService, lobby.Players, static player => player.id), resume,
                    "load", lobby))
                return true;

            PolicyStore.SetHostPolicy(policy);
            if (_waitingPeers.Count == 0)
            {
                CaptureLoadOutcomeLocked();
                immediate = _resume;
                ClearWaitLocked();
            }
            else
            {
                TrySendPending(lobby.NetService);
            }
        }

        if (immediate is not null)
            Resume(immediate);
        return true;
    }

    public static bool GateRejoin(RunLobby lobby, ClientRejoinRequestMessage message, ulong senderId,
        MethodBase original)
    {
        INetGameService? busyNet = null;
        lock (Gate)
        {
            if (_resuming)
                return false;
            var net = _sessionNet ?? RunManager.Instance?.NetService;
            if (net is null || net.Type != NetGameType.Host)
                return false;
            if (_sessionNet is null)
            {
                _sessionNet = net;
                _sessionEpoch = RitsuLibSidecarSessionManager.Epoch;
            }
            if (PolicyStore.HostPolicy is not { } policy)
                return false;
            EnsureHostSessionIdLocked(net);
            var resume = () => InvokeOriginal(original, lobby, [message, senderId]);
            if (!BeginWait(policy, [senderId], resume, "rejoin", lobby))
            {
                busyNet = net;
            }
            else if (!RitsuLibSidecarSessionManager.CanSendToPeer(senderId))
            {
                FailWaitLocked("sidecar-unavailable", $"Peer {senderId} is not Sidecar-capable.");
            }
            else
            {
                var envelope = EnvelopeLocked();
                if (!RitsuLibSidecarTypedMessageRegistry.SendToPeer(net, senderId, PolicyDescriptor, envelope))
                {
                    FailWaitLocked("peer-missing", $"Policy send to peer {senderId} failed.");
                }
                else
                {
                    _sentPeers.Add(senderId);
                    Plugin.Logger.Info($"[multiplayer] rejoin policy sent peer={senderId} " +
                                       $"hash={policy.PolicyHash} attempt={envelope.AttemptId}");
                }
            }
        }

        if (busyNet is not null)
            Disconnect(busyNet, senderId, "rejoin-busy");
        return true;
    }

    private static bool IsBeginningRun(object lobby)
    {
        try
        {
            return lobby.GetType()
                .GetField("_isBeginningRun", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.GetValue(lobby) is true;
        }
        catch
        {
            return false;
        }
    }

    private static bool ShouldGateStart(StartRunLobby lobby)
    {
        try
        {
            return ModSettings.Current.MultiplayerEnabled &&
                   lobby.NetService.Type == NetGameType.Host &&
                   !IsBeginningRun(lobby) &&
                   RunManager.Instance?.DebugOnlyGetState() is null &&
                   lobby.IsAboutToBeginGame();
        }
        catch
        {
            return false;
        }
    }

    private static bool ShouldGateLoad(LoadRunLobby lobby)
    {
        try
        {
            return ModSettings.Current.MultiplayerEnabled &&
                   lobby.NetService.Type == NetGameType.Host &&
                   !IsBeginningRun(lobby) &&
                   RunManager.Instance?.DebugOnlyGetState() is null &&
                   lobby.IsAboutToBeginGame();
        }
        catch
        {
            return false;
        }
    }

    private static bool TryBuildFromStart(StartRunLobby lobby, out RunPolicy policy, out string errorCode,
        out string detail, ulong? excludeNetId = null)
    {
        var inputs = new List<PlayerInput>();
        foreach (var player in lobby.Players)
        {
            if (excludeNetId == player.id)
                continue;

            var character = player.character;
            if (!TryResolvePlayer(player.id, character, out var input, out errorCode, out detail))
            {
                policy = null!;
                return false;
            }

            inputs.Add(input);
        }

        return TryBuild(lobby.NetService.NetId, inputs, out policy, out errorCode, out detail);
    }

    private static bool TryBuildFromLoad(LoadRunLobby lobby, out RunPolicy policy, out string errorCode,
        out string detail)
    {
        return TryBuildFromSavedPlayers(lobby.NetService.NetId, lobby.Run.Players, out policy, out errorCode,
            out detail);
    }

    internal static bool TryBuildFromSavedPlayers(ulong hostNetId, IEnumerable<SerializablePlayer> savedPlayers,
        out RunPolicy policy, out string errorCode, out string detail)
    {
        policy = null!;
        errorCode = string.Empty;
        detail = string.Empty;

        var inputs = new List<PlayerInput>();
        foreach (var player in savedPlayers)
        {
            if (player.CharacterId is not { } characterId)
            {
                errorCode = "character-unavailable";
                detail = $"Saved player {player.NetId} has no character.";
                return false;
            }

            CharacterModel? character;
            try
            {
                character = ModelDb.GetByIdOrNull<CharacterModel>(characterId);
            }
            catch
            {
                character = null;
            }

            if (!TryResolvePlayer(player.NetId, character, out var input, out errorCode, out detail))
                return false;

            inputs.Add(input);
        }

        if (inputs.Count == 0)
        {
            errorCode = "no-players";
            detail = "The loaded save has no players.";
            return false;
        }

        return TryBuild(hostNetId, inputs, out policy, out errorCode, out detail);
    }

    private static bool TryResolvePlayer(ulong netId, CharacterModel? character, out PlayerInput input,
        out string errorCode, out string detail)
    {
        input = default;
        errorCode = string.Empty;
        detail = string.Empty;

        if (character is null)
        {
            errorCode = "character-unavailable";
            detail = $"Player {netId} has no resolved character.";
            return false;
        }

        var name = character.GetType().Name;
        if (name is "RandomCharacter" or "RotatingCharacter")
        {
            errorCode = "random-character";
            detail = "Random or rotating characters are not supported when multiplayer isolation is enabled.";
            return false;
        }

        var origin = ContentOwnership.GetOrigin(character.GetType());
        var owner = ContentOwnership.GetOwnerModId(character.GetType());
        var isVanilla = origin == ContentOrigin.Vanilla;
        if (origin is not (ContentOrigin.Vanilla or ContentOrigin.Mod) || (!isVanilla && string.IsNullOrWhiteSpace(owner)))
        {
            errorCode = "character-owner-unknown";
            detail = $"Player {netId} character owner is unknown.";
            return false;
        }

        input = new PlayerInput(netId, character.Id.ToString(), owner, isVanilla);
        return true;
    }

    private static bool TryBuild(ulong hostNetId, IReadOnlyList<PlayerInput> inputs, out RunPolicy policy,
        out string errorCode, out string detail)
    {
        policy = null!;
        errorCode = string.Empty;
        detail = string.Empty;

        var settings = ModSettings.Current;
        var source = settings.Source;
        var candidates = new HashSet<string>(StringComparer.Ordinal);
        var detected = new List<string>();

        if (settings.Source == IsolationSource.Auto)
        {
            CharacterModRegistry.EnsureAuto();
            detected.AddRange(CharacterModRegistry.AutoCharacterModIds()
                .Where(CharacterModRegistry.IsModEnabled)
                .OrderBy(static id => id, StringComparer.Ordinal));
            candidates.UnionWith(detected);
        }
        else
        {
            candidates.UnionWith(settings.ManualModIds.Where(CharacterModRegistry.IsModEnabled));
        }

        var protectedIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var input in inputs)
        {
            if (input.OwnerModId is not { Length: > 0 } owner)
                continue;

            if (!CharacterModRegistry.IsModEnabled(owner))
            {
                errorCode = "mod-missing";
                detail = $"Character mod '{owner}' is not enabled.";
                return false;
            }

            if (source == IsolationSource.Auto && !candidates.Contains(owner))
            {
                errorCode = "character-owner-unknown";
                detail = $"Character mod '{owner}' was not detected by automatic mode.";
                return false;
            }

            if (source == IsolationSource.Manual && !candidates.Contains(owner))
                continue;

            protectedIds.Add(owner);
        }

        var isolated = new HashSet<string>(candidates, StringComparer.Ordinal);
        isolated.ExceptWith(protectedIds);

        policy = new RunPolicy
        {
            SchemaVersion = RunPolicy.CurrentSchema,
            GameVersion = RunPolicyIdentity.GameVersion(),
            CmiVersion = RunPolicyIdentity.CmiVersion(),
            RitsuLibVersion = RunPolicyIdentity.RitsuLibVersion(),
            ModSetHash = RunPolicyIdentity.ModSetHash(),
            Source = source == IsolationSource.Manual ? "Manual" : "Auto",
            MasterEnabled = settings.MasterEnabled,
            FilterCards = settings.FilterCards,
            FilterRelics = settings.FilterRelics,
            FilterPotions = settings.FilterPotions,
            FilterEvents = settings.FilterEvents,
            FilterEncounters = settings.FilterEncounters,
            FilterAncients = settings.FilterAncients,
            FilterActs = settings.FilterActs,
            Active = settings.MasterEnabled && isolated.Count > 0,
            ProtectedModIds = protectedIds.OrderBy(static id => id, StringComparer.Ordinal).ToArray(),
            IsolatedModIds = isolated.OrderBy(static id => id, StringComparer.Ordinal).ToArray(),
            DetectedCharacterModIds = source == IsolationSource.Auto ? detected.ToArray() : [],
            Players = inputs.Select(static input => input.Policy()).ToArray(),
            HostNetId = hostNetId,
        }.Seal();

        return true;
    }

    private static IEnumerable<ulong> PeerIds<T>(INetGameService netService, IEnumerable<T> players,
        Func<T, ulong> id)
    {
        var host = netService.NetId;
        return players.Select(id).Where(peer => peer != host).Distinct().ToArray();
    }

    private static void TrySendPending(INetGameService netService)
    {
        lock (Gate)
        {
            if (!_waiting || _waitingPolicy is null)
                return;

            EnsureHostSessionIdLocked(netService);
            var envelope = EnvelopeLocked();
            foreach (var peer in _waitingPeers.ToArray())
            {
                if (_sentPeers.Contains(peer))
                    continue;
                if (!RitsuLibSidecarSessionManager.CanSendToPeer(peer))
                    continue;
                if (!RitsuLibSidecarTypedMessageRegistry.SendToPeer(netService, peer, PolicyDescriptor,
                        envelope))
                    continue;

                _sentPeers.Add(peer);
                Plugin.Logger.Info($"[multiplayer] policy sent peer={peer} kind={_waitKind} " +
                                   $"attempt={envelope.AttemptId}");
            }

            if (_sentPeers.IsSupersetOf(_waitingPeers))
                _retry?.Dispose();
        }
    }

    private static PolicyEnvelope EnvelopeLocked()
    {
        return new PolicyEnvelope
        {
            SchemaVersion = ProtocolSchema,
            HostSessionId = _hostSessionId,
            Sequence = _waitSequence,
            AttemptId = _waitAttempt,
            Policy = _waitingPolicy ?? throw new InvalidOperationException("no pending policy"),
        };
    }

    private static bool BeginWait(RunPolicy policy, IEnumerable<ulong> peers, Action resume, string kind,
        object? lobby = null)
    {
        var peerSet = new HashSet<ulong>(peers);
        lock (Gate)
        {
            if (_waiting)
                return false;

            if (_pendingLoad is { } staleLoad && !staleLoad.Started)
            {
                QueueAbortLocked(staleLoad.HostSessionId, staleLoad.Sequence, staleLoad.AttemptId,
                    staleLoad.PolicyHash, staleLoad.Peers, "load-replaced");
            }
            _pendingLoad = null;

            EnsureHostSessionIdLocked(_sessionNet);
            _waiting = true;
            _waitingPolicy = policy;
            _waitingPeers = peerSet;
            _sentPeers.Clear();
            _resume = resume;
            _waitKind = kind;
            _waitingLobby = lobby;
            _waitAttempt = Guid.NewGuid().ToString("N");
            _waitSequence = checked(++_attemptSequence);
            var attemptId = _waitAttempt;
            _timeout?.Dispose();
            _timeout = new System.Threading.Timer(_ => OnTimeout(kind, attemptId), null, TimeoutMilliseconds,
                Timeout.Infinite);
            _retry?.Dispose();
            _retry = null;
            if (peerSet.Count > 0)
                _retry = new System.Threading.Timer(_ => OnRetry(kind, attemptId), null, 250, 250);
            Plugin.Logger.Info($"[multiplayer] waiting kind={kind} peers=[{string.Join(",", peerSet)}] " +
                               $"hash={policy.PolicyHash} attempt={attemptId}");
        }

        return true;
    }

    private static void OnPolicyReceived(RitsuLibSidecarTypedDispatchContext<PolicyEnvelope> context)
    {
        var envelope = context.Message;
        var sender = context.SenderNetId;
        var generation = Volatile.Read(ref _sessionGeneration);
        OnMain(() => ApplyReceivedPolicyForGeneration(envelope, sender, context.IsHostIngest, generation));
    }

    private static void ApplyReceivedPolicy(PolicyEnvelope envelope, ulong sender, bool hostIngest)
    {
        ApplyReceivedPolicyForGeneration(envelope, sender, hostIngest, Volatile.Read(ref _sessionGeneration));
    }

    private static void ApplyReceivedPolicyForGeneration(PolicyEnvelope envelope, ulong sender,
        bool hostIngest, long generation)
    {
        try
        {
            lock (Gate)
            {
                if (generation != _sessionGeneration)
                {
                    Plugin.Logger.Info("[multiplayer] ignored policy from an earlier session");
                    return;
                }

                var net = _sessionNet;
                if (hostIngest || net is null || net.Type != NetGameType.Client)
                    return;
                var policy = envelope.Policy;
                if (envelope.SchemaVersion != ProtocolSchema || envelope.Sequence <= 0 ||
                    string.IsNullOrWhiteSpace(envelope.AttemptId) || policy is null ||
                    string.IsNullOrWhiteSpace(envelope.HostSessionId))
                {
                    Plugin.Logger.Warn("[multiplayer] policy envelope rejected: protocol-mismatch");
                    return;
                }
                if (policy.HostNetId != sender)
                {
                    Plugin.Logger.Warn($"[multiplayer] policy sender mismatch sender={sender} host={policy.HostNetId}");
                    return;
                }
                if (_clientHostSessionId.Length == 0)
                {
                    RememberDeferredPolicyLocked(envelope, sender, hostIngest, generation);
                    RestartHelloTimerLocked();
                    Plugin.Logger.Info($"[multiplayer] deferred policy until host session confirmation " +
                                       $"seq={envelope.Sequence} attempt={envelope.AttemptId}");
                    return;
                }
                if (!string.Equals(envelope.HostSessionId, _clientHostSessionId, StringComparison.Ordinal))
                {
                    Plugin.Logger.Warn($"[multiplayer] ignored policy from another host session " +
                                       $"seq={envelope.Sequence} attempt={envelope.AttemptId}");
                    return;
                }

                var stale = IsStaleClientPolicyLocked(envelope.Sequence, envelope.AttemptId);
                var sameAttempt = envelope.Sequence == _clientAttemptSequence &&
                                  string.Equals(_clientAttemptId, envelope.AttemptId, StringComparison.Ordinal);
                if (stale)
                {
                    Plugin.Logger.Info($"[multiplayer] ignored stale policy seq={envelope.Sequence} " +
                                       $"attempt={envelope.AttemptId}");
                    return;
                }

                var result = RunPolicyValidation.Validate(policy);
                if (result != RunPolicyValidation.Ok)
                {
                    if (!sameAttempt)
                    {
                        PolicyStore.ClearAll();
                        _clientAttemptId = string.Empty;
                        _clientAttemptSequence = envelope.Sequence;
                    }
                    SendAck(net, envelope, policy, false, result, "Policy validation failed.");
                    Plugin.Logger.Warn($"[multiplayer] policy rejected code={result} hash={policy.PolicyHash} " +
                                       $"attempt={envelope.AttemptId}");
                    return;
                }

                PolicyStore.SetClientReplica(policy);
                _clientAttemptId = envelope.AttemptId;
                _clientAttemptSequence = envelope.Sequence;
                SendAck(net, envelope, policy, true, "ok", string.Empty);
                Plugin.Logger.Info($"[multiplayer] policy applied origin=client hash={policy.PolicyHash} " +
                                   $"active={policy.Active} isolated=[{string.Join(",", policy.IsolatedModIds)}] " +
                                   $"seq={envelope.Sequence} attempt={envelope.AttemptId}");
            }
        }
        catch (Exception ex)
        {
            Plugin.Logger.Error($"[multiplayer] apply policy failed: {ex}");
        }
    }

    private static void SendAck(INetGameService net, PolicyEnvelope envelope, RunPolicy policy,
        bool accepted, string errorCode, string detail)
    {
        var ack = new Ack
        {
            SchemaVersion = ProtocolSchema,
            HostSessionId = envelope.HostSessionId,
            Sequence = envelope.Sequence,
            AttemptId = envelope.AttemptId,
            PolicyHash = policy.PolicyHash,
            Accepted = accepted,
            ErrorCode = errorCode,
            ErrorDetail = detail,
        };
        if (!RitsuLibSidecarTypedMessageRegistry.SendToHost(net, AckDescriptor, ack))
            Plugin.Logger.Warn($"[multiplayer] ack send failed accepted={accepted} code={errorCode}");
    }

    private static void OnAbortReceived(RitsuLibSidecarTypedDispatchContext<Abort> context)
    {
        var abort = context.Message;
        var generation = Volatile.Read(ref _sessionGeneration);
        OnMain(() => ApplyAbortForGeneration(abort, context.IsHostIngest, generation));
    }

    private static void ApplyAbort(Abort abort, bool hostIngest)
    {
        ApplyAbortForGeneration(abort, hostIngest, Volatile.Read(ref _sessionGeneration));
    }

    private static void ApplyAbortForGeneration(Abort abort, bool hostIngest, long generation)
    {
        lock (Gate)
        {
            if (generation != _sessionGeneration)
            {
                Plugin.Logger.Info("[multiplayer] ignored abort from an earlier session");
                return;
            }
            var net = _sessionNet;
            if (hostIngest || net is null || net.Type != NetGameType.Client)
                return;
            if (abort.SchemaVersion != ProtocolSchema)
            {
                Plugin.Logger.Warn($"[multiplayer] ignored abort with unsupported schema={abort.SchemaVersion} " +
                                   $"attempt={abort.AttemptId} seq={abort.Sequence}");
                return;
            }
            if (_clientHostSessionId.Length == 0 ||
                !string.Equals(abort.HostSessionId, _clientHostSessionId, StringComparison.Ordinal))
            {
                Plugin.Logger.Info($"[multiplayer] ignored abort from an unconfirmed host session " +
                                   $"attempt={abort.AttemptId} seq={abort.Sequence}");
                return;
            }

            var clear = false;
            var acknowledged = false;
            if (abort.Sequence < _clientAttemptSequence)
            {
                acknowledged = true;
                Plugin.Logger.Info($"[multiplayer] ignored stale abort attempt={abort.AttemptId}");
            }
            else if (abort.Sequence > _clientAttemptSequence)
            {
                _clientAttemptId = string.Empty;
                _clientAttemptSequence = abort.Sequence;
                clear = true;
                acknowledged = true;
            }
            else if (_clientAttemptId.Length == 0)
            {
                acknowledged = true;
            }
            else if (string.Equals(_clientAttemptId, abort.AttemptId, StringComparison.Ordinal))
            {
                if (PolicyStore.Override is { } current &&
                    !string.Equals(current.PolicyHash, abort.PolicyHash, StringComparison.Ordinal))
                {
                    Plugin.Logger.Warn($"[multiplayer] ignored abort with another policy hash " +
                                       $"attempt={abort.AttemptId} seq={abort.Sequence}");
                    return;
                }
                _clientAttemptId = string.Empty;
                clear = true;
                acknowledged = true;
            }

            if (clear)
                PolicyStore.ClearAll();
            if (acknowledged)
                SendAbortAck(net, abort);
            if (clear)
            {
                Plugin.Logger.Warn($"[multiplayer] policy aborted by host reason={abort.Reason} " +
                                   $"attempt={abort.AttemptId} seq={abort.Sequence}");
            }
        }
    }

    private static void SendAbortAck(INetGameService net, Abort abort)
    {
        var ack = new AbortAck
        {
            SchemaVersion = ProtocolSchema,
            HostSessionId = abort.HostSessionId,
            Sequence = abort.Sequence,
            AttemptId = abort.AttemptId,
            PolicyHash = abort.PolicyHash,
        };
        if (!RitsuLibSidecarTypedMessageRegistry.SendToHost(net, AbortAckDescriptor, ack))
            Plugin.Logger.Warn($"[multiplayer] abort ack send failed seq={abort.Sequence} attempt={abort.AttemptId}");
    }

    private static bool IsStaleClientPolicy(long sequence, string attemptId)
    {
        lock (Gate)
            return IsStaleClientPolicyLocked(sequence, attemptId);
    }

    private static bool IsStaleClientPolicyLocked(long sequence, string attemptId)
    {
        return sequence < _clientAttemptSequence ||
               (sequence == _clientAttemptSequence &&
                !string.Equals(_clientAttemptId, attemptId, StringComparison.Ordinal));
    }

    private static void OnAckReceived(RitsuLibSidecarTypedDispatchContext<Ack> context)
    {
        var ack = context.Message;
        var sender = context.SenderNetId;
        var generation = Volatile.Read(ref _sessionGeneration);
        OnMain(() => ApplyAckForGeneration(ack, sender, context.IsHostIngest, generation));
    }

    private static void ApplyAck(Ack ack, ulong sender, bool hostIngest)
    {
        ApplyAckForGeneration(ack, sender, hostIngest, Volatile.Read(ref _sessionGeneration));
    }

    private static void ApplyAckForGeneration(Ack ack, ulong sender, bool hostIngest, long generation)
    {
        Action? resume = null;
        var abandon = false;
        var kind = string.Empty;
        lock (Gate)
        {
            if (generation != _sessionGeneration)
            {
                Plugin.Logger.Info($"[multiplayer] ignored ack from an earlier session peer={sender} " +
                                   $"attempt={ack.AttemptId}");
                return;
            }
            if (!hostIngest || !_waiting || _waitingPolicy is null || !_waitingPeers.Contains(sender))
                return;

            if (ack.SchemaVersion != ProtocolSchema || ack.Sequence != _waitSequence ||
                !string.Equals(ack.HostSessionId, _hostSessionId, StringComparison.Ordinal))
            {
                Plugin.Logger.Info($"[multiplayer] ignored ack with wrong schema, session or sequence peer={sender} " +
                                   $"schema={ack.SchemaVersion} seq={ack.Sequence} expected={_waitSequence} " +
                                   $"attempt={ack.AttemptId}");
                return;
            }

            if (!string.Equals(ack.AttemptId, _waitAttempt, StringComparison.Ordinal))
            {
                Plugin.Logger.Info($"[multiplayer] ignored stale ack peer={sender} hash={ack.PolicyHash} " +
                                   $"attempt={ack.AttemptId}");
                return;
            }

            if (!string.Equals(ack.PolicyHash, _waitingPolicy.PolicyHash, StringComparison.Ordinal))
            {
                FailWaitLocked("policy-mismatch", $"Peer {sender} returned a different policy hash.");
                return;
            }

            if (!ack.Accepted)
            {
                FailWaitLocked(string.IsNullOrWhiteSpace(ack.ErrorCode) ? "peer-rejected" : ack.ErrorCode,
                    string.IsNullOrWhiteSpace(ack.ErrorDetail)
                        ? $"Peer {sender} rejected the policy."
                        : ack.ErrorDetail);
                return;
            }

            _waitingPeers.Remove(sender);
            RemovePendingAbortsForAcceptedPolicyLocked(sender, ack.Sequence);
            Plugin.Logger.Info($"[multiplayer] ack peer={sender} remaining={_waitingPeers.Count} " +
                               $"attempt={_waitAttempt}");
            if (_waitingPeers.Count == 0)
            {
                kind = _waitKind;
                if (CanResumeWaitingLobby(_waitingLobby, _waitKind))
                {
                    if (string.Equals(kind, "load", StringComparison.Ordinal))
                        CaptureLoadOutcomeLocked();
                    Plugin.Logger.Info($"[multiplayer] handshake complete kind={kind} attempt={_waitAttempt}");
                    resume = _resume;
                    ClearWaitLocked();
                }
                else
                {
                    abandon = true;
                    QueueAbortLocked(_waitingPolicy.PolicyHash, "lobby-not-resumable");
                    ClearWaitLocked();
                    PolicyStore.ClearAll();
                }
            }
        }

        if (abandon)
        {
            Plugin.Logger.Info($"[multiplayer] handshake finished without a resumable lobby kind={kind} " +
                               $"peer={sender} attempt={ack.AttemptId}");
            return;
        }
        Resume(resume);
    }

    private static void OnRetry(string kind, string attemptId)
    {
        lock (Gate)
        {
            if (!_waiting || !string.Equals(_waitAttempt, attemptId, StringComparison.Ordinal) ||
                !string.Equals(_waitKind, kind, StringComparison.Ordinal))
                return;
        }

        OnMain(() =>
        {
            INetGameService? net = null;
            lock (Gate)
            {
                if (!_waiting || !string.Equals(_waitAttempt, attemptId, StringComparison.Ordinal) ||
                    !string.Equals(_waitKind, kind, StringComparison.Ordinal))
                    return;
                net = _sessionNet;
            }
            if (net is null)
                return;
            TrySendPending(net);
        });
    }

    private static void OnTimeout(string kind, string attemptId)
    {
        lock (Gate)
        {
            if (!_waiting || !string.Equals(_waitAttempt, attemptId, StringComparison.Ordinal) ||
                !string.Equals(_waitKind, kind, StringComparison.Ordinal))
                return;
        }

        OnMain(() =>
        {
            lock (Gate)
            {
                if (!_waiting || !string.Equals(_waitAttempt, attemptId, StringComparison.Ordinal) ||
                    !string.Equals(_waitKind, kind, StringComparison.Ordinal))
                    return;
                FailWaitLocked("timeout", "Timed out waiting for every client to accept the policy.");
            }
        });
    }

    private static void CompleteWait()
    {
        Action? resume;
        var kind = string.Empty;
        lock (Gate)
        {
            if (!_waiting)
                return;
            if (!CanResumeWaitingLobby(_waitingLobby, _waitKind))
            {
                kind = _waitKind;
                QueueAbortLocked(_waitingPolicy?.PolicyHash ?? string.Empty, "lobby-not-resumable");
                ClearWaitLocked();
                PolicyStore.ClearAll();
                Plugin.Logger.Info($"[multiplayer] handshake completed without a resumable lobby kind={kind}");
                return;
            }
            if (string.Equals(_waitKind, "load", StringComparison.Ordinal))
                CaptureLoadOutcomeLocked();
            resume = _resume;
            ClearWaitLocked();
        }

        Resume(resume);
    }

    private static void Resume(Action? resume)
    {
        if (resume is null)
            return;

        _resuming = true;
        try
        {
            resume();
        }
        catch (Exception ex)
        {
            Plugin.Logger.Error($"[multiplayer] resume original failed: {ex}");
            ShowError("internal-error", ex.Message);
        }
        finally
        {
            _resuming = false;
        }
    }

    private static void FailWait(string code, string detail)
    {
        lock (Gate)
            FailWaitLocked(code, detail);
    }

    private static void FailWaitLocked(string code, string detail)
    {
        if (!_waiting)
            return;

        var kind = _waitKind;
        var clearPolicy = kind is "start" or "load";
        var peers = _waitingPeers.ToArray();
        if (clearPolicy)
            QueueAbortLocked(_waitingPolicy?.PolicyHash ?? string.Empty, code);
        ClearWaitLocked();
        if (clearPolicy)
            PolicyStore.ClearAll();
        if (kind == "rejoin")
        {
            var net = _sessionNet ?? RunManager.Instance?.NetService;
            if (net is not null)
                foreach (var peer in peers)
                    Disconnect(net, peer, code, showError: false);
        }

        Plugin.Logger.Warn($"[multiplayer] policy handshake failed code={code}: {detail}");
        ShowError(code, detail);
    }

    private static void ClearWaitLocked()
    {
        _waiting = false;
        _waitingPolicy = null;
        _waitingPeers.Clear();
        _sentPeers.Clear();
        _resume = null;
        _waitKind = string.Empty;
        _waitingLobby = null;
        _waitAttempt = string.Empty;
        _waitSequence = 0;
        _timeout?.Dispose();
        _timeout = null;
        _retry?.Dispose();
        _retry = null;
    }

    private static void QueueAbortLocked(string policyHash, string reason)
    {
        QueueAbortLocked(_hostSessionId, _waitSequence, _waitAttempt, policyHash, _sentPeers, reason);
    }

    private static void QueueAbortLocked(string hostSessionId, long sequence, string attemptId, string policyHash,
        IEnumerable<ulong> peers, string reason)
    {
        if (string.IsNullOrEmpty(hostSessionId) || sequence <= 0 || string.IsNullOrEmpty(attemptId))
            return;
        if (!string.Equals(hostSessionId, _hostSessionId, StringComparison.Ordinal))
            return;
        var net = _sessionNet;
        if (net is null || net.Type != NetGameType.Host)
            return;
        var targets = peers.Where(peer => peer != net.NetId).ToHashSet();
        if (targets.Count == 0)
            return;

        var pending = _pendingAborts.FirstOrDefault(item =>
            item.Sequence == sequence && item.HostSessionId == hostSessionId &&
            string.Equals(item.AttemptId, attemptId, StringComparison.Ordinal));
        if (pending is null)
        {
            pending = new PendingAbort
            {
                HostSessionId = hostSessionId,
                Sequence = sequence,
                AttemptId = attemptId,
                PolicyHash = policyHash,
                Reason = reason,
                QueuedAt = System.Environment.TickCount64,
            };
            _pendingAborts.Add(pending);
        }
        pending.Peers.UnionWith(targets);
        SendAbortRecordLocked(pending);
        if (_abortRetry is null)
            _abortRetry = new System.Threading.Timer(_ => OnAbortRetry(), null, AbortRetryMilliseconds,
                AbortRetryMilliseconds);
    }

    private static bool SendAbortRecordLocked(PendingAbort pending)
    {
        var net = _sessionNet;
        if (net is null || net.Type != NetGameType.Host ||
            !string.Equals(pending.HostSessionId, _hostSessionId, StringComparison.Ordinal))
            return false;

        var abort = new Abort
        {
            SchemaVersion = ProtocolSchema,
            HostSessionId = pending.HostSessionId,
            Sequence = pending.Sequence,
            AttemptId = pending.AttemptId,
            PolicyHash = pending.PolicyHash,
            Reason = pending.Reason,
        };
        var sent = false;
        foreach (var peer in pending.Peers.ToArray())
        {
            try
            {
                if (!RitsuLibSidecarSessionManager.CanSendToPeer(peer))
                    continue;
                if (RitsuLibSidecarTypedMessageRegistry.SendToPeer(net, peer, AbortDescriptor, abort))
                    sent = true;
            }
            catch (Exception ex)
            {
                Plugin.Logger.Warn($"[multiplayer] abort send failed peer={peer}: {ex.Message}");
            }
        }
        return sent;
    }

    private static void OnAbortRetry()
    {
        OnMain(RetryPendingAborts);
    }

    private static void RetryPendingAborts()
    {
        Dictionary<ulong, (long Sequence, string Attempt)>? expired = null;
        INetGameService? net = null;
        long generation;
        lock (Gate)
        {
            generation = _sessionGeneration;
            if (_pendingAborts.Count == 0)
            {
                _abortRetry?.Dispose();
                _abortRetry = null;
                return;
            }
            net = _sessionNet;
            if (net is null || net.Type != NetGameType.Host)
                return;

            var now = System.Environment.TickCount64;
            foreach (var pending in _pendingAborts.ToArray())
            {
                if (!string.Equals(pending.HostSessionId, _hostSessionId, StringComparison.Ordinal))
                {
                    _pendingAborts.Remove(pending);
                    continue;
                }
                if (now - pending.QueuedAt < TimeoutMilliseconds)
                {
                    SendAbortRecordLocked(pending);
                    continue;
                }

                expired ??= new Dictionary<ulong, (long, string)>();
                foreach (var peer in pending.Peers)
                    expired[peer] = (pending.Sequence, pending.AttemptId);
                _pendingAborts.Remove(pending);
            }

            if (_pendingAborts.Count == 0)
            {
                _abortRetry?.Dispose();
                _abortRetry = null;
            }
        }

        if (expired is null || net is null)
            return;
        lock (Gate)
        {
            if (generation != _sessionGeneration)
                return;
        }
        foreach (var (peer, item) in expired)
        {
            Plugin.Logger.Warn($"[multiplayer] abort was not acknowledged peer={peer} seq={item.Sequence} " +
                               $"attempt={item.Attempt}; disconnecting peer");
            Disconnect(net, peer, "policy-cleanup-timeout", showError: false);
        }
        ShowError("policy-cleanup-timeout",
            "A player did not confirm removal of the previous multiplayer policy. The host disconnected that player.");
    }

    private static void RemovePendingAbortsForPeerLocked(ulong peer)
    {
        if (_pendingAborts.Count == 0)
            return;
        foreach (var pending in _pendingAborts.ToArray())
        {
            pending.Peers.Remove(peer);
            if (pending.Peers.Count == 0)
                _pendingAborts.Remove(pending);
        }
        if (_pendingAborts.Count == 0)
        {
            _abortRetry?.Dispose();
            _abortRetry = null;
        }
    }

    private static void RemovePendingAbortsForAcceptedPolicyLocked(ulong peer, long sequence)
    {
        if (_pendingAborts.Count == 0)
            return;
        foreach (var pending in _pendingAborts.ToArray())
        {
            if (pending.Sequence > sequence)
                continue;
            pending.Peers.Remove(peer);
            if (pending.Peers.Count == 0)
                _pendingAborts.Remove(pending);
        }
        if (_pendingAborts.Count == 0)
        {
            _abortRetry?.Dispose();
            _abortRetry = null;
        }
    }

    private static void RemovePeerFromCleanupLocked(ulong peer)
    {
        RemovePendingAbortsForPeerLocked(peer);
        _pendingLoad?.Peers.Remove(peer);
    }

    private static void ResetPendingAbortsLocked()
    {
        _pendingAborts.Clear();
        _abortRetry?.Dispose();
        _abortRetry = null;
    }

    private static void OnAbortAckReceived(RitsuLibSidecarTypedDispatchContext<AbortAck> context)
    {
        var ack = context.Message;
        var sender = context.SenderNetId;
        var generation = Volatile.Read(ref _sessionGeneration);
        OnMain(() => ApplyAbortAckForGeneration(ack, sender, context.IsHostIngest, generation));
    }

    private static void ApplyAbortAckForGeneration(AbortAck ack, ulong sender, bool hostIngest, long generation)
    {
        lock (Gate)
        {
            if (generation != _sessionGeneration || !hostIngest || ack.SchemaVersion != ProtocolSchema ||
                string.IsNullOrWhiteSpace(ack.AttemptId) ||
                !string.Equals(ack.HostSessionId, _hostSessionId, StringComparison.Ordinal))
                return;
            var pending = _pendingAborts.FirstOrDefault(item =>
                item.Sequence == ack.Sequence && item.HostSessionId == ack.HostSessionId &&
                string.Equals(item.AttemptId, ack.AttemptId, StringComparison.Ordinal) &&
                string.Equals(item.PolicyHash, ack.PolicyHash, StringComparison.Ordinal));
            if (pending is null || !pending.Peers.Remove(sender))
                return;
            Plugin.Logger.Info($"[multiplayer] abort acknowledged peer={sender} seq={ack.Sequence} " +
                               $"attempt={ack.AttemptId}");
            if (pending.Peers.Count == 0)
                _pendingAborts.Remove(pending);
            if (_pendingAborts.Count == 0)
            {
                _abortRetry?.Dispose();
                _abortRetry = null;
            }
        }
    }

    private static void CaptureLoadOutcomeLocked()
    {
        if (!_waiting || _waitingPolicy is null || _waitingLobby is null ||
            !string.Equals(_waitKind, "load", StringComparison.Ordinal))
            return;
        _pendingLoad = new LoadOutcome
        {
            HostSessionId = _hostSessionId,
            Sequence = _waitSequence,
            AttemptId = _waitAttempt,
            PolicyHash = _waitingPolicy.PolicyHash,
            Lobby = _waitingLobby,
            Peers = new HashSet<ulong>(_sentPeers),
            Generation = _sessionGeneration,
        };
    }

    public static void OnLoadAttemptStarted(LoadRunLobby lobby, Task task)
    {
        LoadOutcome? outcome;
        lock (Gate)
        {
            outcome = _pendingLoad;
            if (outcome is null || !ReferenceEquals(outcome.Lobby, lobby) || outcome.TaskAttached ||
                outcome.Started || outcome.Generation != _sessionGeneration)
                return;
            outcome.TaskAttached = true;
        }
        _ = task.ContinueWith(completed => OnLoadAttemptTaskCompleted(lobby, completed),
            CancellationToken.None, TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
    }

    private static void OnLoadAttemptTaskCompleted(LoadRunLobby lobby, Task task)
    {
        if (!OnMain(() => ApplyLoadAttemptResult(lobby, task)))
            Plugin.Logger.Warn("[multiplayer] load result could not be posted to the main loop");
    }

    private static void ApplyLoadAttemptResult(LoadRunLobby lobby, Task task)
    {
        var cancelled = false;
        var reason = task.IsFaulted ? "load-check-failed" : "load-denied";
        lock (Gate)
        {
            var outcome = _pendingLoad;
            if (outcome is null || !ReferenceEquals(outcome.Lobby, lobby) ||
                outcome.Generation != _sessionGeneration || !outcome.TaskAttached || !task.IsCompleted)
                return;
            if (outcome.Started)
            {
                _pendingLoad = null;
                return;
            }
            if (task.IsCompletedSuccessfully && IsBeginningRun(lobby))
                return;

            _pendingLoad = null;
            PolicyStore.ClearAll();
            QueueAbortLocked(outcome.HostSessionId, outcome.Sequence, outcome.AttemptId, outcome.PolicyHash,
                outcome.Peers, reason);
            cancelled = true;
        }

        if (cancelled)
        {
            Plugin.Logger.Warn($"[multiplayer] load attempt did not start; policy cancelled reason={reason}");
            if (task.IsFaulted)
            {
                Plugin.Logger.Warn($"[multiplayer] load readiness check faulted: " +
                                   task.Exception?.GetBaseException().Message);
            }
        }
    }

    public static void OnLoadRunBegan(LoadRunLobby lobby)
    {
        lock (Gate)
        {
            if (_pendingLoad is { } outcome && ReferenceEquals(outcome.Lobby, lobby) &&
                outcome.Generation == _sessionGeneration)
            {
                outcome.Started = true;
                _pendingLoad = null;
            }
        }
    }

    private static void OnHelloReceived(RitsuLibSidecarTypedDispatchContext<SessionHello> context)
    {
        var hello = context.Message;
        var sender = context.SenderNetId;
        var generation = Volatile.Read(ref _sessionGeneration);
        OnMain(() => ApplySessionHelloForGeneration(hello, sender, context.IsHostIngest, generation));
    }

    private static void ApplySessionHelloForGeneration(SessionHello hello, ulong sender, bool hostIngest,
        long generation)
    {
        lock (Gate)
        {
            if (generation != _sessionGeneration || !hostIngest || hello.SchemaVersion != ProtocolSchema ||
                string.IsNullOrWhiteSpace(hello.Nonce))
                return;
            var net = _sessionNet;
            if (net is null || net.Type != NetGameType.Host)
                return;
            EnsureHostSessionIdLocked(net);
            try
            {
                if (!RitsuLibSidecarSessionManager.CanSendToPeer(sender))
                    return;
                var reply = new SessionHelloReply
                {
                    SchemaVersion = ProtocolSchema,
                    Nonce = hello.Nonce,
                    HostSessionId = _hostSessionId,
                    HostNetId = net.NetId,
                };
                if (!RitsuLibSidecarTypedMessageRegistry.SendToPeer(net, sender, HelloReplyDescriptor, reply))
                    Plugin.Logger.Warn($"[multiplayer] session hello reply failed peer={sender}");
            }
            catch (Exception ex)
            {
                Plugin.Logger.Warn($"[multiplayer] session hello reply failed peer={sender}: {ex.Message}");
            }
        }
    }

    private static void OnHelloReplyReceived(RitsuLibSidecarTypedDispatchContext<SessionHelloReply> context)
    {
        var reply = context.Message;
        var sender = context.SenderNetId;
        var generation = Volatile.Read(ref _sessionGeneration);
        OnMain(() => ApplySessionHelloReplyForGeneration(reply, sender, context.IsHostIngest, generation));
    }

    private static void ApplySessionHelloReplyForGeneration(SessionHelloReply reply, ulong sender,
        bool hostIngest, long generation)
    {
        lock (Gate)
        {
            if (generation != _sessionGeneration || hostIngest || reply.SchemaVersion != ProtocolSchema ||
                string.IsNullOrWhiteSpace(reply.Nonce) || string.IsNullOrWhiteSpace(reply.HostSessionId))
                return;
            var net = _sessionNet;
            if (net is null || net.Type != NetGameType.Client || _clientHostSessionId.Length != 0)
                return;
            if (!string.Equals(reply.Nonce, _clientHelloNonce, StringComparison.Ordinal))
            {
                Plugin.Logger.Info("[multiplayer] ignored session hello reply with a stale nonce");
                return;
            }
            if (reply.HostNetId != sender)
            {
                Plugin.Logger.Warn($"[multiplayer] session hello reply sender mismatch sender={sender} " +
                                   $"host={reply.HostNetId}");
                return;
            }
            _clientHostSessionId = reply.HostSessionId;
            _clientHelloNonce = string.Empty;
            DisposeHelloTimerLocked();
            Plugin.Logger.Info($"[multiplayer] host session confirmed host-session={reply.HostSessionId} " +
                               $"epoch={_sessionEpoch}");
            var deferred = _deferredPolicies
                .Where(item => item.Generation == generation &&
                               string.Equals(item.Envelope.HostSessionId, reply.HostSessionId, StringComparison.Ordinal))
                .ToList();
            _deferredPolicies.Clear();
            foreach (var item in deferred)
                ApplyReceivedPolicyForGeneration(item.Envelope, item.Sender, item.HostIngest, item.Generation);
        }
    }

    private static void RememberDeferredPolicyLocked(PolicyEnvelope envelope, ulong sender, bool hostIngest,
        long generation)
    {
        var exists = _deferredPolicies.Any(item =>
            item.Generation == generation && item.Sender == sender &&
            string.Equals(item.Envelope.HostSessionId, envelope.HostSessionId, StringComparison.Ordinal) &&
            item.Envelope.Sequence == envelope.Sequence &&
            string.Equals(item.Envelope.AttemptId, envelope.AttemptId, StringComparison.Ordinal));
        if (exists)
            return;
        if (_deferredPolicies.Count >= MaxDeferredPolicies)
            _deferredPolicies.RemoveAt(0);
        _deferredPolicies.Add(new DeferredPolicy
        {
            Envelope = envelope,
            Sender = sender,
            HostIngest = hostIngest,
            Generation = generation,
        });
    }

    private static void PrepareClientHelloLocked()
    {
        _deferredPolicies.Clear();
        _clientAttemptId = string.Empty;
        _clientAttemptSequence = 0;
        _clientHostSessionId = string.Empty;
        _clientHelloNonce = Guid.NewGuid().ToString("N");
        _helloLogged = false;
        DisposeHelloTimerLocked();
        RestartHelloTimerLocked();
    }

    private static void RestartHelloTimerLocked()
    {
        if (_sessionNet is null || _sessionNet.Type != NetGameType.Client ||
            _clientHelloNonce.Length == 0 || _clientHostSessionId.Length != 0)
            return;
        _helloAttemptsRemaining = HelloAttemptsPerBurst;
        if (_helloTimer is not null)
            return;
        var generation = _sessionGeneration;
        var nonce = _clientHelloNonce;
        _helloTimer = new System.Threading.Timer(_ => OnHelloTimer(generation, nonce), null, 0,
            HelloRetryMilliseconds);
    }

    private static void DisposeHelloTimerLocked()
    {
        _helloTimer?.Dispose();
        _helloTimer = null;
    }

    private static void OnHelloTimer(long generation, string nonce)
    {
        var schedule = false;
        lock (Gate)
        {
            if (generation != _sessionGeneration || !string.Equals(nonce, _clientHelloNonce, StringComparison.Ordinal) ||
                _clientHostSessionId.Length != 0)
                return;
            if (_helloAttemptsRemaining <= 0)
            {
                DisposeHelloTimerLocked();
                Plugin.Logger.Info("[multiplayer] session hello retries paused until another policy arrives");
                return;
            }
            _helloAttemptsRemaining--;
            schedule = true;
        }

        if (schedule)
            OnMain(() => SendSessionHello(generation, nonce));
    }

    private static void SendSessionHello(long generation, string nonce)
    {
        lock (Gate)
        {
            if (generation != _sessionGeneration || !string.Equals(nonce, _clientHelloNonce, StringComparison.Ordinal) ||
                _clientHostSessionId.Length != 0)
                return;
            var net = _sessionNet;
            if (net is null || net.Type != NetGameType.Client)
                return;
            try
            {
                var hello = new SessionHello { SchemaVersion = ProtocolSchema, Nonce = nonce };
                var sent = RitsuLibSidecarTypedMessageRegistry.SendToHost(net, HelloDescriptor, hello);
                if (sent && !_helloLogged)
                {
                    _helloLogged = true;
                    Plugin.Logger.Info($"[multiplayer] client session hello sent epoch={_sessionEpoch}");
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger.Warn($"[multiplayer] session hello send failed: {ex.Message}");
            }
        }
    }

    private static void EnsureHostSessionIdLocked(INetGameService? net)
    {
        if (net is null || net.Type != NetGameType.Host)
            return;
        if (_hostSessionId.Length != 0 && ReferenceEquals(_hostSessionNet, net))
            return;
        _hostSessionId = Guid.NewGuid().ToString("N");
        _hostSessionNet = net;
    }

    private static void AdvanceSessionGenerationLocked()
    {
        unchecked
        {
            _sessionGeneration++;
        }
    }

    private static void ClearRuntimeForSessionChangeLocked()
    {
        _deferredPolicies.Clear();
        ClearWaitLocked();
        ResetPendingAbortsLocked();
        _pendingLoad = null;
        _clientAttemptId = string.Empty;
        _clientAttemptSequence = 0;
        _clientHostSessionId = string.Empty;
        _clientHelloNonce = string.Empty;
        _helloLogged = false;
        DisposeHelloTimerLocked();
    }

    private static void InvokeOriginal(MethodBase original, object target, object?[]? args)
    {
        original.Invoke(target, args);
    }

    private static void BindSession(INetGameService net)
    {
        lock (Gate)
        {
            var epoch = RitsuLibSidecarSessionManager.Epoch;
            if (!ReferenceEquals(_sessionNet, net) || _sessionEpoch != epoch)
            {
                var stale = _sessionNet is not null || PolicyStore.HasOverride ||
                            _clientHelloNonce.Length != 0;
                if (stale)
                {
                    ClearRuntimeForSessionChangeLocked();
                    AdvanceSessionGenerationLocked();
                }
                _sessionNet = net;
                _sessionEpoch = epoch;
                if (net.Type == NetGameType.Host)
                {
                    _hostSessionId = Guid.NewGuid().ToString("N");
                    _hostSessionNet = net;
                }
                else
                {
                    _hostSessionId = string.Empty;
                    _hostSessionNet = null;
                }
                if (stale)
                {
                    PolicyStore.ClearAll();
                    Plugin.Logger.Info($"[multiplayer] host bind replaced an earlier session epoch={epoch}");
                }
            }
            EnsureHostSessionIdLocked(net);
        }
    }

    private static void OnSessionBound(SidecarSessionBoundEvent evt)
    {
        bool stale;
        var clientPrepared = false;
        lock (Gate)
        {
            var hadPolicy = PolicyStore.HasOverride;
            stale = (_sessionNet is not null &&
                     (!ReferenceEquals(_sessionNet, evt.NetService) || _sessionEpoch != evt.Epoch)) ||
                    (_sessionNet is null && hadPolicy);
            if (stale)
            {
                ClearRuntimeForSessionChangeLocked();
                AdvanceSessionGenerationLocked();
                _hostSessionId = string.Empty;
                _hostSessionNet = null;
                PolicyStore.ClearAll();
            }
            _sessionNet = evt.NetService;
            _sessionEpoch = evt.Epoch;
            if (evt.NetService.Type == NetGameType.Host)
            {
                EnsureHostSessionIdLocked(evt.NetService);
            }
            else if (evt.NetService.Type == NetGameType.Client)
            {
                _hostSessionId = string.Empty;
                _hostSessionNet = null;
                if (stale || _clientHelloNonce.Length == 0)
                {
                    PrepareClientHelloLocked();
                    clientPrepared = true;
                }
            }
        }

        if (stale)
            Plugin.Logger.Info($"[multiplayer] session changed epoch={evt.Epoch}; old policy overlay cleared");
        if (clientPrepared)
            Plugin.Logger.Info($"[multiplayer] client session waiting for host confirmation epoch={evt.Epoch}");
    }

    private static void OnSessionUnbound()
    {
        lock (Gate)
        {
            ClearRuntimeForSessionChangeLocked();
            AdvanceSessionGenerationLocked();
            _sessionNet = null;
            _sessionEpoch = 0;
            _hostSessionId = string.Empty;
            _hostSessionNet = null;
            PolicyStore.ClearAll();
        }
        Plugin.Logger.Info("[multiplayer] session unbound; policy overlay cleared");
    }

    private static void OnRunEnded()
    {
        lock (Gate)
        {
            ClearWaitLocked();
            ResetPendingAbortsLocked();
            _pendingLoad = null;
            _deferredPolicies.Clear();
            _clientAttemptId = string.Empty;
            AdvanceSessionGenerationLocked();
            PolicyStore.ClearAll();
            if (_sessionNet is { Type: NetGameType.Client } && _clientHostSessionId.Length == 0 &&
                _clientHelloNonce.Length > 0)
            {
                DisposeHelloTimerLocked();
                RestartHelloTimerLocked();
            }
        }
        Plugin.Logger.Info("[multiplayer] run ended; policy overlay cleared");
    }

    private static void Disconnect(INetGameService net, ulong peer, string errorCode, bool showError = true)
    {
        try
        {
            if (net is INetHostGameService host)
                InvokeHostDisconnect(host, peer);
        }
        catch (Exception ex)
        {
            Plugin.Logger.Warn($"[multiplayer] disconnect peer={peer} failed: {ex.Message}");
        }

        if (showError)
            ShowError(errorCode, $"Peer {peer} could not complete the policy handshake.");
    }

    private static void InvokeHostDisconnect(INetHostGameService host, ulong peer)
    {
        // The fourth optional debugReason parameter was added after 0.111.1. Calling
        // the interface directly binds one signature at compile time and fails with
        // MissingMethodException when that build runs on the other supported game.
        var method = typeof(INetHostGameService)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public)
            .Where(candidate => candidate.Name == "DisconnectClient")
            .Select(candidate => new { Method = candidate, Parameters = candidate.GetParameters() })
            .Where(candidate => candidate.Parameters.Length >= 3 &&
                                candidate.Parameters[0].ParameterType == typeof(ulong) &&
                                candidate.Parameters[1].ParameterType == typeof(NetError) &&
                                candidate.Parameters[2].ParameterType == typeof(bool))
            .OrderBy(candidate => candidate.Parameters.Length)
            .Select(candidate => candidate.Method)
            .FirstOrDefault()
            ?? throw new MissingMethodException(typeof(INetHostGameService).FullName, "DisconnectClient");
        var parameters = method.GetParameters();
        var arguments = new object?[parameters.Length];
        arguments[0] = peer;
        arguments[1] = NetError.InternalError;
        arguments[2] = false;
        for (var index = 3; index < parameters.Length; index++)
        {
            if (!parameters[index].HasDefaultValue)
                throw new MissingMethodException(typeof(INetHostGameService).FullName,
                    "DisconnectClient with compatible parameters");
            arguments[index] = parameters[index].DefaultValue;
        }
        method.Invoke(host, arguments);
    }

    private static bool OnMain(Action action)
    {
        try
        {
            if (RitsuLibSidecarGodotMainLoopScheduling.TryPostToMainLoop(action))
                return true;
        }
        catch (Exception ex)
        {
            Plugin.Logger.Warn($"[multiplayer] main-loop post failed: {ex.Message}");
        }
        Plugin.Logger.Warn("[multiplayer] main loop is unavailable; the action was not run on the calling thread");
        return false;
    }

    private static void ShowError(string code, string detail)
    {
        try
        {
            var title = Localization.Resolve("cmi.multiplayer.error.title", "Multiplayer isolation");
            var body = Localization.Resolve("cmi.multiplayer.error." + code,
                           "Multiplayer isolation could not start this run.") +
                       "\n" + detail;
            Plugin.Logger.Warn($"[multiplayer] error code={code}: {detail}");
            var popup = NErrorPopup.Create(title, body, false);
            if (popup is not null)
                NModalContainer.Instance?.Add(popup);
        }
        catch (Exception ex)
        {
            Plugin.Logger.Warn($"[multiplayer] error popup failed: {ex.Message}");
        }
    }

    private readonly record struct PlayerInput(ulong NetId, string CharacterModelId, string? OwnerModId,
        bool IsVanilla)
    {
        public PlayerPolicy Policy() => new()
        {
            NetId = NetId,
            CharacterModelId = CharacterModelId,
            OwnerModId = OwnerModId,
            IsVanilla = IsVanilla,
        };
    }
}
