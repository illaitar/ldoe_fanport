// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ExpiringResourceRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class ExpiringResourceRequirementObserver : RequirementObserver<ExpiringResourceRequirement>
    {
        private IResource _resource;

        // PORTED_RVA: 0x478f948
        public ExpiringResourceRequirementObserver(IEntity entity, ExpiringResourceRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478f9a8
        protected override void OnAttach()
        {
            _resource = _entity.Get<IResourceCollection>("resources")[_requirement.Resource];
            _resource.AmountChanged += OnAmountChanged;
        }

        // PORTED_RVA: 0x478fbd8
        protected override void OnDetach()
        {
            if (_resource != null)
            {
                _resource.AmountChanged -= OnAmountChanged;
            }
        }

        // PORTED_RVA: 0x478fcd8
        private void OnAmountChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateCompletedState();
        }
    }
}
