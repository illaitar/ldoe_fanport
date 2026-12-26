// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.FishStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class FishStackController : global::Assets.Core.Game.Dialogs.Inventory.StackControllers.LimitedStackController
    {
        // PORTED_RVA: 0x509ada8
        public FishStackController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.InventoryViewModel inventoryViewModel, global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer container, global::Assets.Core.Models.InventoryModels.InventoryStack.FishInventoryStack stack)
            : base(manager, inventoryViewModel, container, stack)
        {
        }
    }
}
