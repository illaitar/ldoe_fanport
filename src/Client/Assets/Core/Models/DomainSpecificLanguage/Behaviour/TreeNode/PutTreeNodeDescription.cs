// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.PutTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class PutTreeNodeDescription : BehaviourTreeNodeDescription<PutTreeNode>
    {
        // PORTED_RVA: 0x469bcf4
        public HashSet<string> Items { get; }

        // PORTED_RVA: 0x469bc18
        public PutTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Items = new HashSet<string>(descrNode.GetStringList("items"));
        }
    }
}
