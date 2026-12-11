using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Multiplayer.Transport.Steam;
using MegaCrit.Sts2.Core.Platform.Steam;
using Steamworks;
using STS2RitsuLib.Settings;

namespace CharacterModIsolation;

/// <summary>
/// Lazily resolves Steam Workshop titles for the currently selected game language.
/// The cache is display-only. It never participates in mod ownership or filtering.
/// </summary>
internal static class WorkshopTitleCache
{
    private enum LoadState
    {
        NotLoaded,
        Loading,
        Loaded,
        Failed,
    }

    private static readonly object Gate = new();
    private static readonly Dictionary<ulong, string> Titles = new();
    private static readonly InMemoryModSettingsValueBinding<int> Revision =
        ModSettingsBindings.InMemory<int>(Plugin.ModId, "workshop_title_revision", 0);

    private static ulong[] _prepared = [];
    private static string _language = string.Empty;
    private static LoadState _state;
    private static int _generation;
    private static int _revisionSeed;
    private static bool _subscribed;

    /// <summary>
    /// Binding used by settings text so a completed query refreshes only the affected labels.
    /// </summary>
    public static IModSettingsBinding RevisionBinding => Revision;

    /// <summary>
    /// Subscribes once to game-language changes. Does not query.
    /// </summary>
    public static void Initialize()
    {
        if (_subscribed)
            return;

        try
        {
            var localization = LocManager.Instance;
            if (localization is null)
                return;

            _language = localization.Language ?? string.Empty;
            localization.SubscribeToLocaleChange(OnLocaleChanged);
            _subscribed = true;
            LogInfo($"[workshop] locale subscription ready language={_language}");
        }
        catch (Exception ex)
        {
            LogWarn($"[workshop] locale subscription failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Stores the workshop IDs that may be displayed. Does not query Steam.
    /// </summary>
    public static void Prepare(IEnumerable<ulong> workshopIds)
    {
        var prepared = workshopIds
            .Where(static id => id != 0)
            .Distinct()
            .OrderBy(static id => id)
            .ToArray();

        lock (Gate)
        {
            if (_prepared.SequenceEqual(prepared))
                return;

            _prepared = prepared;
            if (_state != LoadState.NotLoaded)
            {
                _generation++;
                Titles.Clear();
                _state = LoadState.NotLoaded;
            }
        }
    }

    /// <summary>
    /// Returns the workshop title for the current language, or the manifest fallback.
    /// The first call made while the settings page is being built starts one batch query.
    /// </summary>
    public static string DisplayName(ulong? workshopId, string fallback)
    {
        if (workshopId is not { } id || id == 0)
            return fallback;

        EnsureLoaded();

        lock (Gate)
        {
            return Titles.TryGetValue(id, out var title) && !string.IsNullOrWhiteSpace(title)
                ? title
                : fallback;
        }
    }

    private static void EnsureLoaded()
    {
        Initialize();

        var language = LocManager.Instance?.Language;
        if (string.IsNullOrWhiteSpace(language))
            return;

        ulong[] ids;
        string steamLanguage;
        int generation;

        lock (Gate)
        {
            if (!string.Equals(_language, language, StringComparison.Ordinal))
                ResetLocked(language);

            if (_state != LoadState.NotLoaded)
                return;

            ids = _prepared;
            if (ids.Length == 0)
            {
                _state = LoadState.Loaded;
                return;
            }

            if (!GameToSteamLanguageMap.TryGet(language, out steamLanguage))
            {
                FailLocked($"unsupported game language '{language}'");
                return;
            }

            if (!SteamInitializer.Initialized)
            {
                FailLocked("Steam is not initialized");
                return;
            }

            _state = LoadState.Loading;
            generation = _generation;
        }

        LogInfo($"[workshop] title query start count={ids.Length} language={language}->{steamLanguage} generation={generation}");
        _ = QueryAsync(ids, steamLanguage, generation);
    }

    private static async Task QueryAsync(ulong[] ids, string steamLanguage, int generation)
    {
        var published = new PublishedFileId_t[ids.Length];
        for (var i = 0; i < ids.Length; i++)
            published[i] = new PublishedFileId_t(ids[i]);

        var handle = UGCQueryHandle_t.Invalid;
        try
        {
            handle = SteamUGC.CreateQueryUGCDetailsRequest(published, (uint)published.Length);
            if (handle == UGCQueryHandle_t.Invalid)
            {
                Fail(generation, "could not create UGC query handle");
                return;
            }

            if (!SteamUGC.SetLanguage(handle, steamLanguage))
            {
                Fail(generation, $"Steam rejected language '{steamLanguage}'");
                return;
            }

            var call = SteamUGC.SendQueryUGCRequest(handle);
            if (call == SteamAPICall_t.Invalid)
            {
                Fail(generation, "Steam rejected the UGC query");
                return;
            }

            using var callResult =
                new SteamCallResult<SteamUGCQueryCompleted_t>(call, SteamInitializer.DisconnectToken);
            var completed = await callResult.Task.ConfigureAwait(false);

            if (!IsCurrent(generation))
                return;

            if (completed.m_eResult != EResult.k_EResultOK)
            {
                Fail(generation, $"Steam returned {completed.m_eResult}");
                return;
            }

            var found = new Dictionary<ulong, string>();
            for (uint i = 0; i < (uint)ids.Length; i++)
            {
                if (!SteamUGC.GetQueryUGCResult(handle, i, out var details))
                    continue;

                var title = NormalizeTitle(details.m_rgchTitle);
                if (title.Length > 0)
                    found[ids[(int)i]] = title;
            }

            lock (Gate)
            {
                if (generation != _generation)
                    return;

                Titles.Clear();
                foreach (var pair in found)
                    Titles[pair.Key] = pair.Value;
                _state = LoadState.Loaded;
            }

            LogInfo($"[workshop] title query complete count={ids.Length} titles={found.Count} generation={generation}");
            RequestRefresh();
        }
        catch (OperationCanceledException)
        {
            Fail(generation, "Steam disconnected");
        }
        catch (Exception ex)
        {
            Fail(generation, ex.Message);
        }
        finally
        {
            if (handle != UGCQueryHandle_t.Invalid)
            {
                try
                {
                    SteamUGC.ReleaseQueryUGCRequest(handle);
                }
                catch (Exception ex)
                {
                    LogWarn($"[workshop] release query handle failed: {ex.Message}");
                }
            }
        }
    }

    private static void OnLocaleChanged()
    {
        try
        {
            var language = LocManager.Instance?.Language ?? string.Empty;
            lock (Gate)
            {
                _generation++;
                Titles.Clear();
                _state = LoadState.NotLoaded;
                _language = language;
            }

            LogInfo($"[workshop] language changed; title cache discarded language={language}");
            RequestRefresh();
        }
        catch (Exception ex)
        {
            LogWarn($"[workshop] language-change handling failed: {ex.Message}");
        }
    }

    private static void RequestRefresh()
    {
        try
        {
            Callable.From(() =>
            {
                try
                {
                    Revision.Write(Interlocked.Increment(ref _revisionSeed));
                }
                catch (Exception ex)
                {
                    LogWarn($"[workshop] title refresh failed: {ex.Message}");
                }
            }).CallDeferred();
        }
        catch (Exception ex)
        {
            LogWarn($"[workshop] could not schedule title refresh: {ex.Message}");
        }
    }

    private static bool IsCurrent(int generation)
    {
        lock (Gate)
            return generation == _generation && _state == LoadState.Loading;
    }

    private static void Fail(int generation, string reason)
    {
        lock (Gate)
        {
            if (generation != _generation || _state != LoadState.Loading)
                return;

            _state = LoadState.Failed;
        }

        LogWarn($"[workshop] title query unavailable: {reason}");
    }

    private static void FailLocked(string reason)
    {
        _state = LoadState.Failed;
        LogWarn($"[workshop] title query unavailable: {reason}");
    }

    private static void ResetLocked(string language)
    {
        _generation++;
        Titles.Clear();
        _state = LoadState.NotLoaded;
        _language = language;
    }

    private static string NormalizeTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return string.Empty;

        return string.Join(' ', title.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    private static void LogInfo(string message)
    {
        try
        {
            Plugin.Logger?.Info(message);
        }
        catch
        {
            // Logging must never break the display fallback.
        }
    }

    private static void LogWarn(string message)
    {
        try
        {
            Plugin.Logger?.Warn(message);
        }
        catch
        {
            // Logging must never break the display fallback.
        }
    }
}
