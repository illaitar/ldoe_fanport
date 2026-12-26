// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.SingleAmountObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class SingleAmountObserver : AmountObserver<IAmount>
    {
        // PORTED_RVA: 0x47f5e28
        public SingleAmountObserver(IEntity entity, IAmount amount)
            : base(entity, amount)
        {
        }

        // PORTED_RVA: 0x47f5e88
        public override void Attach()
        {
        }

        // PORTED_RVA: 0x47f5e8c
        public override void Detach()
        {
        }
    }
}
