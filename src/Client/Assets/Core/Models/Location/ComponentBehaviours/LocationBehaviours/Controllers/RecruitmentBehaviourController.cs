// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.RecruitmentBehaviourController
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Client.Models.References;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class RecruitmentBehaviourController : LocationBehaviourControllerBase<RecruitmentBehaviourDescription, SimpleBehaviourContext>
    {
        private SettlersLocationComponent _settlersComponent;
        private SettlersWorkersLocationComponent _workersComponent;
        private WorkerBuildingsLocationComponent _workerBuildingsComponent;
        private RecruitmentLocationViewComponent _recruitmentLocationViewComponent;
        private References _references;
        private IBuilderModel _builderModel;

        // PORTED_RVA: 0x5d50048
        public RecruitmentBehaviourController(RecruitmentBehaviourDescription behaviourDescription, SimpleBehaviourContext behaviourContext)
            : base(behaviourDescription, behaviourContext)
        {
        }

        // PORTED_RVA: 0x5d500a8
        protected override void OnInit()
        {
            _references = BehaviourContext.BattleController.Manager.References;
            _builderModel = BehaviourContext.BattleController.Location.BuilderModel;
            _settlersComponent = BehaviourDescription.GetSettlersComponent(BehaviourContext.BattleController.Location);
            _workersComponent = BehaviourDescription.GetSettlersWorkersLocationComponent(BehaviourContext.BattleController.Location);
            _workerBuildingsComponent = BehaviourDescription.GetWorkerBuildingsLocationComponent(BehaviourContext.BattleController.Location);
            _recruitmentLocationViewComponent = BehaviourDescription.GetRecruitmentLocationViewComponent(BehaviourContext.BattleController.LocationModelView);
        }

        // PORTED_RVA: 0x5d501d4
        protected override void OnBehaviourInit()
        {
            BehaviourDescription.FillRecruitmentViewComponent(BehaviourContext.BattleController.Location, _settlersComponent, _workerBuildingsComponent, _recruitmentLocationViewComponent);
        }

        // PORTED_RVA: 0x5d50240
        protected override void Attach()
        {
            _settlersComponent.SettlerAdded += OnSettlerAdded;
            _settlersComponent.SettlerRemoved += OnSettlerRemoved;
            _builderModel.OnAddFurnitureBuilding += OnAddFurniture;
            _builderModel.OnRemoveFurnitureBuilding += OnRemoveFurniture;
            _recruitmentLocationViewComponent.RecruitAdded += OnRecruitAdded;
        }

        // PORTED_RVA: 0x5d504d4
        private void OnRemoveFurniture(IFurnitureBuilding building)
        {
            BehaviourDescription.OnRemoveFurniture(_references, _recruitmentLocationViewComponent, building);
        }

        // PORTED_RVA: 0x5d50524
        private void OnAddFurniture(IFurnitureBuilding building)
        {
            BehaviourDescription.OnAddFurniture(_references, _recruitmentLocationViewComponent, building);
        }

        // PORTED_RVA: 0x5d50574
        private void OnSettlerRemoved(SettlersItem settler)
        {
            BehaviourDescription.OnSettlerRemoved(_recruitmentLocationViewComponent, settler);
        }

        // PORTED_RVA: 0x5d505cc
        private void OnSettlerAdded(SettlersItem settler)
        {
            BehaviourDescription.OnSettlerAdded(_recruitmentLocationViewComponent, settler);
        }

        // PORTED_RVA: 0x5d50624
        private void OnRecruitAdded()
        {
            BehaviourDescription.DistributeAllRecruits(_references, _recruitmentLocationViewComponent, _workersComponent);
        }

        // PORTED_RVA: 0x5d50670
        protected override void Detach()
        {
            _settlersComponent.SettlerAdded -= OnSettlerAdded;
            _settlersComponent.SettlerRemoved -= OnSettlerRemoved;
            _builderModel.OnAddFurnitureBuilding -= OnAddFurniture;
            _builderModel.OnRemoveFurnitureBuilding -= OnRemoveFurniture;
            _recruitmentLocationViewComponent.RecruitAdded -= OnRecruitAdded;
        }

        // PORTED_RVA: 0x5d50904
        protected override void OnDisposeBehaviour()
        {
            BehaviourDescription.DisposeRecruits(_recruitmentLocationViewComponent);
        }

        // PORTED_RVA: 0x5d50954
        protected override void OnDispose()
        {
            _references = null;
            _builderModel = null;
            _settlersComponent = null;
            _workersComponent = null;
            _workerBuildingsComponent = null;
            _recruitmentLocationViewComponent = null;
        }
    }
}
