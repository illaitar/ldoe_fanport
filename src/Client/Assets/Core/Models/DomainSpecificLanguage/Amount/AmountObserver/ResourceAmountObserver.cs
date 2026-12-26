// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.ResourceAmountObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public sealed class ResourceAmountObserver : AmountObserver<ResourceAmount>
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x47f5988
        public ResourceAmountObserver(IEntity entity, ResourceAmount amount)
            : base(entity, amount)
        {
            _resource = _amount.GetResource(_entity);
        }

        // PORTED_RVA: 0x47f5a10
        public override void Attach()
        {
            _resource.AmountChanged += ResourceChanged;
        }

        // PORTED_RVA: 0x47f5b00
        private void ResourceChanged(IResource resource, double oldValue, double newValue)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x47f5b48
        public override void Detach()
        {
            _resource.AmountChanged -= ResourceChanged;
        }
    }
}
