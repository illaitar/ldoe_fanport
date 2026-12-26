// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RewardTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RewardTreeNodeDescription : BehaviourTreeNodeDescription<PlayerRewardTreeNode>
    {
        // PORTED_RVA: 0x469e150
        public IReward Reward { get; }

        // PORTED_RVA: 0x469e158
        public RewardTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }
    }
}
