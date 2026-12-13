using System;
using System.Diagnostics;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace P0Probe;

/// <summary>
/// Test-only throughput probe. It calls the real filtered getters and reports
/// wall time and allocations; it does not measure the game's own rendering.
/// </summary>
internal static class PerfAudit
{
    public static void Run(RunState state, Player player)
    {
        if (Environment.GetEnvironmentVariable("CMI_PROBE_PERF") != "1")
            return;

        Log.Info($"{Probe.Prefix} perf begin");
        Measure("cards", 500, () =>
            ModelDb.AllCardPools
                .SelectMany(pool => pool.GetUnlockedCards(player.UnlockState, CardMultiplayerConstraint.None))
                .Count());
        Measure("relics", 500, () =>
            ModelDb.AllRelicPools.SelectMany(pool => pool.GetUnlockedRelics(player.UnlockState)).Count());
        Measure("potions", 500, () =>
            ModelDb.AllPotionPools.SelectMany(pool => pool.GetUnlockedPotions(player.UnlockState)).Count());
        Measure("events", 500, () => ModelDb.AllEvents.Count());
        Measure("encounters", 500, () => ModelDb.AllEncounters.Count());
        Measure("act-encounters", 500, () => state.Acts.SelectMany(act => act.AllEncounters).Count());
        Measure("monsters", 500, () => state.Acts.SelectMany(act => act.AllMonsters).Count());
        Measure("ancients", 500, () => ModelDb.AllAncients.Count());
        Measure("acts", 500, () => ModelDb.ActsByIndex.Count);
        Log.Info($"{Probe.Prefix} perf end");
    }

    private static void Measure(string name, int iterations, Func<int> action)
    {
        try
        {
            for (var i = 0; i < 5; i++)
                _ = action();
            var before = GC.GetAllocatedBytesForCurrentThread();
            var sw = Stopwatch.StartNew();
            long max = 0;
            long total = 0;
            for (var i = 0; i < iterations; i++)
            {
                var start = sw.ElapsedTicks;
                _ = action();
                var elapsed = sw.ElapsedTicks - start;
                total += elapsed;
                if (elapsed > max)
                    max = elapsed;
            }
            sw.Stop();
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            var tickToUs = 1_000_000.0 / Stopwatch.Frequency;
            Log.Info($"{Probe.Prefix} perf {name} n={iterations} " +
                     $"avg_us={total * tickToUs / iterations:F2} " +
                     $"max_us={max * tickToUs:F2} alloc_kb={allocated / 1024.0:F1}");
        }
        catch (Exception ex)
        {
            Log.Error($"{Probe.Prefix} perf {name} failed: {ex}");
        }
    }
}
