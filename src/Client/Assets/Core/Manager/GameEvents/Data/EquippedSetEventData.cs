// PORTED_CLASS: Assets.Core.Manager.GameEvents.Data.EquippedSetEventData
namespace Assets.Core.Manager.GameEvents.Data
{
    public sealed class EquippedSetEventData : global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        public static class Fields
        {
            // PORTED_RVA: 0x58a7810
            public static readonly global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.EquippedSetEventData> AvatarId =
                new global::Assets.Core.Manager.GameEvents.GameEventField<global::Assets.Core.Manager.GameEvents.Data.EquippedSetEventData>(e => e.AvatarId);
        }

        public const string Id = "equipped_set";
        public readonly global::System.Collections.Generic.Dictionary<string, string> EquippedItems;
        public readonly string AvatarId;

        // PORTED_RVA: 0x58a778c
        public string EventId => Id;

        // PORTED_RVA: 0x58a77cc
        public EquippedSetEventData(global::System.Collections.Generic.Dictionary<string, string> equippedItems, string avatarId)
        {
            EquippedItems = equippedItems;
            AvatarId = avatarId;
        }
    }
}
