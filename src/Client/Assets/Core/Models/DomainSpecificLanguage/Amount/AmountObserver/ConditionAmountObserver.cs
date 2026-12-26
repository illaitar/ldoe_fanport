// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.ConditionAmountObserver
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class ConditionAmountObserver : AmountObserver<ConditionAmount>
    {
        private IRequirementObserver _requirementObserver;
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x47ef638
        public ConditionAmountObserver(IEntity entity, ConditionAmount amount)
            : base(entity, amount)
        {
            _requirement = _amount.Requirement;
        }

        // PORTED_RVA: 0x47ef6b4
        public override void Attach()
        {
            _requirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(_requirement.Type, _entity, _requirement);
            _requirementObserver.Attach();
            _requirementObserver.Changed += OnRequirementChanged;
        }

        // PORTED_RVA: 0x47ef9a0
        private void OnRequirementChanged(IRequirementObserver observer)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x47ef9e8
        public override void Detach()
        {
            _requirementObserver.Detach();
            _requirementObserver.Changed -= OnRequirementChanged;
            _requirementObserver = null;
        }
    }
}
