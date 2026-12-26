// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ThereIsPipeWithIndexObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class ThereIsPipeWithIndexObserver : RequirementObserver<ThereIsPipeWithIndex>
    {
        private BuilderPipesLocationComponent _pipesComponent;

        // PORTED_RVA: 0x47c4128
        public ThereIsPipeWithIndexObserver(IEntity entity, ThereIsPipeWithIndex requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c4188
        protected override void OnAttach()
        {
            if (_entity.Context.GlobalMap.TryGetLocation(_requirement.LocationId, out LocationModel location)
                && location.LocationComponents.TryGetLocationComponent(_requirement.PipeLocationComponentId, out BuilderPipesLocationComponent pipesComponent))
            {
                pipesComponent.StatusChanged += OnPipeStatusChanged;
                _pipesComponent = pipesComponent;
            }
        }

        // PORTED_RVA: 0x47c4310
        private void OnPipeStatusChanged(int cellindex, PipeStatus oldstatus, PipeStatus newstatus)
        {
            if (Check())
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x47c43a4
        protected override void OnDetach()
        {
            if (_pipesComponent != null)
            {
                _pipesComponent.StatusChanged -= OnPipeStatusChanged;
            }
        }
    }
}
