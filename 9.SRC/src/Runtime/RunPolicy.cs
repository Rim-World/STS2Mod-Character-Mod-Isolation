using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib;

namespace CharacterModIsolation;

internal enum PolicyOrigin
{
    Local = 0,
    HostPolicy = 1,
    ClientReplica = 2,
}

/// <summary>
/// Snapshot of one player's role as seen by the host. Only model IDs and mod
/// ownership are sent; player names, Steam accounts and paths never are.
/// </summary>
internal sealed class PlayerPolicy
{
    public ulong NetId { get; set; }

    public string CharacterModelId { get; set; } = string.Empty;

    public string? OwnerModId { get; set; }

    public bool IsVanilla { get; set; }
}

/// <summary>
/// Fully resolved multiplayer isolation policy. The host sends this object,
/// never its raw settings. Arrays are normalized before hashing and sending.
/// </summary>
internal sealed class RunPolicy
{
    public const int CurrentSchema = 1;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = false,
        PropertyNamingPolicy = null,
    };

    public int SchemaVersion { get; set; } = CurrentSchema;

    public string PolicyHash { get; set; } = string.Empty;

    public string GameVersion { get; set; } = string.Empty;

    public string CmiVersion { get; set; } = string.Empty;

    public string RitsuLibVersion { get; set; } = string.Empty;

    public string ModSetHash { get; set; } = string.Empty;

    public string Source { get; set; } = "Auto";

    public bool Active { get; set; }

    public bool MasterEnabled { get; set; }

    public bool FilterCards { get; set; }

    public bool FilterRelics { get; set; }

    public bool FilterPotions { get; set; }

    public bool FilterEvents { get; set; }

    public bool FilterEncounters { get; set; }

    public bool FilterAncients { get; set; }

    public bool FilterActs { get; set; }

    public string[] ProtectedModIds { get; set; } = [];

    public string[] IsolatedModIds { get; set; } = [];

    public string[] DetectedCharacterModIds { get; set; } = [];

    public PlayerPolicy[] Players { get; set; } = [];

    public ulong HostNetId { get; set; }

    public void Normalize()
    {
        GameVersion = (GameVersion ?? string.Empty).Trim();
        CmiVersion = (CmiVersion ?? string.Empty).Trim();
        RitsuLibVersion = (RitsuLibVersion ?? string.Empty).Trim();
        ModSetHash = (ModSetHash ?? string.Empty).Trim().ToLowerInvariant();
        Source = string.Equals(Source, "Manual", StringComparison.OrdinalIgnoreCase) ? "Manual" : "Auto";
        PolicyHash = (PolicyHash ?? string.Empty).Trim().ToLowerInvariant();
        ProtectedModIds = NormalizeIds(ProtectedModIds);
        IsolatedModIds = NormalizeIds(IsolatedModIds);
        DetectedCharacterModIds = NormalizeIds(DetectedCharacterModIds);
        Players = (Players ?? [])
            .Where(static player => player is not null)
            .OrderBy(static player => player.NetId)
            .ThenBy(static player => player.CharacterModelId, StringComparer.Ordinal)
            .ToArray();
        foreach (var player in Players)
        {
            player.CharacterModelId = (player.CharacterModelId ?? string.Empty).Trim();
            player.OwnerModId = string.IsNullOrWhiteSpace(player.OwnerModId)
                ? null
                : player.OwnerModId.Trim();
        }
    }

    public string ComputeHash()
    {
        var clone = (RunPolicy)MemberwiseClone();
        clone.PolicyHash = string.Empty;
        var bytes = JsonSerializer.SerializeToUtf8Bytes(clone, JsonOptions);
        return Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    }

    public RunPolicy Seal()
    {
        Normalize();
        PolicyHash = ComputeHash();
        return this;
    }

    public bool HasValidHash()
    {
        Normalize();
        return PolicyHash.Length == 64 &&
               string.Equals(PolicyHash, ComputeHash(), StringComparison.Ordinal);
    }

    public IEnumerable<string> ReferencedModIds()
    {
        return ProtectedModIds.Concat(IsolatedModIds).Concat(DetectedCharacterModIds)
            .Concat(Players.Where(static p => p.OwnerModId is { Length: > 0 }).Select(static p => p.OwnerModId!))
            .Distinct(StringComparer.Ordinal);
    }

    private static string[] NormalizeIds(IEnumerable<string>? ids)
    {
        return (ids ?? [])
            .Where(static id => !string.IsNullOrWhiteSpace(id))
            .Select(static id => id.Trim())
            .Distinct(StringComparer.Ordinal)
            .OrderBy(static id => id, StringComparer.Ordinal)
            .ToArray();
    }
}

internal static class RunPolicyIdentity
{
    public static string GameVersion()
    {
        try
        {
            return NGame.GetGameVersion();
        }
        catch
        {
            return "UNKNOWN";
        }
    }

    public static string CmiVersion()
    {
        return typeof(Plugin).Assembly.GetName().Version?.ToString() ?? "UNKNOWN";
    }

    public static string RitsuLibVersion()
    {
        try
        {
            var mod = ModManager.GetLoadedMods()
                .FirstOrDefault(static m => string.Equals(m.manifest?.id, "STS2-RitsuLib",
                    StringComparison.Ordinal));
            if (!string.IsNullOrWhiteSpace(mod?.manifest?.version))
                return mod.manifest.version!;
            return typeof(Const).Assembly.GetName().Version?.ToString() ?? Const.Version;
        }
        catch
        {
            return Const.Version;
        }
    }

    public static string ModSetHash()
    {
        try
        {
            var entries = (ModManager.GetGameplayRelevantModNameList() ?? [])
                .Where(static entry => !string.IsNullOrWhiteSpace(entry))
                .OrderBy(static entry => entry, StringComparer.Ordinal)
                .ToArray();
            var bytes = JsonSerializer.SerializeToUtf8Bytes(entries);
            return Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        }
        catch
        {
            return "UNKNOWN";
        }
    }
}

internal static class RunPolicyValidation
{
    public const string Ok = "ok";

    public static string Validate(RunPolicy policy)
    {
        policy.Normalize();

        if (policy.SchemaVersion != RunPolicy.CurrentSchema)
            return "schema-unsupported";
        if (!policy.HasValidHash())
            return "policy-mismatch";
        if (!string.Equals(policy.GameVersion, RunPolicyIdentity.GameVersion(), StringComparison.Ordinal))
            return "game-version-mismatch";
        if (!string.Equals(policy.CmiVersion, RunPolicyIdentity.CmiVersion(), StringComparison.Ordinal))
            return "cmi-version-mismatch";
        if (!string.Equals(policy.RitsuLibVersion, RunPolicyIdentity.RitsuLibVersion(), StringComparison.Ordinal))
            return "ritsu-version-mismatch";
        if (!string.Equals(policy.ModSetHash, RunPolicyIdentity.ModSetHash(), StringComparison.Ordinal))
            return "modset-mismatch";

        if (policy.ProtectedModIds.Intersect(policy.IsolatedModIds, StringComparer.Ordinal).Any())
            return "policy-mismatch";

        var loaded = LoadedModIds();
        foreach (var id in policy.ReferencedModIds())
        {
            if (!loaded.Contains(id))
                return "mod-missing";
        }

        if (policy.Players.Length == 0)
            return "policy-mismatch";
        if (!policy.Players.Any(player => player.NetId == policy.HostNetId))
            return "policy-mismatch";

        foreach (var player in policy.Players)
        {
            if (string.IsNullOrWhiteSpace(player.CharacterModelId))
                return "policy-mismatch";
            if (!player.IsVanilla && string.IsNullOrWhiteSpace(player.OwnerModId))
                return "character-owner-unknown";
            if (player.OwnerModId is { Length: > 0 } owner &&
                !loaded.Contains(owner) &&
                !string.Equals(owner, Plugin.ModId, StringComparison.Ordinal))
                return "mod-missing";
        }

        return Ok;
    }

    private static HashSet<string> LoadedModIds()
    {
        var set = new HashSet<string>(StringComparer.Ordinal);
        try
        {
            foreach (var mod in ModManager.GetLoadedMods())
            {
                var id = mod.manifest?.id;
                if (!string.IsNullOrWhiteSpace(id))
                    set.Add(id);
            }
        }
        catch
        {
            // An empty set makes the policy fail closed.
        }

        return set;
    }
}
