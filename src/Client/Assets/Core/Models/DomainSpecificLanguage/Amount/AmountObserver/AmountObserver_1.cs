// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.AmountObserver`1
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public abstract class AmountObserver<T> : IAmountObserver where T : IAmount
    {
        protected readonly IEntity _entity;
        protected readonly T _amount;

        // PORTED_RVA: 0x86b5fe0
        // PORTED_RVA: 0x86b607c
        public event AmountObserverHandler Changed;

        // PORTED_RVA: 0x86b6118
        protected AmountObserver(IEntity entity, T amount)
        {
            _entity = entity;
            _amount = amount;
        }

        public abstract void Attach();

        public abstract void Detach();

        // PORTED_RVA: 0x86b615c
        protected void CallChanged()
        {
            Changed?.Invoke(this);
        }
    }
}
