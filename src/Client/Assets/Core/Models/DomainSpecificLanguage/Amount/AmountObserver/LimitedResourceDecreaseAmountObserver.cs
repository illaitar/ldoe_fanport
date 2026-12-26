// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.LimitedResourceDecreaseAmountObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class LimitedResourceDecreaseAmountObserver : AmountObserver<LimitedResourceDecreaseAmount>
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x47f243c
        public LimitedResourceDecreaseAmountObserver(IEntity entity, LimitedResourceDecreaseAmount amount)
            : base(entity, amount)
        {
            _resource = _amount.GetResource(_entity);
        }

        // PORTED_RVA: 0x47f24c0
        public override void Attach()
        {
            _resource.AmountChanged += ResourceChanged;
        }

        // PORTED_RVA: 0x47f25b0
        public override void Detach()
        {
            _resource.AmountChanged -= ResourceChanged;
        }

        // PORTED_RVA: 0x47f26a4
        private void ResourceChanged(IResource resource, double oldValue, double newValue)
        {
            CallChanged();
        }
    }
}
