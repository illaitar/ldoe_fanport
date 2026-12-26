// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.TraderHasPriceRequirementObserver
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class TraderHasPriceRequirementObserver : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RequirementObserver<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TraderHasPriceRequirement>
    {
        private global::Assets.Core.Models.Trader.IPlayerTraderModel _traderModel;

        // PORTED_RVA: 0x47c4ad8
        public TraderHasPriceRequirementObserver(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.TraderHasPriceRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c4b38
        protected override void OnAttach()
        {
            _traderModel = _entity.Get<global::Assets.Core.Models.Trader.PlayerTraderModels>("traders").GetTrader(_requirement.TraderName);
            _traderModel.Changed += OnTraderChanged;
        }

        // PORTED_RVA: 0x47c4cfc
        private void OnTraderChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47c4d44
        protected override void OnDetach()
        {
            if (_traderModel != null)
            {
                _traderModel.Changed -= OnTraderChanged;
            }
        }
    }
}
