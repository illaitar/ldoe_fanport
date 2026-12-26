// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AddPointOfInterestTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class AddPointOfInterestTreeNodeDescription : BehaviourTreeNodeDescription<AddPointOfInterestTreeNode>
    {
        // PORTED_RVA: 0x467ecac
        public string Key { get; }

        // PORTED_RVA: 0x467ecb4
        public IPointOfInterest Point { get; }

        // PORTED_RVA: 0x467eba8
        public AddPointOfInterestTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", "");
            Point = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("point"));
        }
    }
}
