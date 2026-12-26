// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.PlayerInventoryDroneStackCurrentDurabilityAmountObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class PlayerInventoryDroneStackCurrentDurabilityAmountObserver : AmountObserver<PlayerInventoryDroneStackCurrentDurabilityAmount>
    {
        private int _previousValue;

        // PORTED_RVA: 0x47f554c
        public PlayerInventoryDroneStackCurrentDurabilityAmountObserver(IEntity entity, PlayerInventoryDroneStackCurrentDurabilityAmount amount)
            : base(entity, amount)
        {
        }

        // PORTED_RVA: 0x47f55ac
        public override void Attach()
        {
            _previousValue = (int)_amount.Generate(_entity, _entity.Context.Arguments);
            _entity.Context.ModelView.SecondsRate.OnTick += OnTick;
        }

        // PORTED_RVA: 0x47f5760
        private void OnTick()
        {
            CheckChanged();
        }

        // PORTED_RVA: 0x47f5764
        private void CheckChanged()
        {
            int currentValue = (int)_amount.Generate(_entity, _entity.Context.Arguments);
            if (_previousValue != currentValue)
            {
                _previousValue = currentValue;
                CallChanged();
            }
        }

        // PORTED_RVA: 0x47f5880
        public override void Detach()
        {
            _entity.Context.ModelView.SecondsRate.OnTick -= OnTick;
        }
    }
}
