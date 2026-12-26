// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.WorkersManagerBehaviourController
using System.Collections.Generic;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.Context;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class WorkersManagerBehaviourController : LocationBehaviourControllerBase<WorkersManagerBehaviourDescription, SimpleBehaviourContext>
    {
        private SettlersLocationComponent _settlersComponent;
        private SettlersWorkersLocationComponent _workersComponent;
        private IDictionary<Worker, List<ILocationBehaviourController>> _behaviours;

        // PORTED_RVA: 0x5d52258
        public WorkersManagerBehaviourController(WorkersManagerBehaviourDescription behaviourDescription, SimpleBehaviourContext behaviourContext)
            : base(behaviourDescription, behaviourContext)
        {
        }

        // PORTED_RVA: 0x5d522b8
        protected override void OnInit()
        {
            _settlersComponent = BehaviourDescription.GetSettlersComponent(BehaviourContext.BattleController.Location);
            _workersComponent = BehaviourDescription.GetSettlersWorkersLocationComponent(BehaviourContext.BattleController.Location);
            _behaviours = new Dictionary<Worker, List<ILocationBehaviourController>>();
        }

        // PORTED_RVA: 0x5d523ac
        protected override void OnBehaviourInit()
        {
            BehaviourDescription.FillExistedJobBehaviours(BehaviourContext, _workersComponent, _behaviours);
        }

        // PORTED_RVA: 0x5d52404
        protected override void Attach()
        {
            _workersComponent.WorkerAdded += OnWorkerAdded;
            _workersComponent.WorkerRemoved += OnWorkerRemoved;
        }

        // PORTED_RVA: 0x5d524dc
        private void OnWorkerAdded(Worker worker)
        {
            BehaviourDescription.OnWorkerAdded(BehaviourContext, worker, _behaviours);
        }

        // PORTED_RVA: 0x5d5253c
        private void OnWorkerRemoved(Worker worker)
        {
            BehaviourDescription.OnWorkerRemoved(BehaviourContext, worker, _behaviours);
        }

        // PORTED_RVA: 0x5d5259c
        protected override void Detach()
        {
            _workersComponent.WorkerAdded -= OnWorkerAdded;
            _workersComponent.WorkerRemoved -= OnWorkerRemoved;
        }

        // PORTED_RVA: 0x5d52674
        protected override void OnDisposeBehaviour()
        {
            BehaviourDescription.DisposeExistedBehaviours(_behaviours);
        }

        // PORTED_RVA: 0x5d526bc
        protected override void OnDispose()
        {
            _settlersComponent = null;
            _workersComponent = null;
            _behaviours = null;
        }
    }
}
