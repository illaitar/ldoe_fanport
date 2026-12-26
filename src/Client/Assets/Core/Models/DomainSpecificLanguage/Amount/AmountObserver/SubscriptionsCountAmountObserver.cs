// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.SubscriptionsCountAmountObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class SubscriptionsCountAmountObserver : AmountObserver<IAmount>
    {
        // PORTED_RVA: 0x47f6690
        public SubscriptionsCountAmountObserver(IEntity entity, IAmount amount)
            : base(entity, amount)
        {
        }

        // PORTED_RVA: 0x47f66f0
        public override void Attach()
        {
            _entity.Context.Player.SubscriptionsModel.Changed += OnChanged;
        }

        // PORTED_RVA: 0x47f67fc
        public override void Detach()
        {
            _entity.Context.Player.SubscriptionsModel.Changed -= OnChanged;
        }

        // PORTED_RVA: 0x47f6908
        private void OnChanged()
        {
            CallChanged();
        }
    }
}
