// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.ShopCumulativeBoxCurrentStageAmountObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Shop.ShopCumulativeBox;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class ShopCumulativeBoxCurrentStageAmountObserver : AmountObserver<ShopCumulativeBoxCurrentStageAmount>
    {
        private readonly ShopCumulativeBox _cumulativeBox;

        // PORTED_RVA: 0x47f5c3c
        public ShopCumulativeBoxCurrentStageAmountObserver(IEntity entity, ShopCumulativeBoxCurrentStageAmount amount)
            : base(entity, amount)
        {
            _cumulativeBox = _amount.GetCumulativeBox(entity);
        }

        // PORTED_RVA: 0x47f5cc0
        public override void Attach()
        {
            _cumulativeBox.Changed += CumulativeBoxChanged;
        }

        // PORTED_RVA: 0x47f5d50
        public override void Detach()
        {
            _cumulativeBox.Changed -= CumulativeBoxChanged;
        }

        // PORTED_RVA: 0x47f5de0
        private void CumulativeBoxChanged(ShopCumulativeBox obj)
        {
            CallChanged();
        }
    }
}
