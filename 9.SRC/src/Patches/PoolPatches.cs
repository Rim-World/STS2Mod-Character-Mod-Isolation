using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;

namespace CharacterModIsolation.Patches;

internal static class PoolPatches
{
    private sealed class SourceCache
    {
        public SourceSnapshot? Snapshot;
    }

    private sealed class SourceSnapshot
    {
        public SourceSnapshot(CardModel[] source, CardModel[] filtered, int policyEpoch, int settingsVersion)
        {
            Source = source;
            Filtered = filtered;
            PolicyEpoch = policyEpoch;
            SettingsVersion = settingsVersion;
        }

        public CardModel[] Source { get; }

        public CardModel[] Filtered { get; }

        public int PolicyEpoch { get; }

        public int SettingsVersion { get; }
    }

    private static readonly ConditionalWeakTable<CardPoolModel, SourceCache> SourceCaches = new();
    [ThreadStatic] private static int _bypassDepth;

    /// <summary>
    /// Cache the host's immutable ID sets before any filtered run. AllCardIds is computed from
    /// the AllCards property, which this mod filters inside a run; warming it at the main menu
    /// prevents a filtered array from becoming the host's permanent reverse-lookup cache.
    /// </summary>
    public static void PrewarmCardIds()
    {
        try
        {
            if (FilterPolicy.CardsActive)
            {
                Plugin.Logger.Info("[cache] card-id prewarm skipped: filtering already active");
                return;
            }

            var pools = 0;
            foreach (var pool in ModelDb.AllCardPools)
            {
                _ = pool.AllCardIds;
                pools++;
            }

            Plugin.Logger.Info($"[cache] card-id prewarm complete pools={pools}");
        }
        catch (Exception ex)
        {
            Plugin.Logger.Warn($"[cache] card-id prewarm failed: {ex.Message}");
        }
    }

    public static void CardPoolSourcePostfix(CardPoolModel __instance, ref IEnumerable<CardModel> __result)
    {
        if (_bypassDepth > 0)
            return;

        try
        {
            if (!FilterPolicy.CardsActive || __result is not CardModel[] source)
                return;

            var cache = SourceCaches.GetOrCreateValue(__instance);
            while (true)
            {
                if (!FilterPolicy.CardsActive)
                    return;

                var policyEpoch = RunContext.PolicyEpoch;
                var settingsVersion = ModSettings.Version;
                var current = Volatile.Read(ref cache.Snapshot);
                if (current is not null &&
                    ReferenceEquals(current.Source, source) &&
                    current.PolicyEpoch == policyEpoch &&
                    current.SettingsVersion == settingsVersion)
                {
                    if (current.Filtered.Length != source.Length)
                        __result = current.Filtered;
                    return;
                }

                var computed = source
                    .Where(static card => !FilterPolicy.ShouldRemoveCard(card.GetType()))
                    .ToArray();

                if (RunContext.PolicyEpoch != policyEpoch || ModSettings.Version != settingsVersion)
                    continue;
                if (!FilterPolicy.CardsActive)
                    return;

                var candidate = new SourceSnapshot(source, computed, policyEpoch, settingsVersion);
                var published = Interlocked.CompareExchange(ref cache.Snapshot, candidate, current);
                if (!ReferenceEquals(published, current))
                    continue;

                var removed = source.Length - computed.Length;
                if (computed.Length != source.Length)
                    __result = computed;
                if (removed > 0)
                    FilterLog.Removed("cards-source", removed, computed.Length);
                return;
            }
        }
        catch (Exception ex)
        {
            FilterLog.Failed("card source", ex);
        }
    }

    public static void CardPoolPostfix(CardPoolModel __instance, ref IEnumerable<CardModel> __result, object[]? __args)
    {
        if (_bypassDepth > 0)
            return;

        try
        {
            if (!FilterPolicy.CardsActive || __result is null)
                return;

            if (FilterPolicy.ShouldEmptyCardPool(__instance.GetType()))
            {
                __result = Array.Empty<CardModel>();
                FilterLog.Removed("card-pool", 1, 0);
                return;
            }

            var before = __result.ToList();
            var kept = before.Where(static card => !ShouldRemove(card)).ToList();
            if (kept.Count == before.Count)
                return;

            __result = kept;
            FilterLog.Removed("cards", before.Count - kept.Count, kept.Count);
        }
        catch (Exception ex)
        {
            var restored = TryRestoreUnfilteredCardResult(__instance, __args, ref __result);
            FilterLog.Failed("card pool", ex, leftUnchanged: !restored);
        }
    }

    private static bool TryRestoreUnfilteredCardResult(CardPoolModel pool, object[]? args,
        ref IEnumerable<CardModel> result)
    {
        if (_bypassDepth > 0 || args is not { Length: >= 2 } ||
            args[0] is not UnlockState unlockState ||
            args[1] is not CardMultiplayerConstraint constraint)
            return false;

        _bypassDepth++;
        try
        {
            result = pool.GetUnlockedCards(unlockState, constraint).ToArray();
            return true;
        }
        catch (Exception ex)
        {
            FilterLog.Failed("card-pool-fallback", ex, leftUnchanged: true);
            return false;
        }
        finally
        {
            _bypassDepth--;
        }
    }

    public static void RelicPoolPostfix(RelicPoolModel __instance, ref IEnumerable<RelicModel> __result)
    {
        try
        {
            if (!FilterPolicy.RelicsActive || __result is null)
                return;

            if (FilterPolicy.ShouldEmptyRelicPool(__instance.GetType()))
            {
                __result = Array.Empty<RelicModel>();
                FilterLog.Removed("relic-pool", 1, 0);
                return;
            }

            var before = __result.ToList();
            var kept = before.Where(static relic => !FilterPolicy.ShouldRemoveRelic(relic.GetType())).ToList();
            if (kept.Count == before.Count)
                return;

            __result = kept;
            FilterLog.Removed("relics", before.Count - kept.Count, kept.Count);
        }
        catch (Exception ex)
        {
            FilterLog.Failed("relic pool", ex);
        }
    }

    public static void PotionPoolPostfix(PotionPoolModel __instance, ref IEnumerable<PotionModel> __result)
    {
        try
        {
            if (!FilterPolicy.PotionsActive || __result is null)
                return;

            if (FilterPolicy.ShouldEmptyPotionPool(__instance.GetType()))
            {
                __result = Array.Empty<PotionModel>();
                FilterLog.Removed("potion-pool", 1, 0);
                return;
            }

            var before = __result.ToList();
            var kept = before.Where(static potion => !FilterPolicy.ShouldRemovePotion(potion.GetType())).ToList();
            if (kept.Count == before.Count)
                return;

            __result = kept;
            FilterLog.Removed("potions", before.Count - kept.Count, kept.Count);
        }
        catch (Exception ex)
        {
            FilterLog.Failed("potion pool", ex);
        }
    }

    private static bool ShouldRemove(CardModel card)
    {
        if (FilterPolicy.ShouldRemoveCard(card.GetType()))
            return true;

        try
        {
            return card.Pool is not null && FilterPolicy.ShouldRemoveCard(card.Pool.GetType());
        }
        catch
        {
            return false;
        }
    }
}
