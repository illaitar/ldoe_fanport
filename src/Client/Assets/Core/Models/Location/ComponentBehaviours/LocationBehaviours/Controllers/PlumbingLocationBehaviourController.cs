// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.PlumbingLocationBehaviourController
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class PlumbingLocationBehaviourController : LocationBehaviourControllerBase<PlumbingBuilderLocationBehaviourDescription, SimpleBehaviourContext>
    {
        private BuilderPipesLocationComponent _pipesComponent;
        private SelectedBuilderCellLocationViewComponent _selectedCellViewComponent;
        private PipeSelectorLocationViewComponent _selectorViewComponent;
        private PipesLocationViewComponent _pipesViewComponent;
        private BuildPipeButtonsLocationViewComponent _buttonsViewComponent;
        private PipeDraftLocationViewComponent _pipeDraftViewComponent;
        private BuilderModeLocationComponentView _builderModeViewComponent;
        private LocationModel _location;

        // PORTED_RVA: 0x5d4ed58
        public PlumbingLocationBehaviourController(PlumbingBuilderLocationBehaviourDescription behaviourDescription, SimpleBehaviourContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d4edb8
        protected override void OnInit()
        {
            LocationModelView locationView = BehaviourContext.BattleController.LocationModelView;
            _location = BehaviourContext.BattleController.Location;
            _pipesComponent = BehaviourDescription.GetPipesComponent(_location);
            _selectedCellViewComponent = BehaviourDescription.GetSelectedCellViewComponent(locationView);
            _selectorViewComponent = BehaviourDescription.GetSelectorViewComponent(locationView);
            _pipesViewComponent = BehaviourDescription.GetPipesViewComponent(locationView);
            _buttonsViewComponent = BehaviourDescription.GetPipeButtonsViewComponent(locationView);
            _pipeDraftViewComponent = BehaviourDescription.GetPipeDraftViewComponent(locationView);
            _builderModeViewComponent = BehaviourDescription.GetBuilderModeLocationComponentView(locationView);
        }

        // PORTED_RVA: 0x5d4ef1c
        protected override void OnBehaviourInit()
        {
            BehaviourDescription.FillPipesView(_location, _pipesComponent, _pipesViewComponent);
        }

        // PORTED_RVA: 0x5d4ef6c
        protected override void Attach()
        {
            _selectedCellViewComponent.SelectedCellChanged += OnSelectedChanged;
            _buttonsViewComponent.OnBuildPipeButtonClicked += OnBuildClicked;
            _buttonsViewComponent.OnDeletePipeButtonClicked += OnDeleteClicked;
            _buttonsViewComponent.OnCloseButtonClicked += OnCloseButtonClicked;
            _builderModeViewComponent.SupplyModeChanged += OnSupplyModeChanged;
            _pipesComponent.StatusChanged += OnPipeStatusChanged;
        }

        // PORTED_RVA: 0x5d4f1a0
        protected override void Detach()
        {
            _selectedCellViewComponent.SelectedCellChanged -= OnSelectedChanged;
            _buttonsViewComponent.OnBuildPipeButtonClicked -= OnBuildClicked;
            _buttonsViewComponent.OnDeletePipeButtonClicked -= OnDeleteClicked;
            _buttonsViewComponent.OnCloseButtonClicked -= OnCloseButtonClicked;
            _builderModeViewComponent.SupplyModeChanged -= OnSupplyModeChanged;
            _pipesComponent.StatusChanged -= OnPipeStatusChanged;
        }

        // PORTED_RVA: 0x5d4f3d4
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d4f3d8
        private void OnSelectedChanged(int previousValue, int curValue)
        {
            BehaviourDescription.ChangeSelection(previousValue, curValue, _pipesComponent, _selectedCellViewComponent, _selectorViewComponent, _pipesViewComponent);
        }

        // PORTED_RVA: 0x5d4f43c
        private async void OnDeleteClicked()
        {
            if (!await BehaviourDescription.DeletePipe(_location, BehaviourContext.BattleController, _pipesComponent, _pipesViewComponent, _selectedCellViewComponent))
            {
                _buttonsViewComponent.DeletionIncomplete();
            }
        }

        // PORTED_RVA: 0x5d4f4e4
        private void OnBuildClicked()
        {
            if (_pipeDraftViewComponent.IsAvailable)
            {
                BehaviourDescription.BuildPipe(_location, _selectedCellViewComponent, _pipesComponent, _pipesViewComponent, _pipeDraftViewComponent);
            }
        }

        // PORTED_RVA: 0x5d4f558
        private void OnPipeStatusChanged(int cellindex, PipeStatus oldstatus, PipeStatus newstatus)
        {
            BehaviourDescription.UpdatePipeStatus(oldstatus, newstatus, _location, _pipesComponent, _pipesViewComponent);
        }

        // PORTED_RVA: 0x5d4f5e0
        private void OnCloseButtonClicked()
        {
            BehaviourDescription.CloseDraft(_selectorViewComponent, _selectedCellViewComponent);
        }

        // PORTED_RVA: 0x5d4f628
        private void OnSupplyModeChanged(SupplyViewState viewState)
        {
            BehaviourDescription.SupplyModeChanged(_pipesViewComponent, _pipesComponent, _builderModeViewComponent, _selectedCellViewComponent, _selectorViewComponent);
        }

        // PORTED_RVA: 0x5d4f678
        protected override void OnDispose()
        {
            _location = null;
            _pipesComponent = null;
            _selectedCellViewComponent = null;
            _selectorViewComponent = null;
            _pipesViewComponent = null;
            _buttonsViewComponent = null;
            _pipeDraftViewComponent = null;
            _builderModeViewComponent = null;
        }
    }
}
