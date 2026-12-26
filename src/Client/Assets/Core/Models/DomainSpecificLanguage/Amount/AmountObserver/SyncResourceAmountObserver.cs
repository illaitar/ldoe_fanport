// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.SyncResourceAmountObserver
using Assets.Core.Models.Entity;
using Framework.Legacy.Ecs.Resource;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class SyncResourceAmountObserver : AmountObserver<SyncResourceAmount>
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x47f790c
        public SyncResourceAmountObserver(IEntity entity, SyncResourceAmount amount)
            : base(entity, amount)
        {
            _resource = amount.GetResource(entity);
        }

        // PORTED_RVA: 0x47f7990
        public override void Attach()
        {
            _resource.AmountChanged += ResourceChanged;
        }

        // PORTED_RVA: 0x47f7a80
        public override void Detach()
        {
            _resource.AmountChanged -= ResourceChanged;
        }

        // PORTED_RVA: 0x47f7b74
        private void ResourceChanged(IResource resource, long oldAmount, long newAmount)
        {
            CallChanged();
        }
    }
}
