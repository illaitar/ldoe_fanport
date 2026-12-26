// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetToolTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetToolTreeNodeDescription : BehaviourTreeNodeDescription<SetToolTreeNode>
    {
        // PORTED_RVA: 0x46a0030
        // PORTED_RVA: 0x46a0038
        public string Tool { get; private set; }

        // PORTED_RVA: 0x46a0040
        public SetToolTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Tool = descrNode.GetString("tool", string.Empty);
        }
    }
}
