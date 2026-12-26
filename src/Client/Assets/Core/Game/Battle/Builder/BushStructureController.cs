// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BushStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BushStructureController : global::Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase
    {
        private global::Assets.Core.Game.Battle.Builder.BushStructureContainer _bushStructureContainer;
        private global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.BuilderPipesLocationComponent _bushesLocationComponent;
        private global::Assets.Core.Game.Battle.Builder.BushBuilderRotationController _rotationController;
        private int _lastDraftCellIndex;

        // PORTED_RVA: 0x4c1eef8
        protected override void OnInit()
        {
            _bushStructureContainer = (global::Assets.Core.Game.Battle.Builder.BushStructureContainer)Container;
            _rotationController = (global::Assets.Core.Game.Battle.Builder.BushBuilderRotationController)_bushStructureContainer.RotatorController;
            if (BattleController.Manager.References.BuilderFurnitures[GetCurrentStructureView().BaseStucture] is global::Assets.Core.Models.Builder.Building.BushBuildingDescription bushDescription)
            {
                _bushesLocationComponent = BuilderController.LocationModel.GetLocationComponent<global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.BuilderPipesLocationComponent>(bushDescription.BushComponentId);
            }

            _lastDraftCellIndex = global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.LBViewHelper.GetCellIndex(BattleController.Location.Description, Container.Transform.position);
        }

        // PORTED_RVA: 0x4c1f1b4
        protected override void OnAttach()
        {
            _lastDraftCellIndex = global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.LBViewHelper.GetCellIndex(BattleController.Location.Description, Container.Transform.position);
        }

        // PORTED_RVA: 0x4c1f26c
        protected override void OnSetPosition(global::UnityEngine.Vector3 position)
        {
            PlaceBushOnPosition(position);
        }

        // PORTED_RVA: 0x4c1f270
        private void PlaceBushOnPosition(global::UnityEngine.Vector3 position)
        {
            int cellIndex = global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.LBViewHelper.GetCellIndex(BattleController.Location.Description, position);
            _bushesLocationComponent.ChangePipeStatus(cellIndex, global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.PipeStatus.Exist);
            UpdateViewByIndex(cellIndex);
            UpdateNearBushesView(cellIndex);
        }

        // PORTED_RVA: 0x4c1f8bc
        protected override void OnSetDraftPosition(global::UnityEngine.Vector3 position)
        {
            UpdateNearBushesView(_lastDraftCellIndex);
            int cellIndex = global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.LBViewHelper.GetCellIndex(BattleController.Location.Description, position);
            UpdateViewByIndex(cellIndex);
            _bushesLocationComponent.ChangePipeStatus(cellIndex, global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.PipeStatus.Exist);
            UpdateNearBushesView(cellIndex);
            _bushesLocationComponent.ChangePipeStatus(cellIndex, global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.PipeStatus.None);
            _lastDraftCellIndex = cellIndex;
        }

        // PORTED_RVA: 0x4c1f340
        private void UpdateViewByIndex(int cellIndex)
        {
            global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.PipeType pipeType = global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.LBViewHelper.GetPipeType(BattleController.Location.Description, _bushesLocationComponent, cellIndex);
            global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers.PipeSettings pipeSettings = _bushStructureContainer.BushTypes.GetPipeSettings(pipeType);
            _bushStructureContainer.MeshRenderer.enabled = pipeType != global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.PipeType.None;
            _bushStructureContainer.MeshFilter.mesh = pipeSettings.Mesh;
            _rotationController.SetRotationBySettings(pipeSettings);
            OnPipeTypeApplied(pipeType);
        }

        // PORTED_RVA: 0x4c1f9b4
        protected virtual void OnPipeTypeApplied(global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models.PipeType pipeType)
        {
        }

        // PORTED_RVA: 0x4c1f4c4
        private void UpdateNearBushesView(int cellIndex)
        {
            foreach (int nearCellIndex in global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.LBViewHelper.GetNearCellsEnum(BattleController.Location.Description, _bushesLocationComponent, cellIndex, global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.PipeStatus.Exist))
            {
                global::UnityEngine.Vector3 cellPos = global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.LBViewHelper.GetCellPosition(BattleController.Location.Description, nearCellIndex);
                global::Assets.Core.Game.Battle.Builder.BuilderCellCoords coords = global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.LBViewHelper.GetPipeGridCellCoords(BattleController.Location.Description, cellPos);
                if (BuilderController.BuilderGridFurniture.GetBuilderStructure(coords) is global::Assets.Core.Game.Battle.Builder.BushStructureController bushController)
                {
                    bushController.UpdateViewByIndex(nearCellIndex);
                }
            }
        }

        // PORTED_RVA: 0x4c1f9b8
        protected override void OnDestroyGameObject()
        {
            UpdateNearBushesView(_lastDraftCellIndex);
            if (Building == null)
            {
                return;
            }

            if (BuilderController.LocationModel.BuilderModel.Furnitures.ContainsBuilding(Building))
            {
                PlaceBushOnPosition(Container.Transform.position);
            }
            else
            {
                int cellIndex = global::Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.LBViewHelper.GetCellIndex(BattleController.Location.Description, Container.Transform.position);
                _bushesLocationComponent.ChangePipeStatus(cellIndex, global::Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.PipeStatus.None);
                UpdateNearBushesView(cellIndex);
            }
        }

        // PORTED_RVA: 0x4c1fbf4
        public BushStructureController()
        {
        }
    }
}
