// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.PipeCellSelectorViewBehaviourController
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers
{
    public class PipeCellSelectorViewBehaviourController : LocationViewBehaviourControllerBase<PipeCellSelectorBehaviourViewDescription, SimpleBehaviourViewContext>
    {
        private PipeSelectorLocationViewComponent _selectorViewComponent;
        private PipeSelectorContainer _selectorContainer;
        private PipesLocationViewComponent _pipesView;

        // PORTED_RVA: 0x5d28158
        public PipeCellSelectorViewBehaviourController(PipeCellSelectorBehaviourViewDescription behaviourDescription, SimpleBehaviourViewContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d281b8
        protected override void OnInit()
        {
            _selectorViewComponent = BehaviourDescription.GetSelectorComponent(BehaviourContext.BattleController.LocationModelView);
            _pipesView = BehaviourDescription.GetPipesViewComponent(BehaviourContext.BattleController.LocationModelView);
            _selectorContainer = BehaviourDescription.CreateSelectorContainer(BehaviourContext.BattleController);
        }

        // PORTED_RVA: 0x5d28298
        protected override void OnBehaviourInit()
        {
        }

        // PORTED_RVA: 0x5d2829c
        protected override void Attach()
        {
            _selectorViewComponent.EnableChanged += OnEnableChanged;
            _selectorViewComponent.CellPositionChanged += OnCellPositionChanged;
        }

        // PORTED_RVA: 0x5d284a4
        private void OnCellPositionChanged()
        {
            BehaviourDescription.ChangeEnable(BehaviourContext.BattleController.BuilderController, _selectorContainer, _selectorViewComponent, _pipesView);
        }

        // PORTED_RVA: 0x5d28514
        private void OnEnableChanged()
        {
            BehaviourDescription.ChangeEnable(BehaviourContext.BattleController.BuilderController, _selectorContainer, _selectorViewComponent, _pipesView);
        }

        // PORTED_RVA: 0x5d28584
        protected override void Detach()
        {
            _selectorViewComponent.EnableChanged -= OnEnableChanged;
            _selectorViewComponent.CellPositionChanged -= OnCellPositionChanged;
        }

        // PORTED_RVA: 0x5d2878c
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d28790
        protected override void OnDispose()
        {
            _selectorViewComponent = null;
            _selectorContainer = BehaviourDescription.DisposeSelectorContainer(_selectorContainer);
        }
    }
}
