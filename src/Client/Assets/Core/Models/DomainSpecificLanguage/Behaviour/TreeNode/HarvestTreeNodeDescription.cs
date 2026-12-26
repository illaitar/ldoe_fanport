// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.HarvestTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class HarvestTreeNodeDescription : BehaviourTreeNodeDescription<HarvestTreeNode>
    {
        // PORTED_RVA: 0x4693fec
        public List<string> Resources { get; }

        // PORTED_RVA: 0x4693ff4
        public float Distance { get; }

        // PORTED_RVA: 0x4693ffc
        public HarvestTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Resources = descrNode.GetStringList("resources");
            Distance = descrNode.GetFloat("distance", 0f);
        }
    }
}
