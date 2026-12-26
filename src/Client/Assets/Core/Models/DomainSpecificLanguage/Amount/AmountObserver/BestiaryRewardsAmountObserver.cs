// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.BestiaryRewardsAmountObserver
using Assets.Core.Models.Entity;
using Client.Models.Bestiary;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public class BestiaryRewardsAmountObserver : AmountObserver<BestiaryRewardsAmount>
    {
        private readonly BestiaryModel _bestiaryModel;

        // PORTED_RVA: 0x47ef3a0
        public BestiaryRewardsAmountObserver(IEntity entity, BestiaryRewardsAmount amount)
            : base(entity, amount)
        {
            _bestiaryModel = entity.Context.Player.EventModelStorage.GetModel<BestiaryModel>("animals_bestiary");
        }

        // PORTED_RVA: 0x47ef4d0
        public override void Attach()
        {
            _bestiaryModel.Changed += BestiaryChanged;
        }

        // PORTED_RVA: 0x47ef560
        public override void Detach()
        {
            _bestiaryModel.Changed -= BestiaryChanged;
        }

        // PORTED_RVA: 0x47ef5f0
        private void BestiaryChanged()
        {
            CallChanged();
        }
    }
}
