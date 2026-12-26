// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TraderHasPriceRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TraderHasPriceRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _itemId;
        private readonly string _traderName;

        // PORTED_RVA: 0x477c460
        public string TraderName => _traderName;

        // PORTED_RVA: 0x477c468
        public TraderHasPriceRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _itemId = global::Extensions.RawNodeExtension.GetString(descrNode, "item_id", string.Empty);
            _traderName = global::Extensions.RawNodeExtension.GetString(descrNode, "trader_name", "common");
        }

        // PORTED_RVA: 0x477c56c
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Trader.PlayerTraderModels traders = entity.Get<global::Assets.Core.Models.Trader.PlayerTraderModels>("traders");
            if (!traders.HasTrader(_traderName))
            {
                return false;
            }
            return traders.GetTrader(_traderName).HasPrice(_itemId);
        }

        // PORTED_RVA: 0x477c704
        protected override void Validate(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            descrNode.ContainsKey("trader_name");
        }
    }
}
