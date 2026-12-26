// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DeactivateStateTreeNodeDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class DeactivateStateTreeNodeDescription : StateTreeNodeDescription<DeactivateStateTreeNode>
    {
        // PORTED_RVA: 0x4683e0c
        public DeactivateStateTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
