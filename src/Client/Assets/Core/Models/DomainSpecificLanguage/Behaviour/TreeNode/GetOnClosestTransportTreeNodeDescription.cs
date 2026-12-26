// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.GetOnClosestTransportTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class GetOnClosestTransportTreeNodeDescription : BehaviourTreeNodeDescription<DriveClosestTransportTreeNode>
    {
        // PORTED_RVA: 0x468cfbc
        public string Transport { get; }

        // PORTED_RVA: 0x468cfc4
        public GetOnClosestTransportTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Transport = descrNode.GetString("transport", string.Empty);
        }
    }
}
