// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ResourceRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class ResourceRequirementObserver : RequirementObserver<ResourceRequirement>
    {
        // PORTED_RVA: 0x47c0cb8
        public ResourceRequirementObserver(IEntity entity, ResourceRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c0d18
        protected override void OnAttach()
        {
            _entity.Get<IResourceCollection>("resources")[_requirement.ResourceId].AmountChanged += OnResourceAmountChanged;
        }

        // PORTED_RVA: 0x47c0f38
        private void OnResourceAmountChanged(IResource resource, double oldValue, double newValue)
        {
            if (_requirement.Check(_entity))
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x47c0fc8
        protected override void OnDetach()
        {
            _entity.Get<IResourceCollection>("resources")[_requirement.ResourceId].AmountChanged -= OnResourceAmountChanged;
        }
    }
}
