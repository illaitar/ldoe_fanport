// PORTED_CLASS: Assets.Core.Game.Features.EasterTurkey.EasterTurkeyButtonsHandler
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Features.AnimalFarm;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Game.Features.EasterTurkey
{
    public sealed class EasterTurkeyButtonsHandler : AnimalFarmButtonsHandler<EasterTurkeyWorkbench>
    {
        // PORTED_RVA: 0x486c8e0
        public EasterTurkeyButtonsHandler(
            GameManager manager,
            IMainSceneController sceneController,
            InventoryUiController inventoryUiController,
            EasterTurkeyWorkbench workbench,
            Action<IInventoryCell> onInputCellUpdated = null,
            InventoryButtonsHandlerLootInventoriesParams lootInventoriesParams = default)
            : base(manager, sceneController, inventoryUiController, workbench, onInputCellUpdated, lootInventoriesParams)
        {
        }
    }
}
