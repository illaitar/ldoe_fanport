// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.RepairInventoryCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class RepairInventoryCellController : global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController
    {
        // PORTED_RVA: 0x505e1ac
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Models.InventoryModels.IInventories inventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell, int inventoryIndex, int invetoryCell, int scrollTrigger = 25)
        {
            if (IsInitialized)
            {
                return;
            }
            if (Container.Icon != null)
            {
                _colorDefault = Container.Icon.color;
            }
            if (Container.IconTransform != null)
            {
                _scaleDefault = Container.IconTransform.localScale;
            }
            SetProxyController(new global::Assets.Core.Game.Dialogs.Inventory.InventoryCell.RepairInventoryCellProxyController((global::Assets.Core.Models.Builder.Workbench.RepairWorkbench)inventoryViewModel.TargetObject.Item, this, manager, inventoryViewModel, inventories, inventoryCell, inventoryIndex, invetoryCell, scrollTrigger));
        }

        // PORTED_RVA: 0x505e434
        public RepairInventoryCellController()
        {
        }
    }
}
