namespace CharacterModIsolation;

internal static class FilterPolicy
{
    public static bool Active => RunContext.IsActive;

    public static bool CardsActive => Active && PolicyStore.FilterCards;

    public static bool RelicsActive => Active && PolicyStore.FilterRelics;

    public static bool PotionsActive => Active && PolicyStore.FilterPotions;

    public static bool EventsActive => RunContext.IsActiveForActs && PolicyStore.FilterEvents;

    public static bool EncountersActive => RunContext.IsActiveForActs && PolicyStore.FilterEncounters;

    public static bool AncientsActive => RunContext.IsActiveForActs && PolicyStore.FilterAncients;

    public static bool ActsActive => RunContext.IsActiveForActs && PolicyStore.FilterActs;

    public static bool ShouldRemoveCharacter(Type type) => IsIsolated(type);

    public static bool ShouldRemoveCard(Type type) => IsIsolated(type);

    public static bool ShouldEmptyCardPool(Type poolType) => IsIsolated(poolType);

    public static bool ShouldRemoveRelic(Type type) => IsIsolated(type);

    public static bool ShouldEmptyRelicPool(Type poolType) => IsIsolated(poolType);

    public static bool ShouldRemovePotion(Type type) => IsIsolated(type);

    public static bool ShouldEmptyPotionPool(Type poolType) => IsIsolated(poolType);

    public static bool ShouldRemoveEvent(Type type) => IsIsolated(type);

    public static bool ShouldRemoveEncounter(Type type) => IsIsolated(type);

    public static bool ShouldRemoveMonster(Type type) => IsIsolated(type);

    public static bool ShouldRemoveAncient(Type type) => IsIsolated(type);

    public static bool ShouldRemoveAct(Type type) => IsIsolated(type);

    public static bool ShouldRemoveActForRun(Type type) => IsIsolated(type);

    private static bool IsIsolated(Type type) =>
        RunContext.IsIsolated(ContentOwnership.GetOwnerModId(type));
}
