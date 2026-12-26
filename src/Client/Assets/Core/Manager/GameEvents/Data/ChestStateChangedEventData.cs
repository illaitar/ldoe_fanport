// PORTED_CLASS: Assets.Core.Manager.GameEvents.Data.ChestStateChangedEventData
namespace Assets.Core.Manager.GameEvents.Data
{
    public sealed class ChestStateChangedEventData : global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        public static class Fields
        {
            // PORTED_RVA: 0x58a6f64
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ChestStateChangedEventData> EntityId =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ChestStateChangedEventData>(e => e.EntityId);
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ChestStateChangedEventData> OldState =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ChestStateChangedEventData>(e => global::Assets.Core.Manager.GameEvents.FilterValue.FromEnum(e.OldState));
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ChestStateChangedEventData> NewState =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.ChestStateChangedEventData>(e => global::Assets.Core.Manager.GameEvents.FilterValue.FromEnum(e.NewState));
        }

        public const string Id = "chest_state_changed";
        public readonly string EntityId;
        public readonly global::LdoeClient.Models.Battle.ChestState OldState;
        public readonly global::LdoeClient.Models.Battle.ChestState NewState;

        // PORTED_RVA: 0x58a6edc
        public string EventId => Id;

        // PORTED_RVA: 0x58a6f1c
        public ChestStateChangedEventData(string entityId, global::LdoeClient.Models.Battle.ChestState oldState, global::LdoeClient.Models.Battle.ChestState newState)
        {
            EntityId = entityId;
            OldState = oldState;
            NewState = newState;
        }
    }
}
