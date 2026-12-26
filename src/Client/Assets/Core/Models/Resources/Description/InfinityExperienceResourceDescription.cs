// PORTED_CLASS: Assets.Core.Models.Resources.Description.InfinityExperienceResourceDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.Resources.Description
{
    public class InfinityExperienceResourceDescription : ExperienceResourceDescription
    {
        // PORTED_RVA: 0x5c3f8c0
        public IAmount InfinityLevelExperienceAmount { get; }

        // PORTED_RVA: 0x5c3f8c8
        public IReward InfinityLevelReward { get; }

        // PORTED_RVA: 0x5c3f8d0
        public InfinityExperienceResourceDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            InfinityLevelExperienceAmount = BuildTypedDescription<IAmount>(descrNode.GetValue("infinity_level_experience_amount", int.MaxValue));
            IDictionary<string, object> rewardNode = descrNode.TryGetNode("infinity_level_reward");
            InfinityLevelReward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", "empty"), rewardNode);
        }
    }
}
