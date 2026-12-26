// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.StraightFollowTargetBehaviourTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class StraightFollowTargetBehaviourTreeNodeDescription : BehaviourTreeNodeDescription<StraightFollowTargetBehaviourTreeNode>
    {
        // PORTED_RVA: 0x46a3964
        public bool IgnoreNavMesh { get; }

        // PORTED_RVA: 0x46a396c
        public StraightFollowTargetBehaviourTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IgnoreNavMesh = descrNode.GetBool("ignore_navmesh", false);
        }
    }
}
