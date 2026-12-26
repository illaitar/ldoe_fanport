// PORTED_CLASS: Assets.Core.Manager.GameEvents.Data.LevelUpEventData
namespace Assets.Core.Manager.GameEvents.Data
{
    public sealed class LevelUpEventData : global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        public static class Fields
        {
            // PORTED_RVA: 0x58a7a70
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LevelUpEventData> ResourceId =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LevelUpEventData>(e => e.ResourceId);
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LevelUpEventData> OldLevel =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LevelUpEventData>(e => e.OldLevel);
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LevelUpEventData> NewLevel =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.LevelUpEventData>(e => e.NewLevel);
        }

        public const string Id = "hero_level_up";
        public readonly string ResourceId;
        public readonly int OldLevel;
        public readonly int NewLevel;

        // PORTED_RVA: 0x58a79e8
        public string EventId => Id;

        // PORTED_RVA: 0x58a7a28
        public LevelUpEventData(string resourceId, int oldLevel, int newLevel)
        {
            ResourceId = resourceId;
            OldLevel = oldLevel;
            NewLevel = newLevel;
        }
    }
}
