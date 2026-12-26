// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetSelfAsTargetTreeNodeDescription
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetSelfAsTargetTreeNodeDescription : BehaviourTreeNodeDescription<SetSelfAsTargetTreeNode>
    {
        // PORTED_RVA: 0x469ea24
        public SetSelfAsTargetTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }
    }
}
