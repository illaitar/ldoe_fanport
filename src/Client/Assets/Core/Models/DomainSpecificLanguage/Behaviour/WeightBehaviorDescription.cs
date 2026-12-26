// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.WeightBehaviorDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public class WeightBehaviorDescription : Description.Description
    {
        // PORTED_RVA: 0x467e27c
        public float Weight { get; }

        // PORTED_RVA: 0x467e284
        public IBehaviourTreeNodeDescription Behavior { get; }

        // PORTED_RVA: 0x467ad3c
        public WeightBehaviorDescription(IDictionary<string, object> descrNode)
            : base(null, descrNode)
        {
            Weight = descrNode.GetFloat("weight", 0f);
            Behavior = BuildTypedDescription<IBehaviourTreeNodeDescription>(descrNode.GetNode("behavior"));
        }
    }
}
