// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SelfHitTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SelfHitTreeNodeDescription : BehaviourTreeNodeDescription<SelfHitTreeNode>
    {
        // PORTED_RVA: 0x469e390
        public int Amount { get; }

        // PORTED_RVA: 0x469e398
        public SelfHitTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Amount = descrNode.GetInt("amount", 0);
        }
    }
}
