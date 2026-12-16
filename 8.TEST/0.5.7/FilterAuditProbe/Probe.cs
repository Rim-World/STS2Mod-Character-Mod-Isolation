using System.Reflection;
using System.Runtime.CompilerServices;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Runs;

namespace ScenarioProbe;

[ModInitializer(nameof(Init))]
public static class Probe
{
    private const BindingFlags StaticAny = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
    private const BindingFlags InstanceAny = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private static readonly ConditionalWeakTable<object, object> Audited = new();
    private static long _helloDelayStarted;
    private static int _helloDelayLogged;
    private static int _auditCount;

    public static void Init()
    {
        if (System.Environment.GetEnvironmentVariable("CMI_SCENARIO_PROBE") != "1")
            return;

        try
        {
            var target = AccessTools.Method(typeof(NGame), nameof(NGame.IsReleaseGame))
                         ?? throw new MissingMethodException(typeof(NGame).FullName, nameof(NGame.IsReleaseGame));
            var prefix = new HarmonyMethod(typeof(Probe).GetMethod(nameof(AllowBuiltInRunner),
                BindingFlags.NonPublic | BindingFlags.Static)
                ?? throw new MissingMethodException(typeof(Probe).FullName, nameof(AllowBuiltInRunner)));
            new Harmony("ScenarioProbe.release-gate").Patch(target, prefix: prefix);
            GD.Print("[ScenarioProbe] release-gate bypass installed");
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[ScenarioProbe] release-gate patch failed: {ex}");
            return;
        }

        _ = Task.Run(ConfigureSettingsAsync);
        _ = Task.Run(AuditLoopAsync);
    }

    private static bool AllowBuiltInRunner(ref bool __result)
    {
        __result = false;
        return false;
    }

    private static async Task ConfigureSettingsAsync()
    {
        try
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            for (var attempt = 0; attempt < 240; attempt++)
            {
                assemblies = AppDomain.CurrentDomain.GetAssemblies();
                if (assemblies.Any(assembly => assembly.GetName().Name == "CharacterModIsolation") &&
                    assemblies.Any(assembly => assembly.GetName().Name == "STS2-RitsuLib"))
                    break;
                await Task.Delay(250);
            }

            var cmi = assemblies.FirstOrDefault(assembly => assembly.GetName().Name == "CharacterModIsolation")
                      ?? throw new InvalidOperationException("CMI assembly not loaded");
            var ritsu = assemblies.FirstOrDefault(assembly => assembly.GetName().Name == "STS2-RitsuLib")
                        ?? throw new InvalidOperationException("RitsuLib assembly not loaded");
            InstallHelloDelay(cmi);
            await Task.Delay(500);

            var storeType = ritsu.GetType("STS2RitsuLib.Data.ModDataStore", true)!;
            var store = storeType.GetMethod("For", BindingFlags.Public | BindingFlags.Static)!
                .Invoke(null, new object[] { "CharacterModIsolation" })!;
            var modelType = cmi.GetType("CharacterModIsolation.SettingsModel", true)!;
            var sourceType = cmi.GetType("CharacterModIsolation.IsolationSource", true)!;
            var get = storeType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .First(method => method.Name == "Get" && method.IsGenericMethodDefinition)
                .MakeGenericMethod(modelType);
            var model = get.Invoke(store, new object[] { "settings" })!;
            var manualIds = (System.Environment.GetEnvironmentVariable("CMI_SCENARIO_MODS") ?? "Watcher")
                .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            modelType.GetProperty("SchemaVersion")!.SetValue(model, 1);
            modelType.GetProperty("MasterEnabled")!.SetValue(model, true);
            modelType.GetProperty("MultiplayerEnabled")!.SetValue(model, true);
            modelType.GetProperty("Source")!.SetValue(model, Enum.ToObject(sourceType, 1));
            modelType.GetProperty("ManualModIds")!.SetValue(model, manualIds);
            modelType.GetProperty("ManualOnlyDetected")!.SetValue(model, false);
            foreach (var name in new[]
                     {
                         "FilterCards", "FilterRelics", "FilterPotions", "FilterEvents", "FilterEncounters",
                         "FilterAncients", "FilterActs"
                     })
                modelType.GetProperty(name)!.SetValue(model, true);

            cmi.GetType("CharacterModIsolation.ModSettings", true)!
                .GetMethod("Invalidate", BindingFlags.NonPublic | BindingFlags.Static)!
                .Invoke(null, null);
            storeType.GetMethod("Save", new[] { typeof(string) })!.Invoke(store, new object[] { "settings" });
            GD.Print($"[ScenarioProbe] settings configured manual=[{string.Join(",", manualIds)}]");
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[ScenarioProbe] settings failed: {ex}");
        }
    }

    private static void InstallHelloDelay(Assembly cmi)
    {
        var delayText = System.Environment.GetEnvironmentVariable("CMI_SCENARIO_DELAY_HELLO_MS");
        var role = System.Environment.GetEnvironmentVariable("CMI_SCENARIO_ROLE") ?? string.Empty;
        if (!int.TryParse(delayText, out var delay) || delay <= 0 ||
            string.Equals(role, "host", StringComparison.OrdinalIgnoreCase))
            return;
        var target = cmi.GetType("CharacterModIsolation.MultiplayerPolicyService", true)!
            .GetMethod("SendSessionHello", BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new MissingMethodException("MultiplayerPolicyService", "SendSessionHello");
        var prefix = new HarmonyMethod(typeof(Probe).GetMethod(nameof(DelayClientHelloPrefix),
            BindingFlags.NonPublic | BindingFlags.Static)!);
        new Harmony("ScenarioProbe.hello-delay").Patch(target, prefix: prefix);
        GD.Print($"[ScenarioProbe] client hello delay armed ms={delay}");
    }

    private static bool DelayClientHelloPrefix()
    {
        var delay = int.Parse(System.Environment.GetEnvironmentVariable("CMI_SCENARIO_DELAY_HELLO_MS") ?? "0");
        var now = System.Environment.TickCount64;
        var first = Interlocked.Read(ref _helloDelayStarted);
        if (first == 0)
        {
            first = now;
            Interlocked.CompareExchange(ref _helloDelayStarted, first, 0);
        }
        if (now - first < delay)
        {
            if (Interlocked.Exchange(ref _helloDelayLogged, 1) == 0)
                GD.Print($"[ScenarioProbe] first client hello withheld for {delay} ms");
            return false;
        }
        return true;
    }

    private static async Task AuditLoopAsync()
    {
        for (var attempt = 0; attempt < 240; attempt++)
        {
            if (NGame.Instance is not null)
                break;
            await Task.Delay(250);
        }
        for (var tick = 0; tick < 1200; tick++)
        {
            await Task.Delay(500);
            if (Volatile.Read(ref _auditCount) >= 2)
                return;
            try
            {
                Callable.From(TryAudit).CallDeferred();
            }
            catch (ObjectDisposedException)
            {
                return;
            }
        }
    }

    private static void TryAudit()
    {
        try
        {
            var cmi = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(assembly => assembly.GetName().Name == "CharacterModIsolation");
            if (cmi is null)
                return;
            var policy = cmi.GetType("CharacterModIsolation.FilterPolicy", true);
            if (policy is null)
                return;
            bool Active(string name) => policy.GetProperty(name, StaticAny)?.GetValue(null) is true;
            if (!Active("CardsActive") || !Active("RelicsActive") || !Active("PotionsActive"))
                return;

            var state = RunManager.Instance?.DebugOnlyGetState();
            if (state is null || Audited.TryGetValue(state, out _))
                return;
            Audited.Add(state, new object());
            Audit(state);
            Interlocked.Increment(ref _auditCount);
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[FilterAudit] failed: {ex}");
        }
    }

    private static void Audit(RunState state)
    {
        var cardField = typeof(CardPoolModel).GetField("_allCards", InstanceAny);
        var cardDetails = new List<string>();
        var rawCards = 0;
        var allowedCards = 0;
        var rawWatcherCards = 0;
        var allowedWatcherCards = 0;
        var unlockedReturnedWatcherCards = 0;
        foreach (var pool in ModelDb.AllCardPools)
        {
            var allowed = pool.AllCards.ToList();
            var unlocked = pool.GetUnlockedCards(state.UnlockState, CardMultiplayerConstraint.None).ToList();
            var raw = cardField?.GetValue(pool) as CardModel[] ?? allowed.ToArray();
            var rawWatcher = raw.Count(IsWatcher);
            var allowedWatcher = allowed.Count(IsWatcher);
            var unlockedWatcher = unlocked.Count(IsWatcher);
            rawCards += raw.Length;
            allowedCards += allowed.Count;
            rawWatcherCards += rawWatcher;
            allowedWatcherCards += allowedWatcher;
            unlockedReturnedWatcherCards += unlockedWatcher;
            if (rawWatcher > 0 || allowed.Count != raw.Length || allowedWatcher > 0 || unlockedWatcher > 0)
                cardDetails.Add($"{pool.GetType().Name}:raw={raw.Length},allowed={allowed.Count}," +
                                $"unlocked={unlocked.Count},watcherRaw={rawWatcher}," +
                                $"watcherAllowed={allowedWatcher},watcherUnlocked={unlockedWatcher}");
        }

        var relicDetails = new List<string>();
        var rawRelics = 0;
        var allowedRelics = 0;
        var rawWatcherRelics = 0;
        var allowedWatcherRelics = 0;
        foreach (var pool in ModelDb.AllRelicPools)
        {
            var raw = pool.AllRelics.ToList();
            var allowed = pool.GetUnlockedRelics(state.UnlockState).ToList();
            var rawWatcher = raw.Count(IsWatcher);
            var allowedWatcher = allowed.Count(IsWatcher);
            rawRelics += raw.Count;
            allowedRelics += allowed.Count;
            rawWatcherRelics += rawWatcher;
            allowedWatcherRelics += allowedWatcher;
            if (rawWatcher > 0 || allowedWatcher > 0)
                relicDetails.Add($"{pool.GetType().Name}:raw={raw.Count},allowed={allowed.Count}," +
                                 $"watcherRaw={rawWatcher},watcherAllowed={allowedWatcher}");
        }

        var potionDetails = new List<string>();
        var rawPotions = 0;
        var allowedPotions = 0;
        var rawWatcherPotions = 0;
        var allowedWatcherPotions = 0;
        foreach (var pool in ModelDb.AllPotionPools)
        {
            var raw = pool.AllPotions.ToList();
            var allowed = pool.GetUnlockedPotions(state.UnlockState).ToList();
            var rawWatcher = raw.Count(IsWatcher);
            var allowedWatcher = allowed.Count(IsWatcher);
            rawPotions += raw.Count;
            allowedPotions += allowed.Count;
            rawWatcherPotions += rawWatcher;
            allowedWatcherPotions += allowedWatcher;
            if (rawWatcher > 0 || allowedWatcher > 0)
                potionDetails.Add($"{pool.GetType().Name}:raw={raw.Count},allowed={allowed.Count}," +
                                  $"watcherRaw={rawWatcher},watcherAllowed={allowedWatcher}");
        }

        GD.Print("[FilterAudit] state=" + RuntimeHelpers.GetHashCode(state) +
                 $" cards rawTotal={rawCards} allowedTotal={allowedCards} watcherRaw={rawWatcherCards} " +
                 $"watcherAllowed={allowedWatcherCards} watcherUnlocked={unlockedReturnedWatcherCards}");
        GD.Print("[FilterAudit] cardPools " + string.Join(" | ", cardDetails));
        GD.Print("[FilterAudit] relics rawTotal=" + rawRelics + " allowedTotal=" + allowedRelics +
                 " watcherRaw=" + rawWatcherRelics + " watcherAllowed=" + allowedWatcherRelics);
        GD.Print("[FilterAudit] relicPools " + string.Join(" | ", relicDetails));
        GD.Print("[FilterAudit] potions rawTotal=" + rawPotions + " allowedTotal=" + allowedPotions +
                 " watcherRaw=" + rawWatcherPotions + " watcherAllowed=" + allowedWatcherPotions);
        GD.Print("[FilterAudit] potionPools " + string.Join(" | ", potionDetails));
    }

    private static bool IsWatcher(object model) =>
        string.Equals(model.GetType().Assembly.GetName().Name, "Watcher", StringComparison.Ordinal);
}
