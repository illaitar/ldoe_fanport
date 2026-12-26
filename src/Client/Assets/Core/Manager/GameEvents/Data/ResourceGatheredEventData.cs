// PORTED_CLASS: Assets.Core.Manager.GameEvents.Data.ResourceGatheredEventData
namespace Assets.Core.Manager.GameEvents.Data
{
    public sealed class ResourceGatheredEventData : global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        public static class Fields
        {
            // PORTED_RVA: 0x58a8d88
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ResourceGatheredEventData> ResourceId =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ResourceGatheredEventData>(e => e.ResourceId);
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ResourceGatheredEventData> Amount =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ResourceGatheredEventData>(e => e.Amount);
        }

        public const string Id = "resource_gathered";
        public readonly string ResourceId;
        public readonly int Amount;

        // PORTED_RVA: 0x58a8d0c
        public string EventId => Id;

        // PORTED_RVA: 0x58a8d4c
        public ResourceGatheredEventData(string resourceId, int amount)
        {
            ResourceId = resourceId;
            Amount = amount;
        }
    }
}
