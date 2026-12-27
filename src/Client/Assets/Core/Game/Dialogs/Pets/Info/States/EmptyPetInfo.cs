// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Info.States.EmptyPetInfo
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Pets.Info;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Extensions;

namespace Assets.Core.Game.Dialogs.Pets.Info.States
{
    public class EmptyPetInfo : PetInfoBase
    {
        private readonly AdsButtonController _adsButtonController;

        // PORTED_RVA: 0x4ef0778
        public EmptyPetInfo(
            GameManager manager,
            PetInfoContainer container,
            PetsDialogViewDescription view,
            PetWorkbench workbench,
            InventoryViewModel inventoryViewModel,
            AdsButtonController adsButtonController)
            : base(manager, container, view, workbench, inventoryViewModel)
        {
            _adsButtonController = adsButtonController;
        }

        // PORTED_RVA: 0x4ef6900
        public override void Activate(IInventoryCell cell)
        {
            Cell = cell;
            Container.AdultPanelGo.SetSafeActive(false);
            Container.PuppyPanelGo.SetSafeActive(false);
            Container.EmptyPanelGo.SetSafeActive(true);
            Container.NameGo.SetSafeActive(false);
            Container.PetPlacerGo.SetSafeActive(false);
            Container.SkipButtonGo.SetSafeActive(false);
            _adsButtonController.SetVisibility(false);
            Container.RaiseButtonGo.SetSafeActive(false);
        }
    }
}
