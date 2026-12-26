// PORTED_CLASS: Assets.Core.Manager.GameEvents.Data.LocationEnteredEventData
namespace Assets.Core.Manager.GameEvents.Data
{
    public sealed class LocationEnteredEventData : global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        public static class Fields
        {
            // PORTED_RVA: 0x58a815c
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LocationEnteredEventData> LocationId =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LocationEnteredEventData>(e => e.LocationId);
        }

        public const string Id = "location_entered";
        public readonly string LocationId;

        // PORTED_RVA: 0x58a80ec
        public string EventId => Id;

        // PORTED_RVA: 0x58a812c
        public LocationEnteredEventData(string locationId)
        {
            LocationId = locationId;
        }
    }
}
