// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AddLocationPointOfInterestTreeNodeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class AddLocationPointOfInterestTreeNodeDescription : BehaviourTreeNodeDescription<AddLocationPointOfInterestTreeNode>
    {
        // PORTED_RVA: 0x467ea64
        public string Key { get; }

        // PORTED_RVA: 0x467ea6c
        public IPointOfInterest Point { get; }

        // PORTED_RVA: 0x467e960
        public AddLocationPointOfInterestTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", "");
            Point = BuildTypedDescription<IPointOfInterest>(descrNode.GetNode("point"));
        }
    }
}
