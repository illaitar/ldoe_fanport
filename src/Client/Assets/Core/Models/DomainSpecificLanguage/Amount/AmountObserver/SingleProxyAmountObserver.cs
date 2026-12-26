// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.SingleProxyAmountObserver
using Assets.Core.Factory;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class SingleProxyAmountObserver : AmountObserver<ISingleProxyAmount>
    {
        private readonly IAmountObserver _innerAmountObserver;

        // PORTED_RVA: 0x47f5e90
        public SingleProxyAmountObserver(IEntity entity, ISingleProxyAmount amount)
            : base(entity, amount)
        {
            IAmount innerAmount = _amount.Amount;
            _innerAmountObserver = FactoryManager.Factory.Build<IAmountObserver>(innerAmount.Type, entity, innerAmount);
        }

        // PORTED_RVA: 0x47f60f4
        public override void Attach()
        {
            _innerAmountObserver.Changed += InnerAmountObserverChanged;
            _innerAmountObserver.Attach();
        }

        // PORTED_RVA: 0x47f6244
        public override void Detach()
        {
            _innerAmountObserver.Changed -= InnerAmountObserverChanged;
            _innerAmountObserver.Detach();
        }

        // PORTED_RVA: 0x47f6398
        private void InnerAmountObserverChanged(IAmountObserver observer)
        {
            CallChanged();
        }
    }
}
