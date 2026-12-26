// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TraderHasRewardRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TraderHasRewardRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _itemId;
        private readonly string _traderName;

        // PORTED_RVA: 0x477c7c0
        public string TraderName => _traderName;

        // PORTED_RVA: 0x477c7c8
        public TraderHasRewardRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _itemId = global::Extensions.RawNodeExtension.GetString(descrNode, "item_id", string.Empty);
            _traderName = global::Extensions.RawNodeExtension.GetString(descrNode, "trader_name", "common");
        }

        // PORTED_RVA: 0x477c8cc
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Trader.PlayerTraderModels traders = entity.Get<global::Assets.Core.Models.Trader.PlayerTraderModels>("traders");
            if (!traders.HasTrader(_traderName))
            {
                return false;
            }
            return traders.GetTrader(_traderName).HasReward(_itemId, global::Assets.Core.Manager.GameManager.Instance);
        }

        // PORTED_RVA: 0x477ca9c
        protected override void Validate(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            descrNode.ContainsKey("trader_name");
        }
    }
}
