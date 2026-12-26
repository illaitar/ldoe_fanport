// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.WrappedRequirementObserver
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class WrappedRequirementObserver : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RequirementObserver<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IWrappedRequirement>
    {
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver _innerRequirementObserver;

        // PORTED_RVA: 0x47b9838
        public WrappedRequirementObserver(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IWrappedRequirement requirement)
            : base(entity, requirement)
        {
            global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement innerRequirement = requirement.GetWrappedRequirement(entity.Context.Arguments);
            _innerRequirementObserver = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver>(
                innerRequirement.Type,
                requirement.GetEntity(entity, entity.Context.Arguments),
                innerRequirement);
        }

        // PORTED_RVA: 0x47c7004
        protected override void OnAttach()
        {
            if (_innerRequirementObserver != null)
            {
                _innerRequirementObserver.Completed += InnerRequirementObserverCompleted;
                _innerRequirementObserver.Incompleted += InnerRequirementObserverIncompleted;
                _innerRequirementObserver.Changed += InnerRequirementObserverChanged;
                _innerRequirementObserver.Attach();
            }
        }

        // PORTED_RVA: 0x47c7298
        protected override void OnDetach()
        {
            if (_innerRequirementObserver != null)
            {
                _innerRequirementObserver.Completed -= InnerRequirementObserverCompleted;
                _innerRequirementObserver.Incompleted -= InnerRequirementObserverIncompleted;
                _innerRequirementObserver.Changed -= InnerRequirementObserverChanged;
                _innerRequirementObserver.Detach();
            }
        }

        // PORTED_RVA: 0x47c7530
        private void InnerRequirementObserverChanged(global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver observer)
        {
            CallChanged(this);
        }

        // PORTED_RVA: 0x47c757c
        private void InnerRequirementObserverCompleted(global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver observer)
        {
            CallCompleted();
        }

        // PORTED_RVA: 0x47c75c4
        private void InnerRequirementObserverIncompleted(global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IRequirementObserver observer)
        {
            CallIncompleted();
        }
    }
}
