// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerLootInventoriesParams
namespace Assets.Core.Game.Dialogs.Inventory
{
    public readonly struct InventoryButtonsHandlerLootInventoriesParams
    {
        public global::Assets.Core.Models.InventoryModels.IInventories LootInventories
        {
            // PORTED_RVA: 0x505604c
            get;
        }

        public bool MergeButtonActive
        {
            // PORTED_RVA: 0x5056054
            get;
        }

        public bool TakeAllButtonActive
        {
            // PORTED_RVA: 0x505605c
            get;
        }

        public bool PutAllButtonActive
        {
            // PORTED_RVA: 0x5056064
            get;
        }

        public bool DefaultNotifications
        {
            // PORTED_RVA: 0x505606c
            get;
        }

        // PORTED_RVA: 0x5056074
        public InventoryButtonsHandlerLootInventoriesParams(global::Assets.Core.Models.InventoryModels.IInventories lootInventories, bool mergeButtonActive = false, bool takeAllButtonActive = false, bool putAllButtonActive = false, bool defaultNotifications = true)
        {
            LootInventories = lootInventories;
            MergeButtonActive = mergeButtonActive;
            TakeAllButtonActive = takeAllButtonActive;
            PutAllButtonActive = putAllButtonActive;
            DefaultNotifications = defaultNotifications;
        }
    }
}
