// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.SyncMilestonesClaimedAmountObserver
using Assets.Core.Models.Entity;
using Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class SyncMilestonesClaimedAmountObserver : AmountObserver<SyncMilestonesClaimedAmount>
    {
        private readonly MilestonesResource _resource;

        // PORTED_RVA: 0x47f76e0
        public SyncMilestonesClaimedAmountObserver(IEntity entity, SyncMilestonesClaimedAmount amount)
            : base(entity, amount)
        {
            _resource = amount.GetResource(entity);
        }

        // PORTED_RVA: 0x47f7764
        public override void Attach()
        {
            if (_resource != null)
            {
                _resource.Updated += OnResourceUpdated;
            }
        }

        // PORTED_RVA: 0x47f7814
        public override void Detach()
        {
            if (_resource != null)
            {
                _resource.Updated -= OnResourceUpdated;
            }
        }

        // PORTED_RVA: 0x47f78c4
        private void OnResourceUpdated()
        {
            CallChanged();
        }
    }
}
