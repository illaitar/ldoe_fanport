// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.PipesWaterFlowBehaviourController
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class PipesWaterFlowBehaviourController : LocationBehaviourControllerBase<PipesWaterFlowBehaviourDescription, SimpleBehaviourContext>
    {
        private BuilderPipesLocationComponent _pipesComponent;
        private BuildingOccupiedCellsLocationComponent _waterSourcesComponent;
        private PipeWaterFlowLocationComponent _pipesWaterFlowComponent;
        private PipesLocationViewComponent _pipesViewComponent;
        private LocationModel _location;

        // PORTED_RVA: 0x5d4e6ac
        public PipesWaterFlowBehaviourController(PipesWaterFlowBehaviourDescription behaviourDescription, SimpleBehaviourContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d4e70c
        protected override void OnInit()
        {
            LocationModelView locationView = BehaviourContext.BattleController.LocationModelView;
            _location = BehaviourContext.BattleController.Location;
            _pipesComponent = BehaviourDescription.GetPipesComponent(_location);
            _waterSourcesComponent = BehaviourDescription.GetWaterSourcesComponent(_location);
            _pipesWaterFlowComponent = BehaviourDescription.GetPipesSourcesComponent(_location);
            _pipesViewComponent = BehaviourDescription.GetPipesViewComponent(locationView);
        }

        // PORTED_RVA: 0x5d4e804
        protected override void OnBehaviourInit()
        {
            _pipesWaterFlowComponent.Init(_location.Description.GridSizeX, _location.Description.GridSizeZ);
            BehaviourDescription.UpdateWaterFlow(_location.Description, _pipesWaterFlowComponent, _pipesComponent, _pipesViewComponent, _waterSourcesComponent);
        }

        // PORTED_RVA: 0x5d4e89c
        protected override void Attach()
        {
            _waterSourcesComponent.OnBuildingAdded += OnAddWaterSource;
            _waterSourcesComponent.OnBuildingRemoved += OnRemoveWaterSource;
            _pipesComponent.StatusChanged += OnPipeChanged;
        }

        // PORTED_RVA: 0x5d4e9e4
        private void OnPipeChanged(int cellIndex, PipeStatus oldstatus, PipeStatus newStatus)
        {
            if (newStatus == PipeStatus.Draft || (oldstatus == PipeStatus.Draft && newStatus == PipeStatus.None))
            {
                return;
            }

            BehaviourDescription.OnPipeChanged(_pipesWaterFlowComponent, cellIndex, newStatus);
            BehaviourDescription.UpdateWaterFlow(_location.Description, _pipesWaterFlowComponent, _pipesComponent, _pipesViewComponent, _waterSourcesComponent);
        }

        // PORTED_RVA: 0x5d4ead0
        private void OnAddWaterSource(IFurnitureBuilding building, IEnumerable<int> cells)
        {
            BehaviourDescription.UpdateWaterFlow(_location.Description, _pipesWaterFlowComponent, _pipesComponent, _pipesViewComponent, _waterSourcesComponent);
        }

        // PORTED_RVA: 0x5d4eb40
        private void OnRemoveWaterSource(IFurnitureBuilding building, IEnumerable<int> cells)
        {
            BehaviourDescription.OnBuildingRemoved(cells, _location.Description, _pipesWaterFlowComponent, _pipesComponent, _pipesViewComponent, _waterSourcesComponent);
        }

        // PORTED_RVA: 0x5d4eba0
        protected override void Detach()
        {
            _waterSourcesComponent.OnBuildingAdded -= OnAddWaterSource;
            _waterSourcesComponent.OnBuildingRemoved -= OnRemoveWaterSource;
            _pipesComponent.StatusChanged -= OnPipeChanged;
        }

        // PORTED_RVA: 0x5d4ece8
        protected override void OnDisposeBehaviour()
        {
            _pipesWaterFlowComponent.Dispose();
        }

        // PORTED_RVA: 0x5d4ed00
        protected override void OnDispose()
        {
            _location = null;
            _pipesViewComponent = null;
            _waterSourcesComponent = null;
            _pipesComponent = null;
            _pipesWaterFlowComponent = null;
        }
    }
}
