using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes;

namespace ScenarioProbe;

[ModInitializer(nameof(Init))]
public static class Probe
{
    private static long _helloDelayStarted;
    private static int _helloDelayLogged;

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
}
