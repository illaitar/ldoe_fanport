// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetTargetPlayerTreeNodeDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetTargetPlayerTreeNodeDescription : BehaviourTreeNodeDescription<SetTargetPlayerTreeNode>
    {
        // PORTED_RVA: 0x469ff60
        public SetTargetPlayerTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
