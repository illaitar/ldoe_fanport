// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.TraderHasRewardRequirementObserver
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class TraderHasRewardRequirementObserver : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RequirementObserver<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TraderHasRewardRequirement>
    {
        private global::Assets.Core.Models.Trader.IPlayerTraderModel _traderModel;

        // PORTED_RVA: 0x47c4e44
        public TraderHasRewardRequirementObserver(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TraderHasRewardRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c4ea4
        protected override void OnAttach()
        {
            _traderModel = _entity.Get<global::Assets.Core.Models.Trader.PlayerTraderModels>("traders").GetTrader(_requirement.TraderName);
            _traderModel.Changed += OnTraderChanged;
            _traderModel.RecipeRewardItemsChanged += OnTraderChanged;
        }

        // PORTED_RVA: 0x47c50f4
        private void OnTraderChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47c513c
        protected override void OnDetach()
        {
            if (_traderModel != null)
            {
                _traderModel.Changed -= OnTraderChanged;
                _traderModel.RecipeRewardItemsChanged -= OnTraderChanged;
            }
        }
    }
}
