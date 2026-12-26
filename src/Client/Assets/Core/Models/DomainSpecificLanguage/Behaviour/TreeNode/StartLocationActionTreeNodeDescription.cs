// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.StartLocationActionTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class StartLocationActionTreeNodeDescription : BehaviourTreeNodeDescription<StartLocationActionTreeNode>
    {
        // PORTED_RVA: 0x46a34dc
        public string ActionId { get; }

        // PORTED_RVA: 0x46a34e4
        public StartLocationActionTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ActionId = descrNode.GetString("action_id", string.Empty);
        }
    }
}
