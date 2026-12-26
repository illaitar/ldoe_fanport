// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.SupplyBuildBehaviour
using System;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Builder.Grade;
using Assets.Core.Models.Location;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class SupplyBuildBehaviour : IBuildBehaviour
    {
        // PORTED_RVA: 0x5f340e0
        public void StartBuildingProcess(BattleController battleController, BaseBuilderItemController builderItem, ICategorySubsectionDescription subsectionDescription)
        {
            battleController.BuilderController.CancelMoving();
            battleController.BuilderController.DeselectStructure(true);
            battleController.BuilderController.DestroyDraft();
            if (builderItem == null)
            {
                return;
            }
            if (!builderItem.TryGetBuildingDescription(out IBuildingDescription buildingDescription))
            {
                return;
            }
            SupplyCategorySubsection supplyCategorySubsection = (SupplyCategorySubsection)subsectionDescription;
            SelectedBuilderCellLocationViewComponent selectedViewComponent = battleController.LocationModelView.GetLocationViewComponent<SelectedBuilderCellLocationViewComponent>(supplyCategorySubsection.SupplySelectLocationComponentId);
            selectedViewComponent.ClearSelected();
            if (buildingDescription is IFurnitureBuildingDescription)
            {
                ProceedBuildingDraft(buildingDescription, battleController);
            }
            else
            {
                ProceedSupplyDraft(buildingDescription, supplyCategorySubsection, selectedViewComponent, battleController);
            }
        }

        // PORTED_RVA: 0x5f34268
        private void ProceedBuildingDraft(IBuildingDescription buildingDescription, BattleController battleController)
        {
            if (!BuilderItemUtils.CheckPlayerHasBuilderItem(battleController.Manager, buildingDescription)
                && !BuilderItemUtils.CheckPlayerHasResourcesToBuild(battleController.Manager, buildingDescription))
            {
                return;
            }
            if (!battleController.Manager.References.GradesViews.TryGetValue(buildingDescription.Id, out StructureView structureView))
            {
                battleController.Manager.References.FurnitureViews.TryGetValue(buildingDescription.Id, out structureView);
            }
            battleController.BuilderController.StartBuilding(structureView, true);
        }

        // PORTED_RVA: 0x5f3443c
        private void ProceedSupplyDraft(IBuildingDescription buildingDescription, SupplyCategorySubsection supplyCategorySubsection, SelectedBuilderCellLocationViewComponent selectedViewComponent, BattleController battleController)
        {
            if (!buildingDescription.BuildPrice.Check(battleController.Manager.Player, battleController.Manager.GetNewArgs()))
            {
                return;
            }
            LocationModel location = battleController.Location;
            LocationDescription locationDescription = location.Description;
            BuilderPipesLocationComponent supplyComponent = location.GetLocationComponent<BuilderPipesLocationComponent>(supplyCategorySubsection.SupplyLocationComponentId);
            PipeDraftLocationViewComponent pipeDraftViewComponent = battleController.LocationModelView.GetLocationViewComponent<PipeDraftLocationViewComponent>(supplyCategorySubsection.PipeDraftLocationViewComponentId);
            foreach (int cellIndex in supplyCategorySubsection.PreferredDraftCells)
            {
                if (supplyComponent.GetPipeStatus(cellIndex) == PipeStatus.None
                    && TrySelectDraftCell(cellIndex, buildingDescription, supplyComponent, selectedViewComponent, pipeDraftViewComponent))
                {
                    return;
                }
            }
            int nearCell = LBViewHelper.ScreenPositionToNearCellIndex(battleController.BuilderController, locationDescription, new Vector2(Screen.width / 2f, Screen.height * 0.6f));
            int maxIndent = Math.Max(locationDescription.GridSizeX / 2, locationDescription.GridSizeZ / 2);
            for (int i = 0; i < maxIndent; i++)
            {
                foreach (int cellIndex in LBViewHelper.GetRectIndentCellsEnum(locationDescription, supplyComponent, Math.Max(0, nearCell), PipeStatus.None, i))
                {
                    if (TrySelectDraftCell(cellIndex, buildingDescription, supplyComponent, selectedViewComponent, pipeDraftViewComponent))
                    {
                        return;
                    }
                }
            }
        }

        // PORTED_RVA: 0x5f34c44
        private bool TrySelectDraftCell(int cellIndex, IBuildingDescription buildingDescription, BuilderPipesLocationComponent supplyComponent, SelectedBuilderCellLocationViewComponent selectedViewComponent, PipeDraftLocationViewComponent pipeDraftViewComponent)
        {
            PipeModel pipeModel = supplyComponent.GetPipeModel(cellIndex);
            if (pipeModel == null)
            {
                return false;
            }
            int grade = pipeModel.GradableBuildingDescription.Grades.IndexOf(buildingDescription as IGradeDescription);
            if (grade == -1)
            {
                return false;
            }
            pipeDraftViewComponent.DraftGrade = grade;
            selectedViewComponent.SetDraft(true);
            selectedViewComponent.SetEnabled(true);
            selectedViewComponent.SetSelected(selectedViewComponent.SelectedCell, cellIndex);
            return true;
        }

        // PORTED_RVA: 0x5f34e1c
        public SupplyBuildBehaviour()
        {
        }
    }
}
