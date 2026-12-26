// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.KittenStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class KittenStackController : global::Assets.Core.Game.Dialogs.Inventory.StackControllers.StackControllerBase<global::Assets.Core.Models.InventoryModels.InventoryStack.KittenInventoryStack>
    {
        // PORTED_RVA: 0x509b654
        public KittenStackController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer container, global::Assets.Core.Models.InventoryModels.InventoryStack.KittenInventoryStack stack)
            : base(manager, inventoryViewModel, container, stack)
        {
        }

        // PORTED_RVA: 0x509b6cc
        public override void Activate()
        {
            base.Activate();
            if (Container.CountLabel != null)
            {
                Container.CountLabel.enabled = false;
            }
            UpdateView();
        }

        // PORTED_RVA: 0x509b890
        protected override void UpdateStack()
        {
            if (!IsEnabled)
            {
                return;
            }
            base.UpdateStack();
            UpdateGrowthTimer();
        }

        // PORTED_RVA: 0x509b780
        private void UpdateView()
        {
            Container.NameLabel.text = Stack.Name;
            Container.CatsRank.text = global::Utils.TextHelper.ArabicToRoman(Manager.References.CatsDescription.CalculateRankFromExperience(Stack.Experience));
            UpdateGrowthTimer();
        }

        // PORTED_RVA: 0x509b900
        private void UpdateGrowthTimer()
        {
            if (Container.GrowthTimerLabel == null)
            {
                return;
            }
            var remaining = Stack.EndTs - Manager.TsNow.Now;
            Container.GrowthTimerLabel.SetText(remaining <= 0.0 ? string.Empty : global::Utils.TextHelper.ParsTimeDigitsDaysInHours(remaining));
        }
    }
}
