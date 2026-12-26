// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ResourceAmountRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class ResourceAmountRequirementObserver : RequirementObserver<ResourceAmountRequirement>
    {
        // PORTED_RVA: 0x47c035c
        public ResourceAmountRequirementObserver(IEntity entity, ResourceAmountRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c03bc
        protected override void OnAttach()
        {
            _entity.Get<IResourceCollection>("resources")[_requirement.Resource].AmountChanged += OnResourceAmountChanged;
        }

        // PORTED_RVA: 0x47c05dc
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

        // PORTED_RVA: 0x47c066c
        protected override void OnDetach()
        {
            _entity.Get<IResourceCollection>("resources")[_requirement.Resource].AmountChanged -= OnResourceAmountChanged;
        }
    }
}
