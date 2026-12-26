// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.SyncLastChangeResourceAmountObserver
using System;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Framework.Legacy.Ecs.Resource;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class SyncLastChangeResourceAmountObserver : AmountObserver<SyncLastChangeResourceAmount>
    {
        private readonly (bool, Framework.Legacy.Ecs.Resource.IResource) _resourceResult;

        // PORTED_RVA: 0x47f73a0
        public SyncLastChangeResourceAmountObserver(IEntity entity, SyncLastChangeResourceAmount amount)
            : base(entity, amount)
        {
            (bool found, HybridServerVersionedResource clientResource) = amount.GetClientResource(entity);
            _resourceResult = found ? clientResource.GetServerVersionedResource() : default;
        }

        // PORTED_RVA: 0x47f749c
        public override void Attach()
        {
            if (_resourceResult.Item1)
            {
                _resourceResult.Item2.AmountChanged += ResourceChanged;
            }
        }

        // PORTED_RVA: 0x47f7598
        public override void Detach()
        {
            if (_resourceResult.Item1)
            {
                _resourceResult.Item2.AmountChanged -= ResourceChanged;
            }
        }

        // PORTED_RVA: 0x47f7698
        private void ResourceChanged(Framework.Legacy.Ecs.Resource.IResource resource, long oldAmount, long newAmount)
        {
            CallChanged();
        }
    }
}
