// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.TransportResourceRequirementObserver
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class TransportResourceRequirementObserver : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RequirementObserver<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TransportResourceRequirement>
    {
        private global::Assets.Core.Models.Resources.IResource _resource;

        // PORTED_RVA: 0x47c5944
        public TransportResourceRequirementObserver(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TransportResourceRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c59a4
        protected override void OnAttach()
        {
            _resource = _entity.Get<global::Assets.Core.Models.Resources.IResourceCollection>("resources")[_requirement.Resource];
            _resource.AmountChanged += OnAmountChanged;
        }

        // PORTED_RVA: 0x47c5bd4
        protected override void OnDetach()
        {
            if (_resource != null)
            {
                _resource.AmountChanged -= OnAmountChanged;
            }
        }

        // PORTED_RVA: 0x47c5cd4
        private void OnAmountChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            UpdateCompletedState();
        }
    }
}
