using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace CharacterModIsolation.Patches;

/// <summary>
/// Scoped filter for vanilla code that reads <see cref="ModelDb.AllCharacters"/> directly.
/// Only Orobas' Sea Glass options need this today; the scope avoids mutating global caches.
/// </summary>
internal static class SpecialPatches
{
    [ThreadStatic]
    private static int _depth;

    public static void OrobasPrefix()
    {
        if (FilterPolicy.CardsActive)
            _depth++;
    }

    public static void OrobasFinalizer(ref IEnumerable<EventOption> __result)
    {
        try
        {
            if (!FilterPolicy.CardsActive || __result is null)
                return;

            var before = __result as IList<EventOption> ?? __result.ToList();
            var kept = before.Where(static option => !ShouldRemoveSeaGlassOption(option)).ToList();
            if (kept.Count == before.Count)
                return;

            if (kept.Count == 0)
            {
                Plugin.Logger.Warn("[filter] Orobas options would be empty; left unchanged");
                return;
            }

            __result = kept;
            FilterLog.Removed("orobas-options", before.Count - kept.Count, kept.Count);
        }
        catch (Exception ex)
        {
            FilterLog.Failed("orobas-options", ex);
        }
        finally
        {
            if (_depth > 0)
                _depth--;
        }
    }

    private static bool ShouldRemoveSeaGlassOption(EventOption? option)
    {
        if (option?.Relic is not SeaGlass glass || glass.CharacterId is not { } characterId)
            return false;

        CharacterModel? character;
        try
        {
            character = ModelDb.GetByIdOrNull<CharacterModel>(characterId);
        }
        catch
        {
            return false;
        }

        return character is not null &&
               FilterPolicy.ShouldRemoveCharacter(character.GetType());
    }

    public static void AllCharactersPostfix(ref IEnumerable<CharacterModel> __result)
    {
        try
        {
            if (_depth <= 0 || !FilterPolicy.CardsActive || __result is null)
                return;

            var before = __result.ToList();
            var kept = before.Where(static character => !FilterPolicy.ShouldRemoveCharacter(character.GetType())).ToList();
            if (kept.Count == before.Count)
                return;

            if (kept.Count == 0)
            {
                Plugin.Logger.Warn("[filter] Orobas character list would be empty; left unchanged");
                return;
            }

            __result = kept;
            FilterLog.Removed("orobas-characters", before.Count - kept.Count, kept.Count);
        }
        catch (Exception ex)
        {
            FilterLog.Failed("orobas-characters", ex);
        }
    }
}
