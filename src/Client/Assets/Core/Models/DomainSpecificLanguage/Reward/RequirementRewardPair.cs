// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RequirementRewardPair
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RequirementRewardPair
    {
        // PORTED_RVA: 0x47176dc
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x47176e4
        public IReward Reward { get; }

        // PORTED_RVA: 0x47176ec
        public RequirementRewardPair(IDictionary<string, object> descrNode)
        {
            Requirement = FactoryManager.Factory.Build<IRequirement>(descrNode.TryGetNode("requirement"));
            IDictionary<string, object> rewardNode = descrNode.TryGetNode("reward");
            Reward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", ""), rewardNode);
        }
    }
}
