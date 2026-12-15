using System;
using System.Linq;
using System.Threading;

namespace CharacterModIsolation;

/// <summary>
/// Keeps the local settings policy and the multiplayer overlay separate.
/// The overlay is memory-only. It is never written to settings.json and it
/// must not survive a session or run boundary.
/// </summary>
internal static class PolicyStore
{
    // Lock order: PolicyStore.Gate -> RunContext.Gate. RunContext refresh paths
    // take this outer gate so policy publication and context derivation are one step.
    internal static readonly object Gate = new();
    private static RunPolicy? _override;
    private static RunPolicy? _hostPolicy;
    private static PolicyOrigin _origin = PolicyOrigin.Local;
    private static int _revision;

    public static int Revision => Volatile.Read(ref _revision);

    public static bool HasOverride
    {
        get
        {
            lock (Gate)
                return _override is not null;
        }
    }

    public static PolicyOrigin Origin
    {
        get
        {
            lock (Gate)
                return _origin;
        }
    }

    public static RunPolicy? Override
    {
        get
        {
            lock (Gate)
                return _override;
        }
    }

    /// <summary>
    /// The host policy is kept for rejoin and for later clients in the same
    /// session. Clients always have null here.
    /// </summary>
    public static RunPolicy? HostPolicy
    {
        get
        {
            lock (Gate)
                return _hostPolicy;
        }
    }

    public static bool IsHostPolicy
    {
        get
        {
            lock (Gate)
                return _origin == PolicyOrigin.HostPolicy;
        }
    }

    public static bool IsClientReplica
    {
        get
        {
            lock (Gate)
                return _origin == PolicyOrigin.ClientReplica;
        }
    }

    public static bool TryGetOverride(out RunPolicy policy)
    {
        lock (Gate)
        {
            if (_override is not null)
            {
                policy = _override;
                return true;
            }
        }

        policy = null!;
        return false;
    }

    public static void SetHostPolicy(RunPolicy policy)
    {
        policy.Seal();
        lock (Gate)
        {
            _hostPolicy = policy;
            _override = policy;
            _origin = PolicyOrigin.HostPolicy;
            unchecked
            {
                _revision++;
            }
            RunContext.ApplyPolicyOverride(policy);
        }
    }

    public static void SetClientReplica(RunPolicy policy)
    {
        policy.Normalize();
        lock (Gate)
        {
            _hostPolicy = null;
            _override = policy;
            _origin = PolicyOrigin.ClientReplica;
            unchecked
            {
                _revision++;
            }
            RunContext.ApplyPolicyOverride(policy);
        }
    }

    public static void ClearOverride()
    {
        lock (Gate)
        {
            if (_override is not null || _hostPolicy is not null)
            {
                _override = null;
                _hostPolicy = null;
                _origin = PolicyOrigin.Local;
                unchecked
                {
                    _revision++;
                }
            }
            RunContext.ClearPolicyOverride();
        }
    }

    public static void ClearAll() => ClearOverride();

    public static bool FilterCards => Effective(static policy => policy.FilterCards,
        static settings => settings.FilterCards);

    public static bool FilterRelics => Effective(static policy => policy.FilterRelics,
        static settings => settings.FilterRelics);

    public static bool FilterPotions => Effective(static policy => policy.FilterPotions,
        static settings => settings.FilterPotions);

    public static bool FilterEvents => Effective(static policy => policy.FilterEvents,
        static settings => settings.FilterEvents);

    public static bool FilterEncounters => Effective(static policy => policy.FilterEncounters,
        static settings => settings.FilterEncounters);

    public static bool FilterAncients => Effective(static policy => policy.FilterAncients,
        static settings => settings.FilterAncients);

    public static bool FilterActs => Effective(static policy => policy.FilterActs,
        static settings => settings.FilterActs);

    public static string Describe()
    {
        lock (Gate)
        {
            if (_override is not { } policy)
            {
                return ModSettings.Current.MultiplayerEnabled
                    ? Localization.Resolve("cmi.multiplayer.local",
                        "Multiplayer isolation is enabled locally. The host decides whether this run uses it.")
                    : Localization.Resolve("cmi.multiplayer.off",
                        "Multiplayer isolation is off. Multiplayer runs do not filter.");
            }

            var origin = _origin == PolicyOrigin.HostPolicy
                ? Localization.Resolve("cmi.multiplayer.origin.host", "Host policy")
                : Localization.Resolve("cmi.multiplayer.origin.client", "Host policy (read-only)");
            var active = policy.Active
                ? Localization.Resolve("cmi.multiplayer.active", "Active")
                : Localization.Resolve("cmi.multiplayer.inactive", "Not active");
            var source = string.Equals(policy.Source, "Manual", StringComparison.Ordinal)
                ? Localization.Resolve("cmi.source.manual", "Manual selection")
                : Localization.Resolve("cmi.source.auto", "Automatic");
            var flags = string.Join(", ",
                new[]
                {
                    policy.FilterCards ? Localization.Resolve("cmi.filter.cards", "Cards") : null,
                    policy.FilterRelics ? Localization.Resolve("cmi.filter.relics", "Relics") : null,
                    policy.FilterPotions ? Localization.Resolve("cmi.filter.potions", "Potions") : null,
                    policy.FilterEvents ? Localization.Resolve("cmi.filter.events", "Events") : null,
                    policy.FilterEncounters ? Localization.Resolve("cmi.filter.encounters", "Encounters") : null,
                    policy.FilterAncients ? Localization.Resolve("cmi.filter.ancients", "Ancients") : null,
                    policy.FilterActs ? Localization.Resolve("cmi.filter.acts", "Acts") : null,
                }.Where(static value => value is not null));
            return $"{origin} · {active} · {source}\n" +
                   $"protected=[{string.Join(",", policy.ProtectedModIds)}] " +
                   $"isolated=[{string.Join(",", policy.IsolatedModIds)}]\n" +
                   $"{flags}";
        }
    }

    private static bool Effective(Func<RunPolicy, bool> fromPolicy, Func<SettingsSnapshot, bool> fromSettings)
    {
        lock (Gate)
        {
            if (_override is not null)
                return fromPolicy(_override);
        }

        return fromSettings(ModSettings.Current);
    }
}
