// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ConditionRequirementObserver
using Assets.Core.Factory;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class ConditionRequirementObserver : RequirementObserver<ConditionRequirement>
    {
        private readonly IRequirementObserver _conditionRequirementObserver;
        private readonly IRequirementObserver _trueRequirementObserver;
        private readonly IRequirementObserver _falseRequirementObserver;

        // PORTED_RVA: 0x478a19c
        public ConditionRequirementObserver(IEntity entity, ConditionRequirement requirement) : base(entity, requirement)
        {
            _conditionRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(requirement.Requirement.Type, entity, requirement.Requirement);
            _trueRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(requirement.TrueRequirement.Type, entity, requirement.TrueRequirement);
            _falseRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(requirement.FalseRequirement.Type, entity, requirement.FalseRequirement);
        }

        // PORTED_RVA: 0x478a620
        protected override void OnAttach()
        {
            if (_conditionRequirementObserver != null)
            {
                _conditionRequirementObserver.Changed += InnerRequirementObserverChanged;
                _conditionRequirementObserver.Attach();
            }
            if (_trueRequirementObserver != null)
            {
                _trueRequirementObserver.Changed += InnerRequirementObserverChanged;
                _trueRequirementObserver.Attach();
            }
            if (_falseRequirementObserver != null)
            {
                _falseRequirementObserver.Changed += InnerRequirementObserverChanged;
                _falseRequirementObserver.Attach();
            }
        }

        // PORTED_RVA: 0x478a964
        protected override void OnDetach()
        {
            if (_conditionRequirementObserver != null)
            {
                _conditionRequirementObserver.Changed -= InnerRequirementObserverChanged;
                _conditionRequirementObserver.Detach();
            }
            if (_trueRequirementObserver != null)
            {
                _trueRequirementObserver.Changed -= InnerRequirementObserverChanged;
                _trueRequirementObserver.Detach();
            }
            if (_falseRequirementObserver != null)
            {
                _falseRequirementObserver.Changed -= InnerRequirementObserverChanged;
                _falseRequirementObserver.Detach();
            }
        }

        // PORTED_RVA: 0x478aca8
        private void InnerRequirementObserverChanged(IRequirementObserver observer)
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
    }
}
