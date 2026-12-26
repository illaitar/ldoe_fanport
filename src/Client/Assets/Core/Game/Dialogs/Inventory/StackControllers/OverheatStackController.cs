// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.OverheatStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class OverheatStackController : DurabilityStackController
    {
        // PORTED_RVA: 0x509c060
        public OverheatStackController(GameManager manager, InventoryViewModel inventoryViewModel, InventoryCellContainer container, OverheatInventoryStack stack)
            : base(manager, inventoryViewModel, container, stack)
        {
        }
    }
}
