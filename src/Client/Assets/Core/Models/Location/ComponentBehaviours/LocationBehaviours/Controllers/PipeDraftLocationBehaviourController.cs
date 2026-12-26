// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.PipeDraftLocationBehaviourController
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class PipeDraftLocationBehaviourController : LocationBehaviourControllerBase<PipeDraftLocationBehaviourDescription, SimpleBehaviourContext>
    {
        private BuilderPipesLocationComponent _pipesComponent;
        private PipeDraftLocationViewComponent _pipeDraftViewComponent;
        private SelectedBuilderCellLocationViewComponent _selectedCellViewComponent;
        private BuildPipeButtonsLocationViewComponent _buttonsViewComponent;
        private LocationModel _location;

        // PORTED_RVA: 0x5d4e144
        public PipeDraftLocationBehaviourController(PipeDraftLocationBehaviourDescription behaviourDescription, SimpleBehaviourContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d4e1a4
        protected override void OnInit()
        {
            LocationModelView locationView = BehaviourContext.BattleController.LocationModelView;
            _location = BehaviourContext.BattleController.Location;
            _pipesComponent = BehaviourDescription.GetPipesComponent(_location);
            _selectedCellViewComponent = BehaviourDescription.GetSelectedCellViewComponent(locationView);
            _pipeDraftViewComponent = BehaviourDescription.GetPipeDraftLocationViewComponent(locationView);
            _buttonsViewComponent = BehaviourDescription.GetButtonsViewComponent(locationView);
        }

        // PORTED_RVA: 0x5d4e29c
        protected override void OnBehaviourInit()
        {
        }

        // PORTED_RVA: 0x5d4e2a0
        protected override void Attach()
        {
            _pipesComponent.StatusChanged += OnPipeChanged;
            _selectedCellViewComponent.SelectedCellChanged += OnSelectedCellChanged;
            _buttonsViewComponent.OnCloseButtonClicked += CloseDraft;
        }

        // PORTED_RVA: 0x5d4e3e8
        protected override void Detach()
        {
            _pipesComponent.StatusChanged -= OnPipeChanged;
            _selectedCellViewComponent.SelectedCellChanged -= OnSelectedCellChanged;
            _buttonsViewComponent.OnCloseButtonClicked -= CloseDraft;
        }

        // PORTED_RVA: 0x5d4e530
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d4e534
        private void CloseDraft()
        {
            BehaviourDescription.CloseDraft(_pipeDraftViewComponent, _selectedCellViewComponent, _pipesComponent);
        }

        // PORTED_RVA: 0x5d4e580
        private void OnSelectedCellChanged(int previousValue, int curValue)
        {
            BehaviourDescription.OnSelectedCell(previousValue, curValue, _location, _pipesComponent, _selectedCellViewComponent, _pipeDraftViewComponent);
        }

        // PORTED_RVA: 0x5d4e604
        private void OnPipeChanged(int cellindex, PipeStatus oldstatus, PipeStatus newstatus)
        {
            BehaviourDescription.OnPipeChanged(cellindex, newstatus, _pipeDraftViewComponent, _selectedCellViewComponent);
        }

        // PORTED_RVA: 0x5d4e664
        protected override void OnDispose()
        {
            _location = null;
            _pipesComponent = null;
            _pipeDraftViewComponent = null;
            _selectedCellViewComponent = null;
        }
    }
}
