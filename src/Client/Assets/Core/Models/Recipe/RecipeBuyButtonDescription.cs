// PORTED_CLASS: Assets.Core.Models.Recipe.RecipeBuyButtonDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Recipe
{
    public class RecipeBuyButtonDescription
    {
        public IReward LearnReward { get; }
        public IReward BuyReward { get; }
        public bool CanBuy { get; }
        public bool NeedUpdate { get; }
        public IRequirement BuyRequirement { get; }
        public IAmount ButtonTimeoutTsAmount { get; }

        // PORTED_RVA: 0x5c45c54
        public RecipeBuyButtonDescription(IDictionary<string, object> descrNode)
        {
            CanBuy = descrNode.GetBool("can_buy");
            NeedUpdate = descrNode.GetBool("need_update");
            BuyRequirement = BuildRequirement(descrNode.TryGetNode("buy_requirement"));
            LearnReward = BuildReward(descrNode.TryGetNode("learn_reward"));
            BuyReward = BuildReward(descrNode.TryGetNode("buy_reward"));
            ButtonTimeoutTsAmount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("button_timeout_ts_amount", 0));
        }

        // PORTED_RVA: 0x5c46020
        private IReward BuildReward(IDictionary<string, object> rewardNode)
        {
            return FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type"), rewardNode);
        }

        // PORTED_RVA: 0x5c45ee0
        private IRequirement BuildRequirement(IDictionary<string, object> requirementNode)
        {
            return FactoryManager.Factory.Build<IRequirement>(requirementNode.GetString("type"), requirementNode);
        }
    }
}
