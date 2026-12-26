// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.TsNowAmountObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class TsNowAmountObserver : AmountObserver<IAmount>
    {
        // PORTED_RVA: 0x47f7bbc
        public TsNowAmountObserver(IEntity entity, IAmount amount)
            : base(entity, amount)
        {
        }

        // PORTED_RVA: 0x47f7c1c
        public override void Attach()
        {
            _entity.Context.ModelView.SecondsRate.OnTick += OnTick;
        }

        // PORTED_RVA: 0x47f7d24
        public override void Detach()
        {
            _entity.Context.ModelView.SecondsRate.OnTick -= OnTick;
        }

        // PORTED_RVA: 0x47f7e2c
        private void OnTick()
        {
            CallChanged();
        }
    }
}
