// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.TryAddPointOfInterestTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class TryAddPointOfInterestTreeNodeDescription : BehaviourTreeNodeDescription<TryAddPointOfInterestTreeNode>
    {
        // PORTED_RVA: 0x46a4950
        public string Key { get; }

        // PORTED_RVA: 0x46a4958
        public IPointOfInterest Point { get; }

        // PORTED_RVA: 0x46a484c
        public TryAddPointOfInterestTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
            Point = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("point"));
        }
    }
}
