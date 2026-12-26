// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.RequirementElseTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class RequirementElseTreeNodeDescription : RequirementTreeNodeDescription<RequirementElseTreeNode>
    {
        // PORTED_RVA: 0x469e098
        public IBehaviourTreeNodeDescription ElseNode { get; }

        // PORTED_RVA: 0x469e0a0
        public RequirementElseTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ElseNode = BuildTypedDescription<IBehaviourTreeNodeDescription>(descrNode.GetNode("else_node"));
        }
    }
}
