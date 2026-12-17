using System.Collections;
using System.Reflection;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Multiplayer.Game.Lobby;
using MegaCrit.Sts2.Core.Rooms;

namespace CharacterModIsolation.Patches;

internal static class ActPatches
{
    private sealed class PullEventRestore
    {
        public PullEventRestore(RoomSet rooms, EventModel[] originalEvents, int originalVisited)
        {
            Rooms = rooms;
            OriginalEvents = originalEvents;
            OriginalVisited = originalVisited;
        }

        public RoomSet Rooms { get; }
        public EventModel[] OriginalEvents { get; }
        public int OriginalVisited { get; }
    }

    [ThreadStatic] private static PullEventRestore? _pullEventRestore;

    public static void EncountersPostfix(ref IEnumerable<EncounterModel> __result)
    {
        try
        {
            if (!FilterPolicy.EncountersActive || __result is null)
                return;

            var before = __result.ToList();
            var kept = before.Where(static encounter => !FilterPolicy.ShouldRemoveEncounter(encounter.GetType())).ToList();
            if (kept.Count == before.Count)
                return;

            if (kept.Count == 0)
            {
                Plugin.Logger.Warn("[filter] all encounters would be removed; left unchanged");
                return;
            }

            __result = kept;
            FilterLog.Removed("encounters", before.Count - kept.Count, kept.Count);
        }
        catch (Exception ex)
        {
            FilterLog.Failed("encounters", ex);
        }
    }

    public static void MonstersPostfix(ref IEnumerable<MonsterModel> __result)
    {
        try
        {
            if (!FilterPolicy.EncountersActive || __result is null)
                return;

            var before = __result.ToList();
            var kept = before.Where(static monster => !FilterPolicy.ShouldRemoveMonster(monster.GetType())).ToList();
            if (kept.Count == before.Count)
                return;

            if (kept.Count == 0)
            {
                Plugin.Logger.Warn("[filter] all monsters would be removed; left unchanged");
                return;
            }

            __result = kept;
            FilterLog.Removed("monsters", before.Count - kept.Count, kept.Count);
        }
        catch (Exception ex)
        {
            FilterLog.Failed("monsters", ex);
        }
    }

    public static void EventsPostfix(ref IEnumerable<EventModel> __result)
    {
        try
        {
            if (!FilterPolicy.EventsActive || __result is null)
                return;

            var before = __result.ToList();
            var kept = before.Where(static evt => !FilterPolicy.ShouldRemoveEvent(evt.GetType())).ToList();
            if (kept.Count == before.Count)
                return;

            if (kept.Count == 0)
            {
                Plugin.Logger.Warn("[filter] all events would be removed; left unchanged");
                return;
            }

            __result = kept;
            FilterLog.Removed("events", before.Count - kept.Count, kept.Count);
        }
        catch (Exception ex)
        {
            FilterLog.Failed("events", ex);
        }
    }

    public static void AncientsPostfix(ref IEnumerable<AncientEventModel> __result)
    {
        try
        {
            if (!FilterPolicy.AncientsActive || __result is null)
                return;

            var before = __result.ToList();
            var kept = before.Where(static ancient => !FilterPolicy.ShouldRemoveAncient(ancient.GetType())).ToList();
            if (kept.Count == before.Count)
                return;

            if (kept.Count == 0)
            {
                Plugin.Logger.Warn("[filter] all ancients would be removed; left unchanged");
                return;
            }

            __result = kept;
            FilterLog.Removed("ancients", before.Count - kept.Count, kept.Count);
        }
        catch (Exception ex)
        {
            FilterLog.Failed("ancients", ex);
        }
    }

    public static void ActsByIndexPostfix(ref IReadOnlyList<IReadOnlyList<ActModel>> __result)
    {
        try
        {
            if (!FilterPolicy.ActsActive || __result is null)
                return;

            var before = __result;
            var filtered = new List<IReadOnlyList<ActModel>>(before.Count);
            var removed = 0;

            for (var i = 0; i < before.Count; i++)
            {
                var bucket = before[i];
                var kept = bucket.Where(static act => !FilterPolicy.ShouldRemoveAct(act.GetType())).ToList();
                removed += bucket.Count - kept.Count;

                if (kept.Count == 0)
                {
                    var fallback = DefaultAct(i);
                    if (fallback is not null)
                        kept.Add(fallback);
                }

                // An index beyond the vanilla acts has no default replacement. Do not
                // restore the isolated bucket: that would make the removed act visible
                // again. Empty high indices are trailing, so omitting them keeps every
                // remaining act at its original index.
                if (kept.Count > 0)
                    filtered.Add(kept);
            }

            if (removed == 0)
                return;

            __result = filtered;
            FilterLog.Removed("acts-index", removed, filtered.Count);
        }
        catch (Exception ex)
        {
            FilterLog.Failed("acts-by-index", ex);
        }
    }

    public static void GetRandomListPostfix(ref IEnumerable<ActModel> __result)
    {
        try
        {
            if (!FilterPolicy.ActsActive || __result is null)
            {
                RunContext.ClearPending();
                return;
            }

            __result = FilterSelectedActs(__result);
        }
        catch (Exception ex)
        {
            FilterLog.Failed("act selection", ex);
        }
        finally
        {
            RunContext.ClearPending();
        }
    }

    public static void GetDefaultListPostfix(ref IReadOnlyList<ActModel> __result)
    {
        try
        {
            if (!FilterPolicy.ActsActive || __result is null)
            {
                RunContext.ClearPending();
                return;
            }

            __result = FilterSelectedActs(__result);
        }
        catch (Exception ex)
        {
            FilterLog.Failed("default act selection", ex);
        }
        finally
        {
            RunContext.ClearPending();
        }
    }

    private static List<ActModel> FilterSelectedActs(IEnumerable<ActModel> selected)
    {
        var before = selected.ToList();
        var kept = new List<ActModel>(before.Count);
        var removed = 0;

        foreach (var act in before)
        {
            if (!FilterPolicy.ShouldRemoveAct(act.GetType()))
            {
                kept.Add(act);
                continue;
            }

            removed++;
            var fallback = DefaultAct(act.Index);
            if (fallback is null)
            {
                Plugin.Logger.Info($"[filter] act index={act.Index} removed without replacement");
                continue;
            }

            // Some mods append their act after the base list was built. A protected
            // default act from that same list must not be appended a second time.
            if (before.Any(existing => ReferenceEquals(existing, fallback)))
                continue;
            if (kept.Any(existing => ReferenceEquals(existing, fallback)))
                continue;
            kept.Add(fallback);
        }

        if (removed > 0)
            FilterLog.Removed("acts", removed, kept.Count);
        return kept;
    }

    public static void GenerateRoomsPrefix(ActModel __instance)
    {
        try
        {
            if (!FilterPolicy.AncientsActive)
                return;

            var rooms = GetRooms(__instance);
            var subsetField = typeof(ActModel).GetField("_sharedAncientSubset", BindingFlags.NonPublic | BindingFlags.Instance);
            if (rooms is null || subsetField?.GetValue(__instance) is not IList subset)
                return;

            var before = subset.Count;
            for (var i = subset.Count - 1; i >= 0; i--)
            {
                if (subset[i] is AncientEventModel ancient && FilterPolicy.ShouldRemoveAncient(ancient.GetType()))
                    subset.RemoveAt(i);
            }

            if (subset.Count != before)
                FilterLog.Removed("ancient-subset", before - subset.Count, subset.Count);
        }
        catch (Exception ex)
        {
            FilterLog.Failed("GenerateRooms prefix", ex, leftUnchanged: false);
        }
    }

    public static void GenerateRoomsPostfix(ActModel __instance)
    {
        try
        {
            if (!FilterPolicy.EventsActive && !FilterPolicy.EncountersActive && !FilterPolicy.AncientsActive)
                return;

            var rooms = GetRooms(__instance);
            if (rooms is null)
                return;

            if (FilterPolicy.EventsActive)
                FilterEventList(rooms.events);

            if (FilterPolicy.EncountersActive)
            {
                FilterEncounterList(rooms.normalEncounters);
                FilterEncounterList(rooms.eliteEncounters);

                if (FilterPolicy.ShouldRemoveEncounter(rooms.Boss.GetType()))
                {
                    var fallback = FindSafeBoss(__instance);
                    if (fallback is not null)
                    {
                        rooms.Boss = fallback;
                        FilterLog.Removed("room-boss", 1, 1);
                    }
                }

                if (rooms.SecondBoss is not null && FilterPolicy.ShouldRemoveEncounter(rooms.SecondBoss.GetType()))
                {
                    var fallback = FindSafeBoss(__instance);
                    if (fallback is not null)
                    {
                        rooms.SecondBoss = fallback;
                        FilterLog.Removed("room-second-boss", 1, 1);
                    }
                }
            }

            if (FilterPolicy.AncientsActive && rooms.HasAncient &&
                FilterPolicy.ShouldRemoveAncient(rooms.Ancient.GetType()))
            {
                var fallback = FindSafeAncient(__instance);
                if (fallback is not null)
                {
                    rooms.Ancient = fallback;
                    FilterLog.Removed("room-ancient", 1, 1);
                }
            }
        }
        catch (Exception ex)
        {
            FilterLog.Failed("GenerateRooms postfix", ex, leftUnchanged: false);
        }
    }

    public static void PullNextEventPrefix(ActModel __instance)
    {
        _pullEventRestore = null;
        try
        {
            if (!FilterPolicy.EventsActive)
                return;

            var rooms = GetRooms(__instance);
            if (rooms is null)
                return;

            var original = rooms.events.ToArray();
            if (original.Length == 0)
                return;
            var kept = original
                .Where(static eventModel => !FilterPolicy.ShouldRemoveEvent(eventModel.GetType()))
                .ToArray();
            if (kept.Length == 0 || kept.Length == original.Length)
                return;

            // PullNextEvent is called on the mutable act restored from a save. Do not
            // shrink its persistent event list. Run the original scan on a temporary
            // filtered view, then restore the saved list and map the progress index.
            var start = ((rooms.eventsVisited % original.Length) + original.Length) % original.Length;
            var firstOffset = 0;
            while (firstOffset < original.Length &&
                   FilterPolicy.ShouldRemoveEvent(original[(start + firstOffset) % original.Length].GetType()))
                firstOffset++;
            var firstIndex = (start + firstOffset) % original.Length;
            var temporaryVisited = 0;
            for (var index = 0; index < firstIndex; index++)
            {
                if (!FilterPolicy.ShouldRemoveEvent(original[index].GetType()))
                    temporaryVisited++;
            }

            var restore = new PullEventRestore(rooms, original, rooms.eventsVisited);
            _pullEventRestore = restore;
            rooms.events.Clear();
            rooms.events.AddRange(kept);
            rooms.eventsVisited = temporaryVisited;
            FilterLog.Removed("room-events", original.Length - kept.Length, kept.Length);
        }
        catch (Exception ex)
        {
            RestorePullEvents(advance: false);
            FilterLog.Failed("PullNextEvent prefix", ex, leftUnchanged: false);
        }
    }

    public static void PullNextEventPostfix(ActModel __instance)
    {
        RestorePullEvents(advance: true);
    }

    public static void PullNextEventFinalizer(ActModel __instance, Exception __exception)
    {
        RestorePullEvents(advance: false);
    }

    private static void RestorePullEvents(bool advance)
    {
        var restore = _pullEventRestore;
        if (restore is null)
            return;
        _pullEventRestore = null;

        var originalCount = restore.OriginalEvents.Length;
        var visited = restore.OriginalVisited;
        if (advance && restore.Rooms.events.Count > 0)
        {
            var kept = restore.Rooms.events;
            var keptIndex = ((restore.Rooms.eventsVisited % kept.Count) + kept.Count) % kept.Count;
            var chosen = kept[keptIndex];
            var originalIndex = -1;
            for (var index = 0; index < originalCount; index++)
            {
                if (!ReferenceEquals(restore.OriginalEvents[index], chosen))
                    continue;
                originalIndex = index;
                break;
            }
            if (originalIndex >= 0)
            {
                var start = ((restore.OriginalVisited % originalCount) + originalCount) % originalCount;
                var delta = (originalIndex - start + originalCount) % originalCount;
                visited = restore.OriginalVisited + delta;
            }
        }

        restore.Rooms.events.Clear();
        restore.Rooms.events.AddRange(restore.OriginalEvents);
        restore.Rooms.eventsVisited = visited;
    }

    public static void BeginRunLocallyPrefix(StartRunLobby __instance)
    {
        try
        {
            PrewarmHostCaches();
            RunContext.SetPendingFromLobby(__instance);
        }
        catch (Exception ex)
        {
            Plugin.Logger.Warn($"[context] BeginRunLocally prefix failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Host act getters memoize the results of AllEncounters. If filtering is active when
    /// AllWeak/Regular/Elite/Boss/Monsters is first read, the filtered result becomes that
    /// memoized value. Warm the unfiltered caches before a run so a later category toggle can
    /// always fall back to the complete host cache.
    /// </summary>
    public static void PrewarmHostCaches()
    {
        try
        {
            if (FilterPolicy.Active)
            {
                Plugin.Logger.Info("[cache] act prewarm skipped: filtering active");
                return;
            }

            var acts = ModelDb.Acts.ToList();
            foreach (var act in acts)
            {
                _ = act.AllEncounters;
                _ = act.AllWeakEncounters;
                _ = act.AllRegularEncounters;
                _ = act.AllEliteEncounters;
                _ = act.AllBossEncounters;
                _ = act.AllMonsters;
                _ = act.AllEvents;
                _ = act.AllAncients;
            }

            _ = ModelDb.AllSharedEvents;
            _ = ModelDb.AllEvents;
            _ = ModelDb.AllAncients;
            _ = ModelDb.AllEncounters;
            Plugin.Logger.Info($"[cache] act prewarm complete acts={acts.Count}");
        }
        catch (Exception ex)
        {
            Plugin.Logger.Warn($"[cache] act prewarm failed: {ex.Message}");
        }
    }

    public static void KaleidoscopePostfix(Kaleidoscope __instance, Player player, ref bool __result)
    {
        try
        {
            if (__result || !FilterPolicy.CardsActive)
                return;
            if (!__instance.IsAllowed(player.RunState))
                return;

            var all = ModelDb.AllCharacters.ToList();
            var removed = all.Count(static character => FilterPolicy.ShouldRemoveCharacter(character.GetType()));
            if (removed == 0)
                return;

            if (player.UnlockState.CharacterCardPools.Count() + removed == all.Count)
            {
                __result = true;
                FilterLog.Removed("kaleidoscope-count", 0, 1);
            }
        }
        catch (Exception ex)
        {
            FilterLog.Failed("Kaleidoscope", ex);
        }
    }

    private static void FilterEventList(List<EventModel> list)
    {
        if (!FilterPolicy.EventsActive)
            return;

        var before = list.Count;
        if (before == 0)
            return;

        var kept = list.Where(static evt => !FilterPolicy.ShouldRemoveEvent(evt.GetType())).ToList();
        if (kept.Count == 0)
        {
            Plugin.Logger.Warn("[filter] event list would become empty; left unchanged");
            return;
        }

        if (kept.Count == before)
            return;

        list.Clear();
        list.AddRange(kept);
        FilterLog.Removed("room-events", before - kept.Count, kept.Count);
    }

    private static void FilterEncounterList(List<EncounterModel> list)
    {
        if (!FilterPolicy.EncountersActive)
            return;

        var before = list.Count;
        if (before == 0)
            return;

        var kept = list.Where(static encounter => !FilterPolicy.ShouldRemoveEncounter(encounter.GetType())).ToList();
        if (kept.Count == 0)
        {
            Plugin.Logger.Warn("[filter] encounter list would become empty; left unchanged");
            return;
        }

        if (kept.Count == before)
            return;

        list.Clear();
        list.AddRange(kept);
        FilterLog.Removed("room-encounters", before - kept.Count, kept.Count);
    }

    private static AncientEventModel? FindSafeAncient(ActModel act)
    {
        try
        {
            return act.AllAncients.Concat(ModelDb.AllSharedAncients)
                .FirstOrDefault(static ancient => !FilterPolicy.ShouldRemoveAncient(ancient.GetType()));
        }
        catch
        {
            return null;
        }
    }

    private static EncounterModel? FindSafeBoss(ActModel act)
    {
        try
        {
            return act.AllBossEncounters.FirstOrDefault(static encounter =>
                !FilterPolicy.ShouldRemoveEncounter(encounter.GetType()));
        }
        catch
        {
            return null;
        }
    }

    private static RoomSet? GetRooms(ActModel act)
    {
        try
        {
            return typeof(ActModel)
                .GetField("_rooms", BindingFlags.NonPublic | BindingFlags.Instance)
                ?.GetValue(act) as RoomSet;
        }
        catch
        {
            return null;
        }
    }

    private static ActModel? DefaultAct(int index)
    {
        try
        {
            return ModelDb.Acts.FirstOrDefault(act =>
                act.Index == index && act.IsDefault &&
                ContentOwnership.GetOrigin(act.GetType()) == ContentOrigin.Vanilla &&
                !FilterPolicy.ShouldRemoveActForRun(act.GetType()));
        }
        catch
        {
            return null;
        }
    }
}
