// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetStatTreeNodeDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetStatTreeNodeDescription : StatTreeNodeDescription<SetStatTreeNode>
    {
        // PORTED_RVA: 0x469ec3c
        public SetStatTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
