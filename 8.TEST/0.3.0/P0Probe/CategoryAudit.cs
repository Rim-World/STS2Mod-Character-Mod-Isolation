using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace P0Probe;

/// <summary>
/// Test-only category and live-settings audit. It toggles the CMI settings
/// model, forces a policy refresh, and checks the actual content collections.
/// </summary>
internal static class CategoryAudit
{
    private static readonly string[] Categories =
    {
        "FilterCards", "FilterRelics", "FilterPotions", "FilterEvents",
        "FilterEncounters", "FilterAncients", "FilterActs",
    };

    private static Assembly Cmi =>
        AppDomain.CurrentDomain.GetAssemblies()
            .First(a => a.GetName().Name == "CharacterModIsolation");

    public static void Run(RunState state, Player player)
    {
        if (Environment.GetEnvironmentVariable("CMI_PROBE_CATEGORIES") != "1")
            return;

        try
        {
            var isolated = Set("IsolatedModIds");
            Log.Info($"{Probe.Prefix} category begin isolated=[{string.Join(",", isolated)}]");

            var baseline = Capture(state, player, isolated);
            CheckActualAncients(state, isolated);
            foreach (var name in Categories)
            {
                var activeProperty = name switch
                {
                    "FilterCards" => "CardsActive",
                    "FilterRelics" => "RelicsActive",
                    "FilterPotions" => "PotionsActive",
                    "FilterEvents" => "EventsActive",
                    "FilterEncounters" => "EncountersActive",
                    "FilterAncients" => "AncientsActive",
                    _ => "ActsActive",
                };
                Log.Info($"{Probe.Prefix} category {name} before active={Active(activeProperty)} " +
                         $"total={baseline.Total(name)} mods={baseline.Mods(name)}");
                if (baseline.Mods(name) > 0 && name != "FilterAncients")
                    Log.Error($"{Probe.Prefix} category LEAK {name} baselineMods={baseline.Mods(name)}");
                else if (name == "FilterAncients" && baseline.Mods(name) > 0)
                    Log.Info($"{Probe.Prefix} category raw {name} " +
                             $"baselineMods={baseline.Mods(name)} (modeldb order; actual acts checked separately)");

                SetFlag(name, false);
                Ensure();
                var offActive = Active(activeProperty);
                var off = Capture(state, player, isolated);
                Log.Info($"{Probe.Prefix} category {name} after active={offActive} " +
                         $"total={off.Total(name)} mods={off.Mods(name)}");
                if (offActive)
                    Log.Error($"{Probe.Prefix} category FAIL {name} still active after off");
                if (off.Total(name) < baseline.Total(name))
                    Log.Error($"{Probe.Prefix} category FAIL {name} shrank after off");

                SetFlag(name, true);
                Ensure();
                if (!Active(activeProperty))
                    Log.Error($"{Probe.Prefix} category FAIL {name} did not reactivate");
            }

            SetMaster(false);
            Ensure();
            Log.Info($"{Probe.Prefix} category master active={Active("Active")}");
            if (Active("Active"))
                Log.Error($"{Probe.Prefix} category FAIL master-off still active");
            SetMaster(true);
            Ensure();
            if (!Active("Active"))
                Log.Error($"{Probe.Prefix} category FAIL master-on not active");

            SetManual();
            Ensure();
            Log.Info($"{Probe.Prefix} category manual active={Active("Active")} " +
                     $"isolated=[{string.Join(",", Set("IsolatedModIds"))}]");
            SetAuto();
            Ensure();
            Log.Info($"{Probe.Prefix} category restored active={Active("Active")} " +
                     $"isolated=[{string.Join(",", Set("IsolatedModIds"))}]");
        }
        catch (Exception ex)
        {
            Log.Error($"{Probe.Prefix} category failed: {ex}");
        }
    }

    private static AuditSnapshot Capture(RunState state, Player player, HashSet<string> isolated)
    {
        var cards = ModelDb.AllCardPools
            .SelectMany(pool => pool.GetUnlockedCards(player.UnlockState, CardMultiplayerConstraint.None))
            .GroupBy(card => card.Id)
            .Select(group => group.First())
            .Cast<object>()
            .ToList();
        var relics = ModelDb.AllRelicPools
            .SelectMany(pool => pool.GetUnlockedRelics(player.UnlockState))
            .GroupBy(relic => relic.Id)
            .Select(group => group.First())
            .Cast<object>()
            .ToList();
        var potions = ModelDb.AllPotionPools
            .SelectMany(pool => pool.GetUnlockedPotions(player.UnlockState))
            .GroupBy(potion => potion.Id)
            .Select(group => group.First())
            .Cast<object>()
            .ToList();
        var events = ModelDb.AllEvents.Cast<object>().ToList();
        var ancients = ModelDb.AllSharedAncients.Cast<object>().ToList();
        var encounters = ModelDb.AllEncounters.Cast<object>().ToList();
        var acts = ModelDb.ActsByIndex.SelectMany(group => group).Cast<object>().ToList();
        return new AuditSnapshot(new Dictionary<string, List<object>>
        {
            ["FilterCards"] = cards,
            ["FilterRelics"] = relics,
            ["FilterPotions"] = potions,
            ["FilterEvents"] = events,
            ["FilterEncounters"] = encounters,
            ["FilterAncients"] = ancients,
            ["FilterActs"] = acts,
        }, isolated);
    }

    private sealed record AuditSnapshot(Dictionary<string, List<object>> Data, HashSet<string> Isolated)
    {
        public int Total(string category) => Data[category].Count;

        public int Mods(string category) => Data[category].Count(model =>
            Isolated.Contains(Owner(model.GetType()) ?? string.Empty));
    }

    private static void CheckActualAncients(RunState state, HashSet<string> isolated)
    {
        try
        {
            var actual = state.Acts
                .Select(act => act.Ancient)
                .Where(ancient => ancient is not null)
                .Select(ancient => (ancient.GetType().Name, Owner(ancient.GetType())))
                .ToList();
            var leaks = actual
                .Where(pair => pair.Item2 is { Length: > 0 } && isolated.Contains(pair.Item2))
                .ToList();
            Log.Info($"{Probe.Prefix} category actual-ancients " +
                     $"[{string.Join(",", actual.Select(pair => $"{pair.Item1}:{pair.Item2 ?? "vanilla"}"))}]");
            if (leaks.Count > 0)
                Log.Error($"{Probe.Prefix} category LEAK actual-ancients " +
                          $"[{string.Join(",", leaks.Select(pair => pair.Item1))}]");
        }
        catch (Exception ex)
        {
            Log.Warn($"{Probe.Prefix} category actual-ancients failed: {ex.Message}");
        }
    }

    private static string? Owner(Type type)
    {
        try
        {
            return Cmi.GetType("CharacterModIsolation.ContentOwnership")?
                .GetMethod("GetOwnerModId", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)?
                .Invoke(null, new object[] { type }) as string;
        }
        catch
        {
            return null;
        }
    }

    private static bool Active(string property)
    {
        try
        {
            return Cmi.GetType("CharacterModIsolation.FilterPolicy")?
                .GetProperty(property, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)?
                .GetValue(null) is true;
        }
        catch
        {
            return false;
        }
    }

    private static HashSet<string> Set(string property)
    {
        try
        {
            var value = Cmi.GetType("CharacterModIsolation.RunContext")?
                .GetProperty(property, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)?
                .GetValue(null);
            return value is IEnumerable<string> ids
                ? new HashSet<string>(ids, StringComparer.Ordinal)
                : new HashSet<string>(StringComparer.Ordinal);
        }
        catch
        {
            return new HashSet<string>(StringComparer.Ordinal);
        }
    }

    private static void SetFlag(string name, bool value)
    {
        var model = SettingsModel();
        model.GetType().GetProperty(name)!.SetValue(model, value);
        Invalidate();
    }

    private static void SetMaster(bool value)
    {
        var model = SettingsModel();
        model.GetType().GetProperty("MasterEnabled")!.SetValue(model, value);
        Invalidate();
    }

    private static void SetManual()
    {
        var model = SettingsModel();
        var sourceType = Cmi.GetType("CharacterModIsolation.IsolationSource")!;
        model.GetType().GetProperty("Source")!.SetValue(model, Enum.ToObject(sourceType, 1));
        model.GetType().GetProperty("ManualModIds")!.SetValue(model, new List<string> { "Watcher" });
        model.GetType().GetProperty("ManualOnlyDetected")!.SetValue(model, false);
        Invalidate();
    }

    private static void SetAuto()
    {
        var model = SettingsModel();
        var sourceType = Cmi.GetType("CharacterModIsolation.IsolationSource")!;
        model.GetType().GetProperty("Source")!.SetValue(model, Enum.ToObject(sourceType, 0));
        model.GetType().GetProperty("ManualModIds")!.SetValue(model, new List<string>());
        model.GetType().GetProperty("ManualOnlyDetected")!.SetValue(model, false);
        SetFlag("FilterCards", true);
        SetFlag("FilterRelics", true);
        SetFlag("FilterPotions", true);
        SetFlag("FilterEvents", true);
        SetFlag("FilterEncounters", true);
        SetFlag("FilterAncients", true);
        SetFlag("FilterActs", true);
        SetMaster(true);
    }

    private static object SettingsModel()
    {
        var ritsu = AppDomain.CurrentDomain.GetAssemblies()
            .First(a => a.GetName().Name == "STS2-RitsuLib");
        var storeType = ritsu.GetType("STS2RitsuLib.Data.ModDataStore", true)!;
        var store = storeType.GetMethod("For", BindingFlags.Public | BindingFlags.Static)!
            .Invoke(null, new object[] { "CharacterModIsolation" })!;
        var modelType = Cmi.GetType("CharacterModIsolation.SettingsModel", true)!;
        var get = storeType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .First(method => method.Name == "Get" && method.IsGenericMethodDefinition)
            .MakeGenericMethod(modelType);
        return get.Invoke(store, new object[] { "settings" })!;
    }

    private static void Invalidate() =>
        Cmi.GetType("CharacterModIsolation.ModSettings", true)?
            .GetMethod("Invalidate", BindingFlags.NonPublic | BindingFlags.Static)?
            .Invoke(null, null);

    private static void Ensure() =>
        Cmi.GetType("CharacterModIsolation.RunContext", true)?
            .GetMethod("EnsureForCurrentRun", BindingFlags.Public | BindingFlags.Static)?
            .Invoke(null, null);
}
