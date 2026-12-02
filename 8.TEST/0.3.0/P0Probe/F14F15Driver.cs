using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Unlocks;

namespace P0Probe;

[HarmonyPatch(typeof(NMainMenu), "_Ready")]
internal static class F14F15MenuReadyPatch
{
    private static bool _started;

    private static void Postfix()
    {
        if (_started || Environment.GetEnvironmentVariable("CMI_PROBE_F14F15") != "1")
            return;

        _started = true;
        TaskHelper.RunSafely(F14F15Driver.RunAsync());
    }
}

internal static class F14F15Driver
{
    private const string Prefix = "[P0Probe]";

    private static object? _master;
    private static object? _source;
    private static object? _manual;
    private static object? _encounters;
    private static object? _events;
    private static bool _captured;
    private static bool _restored;

    public static async Task RunAsync()
    {
        try
        {
            await Frames(30);
            EnsurePatches();
            Capture();
            Log.Info($"{Prefix} f14f15 start");

            await StartVanillaRun();
            await Frames(30);
            LogContext("run");

            TestF14();
            await TestF15();
            TestFilterThroughput();
            Log.Info($"{Prefix} f14f15 complete");
        }
        catch (Exception ex)
        {
            Log.Error($"{Prefix} f14f15 failed: {ex}");
        }
        finally
        {
            DumpCmiPerf();
            Restore();
            await Frames(10);
            NGame.Instance?.GetTree().Quit(0);
        }
    }

    private static void DumpCmiPerf()
    {
        try
        {
            var type = Reflection.IsolationAssembly?.GetType("CharacterModIsolation.Perf");
            type?.GetMethod("Dump", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                ?.Invoke(null, null);
        }
        catch (Exception ex)
        {
            Log.Warn($"{Prefix} f14f15 perf dump failed: {ex.Message}");
        }
    }

    private static void EnsurePatches()
    {
        try
        {
            var type = Reflection.IsolationAssembly?.GetType("CharacterModIsolation.PatchRegistry");
            type?.GetMethod("InstallAll", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                ?.Invoke(null, null);
            Log.Info($"{Prefix} f14f15 patches ensured");
        }
        catch (Exception ex)
        {
            Log.Warn($"{Prefix} f14f15 patch install failed: {ex.Message}");
        }
    }

    private static void TestF14()
    {
        try
        {
            var initialActive = Value("IsActive");
            Log.Info($"{Prefix} f14 initial active={initialActive} source={Value("Source")} " +
                     $"effective=[{Effective()}]");

            SetBinding("MasterBinding", false);
            var masterOff = Value("IsActive");
            Log.Info($"{Prefix} f14 master-off active={masterOff}");

            SetBinding("MasterBinding", true);
            var masterOn = Value("IsActive");
            Log.Info($"{Prefix} f14 master-on active={masterOn}");

            var sourceType = Reflection.IsolationAssembly?.GetType("CharacterModIsolation.IsolationSource");
            if (sourceType is not null)
            {
                var owner = ProbeOwner();
                SetBinding("SourceBinding", Enum.ToObject(sourceType, 1));
                SetBinding("ManualIdsBinding", new List<string> { owner });
                Log.Info($"{Prefix} f14 manual owner={owner} source={Value("Source")} effective=[{Effective()}]");
            }
        }
        catch (Exception ex)
        {
            Log.Error($"{Prefix} f14 test failed: {ex}");
        }
    }

    private static async Task TestF15()
    {
        try
        {
            SetBinding("SourceBinding", Enum.ToObject(
                Reflection.IsolationAssembly?.GetType("CharacterModIsolation.IsolationSource") ?? typeof(int), 0));
            SetBinding("ManualIdsBinding", new List<string>());
            SetBinding("MasterBinding", true);
            SetBinding("EncountersBinding", true);
            SetBinding("EventsBinding", true);
            await Frames(3);
            LogContext("f15-start");

            var acts = ModelDb.Acts.ToList();
            var target = FindTarget(acts);
            if (target is null)
            {
                Log.Warn($"{Prefix} f15 no vanilla weak encounter target");
                return;
            }

            var (act, type) = target.Value;
            var baseline = FullEncounters(act)
                .Count(encounter => encounter.RoomType == RoomType.Monster && encounter.IsWeak);
            var owner = ProbeOwner();
            var oldOwner = SetOwner(type, owner);
            Log.Info($"{Prefix} f15 simulated owner type={type.FullName} owner={owner} old={oldOwner ?? "null"}");

            // This is the first access to the memoized AllWeakEncounters cache. If the host
            // cache was not warmed before filtering, the fake mod encounter is now baked into it.
            var active = Count(act.AllWeakEncounters);
            Log.Info($"{Prefix} f15 weak-baseline={baseline} weak-active={active}");

            SetBinding("EncountersBinding", false);
            var off = Count(act.AllWeakEncounters);
            Log.Info($"{Prefix} f15 encounters-off weak={off}");

            SetBinding("EncountersBinding", true);
            var on = Count(act.AllWeakEncounters);
            Log.Info($"{Prefix} f15 encounters-on weak={on}");

            RestoreOwner(type, oldOwner);

            if (off > active && on <= active && off >= baseline)
                Log.Info($"{Prefix} f15 PASS cache-restored baseline={baseline} active={active} off={off} on={on}");
            else
                Log.Warn($"{Prefix} f15 INCONCLUSIVE baseline={baseline} active={active} off={off} on={on}");
        }
        catch (Exception ex)
        {
            Log.Error($"{Prefix} f15 test failed: {ex}");
        }
    }

    private static string ProbeOwner()
    {
        var configured = Environment.GetEnvironmentVariable("CMI_PROBE_OWNER")?.Trim();
        if (!string.IsNullOrEmpty(configured))
            return configured;

        var effective = Reflection.Property("CharacterModIsolation.RunContext", "EffectiveModIds")
            as IEnumerable<string>;
        if (effective is null)
            return "Watcher";

        var ids = effective.ToList();
        return ids.FirstOrDefault(id => string.Equals(id, "Watcher", StringComparison.Ordinal))
               ?? ids.FirstOrDefault()
               ?? "Watcher";
    }

    private static void TestFilterThroughput()
    {
        try
        {
            var acts = ModelDb.Acts.ToList();
            var act = acts.FirstOrDefault();
            if (act is null)
            {
                Log.Warn($"{Prefix} perf no act");
                return;
            }

            var watch = Stopwatch.StartNew();
            const int loops = 1000;
            for (var i = 0; i < loops; i++)
            {
                _ = act.AllEncounters.Count();
                _ = act.AllWeakEncounters.Count();
                _ = act.AllRegularEncounters.Count();
                _ = act.AllEliteEncounters.Count();
                _ = act.AllBossEncounters.Count();
                _ = act.AllMonsters.Count();
                _ = act.AllEvents.Count();
                _ = ModelDb.AllEvents.Count();
                _ = ModelDb.AllEncounters.Count();
            }

            watch.Stop();
            Log.Info($"{Prefix} perf model-loop calls=9x{loops} elapsed_ms={watch.Elapsed.TotalMilliseconds:F1}");

            var state = RunManager.Instance?.DebugOnlyGetState();
            var unlock = state?.Players.FirstOrDefault()?.UnlockState;
            if (unlock is null)
            {
                Log.Warn($"{Prefix} perf card-loop unlock-missing");
                return;
            }

            var pools = ModelDb.AllCardPools.ToList();
            watch.Restart();
            const int cardLoops = 100;
            foreach (var pool in pools)
            {
                for (var i = 0; i < cardLoops; i++)
                    _ = pool.GetUnlockedCards(unlock, CardMultiplayerConstraint.None).Count();
            }

            watch.Stop();
            Log.Info($"{Prefix} perf card-loop pools={pools.Count} calls={pools.Count * cardLoops} " +
                     $"elapsed_ms={watch.Elapsed.TotalMilliseconds:F1}");

            var relicPools = ModelDb.AllRelicPools.ToList();
            watch.Restart();
            foreach (var pool in relicPools)
            {
                for (var i = 0; i < cardLoops; i++)
                    _ = pool.GetUnlockedRelics(unlock).Count();
            }

            watch.Stop();
            Log.Info($"{Prefix} perf relic-loop pools={relicPools.Count} calls={relicPools.Count * cardLoops} " +
                     $"elapsed_ms={watch.Elapsed.TotalMilliseconds:F1}");

            var potionPools = ModelDb.AllPotionPools.ToList();
            watch.Restart();
            foreach (var pool in potionPools)
            {
                for (var i = 0; i < cardLoops; i++)
                    _ = pool.GetUnlockedPotions(unlock).Count();
            }

            watch.Stop();
            Log.Info($"{Prefix} perf potion-loop pools={potionPools.Count} calls={potionPools.Count * cardLoops} " +
                     $"elapsed_ms={watch.Elapsed.TotalMilliseconds:F1}");
        }
        catch (Exception ex)
        {
            Log.Error($"{Prefix} perf throughput failed: {ex}");
        }
    }

    private static (ActModel Act, Type Type)? FindTarget(IEnumerable<ActModel> acts)
    {
        foreach (var act in acts)
        {
            try
            {
                var type = FullEncounters(act)
                    .Where(encounter => encounter.RoomType == RoomType.Monster && encounter.IsWeak)
                    .Select(encounter => encounter.GetType())
                    .FirstOrDefault(candidate => Reflection.Owner(candidate) is null);
                if (type is not null)
                    return (act, type);
            }
            catch (Exception ex)
            {
                Log.Warn($"{Prefix} f15 act {act.Id.Entry} weak read failed: {ex.Message}");
            }
        }

        return null;
    }

    private static IEnumerable<EncounterModel> FullEncounters(ActModel act)
    {
        try
        {
            var field = typeof(ActModel).GetField(
                "_allEncounters", BindingFlags.NonPublic | BindingFlags.Instance);
            if (field?.GetValue(act) is IEnumerable<EncounterModel> cached)
                return cached;
        }
        catch
        {
            // Fall back to the public getter below.
        }

        return act.AllEncounters;
    }

    private static int Count(IEnumerable source)
    {
        var count = 0;
        foreach (var _ in source)
            count++;
        return count;
    }

    private static string? SetOwner(Type type, string owner)
    {
        var dict = OwnerMap();
        if (dict is null)
            return null;

        dict.TryGetValue(type, out var old);
        dict[type] = owner;
        return old;
    }

    private static void RestoreOwner(Type type, string? old)
    {
        var dict = OwnerMap();
        if (dict is null)
            return;

        if (old is null)
            dict.TryRemove(type, out _);
        else
            dict[type] = old;
    }

    private static ConcurrentDictionary<Type, string>? OwnerMap()
    {
        try
        {
            var type = Reflection.IsolationAssembly?.GetType("CharacterModIsolation.ContentOwnership");
            return type?.GetField("TypeOwners", BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null)
                as ConcurrentDictionary<Type, string>;
        }
        catch
        {
            return null;
        }
    }

    private static void LogContext(string phase)
    {
        Log.Info($"{Prefix} f14f15 {phase} active={Value("IsActive")} reason={Value("Reason")} " +
                 $"source={Value("Source")} effective=[{Effective()}]");
    }

    private static string Effective()
    {
        var value = Reflection.Property("CharacterModIsolation.RunContext", "EffectiveModIds");
        return value is IEnumerable<string> ids
            ? string.Join(",", ids.OrderBy(static id => id, StringComparer.Ordinal))
            : "null";
    }

    private static string Value(string property) =>
        Reflection.Property("CharacterModIsolation.RunContext", property)?.ToString() ?? "null";

    private static async Task StartVanillaRun()
    {
        var character = ModelDb.Character<Regent>();
        var method = typeof(NGame)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .FirstOrDefault(candidate =>
                candidate.Name == "StartNewSingleplayerRun" &&
                candidate.GetParameters().Length >= 8);
        if (method is null)
            throw new MissingMethodException(nameof(NGame), "StartNewSingleplayerRun");

        var parameters = method.GetParameters();
        object?[] args;
        if (parameters[0].ParameterType.Name == "Player")
        {
            var unlock = new UnlockState(SaveManager.Instance.Progress);
            var player = Player.CreateForNewRun(character, unlock, 1UL);
            args =
            [
                player,
                false,
                ActModel.GetDefaultList(),
                Array.Empty<ModifierModel>(),
                "1",
                GameMode.Standard,
                false,
                0,
                null,
            ];
        }
        else
        {
            args =
            [
                character,
                false,
                ActModel.GetDefaultList(),
                Array.Empty<ModifierModel>(),
                "1",
                GameMode.Standard,
                0,
                null,
            ];
        }

        Log.Info($"{Prefix} f14f15 start-run character={character.Id.Entry} parameters={parameters.Length}");
        if (method.Invoke(NGame.Instance, args) is not Task task)
            throw new InvalidOperationException("StartNewSingleplayerRun did not return a Task");
        var completed = await Task.WhenAny(task, Task.Delay(30000));
        Log.Info($"{Prefix} f14f15 start-run await={ReferenceEquals(completed, task)}");
        await Frames(5);
    }

    private static void Capture()
    {
        try
        {
            _master = ReadBinding("MasterBinding");
            _source = ReadBinding("SourceBinding");
            _manual = ReadBinding("ManualIdsBinding");
            _encounters = ReadBinding("EncountersBinding");
            _events = ReadBinding("EventsBinding");
            _captured = true;
            Log.Info($"{Prefix} f14f15 captured master={_master} source={_source} " +
                     $"manual={Describe(_manual)} encounters={_encounters}");
        }
        catch (Exception ex)
        {
            Log.Warn($"{Prefix} f14f15 capture failed: {ex.Message}");
        }
    }

    private static void Restore()
    {
        if (_restored || !_captured)
            return;

        _restored = true;
        try
        {
            if (_master is not null)
                SetBinding("MasterBinding", _master);
            if (_source is not null)
                SetBinding("SourceBinding", _source);
            if (_manual is not null)
                SetBinding("ManualIdsBinding", _manual);
            if (_encounters is not null)
                SetBinding("EncountersBinding", _encounters);
            if (_events is not null)
                SetBinding("EventsBinding", _events);
            Log.Info($"{Prefix} f14f15 restored");
        }
        catch (Exception ex)
        {
            Log.Error($"{Prefix} f14f15 restore failed: {ex}");
        }
    }

    private static object? ReadBinding(string name)
    {
        var binding = Binding(name);
        return binding?.GetType().GetMethod("Read")?.Invoke(binding, null);
    }

    private static void SetBinding(string name, object value)
    {
        var binding = Binding(name);
        if (binding is null)
            throw new MissingMemberException("CharacterModIsolation.ModSettings", name);

        binding.GetType().GetMethod("Write")?.Invoke(binding, [value]);
        binding.GetType().GetMethod("Save")?.Invoke(binding, null);
        Log.Info($"{Prefix} f14f15 set {name}={Describe(value)}");
    }

    private static object? Binding(string name) =>
        Reflection.IsolationAssembly?.GetType("CharacterModIsolation.ModSettings")
            ?.GetProperty(name, BindingFlags.NonPublic | BindingFlags.Static)
            ?.GetValue(null);

    private static string Describe(object? value) =>
        value is IEnumerable<string> items ? "[" + string.Join(",", items) + "]" : value?.ToString() ?? "null";

    private static async Task Frames(int count)
    {
        for (var i = 0; i < count; i++)
            await NGame.Instance.AwaitProcessFrame();
    }
}
