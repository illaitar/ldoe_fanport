// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.SwitchAmountObserver
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class SwitchAmountObserver : AmountObserver<SwitchAmount>
    {
        private readonly List<IRequirementObserver> _observers = new List<IRequirementObserver>();

        // PORTED_RVA: 0x47f6950
        public SwitchAmountObserver(IEntity entity, SwitchAmount amount)
            : base(entity, amount)
        {
        }

        // PORTED_RVA: 0x47f6a04
        public override void Attach()
        {
            foreach (RequirementAmountWrapper item in _amount.Cases)
            {
                IRequirementObserver observer = FactoryManager.Factory.Build<IRequirementObserver>(item.Requirement.Type, _entity, item.Requirement);
                observer.Attach();
                observer.Changed += OnRequirementChanged;
                _observers.Add(observer);
            }
        }

        // PORTED_RVA: 0x47f6ed0
        private void OnRequirementChanged(IRequirementObserver observer)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x47f6f18
        public override void Detach()
        {
            foreach (IRequirementObserver observer in _observers)
            {
                observer.Changed -= OnRequirementChanged;
                observer.Detach();
            }
            _observers.Clear();
        }
    }
}
