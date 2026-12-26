// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ClearActionsBehaviourTreeNodeDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ClearActionsBehaviourTreeNodeDescription : BehaviourTreeNodeDescription<ClearActionsBehaviourTreeNode>
    {
        // PORTED_RVA: 0x4681964
        public ClearActionsBehaviourTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
