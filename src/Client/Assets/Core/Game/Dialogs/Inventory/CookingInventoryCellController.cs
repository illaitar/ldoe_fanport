// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.CookingInventoryCellController
using Assets.Core.Game.Dialogs.Inventory.InventoryCell;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class CookingInventoryCellController : InventoryCellController
    {
        // PORTED_RVA: 0x5057508
        public override void Init(GameManager manager, InventoryViewModel inventoryViewModel, IInventories inventories, IInventoryCell inventoryCell, int inventoryIndex, int invetoryCell, int scrollTrigger = 25)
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
            KitchenWorkbench kitchenWorkbench = (KitchenWorkbench)inventoryViewModel.TargetObject.Item;
            SetProxyController(new CookingInventoryCellProxyController(kitchenWorkbench, this, manager, inventoryViewModel, inventories, inventoryCell, inventoryIndex, invetoryCell, scrollTrigger));
        }

        // PORTED_RVA: 0x5057904
        public CookingInventoryCellController()
        {
        }
    }
}
