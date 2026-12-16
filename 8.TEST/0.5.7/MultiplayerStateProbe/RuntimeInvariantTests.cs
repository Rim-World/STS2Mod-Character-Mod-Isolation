using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;

namespace MultiplayerStateProbe;

internal static partial class StateTests
{
    private static Harmony? _runtimeHarmony;
    private static Type _modSettings = null!;
    private static Type _runContext = null!;
    private static Type _filterPolicy = null!;
    private static Type _ownership = null!;
    private static Type _filterLog = null!;

    private static int _f05ThreadId;
    private static int _f05Armed;
    private static readonly ManualResetEventSlim F05Built = new(false);
    private static readonly ManualResetEventSlim F05Release = new(false);

    private static int _f06ThreadId;
    private static int _f06Armed;
    private static readonly ManualResetEventSlim F06Entered = new(false);
    private static readonly ManualResetEventSlim F06Release = new(false);

    private static int _f07ThreadId;
    private static int _f07Armed;
    private static readonly ManualResetEventSlim F07FirstTrue = new(false);
    private static readonly ManualResetEventSlim F07Release = new(false);

    private static int _f08Armed;
    private static int _f08Hits;
    private static Type? _oldSaveIsolatedEventType;

    private static void BindRuntime(Assembly cmi)
    {
        _modSettings = cmi.GetType("CharacterModIsolation.ModSettings", true)!;
        _runContext = cmi.GetType("CharacterModIsolation.RunContext", true)!;
        _filterPolicy = cmi.GetType("CharacterModIsolation.FilterPolicy", true)!;
        _ownership = cmi.GetType("CharacterModIsolation.ContentOwnership", true)!;
        _filterLog = cmi.GetType("CharacterModIsolation.FilterLog", true)!;

        // The probe starts before the normal main-menu lifecycle. Install the
        // product patches explicitly so card-pool code under test exists here.
        var patchRegistry = cmi.GetType("CharacterModIsolation.PatchRegistry", true)!;
        if (patchRegistry.GetField("_installed", StaticAny)?.GetValue(null) is not true)
            Call(patchRegistry, "InstallAll");

        _runtimeHarmony = new Harmony("MultiplayerStateProbe.runtime-invariants");
        PatchRuntime(
            _modSettings.GetMethod("Build", StaticAny)
                ?? throw new MissingMethodException(_modSettings.FullName, "Build"),
            postfix: new HarmonyMethod(GetHook(nameof(F05BuildPostfix))));
        PatchRuntime(
            _runContext.GetMethod("ApplyPolicyOverride", StaticAny)
                ?? throw new MissingMethodException(_runContext.FullName, "ApplyPolicyOverride"),
            prefix: new HarmonyMethod(GetHook(nameof(F06ApplyPrefix))));
        PatchRuntime(
            _filterPolicy.GetMethod("ShouldRemoveCard", StaticAny)
                ?? throw new MissingMethodException(_filterPolicy.FullName, "ShouldRemoveCard"),
            postfix: new HarmonyMethod(GetHook(nameof(F07ShouldRemoveCardPostfix))));
        PatchRuntime(
            _filterPolicy.GetMethod("ShouldEmptyCardPool", StaticAny)
                ?? throw new MissingMethodException(_filterPolicy.FullName, "ShouldEmptyCardPool"),
            prefix: new HarmonyMethod(GetHook(nameof(F08ShouldEmptyCardPoolPrefix))));
        PatchRuntime(
            _filterPolicy.GetMethod("ShouldRemoveEvent", StaticAny)
                ?? throw new MissingMethodException(_filterPolicy.FullName, "ShouldRemoveEvent"),
            postfix: new HarmonyMethod(GetHook(nameof(OldSaveEventIsolationPostfix))));
        PatchRuntime(
            _service.GetMethod("SendAck", StaticAny)
                ?? throw new MissingMethodException(_service.FullName, "SendAck"),
            postfix: new HarmonyMethod(GetHook(nameof(AckProbePostfix))));
    }

    private static MethodInfo GetHook(string name) =>
        typeof(StateTests).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new MissingMethodException(typeof(StateTests).FullName, name);

    private static void PatchRuntime(MethodInfo target, HarmonyMethod? prefix = null, HarmonyMethod? postfix = null) =>
        _runtimeHarmony!.Patch(target, prefix: prefix, postfix: postfix);

    private static void F05BuildPostfix()
    {
        if (Environment.CurrentManagedThreadId == Volatile.Read(ref _f05ThreadId) &&
            Interlocked.CompareExchange(ref _f05Armed, 0, 1) == 1)
        {
            F05Built.Set();
            if (!F05Release.Wait(TimeSpan.FromSeconds(15)))
                throw new TimeoutException("F05 build gate timed out");
        }
    }

    private static bool F06ApplyPrefix()
    {
        if (Environment.CurrentManagedThreadId == Volatile.Read(ref _f06ThreadId) &&
            Interlocked.CompareExchange(ref _f06Armed, 0, 1) == 1)
        {
            F06Entered.Set();
            if (!F06Release.Wait(TimeSpan.FromSeconds(15)))
                throw new TimeoutException("F06 publication gate timed out");
        }

        return true;
    }

    private static void F07ShouldRemoveCardPostfix(ref bool __result)
    {
        if (!__result ||
            Environment.CurrentManagedThreadId != Volatile.Read(ref _f07ThreadId) ||
            Interlocked.CompareExchange(ref _f07Armed, 0, 1) != 1)
            return;

        F07FirstTrue.Set();
        if (!F07Release.Wait(TimeSpan.FromSeconds(15)))
            throw new TimeoutException("F07 predicate gate timed out");
    }

    private static bool F08ShouldEmptyCardPoolPrefix()
    {
        if (Volatile.Read(ref _f08Armed) == 0)
            return true;

        Interlocked.Increment(ref _f08Hits);
        throw new InvalidOperationException("runtime-probe injected ShouldEmptyCardPool failure");
    }

    private static void OldSaveEventIsolationPostfix(Type type, ref bool __result)
    {
        if (_oldSaveIsolatedEventType is not null && type == _oldSaveIsolatedEventType)
            __result = true;
    }

    private static object? ReadStaticProperty(Type type, string name)
    {
        try
        {
            return type.GetProperty(name, StaticAny)?.GetValue(null);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            throw ex.InnerException;
        }
    }

    private static object ReadCurrentSettings()
    {
        try
        {
            return _modSettings.GetProperty("Current", StaticAny)
                       ?.GetValue(null)
                   ?? throw new MissingMemberException(_modSettings.FullName, "Current");
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            throw ex.InnerException;
        }
    }

    private static object GetSettingsModel()
    {
        var ritsu = AppDomain.CurrentDomain.GetAssemblies()
            .First(assembly => assembly.GetName().Name == "STS2-RitsuLib");
        var storeType = ritsu.GetType("STS2RitsuLib.Data.ModDataStore", true)!;
        var store = storeType.GetMethod("For", BindingFlags.Public | BindingFlags.Static)!
            .Invoke(null, ["CharacterModIsolation"])!;
        var modelType = _modSettings.Assembly.GetType("CharacterModIsolation.SettingsModel", true)!;
        var get = storeType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .First(method => method.Name == "Get" && method.IsGenericMethodDefinition)
            .MakeGenericMethod(modelType);
        return get.Invoke(store, ["settings"])!;
    }

    private static object NewActivePolicy(IEnumerable<string> isolated, params ulong[] players)
    {
        var policy = NewPolicy(players);
        SetProperty(policy, "Active", true);
        SetProperty(policy, "MasterEnabled", true);
        SetProperty(policy, "FilterCards", true);
        SetProperty(policy, "ProtectedModIds", Array.Empty<string>());
        SetProperty(policy, "IsolatedModIds", isolated.ToArray());
        return policy;
    }

    private static void SettingsSnapshotInvalidateRace()
    {
        var model = GetSettingsModel();
        var master = model.GetType().GetProperty("MasterEnabled", BindingFlags.Public | BindingFlags.Instance)
                     ?? throw new MissingMemberException(model.GetType().FullName, "MasterEnabled");
        var original = (bool)master.GetValue(model)!;
        Exception? failure = null;
        object? inFlight = null;
        F05Built.Reset();
        F05Release.Reset();
        Volatile.Write(ref _f05ThreadId, 0);
        var thread = new Thread(() =>
        {
            try
            {
                Volatile.Write(ref _f05ThreadId, Environment.CurrentManagedThreadId);
                inFlight = ReadCurrentSettings();
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        }) { IsBackground = true };

        var started = false;
        try
        {
            Call(_modSettings, "Invalidate");
            var warm = ReadCurrentSettings();
            Check((bool)GetProperty(warm, "MasterEnabled")! == original, "warm snapshot reflects the stored setting");
            Call(_modSettings, "Invalidate");
            Interlocked.Exchange(ref _f05Armed, 1);
            thread.Start();
            started = true;
            Check(F05Built.Wait(TimeSpan.FromSeconds(15)), "old builder reached the post-build gate");

            master.SetValue(model, !original);
            Call(_modSettings, "Invalidate");
            F05Release.Set();
            Check(thread.Join(TimeSpan.FromSeconds(15)), "affected build thread ended after release");
            Check(failure is null, $"in-flight builder failed: {failure}");
            Check(inFlight is not null, "in-flight builder returned a snapshot");
            Check((bool)GetProperty(inFlight!, "MasterEnabled")! == !original,
                "in-flight read must return the value committed before it completes");
            var after = ReadCurrentSettings();
            Check((bool)GetProperty(after, "MasterEnabled")! == !original,
                "stale snapshot must not be cached under the new settings version");
        }
        finally
        {
            F05Release.Set();
            Interlocked.Exchange(ref _f05Armed, 0);
            if (started)
                thread.Join(TimeSpan.FromSeconds(15));
            master.SetValue(model, original);
            Call(_modSettings, "Invalidate");
        }
    }

    private static void ContextViewKeepsImmutableSnapshot()
    {
        var policy = NewActivePolicy(["probe.mod.a"], 1, 1001);
        SetProperty(policy, "ProtectedModIds", new[] { "probe.owner" });
        SetHostPolicy(policy);
        var isolatedView = (IReadOnlySet<string>)(ReadStaticProperty(_runContext, "IsolatedModIds")
            ?? throw new MissingMemberException(_runContext.FullName, "IsolatedModIds"));
        var protectedView = (IReadOnlySet<string>)(ReadStaticProperty(_runContext, "ProtectedModIds")
            ?? throw new MissingMemberException(_runContext.FullName, "ProtectedModIds"));
        Check(isolatedView.Count == 1 && isolatedView.Contains("probe.mod.a"), "published isolated view has the policy set");
        Check(protectedView.Count == 1 && protectedView.Contains("probe.owner"), "published protected view has the policy set");

        Call(_store, "ClearAll");
        Check(isolatedView.Count == 1 && isolatedView.Contains("probe.mod.a"),
            "previously returned isolated view must remain immutable after clear");
        Check(protectedView.Count == 1 && protectedView.Contains("probe.owner"),
            "previously returned protected view must remain immutable after clear");
        var cleared = (IReadOnlySet<string>)(ReadStaticProperty(_runContext, "IsolatedModIds")
            ?? throw new MissingMemberException(_runContext.FullName, "IsolatedModIds"));
        Check(cleared.Count == 0, "a fresh context view is empty after clear");
    }

    private static void PolicyPublicationIsSerialized()
    {
        var policy = NewActivePolicy(["probe.mod.concurrent"], 1, 1001);
        Exception? writerFailure = null;
        Exception? clearerFailure = null;
        var clearerDone = new ManualResetEventSlim(false);
        F06Entered.Reset();
        F06Release.Reset();
        Volatile.Write(ref _f06ThreadId, 0);
        Interlocked.Exchange(ref _f06Armed, 1);
        var writer = new Thread(() =>
        {
            try
            {
                Volatile.Write(ref _f06ThreadId, Environment.CurrentManagedThreadId);
                Call(_store, "SetHostPolicy", policy);
            }
            catch (Exception ex)
            {
                writerFailure = ex;
            }
        }) { IsBackground = true };
        Thread? clearer = null;
        try
        {
            writer.Start();
            Check(F06Entered.Wait(TimeSpan.FromSeconds(15)), "SetHostPolicy reached the context publication gate");
            clearer = new Thread(() =>
            {
                try
                {
                    Call(_store, "ClearAll");
                }
                catch (Exception ex)
                {
                    clearerFailure = ex;
                }
                finally
                {
                    clearerDone.Set();
                }
            }) { IsBackground = true };
            clearer.Start();
            Check(!clearerDone.Wait(TimeSpan.FromMilliseconds(750)),
                "concurrent ClearAll must wait for in-flight policy publication");
        }
        finally
        {
            F06Release.Set();
            Interlocked.Exchange(ref _f06Armed, 0);
            writer.Join(TimeSpan.FromSeconds(15));
            clearer?.Join(TimeSpan.FromSeconds(15));
        }

        Check(!writer.IsAlive && (clearer is null || !clearer.IsAlive), "policy publication threads ended");
        Check(writerFailure is null, $"policy publisher failed: {writerFailure}");
        Check(clearerFailure is null, $"policy clearer failed: {clearerFailure}");
        Check(!HasOverride(), "policy store has no override after the serialized clear");
        Check(ReadStaticProperty(_runContext, "IsActiveForActs") is false,
            "RunContext overlay is inactive after the serialized clear");
        var isolated = (IReadOnlySet<string>)(ReadStaticProperty(_runContext, "IsolatedModIds")
            ?? throw new MissingMemberException(_runContext.FullName, "IsolatedModIds"));
        Check(isolated.Count == 0, "RunContext overlay sets are empty after the serialized clear");
    }

    private static (CardPoolModel Pool, string[] Owners, CardModel[] Raw) FindPoolWithModCards()
    {
        foreach (var pool in ModelDb.AllCardPools)
        {
            var raw = pool.AllCards.ToArray();
            if (raw.Length == 0)
                continue;
            var owners = raw
                .Select(card => Call(_ownership, "GetOwnerModId", card.GetType()) as string)
                .Where(owner => !string.IsNullOrWhiteSpace(owner))
                .Distinct(StringComparer.Ordinal)
                .Cast<string>()
                .ToArray();
            if (owners.Length > 0)
                return (pool, owners, raw);
        }

        throw new InvalidOperationException("no loaded card pool contains a mod-owned card");
    }

    private static void CardSourceSnapshotRetriesOnPolicyChange()
    {
        var choice = FindPoolWithModCards();
        var policyA = NewActivePolicy(choice.Owners, 1, 1001);
        var policyB = NewActivePolicy(["__runtime_probe_absent_mod__"], 1, 1001);
        CardModel[]? observed = null;
        Exception? failure = null;
        F07FirstTrue.Reset();
        F07Release.Reset();
        Volatile.Write(ref _f07ThreadId, 0);
        var thread = new Thread(() =>
        {
            try
            {
                Volatile.Write(ref _f07ThreadId, Environment.CurrentManagedThreadId);
                observed = choice.Pool.AllCards.ToArray();
            }
            catch (Exception ex)
            {
                failure = ex;
            }
        }) { IsBackground = true };

        SetHostPolicy(policyA);
        Interlocked.Exchange(ref _f07Armed, 1);
        thread.Start();
        try
        {
            Check(F07FirstTrue.Wait(TimeSpan.FromSeconds(15)),
                "policy A removed a card and paused inside the source computation");
            SetHostPolicy(policyB);
        }
        finally
        {
            F07Release.Set();
            Interlocked.Exchange(ref _f07Armed, 0);
            thread.Join(TimeSpan.FromSeconds(15));
        }

        Check(!thread.IsAlive, "card-source reader thread ended");
        Check(failure is null, $"card-source reader failed: {failure}");
        Check(observed is not null, "card-source reader returned a result");
        Check(observed!.Length == choice.Raw.Length && observed.SequenceEqual(choice.Raw),
            $"policy B keeps every card; expected {choice.Raw.Length}, got {observed.Length}");
    }

    private static void CardPoolEmptyFaultReturnsUnfiltered()
    {
        var choice = FindPoolWithModCards();
        var pool = choice.Pool;
        var raw = pool.GetUnlockedCards(UnlockState.all, CardMultiplayerConstraint.None).ToArray();
        Check(raw.Length > 0, "chosen card pool has unlocked cards for the unfiltered baseline");
        var policy = NewActivePolicy(choice.Owners, 1, 1001);
        SetHostPolicy(policy);
        var normal = pool.GetUnlockedCards(UnlockState.all, CardMultiplayerConstraint.None).ToArray();
        Check(normal.Length < raw.Length, "policy removes at least one unlocked card before fault injection");

        Volatile.Write(ref _f08Hits, 0);
        Volatile.Write(ref _f08Armed, 1);
        CardModel[]? actual = null;
        Exception? escaped = null;
        try
        {
            actual = pool.GetUnlockedCards(UnlockState.all, CardMultiplayerConstraint.None).ToArray();
        }
        catch (Exception ex)
        {
            escaped = ex;
        }
        finally
        {
            Volatile.Write(ref _f08Armed, 0);
        }

        Check(escaped is null, $"injected filter failure escaped the query: {escaped}");
        Check(Volatile.Read(ref _f08Hits) > 0, "ShouldEmptyCardPool injection was reached");
        Check(actual is not null, "faulted query returned a result");
        Check(actual!.Length == raw.Length && actual.SequenceEqual(raw),
            $"fault result must equal unfiltered baseline; expected {raw.Length}, got {actual.Length}");
        var recovered = pool.GetUnlockedCards(UnlockState.all, CardMultiplayerConstraint.None).ToArray();
        Check(recovered.Length == normal.Length && recovered.SequenceEqual(normal),
            "normal filtering recovers after the injected failure");
        Call(_store, "ClearAll");
    }

    private static void FailureLogResetsPerPolicyEpoch()
    {
        var failed = _filterLog.GetMethod("Failed", StaticAny)
                     ?? throw new MissingMethodException(_filterLog.FullName, "Failed");
        var failedLoggedField = _filterLog.GetField("FailedLogged", StaticAny)
                                ?? throw new MissingFieldException(_filterLog.FullName, "FailedLogged");
        var failedEpochField = _filterLog.GetField("_failedEpoch", StaticAny)
                               ?? throw new MissingFieldException(_filterLog.FullName, "_failedEpoch");
        var policyVersionField = _runContext.GetField("_policyVersion", StaticAny)
                                 ?? throw new MissingFieldException(_runContext.FullName, "_policyVersion");
        var category = "probe.f12." + Guid.NewGuid().ToString("N");
        var originalEpoch = (int)policyVersionField.GetValue(null)!;
        try
        {
            InvokeFailure("CMI_F12_PROBE_FIRST_MARKER");
            InvokeFailure("CMI_F12_PROBE_SUPPRESSED_MARKER");
            var first = ((System.Collections.IEnumerable)failedLoggedField.GetValue(null)!)
                .Cast<string>().ToArray();
            Check(first.Contains(category, StringComparer.Ordinal),
                "same-epoch failure must be recorded once");
            Check(first.Count(value => string.Equals(value, category, StringComparison.Ordinal)) == 1,
                "same-epoch duplicate must not grow the failure set");
            Check((int)failedEpochField.GetValue(null)! == originalEpoch,
                "failure set records its policy epoch");

            policyVersionField.SetValue(null, originalEpoch + 1);
            InvokeFailure("CMI_F12_PROBE_NEW_EPOCH_MARKER");
            Check((int)failedEpochField.GetValue(null)! == originalEpoch + 1,
                "failure set follows a new policy epoch");
            var second = ((System.Collections.IEnumerable)failedLoggedField.GetValue(null)!)
                .Cast<string>().ToArray();
            Check(second.Contains(category, StringComparer.Ordinal),
                "same category can log again in the new policy epoch");
        }
        finally
        {
            policyVersionField.SetValue(null, originalEpoch);
        }

        void InvokeFailure(string marker)
        {
            failed.Invoke(null, [category, new InvalidOperationException(marker), true]);
        }
    }
}
