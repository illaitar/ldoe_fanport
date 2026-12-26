// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.IsTraderRecipePurchasedRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Trader;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class IsTraderRecipePurchasedRequirement : Requirement
    {
        private readonly string _traderName;
        private readonly string _recipeId;

        // PORTED_RVA: 0x4767678
        public string TraderName => _traderName;

        // PORTED_RVA: 0x4767680
        public IsTraderRecipePurchasedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _traderName = descrNode.GetString("trader_name", "common");
            _recipeId = descrNode.GetString("recipe_id", "");
        }

        // PORTED_RVA: 0x4767784
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            PlayerTraderModels traders = entity.Get<PlayerTraderModels>("traders");
            if (!traders.HasTrader(_traderName))
            {
                return false;
            }
            return traders.GetTrader(_traderName).IsRecipePurchased(_recipeId);
        }
    }
}
