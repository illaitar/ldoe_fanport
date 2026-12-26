// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.LocationRewardTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class LocationRewardTreeNodeDescription : BehaviourTreeNodeDescription<LocationRewardTreeNode>
    {
        // PORTED_RVA: 0x4695f98
        public IReward Reward { get; }

        // PORTED_RVA: 0x4695fa0
        public LocationRewardTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }
    }
}
