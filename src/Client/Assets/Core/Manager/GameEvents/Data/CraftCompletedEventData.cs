// PORTED_CLASS: Assets.Core.Manager.GameEvents.Data.CraftCompletedEventData
namespace Assets.Core.Manager.GameEvents.Data
{
    public sealed class CraftCompletedEventData : global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        public static class Fields
        {
            // PORTED_RVA: 0x58a736c
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.CraftCompletedEventData> RecipeId =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.CraftCompletedEventData>(e => e.RecipeId);
        }

        public const string Id = "craft_completed";
        public readonly string RecipeId;

        // PORTED_RVA: 0x58a72fc
        public string EventId => Id;

        // PORTED_RVA: 0x58a733c
        public CraftCompletedEventData(string recipeId)
        {
            RecipeId = recipeId;
        }
    }
}
