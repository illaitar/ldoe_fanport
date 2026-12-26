// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.PipesViewBehaviourController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder.BuilderGridHelpers;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers
{
    public class PipesViewBehaviourController : LocationViewBehaviourControllerBase<PipesBehaviourViewDescription, SimpleBehaviourViewContext>
    {
        private PipesLocationViewComponent _pipesViewComponent;
        private SupplyMainContainer _pipesContainer;
        private FoundationGridHelper _helper;
        private LocationDescription _locationDescription;
        private BattleController _battleController;

        // PORTED_RVA: 0x5d2905c
        public PipesViewBehaviourController(PipesBehaviourViewDescription behaviourDescription, SimpleBehaviourViewContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d290bc
        protected override void OnInit()
        {
            _battleController = BehaviourContext.BattleController;
            _locationDescription = _battleController.Location != null
                ? _battleController.Location.Description
                : _battleController.Manager.References.Locations[_battleController.LocationModelView.ViewDescription.Id];
            _helper = new FoundationGridHelper(_locationDescription);
            _pipesViewComponent = BehaviourDescription.GetPipesLocationComponentView(_battleController.LocationModelView);
            _pipesContainer = BehaviourDescription.CreatePipesContainer(_battleController, _locationDescription, _helper, _pipesViewComponent);
        }

        // PORTED_RVA: 0x5d292a4
        protected override void OnBehaviourInit()
        {
            BehaviourDescription.ChangeEnable(_pipesContainer, _pipesViewComponent);
            BehaviourDescription.DrawActualPipes(_pipesContainer, _locationDescription, _helper, _pipesViewComponent);
        }

        // PORTED_RVA: 0x5d29300
        protected override void Attach()
        {
            _pipesViewComponent.BrokenChanged += OnBrokenChanged;
            _pipesViewComponent.SelectedChanged += OnSelectedChanged;
            _pipesViewComponent.TypeChanged += OnTypeChanged;
            _pipesViewComponent.EnableChanged += OnEnableChanged;
            _pipesViewComponent.ConnectedChanged += OnConnectedChanged;
            _pipesViewComponent.GradeChanged += OnGradeChanged;
        }

        // PORTED_RVA: 0x5d29908
        private void OnGradeChanged(int cellIndex)
        {
            BehaviourDescription.DrawPipeType(_pipesContainer, _pipesViewComponent, _locationDescription, _helper, cellIndex);
        }

        // PORTED_RVA: 0x5d2995c
        private void OnConnectedChanged(int cellIndex)
        {
            BehaviourDescription.ChangeConnected(_pipesContainer, _pipesViewComponent, _locationDescription, _helper, cellIndex);
        }

        // PORTED_RVA: 0x5d299a0
        private void OnEnableChanged()
        {
            BehaviourDescription.ChangeEnable(_pipesContainer, _pipesViewComponent);
        }

        // PORTED_RVA: 0x5d299e8
        private void OnTypeChanged(int index)
        {
            BehaviourDescription.DrawPipeType(_pipesContainer, _pipesViewComponent, _locationDescription, _helper, index);
        }

        // PORTED_RVA: 0x5d29a3c
        private void OnSelectedChanged(int index)
        {
            BehaviourDescription.ChangeSelection(_battleController, _pipesContainer, _pipesViewComponent, _locationDescription, _helper, index);
        }

        // PORTED_RVA: 0x5d29a90
        private void OnBrokenChanged(int index)
        {
            BehaviourDescription.ChangeBroken(_pipesContainer, _pipesViewComponent, _locationDescription, _helper, index);
        }

        // PORTED_RVA: 0x5d29ae4
        protected override void Detach()
        {
            _pipesViewComponent.BrokenChanged -= OnBrokenChanged;
            _pipesViewComponent.SelectedChanged -= OnSelectedChanged;
            _pipesViewComponent.TypeChanged -= OnTypeChanged;
            _pipesViewComponent.EnableChanged -= OnEnableChanged;
            _pipesViewComponent.ConnectedChanged -= OnConnectedChanged;
            _pipesViewComponent.GradeChanged -= OnGradeChanged;
        }

        // PORTED_RVA: 0x5d2a0ec
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d2a0f0
        protected override void OnDispose()
        {
            BehaviourDescription.DisposePipes(_pipesViewComponent);
            _pipesContainer = BehaviourDescription.DisposePipesContainer(_pipesContainer);
        }
    }
}
