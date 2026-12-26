// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.BuildPipeButtonsBehaviourViewDescription
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;
using Assets.Core.Manager;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions
{
    public class BuildPipeButtonsBehaviourViewDescription : LocationBehaviourViewDescriptionBase
    {
        private readonly string _buildPipeButtonsComponentId;
        private readonly string _buildPipeButtonsContainer;
        private readonly string _pipeDraftComponentId;
        private readonly string _pipesComponentId;
        private readonly string _selectedCellComponentId;
        private readonly Vector3 _anchorPosition;

        // PORTED_RVA: 0x5d1f1a0
        public string DeletionIncompleteTerm { get; }

        // PORTED_RVA: 0x5d1f1a8
        public BuildPipeButtonsBehaviourViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _buildPipeButtonsComponentId = descrNode.GetString("vcid_build_pipe_buttons", string.Empty);
            _pipeDraftComponentId = descrNode.GetString("vcid_pipe_draft", string.Empty);
            _pipesComponentId = descrNode.GetString("vcid_pipes", string.Empty);
            _selectedCellComponentId = descrNode.GetString("vcid_selected_builder_cell", string.Empty);
            _buildPipeButtonsContainer = descrNode.GetString("prefab", string.Empty);
            _anchorPosition = descrNode.GetVector3("anchor_position", default(Vector3));
            DeletionIncompleteTerm = descrNode.GetString("deletion_incomplete_term", "ui_destroy_build_button_block");
        }

        // PORTED_RVA: 0x5d1f3c8
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x5d1f3cc
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return _buildPipeButtonsComponentId;
            yield return _pipeDraftComponentId;
            yield return _pipesComponentId;
            yield return _selectedCellComponentId;
        }

        // PORTED_RVA: 0x5d1f480
        public SelectedBuilderCellLocationViewComponent GetSelectedCellComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<SelectedBuilderCellLocationViewComponent>(_selectedCellComponentId);
        }

        // PORTED_RVA: 0x5d1f4d8
        public BuildPipeButtonsLocationViewComponent GetButtonsComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<BuildPipeButtonsLocationViewComponent>(_buildPipeButtonsComponentId);
        }

        // PORTED_RVA: 0x5d1f530
        public PipesLocationViewComponent GetPipesComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<PipesLocationViewComponent>(_pipesComponentId);
        }

        // PORTED_RVA: 0x5d1f588
        public PipeDraftLocationViewComponent GetPipeDraftComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<PipeDraftLocationViewComponent>(_pipeDraftComponentId);
        }

        // PORTED_RVA: 0x5d1f5e0
        public BuildPipeButtonsContainer CreateButtonsContainer(BattleController battle)
        {
            BuildPipeButtonsContainer prefab = battle.Manager.LoadManager.GetLoader(LoaderType.Builder)
                .Get<GameObject>(_buildPipeButtonsContainer)
                .GetComponent<BuildPipeButtonsContainer>();
            BuildPipeButtonsContainer instance = Object.Instantiate(prefab, battle.BattleUiController.Container.MainCanvas.transform, false);
            instance.RectTransform.SetPivotAndAnchors(Vector2.one * 0.5f);
            instance.RectTransform.anchoredPosition = _anchorPosition;
            instance.RectTransform.SetSiblingIndex(1);
            instance.FollowPoint.Init(battle.BattleUiController.MainCanvas, battle.BattleUiController.Container.MainCamera);
            instance.Tooltip.Init();
            return instance;
        }

        // PORTED_RVA: 0x5d1f7c8
        public void CloseButtonClicked(BuildPipeButtonsLocationViewComponent buttonsViewComponent, BuildPipeButtonsContainer buttonsContainer)
        {
            buttonsViewComponent.CloseButtonClicked();
            buttonsContainer.SetEnable(false);
            buttonsContainer.Tooltip.Hide();
        }

        // PORTED_RVA: 0x5d1f80c
        public void RepairPipeButtonClicked(BuildPipeButtonsLocationViewComponent buttonsViewComponent)
        {
            buttonsViewComponent.RepairPipeButtonClicked();
        }

        // PORTED_RVA: 0x5d1f824
        public void DeletePipeButtonClicked(BuildPipeButtonsLocationViewComponent buttonsViewComponent)
        {
            buttonsViewComponent.DeletePipeButtonClicked();
        }

        // PORTED_RVA: 0x5d1f83c
        public void BuildPipeButtonClicked(BuildPipeButtonsLocationViewComponent buttonsViewComponent)
        {
            buttonsViewComponent.BuildPipeButtonClicked();
        }

        // PORTED_RVA: 0x5d1f854
        public void CloseButtonChanged(BuildPipeButtonsContainer buttonsContainer, BuildPipeButtonsLocationViewComponent buttonsViewComponent)
        {
            buttonsContainer.CloseButtonGo.SetSafeActive(buttonsViewComponent.CloseButtonEnabled);
        }

        // PORTED_RVA: 0x5d1f878
        public void BuildPipeButtonChanged(BuildPipeButtonsContainer buttonsContainer, BuildPipeButtonsLocationViewComponent buttonsViewComponent)
        {
            buttonsContainer.BuildButtonGo.SetSafeActive(buttonsViewComponent.BuildPipeButtonEnabled);
        }

        // PORTED_RVA: 0x5d1f89c
        public void RepairButtonChanged(BuildPipeButtonsContainer buttonsContainer, BuildPipeButtonsLocationViewComponent buttonsViewComponent)
        {
            buttonsContainer.RepairButtonGo.SetSafeActive(buttonsViewComponent.RepairPipeButtonEnabled);
        }

        // PORTED_RVA: 0x5d1f8c0
        public void DeleteButtonChanged(BuildPipeButtonsContainer buttonsContainer, BuildPipeButtonsLocationViewComponent buttonsViewComponent)
        {
            buttonsContainer.DeleteButtonGo.SetSafeActive(buttonsViewComponent.DeletePipeButtonEnabled);
        }

        // PORTED_RVA: 0x5d1f8e4
        public void ChangeButtons(PipesLocationViewComponent viewComponent, SelectedBuilderCellLocationViewComponent selectedCell, PipeDraftLocationViewComponent pipeDraft, BuildPipeButtonsContainer buttonsContainer)
        {
            if (viewComponent.Enable && selectedCell.IsSelected && viewComponent.GetPipeType(selectedCell.SelectedCell) != PipeType.None && !pipeDraft.Enable && !selectedCell.IsDraft)
            {
                buttonsContainer.SetEnable(true);
                buttonsContainer.DrawEditPipe();
                return;
            }
            buttonsContainer.SetEnable(pipeDraft.Enable && pipeDraft.IsAvailable);
            if (pipeDraft.Enable)
            {
                buttonsContainer.DrawBuildNewPipe();
            }
        }

        // PORTED_RVA: 0x5d1fa00
        public void ChangeFollowPosition(BuilderController builderController, PipesLocationViewComponent viewComponent, SelectedBuilderCellLocationViewComponent selectedCell, PipeDraftLocationViewComponent pipeDraft, BuildPipeButtonsContainer buttonsContainer)
        {
            if (viewComponent.Enable && selectedCell.IsSelected && viewComponent.GetPipeType(selectedCell.SelectedCell) != PipeType.None)
            {
                if (pipeDraft.Enable)
                {
                    if (selectedCell.IsSelected)
                    {
                        builderController.SetFollowPosition(pipeDraft.Position);
                        buttonsContainer.FollowPoint.Follow(pipeDraft.Position);
                        return;
                    }
                }
                else if (!selectedCell.IsDraft)
                {
                    Vector3 cellPosition = LBViewHelper.GetCellPosition(builderController.LocationModel.Description, selectedCell.SelectedCell);
                    builderController.SetFollowPosition(cellPosition);
                    buttonsContainer.FollowPoint.Follow(cellPosition);
                    return;
                }
            }
            else if (pipeDraft.Enable && selectedCell.IsSelected)
            {
                builderController.SetFollowPosition(pipeDraft.Position);
                buttonsContainer.FollowPoint.Follow(pipeDraft.Position);
                return;
            }
            buttonsContainer.FollowPoint.Stop();
        }

        // PORTED_RVA: 0x5d1fbb4
        public void ShowTooltip(BuildPipeButtonsContainer buttonsContainer, string notifyText)
        {
            if (!string.IsNullOrEmpty(notifyText))
            {
                buttonsContainer.Tooltip.Show(notifyText);
            }
            else
            {
                buttonsContainer.Tooltip.Hide();
            }
        }

        // PORTED_RVA: 0x5d1fc14
        public void HideTooltip(BuildPipeButtonsContainer buttonsContainer)
        {
            buttonsContainer.Tooltip.Hide();
        }

        // PORTED_RVA: 0x5d1fc34
        public BuildPipeButtonsContainer DisposeButtonsContainer(BuildPipeButtonsContainer buttonsContainer)
        {
            buttonsContainer.FollowPoint.Dispose();
            buttonsContainer.Tooltip.Dispose();
            Object.Destroy(buttonsContainer.gameObject);
            return null;
        }
    }
}
