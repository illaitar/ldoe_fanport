// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.PetBoxStackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class PetBoxStackController : StackControllerBase<PetBoxInventoryStack>
    {
        // PORTED_RVA: 0x509c0e4
        public PetBoxStackController(GameManager manager, InventoryViewModel inventoryViewModel, InventoryCellContainer container, PetBoxInventoryStack stack)
            : base(manager, inventoryViewModel, container, stack)
        {
        }
    }
}
