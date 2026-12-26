// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.LimitedResourceMaximumAmountObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public sealed class LimitedResourceMaximumAmountObserver : AmountObserver<LimitedResourceMaximumAmount>
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x47f26ec
        public LimitedResourceMaximumAmountObserver(IEntity entity, LimitedResourceMaximumAmount amount)
            : base(entity, amount)
        {
            _resource = _amount.GetResource(_entity);
        }

        // PORTED_RVA: 0x47f2774
        public override void Attach()
        {
            _resource.AmountChanged += ResourceChanged;
        }

        // PORTED_RVA: 0x47f2864
        public override void Detach()
        {
            _resource.AmountChanged -= ResourceChanged;
        }

        // PORTED_RVA: 0x47f2958
        private void ResourceChanged(IResource resource, double oldValue, double newValue)
        {
            CallChanged();
        }
    }
}
