// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.NotRequirementObserver
using Assets.Core.Factory;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class NotRequirementObserver : RequirementObserver<NotRequirement>
    {
        private readonly IRequirementObserver _innerRequirementObserver;

        // PORTED_RVA: 0x47b6aec
        public NotRequirementObserver(IEntity entity, NotRequirement requirement)
            : base(entity, requirement)
        {
            _innerRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Requirement.Type, entity, requirement.Requirement);
        }

        // PORTED_RVA: 0x47b6ce8
        protected override void OnAttach()
        {
            _innerRequirementObserver.Completed += InnerRequirementObserverCompleted;
            _innerRequirementObserver.Incompleted += InnerRequirementObserverIncompleted;
            _innerRequirementObserver.Attach();
        }

        // PORTED_RVA: 0x47b6ed4
        protected override void OnDetach()
        {
            _innerRequirementObserver.Completed -= InnerRequirementObserverCompleted;
            _innerRequirementObserver.Incompleted -= InnerRequirementObserverIncompleted;
            _innerRequirementObserver.Detach();
        }

        // PORTED_RVA: 0x47b70c4
        private void InnerRequirementObserverCompleted(IRequirementObserver observer)
        {
            CallIncompleted();
        }

        // PORTED_RVA: 0x47b710c
        private void InnerRequirementObserverIncompleted(IRequirementObserver observer)
        {
            CallCompleted();
        }
    }
}
