// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.LookAtTargetTreeNodeDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class LookAtTargetTreeNodeDescription : BehaviourTreeNodeDescription<LookAtTargetTreeNode>
    {
        // PORTED_RVA: 0x4696294
        public LookAtTargetTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
