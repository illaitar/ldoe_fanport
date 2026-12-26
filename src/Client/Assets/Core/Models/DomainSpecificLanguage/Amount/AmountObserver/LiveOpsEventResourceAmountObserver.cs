// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.LiveOpsEventResourceAmountObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.LiveOpsEvent;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public sealed class LiveOpsEventResourceAmountObserver : AmountObserver<LiveOpsEventResourceAmount>
    {
        private readonly IResource _resource;

        // PORTED_RVA: 0x47f29a0
        public LiveOpsEventResourceAmountObserver(IEntity entity, LiveOpsEventResourceAmount amount)
            : base(entity, amount)
        {
            LiveOpsEventModel model = _entity.Context.Player.EventModelStorage.GetModel<LiveOpsEventModel>(_amount.Model);
            _resource = model.Resources[amount.Resource];
        }

        // PORTED_RVA: 0x47f2b4c
        public override void Attach()
        {
            _resource.AmountChanged += ResourceChanged;
        }

        // PORTED_RVA: 0x47f2c3c
        private void ResourceChanged(IResource resource, double oldValue, double newValue)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x47f2c84
        public override void Detach()
        {
            _resource.AmountChanged -= ResourceChanged;
        }
    }
}
