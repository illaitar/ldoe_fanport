// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SharePartyTargetTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SharePartyTargetTreeNodeDescription : BehaviourTreeNodeDescription<SharePartyTargetTreeNode>
    {
        // PORTED_RVA: 0x46a0958
        public HashSet<string> Parties { get; }

        // PORTED_RVA: 0x46a0960
        public SharePartyTargetTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Parties = descrNode.GetHashSetString("parties");
        }
    }
}
