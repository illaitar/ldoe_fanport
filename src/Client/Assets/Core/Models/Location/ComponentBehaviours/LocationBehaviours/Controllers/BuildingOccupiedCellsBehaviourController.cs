// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BuildingOccupiedCellsBehaviourController
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class BuildingOccupiedCellsBehaviourController : LocationBehaviourControllerBase<BuildingOccupiedCellsBehaviourDescription, SimpleBehaviourContext>
    {
        private BuildingOccupiedCellsLocationComponent _waterSourcesComponent;
        private IBuilderModel _builderModel;
        private LocationModel _location;

        // PORTED_RVA: 0x5d4d398
        public BuildingOccupiedCellsBehaviourController(BuildingOccupiedCellsBehaviourDescription behaviourDescription, SimpleBehaviourContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d4d3f8
        protected override void OnInit()
        {
            _location = BehaviourContext.BattleController.Location;
            _builderModel = _location.BuilderModel;
            _waterSourcesComponent = BehaviourDescription.GetOccupiedCellsComponent(_location);
            _waterSourcesComponent.Init();
        }

        // PORTED_RVA: 0x5d4d4ac
        protected override void OnBehaviourInit()
        {
            BehaviourDescription.FillByExistedBuildings(_location, _waterSourcesComponent);
        }

        // PORTED_RVA: 0x5d4d4f8
        protected override void Attach()
        {
            _builderModel.OnAddFurnitureBuilding += OnAddFurniture;
            _builderModel.OnRemoveFurnitureBuilding += OnRemoveFurniture;
            _builderModel.OnTranslateFurnitureBuilding += OnTranslateFurniture;
        }

        // PORTED_RVA: 0x5d4d738
        private void OnRemoveFurniture(IFurnitureBuilding furniture)
        {
            BehaviourDescription.OnRemoveFurniture(_waterSourcesComponent, furniture);
        }

        // PORTED_RVA: 0x5d4d788
        private void OnAddFurniture(IFurnitureBuilding building)
        {
            BehaviourDescription.OnAddFurniture(_location.Description, _waterSourcesComponent, building);
        }

        // PORTED_RVA: 0x5d4d7e4
        private void OnTranslateFurniture(IFurnitureBuilding furniture, int oldX, int oldY, int newX, int newY)
        {
            BehaviourDescription.OnRemoveFurniture(_waterSourcesComponent, furniture);
            BehaviourDescription.OnAddFurniture(_location.Description, _waterSourcesComponent, furniture);
        }

        // PORTED_RVA: 0x5d4d854
        protected override void Detach()
        {
            _builderModel.OnAddFurnitureBuilding -= OnAddFurniture;
            _builderModel.OnRemoveFurnitureBuilding -= OnRemoveFurniture;
            _builderModel.OnTranslateFurnitureBuilding -= OnTranslateFurniture;
        }

        // PORTED_RVA: 0x5d4da94
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d4da98
        protected override void OnDispose()
        {
            _waterSourcesComponent.Dispose();
            _waterSourcesComponent = null;
            _location = null;
            _builderModel = null;
        }
    }
}
