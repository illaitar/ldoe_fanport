// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.CounterBehaviourTreeNodeDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class CounterBehaviourTreeNodeDescription : WrappedBehaviourTreeNodeDescription<CounterBehaviourTreeNode>
    {
        // PORTED_RVA: 0x4683aa4
        public int Count { get; }

        // PORTED_RVA: 0x4683aac
        public CounterBehaviourTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Count = descrNode.GetInt("count", 0);
        }
    }
}
