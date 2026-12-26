// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors.PickUpBuildButton
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Users.LocationObject;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors
{
    public class PickUpBuildButton : BaseBuildButtonController
    {
        // PORTED_RVA: 0x4cc3c7c
        public override void Init(GameManager manager, BuilderController builderController, BuildButtonsViewModel viewModel)
        {
            base.Init(manager, builderController, viewModel);
            CompareStates.Add(BuildButtons.ItemEdit);
            CompareStates.Add(BuildButtons.WallDecorEdit);
            CompareStates.Add(BuildButtons.BuildingEdit);
        }

        // PORTED_RVA: 0x4cc3e04
        protected override bool Check()
        {
            BuilderStructureControllerBase structureController = ViewModel.ButtonsState.Item?.StructureController;
            if (structureController == null)
            {
                return false;
            }

            return CheckWallAndFoundationPickUpAvailable(structureController)
                && CheckGatheredBuildingPickUpAvailable(structureController);
        }

        // PORTED_RVA: 0x4cc3fb0
        private bool CheckGatheredBuildingPickUpAvailable(BuilderStructureControllerBase structureController)
        {
            if (structureController.Building is IGatheredObject gatheredObject)
            {
                return gatheredObject.CanBePickUp;
            }

            return true;
        }

        // PORTED_RVA: 0x4cc3ec0
        private bool CheckWallAndFoundationPickUpAvailable(BuilderStructureControllerBase structureController)
        {
            StructureType structureType = structureController.StructureView.StructureType;
            if (structureType != StructureType.Foundation && structureType != StructureType.Wall)
            {
                return true;
            }

            return BuilderController.LocationModel.BuilderModel.Description.WallsAndFoundationsCanBePickUp;
        }

        // PORTED_RVA: 0x4cc4074
        // PORTED_RVA: 0x4cc4854
        protected override async IAwaiter<bool> OnButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            StructureView structureView = ViewModel.ButtonsState.Item.StructureController.StructureView;
            CrashlyticsManager.TryPickUpFurniture(structureView, BuilderController.SelectCoords);
            if (BuilderController.SelectedStructureController.Building.NeedConfirmBeforeRemove
                && BuilderController.CheckPickUpBuildingInModel(structureView.StructureType) == ECheckBuilding.OK)
            {
                if (!await AskConfirm())
                {
                    return true;
                }
            }

            return await PickUpBuilding();
        }

        // PORTED_RVA: 0x4cc413c
        // PORTED_RVA: 0x4cc4ff8
        private async IAwaiter<bool> PickUpBuilding()
        {
            StructureView structureView = ViewModel.ButtonsState.Item.StructureController.StructureView;
            BuilderStructureControllerBase selectedStructureController = BuilderController.SelectedStructureController;
            ECheckBuilding check = await BuilderController.TryPickUpBuildingInModel(structureView.StructureType);
            if (check == ECheckBuilding.OK)
            {
                DestroyBuildingInController(structureView, selectedStructureController);
            }
            else
            {
                ViewModel.PickUpStructureFailed?.Invoke(check, structureView);
            }

            return true;
        }

        // PORTED_RVA: 0x4cc4208
        private void DestroyBuildingInController(StructureView structureView, BuilderStructureControllerBase currentBuildingController)
        {
            if (structureView.PickUpSound.Count > 0)
            {
                Manager.SoundManager.PlaySound(structureView.PickUpSound[Random.Range(0, structureView.PickUpSound.Count)]);
            }

            BuilderController.DestroyCurrentBuilding(currentBuildingController, false);
            var selectedTab = BuilderController.BattleController.BattleUiController.Container.BuilderUiController.SelectedTab.Item;
            if (selectedTab != null)
            {
                selectedTab.Reset();
            }
        }

        // PORTED_RVA: 0x4cc4300
        // PORTED_RVA: 0x4cc43cc
        private async IAwaiter<bool> AskConfirm()
        {
            YesNoDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
            dialog.Setup("pickup_workbench_ask_notify");
            dialog.Show();
            return await dialog.WaitAnswer();
        }

        // PORTED_RVA: 0x4cc43c8
        public PickUpBuildButton()
        {
        }
    }
}
