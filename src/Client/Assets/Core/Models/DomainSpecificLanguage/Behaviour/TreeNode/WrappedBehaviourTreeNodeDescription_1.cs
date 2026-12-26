// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.WrappedBehaviourTreeNodeDescription`1
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class WrappedBehaviourTreeNodeDescription<T> : BehaviourTreeNodeDescription<T>, IBehaviourTreeNodeWrapper where T : class, IBehaviourTreeNode, new()
    {
        // PORTED_RVA: 0x810eba8
        public IBehaviourTreeNodeDescription Node { get; }

        // PORTED_RVA: 0x810eb00
        protected WrappedBehaviourTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Node = BuildTypedDescription<IBehaviourTreeNodeDescription>(descrNode.GetNode("node"));
        }
    }
}
