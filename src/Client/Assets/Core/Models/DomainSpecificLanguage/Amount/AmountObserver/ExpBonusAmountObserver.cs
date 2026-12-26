// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.ExpBonusAmountObserver
using Assets.Core.Models.Entity;
using LdoeClient.Models;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class ExpBonusAmountObserver : AmountObserver<ExpBonusTsAmount>
    {
        private readonly IUserModel _userModel;

        // PORTED_RVA: 0x47f0b28
        public ExpBonusAmountObserver(IEntity entity, ExpBonusTsAmount amount)
            : base(entity, amount)
        {
            _userModel = _entity.Context.SyncModels.UserModel;
        }

        // PORTED_RVA: 0x47f0c8c
        public override void Attach()
        {
            _userModel.ExpBonusChanged += ExpBonusChanged;
        }

        // PORTED_RVA: 0x47f0d80
        private void ExpBonusChanged(long oldValue, long newValue)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x47f0dc8
        public override void Detach()
        {
            _userModel.ExpBonusChanged -= ExpBonusChanged;
        }
    }
}
