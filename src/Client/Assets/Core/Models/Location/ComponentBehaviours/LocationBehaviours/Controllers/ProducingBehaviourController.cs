// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.ProducingBehaviourController
using Assets.Core.Any;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using UnityEngine;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class ProducingBehaviourController : LocationBehaviourControllerBase<ProducingBehaviourDescription, WorkerBehaviourContext>
    {
        private ProducingLocationComponent _producingComponent;
        private double _time;

        // PORTED_RVA: 0x5d4fdc0
        public ProducingBehaviourController(ProducingBehaviourDescription behaviourDescription, WorkerBehaviourContext behaviourContext)
            : base(behaviourDescription, behaviourContext)
        {
        }

        // PORTED_RVA: 0x5d4fe20
        protected override void OnInit()
        {
            _producingComponent = BehaviourDescription.GetProducingLocationComponent(BehaviourContext.BattleController.Location, BehaviourContext.Worker.Uid);
        }

        // PORTED_RVA: 0x5d4fea0
        protected override void OnBehaviourInit()
        {
        }

        // PORTED_RVA: 0x5d4fea4
        protected override void Attach()
        {
            UpdateManager.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x5d4ff24
        private new void OnUpdate()
        {
            _time += Time.deltaTime;
            if (BehaviourDescription.Check(_time))
            {
                _time = 0.0;
                BehaviourDescription.Produce(_producingComponent);
            }
        }

        // PORTED_RVA: 0x5d4ffb8
        protected override void Detach()
        {
            UpdateManager.OnUpdate -= OnUpdate;
        }

        // PORTED_RVA: 0x5d50038
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d5003c
        protected override void OnDispose()
        {
            _producingComponent = null;
        }
    }
}
