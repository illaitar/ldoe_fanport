// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.LimitedStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class LimitedStackController : global::Assets.Core.Game.Dialogs.Inventory.StackControllers.StackControllerBase<global::Assets.Core.Models.InventoryModels.InventoryStack.LimitedInventoryStack>
    {
        // PORTED_RVA: 0x509adac
        public LimitedStackController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer container, global::Assets.Core.Models.InventoryModels.InventoryStack.LimitedInventoryStack stack)
            : base(manager, inventoryViewModel, container, stack)
        {
        }

        // PORTED_RVA: 0x509baa4
        public override void Activate()
        {
            base.Activate();
            Stack.AmountChanged += InventoryStackOnAmountChanged;
            UpdateAmountLabel(Stack);
        }

        // PORTED_RVA: 0x509bdd8
        private void InventoryStackOnAmountChanged(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack, int oldAmount, int newAmount)
        {
            UpdateAmountLabel(stack);
            InventoryViewModel.ResourceChanged.Item = stack;
        }

        // PORTED_RVA: 0x509bb80
        private void UpdateAmountLabel(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            if (Container == null)
            {
                global::Assets.Core.Manager.AnalyticsManager.TrackClientError("update_amount_label_error", "error Container == null " + (Container == null).ToString());
                return;
            }
            if (Container.CountLabel == null)
            {
                return;
            }
            var amount = stack.GetAmount();
            Container.CountLabel.enabled = amount > 0 && MaxAmountInCell != 1 && MaxAmountInCell > 0;
            Container.CountLabel.text = amount.ToString();
        }

        // PORTED_RVA: 0x509be44
        public override void SetEnabled(bool state)
        {
            base.SetEnabled(state);
            if (Container.CountLabel != null)
            {
                Container.CountLabel.enabled = state && MaxAmountInCell > 1;
            }
        }

        // PORTED_RVA: 0x509bf30
        public override void Deactivate()
        {
            if (Container.CountLabel != null)
            {
                Container.CountLabel.enabled = false;
            }
            Stack.AmountChanged -= InventoryStackOnAmountChanged;
            base.Deactivate();
        }
    }
}
