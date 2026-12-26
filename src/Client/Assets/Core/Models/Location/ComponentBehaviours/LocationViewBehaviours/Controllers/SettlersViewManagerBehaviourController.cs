// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.SettlersViewManagerBehaviourController
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers
{
    public class SettlersViewManagerBehaviourController : LocationViewBehaviourControllerBase<SettlersViewManagerBehaviourViewDescription, SimpleBehaviourViewContext>
    {
        private SettlersLocationViewComponent _settlersViewComponent;
        private SettlersManagementContainer _viewContainer;

        // PORTED_RVA: 0x5d2a168
        public SettlersViewManagerBehaviourController(SettlersViewManagerBehaviourViewDescription behaviourDescription, SimpleBehaviourViewContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d2a1c8
        protected override void OnInit()
        {
            _settlersViewComponent = BehaviourDescription.GetSettlersLocationViewComponent(BehaviourContext.BattleController.LocationModelView);
            _viewContainer = BehaviourDescription.CreateSettlersViewContainer(BehaviourContext.BattleController);
        }

        // PORTED_RVA: 0x5d2a268
        protected override void OnBehaviourInit()
        {
        }

        // PORTED_RVA: 0x5d2a26c
        protected override void Attach()
        {
            _settlersViewComponent.Changed += OnChanged;
        }

        // PORTED_RVA: 0x5d2a310
        private void OnChanged()
        {
            BehaviourDescription.UpdateViews(_settlersViewComponent, _viewContainer);
        }

        // PORTED_RVA: 0x5d2a358
        protected override void Detach()
        {
            _settlersViewComponent.Changed -= OnChanged;
        }

        // PORTED_RVA: 0x5d2a3fc
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d2a400
        protected override void OnDispose()
        {
            _settlersViewComponent = null;
            _viewContainer = null;
        }
    }
}
