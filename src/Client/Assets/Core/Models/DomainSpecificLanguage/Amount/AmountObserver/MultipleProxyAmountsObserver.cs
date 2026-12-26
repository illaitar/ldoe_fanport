// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.MultipleProxyAmountsObserver
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class MultipleProxyAmountsObserver : AmountObserver<IMultipleProxyAmount>
    {
        private readonly List<IAmountObserver> _innerAmountObserversList;

        // PORTED_RVA: 0x47efd40
        public MultipleProxyAmountsObserver(IEntity entity, IMultipleProxyAmount amount)
            : base(entity, amount)
        {
            _innerAmountObserversList = new List<IAmountObserver>();
            foreach (IAmount innerAmount in _amount.Amounts)
            {
                _innerAmountObserversList.Add(FactoryManager.Factory.Build<IAmountObserver>(innerAmount.Type, _entity, innerAmount));
            }
        }

        // PORTED_RVA: 0x47f046c
        public override void Attach()
        {
            foreach (IAmountObserver observer in _innerAmountObserversList)
            {
                observer.Changed += InnerAmountObserverChanged;
                observer.Attach();
            }
        }

        // PORTED_RVA: 0x47f0828
        public override void Detach()
        {
            foreach (IAmountObserver observer in _innerAmountObserversList)
            {
                observer.Changed -= InnerAmountObserverChanged;
                observer.Detach();
            }
        }

        // PORTED_RVA: 0x47f4bcc
        private void InnerAmountObserverChanged(IAmountObserver observer)
        {
            CallChanged();
        }
    }
}
