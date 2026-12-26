// PORTED_CLASS: Assets.Core.Manager.GameEvents.Data.LocationObjectInteractedEventData
namespace Assets.Core.Manager.GameEvents.Data
{
    public sealed class LocationObjectInteractedEventData : global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        public static class Fields
        {
            // PORTED_RVA: 0x58a8600
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LocationObjectInteractedEventData> LocationObjectId =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LocationObjectInteractedEventData>(e => e.LocationObjectId);
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LocationObjectInteractedEventData> InteractionType =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LocationObjectInteractedEventData>(e => e.InteractionType);
        }

        public const string Id = "object_interacted";
        public readonly string LocationObjectId;
        public readonly string InteractionType;

        // PORTED_RVA: 0x58a857c
        public string EventId => Id;

        // PORTED_RVA: 0x58a85bc
        public LocationObjectInteractedEventData(string locationObjectId, string interactionType)
        {
            LocationObjectId = locationObjectId;
            InteractionType = interactionType;
        }
    }
}
