// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.StatAmountObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class StatAmountObserver : AmountObserver<StatAmount>
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x47f63e0
        public StatAmountObserver(IEntity entity, StatAmount amount)
            : base(entity, amount)
        {
            _resource = _amount.GetResource(_entity);
        }

        // PORTED_RVA: 0x47f6464
        public override void Attach()
        {
            _resource.AmountChanged += ResourceChanged;
        }

        // PORTED_RVA: 0x47f6554
        public override void Detach()
        {
            _resource.AmountChanged -= ResourceChanged;
        }

        // PORTED_RVA: 0x47f6648
        private void ResourceChanged(IResource resource, double oldValue, double newValue)
        {
            CallChanged();
        }
    }
}
