// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.PlayerCharacterAmountObserver
using Assets.Core.Factory;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class PlayerCharacterAmountObserver : AmountObserver<ISingleProxyAmount>
    {
        private readonly IAmountObserver _innerAmountObserver;

        // PORTED_RVA: 0x47f4c14
        public PlayerCharacterAmountObserver(IEntity entity, ISingleProxyAmount amount)
            : base(entity, amount)
        {
            IAmount innerAmount = _amount.Amount;
            _innerAmountObserver = FactoryManager.Factory.Build<IAmountObserver>(innerAmount.Type, entity.Context.Player.Character, innerAmount);
        }

        // PORTED_RVA: 0x47f4efc
        public override void Attach()
        {
            _innerAmountObserver.Changed += InnerAmountObserverChanged;
            _innerAmountObserver.Attach();
        }

        // PORTED_RVA: 0x47f504c
        public override void Detach()
        {
            _innerAmountObserver.Changed -= InnerAmountObserverChanged;
            _innerAmountObserver.Detach();
        }

        // PORTED_RVA: 0x47f51a0
        private void InnerAmountObserverChanged(IAmountObserver observer)
        {
            CallChanged();
        }
    }
}
