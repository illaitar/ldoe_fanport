// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors.OkBuildButton
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors
{
    public class OkBuildButton : BaseBuildButtonController
    {
        // PORTED_RVA: 0x4cc2214
        public override void Init(GameManager manager, BuilderController builderController, BuildButtonsViewModel viewModel)
        {
            base.Init(manager, builderController, viewModel);
            CompareStates.Add(BuildButtons.Build);
            CompareStates.Add(BuildButtons.ItemPlace);
            CompareStates.Add(BuildButtons.ItemMove);
            CompareStates.Add(BuildButtons.WallDecorMove);
        }

        // PORTED_RVA: 0x4cc23f4
        // PORTED_RVA: 0x4cc2fd8
        protected override async IAwaiter<bool> OnButtonClick()
        {
            BuildButtonsType buttonsType = ViewModel.ButtonsState.Item;
            StructureView structureView = buttonsType.StructureController.StructureView;
            if (BuilderController.CheckIntersections(buttonsType.StructureController))
            {
                return false;
            }

            if (buttonsType.Type == BuildButtons.Build || buttonsType.Type == BuildButtons.ItemPlace)
            {
                await OnBuildButtonClick(buttonsType, structureView);
            }
            else if (buttonsType.Type == BuildButtons.ItemMove || buttonsType.Type == BuildButtons.WallDecorMove)
            {
                await OnMoveButtonClick(buttonsType, structureView);
            }

            return true;
        }

        // PORTED_RVA: 0x4cc24bc
        // PORTED_RVA: 0x4cc2874
        private async IAwaiter<bool> OnBuildButtonClick(BuildButtonsType buttonsType, StructureView structureView)
        {
            CrashlyticsManager.TryCompleteBuildingLog(structureView, BuilderController.SelectCoords);
            int gradeIndex = structureView.GetStructureGrade(Manager.References);
            int rotationIndex = buttonsType.StructureController.Container.RotationIndex;
            (ECheckBuilding check, IBuilding building, PaymentResult paymentResult) = await BuilderController.TryCompleteBuildingInModel(
                structureView,
                BuilderController.SelectCoords,
                gradeIndex,
                rotationIndex);
            if (check == ECheckBuilding.OK)
            {
                BuilderController.CompleteBuilding(building, structureView, rotationIndex);
                if (BuilderController.BuilderMode)
                {
                    TryRepeatBuild(structureView);
                }
                PlayBuildSound(structureView);
                BuilderController.LocationModel.BuilderModel.BuilderEventsDispatcher.CallBuildingBuilt(building.Description.Id);
                SendBuildLogs(structureView, paymentResult);
            }
            else
            {
                Manager.SoundManager.PlaySound("sounds_interface_main_click");
            }

            return true;
        }

        // PORTED_RVA: 0x4cc25bc
        // PORTED_RVA: 0x4cc366c
        private async IAwaiter<bool> OnMoveButtonClick(BuildButtonsType buttonsType, StructureView structureView)
        {
            CrashlyticsManager.CompleteFurnitureTranslateLog(structureView, BuilderController.SelectCoords);
            int rotationIndex = buttonsType.StructureController.Container.RotationIndex;
            if (BuilderController.CheckTranslateBuildingInModel(structureView, rotationIndex)
                && await BuilderController.TryCompleteBuildingTranslateInModel(structureView, rotationIndex))
            {
                if (BuilderController.BuilderMode)
                {
                    BuilderController.CompleteMoving();
                }
                BuilderController.LocationModel.BuilderModel.BuilderEventsDispatcher.CallBuildingMoved(structureView.Id);
                PlayBuildSound(structureView);
            }
            else
            {
                Manager.SoundManager.PlaySound("sounds_interface_main_click");
            }

            return true;
        }

        // PORTED_RVA: 0x4cc26bc
        private void PlayBuildSound(StructureView structureView)
        {
            if (structureView.BuildSound.Count > 0)
            {
                Manager.SoundManager.PlaySound(structureView.BuildSound[Random.Range(0, structureView.BuildSound.Count)]);
            }
        }

        // PORTED_RVA: 0x4cc276c
        private void SendBuildLogs(StructureView structureView, PaymentResult paymentResult)
        {
            switch (structureView.StructureType)
            {
                case StructureType.Foundation:
                    Manager.AnalyticsManager.BuildingBuildFoundation(structureView, paymentResult);
                    break;
                case StructureType.Wall:
                    Manager.AnalyticsManager.BuildingBuildWall(structureView, paymentResult);
                    break;
                case StructureType.Furniture:
                    Manager.AnalyticsManager.BuildingPlaceFurniture(structureView);
                    break;
                case StructureType.WallDecor:
                    Manager.AnalyticsManager.BuildingBuildWallDecor(structureView);
                    break;
            }
        }

        // PORTED_RVA: 0x4cc281c
        private void TryRepeatBuild(StructureView structureView)
        {
            if (BuilderController.BuilderMode && BuilderController.CheckBuildingPrice(structureView))
            {
                BuilderController.StartBuilding(structureView, false);
            }
        }

        // PORTED_RVA: 0x4cc2870
        public OkBuildButton()
        {
        }
    }
}
