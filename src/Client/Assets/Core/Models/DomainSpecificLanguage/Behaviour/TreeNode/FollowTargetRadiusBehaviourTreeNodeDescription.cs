// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.FollowTargetRadiusBehaviourTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class FollowTargetRadiusBehaviourTreeNodeDescription : FollowTargetBehaviourTreeNodeDescriptionBase<FollowTargetRadiusBehaviourTreeNode>
    {
        // PORTED_RVA: 0x468b744
        public float Radius { get; }

        // PORTED_RVA: 0x468b74c
        public FollowTargetRadiusBehaviourTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Radius = descrNode.GetFloat("radius", 0f);
        }
    }
}
