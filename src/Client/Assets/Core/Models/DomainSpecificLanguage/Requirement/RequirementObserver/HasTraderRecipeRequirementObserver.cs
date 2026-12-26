// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.HasTraderRecipeRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Trader;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class HasTraderRecipeRequirementObserver : RequirementObserver<HasTraderRecipeRequirement>
    {
        private IPlayerTraderModel _traderModel;

        // PORTED_RVA: 0x47b08f4
        public HasTraderRecipeRequirementObserver(IEntity entity, HasTraderRecipeRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b0954
        protected override void OnAttach()
        {
            _traderModel = _entity.Get<PlayerTraderModels>("traders").GetTrader(_requirement.TraderName);
            _traderModel.Changed += OnTraderChanged;
        }

        // PORTED_RVA: 0x47b0b18
        private void OnTraderChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b0b60
        protected override void OnDetach()
        {
            if (_traderModel != null)
            {
                _traderModel.Changed -= OnTraderChanged;
            }
        }
    }
}
