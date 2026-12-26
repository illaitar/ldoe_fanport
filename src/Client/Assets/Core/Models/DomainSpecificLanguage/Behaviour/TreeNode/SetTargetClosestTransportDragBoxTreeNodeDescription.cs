// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetTargetClosestTransportDragBoxTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetTargetClosestTransportDragBoxTreeNodeDescription : BehaviourTreeNodeDescription<SetTargetClosestTransportDragBoxTreeNode>
    {
        // PORTED_RVA: 0x469f8d0
        public string TransportType { get; }

        // PORTED_RVA: 0x469f8d8
        public SetTargetClosestTransportDragBoxTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            TransportType = descrNode.GetString("transport_type", string.Empty);
        }
    }
}
