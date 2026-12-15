using System.Reflection;
using System.Runtime.CompilerServices;
using Godot;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Multiplayer.Game.Lobby;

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

    private static void Reset()
    {
        Call(_service, "ClearWaitLocked");
        Call(_store, "ClearAll");
        SetStatic("_sessionNet", null);
        SetStatic("_sessionEpoch", 0L);
        SetStatic("_resuming", false);
        SetStatic("_clientAttemptId", string.Empty);
        SetStatic("_clientAttemptSequence", 0L);
        SetStatic("_attemptSequence", 0L);
        SetStatic("_sessionGeneration", 0L);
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

    private static object NewAck(long sequence, string attemptId, string policyHash, bool accepted, int schema = 1)
    {
        var ack = Activator.CreateInstance(_ackType, true)!;
        SetProperty(ack, "SchemaVersion", schema);
        SetProperty(ack, "Sequence", sequence);
        SetProperty(ack, "AttemptId", attemptId);
        SetProperty(ack, "PolicyHash", policyHash);
        SetProperty(ack, "Accepted", accepted);
        SetProperty(ack, "ErrorCode", string.Empty);
        SetProperty(ack, "ErrorDetail", string.Empty);
        return ack;
    }

    private static object NewAbort(long sequence, string attemptId, string policyHash, int schema = 1)
    {
        var abort = Activator.CreateInstance(_abortType, true)!;
        SetProperty(abort, "SchemaVersion", schema);
        SetProperty(abort, "Sequence", sequence);
        SetProperty(abort, "AttemptId", attemptId);
        SetProperty(abort, "PolicyHash", policyHash);
        SetProperty(abort, "Reason", "state-probe");
        return abort;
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
        long? sequence = null, int schema = 1)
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
        ApplyAck(attempt, hash, 1001, sequence: sequence, schema: 2);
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
        Call(_service, "ApplyAbort", NewAbort(5, "attempt-current", hash, schema: 2), false);
        Check(HasOverride() && (string)GetStatic("_clientAttemptId")! == "attempt-current",
            "unsupported abort schema must be ignored");
        Call(_service, "ApplyAbort", NewAbort(5, "attempt-current", hash), false);
        Check(!HasOverride() && (string)GetStatic("_clientAttemptId")! == string.Empty,
            "current abort clears the replica");

        Reset();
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

    private static INetGameService NewNetProxy()
    {
        return DispatchProxy.Create<INetGameService, FakeNetProxy>();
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
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod?.Name == "get_Type")
            return NetGameType.Host;
        if (targetMethod?.Name == "get_NetId")
            return 1UL;
        if (targetMethod?.ReturnType == typeof(void))
            return null;
        if (targetMethod?.ReturnType.IsValueType == true)
            return Activator.CreateInstance(targetMethod.ReturnType);
        return null;
    }
}
