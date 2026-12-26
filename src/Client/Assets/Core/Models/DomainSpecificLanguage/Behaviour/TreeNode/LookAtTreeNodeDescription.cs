// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.LookAtTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class LookAtTreeNodeDescription : BehaviourTreeNodeDescription<LookAtTreeNode>
    {
        // PORTED_RVA: 0x469651c
        public IPointOfInterest Point { get; }

        // PORTED_RVA: 0x4696524
        public LookAtTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Point = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("point"));
        }
    }
}
