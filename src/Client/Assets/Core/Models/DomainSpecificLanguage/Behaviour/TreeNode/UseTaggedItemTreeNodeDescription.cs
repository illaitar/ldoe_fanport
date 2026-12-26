// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.UseTaggedItemTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class UseTaggedItemTreeNodeDescription : BehaviourTreeNodeDescription<UseTaggedItemTreeNode>
    {
        // PORTED_RVA: 0x46a576c
        public HashSet<string> Tags { get; }

        // PORTED_RVA: 0x46a5774
        public UseTaggedItemTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Tags = descrNode.GetHashSetString("tags");
        }
    }
}
