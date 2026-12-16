using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Multiplayer.Game.Lobby;
using MegaCrit.Sts2.Core.Runs;

namespace MultiplayerStateProbe;

internal static partial class StateTests
{
    private const BindingFlags StaticAny = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
    private const BindingFlags InstanceAny = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    private static Type _service = null!;
    private static Type _policyType = null!;
    private static Type _playerType = null!;
    private static Type _ackType = null!;
    private static Type _abortType = null!;
    private static Type _envelopeType = null!;
    private static Type _abortAckType = null!;
    private static Type _helloReplyType = null!;
    private static Type _sessionBoundEventType = null!;
    private static Type _store = null!;
    private static Type _patches = null!;

    public static int RunAll()
    {
        var failed = 0;
        var passed = 0;
        try
        {
            Bind();
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPStateProbe] bind exception: {ex}");
            return 1;
        }

        (string Name, Action Body)[] cases =
        [
            ("normal-ack-resumes-once", NormalAckResumesOnce),
            ("retry-same-hash-ignores-old-ack-callbacks", RetrySameHashIgnoresOldAckAndCallbacks),
            ("client-abort-requires-current-attempt", ClientAbortRequiresCurrentAttempt),
            ("player-joined-invalidates-start-and-load", PlayerJoinedInvalidatesStartAndLoad),
            ("last-peer-leave-start-and-load", LastPeerLeaveStartAndLoad),
            ("load-acked-peer-leave-then-last-leave", LoadAckedPeerLeaveThenLastLeave),
            ("load-acked-peer-leave-then-last-ack", LoadAckedPeerLeaveThenLastAck),
            ("last-ack-without-live-lobby-clears", LastAckWithoutLiveLobbyClears),
            ("rejoin-preserves-host-policy", RejoinPreservesHostPolicy),
            ("ack-requires-current-sequence-and-schema", AckRequiresCurrentSequenceAndSchema),
            ("settings-snapshot-invalidate-race", SettingsSnapshotInvalidateRace),
            ("context-view-keeps-immutable-snapshot", ContextViewKeepsImmutableSnapshot),
            ("policy-publication-is-serialized", PolicyPublicationIsSerialized),
            ("card-source-snapshot-retries-on-policy-change", CardSourceSnapshotRetriesOnPolicyChange),
            ("card-pool-empty-fault-returns-unfiltered", CardPoolEmptyFaultReturnsUnfiltered),
            ("filter-failure-log-resets-per-policy-epoch", FailureLogResetsPerPolicyEpoch),
            ("session-hello-rejects-old-session-after-reset", SessionHelloRejectsOldSessionAfterReset),
            ("deferred-policy-applies-only-after-session-confirmation", DeferredPolicyAppliesAfterConfirmation),
            ("deferred-policy-from-other-host-session-is-discarded", DeferredPolicyOtherHostDiscarded),
            ("deferred-policy-buffer-is-bounded-and-cleared", DeferredPolicyBufferBoundedAndCleared),
            ("host-ack-requires-current-host-session", HostAckRequiresCurrentHostSession),
            ("ack-generation-is-checked-after-main-loop-dispatch", AckGenerationIsCheckedAfterMainLoopDispatch),
            ("main-loop-post-failure-does-not-run-action-inline", MainLoopPostFailureDoesNotRunActionInline),
            ("load-denial-cancels-peers-and-overlay", LoadDenialCancelsPeersAndOverlay),
            ("load-success-keeps-policy-and-clears-pending", LoadSuccessKeepsPolicyAndClearsPending),
            ("character-change-restarts-start-handshake", CharacterChangeRestartsStartHandshake),
            ("abort-retries-until-ack-or-new-policy", AbortRetriesUntilAckOrNewPolicy),
            ("run-end-preserves-same-session-confirmation", RunEndPreservesSameSessionConfirmation),
            ("abort-timeout-disconnects-unacknowledged-peer", AbortTimeoutDisconnectsUnacknowledgedPeer),
            ("old-save-pending-event-list-is-not-rewritten", OldSavePendingEventListIsNotRewritten),
            ("load-real-harmony-hooks-observe-result", LoadRealHarmonyHooksObserveResult),
            ("load-begin-prefix-clears-pending-result", LoadBeginPrefixClearsPendingResult),
            ("character-change-real-postfix-restarts-wait", CharacterChangeRealPostfixRestartsWait),
        ];

        foreach (var (name, body) in cases)
        {
            var before = _checks;
            try
            {
                Reset();
                body();
                passed++;
                GD.Print($"[MPStateProbe] state name={name} result=PASS checks={_checks - before}");
            }
            catch (Exception ex)
            {
                failed++;
                Reset();
                GD.PrintErr($"[MPStateProbe] state name={name} result=FAIL {ex.GetType().Name}: {ex.Message}");
            }
        }

        GD.Print($"[MPStateProbe] state complete pass={passed} fail={failed} checks={_checks}");
        return failed == 0 ? 0 : 1;
    }

    private static int _checks;
    private static int _ackProbeCount;

    private static void Bind()
    {
        var cmi = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(assembly => assembly.GetName().Name == "CharacterModIsolation")
            ?? throw new InvalidOperationException("CharacterModIsolation assembly not loaded");
        _service = cmi.GetType("CharacterModIsolation.MultiplayerPolicyService", true)!;
        _policyType = cmi.GetType("CharacterModIsolation.RunPolicy", true)!;
        _playerType = cmi.GetType("CharacterModIsolation.PlayerPolicy", true)!;
        _ackType = _service.GetNestedType("Ack", BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("Ack type missing");
        _abortType = _service.GetNestedType("Abort", BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("Abort type missing");
        _envelopeType = _service.GetNestedType("PolicyEnvelope", BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("PolicyEnvelope type missing");
        _abortAckType = _service.GetNestedType("AbortAck", BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("AbortAck type missing");
        _helloReplyType = _service.GetNestedType("SessionHelloReply", BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("SessionHelloReply type missing");
        _sessionBoundEventType = AppDomain.CurrentDomain.GetAssemblies()
            .Select(assembly => assembly.GetType("STS2RitsuLib.Networking.Sidecar.SidecarSessionBoundEvent"))
            .FirstOrDefault(type => type is not null)
            ?? throw new InvalidOperationException("SidecarSessionBoundEvent type missing");
        _store = cmi.GetType("CharacterModIsolation.PolicyStore", true)!;
        _patches = cmi.GetType("CharacterModIsolation.Patches.MultiplayerPatches", true)!;
        BindRuntime(cmi);
    }

    private static void Check(bool condition, string message)
    {
        _checks++;
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void AckProbePostfix() => Interlocked.Increment(ref _ackProbeCount);

    private static void Reset()
    {
        Call(_service, "DisposeHelloTimerLocked");
        Call(_service, "ClearWaitLocked");
        Call(_service, "ResetPendingAbortsLocked");
        ((System.Collections.IList)GetStatic("_deferredPolicies")!).Clear();
        Interlocked.Exchange(ref _ackProbeCount, 0);
        Call(_store, "ClearAll");
        SetStatic("_sessionNet", null);
        SetStatic("_sessionEpoch", 0L);
        SetStatic("_hostSessionId", string.Empty);
        SetStatic("_hostSessionNet", null);
        SetStatic("_clientHostSessionId", string.Empty);
        SetStatic("_clientHelloNonce", string.Empty);
        SetStatic("_helloTimer", null);
        SetStatic("_helloAttemptsRemaining", 0);
        SetStatic("_helloLogged", false);
        SetStatic("_pendingLoad", null);
        SetStatic("_resuming", false);
        SetStatic("_clientAttemptId", string.Empty);
        SetStatic("_clientAttemptSequence", 0L);
        SetStatic("_attemptSequence", 0L);
        SetStatic("_sessionGeneration", 0L);
        SetStatic("_hostSessionId", "probe-host-session");
    }

    private static object? Call(Type type, string name, params object?[] args)
    {
        var methods = type.GetMethods(StaticAny)
            .Where(method => method.Name == name && method.GetParameters().Length == args.Length)
            .ToArray();
        if (methods.Length != 1)
            throw new MissingMethodException(type.FullName, name);
        try
        {
            return methods[0].Invoke(null, args);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            throw ex.InnerException;
        }
    }

    private static object? GetStatic(string name)
    {
        return (_service.GetField(name, StaticAny) ??
                throw new MissingFieldException(_service.FullName, name)).GetValue(null);
    }

    private static void SetStatic(string name, object? value)
    {
        var field = _service.GetField(name, StaticAny) ??
                    throw new MissingFieldException(_service.FullName, name);
        field.SetValue(null, value);
    }

    private static object NewPolicy(params ulong[] ids)
    {
        var policy = Activator.CreateInstance(_policyType, true)!;
        var players = Array.CreateInstance(_playerType, ids.Length);
        for (var index = 0; index < ids.Length; index++)
        {
            var player = Activator.CreateInstance(_playerType, true)!;
            SetProperty(player, "NetId", ids[index]);
            SetProperty(player, "CharacterModelId", $"state-probe-{ids[index]}");
            SetProperty(player, "IsVanilla", true);
            players.SetValue(player, index);
        }
        SetProperty(policy, "Players", players);
        SetProperty(policy, "HostNetId", ids[0]);
        _policyType.GetMethod("Seal", BindingFlags.Public | BindingFlags.Instance)!.Invoke(policy, null);
        return policy;
    }

    private static string PolicyHash(object policy) => (string)GetProperty(policy, "PolicyHash")!;

    private static object NewAck(long sequence, string attemptId, string policyHash, bool accepted, int schema = 2,
        string? hostSessionId = null)
    {
        var ack = Activator.CreateInstance(_ackType, true)!;
        SetProperty(ack, "SchemaVersion", schema);
        SetProperty(ack, "HostSessionId", hostSessionId ?? (string)GetStatic("_hostSessionId")!);
        SetProperty(ack, "Sequence", sequence);
        SetProperty(ack, "AttemptId", attemptId);
        SetProperty(ack, "PolicyHash", policyHash);
        SetProperty(ack, "Accepted", accepted);
        SetProperty(ack, "ErrorCode", string.Empty);
        SetProperty(ack, "ErrorDetail", string.Empty);
        return ack;
    }

    private static object NewAbort(long sequence, string attemptId, string policyHash, int schema = 2,
        string? hostSessionId = null)
    {
        var abort = Activator.CreateInstance(_abortType, true)!;
        SetProperty(abort, "SchemaVersion", schema);
        SetProperty(abort, "HostSessionId", hostSessionId ?? (string)GetStatic("_hostSessionId")!);
        SetProperty(abort, "Sequence", sequence);
        SetProperty(abort, "AttemptId", attemptId);
        SetProperty(abort, "PolicyHash", policyHash);
        SetProperty(abort, "Reason", "state-probe");
        return abort;
    }

    private static object NewEnvelope(long sequence, string attemptId, object policy, string hostSessionId)
    {
        var envelope = Activator.CreateInstance(_envelopeType, true)!;
        SetProperty(envelope, "SchemaVersion", 2);
        SetProperty(envelope, "HostSessionId", hostSessionId);
        SetProperty(envelope, "Sequence", sequence);
        SetProperty(envelope, "AttemptId", attemptId);
        SetProperty(envelope, "Policy", policy);
        return envelope;
    }

    private static object NewAbortAck(long sequence, string attemptId, string policyHash, string hostSessionId,
        int schema = 2)
    {
        var ack = Activator.CreateInstance(_abortAckType, true)!;
        SetProperty(ack, "SchemaVersion", schema);
        SetProperty(ack, "HostSessionId", hostSessionId);
        SetProperty(ack, "Sequence", sequence);
        SetProperty(ack, "AttemptId", attemptId);
        SetProperty(ack, "PolicyHash", policyHash);
        return ack;
    }

    private static object NewHelloReply(string nonce, string hostSessionId, ulong hostNetId, int schema = 2)
    {
        var reply = Activator.CreateInstance(_helloReplyType, true)!;
        SetProperty(reply, "SchemaVersion", schema);
        SetProperty(reply, "Nonce", nonce);
        SetProperty(reply, "HostSessionId", hostSessionId);
        SetProperty(reply, "HostNetId", hostNetId);
        return reply;
    }

    private static object NewValidPolicy(params ulong[] ids)
    {
        var policy = NewPolicy(ids);
        var identity = _policyType.Assembly.GetType("CharacterModIsolation.RunPolicyIdentity", true)!;
        SetProperty(policy, "GameVersion", Call(identity, "GameVersion"));
        SetProperty(policy, "CmiVersion", Call(identity, "CmiVersion"));
        SetProperty(policy, "RitsuLibVersion", Call(identity, "RitsuLibVersion"));
        SetProperty(policy, "ModSetHash", Call(identity, "ModSetHash"));
        SetProperty(policy, "Active", true);
        SetProperty(policy, "MasterEnabled", true);
        _policyType.GetMethod("Seal", BindingFlags.Public | BindingFlags.Instance)!.Invoke(policy, null);
        return policy;
    }

    private static long Generation() => (long)GetStatic("_sessionGeneration")!;

    private static void RaiseSessionBound(INetGameService net, long epoch)
    {
        var evt = Activator.CreateInstance(_sessionBoundEventType, net, epoch)
                  ?? throw new InvalidOperationException("could not create session-bound event");
        Call(_service, "OnSessionBound", evt);
        Call(_service, "DisposeHelloTimerLocked");
    }

    private static void SetClientSession(ulong id = 1001, string hostSession = "probe-host-session")
    {
        SetStatic("_sessionNet", NewNetProxy(NetGameType.Client, id));
        SetStatic("_sessionEpoch", 1L);
        SetStatic("_clientHostSessionId", hostSession);
    }

    private static void SetHostSession(ulong id = 1, string hostSession = "probe-host-session")
    {
        var net = NewNetProxy(NetGameType.Host, id);
        SetStatic("_sessionNet", net);
        SetStatic("_sessionEpoch", 1L);
        SetStatic("_hostSessionId", hostSession);
        SetStatic("_hostSessionNet", net);
    }

    private static object? GetProperty(object target, string name) =>
        target.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance)?.GetValue(target);

    private static void SetProperty(object target, string name, object? value)
    {
        var property = target.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance) ??
                       throw new MissingMemberException(target.GetType().FullName, name);
        property.SetValue(target, value);
    }

    private static bool BeginWait(object policy, ulong[] peers, Action resume, string kind, object lobby)
    {
        return (bool)Call(_service, "BeginWait", policy, peers, resume, kind, lobby)!;
    }

    private static void ApplyAck(string attemptId, string policyHash, ulong sender, bool accepted = true,
        long? sequence = null, int schema = 2)
    {
        Call(_service, "ApplyAck", NewAck(sequence ?? WaitSequence(), attemptId, policyHash, accepted, schema),
            sender, true);
    }

    private static void SetHostPolicy(object policy) => Call(_store, "SetHostPolicy", policy);

    private static void SetClientReplica(object policy) => Call(_store, "SetClientReplica", policy);

    private static bool HasOverride() => (bool)(_store.GetProperty("HasOverride", StaticAny)?.GetValue(null)
                                                ?? throw new MissingMemberException(_store.FullName, "HasOverride"));

    private static HashSet<ulong> WaitingPeers() => (HashSet<ulong>)GetStatic("_waitingPeers")!;

    private static HashSet<ulong> SentPeers() => (HashSet<ulong>)GetStatic("_sentPeers")!;

    private static bool IsWaiting() => (bool)GetStatic("_waiting")!;

    private static int DeferredPolicyCount() =>
        ((System.Collections.ICollection)GetStatic("_deferredPolicies")!).Count;

    private static string AttemptId() => (string)GetStatic("_waitAttempt")!;

    private static long WaitSequence() => (long)GetStatic("_waitSequence")!;

    private static void NormalAckResumesOnce()
    {
        var lobby = NewStartLobby(true, 1, 1001);
        var policy = NewPolicy(1, 1001);
        SetHostPolicy(policy);
        var resumes = 0;
        Check(BeginWait(policy, [1001], () => resumes++, "start", lobby), "begin wait");
        Check(IsWaiting() && AttemptId().Length > 0 && WaitSequence() > 0, "pending attempt identity");
        var attempt = AttemptId();
        var sequence = WaitSequence();
        ApplyAck(attempt, PolicyHash(policy), 1001, sequence: sequence);
        Check(!IsWaiting(), "ack completes wait");
        Check(resumes == 1, $"expected one resume, got {resumes}");
        Check(HasOverride(), "host overlay remains for the run");
        ApplyAck(attempt, PolicyHash(policy), 1001, sequence: sequence);
        Check(resumes == 1, "duplicate ack must not resume again");
    }

    private static void AckRequiresCurrentSequenceAndSchema()
    {
        var lobby = NewStartLobby(true, 1, 1001);
        var policy = NewPolicy(1, 1001);
        var resumes = 0;
        Check(BeginWait(policy, [1001], () => resumes++, "start", lobby), "begin wait");
        var attempt = AttemptId();
        var sequence = WaitSequence();
        var hash = PolicyHash(policy);

        ApplyAck(attempt, hash, 1001, sequence: sequence + 1);
        Check(IsWaiting() && resumes == 0, "ack with wrong sequence must be ignored");
        ApplyAck(attempt, hash, 1001, sequence: sequence, schema: 1);
        Check(IsWaiting() && resumes == 0, "ack with unsupported schema must be ignored");
        ApplyAck("", hash, 1001, sequence: sequence);
        Check(IsWaiting() && resumes == 0, "ack without current attempt must be ignored");
        ApplyAck(attempt, hash, 1001, sequence: sequence);
        Check(!IsWaiting() && resumes == 1, "matching sequence, schema and attempt completes once");
    }

    private static void RetrySameHashIgnoresOldAckAndCallbacks()
    {
        var lobby = NewStartLobby(true, 1, 1001);
        var policy = NewPolicy(1, 1001);
        var resumes = 0;
        Check(BeginWait(policy, [1001], () => resumes++, "start", lobby), "first wait");
        var oldAttempt = AttemptId();
        var oldSequence = WaitSequence();
        var hash = PolicyHash(policy);
        Call(_service, "ClearWaitLocked");
        Check(!IsWaiting() && AttemptId().Length == 0, "cleared wait has no identity");

        Check(BeginWait(policy, [1001], () => resumes++, "start", lobby), "second wait");
        var newAttempt = AttemptId();
        Check(newAttempt.Length > 0 && newAttempt != oldAttempt, "retry has a new attempt id");
        Check(WaitSequence() > oldSequence, "retry advances sequence");
        Check(PolicyHash(policy) == hash, "same policy keeps the same content hash");

        ApplyAck(oldAttempt, hash, 1001, sequence: oldSequence);
        Check(IsWaiting() && AttemptId() == newAttempt && resumes == 0, "old ack must be ignored");
        Call(_service, "OnTimeout", "start", oldAttempt);
        Call(_service, "OnRetry", "start", oldAttempt);
        Check(IsWaiting() && AttemptId() == newAttempt && resumes == 0,
            "old timeout/retry callbacks must not touch the new wait");

        ApplyAck(newAttempt, hash, 1001, sequence: WaitSequence());
        Check(!IsWaiting() && resumes == 1, "current ack completes exactly once");
    }

    private static void ClientAbortRequiresCurrentAttempt()
    {
        SetClientSession();
        var policy = NewPolicy(1, 1001);
        var hash = PolicyHash(policy);
        SetClientReplica(policy);
        SetStatic("_clientAttemptId", "attempt-current");
        SetStatic("_clientAttemptSequence", 5L);
        Call(_service, "ApplyAbort", NewAbort(5, "attempt-old", hash), false);
        Check(HasOverride() && (string)GetStatic("_clientAttemptId")! == "attempt-current",
            "old abort must not clear current replica");
        Call(_service, "ApplyAbort", NewAbort(5, "attempt-current", "different-hash"), false);
        Check(HasOverride(), "current abort still checks policy hash");
        Call(_service, "ApplyAbort", NewAbort(5, "attempt-current", hash, schema: 1), false);
        Check(HasOverride() && (string)GetStatic("_clientAttemptId")! == "attempt-current",
            "unsupported abort schema must be ignored");
        Call(_service, "ApplyAbort", NewAbort(5, "attempt-current", hash), false);
        Check(!HasOverride() && (string)GetStatic("_clientAttemptId")! == string.Empty,
            "current abort clears the replica");

        Reset();
        SetClientSession();
        SetClientReplica(policy);
        SetStatic("_clientAttemptId", "attempt-5");
        SetStatic("_clientAttemptSequence", 5L);
        Call(_service, "ApplyAbort", NewAbort(6, "attempt-6", "any-hash"), false);
        Check(!HasOverride() && (string)GetStatic("_clientAttemptId")! == string.Empty &&
              (long)GetStatic("_clientAttemptSequence")! == 6L,
            "newer abort advances the tombstone and clears the older replica");
        Check((bool)Call(_service, "IsStaleClientPolicy", 6L, "attempt-6")!,
            "same-sequence policy is stale after an abort");
        Check(!(bool)Call(_service, "IsStaleClientPolicy", 7L, "attempt-7")!,
            "a newer sequence is still accepted after an abort");
        Call(_service, "ApplyAbort", NewAbort(5, "attempt-5", hash), false);
        Check((long)GetStatic("_clientAttemptSequence")! == 6L, "older abort cannot rewind the tombstone");
    }

    private static void PlayerJoinedInvalidatesStartAndLoad()
    {
        foreach (var kind in new[] { "start", "load" })
        {
            Reset();
            var lobby = kind == "start"
                ? (object)NewStartLobby(true, 1, 1001)
                : NewLoadLobby(true, 1, 1001);
            var policy = kind == "load" ? NewPolicy(1, 1001, 1002) : NewPolicy(1, 1001);
            SetHostPolicy(policy);
            var resumes = 0;
            Check(BeginWait(policy, [1001], () => resumes++, kind, lobby), $"{kind} first wait");
            var oldAttempt = AttemptId();
            var oldSequence = WaitSequence();
            var oldHash = PolicyHash(policy);
            SentPeers().Add(1001);
            Call(_patches, kind == "start" ? "StartLobbyJoinedPostfix" : "LoadLobbyJoinedPostfix", lobby);
            Check(IsWaiting() && HasOverride(), $"{kind} unchanged roster must not invalidate");

            AddPeer(lobby, 1002, false);
            Call(_patches, kind == "start" ? "StartLobbyJoinedPostfix" : "LoadLobbyJoinedPostfix", lobby);
            Check(!IsWaiting() && !HasOverride() && resumes == 0,
                $"{kind} joined peer invalidates old wait and overlay");

            SetPeerReady(lobby, 1002, true);
            var newPolicy = kind == "load" ? policy : NewPolicy(1, 1001, 1002);
            if (kind == "load")
                Check(PolicyHash(newPolicy) == oldHash, "load late join keeps the same policy content hash");
            SetHostPolicy(newPolicy);
            Check(BeginWait(newPolicy, [1001, 1002], () => resumes++, kind, lobby), $"{kind} replacement wait");
            var newAttempt = AttemptId();
            var newSequence = WaitSequence();
            Check(newAttempt != oldAttempt, $"{kind} replacement has new attempt");
            ApplyAck(oldAttempt, oldHash, 1001, sequence: oldSequence);
            Check(IsWaiting() && resumes == 0, $"{kind} old ack cannot finish replacement wait");
            ApplyAck(newAttempt, PolicyHash(newPolicy), 1001, sequence: newSequence);
            Check(IsWaiting(), $"{kind} wait still needs new peer ack");
            ApplyAck(newAttempt, PolicyHash(newPolicy), 1002, sequence: newSequence);
            Check(!IsWaiting() && resumes == 1, $"{kind} both current acks resume once");
        }
    }

    private static void LastPeerLeaveStartAndLoad()
    {
        foreach (var kind in new[] { "start", "load" })
        {
            Reset();
            var lobby = kind == "start"
                ? (object)NewStartLobby(true, 1, 1001)
                : NewLoadLobby(true, 1, 1001);
            var policy = NewPolicy(1, 1001);
            SetHostPolicy(policy);
            var resumes = 0;
            Check(BeginWait(policy, [1001], () => resumes++, kind, lobby), $"{kind} begin");
            SentPeers().Add(1001);
            RemovePeer(lobby, 1001);
            Call(_service, "PeerLeft", lobby, 1001UL, "probe-last-peer");
            Check(!IsWaiting() && AttemptId().Length == 0, $"{kind} wait cleared");
            Check(!HasOverride(), $"{kind} host overlay cleared");
            Check(resumes == 0, $"{kind} original method must not resume");
        }
    }

    private static void LoadAckedPeerLeaveThenLastLeave()
    {
        var lobby = NewLoadLobby(true, 1, 1001, 1002);
        var policy = NewPolicy(1, 1001, 1002);
        SetHostPolicy(policy);
        var resumes = 0;
        Check(BeginWait(policy, [1001, 1002], () => resumes++, "load", lobby), "begin load wait");
        var attempt = AttemptId();
        SentPeers().Add(1001);
        SentPeers().Add(1002);
        ApplyAck(attempt, PolicyHash(policy), 1001);
        Check(IsWaiting() && WaitingPeers().SetEquals([1002UL]), "first peer acked");
        RemovePeer(lobby, 1001);
        Call(_service, "PeerLeft", lobby, 1001UL, "probe-acked-left");
        Check(IsWaiting() && WaitingPeers().SetEquals([1002UL]), "acked third-party leave keeps wait");
        Check(SentPeers().SetEquals([1002UL]), "acked departed peer removed from sent set");
        RemovePeer(lobby, 1002);
        Call(_service, "PeerLeft", lobby, 1002UL, "probe-last-left");
        Check(!IsWaiting() && !HasOverride() && resumes == 0,
            "last waiting peer leaving clears wait and overlay without resume");
    }

    private static void LoadAckedPeerLeaveThenLastAck()
    {
        var lobby = NewLoadLobby(true, 1, 1001, 1002);
        var policy = NewPolicy(1, 1001, 1002);
        SetHostPolicy(policy);
        var resumes = 0;
        Check(BeginWait(policy, [1001, 1002], () => resumes++, "load", lobby), "begin load wait");
        var attempt = AttemptId();
        var hash = PolicyHash(policy);
        SentPeers().Add(1001);
        SentPeers().Add(1002);
        ApplyAck(attempt, hash, 1001);
        RemovePeer(lobby, 1001);
        Call(_service, "PeerLeft", lobby, 1001UL, "probe-acked-left");
        Check(IsWaiting() && SentPeers().SetEquals([1002UL]), "wait still valid for remaining host and peer");
        ApplyAck(attempt, hash, 1002);
        Check(!IsWaiting() && resumes == 1 && HasOverride(),
            "remaining host and ready peer make the original load method resumable");
    }

    private static void LastAckWithoutLiveLobbyClears()
    {
        var lobby = NewStartLobby(true, 1, 1001);
        var policy = NewPolicy(1, 1001);
        SetHostPolicy(policy);
        var resumes = 0;
        Check(BeginWait(policy, [1001], () => resumes++, "start", lobby), "begin start wait");
        var attempt = AttemptId();
        var hash = PolicyHash(policy);
        SentPeers().Add(1001);
        RemovePeer(lobby, 1001);
        ApplyAck(attempt, hash, 1001);
        Check(!IsWaiting() && !HasOverride() && resumes == 0,
            "completion without a live remote lobby clears overlay instead of no-op resume");
    }

    private static void RejoinPreservesHostPolicy()
    {
        var lobby = new object();
        var policy = NewPolicy(1, 1001, 1002);
        SetHostPolicy(policy);
        var resumes = 0;
        Check(BeginWait(policy, [1002], () => resumes++, "rejoin", lobby), "begin rejoin wait");
        SentPeers().Add(1002);
        Call(_service, "PeerLeft", lobby, 1001UL, "probe-third-party");
        Check(IsWaiting() && WaitingPeers().SetEquals([1002UL]) && HasOverride(),
            "third-party leave must not cancel rejoin or clear the run policy");
        Call(_service, "PeerLeft", lobby, 1002UL, "probe-rejoin-target-left");
        Check(!IsWaiting() && resumes == 0, "rejoin target leave clears only the wait");
        Check(HasOverride(), "rejoin target leave preserves the active host policy");
    }

    private static void SessionHelloRejectsOldSessionAfterReset()
    {
        RaiseSessionBound(NewNetProxy(NetGameType.Client, 1001), 10);
        var oldNonce = (string)GetStatic("_clientHelloNonce")!;
        Check(oldNonce.Length > 0, "first client session creates a hello nonce");
        Check((string)GetStatic("_clientHostSessionId")! == string.Empty,
            "new client session has no confirmed host session");
        Call(_service, "ApplySessionHelloReplyForGeneration",
            NewHelloReply(oldNonce, "host-session-old", 1), 1UL, false, Generation());
        Check((string)GetStatic("_clientHostSessionId")! == "host-session-old",
            "matching nonce confirms the old host session");

        var oldPolicy = NewValidPolicy(1, 1001);
        Call(_service, "ApplyReceivedPolicyForGeneration",
            NewEnvelope(1, "attempt-old", oldPolicy, "host-session-old"), 1UL, false, Generation());
        Check(HasOverride() && (string)GetStatic("_clientAttemptId")! == "attempt-old",
            "confirmed old session applies its policy");

        Call(_service, "OnSessionUnbound");
        Check(!HasOverride() && (string)GetStatic("_clientHostSessionId")! == string.Empty,
            "session unbind clears the replica and confirmed host session");

        RaiseSessionBound(NewNetProxy(NetGameType.Client, 1001), 20);
        var newNonce = (string)GetStatic("_clientHelloNonce")!;
        Check(newNonce.Length > 0 && newNonce != oldNonce, "new session uses a fresh hello nonce");

        Call(_service, "ApplyReceivedPolicyForGeneration",
            NewEnvelope(2, "attempt-stale", NewValidPolicy(1, 1001), "host-session-old"), 1UL, false,
            Generation());
        Check(!HasOverride(), "old policy is rejected before the new host session is confirmed");
        Call(_service, "ApplySessionHelloReplyForGeneration",
            NewHelloReply(oldNonce, "host-session-old", 1), 1UL, false, Generation());
        Check((string)GetStatic("_clientHostSessionId")! == string.Empty,
            "stale hello reply cannot confirm the new session");
        Call(_service, "ApplySessionHelloReplyForGeneration",
            NewHelloReply(newNonce, "host-session-new", 1), 1UL, false, Generation());
        Check((string)GetStatic("_clientHostSessionId")! == "host-session-new",
            "current nonce confirms the new host session");

        Call(_service, "ApplyReceivedPolicyForGeneration",
            NewEnvelope(3, "attempt-old-late", NewValidPolicy(1, 1001), "host-session-old"), 1UL, false,
            Generation());
        Check(!HasOverride(), "old-host policy is rejected after the new session is confirmed");
        Call(_service, "ApplyAbortForGeneration",
            NewAbort(3, "attempt-old-late", PolicyHash(oldPolicy), hostSessionId: "host-session-old"), false,
            Generation());
        Check(!HasOverride() && (string)GetStatic("_clientHostSessionId")! == "host-session-new",
            "old-host abort cannot affect the new session");

        var freshPolicy = NewValidPolicy(1, 1001);
        Call(_service, "ApplyReceivedPolicyForGeneration",
            NewEnvelope(4, "attempt-new", freshPolicy, "host-session-new"), 1UL, false, Generation());
        Check(HasOverride() && (string)GetStatic("_clientAttemptId")! == "attempt-new",
            "fresh host-session policy applies");
    }

    private static void DeferredPolicyAppliesAfterConfirmation()
    {
        RaiseSessionBound(NewNetProxy(NetGameType.Client, 1001), 10);
        var nonce = (string)GetStatic("_clientHelloNonce")!;
        var policy = NewValidPolicy(1, 1001);
        var envelope = NewEnvelope(1, "attempt-early", policy, "probe-host-session");
        Interlocked.Exchange(ref _ackProbeCount, 0);

        Call(_service, "ApplyReceivedPolicyForGeneration", envelope, 1UL, false, Generation());
        Check(DeferredPolicyCount() == 1, "policy before confirmation is held for the pending session");
        Check(!HasOverride() && _ackProbeCount == 0, "held policy creates no overlay and sends no ack");
        Check((long)GetStatic("_clientAttemptSequence")! == 0L &&
              (string)GetStatic("_clientAttemptId")! == string.Empty,
            "held policy does not advance the client attempt");

        Call(_service, "ApplySessionHelloReplyForGeneration",
            NewHelloReply("wrong-nonce", "probe-host-session", 1), 1UL, false, Generation());
        Check(DeferredPolicyCount() == 1 && !HasOverride() && _ackProbeCount == 0,
            "wrong hello nonce keeps the policy held and never applies it");

        Call(_service, "ApplySessionHelloReplyForGeneration",
            NewHelloReply(nonce, "probe-host-session", 1), 1UL, false, Generation());
        Check((string)GetStatic("_clientHostSessionId")! == "probe-host-session",
            "matching hello nonce confirms the host session");
        Check(DeferredPolicyCount() == 0, "confirmation drains the deferred policy buffer");
        Check(HasOverride() && PolicyHash(CurrentOverride()!) == PolicyHash(policy),
            "confirmed host session applies the same deferred policy");
        Check(_ackProbeCount == 1, "deferred policy sends one ack only after confirmation");
        Check((string)GetStatic("_clientAttemptId")! == "attempt-early" &&
              (long)GetStatic("_clientAttemptSequence")! == 1L,
            "deferred policy advances the client attempt after confirmation");
    }

    private static void DeferredPolicyOtherHostDiscarded()
    {
        RaiseSessionBound(NewNetProxy(NetGameType.Client, 1001), 10);
        var nonce = (string)GetStatic("_clientHelloNonce")!;
        var oldPolicy = NewValidPolicy(1, 1001);
        Interlocked.Exchange(ref _ackProbeCount, 0);
        Call(_service, "ApplyReceivedPolicyForGeneration",
            NewEnvelope(1, "attempt-old", oldPolicy, "host-old"), 1UL, false, Generation());
        Check(DeferredPolicyCount() == 1, "policy from the previous host session was held");

        Call(_service, "ApplySessionHelloReplyForGeneration",
            NewHelloReply(nonce, "host-current", 1), 1UL, false, Generation());
        Check(DeferredPolicyCount() == 0 && !HasOverride() && _ackProbeCount == 0,
            "confirmation of another host session discards the held policy without applying or acking");
        var currentPolicy = NewValidPolicy(1, 1001);
        Call(_service, "ApplyReceivedPolicyForGeneration",
            NewEnvelope(1, "attempt-current", currentPolicy, "host-current"), 1UL, false, Generation());
        Check(HasOverride() && PolicyHash(CurrentOverride()!) == PolicyHash(currentPolicy) &&
              _ackProbeCount == 1,
            "matching policy after confirmation applies normally");
    }

    private static void DeferredPolicyBufferBoundedAndCleared()
    {
        RaiseSessionBound(NewNetProxy(NetGameType.Client, 1001), 10);
        var nonce = (string)GetStatic("_clientHelloNonce")!;
        for (var index = 1; index <= 9; index++)
        {
            Call(_service, "ApplyReceivedPolicyForGeneration",
                NewEnvelope(index, $"attempt-{index}", NewValidPolicy(1, 1001), $"host-{index}"),
                1UL, false, Generation());
        }
        Check(DeferredPolicyCount() == 8, "unconfirmed policy buffer keeps a bounded eight entries");
        Call(_service, "ApplySessionHelloReplyForGeneration",
            NewHelloReply(nonce, "host-1", 1), 1UL, false, Generation());
        Check(!HasOverride() && DeferredPolicyCount() == 0,
            "oldest deferred entry was evicted and cannot apply after confirmation");

        Reset();
        RaiseSessionBound(NewNetProxy(NetGameType.Client, 1001), 11);
        Call(_service, "ApplyReceivedPolicyForGeneration",
            NewEnvelope(1, "attempt-before-unbind", NewValidPolicy(1, 1001), "probe-host-session"),
            1UL, false, Generation());
        Check(DeferredPolicyCount() == 1, "unconfirmed policy is held before unbind");
        Call(_service, "OnSessionUnbound");
        Check(DeferredPolicyCount() == 0 && !HasOverride(),
            "session unbind clears every unconfirmed deferred policy");
        RaiseSessionBound(NewNetProxy(NetGameType.Client, 1001), 12);
        var newNonce = (string)GetStatic("_clientHelloNonce")!;
        Call(_service, "ApplySessionHelloReplyForGeneration",
            NewHelloReply(newNonce, "probe-host-session", 1), 1UL, false, Generation());
        Check(!HasOverride(), "a new session cannot inherit an unconfirmed policy from the previous one");
    }

    private static void HostAckRequiresCurrentHostSession()
    {
        SetHostSession(hostSession: "host-current");
        var lobby = NewStartLobby(true, 1, 1001);
        var policy = NewPolicy(1, 1001);
        var resumes = 0;
        Check(BeginWait(policy, [1001], () => resumes++, "start", lobby), "begin wait");
        var attempt = AttemptId();
        var sequence = WaitSequence();
        var hash = PolicyHash(policy);

        Call(_service, "ApplyAckForGeneration",
            NewAck(sequence, attempt, hash, true, hostSessionId: "host-old"), 1001UL, true, Generation());
        Check(IsWaiting() && resumes == 0, "ack from another host session is ignored");
        Call(_service, "ApplyAckForGeneration",
            NewAck(sequence, attempt, hash, true, hostSessionId: string.Empty), 1001UL, true, Generation());
        Check(IsWaiting() && resumes == 0, "ack without a host session is ignored");
        Call(_service, "ApplyAckForGeneration",
            NewAck(sequence, attempt, hash, true, hostSessionId: "host-current"), 1001UL, true, Generation());
        Check(!IsWaiting() && resumes == 1, "current host-session ack completes the wait");
    }

    private static void AckGenerationIsCheckedAfterMainLoopDispatch()
    {
        SetHostSession();
        var lobby = NewStartLobby(true, 1, 1001);
        var policy = NewPolicy(1, 1001);
        var resumes = 0;
        Check(BeginWait(policy, [1001], () => resumes++, "start", lobby), "begin wait");
        var ack = NewAck(WaitSequence(), AttemptId(), PolicyHash(policy), true);
        var generation = Generation();
        Call(_service, "ApplyAckForGeneration", ack, 1001UL, true, generation - 1);
        Check(IsWaiting() && resumes == 0, "ack queued for an earlier session cannot complete a wait");
        Call(_service, "ApplyAckForGeneration", ack, 1001UL, true, generation);
        Check(!IsWaiting() && resumes == 1, "ack with the captured current session completes");
    }

    private static bool AllowMainLoopPostPrefix() => Volatile.Read(ref _blockMainLoopPost) == 0;

    private static int _blockMainLoopPost;

    private static void MainLoopPostFailureDoesNotRunActionInline()
    {
        var schedulerType = AppDomain.CurrentDomain.GetAssemblies()
            .Select(assembly => assembly.GetType(
                "STS2RitsuLib.Networking.Sidecar.RitsuLibSidecarGodotMainLoopScheduling"))
            .FirstOrDefault(type => type is not null)
            ?? throw new InvalidOperationException("RitsuLib main-loop scheduler type missing");
        var target = schedulerType.GetMethod("TryPostToMainLoop", BindingFlags.Public | BindingFlags.Static)
                     ?? throw new MissingMethodException(schedulerType.FullName, "TryPostToMainLoop");
        var harmony = new Harmony("MultiplayerStateProbe.main-loop-failure");
        harmony.Patch(target, prefix: new HarmonyMethod(typeof(StateTests).GetMethod(
            nameof(AllowMainLoopPostPrefix), BindingFlags.NonPublic | BindingFlags.Static)!));
        Volatile.Write(ref _blockMainLoopPost, 1);
        try
        {
            var ran = 0;
            var posted = (bool)Call(_service, "OnMain", (Action)(() => Interlocked.Increment(ref ran)))!;
            Check(!posted && ran == 0, "failed main-loop post must not run the action on the calling thread");
        }
        finally
        {
            Volatile.Write(ref _blockMainLoopPost, 0);
            harmony.UnpatchAll(harmony.Id);
        }
    }

    private static void LoadDenialCancelsPeersAndOverlay()
    {
        SetHostSession();
        var lobby = NewLoadLobby(true, 1, 1001);
        var policy = NewPolicy(1, 1001);
        var resumes = 0;
        SetHostPolicy(policy);
        Check(BeginWait(policy, [1001], () => resumes++, "load", lobby), "begin load wait");
        SentPeers().Add(1001);
        ApplyAck(AttemptId(), PolicyHash(policy), 1001);
        Check(!IsWaiting() && resumes == 1 && HasOverride(), "acked load resumes once with host overlay");
        Check(GetStatic("_pendingLoad") is not null, "acked load records the pending async result");

        var task = Task.FromResult(false);
        Call(_service, "OnLoadAttemptStarted", lobby, task);
        Call(_service, "ApplyLoadAttemptResult", lobby, task);
        Check(!HasOverride(), "denied load clears the host overlay");
        Check(GetStatic("_pendingLoad") is null, "denied load clears the pending result record");
        Check(PendingAbortCount() == 1, "denied load queues one cleanup record");
        Check(PendingAbortContains(1001), "denied load targets the peer that acknowledged the policy");
        Call(_service, "ApplyLoadAttemptResult", lobby, task);
        Check(PendingAbortCount() == 1, "duplicate result notification does not queue another cleanup");
    }

    private static void LoadSuccessKeepsPolicyAndClearsPending()
    {
        SetHostSession();
        var lobby = NewLoadLobby(true, 1, 1001);
        var policy = NewPolicy(1, 1001);
        SetHostPolicy(policy);
        Check(BeginWait(policy, [1001], () => { }, "load", lobby), "begin load wait");
        var attempt = AttemptId();
        var hash = PolicyHash(policy);
        SentPeers().Add(1001);
        ApplyAck(attempt, hash, 1001);
        Check(GetStatic("_pendingLoad") is not null, "acked load waits for the async result");
        Call(_service, "OnLoadRunBegan", lobby);
        Check(GetStatic("_pendingLoad") is null, "started load clears the result record");
        Call(_service, "ApplyLoadAttemptResult", lobby, Task.FromResult(false));
        Check(HasOverride() && PendingAbortCount() == 0 && !IsWaiting(),
            "successful load keeps the host policy and queues no cancellation");
    }

    private static void CharacterChangeRestartsStartHandshake()
    {
        SetHostSession();
        var lobby = NewStartLobby(true, 1, 1001);
        var policy = NewPolicy(1, 1001);
        SetHostPolicy(policy);
        var resumes = 0;
        Check(BeginWait(policy, [1001], () => resumes++, "start", lobby), "begin first start wait");
        var oldAttempt = AttemptId();
        var oldSequence = WaitSequence();
        SentPeers().Add(1001);
        var retries = 0;
        var replacement = NewPolicy(1, 1001);
        Call(_service, "OnStartCharacterChanged", lobby, (Action)(() =>
        {
            retries++;
            Check(!IsWaiting() && !HasOverride() && PendingAbortCount() == 1,
                "character change clears old wait, overlay and queues cleanup before retry");
            Check(BeginWait(replacement, [1001], () => resumes++, "start", lobby), "replacement wait");
            SetHostPolicy(replacement);
        }));
        Check(retries == 1, "character change requests the original opener exactly once");
        Check(IsWaiting() && HasOverride(), "replacement start wait owns a new host overlay");
        Check(AttemptId().Length > 0 && AttemptId() != oldAttempt, "replacement uses a new attempt id");
        Check(WaitSequence() > oldSequence, "replacement advances the sequence");
        Check(resumes == 0, "old resume callback did not run");
    }

    private static void AbortRetriesUntilAckOrNewPolicy()
    {
        SetHostSession();
        var lobby = NewStartLobby(true, 1, 1001);
        var oldPolicy = NewPolicy(1, 1001);
        SetHostPolicy(oldPolicy);
        Check(BeginWait(oldPolicy, [1001], () => { }, "start", lobby), "begin abort-ack wait");
        var attempt = AttemptId();
        var sequence = WaitSequence();
        var hash = PolicyHash(oldPolicy);
        SentPeers().Add(1001);
        Call(_service, "InvalidatePending", "probe-abort");
        Check(PendingAbortCount() == 1 && PendingAbortContains(1001),
            "invalidation keeps the unacknowledged abort pending");
        Call(_service, "ApplyAbortAckForGeneration",
            NewAbortAck(sequence, attempt, hash, "probe-host-session"), 1001UL, true, Generation());
        Check(PendingAbortCount() == 0, "matching abort ack clears the cleanup record");

        Reset();
        SetHostSession();
        SetHostPolicy(oldPolicy);
        Check(BeginWait(oldPolicy, [1001], () => { }, "start", lobby), "begin lost-abort wait");
        SentPeers().Add(1001);
        Call(_service, "InvalidatePending", "probe-abort-lost");
        var second = NewPolicy(1, 1001, 1002);
        SetHostPolicy(second);
        Check(BeginWait(second, [1001], () => { }, "start", lobby), "begin replacement wait");
        ApplyAck(AttemptId(), PolicyHash(second), 1001);
        Check(PendingAbortCount() == 0, "new policy ack supersedes cleanup for the old policy");

        Reset();
        SetClientSession();
        var first = NewValidPolicy(1, 1001);
        var next = NewValidPolicy(1, 1001, 1002);
        Call(_service, "ApplyReceivedPolicyForGeneration",
            NewEnvelope(1, "attempt-one", first, "probe-host-session"), 1UL, false, Generation());
        Check(HasOverride() && PolicyHash(CurrentOverride()!) == PolicyHash(first), "old client replica applied");
        // No Abort is delivered here: the next policy itself must replace the old replica.
        Call(_service, "ApplyReceivedPolicyForGeneration",
            NewEnvelope(2, "attempt-two", next, "probe-host-session"), 1UL, false, Generation());
        var current = CurrentOverride();
        Check(current is not null && PolicyHash(current) == PolicyHash(next),
            "new policy replaces the old replica even when Abort was lost");
        Check((long)GetStatic("_clientAttemptSequence")! == 2L &&
              (string)GetStatic("_clientAttemptId")! == "attempt-two",
            "client attempt advances with the replacement policy");
    }

    private static void RunEndPreservesSameSessionConfirmation()
    {
        RaiseSessionBound(NewNetProxy(NetGameType.Client, 1001), 10);
        var nonce = (string)GetStatic("_clientHelloNonce")!;
        Call(_service, "ApplySessionHelloReplyForGeneration",
            NewHelloReply(nonce, "probe-host-session", 1), 1UL, false, Generation());
        var first = NewValidPolicy(1, 1001);
        Call(_service, "ApplyReceivedPolicyForGeneration",
            NewEnvelope(1, "attempt-before-run", first, "probe-host-session"), 1UL, false, Generation());
        Check(HasOverride() && (long)GetStatic("_clientAttemptSequence")! == 1L, "old session confirmed");

        Call(_service, "OnRunEnded");
        Check(!HasOverride() && GetStatic("_sessionNet") is not null,
            "run end clears overlay but keeps the still-bound session");
        Check((string)GetStatic("_clientHostSessionId")! == "probe-host-session",
            "run end preserves confirmed host session for a reused Sidecar session");
        Check((long)GetStatic("_clientAttemptSequence")! == 1L,
            "run end keeps the client sequence high-water mark");

        var next = NewValidPolicy(1, 1001, 1002);
        Call(_service, "ApplyReceivedPolicyForGeneration",
            NewEnvelope(2, "attempt-after-run", next, "probe-host-session"), 1UL, false, Generation());
        Check(HasOverride() && (string)GetStatic("_clientAttemptId")! == "attempt-after-run",
            "new-run policy is accepted without another session-bound event");

        Reset();
        SetHostSession(hostSession: "persist-host");
        Call(_service, "OnRunEnded");
        Check((string)GetStatic("_hostSessionId")! == "persist-host" && GetStatic("_sessionNet") is not null,
            "run end keeps the host session identity for a reused network service");
    }

    private static void AbortTimeoutDisconnectsUnacknowledgedPeer()
    {
        var host = NewHostNetProxy();
        Reset();
        SetStatic("_sessionNet", host);
        SetStatic("_sessionEpoch", 1L);
        SetStatic("_hostSessionId", "probe-host-session");
        SetStatic("_hostSessionNet", host);
        var lobby = NewStartLobby(true, 1, 1001);
        var policy = NewPolicy(1, 1001);
        SetHostPolicy(policy);
        Check(BeginWait(policy, [1001], () => { }, "start", lobby), "begin timeout wait");
        SentPeers().Add(1001);
        Call(_service, "InvalidatePending", "probe-abort-timeout");
        Call(_service, "RetryPendingAborts");
        Check(PendingAbortCount() == 1 && host.DisconnectedPeers.Count == 0,
            "retry before timeout keeps the cleanup record");
        AgePendingAborts(TimeoutMilliseconds() + 1000);
        Call(_service, "RetryPendingAborts");
        Check(PendingAbortCount() == 0 && host.DisconnectedPeers.Contains(1001UL),
            "expired abort disconnects the unacknowledged peer");
    }

    private static void OldSavePendingEventListIsNotRewritten()
    {
        var allEvents = ModelDb.AllEvents.DistinctBy(candidate => candidate.Id).ToList();
        var blockedEvent = allEvents.First();
        _oldSaveIsolatedEventType = blockedEvent.GetType();
        try
        {
            var state = RunState.CreateForTest();
            var act = state.Acts.First();
            var rooms = typeof(ActModel).GetField("_rooms", InstanceAny)?.GetValue(act)
                        ?? throw new MissingFieldException(typeof(ActModel).FullName, "_rooms");
            var events = (List<EventModel>)(rooms.GetType().GetField("events", InstanceAny)?.GetValue(rooms)
                         ?? throw new MissingFieldException(rooms.GetType().FullName, "events"));
            events.Clear();
            events.Add(blockedEvent);

            var policy = NewActivePolicy([], 1, 1001);
            SetProperty(policy, "FilterEvents", true);
            SetHostPolicy(policy);
            var vanillaEvents = allEvents
                .Where(candidate => !ReferenceEquals(candidate, blockedEvent) && candidate.IsAllowed(state))
                .Take(2)
                .ToList();
            Check(vanillaEvents.Count == 2, "probe found two allowed vanilla events");
            events.AddRange(vanillaEvents);
            var originalIds = events.Select(eventModel => eventModel.Id.ToString()).ToArray();
            var originalCount = events.Count;
            var visitedBefore = (int)rooms.GetType().GetField("eventsVisited", InstanceAny)!.GetValue(rooms)!;

            var first = act.PullNextEvent(state);
            Check(!ReferenceEquals(first, blockedEvent) && vanillaEvents.Any(candidate => ReferenceEquals(candidate, first)),
                "first pulled event skips the isolated event");
            Check(events.Count == originalCount &&
                  events.Select(eventModel => eventModel.Id.ToString()).SequenceEqual(originalIds),
                "pull keeps the loaded save event list and its order in memory");
            Check(SavedEventIds(act).SequenceEqual(originalIds),
                "saving the act after the pull keeps every original event id");
            Check((int)rooms.GetType().GetField("eventsVisited", InstanceAny)!.GetValue(rooms)! == visitedBefore + 1,
                "progress points at the selected event in the restored original list");

            var second = act.PullNextEvent(state);
            Check(!ReferenceEquals(second, blockedEvent) && !ReferenceEquals(second, first),
                "second pull advances through the retained original list");
            Check(events.Count == originalCount &&
                  events.Select(eventModel => eventModel.Id.ToString()).SequenceEqual(originalIds) &&
                  SavedEventIds(act).SequenceEqual(originalIds),
                "second pull also keeps the original event ids before and after serialization");
        }
        finally
        {
            _oldSaveIsolatedEventType = null;
        }
    }

    private static string[] SavedEventIds(ActModel act)
    {
        var saved = act.ToSave();
        var rooms = saved.GetType().GetProperty("SerializableRooms", InstanceAny)?.GetValue(saved)
                    ?? throw new MissingMemberException(saved.GetType().FullName, "SerializableRooms");
        var ids = (System.Collections.IEnumerable)(rooms.GetType().GetProperty("EventIds", InstanceAny)?.GetValue(rooms)
                   ?? throw new MissingMemberException(rooms.GetType().FullName, "EventIds"));
        return ids.Cast<object>().Select(id => id.ToString() ?? string.Empty).ToArray();
    }

    private static void LoadRealHarmonyHooksObserveResult()
    {
        SetHostSession();
        var listener = NewLoadListener(allow: false);
        var lobby = NewLiveLoadLobby(listener, ready: true, 1, 1001);
        var policy = NewPolicy(1, 1001);
        var resumes = 0;
        SetHostPolicy(policy);
        Check(BeginWait(policy, [1001], () => resumes++, "load", lobby), "begin load wait");
        SentPeers().Add(1001);
        ApplyAck(AttemptId(), PolicyHash(policy), 1001);
        var outcome = GetStatic("_pendingLoad") ?? throw new Exception("load outcome missing after ACK");

        var tryBegin = typeof(LoadRunLobby).GetMethod("TryBeginRunForAllPlayers", InstanceAny)
                       ?? throw new MissingMethodException(typeof(LoadRunLobby).FullName, "TryBeginRunForAllPlayers");
        var task = (Task)tryBegin.Invoke(lobby, null)!;
        Check(task.IsCompleted, "probe listener completes the readiness check synchronously");
        Check((bool)GetProperty(outcome, "TaskAttached")!,
            "real Harmony postfix attached the returned task to the load outcome");
        Call(_service, "ApplyLoadAttemptResult", lobby, task);
        Check(!HasOverride() && PendingAbortCount() == 1,
            "real denied load path clears the overlay and queues cancellation");
    }

    private static void LoadBeginPrefixClearsPendingResult()
    {
        SetHostSession();
        var listener = NewLoadListener(allow: true);
        var lobby = NewLiveLoadLobby(listener, ready: true, 1, 1001);
        var policy = NewPolicy(1, 1001);
        SetHostPolicy(policy);
        Check(BeginWait(policy, [1001], () => { }, "load", lobby), "begin load wait");
        SentPeers().Add(1001);
        ApplyAck(AttemptId(), PolicyHash(policy), 1001);
        Check(GetStatic("_pendingLoad") is not null, "acked load waits for BeginRunLocally");

        var beginLocally = typeof(LoadRunLobby).GetMethod("BeginRunLocally", InstanceAny)
                           ?? throw new MissingMethodException(typeof(LoadRunLobby).FullName, "BeginRunLocally");
        beginLocally.Invoke(lobby, null);
        Check(GetStatic("_pendingLoad") is null && HasOverride(),
            "real BeginRunLocally prefix clears the result record and keeps host policy");
    }

    private static void CharacterChangeRealPostfixRestartsWait()
    {
        SetHostSession();
        var ironclad = ModelDb.Character<Ironclad>();
        var silent = ModelDb.Character<Silent>();
        var defect = ModelDb.Character<Defect>();
        var lobby = (StartRunLobby)RuntimeHelpers.GetUninitializedObject(typeof(StartRunLobby));
        var players = new List<StartRunLobbyPlayer>
        {
            new() { id = 1, isReady = true, character = ironclad },
            new() { id = 1001, isReady = true, character = silent },
        };
        SetAutoProperty(lobby, typeof(StartRunLobby), "Players", players);
        SetAutoProperty(lobby, typeof(StartRunLobby), "NetService", NewNetProxy());
        SetAutoProperty(lobby, typeof(StartRunLobby), "LobbyListener", NewStartListener());
        SetInstanceField(lobby, "_connectingPlayers", EmptyPrivateList(lobby, "_connectingPlayers"));
        SetInstanceField(lobby, "_logger",
            new MegaCrit.Sts2.Core.Logging.Logger("MPStateProbe.StartWiring", LogType.Network));

        var oldPolicy = NewPolicy(1, 1001);
        SetHostPolicy(oldPolicy);
        var resumes = 0;
        Check(BeginWait(oldPolicy, [1001], () => resumes++, "start", lobby), "begin old start wait");
        var oldAttempt = AttemptId();
        var oldSequence = WaitSequence();
        var oldHash = PolicyHash(oldPolicy);
        SentPeers().Add(1001);

        var settings = GetSettingsModel();
        var multiplayer = settings.GetType().GetProperty("MultiplayerEnabled", InstanceAny)
                          ?? throw new MissingMemberException(settings.GetType().FullName, "MultiplayerEnabled");
        var original = (bool)multiplayer.GetValue(settings)!;
        multiplayer.SetValue(settings, true);
        Call(_modSettings, "Invalidate");
        try
        {
            var currentSettings = _modSettings.GetProperty("Current", StaticAny)?.GetValue(null);
            Check(currentSettings is not null && (bool)GetProperty(currentSettings, "MultiplayerEnabled")!,
                "probe temporarily enables multiplayer isolation");
            Check(lobby.IsAboutToBeginGame(), "probe lobby is ready to open");
            Check(RunManager.Instance?.DebugOnlyGetState() is null, "probe has no active run state");
            var changeCharacter = typeof(StartRunLobby).GetMethod("ChangeCharacter", InstanceAny)
                                  ?? throw new MissingMethodException(typeof(StartRunLobby).FullName, "ChangeCharacter");
            changeCharacter.Invoke(lobby, [1001UL, defect, false]);
        }
        finally
        {
            multiplayer.SetValue(settings, original);
            Call(_modSettings, "Invalidate");
        }

        Check(IsWaiting() && HasOverride(), "real ChangeCharacter postfix restarts and owns a new wait");
        Check(AttemptId().Length > 0 && AttemptId() != oldAttempt && WaitSequence() > oldSequence,
            "real postfix retry uses a new attempt and sequence");
        Check(resumes == 0, "old start callback did not run during character change");
        var current = CurrentOverride() ?? throw new Exception("replacement host policy missing");
        Check(PolicyHash(current) != oldHash, "replacement policy hash reflects the changed character");
        var policyPlayers = (Array)GetProperty(current, "Players")!;
        var changed = policyPlayers.Cast<object>()
            .First(player => (ulong)GetProperty(player, "NetId")! == 1001UL);
        Check((string)GetProperty(changed, "CharacterModelId")! == defect.Id.ToString(),
            "replacement policy records the newly selected character");
    }

    private static void AgePendingAborts(long ageMilliseconds)
    {
        var list = (System.Collections.IList)GetStatic("_pendingAborts")!;
        var value = System.Environment.TickCount64 - ageMilliseconds;
        foreach (var item in list)
            SetProperty(item, "QueuedAt", value);
    }

    private static long TimeoutMilliseconds()
    {
        var field = _service.GetField("TimeoutMilliseconds", StaticAny) ??
                    throw new MissingFieldException(_service.FullName, "TimeoutMilliseconds");
        return (int)field.GetRawConstantValue()!;
    }

    private static int PendingAbortCount()
    {
        var list = (System.Collections.IList)GetStatic("_pendingAborts")!;
        return list.Count;
    }

    private static bool PendingAbortContains(ulong peer)
    {
        var list = (System.Collections.IList)GetStatic("_pendingAborts")!;
        foreach (var item in list)
        {
            var peers = (HashSet<ulong>)GetProperty(item, "Peers")!;
            if (peers.Contains(peer))
                return true;
        }
        return false;
    }

    private static object? CurrentOverride() => _store.GetProperty("Override", StaticAny)?.GetValue(null);

    private static FakeHostNetProxy NewHostNetProxy()
    {
        var proxy = DispatchProxy.Create<INetHostGameService, FakeHostNetProxy>();
        var fake = (FakeHostNetProxy)(object)proxy;
        fake.FakeType = NetGameType.Host;
        fake.FakeNetId = 1;
        return fake;
    }

    private static ILoadRunLobbyListener NewLoadListener(bool allow)
    {
        var proxy = DispatchProxy.Create<ILoadRunLobbyListener, FakeLoadLobbyListener>();
        ((FakeLoadLobbyListener)(object)proxy).Allow = allow;
        return proxy;
    }

    private static IStartRunLobbyListener NewStartListener()
    {
        return DispatchProxy.Create<IStartRunLobbyListener, FakeStartLobbyListener>();
    }

    private static LoadRunLobby NewLiveLoadLobby(ILoadRunLobbyListener listener, bool ready, params ulong[] ids)
    {
        var lobby = (LoadRunLobby)RuntimeHelpers.GetUninitializedObject(typeof(LoadRunLobby));
        var players = new List<LoadRunLobbyPlayer>();
        foreach (var id in ids)
            players.Add(new LoadRunLobbyPlayer { id = id, isReady = ready });
        SetAutoProperty(lobby, typeof(LoadRunLobby), "Players", players);
        SetAutoProperty(lobby, typeof(LoadRunLobby), "NetService", NewNetProxy());
        SetAutoProperty(lobby, typeof(LoadRunLobby), "LobbyListener", listener);
        SetInstanceField(lobby, "_connectingPlayers", EmptyPrivateList(lobby, "_connectingPlayers"));
        SetInstanceField(lobby, "_logger",
            new MegaCrit.Sts2.Core.Logging.Logger("MPStateProbe.LoadWiring", LogType.Network));
        return lobby;
    }

    private static INetGameService NewNetProxy(NetGameType type = NetGameType.Host, ulong id = 1)
    {
        var proxy = DispatchProxy.Create<INetGameService, FakeNetProxy>();
        var fake = (FakeNetProxy)(object)proxy;
        fake.FakeType = type;
        fake.FakeNetId = id;
        return proxy;
    }

    private static StartRunLobby NewStartLobby(bool ready, params ulong[] ids)
    {
        var lobby = (StartRunLobby)RuntimeHelpers.GetUninitializedObject(typeof(StartRunLobby));
        var players = new List<StartRunLobbyPlayer>();
        foreach (var id in ids)
            players.Add(new StartRunLobbyPlayer { id = id, isReady = ready });
        SetAutoProperty(lobby, typeof(StartRunLobby), "Players", players);
        SetAutoProperty(lobby, typeof(StartRunLobby), "NetService", NewNetProxy());
        SetInstanceField(lobby, "_connectingPlayers", EmptyPrivateList(lobby, "_connectingPlayers"));
        return lobby;
    }

    private static LoadRunLobby NewLoadLobby(bool ready, params ulong[] ids)
    {
        var lobby = (LoadRunLobby)RuntimeHelpers.GetUninitializedObject(typeof(LoadRunLobby));
        var players = new List<LoadRunLobbyPlayer>();
        foreach (var id in ids)
            players.Add(new LoadRunLobbyPlayer { id = id, isReady = ready });
        SetAutoProperty(lobby, typeof(LoadRunLobby), "Players", players);
        SetAutoProperty(lobby, typeof(LoadRunLobby), "NetService", NewNetProxy());
        SetInstanceField(lobby, "_connectingPlayers", EmptyPrivateList(lobby, "_connectingPlayers"));
        return lobby;
    }

    private static object EmptyPrivateList(object lobby, string fieldName)
    {
        var field = lobby.GetType().GetField(fieldName, InstanceAny)
                    ?? throw new MissingFieldException(lobby.GetType().FullName, fieldName);
        return Activator.CreateInstance(field.FieldType)!;
    }

    private static void SetAutoProperty(object target, Type declaringType, string propertyName, object value)
    {
        var field = declaringType.GetField($"<{propertyName}>k__BackingField", InstanceAny)
                    ?? throw new MissingFieldException(declaringType.FullName, $"<{propertyName}>k__BackingField");
        field.SetValue(target, value);
    }

    private static void SetInstanceField(object target, string name, object value)
    {
        var field = target.GetType().GetField(name, InstanceAny)
                    ?? throw new MissingFieldException(target.GetType().FullName, name);
        field.SetValue(target, value);
    }

    private static void AddPeer(object lobby, ulong id, bool ready)
    {
        if (lobby is StartRunLobby start)
            start.Players.Add(new StartRunLobbyPlayer { id = id, isReady = ready });
        else if (lobby is LoadRunLobby load)
            load.Players.Add(new LoadRunLobbyPlayer { id = id, isReady = ready });
        else
            throw new ArgumentException("unknown lobby", nameof(lobby));
    }

    private static void SetPeerReady(object lobby, ulong id, bool ready)
    {
        if (lobby is StartRunLobby start)
        {
            var index = start.Players.FindIndex(player => player.id == id);
            var player = start.Players[index];
            player.isReady = ready;
            start.Players[index] = player;
        }
        else if (lobby is LoadRunLobby load)
        {
            var index = load.Players.FindIndex(player => player.id == id);
            var player = load.Players[index];
            player.isReady = ready;
            load.Players[index] = player;
        }
        else
        {
            throw new ArgumentException("unknown lobby", nameof(lobby));
        }
    }

    private static void RemovePeer(object lobby, ulong id)
    {
        if (lobby is StartRunLobby start)
            start.Players.RemoveAll(player => player.id == id);
        else if (lobby is LoadRunLobby load)
            load.Players.RemoveAll(player => player.id == id);
        else
            throw new ArgumentException("unknown lobby", nameof(lobby));
    }
}

public class FakeNetProxy : DispatchProxy
{
    public NetGameType FakeType { get; set; } = NetGameType.Host;

    public ulong FakeNetId { get; set; } = 1;

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod?.Name == "get_Type")
            return FakeType;
        if (targetMethod?.Name == "get_NetId")
            return FakeNetId;
        if (targetMethod?.ReturnType == typeof(void))
            return null;
        if (targetMethod?.ReturnType.IsValueType == true)
            return Activator.CreateInstance(targetMethod.ReturnType);
        return null;
    }
}

public class FakeHostNetProxy : FakeNetProxy
{
    public List<ulong> DisconnectedPeers { get; } = new();

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod?.Name == "DisconnectClient")
        {
            if (args is { Length: > 0 } && args[0] is ulong peer)
                DisconnectedPeers.Add(peer);
            return null;
        }
        return base.Invoke(targetMethod, args);
    }
}

public class FakeLoadLobbyListener : DispatchProxy
{
    public bool Allow { get; set; }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod?.Name == "ShouldAllowRunToBegin")
            return Task.FromResult(Allow);
        if (targetMethod?.ReturnType == typeof(void))
            return null;
        if (targetMethod?.ReturnType.IsValueType == true)
            return Activator.CreateInstance(targetMethod.ReturnType);
        return null;
    }
}

public class FakeStartLobbyListener : DispatchProxy
{
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod?.ReturnType == typeof(void))
            return null;
        if (targetMethod?.ReturnType.IsValueType == true)
            return Activator.CreateInstance(targetMethod.ReturnType);
        return null;
    }
}
