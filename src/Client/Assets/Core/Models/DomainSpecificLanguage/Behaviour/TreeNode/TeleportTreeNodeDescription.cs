// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.TeleportTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class TeleportTreeNodeDescription : BehaviourTreeNodeDescription<TeleportTreeNode>
    {
        // PORTED_RVA: 0x46a447c
        public IPointOfInterest Point { get; }

        // PORTED_RVA: 0x46a4484
        public TeleportTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Point = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("point"));
        }
    }
}
