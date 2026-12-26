// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.PlumbingSourceLocationBehaviourController
using Assets.Core.Models.Builder;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers.BehaviourContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Controllers
{
    public class PlumbingSourceLocationBehaviourController : LocationBehaviourControllerBase<PlumbingSourcesBehaviourDescription, SimpleBehaviourContext>
    {
        private LocationModel _locationModel;
        private IBuilderModel _builder;
        private BuilderPipesLocationComponent _pipes;
        private PipeWaterFlowLocationComponent _pipeWaterFlow;

        // PORTED_RVA: 0x5d4faa8
        public PlumbingSourceLocationBehaviourController(PlumbingSourcesBehaviourDescription behaviourDescription, SimpleBehaviourContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d4fb08
        protected override void OnInit()
        {
            _locationModel = BehaviourContext.BattleController.Location;
            _builder = _locationModel.BuilderModel;
            _pipes = _locationModel.GetLocationComponent<BuilderPipesLocationComponent>(BehaviourDescription.PlumbingComponentId);
            _pipeWaterFlow = _locationModel.GetLocationComponent<PipeWaterFlowLocationComponent>(BehaviourDescription.PlumbingSourcesComponentId);
        }

        // PORTED_RVA: 0x5d4fc10
        protected override void OnBehaviourInit()
        {
            BehaviourDescription.InitPlumbingSources(_builder, _pipes, _pipeWaterFlow);
        }

        // PORTED_RVA: 0x5d4fc54
        protected override void Attach()
        {
            _pipes.StatusChanged += OnPipeStatusChanged;
        }

        // PORTED_RVA: 0x5d4fce4
        private void OnPipeStatusChanged(int cellindex, PipeStatus oldstatus, PipeStatus newstatus)
        {
            BehaviourDescription.OnPipeStatusChanged(_pipeWaterFlow, cellindex, oldstatus, newstatus);
        }

        // PORTED_RVA: 0x5d4fd28
        protected override void Detach()
        {
            _pipes.StatusChanged -= OnPipeStatusChanged;
        }

        // PORTED_RVA: 0x5d4fdb8
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d4fdbc
        protected override void OnDispose()
        {
        }
    }
}
