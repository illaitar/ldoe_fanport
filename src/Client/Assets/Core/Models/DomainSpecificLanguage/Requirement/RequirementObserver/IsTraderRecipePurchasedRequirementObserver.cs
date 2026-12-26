// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IsTraderRecipePurchasedRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Trader;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class IsTraderRecipePurchasedRequirementObserver : RequirementObserver<IsTraderRecipePurchasedRequirement>
    {
        private IPlayerTraderModel _traderModel;

        // PORTED_RVA: 0x47b3f74
        public IsTraderRecipePurchasedRequirementObserver(IEntity entity, IsTraderRecipePurchasedRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b3fd4
        protected override void OnAttach()
        {
            _traderModel = _entity.Get<PlayerTraderModels>("traders").GetTrader(_requirement.TraderName);
            _traderModel.Changed += OnTraderChanged;
        }

        // PORTED_RVA: 0x47b4198
        private void OnTraderChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b41e0
        protected override void OnDetach()
        {
            if (_traderModel != null)
            {
                _traderModel.Changed -= OnTraderChanged;
            }
        }
    }
}
