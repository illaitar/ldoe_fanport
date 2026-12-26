// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.GradeDurabilityInventoryStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class GradeDurabilityInventoryStackController : global::Assets.Core.Game.Dialogs.Inventory.StackControllers.StackControllerBase<global::Assets.Core.Models.InventoryModels.InventoryStack.IDurabilityInventoryStack>
    {
        // PORTED_RVA: 0x509ae24
        public GradeDurabilityInventoryStackController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer container, global::Assets.Core.Models.InventoryModels.InventoryStack.IDurabilityInventoryStack stack)
            : base(manager, inventoryViewModel, container, stack)
        {
        }

        // PORTED_RVA: 0x509ae9c
        public override void Activate()
        {
            base.Activate();
            if (Container.StateGroup != null)
            {
                Container.StateGroup.State = 1;
            }
            if (Container.CountLabel != null)
            {
                Container.CountLabel.enabled = true;
            }
            Stack.DurabilityChanged += StackOnDurabilityChanged;
            UpdateDurability();
        }

        // PORTED_RVA: 0x509b1c4
        private void StackOnDurabilityChanged(global::Assets.Core.Models.InventoryModels.InventoryStack.IDurabilityInventoryStack stack, int oldDurability, int newDurability)
        {
            UpdateDurability();
        }

        // PORTED_RVA: 0x509b068
        private void UpdateDurability()
        {
            if (Container.CountLabel != null)
            {
                Container.CountLabel.text = string.Format("+{0}", Stack.Durability);
            }
        }

        // PORTED_RVA: 0x509b1c8
        public override void SetEnabled(bool state)
        {
            base.SetEnabled(state);
            if (Container.CountLabel != null)
            {
                Container.CountLabel.enabled = state;
            }
        }

        // PORTED_RVA: 0x509b294
        public override void Deactivate()
        {
            Stack.DurabilityChanged -= StackOnDurabilityChanged;
            if (Container.StateGroup != null)
            {
                Container.StateGroup.State = 0;
            }
            if (Container.CountLabel != null)
            {
                Container.CountLabel.enabled = false;
            }
            base.Deactivate();
        }
    }
}
