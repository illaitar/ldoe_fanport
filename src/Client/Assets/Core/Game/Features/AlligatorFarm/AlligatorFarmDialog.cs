// PORTED_CLASS: Assets.Core.Game.Features.AlligatorFarm.AlligatorFarmDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Features.AnimalFarm;

namespace Assets.Core.Game.Features.AlligatorFarm
{
    public sealed class AlligatorFarmDialog : AnimalFarmDialogBase
    {
        // PORTED_RVA: 0x4875b8c
        public override string DialogId => "furniture_alligator_farm_dialog";

        // PORTED_RVA: 0x4875bcc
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

        // PORTED_RVA: 0x4875cd8
        public AlligatorFarmDialog()
        {
        }
    }
}
