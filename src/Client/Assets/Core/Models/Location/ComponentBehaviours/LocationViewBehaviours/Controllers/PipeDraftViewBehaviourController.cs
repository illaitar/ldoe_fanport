// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.PipeDraftViewBehaviourController
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers
{
    public class PipeDraftViewBehaviourController : LocationViewBehaviourControllerBase<PipeDraftBehaviourViewDescription, SimpleBehaviourViewContext>
    {
        private PipeDraftLocationViewComponent _draftComponent;
        private PipesLocationViewComponent _pipesView;
        private SupplyDraftBuildingContainer _draftContainer;

        // PORTED_RVA: 0x5d28800
        public PipeDraftViewBehaviourController(PipeDraftBehaviourViewDescription behaviourDescription, SimpleBehaviourViewContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d28860
        protected override void OnInit()
        {
            _draftComponent = BehaviourDescription.GetDraftComponent(BehaviourContext.BattleController.LocationModelView);
            _pipesView = BehaviourDescription.GetPipesViewComponent(BehaviourContext.BattleController.LocationModelView);
            _draftContainer = BehaviourDescription.CreateDraftContainer(BehaviourContext.BattleController);
        }

        // PORTED_RVA: 0x5d28934
        protected override void OnBehaviourInit()
        {
        }

        // PORTED_RVA: 0x5d28938
        protected override void Attach()
        {
            _draftComponent.EnableChanged += OnPipeDraftEnableChanged;
            _draftComponent.PositionChanged += OnPipeDraftPositionChanged;
            _draftComponent.TypeChanged += OnPipeDraftTypeChanged;
        }

        // PORTED_RVA: 0x5d28c20
        protected override void Detach()
        {
            _draftComponent.EnableChanged -= OnPipeDraftEnableChanged;
            _draftComponent.PositionChanged -= OnPipeDraftPositionChanged;
            _draftComponent.TypeChanged -= OnPipeDraftTypeChanged;
        }

        // PORTED_RVA: 0x5d28f08
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d28f0c
        protected override void OnDispose()
        {
            _draftContainer = BehaviourDescription.DisposeDraftContainer(_draftContainer);
            _draftComponent = null;
        }

        // PORTED_RVA: 0x5d28f78
        private void OnPipeDraftEnableChanged()
        {
            BehaviourDescription.ChangeEnable(_draftComponent, _draftContainer, _pipesView);
        }

        // PORTED_RVA: 0x5d28fc4
        private void OnPipeDraftPositionChanged()
        {
            BehaviourDescription.ChangePosition(_draftComponent, _draftContainer);
        }

        // PORTED_RVA: 0x5d29010
        private void OnPipeDraftTypeChanged()
        {
            BehaviourDescription.ChangeType(_draftComponent, _draftContainer);
        }
    }
}
