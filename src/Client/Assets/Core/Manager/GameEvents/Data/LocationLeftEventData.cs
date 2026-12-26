// PORTED_CLASS: Assets.Core.Manager.GameEvents.Data.LocationLeftEventData
namespace Assets.Core.Manager.GameEvents.Data
{
    public sealed class LocationLeftEventData : global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        public static class Fields
        {
            // PORTED_RVA: 0x58a83a4
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LocationLeftEventData> LocationId =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LocationLeftEventData>(e => e.LocationId);
        }

        public const string Id = "location_left";
        public readonly string LocationId;

        // PORTED_RVA: 0x58a8334
        public string EventId => Id;

        // PORTED_RVA: 0x58a8374
        public LocationLeftEventData(string locationId)
        {
            LocationId = locationId;
        }
    }
}
