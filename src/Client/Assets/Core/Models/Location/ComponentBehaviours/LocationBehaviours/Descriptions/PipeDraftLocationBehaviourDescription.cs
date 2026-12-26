// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.PipeDraftLocationBehaviourDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class PipeDraftLocationBehaviourDescription : LocationBehaviourDescriptionBase
    {
        private readonly string _plumbingComponentId;
        private readonly string _pipeDraftViewComponentId;
        private readonly string _selectedBuilderCellViewComponentId;
        private readonly string _buildPipeButtonsViewComponentId;

        // PORTED_RVA: 0x5d40178
        public PipeDraftLocationBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _plumbingComponentId = descrNode.GetString("cid_plumbing", string.Empty);
            _selectedBuilderCellViewComponentId = descrNode.GetString("vcid_selected_builder_cell", string.Empty);
            _pipeDraftViewComponentId = descrNode.GetString("vcid_pipe_draft", string.Empty);
            _buildPipeButtonsViewComponentId = descrNode.GetString("vcid_build_pipe_buttons", string.Empty);
        }

        // PORTED_RVA: 0x5d402c8
        public override IEnumerable<string> GetComponentIds()
        {
            yield return _plumbingComponentId;
        }

        // PORTED_RVA: 0x5d4037c
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            throw new Exception("Not using dynamic components");
        }

        // PORTED_RVA: 0x5d403c8
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return _selectedBuilderCellViewComponentId;
            yield return _pipeDraftViewComponentId;
            yield return _buildPipeButtonsViewComponentId;
        }

        // PORTED_RVA: 0x5d4047c
        public BuildPipeButtonsLocationViewComponent GetButtonsViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<BuildPipeButtonsLocationViewComponent>(_buildPipeButtonsViewComponentId);
        }

        // PORTED_RVA: 0x5d404d4
        public BuilderPipesLocationComponent GetPipesComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<BuilderPipesLocationComponent>(_plumbingComponentId);
        }

        // PORTED_RVA: 0x5d4052c
        public SelectedBuilderCellLocationViewComponent GetSelectedCellViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<SelectedBuilderCellLocationViewComponent>(_selectedBuilderCellViewComponentId);
        }

        // PORTED_RVA: 0x5d40584
        public PipeDraftLocationViewComponent GetPipeDraftLocationViewComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<PipeDraftLocationViewComponent>(_pipeDraftViewComponentId);
        }

        // PORTED_RVA: 0x5d405dc
        public void OnPipeChanged(int cellIndex, PipeStatus pipeStatus, PipeDraftLocationViewComponent pipeDraft, SelectedBuilderCellLocationViewComponent selectedCellViewComponent)
        {
            bool enable = pipeDraft.Enable && (pipeStatus == PipeStatus.Draft || selectedCellViewComponent.SelectedCell != cellIndex);
            pipeDraft.Enable = enable;
        }

        // PORTED_RVA: 0x5d40628
        private static void CheckClearDraftStatus(BuilderPipesLocationComponent pipesComponent, SelectedBuilderCellLocationViewComponent selectedCell)
        {
            if (selectedCell.IsSelected && pipesComponent.GetPipeStatus(selectedCell.SelectedCell) == PipeStatus.Draft)
            {
                pipesComponent.GetPipeModel(selectedCell.SelectedCell).SetStatus(PipeStatus.None);
            }
        }

        // PORTED_RVA: 0x5d40698
        public void OnSelectedCell(int previousIndex, int curIndex, LocationModel location, BuilderPipesLocationComponent pipes, SelectedBuilderCellLocationViewComponent selectedCell, PipeDraftLocationViewComponent pipeDraftView)
        {
            if (previousIndex != -1 && pipes.GetPipeStatus(previousIndex) == PipeStatus.Draft)
            {
                pipes.ChangePipeStatus(previousIndex, PipeStatus.None);
            }

            if (selectedCell.IsSelected && pipes.GetPipeStatus(curIndex) == PipeStatus.Exist && pipes.GetPipeStatus(previousIndex) == PipeStatus.Exist && selectedCell.IsDraft)
            {
                selectedCell.ClearSelected();
                return;
            }

            if (selectedCell.IsSelected && pipes.GetPipeStatus(curIndex) == PipeStatus.Exist && selectedCell.IsDraft)
            {
                if (previousIndex >= 0)
                {
                    selectedCell.SetSelected(curIndex, previousIndex);
                }
                return;
            }

            if (!selectedCell.IsSelected || !selectedCell.IsDraft)
            {
                CheckClearDraftStatus(pipes, selectedCell);
                pipeDraftView.PipeType = PipeType.None;
                pipeDraftView.Enable = false;
                return;
            }

            pipeDraftView.AvailableState = CalcPipeAvailableState(location, selectedCell);
            pipeDraftView.Position = LBViewHelper.GetCellPosition(location.Description, selectedCell.SelectedCell);
            pipeDraftView.PipeType = LBViewHelper.GetPipeType(location.Description, pipes, selectedCell.SelectedCell);
            pipeDraftView.Enable = true;
            pipes.GetPipeModel(curIndex).SetStatus(PipeStatus.Draft);
        }

        // PORTED_RVA: 0x5d40904
        private ECheckBuilding CalcPipeAvailableState(LocationModel location, SelectedBuilderCellLocationViewComponent selectedCell)
        {
            return selectedCell.Description.IsBlocked(location.Context.Player, selectedCell.SelectedCell)
                ? ECheckBuilding.ERROR_PIPE_IS_BLOCKED
                : ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x5d40984
        public void CloseDraft(PipeDraftLocationViewComponent pipeDraft, SelectedBuilderCellLocationViewComponent selectedCell, BuilderPipesLocationComponent pipesComponent)
        {
            CheckClearDraftStatus(pipesComponent, selectedCell);
            selectedCell.SetDraft(false);
            pipeDraft.Enable = false;
        }
    }
}
