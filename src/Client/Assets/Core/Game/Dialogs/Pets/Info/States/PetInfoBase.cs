// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Info.States.PetInfoBase
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Pets.Info;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Game.Dialogs.Pets.Info.States
{
    public abstract class PetInfoBase
    {
        protected PetInfoContainer Container;
        protected IInventoryCell Cell;
        protected GameManager Manager;
        protected PetsDialogViewDescription View;
        protected PetWorkbench PetWorkbench;
        protected InventoryViewModel InventoryViewModel;

        // PORTED_RVA: 0x4ef407c
        protected PetInfoBase(
            GameManager manager,
            PetInfoContainer container,
            PetsDialogViewDescription view,
            PetWorkbench workbench,
            InventoryViewModel inventoryViewModel)
        {
            InventoryViewModel = inventoryViewModel;
            PetWorkbench = workbench;
            Manager = manager;
            Container = container;
            View = view;
        }

        // PORTED_RVA: 0x4ef69e4
        public virtual void Activate(IInventoryCell cell)
        {
            Cell = cell;
        }

        // PORTED_RVA: 0x4ef51f4
        public virtual void Deactivate()
        {
        }

        // PORTED_RVA: 0x4ef69ec
        public virtual void UpdateState()
        {
        }
    }
}
