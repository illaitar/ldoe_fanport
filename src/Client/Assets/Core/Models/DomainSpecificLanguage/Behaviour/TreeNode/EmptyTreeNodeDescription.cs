// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.EmptyTreeNodeDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class EmptyTreeNodeDescription : BehaviourTreeNodeDescription<SetLastHitTargetTreeNode>
    {
        // PORTED_RVA: 0x4688890
        public EmptyTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
