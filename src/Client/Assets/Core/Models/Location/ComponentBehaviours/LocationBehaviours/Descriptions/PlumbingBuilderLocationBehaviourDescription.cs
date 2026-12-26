// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.PlumbingBuilderLocationBehaviourDescription
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.BuilderUI;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Models.Builder.Building.ServerIntegration;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class PlumbingBuilderLocationBehaviourDescription : LocationBehaviourDescriptionBase
    {
        private const string DeleteStr = "ui_delete_dialog_question";
        private readonly string _supplyViewId;
        private readonly string _plumbingComponentId;
        private readonly string _selectedBuilderCellViewComponentId;
        private readonly string _builderSelectorViewComponentId;
        private readonly string _pipesViewComponentId;
        private readonly string _buildButtonsViewComponentId;
        private readonly string _pipeDraftViewComponentId;
        private readonly string _builderModeViewComponentId;

        // PORTED_RVA: 0x5d42284
        public PlumbingBuilderLocationBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _supplyViewId = descrNode.GetString("supply_view_state_id", string.Empty);
            _plumbingComponentId = descrNode.GetString("cid_plumbing", string.Empty);
            _selectedBuilderCellViewComponentId = descrNode.GetString("vcid_selected_builder_cell", string.Empty);
            _builderSelectorViewComponentId = descrNode.GetString("vcid_builder_selector", string.Empty);
            _pipesViewComponentId = descrNode.GetString("vcid_pipes", string.Empty);
            _buildButtonsViewComponentId = descrNode.GetString("vcid_build_pipe_buttons", string.Empty);
            _pipeDraftViewComponentId = descrNode.GetString("vcid_pipe_draft", string.Empty);
            _builderModeViewComponentId = descrNode.GetString("vcid_builder_mode", string.Empty);
        }

        // PORTED_RVA: 0x5d424bc
        public override IEnumerable<string> GetComponentIds()
        {
            yield return _plumbingComponentId;
        }

        // PORTED_RVA: 0x5d42570
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            throw new Exception("Not using dynamic components");
        }

        // PORTED_RVA: 0x5d425bc
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return _builderModeViewComponentId;
            yield return _selectedBuilderCellViewComponentId;
            yield return _builderSelectorViewComponentId;
            yield return _pipesViewComponentId;
            yield return _buildButtonsViewComponentId;
            yield return _pipeDraftViewComponentId;
        }

        // PORTED_RVA: 0x5d42670
        public BuilderModeLocationComponentView GetBuilderModeLocationComponentView(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<BuilderModeLocationComponentView>(_builderModeViewComponentId);
        }

        // PORTED_RVA: 0x5d426c8
        public PipeDraftLocationViewComponent GetPipeDraftViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<PipeDraftLocationViewComponent>(_pipeDraftViewComponentId);
        }

        // PORTED_RVA: 0x5d42720
        public BuildPipeButtonsLocationViewComponent GetPipeButtonsViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<BuildPipeButtonsLocationViewComponent>(_buildButtonsViewComponentId);
        }

        // PORTED_RVA: 0x5d42778
        public SelectedBuilderCellLocationViewComponent GetSelectedCellViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<SelectedBuilderCellLocationViewComponent>(_selectedBuilderCellViewComponentId);
        }

        // PORTED_RVA: 0x5d427d0
        public void FillPipesView(LocationModel location, BuilderPipesLocationComponent pipesComponent, PipesLocationViewComponent pipesViewComponent)
        {
            pipesViewComponent.InitPipesArray(pipesComponent, location.Description.GridSizeX * location.Description.GridSizeZ);
            LocationDescription locationDescription = location.Description;
            for (int i = 0; i < pipesComponent.Count; i++)
            {
                PipeStatus pipeStatus = pipesComponent.GetPipeStatus(i);
                if (pipeStatus != PipeStatus.None)
                {
                    pipesViewComponent.SetPipeType(i, LBViewHelper.GetPipeType(locationDescription, pipesComponent, i));
                    if (pipeStatus == PipeStatus.Broken)
                    {
                        pipesViewComponent.SetPipeBroken(i, true);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d42904
        public void SupplyModeChanged(PipesLocationViewComponent pipesViewComponent, BuilderPipesLocationComponent pipesComponent, BuilderModeLocationComponentView builderModeViewComponent, SelectedBuilderCellLocationViewComponent selectedCell, PipeSelectorLocationViewComponent selector)
        {
            selectedCell.SetEnabled(builderModeViewComponent.SupplyViewState == _supplyViewId.GetSupplyViewState());
            pipesViewComponent.Enable = builderModeViewComponent.SupplyViewState == _supplyViewId.GetSupplyViewState();
            if (selectedCell.IsSelected)
            {
                pipesViewComponent.SetPipeSelected(selectedCell.SelectedCell, false);
            }

            if (builderModeViewComponent.SupplyViewState != _supplyViewId.GetSupplyViewState())
            {
                if (selectedCell.IsSelected && pipesComponent.GetPipeStatus(selectedCell.SelectedCell) == PipeStatus.Draft)
                {
                    pipesComponent.ChangePipeStatus(selectedCell.SelectedCell, PipeStatus.None);
                }
                selectedCell.ClearSelected();
                selector.Enable = false;
            }
        }

        // PORTED_RVA: 0x5d42aa4
        public BuilderPipesLocationComponent GetPipesComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<BuilderPipesLocationComponent>(_plumbingComponentId);
        }

        // PORTED_RVA: 0x5d42afc
        public PipeSelectorLocationViewComponent GetSelectorViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<PipeSelectorLocationViewComponent>(_builderSelectorViewComponentId);
        }

        // PORTED_RVA: 0x5d42b54
        public PipesLocationViewComponent GetPipesViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<PipesLocationViewComponent>(_pipesViewComponentId);
        }

        // PORTED_RVA: 0x5d42bac
        public async IAwaiter<bool> DeletePipe(LocationModel location, BattleController battleController, BuilderPipesLocationComponent pipesComponent, PipesLocationViewComponent pipesViewComponent, SelectedBuilderCellLocationViewComponent selectedCell)
        {
            if (!selectedCell.IsSelected)
            {
                return false;
            }

            PipeModel pipeModel = pipesComponent.GetPipeModel(selectedCell.SelectedCell);
            Awaiter<bool> deletionAwaiter = new Awaiter<bool>();
            if (pipeModel == null)
            {
                return false;
            }

            if (!pipeModel.Description.RemoveRequirement.Check(location.Context.Player, location.Context.Arguments))
            {
                return false;
            }

            ConfirmDeleteDialog dialog = location.Context.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDeleteDialog>("confirm_delete");
            BuilderUiController builderUiController = battleController.BattleUiController.Container.BuilderUiController;
            dialog.AddOnClose(isDel => ConfirmDelete(location, pipesComponent, pipesViewComponent, selectedCell, pipeModel, isDel, deletionAwaiter));
            string deleteTerm = builderUiController.SelectedTab.Item != null && !string.IsNullOrEmpty(builderUiController.SelectedTab.Item.Description.DeleteLabel)
                ? builderUiController.SelectedTab.Item.Description.DeleteLabel
                : DeleteStr;
            dialog.Setup(deleteTerm);
            dialog.Show();
            return await deletionAwaiter;
        }

        // PORTED_RVA: 0x5d42cf8
        private async void ConfirmDelete(LocationModel location, BuilderPipesLocationComponent pipesComponent, PipesLocationViewComponent pipesViewComponent, SelectedBuilderCellLocationViewComponent selectedCell, PipeModel pipeModel, bool delete, Awaiter<bool> deletionAwaiter)
        {
            if (!delete)
            {
                deletionAwaiter.Complete(false);
                return;
            }

            var (result, _) = await pipeModel.Description.ServerBuildingAdapter.RemoveOnServer(
                location.Context,
                ServerBuildCommandContext.GetRemoveBuildingContext(pipeModel.GradableBuildingDescription.Id, pipeModel.Index.ToString(), pipeModel.Index, 0));
            if (result.IsLeft)
            {
                deletionAwaiter.Complete(false);
                return;
            }

            pipeModel.Description.RemoveReward.Award(location.Context.Player, location.Context.Arguments);
            pipesComponent.ChangePipeStatus(selectedCell.SelectedCell, PipeStatus.None);
            pipesViewComponent.DeletePipe(selectedCell.SelectedCell);
            UpdateAllPipesView(location, pipesComponent, pipesViewComponent);
            if (!TrySelectNextCell(location, selectedCell, pipesComponent, PipeStatus.Broken) &&
                !TrySelectNextCell(location, selectedCell, pipesComponent, PipeStatus.Exist))
            {
                pipesViewComponent.SetPipeSelected(selectedCell.SelectedCell, false);
                selectedCell.ClearSelected();
            }
            deletionAwaiter.Complete(true);
        }

        // PORTED_RVA: 0x5d42e48
        public async void BuildPipe(LocationModel location, SelectedBuilderCellLocationViewComponent selectedCell, BuilderPipesLocationComponent pipesComponent, PipesLocationViewComponent pipesViewComponent, PipeDraftLocationViewComponent draft)
        {
            if (!draft.Enable)
            {
                return;
            }

            PipeModel pipeModel = pipesComponent.GetPipeModel(selectedCell.SelectedCell);
            if (pipeModel == null)
            {
                return;
            }

            var (result, _) = await pipeModel.Description.ServerBuildingAdapter.BuildOnServer(
                location.Context,
                ServerBuildCommandContext.GetBuildBuildingContext(pipeModel.GradableBuildingDescription.Id, pipeModel.Index, 0, 0, 0));
            if (result.IsLeft)
            {
                return;
            }

            pipesComponent.BuildPipe(pipeModel.Index, draft.DraftGrade, false);
            pipesViewComponent.SetPipeType(pipeModel.Index, LBViewHelper.GetPipeType(location.Description, pipesComponent, pipeModel.Index));
            pipesViewComponent.SetPipeGrade(pipeModel.Index, pipeModel.GradeIndex);
            UpdateAllPipesView(location, pipesComponent, pipesViewComponent);
            if (!pipeModel.CurrentGradeDescription.BuildPrice.Check(location.Context.Player, location.Context.Arguments, 1) ||
                !TrySelectNextCell(location, selectedCell, pipesComponent, PipeStatus.None))
            {
                selectedCell.SetDraft(false);
                draft.Enable = false;
                pipesViewComponent.SetPipeSelected(selectedCell.SelectedCell, false);
                selectedCell.ClearSelected();
            }

            SendAnalytics(location.Context, pipeModel);
        }

        // PORTED_RVA: 0x5d42f70
        private void SendAnalytics(IEntityContext context, PipeModel pipe)
        {
            if (context.References.GradesViews.TryGetValue(pipe.CurrentGradeDescription.Id, out StructureView structureView))
            {
                context.AnalyticsManager.BuildingBuildPipe(structureView);
            }
        }

        // PORTED_RVA: 0x5d4314c
        private bool TrySelectNextCell(LocationModel location, SelectedBuilderCellLocationViewComponent selectedCellViewComponent, BuilderPipesLocationComponent pipesComponent, PipeStatus status)
        {
            int cellIndex = selectedCellViewComponent.IsSelected ? selectedCellViewComponent.SelectedCell : 0;
            foreach (int nearCell in LBViewHelper.GetNearCellsEnum(location.Description, pipesComponent, cellIndex, status))
            {
                if (!selectedCellViewComponent.Description.IsBlocked(location.Context.Player, nearCell))
                {
                    selectedCellViewComponent.SetSelected(selectedCellViewComponent.SelectedCell, nearCell);
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5d434d8
        private static void UpdateAllPipesView(LocationModel location, BuilderPipesLocationComponent pipesComponent, PipesLocationViewComponent pipesViewComponent)
        {
            foreach (int existIndex in pipesComponent.ExistIndexes)
            {
                pipesViewComponent.SetPipeType(existIndex, LBViewHelper.GetPipeType(location.Description, pipesComponent, existIndex));
            }
        }

        // PORTED_RVA: 0x5d43804
        public void UpdatePipeStatus(PipeStatus oldstatus, PipeStatus newstatus, LocationModel location, BuilderPipesLocationComponent pipesComponent, PipesLocationViewComponent viewComponent)
        {
            if (oldstatus == PipeStatus.Draft || newstatus == PipeStatus.Draft)
            {
                UpdateAllPipesView(location, pipesComponent, viewComponent);
            }
        }

        // PORTED_RVA: 0x5d43830
        public void ChangeSelection(int previousValue, int curValue, BuilderPipesLocationComponent pipesComponent, SelectedBuilderCellLocationViewComponent selectedCell, PipeSelectorLocationViewComponent selectorView, PipesLocationViewComponent viewComponent)
        {
            if (!viewComponent.Enable || selectedCell.IsDraft)
            {
                return;
            }

            if (previousValue != -1)
            {
                viewComponent.SetPipeSelected(previousValue, false);
            }

            if (selectedCell.IsSelected && pipesComponent.GetPipeStatus(curValue) == PipeStatus.Exist)
            {
                selectorView.CellIndex = curValue;
                selectorView.Enable = true;
                viewComponent.SetPipeSelected(curValue, true);
                return;
            }

            selectorView.Enable = false;
        }

        // PORTED_RVA: 0x5d43928
        public void CloseDraft(PipeSelectorLocationViewComponent selectorView, SelectedBuilderCellLocationViewComponent selected)
        {
            selected.ClearSelected();
            selectorView.Enable = false;
        }
    }
}
