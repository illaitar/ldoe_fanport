// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors.DestroyBuildButton
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building.Views;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors
{
    public class DestroyBuildButton : BaseBuildButtonController
    {
        private const string DeleteStr = "ui_delete_dialog_question";
        private BuilderUiController _builderUiController;

        // PORTED_RVA: 0x4cc1048
        public override void Init(GameManager manager, BuilderController builderController, BuildButtonsViewModel viewModel)
        {
            base.Init(manager, builderController, viewModel);
            CompareStates.Add(BuildButtons.Destroy);
            CompareStates.Add(BuildButtons.BuildingEdit);
            CompareStates.Add(BuildButtons.ItemEditWithDestroy);
            _builderUiController = builderController.BattleController.BattleUiController.Container.BuilderUiController;
        }

        // PORTED_RVA: 0x4cc11f0
        // PORTED_RVA: 0x4cc1378
        protected override async IAwaiter<bool> OnButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            StructureView structureView = ViewModel.ButtonsState.Item.StructureController.StructureView;
            CrashlyticsManager.TryDestroyBuildingLog(structureView, BuilderController.SelectCoords);
            ECheckBuilding check = BuilderController.CheckDestroyBuildingInModel(structureView.StructureType);
            if (check != ECheckBuilding.OK)
            {
                ViewModel.DestroyStructureFailed?.Invoke(check, structureView);
                return true;
            }

            ConfirmDeleteDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDeleteDialog>("confirm_delete");
            dialog.AddOnClose(OnClose);
            string deleteTerm = DeleteStr;
            if (_builderUiController.SelectedTab.Item != null && _builderUiController.SelectedTab.Item.Description.DeleteLabel != string.Empty)
            {
                deleteTerm = _builderUiController.SelectedTab.Item.Description.DeleteLabel;
            }

            dialog.Setup(deleteTerm);
            dialog.Show();
            return true;
        }

        // PORTED_RVA: 0x4cc12b8
        // PORTED_RVA: 0x4cc1998
        private async void OnClose(bool delete)
        {
            if (!delete)
            {
                return;
            }

            var structureController = ViewModel.ButtonsState.Item.StructureController;
            StructureView structureView = structureController.StructureView;
            CrashlyticsManager.TryDestroyBuildingLog(structureView, BuilderController.SelectCoords);
            ECheckBuilding check = await BuilderController.TryDestroyBuildingInModel(structureView.StructureType);
            if (check == ECheckBuilding.OK)
            {
                if (structureView.DestroySound.Count > 0)
                {
                    Manager.SoundManager.PlaySound(structureView.DestroySound[Random.Range(0, structureView.DestroySound.Count)]);
                }

                BuilderController.DestroyCurrentBuilding(structureController, true);
                BuilderController.BattleController.BattleUiController.Container.BuilderUiController.Reset();
            }
            else
            {
                ViewModel.DestroyStructureFailed?.Invoke(check, structureView);
            }
        }

        // PORTED_RVA: 0x4cc1374
        public DestroyBuildButton()
        {
        }
    }
}
