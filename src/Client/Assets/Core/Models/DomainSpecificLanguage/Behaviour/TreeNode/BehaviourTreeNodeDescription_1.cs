// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.BehaviourTreeNodeDescription`1
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class BehaviourTreeNodeDescription<T> : TypedDescription, IBehaviourTreeNodeDescription, ITypedDescription, IDescription, Identified.IIdentified, global::Core.Models.Typed.ITyped, ICreateBehaviourTreeNode
        where T : class, IBehaviourTreeNode, new()
    {
        // PORTED_RVA: 0x7fa0520
        protected BehaviourTreeNodeDescription(IDictionary<string, object> descrNode)
            : base(null, descrNode)
        {
        }

        // PORTED_RVA: 0x7fa0530
        public IBehaviourTreeNode GetNode()
        {
            T node = TreeNodePool.GetNode<T>(this);
            node.SetDescription(this);
            return node;
        }

        // PORTED_RVA: 0x7fa0624
        public void ReleaseNode(IBehaviourTreeNode node)
        {
            TreeNodePool.ReleaseNode(node);
        }

        // PORTED_RVA: 0x7fa067c
        IBehaviourTreeNode ICreateBehaviourTreeNode.CreateNode()
        {
            return new T();
        }
    }
}
