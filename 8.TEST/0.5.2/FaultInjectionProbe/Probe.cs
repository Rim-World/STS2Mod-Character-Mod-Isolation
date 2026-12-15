using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.AutoSlay.Helpers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Unlocks;

namespace FaultInjectionProbe;

[ModInitializer(nameof(Initialize))]
public static class Probe
{
    internal const string Prefix = "[FaultProbe]";

    internal static string Target =>
        System.Environment.GetEnvironmentVariable("CMI_FAULT_TARGET")?.Trim() is { Length: > 0 } value
            ? value
            : "DEFECT";

    internal static string Suite =>
        System.Environment.GetEnvironmentVariable("CMI_FAULT_SUITE")?.Trim().ToLowerInvariant() is { Length: > 0 } value
            ? value
            : "noncards";

    public static void Initialize()
    {
        Log.Info($"{Prefix} loaded target_character={Target} suite={Suite}");
        try
        {
            new Harmony("FaultInjectionProbe").PatchAll(typeof(Probe).Assembly);
            Log.Info($"{Prefix} harmony installed");
        }
        catch (Exception ex)
        {
            Log.Error($"{Prefix} harmony install failed: {ex}");
        }

        FaultInjector.Install();
    }
}

internal sealed class FaultInjectedException : Exception
{
    public FaultInjectedException(string target)
        : base($"CMI_FAULT_INJECTION target={target}")
    {
    }
}

internal static class FaultInjector
{
    public static string Target { get; private set; } = string.Empty;

    public static int Hits { get; private set; }

    public static void Arm(string target)
    {
        Hits = 0;
        Target = target;
    }

    public static void Disarm()
    {
        Target = string.Empty;
    }

    public static void MaybeThrow(MethodBase method)
    {
        var target = Target;
        if (target.Length == 0 || !string.Equals(target, method.Name, StringComparison.Ordinal))
            return;

        Hits++;
        throw new FaultInjectedException(target);
    }

    public static void Install()
    {
        try
        {
            var cmi = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(assembly => assembly.GetName().Name == "CharacterModIsolation")
                ?? throw new InvalidOperationException("CMI assembly not loaded");
            var policy = cmi.GetType("CharacterModIsolation.FilterPolicy", true)
                ?? throw new InvalidOperationException("FilterPolicy type missing");
            var prefix = new HarmonyMethod(typeof(FaultInjector).GetMethod(nameof(Prefix),
                BindingFlags.NonPublic | BindingFlags.Static)!);
            var names = new[]
            {
                "ShouldRemoveCharacter", "ShouldRemoveCard", "ShouldEmptyCardPool",
                "ShouldRemoveRelic", "ShouldEmptyRelicPool", "ShouldRemovePotion", "ShouldEmptyPotionPool",
                "ShouldRemoveEvent", "ShouldRemoveEncounter", "ShouldRemoveMonster",
                "ShouldRemoveAncient", "ShouldRemoveAct", "ShouldRemoveActForRun",
            };
            var patched = 0;
            foreach (var name in names)
            {
                var method = policy.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
                    ?? throw new MissingMethodException(policy.FullName, name);
                new Harmony("FaultInjectionProbe.predicate").Patch(method, prefix: prefix);
                patched++;
            }

            Log.Info($"{Probe.Prefix} predicate hooks installed={patched}");
        }
        catch (Exception ex)
        {
            Log.Error($"{Probe.Prefix} predicate hooks failed: {ex}");
        }
    }

    private static bool Prefix(MethodBase __originalMethod)
    {
        MaybeThrow(__originalMethod);
        return true;
    }
}

[HarmonyPatch(typeof(NGame), nameof(NGame.IsReleaseGame))]
internal static class ReleaseGatePatch
{
    [HarmonyPostfix]
    private static void Postfix(ref bool __result)
    {
        __result = false;
    }
}

internal static class CharacterPick
{
    internal static bool IsTarget(NCharacterSelectButton button)
    {
        try
        {
            var character = button.Character;
            if (character is null)
                return false;
            var id = character.Id.Entry;
            var type = character.GetType().Name;
            return string.Equals(id, Probe.Target, StringComparison.Ordinal) ||
                   string.Equals(type, Probe.Target, StringComparison.Ordinal) ||
                   string.Equals("CHARACTER." + id, Probe.Target, StringComparison.Ordinal);
        }
        catch
        {
            return false;
        }
    }

    internal static void SelectTarget(Node root, string phase)
    {
        try
        {
            var buttons = UiHelper.FindAll<NCharacterSelectButton>(root).ToList();
            var target = buttons.FirstOrDefault(IsTarget);
            if (target is null)
                return;
            foreach (var button in buttons)
            {
                try { button.UnlockIfPossible(); }
                catch { }
            }

            if (!target.IsSelected)
                target.Select();
            Log.Info($"{Probe.Prefix} character-select phase={phase} target={Probe.Target}");
        }
        catch (Exception ex)
        {
            Log.Error($"{Probe.Prefix} character selection failed: {ex}");
        }
    }
}

[HarmonyPatch(typeof(NCharacterSelectButton), nameof(NCharacterSelectButton.Select))]
internal static class ForceCharacterSelectPatch
{
    private static bool Prefix(NCharacterSelectButton __instance)
    {
        if (CharacterPick.IsTarget(__instance))
            return true;
        CharacterPick.SelectTarget(__instance.GetParent(), "select");
        return false;
    }
}

[HarmonyPatch(typeof(NCharacterSelectScreen), "OnSubmenuOpened")]
internal static class ForceCharacterOpenedPatch
{
    [HarmonyPostfix]
    private static void Postfix(NCharacterSelectScreen __instance)
    {
        CharacterPick.SelectTarget(__instance, "opened");
    }
}

[HarmonyPatch(typeof(RunManager), nameof(RunManager.SetUpNewSingleplayer))]
internal static class RunStartPatch
{
    [HarmonyPostfix]
    private static void Postfix(RunState state)
    {
        FaultAudit.Run(state);
    }
}

internal sealed class ProbeFailure : Exception
{
    public ProbeFailure(string message) : base(message)
    {
    }
}

internal sealed class PoolChoice
{
    public required string PoolName { get; init; }
    public required Func<List<object?>> Query { get; init; }
    public required int RawCount { get; init; }
    public required int NormalCount { get; init; }
}

internal static class FaultAudit
{
    private static bool _done;
    private static int _pass;
    private static int _fail;
    private static Assembly Cmi => AppDomain.CurrentDomain.GetAssemblies()
        .First(assembly => assembly.GetName().Name == "CharacterModIsolation");

    public static void Run(RunState state)
    {
        if (_done)
            return;
        _done = true;
        try
        {
            FaultInjector.Disarm();
            Log.Info($"{Probe.Prefix} begin game_run=true active={Value("FilterPolicy", "Active")} " +
                     $"reason={Value("RunContext", "Reason")} isolated=[{JoinSet("IsolatedModIds")}] " +
                     $"target_character={Probe.Target}");
            if (Value("FilterPolicy", "Active") is not true)
                throw new ProbeFailure("character filter context is not active");

            var player = state.Players.FirstOrDefault()
                ?? throw new ProbeFailure("no player in run state");
            Log.Info($"{Probe.Prefix} context character={player.Character.Id.Entry} " +
                     $"owner={Value("RunContext", "CurrentCharacterOwner") ?? "vanilla"} " +
                     $"isolated=[{JoinSet("IsolatedModIds")}]");

            if (Probe.Suite == "cards")
            {
                RunCardOnlySuite(state, player);
            }
            else
            {
                RunListSuite(state, player);
                RunOrobasSuite();
            }
        }
        catch (Exception ex)
        {
            RecordFail("harness", ex.GetType().Name, Describe(ex));
        }
        finally
        {
            FaultInjector.Disarm();
            SetMaster(true);
            Ensure();
        }

        Log.Info($"{Probe.Prefix} tests complete pass={_pass} fail={_fail}");
        ScheduleQuit(_fail == 0 ? 0 : 2);
    }

    private static void RunListSuite(RunState state, Player player)
    {
        var acts = state.Acts.ToList();
        var act = acts.FirstOrDefault() ?? throw new ProbeFailure("no act in run state");

        CheckList("characters", "ShouldRemoveCharacter", "UnlockState.Characters",
            () => Materialize(player.UnlockState.Characters), requireRemoval: true);

        var cards = ModelDb.AllCardPools.ToList();
        var relics = ModelDb.AllRelicPools.ToList();
        var potions = ModelDb.AllPotionPools.ToList();

        SetMaster(false);
        Ensure();
        var rawCards = cards.Select(pool => Materialize(pool.GetUnlockedCards(
            player.UnlockState, player.RunState.CardMultiplayerConstraint))).ToList();
        var rawCardSources = cards.Select(pool => Materialize(pool.AllCards)).ToList();
        var rawRelics = relics.Select(pool => Materialize(pool.GetUnlockedRelics(player.UnlockState))).ToList();
        var rawPotions = potions.Select(pool => Materialize(pool.GetUnlockedPotions(player.UnlockState))).ToList();
        var rawEvents = Materialize(ModelDb.AllEvents);
        var rawEncounters = Materialize(act.AllEncounters);
        var rawMonsters = Materialize(act.AllMonsters);
        var rawAncients = Materialize(ModelDb.AllAncients);
        var rawActs = Materialize(ModelDb.ActsByIndex.SelectMany(group => group));

        SetMaster(true);
        Ensure();
        var normalCards = cards.Select(pool => Materialize(pool.GetUnlockedCards(
            player.UnlockState, player.RunState.CardMultiplayerConstraint))).ToList();
        var normalCardSources = cards.Select(pool => Materialize(pool.AllCards)).ToList();
        var normalRelics = relics.Select(pool => Materialize(pool.GetUnlockedRelics(player.UnlockState))).ToList();
        var normalPotions = potions.Select(pool => Materialize(pool.GetUnlockedPotions(player.UnlockState))).ToList();
        var normalEvents = Materialize(ModelDb.AllEvents);
        var normalEncounters = Materialize(act.AllEncounters);
        var normalMonsters = Materialize(act.AllMonsters);
        var normalAncients = Materialize(ModelDb.AllAncients);
        var normalActs = Materialize(ModelDb.ActsByIndex.SelectMany(group => group));

        // Card pool queries can store the first filtered result in the host cache.
        // Their fault checks run in a fresh process before any normal filtered query.

        var relicChoice = SelectPool(relics, rawRelics, normalRelics,
            index => Materialize(relics[index].GetUnlockedRelics(player.UnlockState)));
        if (relicChoice is null)
            RecordFail("relics", "setup", "no relic pool has a partial removal baseline");
        else
        {
            CheckList("relics", "ShouldRemoveRelic", $"RelicPool.GetUnlockedRelics({relicChoice.PoolName})",
                relicChoice.Query, requireRemoval: true, forceInvalidate: false);
            CheckList("relic-pool-empty", "ShouldEmptyRelicPool",
                $"RelicPool.GetUnlockedRelics({relicChoice.PoolName})", relicChoice.Query,
                requireRemoval: true, forceInvalidate: false);
        }

        var potionChoice = SelectPool(potions, rawPotions, normalPotions,
            index => Materialize(potions[index].GetUnlockedPotions(player.UnlockState)));
        if (potionChoice is null)
            RecordFail("potions", "setup", "no potion pool has a partial removal baseline");
        else
        {
            CheckList("potions", "ShouldRemovePotion", $"PotionPool.GetUnlockedPotions({potionChoice.PoolName})",
                potionChoice.Query, requireRemoval: true, forceInvalidate: false);
            CheckList("potion-pool-empty", "ShouldEmptyPotionPool",
                $"PotionPool.GetUnlockedPotions({potionChoice.PoolName})", potionChoice.Query,
                requireRemoval: true, forceInvalidate: false);
        }

        CheckList("events", "ShouldRemoveEvent", "ModelDb.AllEvents",
            () => Materialize(ModelDb.AllEvents), requireRemoval: false);
        CheckList("encounters", "ShouldRemoveEncounter", "Act.AllEncounters",
            () => Materialize(act.AllEncounters), requireRemoval: false);
        CheckList("monsters", "ShouldRemoveMonster", "Act.AllMonsters",
            () => Materialize(act.AllMonsters), requireRemoval: false);
        CheckList("ancients", "ShouldRemoveAncient", "ModelDb.AllAncients",
            () => Materialize(ModelDb.AllAncients), requireRemoval: false);
        CheckList("acts-index", "ShouldRemoveAct", "ModelDb.ActsByIndex",
            () => Materialize(ModelDb.ActsByIndex.SelectMany(group => group)), requireRemoval: false);

        Log.Info($"{Probe.Prefix} baseline cards raw={rawCards.Sum(list => list.Count)} " +
                 $"normal={normalCards.Sum(list => list.Count)} pools={cards.Count}; " +
                 $"card_sources raw={rawCardSources.Sum(list => list.Count)} " +
                 $"normal={normalCardSources.Sum(list => list.Count)}; " +
                 $"relics raw={rawRelics.Sum(list => list.Count)} normal={normalRelics.Sum(list => list.Count)}; " +
                 $"potions raw={rawPotions.Sum(list => list.Count)} normal={normalPotions.Sum(list => list.Count)}; " +
                 $"events raw={rawEvents.Count} normal={normalEvents.Count}; " +
                 $"encounters raw={rawEncounters.Count} normal={normalEncounters.Count}; " +
                 $"monsters raw={rawMonsters.Count} normal={normalMonsters.Count}; " +
                 $"ancients raw={rawAncients.Count} normal={normalAncients.Count}; " +
                 $"acts raw={rawActs.Count} normal={normalActs.Count}");
    }

    private static void RunCardOnlySuite(RunState state, Player player)
    {
        try
        {
            var cards = ModelDb.AllCardPools.ToList();
            SetMaster(false);
            Ensure();
            var rawCards = cards.Select(pool => Materialize(pool.GetUnlockedCards(
                player.UnlockState, player.RunState.CardMultiplayerConstraint))).ToList();
            SetMaster(true);
            Ensure();

            var removalIndex = -1;
            for (var i = 0; i < cards.Count; i++)
            {
                var pool = cards[i];
                if (rawCards[i].Count > 0 &&
                    !FilterDecision("ShouldEmptyCardPool", pool.GetType()) &&
                    rawCards[i].Any(card => FilterDecision("ShouldRemoveCard", card!.GetType())))
                {
                    removalIndex = i;
                    break;
                }
            }

            if (removalIndex < 0)
                RecordFail("cards", "setup", "no card pool has a removable card under the normal predicate");
            else
                CheckFirstFilteredQuery("cards", "ShouldRemoveCard",
                    $"CardPool.GetUnlockedCards({PoolName(cards[removalIndex])})",
                    () => Materialize(cards[removalIndex].GetUnlockedCards(
                        player.UnlockState, player.RunState.CardMultiplayerConstraint)));

            var sourceIndex = removalIndex;
            if (sourceIndex < 0)
                RecordFail("card-source", "setup", "no card pool source is available for injection");
            else
                CheckFirstFilteredQuery("card-source", "ShouldRemoveCard",
                    $"CardPool.AllCards({PoolName(cards[sourceIndex])})",
                    () => Materialize(cards[sourceIndex].AllCards), forceInvalidate: true);
        }
        catch (Exception ex)
        {
            RecordFail("cards-suite", ex.GetType().Name, Describe(ex));
        }
        finally
        {
            FaultInjector.Disarm();
            SetMaster(true);
            Ensure();
        }
    }

    private static void CheckFirstFilteredQuery(
        string id,
        string target,
        string entry,
        Func<List<object?>> query,
        bool forceInvalidate = false)
    {
        try
        {
            FaultInjector.Disarm();
            SetMaster(false);
            Ensure();
            var raw = query();
            SetMaster(true);
            Ensure();
            if (forceInvalidate)
                Invalidate();

            FaultInjector.Arm(target);
            List<object?>? actual = null;
            Exception? escaped = null;
            try
            {
                actual = query();
            }
            catch (Exception ex)
            {
                escaped = ex;
            }
            finally
            {
                FaultInjector.Disarm();
            }

            var hits = FaultInjector.Hits;
            if (hits <= 0)
                throw new ProbeFailure($"injected predicate was not reached target={target}");
            if (escaped is not null)
                throw new ProbeFailure($"exception escaped query type={escaped.GetType().FullName} " +
                                       $"message={Describe(escaped)}");
            if (!SameSequence(raw, actual!))
                throw new ProbeFailure($"fault result differs from unfiltered result raw={raw.Count} actual={actual!.Count}");

            var normal = query();
            var removed = raw.Count - normal.Count;
            if (removed <= 0)
                throw new ProbeFailure($"normal filtering removed nothing raw={raw.Count} normal={normal.Count}");

            _pass++;
            Log.Info($"{Probe.Prefix} CHECK id={id} status=PASS target={target} entry={entry} " +
                     $"inject_hits={hits} raw={raw.Count} normal={normal.Count} removed={removed} " +
                     $"actual={actual!.Count} equals_unfiltered=True escaped=False recovered=True fresh_query=True");
        }
        catch (Exception ex)
        {
            RecordFail(id, ex.GetType().Name, Describe(ex));
        }
        finally
        {
            FaultInjector.Disarm();
            SetMaster(true);
            Ensure();
        }
    }

    private static bool FilterDecision(string methodName, Type type)
    {
        var method = Cmi.GetType("CharacterModIsolation.FilterPolicy", true)!
            .GetMethod(methodName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new MissingMethodException("CharacterModIsolation.FilterPolicy", methodName);
        return method.Invoke(null, new object[] { type }) is true;
    }

    private static string PoolName(object pool)
    {
        var id = pool.GetType().GetProperty("Id")?.GetValue(pool);
        return id?.GetType().GetProperty("Entry")?.GetValue(id)?.ToString() ?? pool.GetType().Name;
    }

    private static PoolChoice? SelectPool<T>(
        IReadOnlyList<T> pools,
        IReadOnlyList<List<object?>> raw,
        IReadOnlyList<List<object?>> normal,
        Func<int, List<object?>> query,
        bool allowEmpty = false)
        where T : class
    {
        var index = -1;
        for (var i = 0; i < pools.Count; i++)
        {
            var before = raw[i].Count;
            var after = normal[i].Count;
            var partial = after > 0 && after < before;
            if (!partial && !(allowEmpty && after == 0 && before > 0))
                continue;
            index = i;
            break;
        }

        if (index < 0)
            return null;

        var id = pools[index].GetType().GetProperty("Id")?.GetValue(pools[index]);
        var name = id?.GetType().GetProperty("Entry")?.GetValue(id)?.ToString()
                   ?? pools[index].GetType().Name;
        var choice = new PoolChoice
        {
            PoolName = name,
            Query = () => query(index),
            RawCount = raw[index].Count,
            NormalCount = normal[index].Count,
        };
        Log.Info($"{Probe.Prefix} pool-baseline type={typeof(T).Name} pool={name} " +
                 $"raw={choice.RawCount} normal={choice.NormalCount}");
        return choice;
    }

    private static void CheckList(
        string id,
        string target,
        string entry,
        Func<List<object?>> query,
        bool requireRemoval,
        bool forceInvalidate = false)
    {
        try
        {
            FaultInjector.Disarm();
            SetMaster(false);
            Ensure();
            var raw = query();
            SetMaster(true);
            Ensure();
            var normal = query();
            var removed = raw.Count - normal.Count;
            if (requireRemoval && removed <= 0)
                throw new ProbeFailure($"normal filtering removed nothing (raw={raw.Count} normal={normal.Count})");

            if (forceInvalidate)
                Invalidate();

            FaultInjector.Arm(target);
            List<object?>? actual = null;
            Exception? escaped = null;
            try
            {
                actual = query();
            }
            catch (Exception ex)
            {
                escaped = ex;
            }
            finally
            {
                FaultInjector.Disarm();
            }

            var hits = FaultInjector.Hits;
            if (hits <= 0)
                throw new ProbeFailure($"injected predicate was not reached target={target}");
            if (escaped is not null)
                throw new ProbeFailure($"exception escaped query type={escaped.GetType().FullName} " +
                                       $"message={Describe(escaped)}");
            var equal = SameSequence(raw, actual!);
            if (!equal)
                throw new ProbeFailure($"fault result differs from unfiltered result raw={raw.Count} actual={actual!.Count}");

            var recovered = query();
            var recoveryEqual = SameSequence(normal, recovered);
            if (!recoveryEqual)
                throw new ProbeFailure($"normal filtering did not recover normal={normal.Count} after={recovered.Count}");

            _pass++;
            Log.Info($"{Probe.Prefix} CHECK id={id} status=PASS target={target} entry={entry} " +
                     $"inject_hits={hits} raw={raw.Count} normal={normal.Count} removed={removed} " +
                     $"actual={actual!.Count} equals_unfiltered=True escaped=False recovered=True");
        }
        catch (Exception ex)
        {
            RecordFail(id, ex.GetType().Name, Describe(ex));
        }
        finally
        {
            FaultInjector.Disarm();
            SetMaster(true);
            Ensure();
        }
    }

    private static void RunOrobasSuite()
    {
        try
        {
            var property = typeof(Orobas).GetProperty("SeaGlassOptions",
                BindingFlags.NonPublic | BindingFlags.Instance)
                ?? throw new ProbeFailure("Orobas.SeaGlassOptions property missing");
            Func<List<object?>> query = () =>
            {
                var value = property.GetValue(ModelDb.Event<Orobas>()) as IEnumerable
                    ?? throw new ProbeFailure("Orobas.SeaGlassOptions returned null");
                return Materialize(value);
            };

            FaultInjector.Disarm();
            SetMaster(false);
            Ensure();
            var raw = query();
            SetMaster(true);
            Ensure();
            var normal = query();
            var removed = raw.Count - normal.Count;
            Log.Info($"{Probe.Prefix} baseline orobas raw={raw.Count} normal={normal.Count} removed={removed}");

            FaultInjector.Arm("ShouldRemoveCharacter");
            List<object?>? actual = null;
            Exception? escaped = null;
            try
            {
                actual = query();
            }
            catch (Exception ex)
            {
                escaped = ex;
            }
            finally
            {
                FaultInjector.Disarm();
            }

            var hits = FaultInjector.Hits;
            if (hits <= 0)
                throw new ProbeFailure("injected predicate was not reached target=ShouldRemoveCharacter");
            if (escaped is not null)
                throw new ProbeFailure($"exception escaped Orobas query type={escaped.GetType().FullName} " +
                                       $"message={Describe(escaped)}");
            if (!SameSequence(raw, actual!))
                throw new ProbeFailure($"fault result differs from unfiltered result raw={raw.Count} actual={actual!.Count}");
            var recovered = query();
            if (!SameSequence(normal, recovered))
                throw new ProbeFailure($"normal Orobas filtering did not recover normal={normal.Count} after={recovered.Count}");

            _pass++;
            Log.Info($"{Probe.Prefix} CHECK id=orobas status=PASS target=ShouldRemoveCharacter " +
                     $"entry=Orobas.SeaGlassOptions inject_hits={hits} raw={raw.Count} normal={normal.Count} " +
                     $"removed={removed} actual={actual!.Count} equals_unfiltered=True escaped=False recovered=True");
        }
        catch (Exception ex)
        {
            RecordFail("orobas", ex.GetType().Name, Describe(ex));
        }
        finally
        {
            FaultInjector.Disarm();
            SetMaster(true);
            Ensure();
        }
    }

    private static void RecordFail(string id, string kind, string message)
    {
        _fail++;
        Log.Error($"{Probe.Prefix} CHECK id={id} status=FAIL kind={kind} reason={OneLine(message)}");
    }

    private static string OneLine(string value) => value.Replace('\r', ' ').Replace('\n', ' ');

    private static string Describe(Exception ex)
    {
        var parts = new List<string>();
        for (Exception? current = ex; current is not null; current = current.InnerException)
            parts.Add($"{current.GetType().FullName}:{OneLine(current.Message)}");
        return string.Join(" -> ", parts);
    }

    private static List<object?> Materialize(IEnumerable source)
    {
        var list = new List<object?>();
        foreach (var item in source)
            list.Add(item);
        return list;
    }

    private static bool SameSequence(IReadOnlyList<object?> left, IReadOnlyList<object?> right)
    {
        if (left.Count != right.Count)
            return false;
        for (var i = 0; i < left.Count; i++)
        {
            if (!Equals(left[i], right[i]) && !SameId(left[i], right[i]))
                return false;
        }
        return true;
    }

    private static bool SameId(object? left, object? right)
    {
        if (left is null || right is null || left.GetType() != right.GetType())
            return false;
        return string.Equals(Identity(left), Identity(right), StringComparison.Ordinal);
    }

    private static string Identity(object item)
    {
        var type = item.GetType();
        var id = type.GetProperty("Id")?.GetValue(item);
        var entry = id?.GetType().GetProperty("Entry")?.GetValue(id)?.ToString();
        if (entry is not null)
            return $"{type.FullName}:{entry}";

        // Orobas rebuilds EventOption instances on each read. Compare their visible
        // option text and associated relic/character instead of object identity.
        var textKey = type.GetProperty("TextKey")?.GetValue(item)?.ToString();
        if (textKey is not null)
        {
            var relic = type.GetProperty("Relic")?.GetValue(item);
            var relicId = relic?.GetType().GetProperty("Id")?.GetValue(relic);
            var relicEntry = relicId?.GetType().GetProperty("Entry")?.GetValue(relicId)?.ToString()
                             ?? relic?.GetType().Name ?? "none";
            var characterId = relic?.GetType().GetProperty("CharacterId")?.GetValue(relic);
            var characterEntry = characterId?.GetType().GetProperty("Entry")?.GetValue(characterId)?.ToString()
                                 ?? characterId?.ToString() ?? "none";
            return $"{type.FullName}:{textKey}:{relicEntry}:{characterEntry}";
        }

        return $"{type.FullName}:{RuntimeHelpers.GetHashCode(item).ToString()}";
    }

    private static void ScheduleQuit(int exitCode)
    {
        Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromSeconds(95));
            Callable.From(() =>
            {
                Log.Info($"{Probe.Prefix} timer complete; requesting graceful quit code={exitCode}");
                NGame.Instance!.GetTree().Quit(exitCode);
            }).CallDeferred();
        });
    }

    private static object? Value(string typeName, string propertyName) =>
        Cmi.GetType("CharacterModIsolation." + typeName, true)?
            .GetProperty(propertyName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)?
            .GetValue(null);

    private static string JoinSet(string propertyName)
    {
        var value = Value("RunContext", propertyName);
        return value is IEnumerable<string> ids
            ? string.Join(",", ids.OrderBy(id => id, StringComparer.Ordinal))
            : string.Empty;
    }

    private static object SettingsModel()
    {
        var ritsu = AppDomain.CurrentDomain.GetAssemblies()
            .First(assembly => assembly.GetName().Name == "STS2-RitsuLib");
        var storeType = ritsu.GetType("STS2RitsuLib.Data.ModDataStore", true)!;
        var store = storeType.GetMethod("For", BindingFlags.Public | BindingFlags.Static)!
            .Invoke(null, new object[] { "CharacterModIsolation" })!;
        var modelType = Cmi.GetType("CharacterModIsolation.SettingsModel", true)!;
        var get = storeType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .First(method => method.Name == "Get" && method.IsGenericMethodDefinition)
            .MakeGenericMethod(modelType);
        return get.Invoke(store, new object[] { "settings" })!;
    }

    private static void SetMaster(bool value)
    {
        var model = SettingsModel();
        model.GetType().GetProperty("MasterEnabled")!.SetValue(model, value);
        Invalidate();
    }

    private static void Invalidate() =>
        Cmi.GetType("CharacterModIsolation.ModSettings", true)!
            .GetMethod("Invalidate", BindingFlags.NonPublic | BindingFlags.Static)!
            .Invoke(null, null);

    private static void Ensure() =>
        Cmi.GetType("CharacterModIsolation.RunContext", true)!
            .GetMethod("EnsureForCurrentRun", BindingFlags.Public | BindingFlags.Static)!
            .Invoke(null, null);
}
