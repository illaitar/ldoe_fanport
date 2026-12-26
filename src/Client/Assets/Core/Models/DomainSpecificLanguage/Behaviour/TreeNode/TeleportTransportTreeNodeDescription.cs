// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.TeleportTransportTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class TeleportTransportTreeNodeDescription : BehaviourTreeNodeDescription<TeleportTransportTreeNode>
    {
        // PORTED_RVA: 0x46a4184
        public IPointOfInterest Point { get; }

        // PORTED_RVA: 0x46a418c
        public float Rotation { get; }

        // PORTED_RVA: 0x46a4194
        public TeleportTransportTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Point = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("point"));
            Rotation = descrNode.GetFloat("rotation", 0f);
        }
    }
}
