// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.NoDoubleClickPutButtonsHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class NoDoubleClickPutButtonsHandler : global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler
    {
        // PORTED_RVA: 0x506cf14
        public NoDoubleClickPutButtonsHandler(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.IMainSceneController sceneController, global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController inventoryUiController, global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerLootInventoriesParams lootInventoriesParams = default)
            : base(manager, sceneController, inventoryUiController, lootInventoriesParams, true, string.Empty, null)
        {
        }

        // PORTED_RVA: 0x506cfb0
        protected override void OnDoubleClick(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            var slot = _inventoryViewModel.Slots[newItem];
            if (slot.Inventories == _lootInventories)
            {
                base.OnDoubleClick(self, oldItem, newItem);
                UpdateLootButtons();
                UpdateAdditionalButtons();
            }
        }
    }
}
