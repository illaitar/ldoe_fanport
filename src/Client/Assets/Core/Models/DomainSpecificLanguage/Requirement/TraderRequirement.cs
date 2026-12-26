// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TraderRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class TraderRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _traderName;

        // PORTED_RVA: 0x477cb58
        public TraderRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _traderName = global::Extensions.RawNodeExtension.GetString(descrNode, "trader_name", "common");
        }

        // PORTED_RVA: 0x477cc08
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            global::Assets.Core.Models.Trader.PlayerTraderModels traders = entity.Get<global::Assets.Core.Models.Trader.PlayerTraderModels>("traders");
            if (!traders.HasTrader(_traderName))
            {
                return false;
            }
            return traders.GetTrader(_traderName).Trader != null;
        }

        // PORTED_RVA: 0x477cd98
        protected override void Validate(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            descrNode.ContainsKey("trader_name");
        }
    }
}
