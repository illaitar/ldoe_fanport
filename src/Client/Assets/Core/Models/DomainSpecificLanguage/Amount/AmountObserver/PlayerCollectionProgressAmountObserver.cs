// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.PlayerCollectionProgressAmountObserver
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class PlayerCollectionProgressAmountObserver : AmountObserver<PlayerCollectionProgressAmount>
    {
        private IBuildingCollection _collection;

        // PORTED_RVA: 0x47f51e8
        public PlayerCollectionProgressAmountObserver(IEntity entity, PlayerCollectionProgressAmount amount)
            : base(entity, amount)
        {
        }

        // PORTED_RVA: 0x47f5248
        public override void Attach()
        {
            _collection = _entity.Context.Player.Collections.Get<IBuildingCollection>(_amount.CollectionId);
            _collection.Changed += OnCollectionChanged;
        }

        // PORTED_RVA: 0x47f5404
        private void OnCollectionChanged(IBuildingCollection collection)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x47f544c
        public override void Detach()
        {
            if (_collection != null)
            {
                _collection.Changed -= OnCollectionChanged;
            }
        }
    }
}
