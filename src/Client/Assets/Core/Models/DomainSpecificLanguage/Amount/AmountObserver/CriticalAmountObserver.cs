// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.CriticalAmountObserver
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class CriticalAmountObserver : MultipleProxyAmountsObserver
    {
        private readonly IRequirementObserver _observer;

        // PORTED_RVA: 0x47efb5c
        public CriticalAmountObserver(IEntity entity, CriticalAmount amount)
            : base(entity, amount)
        {
            _observer = FactoryManager.Factory.Build<IRequirementObserver>(amount.Requirement.Type, entity, amount.Requirement);
        }

        // PORTED_RVA: 0x47f030c
        public override void Attach()
        {
            base.Attach();
            _observer.Attach();
            _observer.Changed += OnRequirementChanged;
        }

        // PORTED_RVA: 0x47f06c8
        public override void Detach()
        {
            _observer.Changed -= OnRequirementChanged;
            _observer.Detach();
            base.Detach();
        }

        // PORTED_RVA: 0x47f0a88
        private void OnRequirementChanged(IRequirementObserver observer)
        {
            CallChanged();
        }
    }
}
