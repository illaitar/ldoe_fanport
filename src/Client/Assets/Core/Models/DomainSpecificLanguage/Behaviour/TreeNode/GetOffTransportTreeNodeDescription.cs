// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.GetOffTransportTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class GetOffTransportTreeNodeDescription : BehaviourTreeNodeDescription<GetOffTransportTreeNode>
    {
        // PORTED_RVA: 0x468cf08
        public string ActionId { get; }

        // PORTED_RVA: 0x468cf10
        public GetOffTransportTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            ActionId = descrNode.GetString("action_id", "dismount_from_bike");
        }
    }
}
