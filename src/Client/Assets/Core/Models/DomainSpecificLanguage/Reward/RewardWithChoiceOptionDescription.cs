// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardWithChoiceOptionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class RewardWithChoiceOptionDescription
    {
        // PORTED_RVA: 0x471bbb4
        public string Id { get; }

        // PORTED_RVA: 0x471bbbc
        public IReward Reward { get; }

        // PORTED_RVA: 0x471bbc4
        public bool HasServerReward { get; }

        // PORTED_RVA: 0x471b948
        public RewardWithChoiceOptionDescription(IDictionary<string, object> descrNode)
        {
            Id = descrNode.GetString("id", "");
            HasServerReward = descrNode.GetBool("has_server_reward", false);
            IDictionary<string, object> rewardNode = descrNode.GetNode("reward");
            Reward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", ""), rewardNode);
        }
    }
}
