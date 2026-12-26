// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.ExternalTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class ExternalTreeNodeDescription : BehaviourTreeNodeDescription<ExternalTreeNode>
    {
        // PORTED_RVA: 0x4689ea8
        public string Node { get; }

        // PORTED_RVA: 0x4689eb0
        public ExternalTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Node = descrNode.GetString("node", string.Empty);
        }
    }
}
