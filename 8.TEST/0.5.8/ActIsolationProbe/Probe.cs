using System.Reflection;
using System.Text.Json;
using Godot;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Unlocks;

namespace ActIsolationProbe;

[ModInitializer(nameof(Init))]
public static class Probe
{
    private const BindingFlags StaticAny = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
    private const BindingFlags InstanceAny = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private static readonly string ResultPath = System.Environment.GetEnvironmentVariable("CMI_ACT_PROBE_OUT") ?? string.Empty;

    public static void Init()
    {
        if (System.Environment.GetEnvironmentVariable("CMI_ACT_PROBE") != "1")
            return;
        _ = Task.Run(WaitThenScheduleAsync);
    }

    private static async Task WaitThenScheduleAsync()
    {
        for (var attempt = 0; attempt < 240; attempt++)
        {
            if (NGame.Instance is not null)
                break;
            await Task.Delay(250);
        }
        for (var attempt = 0; attempt < 240; attempt++)
        {
            var cmi = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(assembly => assembly.GetName().Name == "CharacterModIsolation");
            var registry = cmi?.GetType("CharacterModIsolation.PatchRegistry");
            var installed = registry?.GetField("_installed", StaticAny)?.GetValue(null) as bool?;
            if (installed == true)
                break;
            await Task.Delay(250);
        }
        await Task.Delay(500);
        try
        {
            Callable.From(Run).CallDeferred();
        }
        catch (Exception ex)
        {
            WriteResult(new Dictionary<string, object> { ["fatal"] = ex.ToString() });
            Quit();
        }
    }

    private static void Run()
    {
        var result = new Dictionary<string, object>();
        try
        {
            var cmi = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(assembly => assembly.GetName().Name == "CharacterModIsolation")
                ?? throw new InvalidOperationException("CharacterModIsolation is not loaded");
            var registry = cmi.GetType("CharacterModIsolation.PatchRegistry", true)!;
            var installed = registry.GetField("_installed", StaticAny)?.GetValue(null) as bool?;
            result["patchesInstalled"] = installed == true;
            if (installed != true)
                throw new InvalidOperationException("CMI patches are not installed at probe time");
            var policyStoreType = cmi.GetType("CharacterModIsolation.PolicyStore", true)!;
            var runPolicyType = cmi.GetType("CharacterModIsolation.RunPolicy", true)!;
            var setHostPolicy = policyStoreType.GetMethod("SetHostPolicy", StaticAny)
                ?? throw new MissingMethodException("PolicyStore", "SetHostPolicy");
            var clearOverride = policyStoreType.GetMethod("ClearOverride", StaticAny)
                ?? throw new MissingMethodException("PolicyStore", "ClearOverride");
            var defaultActMethod = cmi.GetType("CharacterModIsolation.Patches.ActPatches", true)!
                .GetMethod("DefaultAct", StaticAny)
                ?? throw new MissingMethodException("ActPatches", "DefaultAct");

            var allActs = ModelDb.Acts.ToList();
            result["allActs"] = allActs.Select(Describe).ToList();
            result["shinjukuLoaded"] = allActs.Any(IsShinjuku);

            clearOverride.Invoke(null, null);
            result["unfiltered"] = Snapshot("unfiltered");

            SetPolicy(runPolicyType, setHostPolicy, isolated: ["wtw"], protectedIds: []);
            result["isolatedWtw"] = Snapshot("isolatedWtw");
            AddDefaultIndex3(result, defaultActMethod, "isolatedWtw");

            SetPolicy(runPolicyType, setHostPolicy, isolated: [], protectedIds: ["wtw"]);
            result["protectedWtw"] = Snapshot("protectedWtw");
            AddDefaultIndex3(result, defaultActMethod, "protectedWtw");

            clearOverride.Invoke(null, null);
        }
        catch (Exception ex)
        {
            result["fatal"] = ex.ToString();
        }
        result["completed"] = true;
        WriteResult(result);
        Quit();
    }

    private static Dictionary<string, object> Snapshot(string name)
    {
        var snapshot = new Dictionary<string, object>();
        var byIndex = ModelDb.ActsByIndex.Select(bucket => bucket.Select(Describe).ToList()).ToList();
        snapshot["actsByIndex"] = byIndex;
        var final = ActModel.GetRandomList(new Rng(20261217UL), UnlockState.all, false).ToList();
        snapshot["getRandomList"] = final.Select(Describe).ToList();
        snapshot["finalCount"] = final.Count;
        snapshot["finalHasShinjuku"] = final.Any(IsShinjuku);
        snapshot["finalShinjukuCount"] = final.Count(IsShinjuku);
        var defaults = ActModel.GetDefaultList().ToList();
        snapshot["getDefaultList"] = defaults.Select(Describe).ToList();
        snapshot["defaultHasShinjuku"] = defaults.Any(IsShinjuku);
        return snapshot;
    }

    private static void AddDefaultIndex3(Dictionary<string, object> result, MethodInfo defaultActMethod, string key)
    {
        var act = defaultActMethod.Invoke(null, [3]) as ActModel;
        var defaults = (Dictionary<string, object>)result[key];
        defaults["defaultActForIndex3"] = act is null ? "null" : Describe(act);
        var act0 = defaultActMethod.Invoke(null, [0]) as ActModel;
        defaults["defaultActForIndex0"] = act0 is null ? "null" : Describe(act0);
    }

    private static void SetPolicy(Type runPolicyType, MethodInfo setHostPolicy,
        string[] isolated, string[] protectedIds)
    {
        var policy = Activator.CreateInstance(runPolicyType, nonPublic: true)
            ?? throw new InvalidOperationException("RunPolicy creation failed");
        void Set(string name, object value) =>
            (runPolicyType.GetProperty(name, InstanceAny)
             ?? throw new MissingMemberException(name)).SetValue(policy, value);
        Set("PolicyHash", string.Empty);
        Set("GameVersion", "v0.115.0");
        Set("CmiVersion", "test");
        Set("RitsuLibVersion", "0.6.23");
        Set("ModSetHash", string.Empty);
        Set("Source", "Auto");
        Set("Active", true);
        Set("MasterEnabled", true);
        foreach (var flag in new[]
                 {
                     "FilterCards", "FilterRelics", "FilterPotions", "FilterEvents",
                     "FilterEncounters", "FilterAncients", "FilterActs"
                 })
            Set(flag, true);
        Set("ProtectedModIds", protectedIds);
        Set("IsolatedModIds", isolated);
        Set("DetectedCharacterModIds", new[] { "wtw" });
        setHostPolicy.Invoke(null, [policy]);
    }

    private static bool IsShinjuku(ActModel act) =>
        string.Equals(act.GetType().Name, "ShinjukuAct", StringComparison.Ordinal);

    private static string Describe(ActModel act) =>
        $"{act.Id.Entry}|{act.Index}|{act.IsDefault}|{act.GetType().FullName}";

    private static void WriteResult(Dictionary<string, object> result)
    {
        var json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
        GD.Print("[ActProbe] RESULT " + json);
        if (ResultPath.Length > 0)
            File.WriteAllText(ResultPath, json);
    }

    private static void Quit()
    {
        try
        {
            ((SceneTree)Engine.GetMainLoop()).Quit(0);
        }
        catch (Exception ex)
        {
            GD.PrintErr("[ActProbe] quit failed: " + ex);
        }
    }
}
