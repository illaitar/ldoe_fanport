// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.ExpiringResourceEndTsAmountObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class ExpiringResourceEndTsAmountObserver : AmountObserver<ExpiringResourceEndTsAmount>
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x47f1174
        public ExpiringResourceEndTsAmountObserver(IEntity entity, ExpiringResourceEndTsAmount amount)
            : base(entity, amount)
        {
            _resource = _amount.GetResource(entity);
        }

        // PORTED_RVA: 0x47f1200
        public override void Attach()
        {
            _resource.AmountChanged += OnAmount;
        }

        // PORTED_RVA: 0x47f12f0
        public override void Detach()
        {
            _resource.AmountChanged -= OnAmount;
        }

        // PORTED_RVA: 0x47f13e4
        private void OnAmount(IResource resource, double oldvalue, double newvalue)
        {
            CallChanged();
        }
    }
}
