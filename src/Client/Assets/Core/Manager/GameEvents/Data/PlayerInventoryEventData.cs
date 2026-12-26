// PORTED_CLASS: Assets.Core.Manager.GameEvents.Data.PlayerInventoryEventData
namespace Assets.Core.Manager.GameEvents.Data
{
    public sealed class PlayerInventoryEventData : global::Assets.Core.Manager.GameEvents.IGameEventData
    {
        public const string Id = "player_inventory";
        public readonly global::Assets.Core.Models.InventoryModels.IInventories Inventories;

        // PORTED_RVA: 0x58a8898
        public string EventId => Id;

        // PORTED_RVA: 0x58a88d8
        public PlayerInventoryEventData(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            Inventories = inventories;
        }
    }
}
