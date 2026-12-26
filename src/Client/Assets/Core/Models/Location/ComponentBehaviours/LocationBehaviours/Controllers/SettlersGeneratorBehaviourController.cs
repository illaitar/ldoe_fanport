// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.SettlersGeneratorBehaviourController
using Assets.Core.Any;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class SettlersGeneratorBehaviourController : LocationBehaviourControllerBase<SettlersGeneratorBehaviourDescription, SimpleBehaviourContext>
    {
        private SettlersLocationComponent _incomingSettlersComponent;
        private LocationModel _location;
        private double _lastTs;

        // PORTED_RVA: 0x5d509bc
        public SettlersGeneratorBehaviourController(SettlersGeneratorBehaviourDescription behaviourDescription, SimpleBehaviourContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d50a1c
        protected override void OnInit()
        {
            _location = BehaviourContext.BattleController.Location;
            _incomingSettlersComponent = BehaviourDescription.GetIncomingSettlersComponent(_location);
        }

        // PORTED_RVA: 0x5d50a44
        protected override void OnBehaviourInit()
        {
        }

        // PORTED_RVA: 0x5d50aa8
        protected override void Attach()
        {
            UpdateManager.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x5d50b28
        private new void OnUpdate()
        {
            if (BehaviourDescription.CheckToUpdate(_location, _lastTs))
            {
                _lastTs = _location.Context.TsNow.Now;
                BehaviourDescription.GenerateNewSettlerData(_location, _incomingSettlersComponent);
            }
        }

        // PORTED_RVA: 0x5d50c1c
        protected override void Detach()
        {
            UpdateManager.OnUpdate -= OnUpdate;
        }

        // PORTED_RVA: 0x5d50c9c
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d50ca0
        protected override void OnDispose()
        {
            _incomingSettlersComponent = null;
            _location = null;
        }
    }
}
