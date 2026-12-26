// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.UseItemTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class UseItemTreeNodeDescription : BehaviourTreeNodeDescription<UseItemTreeNode>
    {
        // PORTED_RVA: 0x46a5000
        public string Item { get; }

        // PORTED_RVA: 0x46a5008
        public UseItemTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Item = descrNode.GetString("item", string.Empty);
        }
    }
}
