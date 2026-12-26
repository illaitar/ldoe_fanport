// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.SingleStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class SingleStackController : StackControllerBase<SingleInventoryStack>
    {
        // PORTED_RVA: 0x509ccd4
        public SingleStackController(GameManager manager, InventoryViewModel inventoryViewModel, InventoryCellContainer container, SingleInventoryStack stack)
            : base(manager, inventoryViewModel, container, stack)
        {
        }

        // PORTED_RVA: 0x509cd4c
        public override void Activate()
        {
            base.Activate();
            if (Container.CountLabel != null)
            {
                Container.CountLabel.enabled = false;
            }
        }

        // PORTED_RVA: 0x509cda8
        private void UpdateAmountLabel(IInventoryStack stack)
        {
            if (Container.CountLabel != null)
            {
                Container.CountLabel.enabled = false;
            }
        }
    }
}
