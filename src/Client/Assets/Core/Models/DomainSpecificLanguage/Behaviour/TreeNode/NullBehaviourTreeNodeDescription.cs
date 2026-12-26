// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.NullBehaviourTreeNodeDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class NullBehaviourTreeNodeDescription : BehaviourTreeNodeDescription<NullBehaviourTreeNode>
    {
        // PORTED_RVA: 0x4699084
        public NullBehaviourTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
