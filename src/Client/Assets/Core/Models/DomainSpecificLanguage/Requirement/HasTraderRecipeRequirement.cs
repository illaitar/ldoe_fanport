// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.HasTraderRecipeRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Trader;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class HasTraderRecipeRequirement : Requirement
    {
        private readonly string _traderName;
        private readonly HashSet<string> _recipesIds;

        // PORTED_RVA: 0x4762cdc
        public string TraderName => _traderName;

        // PORTED_RVA: 0x4762ce4
        public HasTraderRecipeRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _traderName = descrNode.GetString("trader_name", "common");
            _recipesIds = descrNode.GetHashSetString("recipes_ids");
        }

        // PORTED_RVA: 0x4762dcc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            PlayerTraderModels traders = entity.Get<PlayerTraderModels>("traders");
            if (!traders.HasTrader(_traderName))
            {
                return false;
            }
            IPlayerTraderModel trader = traders.GetTrader(_traderName);
            foreach (string recipeId in _recipesIds)
            {
                if (!trader.HasRecipe(recipeId))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x476306c
        protected override void Validate(IDictionary<string, object> descrNode)
        {
            descrNode.ContainsKey("trader_name");
        }
    }
}
