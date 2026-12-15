using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Threading;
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
    private const int TimeoutMilliseconds = 10000;

    private sealed class PolicyEnvelope
    {
        public int SchemaVersion { get; set; } = 1;
        public long Sequence { get; set; }
        public string AttemptId { get; set; } = string.Empty;
        public RunPolicy Policy { get; set; } = new();
    }

    private sealed class Ack
    {
        public int SchemaVersion { get; set; } = 1;
        public long Sequence { get; set; }
        public string AttemptId { get; set; } = string.Empty;
        public string PolicyHash { get; set; } = string.Empty;
        public bool Accepted { get; set; }
        public string ErrorCode { get; set; } = string.Empty;
        public string ErrorDetail { get; set; } = string.Empty;
    }

    private sealed class Abort
    {
        public int SchemaVersion { get; set; } = 1;
        public long Sequence { get; set; }
        public string AttemptId { get; set; } = string.Empty;
        public string PolicyHash { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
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
        if (!BeginWait(policy, PeerIds(lobby.NetService, lobby.Players, static player => player.id), resume,
                "start", lobby))
            return true;

        PolicyStore.SetHostPolicy(policy);
        if (_waitingPeers.Count == 0)
        {
            CompleteWait();
            return true;
        }

        TrySendPending(lobby.NetService);
        return true;
    }

    public static void InvalidatePending(string reason)
    {
        lock (Gate)
        {
            if (!_waiting)
                return;
            var clearPolicy = _waitKind is "start" or "load";
            var policyHash = _waitingPolicy?.PolicyHash ?? string.Empty;
            Plugin.Logger.Info($"[multiplayer] pending policy invalidated reason={reason} kind={_waitKind}");
            if (clearPolicy)
                SendAbortLocked(policyHash, reason);
            ClearWaitLocked();
            if (clearPolicy)
                PolicyStore.ClearAll();
        }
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
                ClearWaitLocked();
                PolicyStore.ClearAll();
                Plugin.Logger.Info($"[multiplayer] handshake abandoned after rebuild had no remote peers " +
                                   $"peer={peerId} reason={reason}");
                return;
            }
            SendAbortLocked(oldPolicy?.PolicyHash ?? string.Empty, reason);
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
        if (!BeginWait(policy, PeerIds(lobby.NetService, lobby.Players, static player => player.id), resume,
                "load", lobby))
            return true;

        PolicyStore.SetHostPolicy(policy);
        if (_waitingPeers.Count == 0)
        {
            CompleteWait();
            return true;
        }

        TrySendPending(lobby.NetService);
        return true;
    }

    public static bool GateRejoin(RunLobby lobby, ClientRejoinRequestMessage message, ulong senderId,
        MethodBase original)
    {
        if (_resuming)
            return false;
        var net = RunManager.Instance?.NetService;
        if (net is null || net.Type != NetGameType.Host)
            return false;
        if (PolicyStore.HostPolicy is not { } policy)
            return false;
        var resume = () => InvokeOriginal(original, lobby, [message, senderId]);
        if (!BeginWait(policy, [senderId], resume, "rejoin", lobby))
        {
            Disconnect(net, senderId, "rejoin-busy");
            return true;
        }

        lock (Gate)
        {
            if (!_waiting || _waitingPolicy is null ||
                !string.Equals(_waitKind, "rejoin", StringComparison.Ordinal) ||
                !ReferenceEquals(_waitingLobby, lobby))
                return true;
            if (!RitsuLibSidecarSessionManager.CanSendToPeer(senderId))
            {
                FailWaitLocked("sidecar-unavailable", $"Peer {senderId} is not Sidecar-capable.");
                return true;
            }

            var envelope = EnvelopeLocked();
            if (!RitsuLibSidecarTypedMessageRegistry.SendToPeer(net, senderId, PolicyDescriptor, envelope))
            {
                FailWaitLocked("peer-missing", $"Policy send to peer {senderId} failed.");
                return true;
            }

            _sentPeers.Add(senderId);
            Plugin.Logger.Info($"[multiplayer] rejoin policy sent peer={senderId} hash={policy.PolicyHash} " +
                               $"attempt={envelope.AttemptId}");
        }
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
            SchemaVersion = 1,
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

    private static void ApplyReceivedPolicyForGeneration(PolicyEnvelope envelope, ulong sender,
        bool hostIngest, long generation)
    {
        if (generation != Volatile.Read(ref _sessionGeneration))
        {
            Plugin.Logger.Info("[multiplayer] ignored policy from an earlier session");
            return;
        }
        ApplyReceivedPolicy(envelope, sender, hostIngest);
    }

    private static void ApplyReceivedPolicy(PolicyEnvelope envelope, ulong sender, bool hostIngest)
    {
        try
        {
            var net = _sessionNet ?? RunManager.Instance?.NetService;
            if (hostIngest || net is null || net.Type != NetGameType.Client)
                return;
            var policy = envelope.Policy;
            if (envelope.SchemaVersion != 1 || envelope.Sequence <= 0 ||
                string.IsNullOrWhiteSpace(envelope.AttemptId) || policy is null)
            {
                Plugin.Logger.Warn("[multiplayer] policy envelope rejected: protocol-mismatch");
                return;
            }
            if (policy.HostNetId != sender)
            {
                Plugin.Logger.Warn($"[multiplayer] policy sender mismatch sender={sender} host={policy.HostNetId}");
                return;
            }

            bool stale;
            bool sameAttempt;
            lock (Gate)
            {
                stale = IsStaleClientPolicyLocked(envelope.Sequence, envelope.AttemptId);
                sameAttempt = envelope.Sequence == _clientAttemptSequence &&
                              string.Equals(_clientAttemptId, envelope.AttemptId, StringComparison.Ordinal);
            }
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
                    lock (Gate)
                    {
                        _clientAttemptId = string.Empty;
                        _clientAttemptSequence = envelope.Sequence;
                    }
                }
                SendAck(net, envelope.Sequence, envelope.AttemptId, policy, false, result,
                    "Policy validation failed.");
                Plugin.Logger.Warn($"[multiplayer] policy rejected code={result} hash={policy.PolicyHash} " +
                                   $"attempt={envelope.AttemptId}");
                return;
            }

            PolicyStore.SetClientReplica(policy);
            lock (Gate)
            {
                _clientAttemptId = envelope.AttemptId;
                _clientAttemptSequence = envelope.Sequence;
            }
            SendAck(net, envelope.Sequence, envelope.AttemptId, policy, true, "ok", string.Empty);
            Plugin.Logger.Info($"[multiplayer] policy applied origin=client hash={policy.PolicyHash} " +
                               $"active={policy.Active} isolated=[{string.Join(",", policy.IsolatedModIds)}] " +
                               $"seq={envelope.Sequence} attempt={envelope.AttemptId}");
        }
        catch (Exception ex)
        {
            Plugin.Logger.Error($"[multiplayer] apply policy failed: {ex}");
        }
    }

    private static void SendAck(INetGameService net, long sequence, string attemptId, RunPolicy policy,
        bool accepted, string errorCode, string detail)
    {
        var ack = new Ack
        {
            SchemaVersion = 1,
            Sequence = sequence,
            AttemptId = attemptId,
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

    private static void ApplyAbortForGeneration(Abort abort, bool hostIngest, long generation)
    {
        if (generation != Volatile.Read(ref _sessionGeneration))
        {
            Plugin.Logger.Info("[multiplayer] ignored abort from an earlier session");
            return;
        }
        ApplyAbort(abort, hostIngest);
    }

    private static void ApplyAbort(Abort abort, bool hostIngest)
    {
        if (hostIngest)
            return;
        if (abort.SchemaVersion != 1)
        {
            Plugin.Logger.Warn($"[multiplayer] ignored abort with unsupported schema={abort.SchemaVersion} " +
                               $"attempt={abort.AttemptId} seq={abort.Sequence}");
            return;
        }
        var clear = false;
        lock (Gate)
        {
            if (abort.Sequence < _clientAttemptSequence)
            {
                Plugin.Logger.Info($"[multiplayer] ignored stale abort attempt={abort.AttemptId}");
                return;
            }
            if (abort.Sequence > _clientAttemptSequence)
            {
                _clientAttemptId = string.Empty;
                _clientAttemptSequence = abort.Sequence;
                clear = true;
            }
            else
            {
                if (_clientAttemptId.Length == 0 ||
                    !string.Equals(_clientAttemptId, abort.AttemptId, StringComparison.Ordinal))
                    return;
                if (PolicyStore.Override is { } current &&
                    !string.Equals(current.PolicyHash, abort.PolicyHash, StringComparison.Ordinal))
                    return;
                _clientAttemptId = string.Empty;
                clear = true;
            }
        }
        if (!clear)
            return;
        PolicyStore.ClearAll();
        Plugin.Logger.Warn($"[multiplayer] policy aborted by host reason={abort.Reason} " +
                           $"attempt={abort.AttemptId} seq={abort.Sequence}");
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
        OnMain(() => ApplyAck(ack, sender, context.IsHostIngest));
    }

    private static void ApplyAck(Ack ack, ulong sender, bool hostIngest)
    {
        Action? resume = null;
        var abandon = false;
        var kind = string.Empty;
        lock (Gate)
        {
            if (!hostIngest || !_waiting || _waitingPolicy is null || !_waitingPeers.Contains(sender))
                return;

            if (ack.SchemaVersion != 1 || ack.Sequence != _waitSequence)
            {
                Plugin.Logger.Info($"[multiplayer] ignored ack with wrong schema or sequence peer={sender} " +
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
            Plugin.Logger.Info($"[multiplayer] ack peer={sender} remaining={_waitingPeers.Count} " +
                               $"attempt={_waitAttempt}");
            if (_waitingPeers.Count == 0)
            {
                kind = _waitKind;
                if (CanResumeWaitingLobby(_waitingLobby, _waitKind))
                {
                    Plugin.Logger.Info($"[multiplayer] handshake complete kind={kind} attempt={_waitAttempt}");
                    resume = _resume;
                    ClearWaitLocked();
                }
                else
                {
                    abandon = true;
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
            lock (Gate)
            {
                if (!_waiting || !string.Equals(_waitAttempt, attemptId, StringComparison.Ordinal) ||
                    !string.Equals(_waitKind, kind, StringComparison.Ordinal))
                    return;
            }

            var net = _sessionNet ?? RunManager.Instance?.NetService;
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
                ClearWaitLocked();
                PolicyStore.ClearAll();
                Plugin.Logger.Info($"[multiplayer] handshake completed without a resumable lobby kind={kind}");
                return;
            }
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
            SendAbortLocked(_waitingPolicy?.PolicyHash ?? string.Empty, code);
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

    private static void SendAbortLocked(string policyHash, string reason)
    {
        var net = _sessionNet ?? RunManager.Instance?.NetService;
        if (net is null)
            return;

        var abort = new Abort
        {
            SchemaVersion = 1,
            Sequence = _waitSequence,
            AttemptId = _waitAttempt,
            PolicyHash = policyHash,
            Reason = reason,
        };
        foreach (var peer in _sentPeers)
        {
            try
            {
                if (RitsuLibSidecarSessionManager.CanSendToPeer(peer))
                    RitsuLibSidecarTypedMessageRegistry.SendToPeer(net, peer, AbortDescriptor, abort);
            }
            catch (Exception ex)
            {
                Plugin.Logger.Warn($"[multiplayer] abort send failed peer={peer}: {ex.Message}");
            }
        }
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

    private static void InvokeOriginal(MethodBase original, object target, object?[]? args)
    {
        original.Invoke(target, args);
    }

    private static void BindSession(INetGameService net)
    {
        _sessionNet = net;
        _sessionEpoch = RitsuLibSidecarSessionManager.Epoch;
    }

    private static void OnSessionBound(SidecarSessionBoundEvent evt)
    {
        var hadPolicy = PolicyStore.HasOverride;
        bool stale;
        lock (Gate)
        {
            stale = (_sessionNet is not null &&
                     (!ReferenceEquals(_sessionNet, evt.NetService) || _sessionEpoch != evt.Epoch)) ||
                    (_sessionNet is null && hadPolicy);
            _sessionNet = evt.NetService;
            _sessionEpoch = evt.Epoch;
            if (stale)
            {
                ClearWaitLocked();
                _clientAttemptId = string.Empty;
                _clientAttemptSequence = 0;
                unchecked
                {
                    _sessionGeneration++;
                }
            }
        }

        if (!stale)
            return;

        PolicyStore.ClearAll();
        Plugin.Logger.Info($"[multiplayer] session changed epoch={evt.Epoch}; old policy overlay cleared");
    }

    private static void OnSessionUnbound()
    {
        _sessionNet = null;
        _sessionEpoch = 0;
        lock (Gate)
        {
            ClearWaitLocked();
            _clientAttemptId = string.Empty;
            _clientAttemptSequence = 0;
            unchecked
            {
                _sessionGeneration++;
            }
        }
        PolicyStore.ClearAll();
        Plugin.Logger.Info("[multiplayer] session unbound; policy overlay cleared");
    }

    private static void OnRunEnded()
    {
        lock (Gate)
        {
            ClearWaitLocked();
            _clientAttemptId = string.Empty;
            _clientAttemptSequence = 0;
            unchecked
            {
                _sessionGeneration++;
            }
        }
        PolicyStore.ClearAll();
        Plugin.Logger.Info("[multiplayer] run ended; policy overlay cleared");
    }

    private static void Disconnect(INetGameService net, ulong peer, string errorCode, bool showError = true)
    {
        try
        {
            if (net is INetHostGameService host)
                host.DisconnectClient(peer, NetError.InternalError, false);
        }
        catch (Exception ex)
        {
            Plugin.Logger.Warn($"[multiplayer] disconnect peer={peer} failed: {ex.Message}");
        }

        if (showError)
            ShowError(errorCode, $"Peer {peer} could not complete the policy handshake.");
    }

    private static void OnMain(Action action)
    {
        if (RitsuLibSidecarGodotMainLoopScheduling.TryPostToMainLoop(action))
            return;
        action();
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
