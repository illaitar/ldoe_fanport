// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.SecondQuickSlotInventoryCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class SecondQuickSlotInventoryCellController : global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController
    {
        private global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _inventoryCell;

        // PORTED_RVA: 0x505e444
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
            SetProxyController(new global::Assets.Core.Game.Dialogs.Inventory.InventoryCell.SecondQuickSlotInventoryCellProxyController(this, manager, inventoryViewModel, inventories, inventoryCell, inventoryIndex, invetoryCell, scrollTrigger));
            _inventoryCell = inventoryCell;
        }

        // PORTED_RVA: 0x505e670
        protected override void InnerSetActive(bool state)
        {
            base.InnerSetActive(state && GetPerkIsActive());
        }

        // PORTED_RVA: 0x505e6a4
        private bool GetPerkIsActive()
        {
            return _inventoryCell != null && _inventoryCell.CheckActive(_manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x505e77c
        public override void Dispose()
        {
            base.Dispose();
            _inventoryCell = null;
        }

        // PORTED_RVA: 0x505e79c
        public SecondQuickSlotInventoryCellController()
        {
        }
    }
}
