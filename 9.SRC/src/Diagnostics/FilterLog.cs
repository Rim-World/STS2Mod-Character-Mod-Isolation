namespace CharacterModIsolation;

internal static class FilterLog
{
    private static readonly HashSet<string> Logged = new(StringComparer.Ordinal);
    private static readonly HashSet<string> FailedLogged = new(StringComparer.Ordinal);
    private static readonly object Gate = new();
    private static int _failedEpoch = -1;

    public static void Removed(string category, int removed, int kept)
    {
        if (removed <= 0)
            return;

        var key = category + ":" + RunContext.Reason;
        var verbose = ModSettings.Current.VerboseLog;
        lock (Gate)
        {
            if (!verbose && !Logged.Add(key))
                return;
        }

        Plugin.Logger.Info($"[filter] category={category} removed={removed} kept={kept} reason={RunContext.Reason}");
    }

    public static void Skipped(string category, string reason)
    {
        if (ModSettings.Current.VerboseLog)
            Plugin.Logger.Info($"[filter] category={category} skipped={reason}");
    }

    public static void Failed(string category, Exception ex, bool leftUnchanged = true)
    {
        // Keep the first full failure for each category in one policy epoch.
        // A new run or policy resets the gate so the next run cannot stay silent.
        var epoch = RunContext.PolicyEpoch;
        lock (Gate)
        {
            if (_failedEpoch != epoch)
            {
                FailedLogged.Clear();
                _failedEpoch = epoch;
            }
            if (!FailedLogged.Add(category))
                return;
        }

        if (leftUnchanged)
            Plugin.Logger.Error($"[filter] {category} failed, left unchanged: {ex}");
        else
            Plugin.Logger.Error($"[filter] {category} failed: {ex}");
    }
}
