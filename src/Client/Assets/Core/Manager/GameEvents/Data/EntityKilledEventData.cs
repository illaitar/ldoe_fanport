// PORTED_CLASS: Assets.Core.Manager.GameEvents.Data.EntityKilledEventData
namespace Assets.Core.Manager.GameEvents.Data
{
    public sealed class EntityKilledEventData : global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        public static class Fields
        {
            // PORTED_RVA: 0x58a75b4
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.EntityKilledEventData> AvatarId =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.EntityKilledEventData>(e => e.AvatarId);
        }

        public const string Id = "entity_killed";
        public readonly string AvatarId;

        // PORTED_RVA: 0x58a7544
        public string EventId => Id;

        // PORTED_RVA: 0x58a7584
        public EntityKilledEventData(string avatarId)
        {
            AvatarId = avatarId;
        }
    }
}
