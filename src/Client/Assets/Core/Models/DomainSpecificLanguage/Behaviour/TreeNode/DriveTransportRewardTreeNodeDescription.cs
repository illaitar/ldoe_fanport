// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DriveTransportRewardTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class DriveTransportRewardTreeNodeDescription : BehaviourTreeNodeDescription<DriveTransportRewardTreeNode>
    {
        // PORTED_RVA: 0x4688448
        public IReward Reward { get; }

        // PORTED_RVA: 0x4688450
        public DriveTransportRewardTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }
    }
}
