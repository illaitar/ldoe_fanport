// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryTradeButtonsHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class InventoryTradeButtonsHandler : global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler
    {
        private readonly global::Assets.Core.Models.Trader.IPlayerTraderModel _traderModel;

        // PORTED_RVA: 0x506579c
        public InventoryTradeButtonsHandler(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.IMainSceneController sceneController, global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController inventoryUiController, global::Assets.Core.Game.Battle.IUiController uiContainer, global::Assets.Core.Models.Trader.IPlayerTraderModel traderModel, global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerLootInventoriesParams lootInventoriesParams = default, bool useDoubleClick = false)
            : base(manager, sceneController, inventoryUiController, lootInventoriesParams, useDoubleClick, string.Empty, null)
        {
            _traderModel = traderModel;
        }

        // PORTED_RVA: 0x5065854
        protected override void OnDrop(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldCell, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newCell)
        {
            var cellFrom = _inventoryViewModel.CurrentDragBegin.Item;
            if (cellFrom == null || cellFrom.IsEmpty())
            {
                return;
            }
            var slotFrom = _inventoryViewModel.Slots[cellFrom];
            var slotTo = _inventoryViewModel.Slots[newCell];
            if (slotFrom.Inventories.CheckDragItemTo(slotFrom.InventoryIndex, slotFrom.InventoryCell, slotTo.Inventories, slotTo.InventoryIndex, slotTo.InventoryCell))
            {
                DropItem(slotFrom, slotTo, newCell);
            }
        }

        // PORTED_RVA: 0x5065b64
        protected override void CallPutAll()
        {
        }

        // PORTED_RVA: 0x5065b68
        protected override void CallTakeAll()
        {
        }
    }
}
