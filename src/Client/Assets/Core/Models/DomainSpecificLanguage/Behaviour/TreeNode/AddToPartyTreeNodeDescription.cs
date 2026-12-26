// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AddToPartyTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class AddToPartyTreeNodeDescription : BehaviourTreeNodeDescription<AddToPartyTreeNode>
    {
        // PORTED_RVA: 0x467efb0
        public string Party { get; }

        // PORTED_RVA: 0x467efb8
        public AddToPartyTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Party = descrNode.GetString("party", "");
        }
    }
}
