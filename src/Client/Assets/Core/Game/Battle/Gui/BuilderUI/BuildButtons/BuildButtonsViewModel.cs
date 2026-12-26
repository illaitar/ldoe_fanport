// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.BuildButtonsViewModel
using System;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building.Views;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons
{
    public class BuildButtonsViewModel
    {
        public Action<ECheckBuilding, StructureView> UpgradeStructureFailed;
        public Action<ECheckBuilding, StructureView> DestroyStructureFailed;
        public Action<ECheckBuilding, StructureView> PickUpStructureFailed;
        public Action<StructureView> UpgradableStructureEditStarted;
        public Selection<BuildButtonsType> ButtonsState;

        // PORTED_RVA: 0x4cbf40c
        public BuildButtonsViewModel()
        {
            ButtonsState = new Selection<BuildButtonsType>();
        }
    }
}
