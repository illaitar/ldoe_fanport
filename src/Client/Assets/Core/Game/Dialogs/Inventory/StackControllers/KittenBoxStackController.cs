// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.KittenBoxStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class KittenBoxStackController : global::Assets.Core.Game.Dialogs.Inventory.StackControllers.StackControllerBase<global::Assets.Core.Models.InventoryModels.InventoryStack.KittenBoxInventoryStack>
    {
        // PORTED_RVA: 0x509b464
        public KittenBoxStackController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer container, global::Assets.Core.Models.InventoryModels.InventoryStack.KittenBoxInventoryStack stack)
            : base(manager, inventoryViewModel, container, stack)
        {
        }

        // PORTED_RVA: 0x509b4dc
        public override void Activate()
        {
            base.Activate();
            UpdateView();
        }

        // PORTED_RVA: 0x509b52c
        private void UpdateView()
        {
            if (Container.CatsRank == null)
            {
                return;
            }
            Container.CatsRank.text = global::Assets.Core.Models.Cats.CatsHelper.FormatRankRange(Manager.References.CatsDescription, Stack.GenerationDataKey, Manager.Player);
            Container.CatsRank.gameObject.SetActive(true);
        }
    }
}
