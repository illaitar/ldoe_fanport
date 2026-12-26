// PORTED_CLASS: Assets.Core.Game.Features.BoarFarm.BoarPenDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Features.AnimalFarm;

namespace Assets.Core.Game.Features.BoarFarm
{
    public sealed class BoarPenDialog : AnimalFarmDialogBase
    {
        // PORTED_RVA: 0x486cfd4
        public override string DialogId => "furniture_boar_pen_dialog";

        // PORTED_RVA: 0x486d014
        protected override InventoryButtonsHandler BuildButtonsHandler(InventoryButtonsHandlerLootInventoriesParams inventoriesParams)
        {
            return new AnimalFarmButtonsHandler<AnimalFarmWorkbench>(
                Manager,
                SceneController,
                InventoryUiController,
                AnimalFarmWorkbench,
                OnInputCellUpdatedFromButtons,
                inventoriesParams);
        }

        // PORTED_RVA: 0x486d120
        public BoarPenDialog()
        {
        }
    }
}
