// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.ExternalAmountObserver
using Assets.Core.Factory;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class ExternalAmountObserver : AmountObserver<ExternalAmount>
    {
        private readonly IAmountObserver _internalAmountObserver;

        // PORTED_RVA: 0x47f142c
        public ExternalAmountObserver(IEntity entity, ExternalAmount amount)
            : base(entity, amount)
        {
            _internalAmountObserver = FactoryManager.Factory.Build<IAmountObserver>(amount.Amount.Type, entity, amount.Amount);
        }

        // PORTED_RVA: 0x47f1640
        public override void Attach()
        {
            _internalAmountObserver.Changed += InternalAmountChanged;
            _internalAmountObserver.Attach();
        }

        // PORTED_RVA: 0x47f1898
        public override void Detach()
        {
            _internalAmountObserver.Changed -= InternalAmountChanged;
            _internalAmountObserver.Detach();
        }

        // PORTED_RVA: 0x47f19ec
        private void InternalAmountChanged(IAmountObserver observer)
        {
            CallChanged();
        }
    }
}
