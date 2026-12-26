// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryCell.CatHouseInventoryCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryCell
{
    public class CatHouseInventoryCellController : global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController
    {
        // PORTED_RVA: 0x50bf7c0
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Models.InventoryModels.IInventories inventories, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell, int inventoryIndex, int inventoryCellIndex, global::Assets.Core.Models.Builder.Workbench.ICatHouseWorkbench workbench, int scrollTrigger = 25)
        {
            if (_proxyController != null && _proxyController.IsInitialized)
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
            _manager = manager;
            SetProxyController(new global::Assets.Core.Game.Dialogs.Inventory.InventoryCell.CatHouseInventoryCellProxyController(workbench, this, manager, inventoryViewModel, inventories, inventoryCell, inventoryIndex, inventoryCellIndex, scrollTrigger));
        }

        // PORTED_RVA: 0x50bfa60
        public CatHouseInventoryCellController()
        {
        }
    }
}
