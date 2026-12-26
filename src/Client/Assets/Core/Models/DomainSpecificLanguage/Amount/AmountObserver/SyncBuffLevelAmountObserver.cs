// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.SyncBuffLevelAmountObserver
using Assets.Core.Models.Entity;
using LdoeClient.Models;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class SyncBuffLevelAmountObserver : AmountObserver<SyncBuffLevelAmount>
    {
        private readonly BuffModel _buffModel;

        // PORTED_RVA: 0x47f71b4
        public SyncBuffLevelAmountObserver(IEntity entity, SyncBuffLevelAmount amount)
            : base(entity, amount)
        {
            _buffModel = amount.GetBuffModel(entity);
        }

        // PORTED_RVA: 0x47f7238
        public override void Attach()
        {
            if (_buffModel != null)
            {
                _buffModel.Changed += OnBuffChanged;
            }
        }

        // PORTED_RVA: 0x47f72c8
        public override void Detach()
        {
            if (_buffModel != null)
            {
                _buffModel.Changed -= OnBuffChanged;
            }
        }

        // PORTED_RVA: 0x47f7358
        private void OnBuffChanged()
        {
            CallChanged();
        }
    }
}
