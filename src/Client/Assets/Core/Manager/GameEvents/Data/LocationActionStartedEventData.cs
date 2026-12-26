// PORTED_CLASS: Assets.Core.Manager.GameEvents.Data.LocationActionStartedEventData
namespace Assets.Core.Manager.GameEvents.Data
{
    public sealed class LocationActionStartedEventData : global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        public static class Fields
        {
            // PORTED_RVA: 0x58a7e54
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LocationActionStartedEventData> ActionId =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LocationActionStartedEventData>(e => e.ActionId);
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LocationActionStartedEventData> LocationObjectId =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LocationActionStartedEventData>(e => e.LocationObjectId);
        }

        public const string Id = "location_action_started";
        public readonly string ActionId;
        public readonly string LocationObjectId;

        // PORTED_RVA: 0x58a7dd0
        public string EventId => Id;

        // PORTED_RVA: 0x58a7e10
        public LocationActionStartedEventData(string actionId, string locationObjectId)
        {
            ActionId = actionId;
            LocationObjectId = locationObjectId;
        }
    }
}
