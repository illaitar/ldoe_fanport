// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryCell.CatHouseInventoryCellProxyController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryCell
{
    public class CatHouseInventoryCellProxyController : global::Assets.Core.Game.Dialogs.Inventory.InventoryCellProxyController
    {
        private readonly global::Assets.Core.Models.Builder.Workbench.ICatHouseWorkbench _workbench;

        // PORTED_RVA: 0x50bfa04
        public CatHouseInventoryCellProxyController(global::Assets.Core.Models.Builder.Workbench.ICatHouseWorkbench workbench, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController cellController, global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Models.InventoryModels.IInventories inventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell, int inventoryIndex, int inventoryCellIndex, int scrollTrigger = 25)
            : base(cellController, manager, inventoryViewModel, inventories, inventoryCell, inventoryIndex, inventoryCellIndex, scrollTrigger)
        {
            _workbench = workbench;
        }

        // PORTED_RVA: 0x50bfa68
        protected override void OnStackDragBegin(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            if (_isActive && newItem != null && self.Item != null)
            {
                global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack = newItem.Stack;
                if (stack != null && _workbench.GetMaxAmountToAdd(stack.Id, stack.GetAmount()) > 0)
                {
                    SetHighlight();
                }
            }
        }
    }
}
