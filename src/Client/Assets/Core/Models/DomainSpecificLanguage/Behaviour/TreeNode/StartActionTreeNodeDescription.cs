// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.StartActionTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class StartActionTreeNodeDescription : BehaviourTreeNodeDescription<StartActionTreeNode>
    {
        // PORTED_RVA: 0x46a31d4
        public string ActionId { get; }

        // PORTED_RVA: 0x46a31dc
        public StartActionTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ActionId = descrNode.GetString("action_id", string.Empty);
        }
    }
}
