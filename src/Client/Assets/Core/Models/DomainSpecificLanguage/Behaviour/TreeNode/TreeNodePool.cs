// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.TreeNodePool
using System;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public static class TreeNodePool
    {
        // PORTED_RVA: 0x46a4664
        private static readonly Dictionary<Type, Queue<IBehaviourTreeNode>> Pool = new Dictionary<Type, Queue<IBehaviourTreeNode>>();

        // PORTED_RVA: 0x6881574
        public static T GetNode<T>(ICreateBehaviourTreeNode description) where T : IBehaviourTreeNode
        {
            Type type = typeof(T);
            if (!Pool.TryGetValue(type, out Queue<IBehaviourTreeNode> queue))
            {
                queue = new Queue<IBehaviourTreeNode>();
                Pool.Add(type, queue);
            }

            IBehaviourTreeNode node = queue.Count > 0 ? queue.Dequeue() : description.CreateNode();
            return (T)node;
        }

        // PORTED_RVA: 0x46a4534
        public static void ReleaseNode(IBehaviourTreeNode node)
        {
            Pool[node.GetType()].Enqueue(node);
        }

        // PORTED_RVA: 0x46a45ec
        private static void ResetStatics()
        {
            Pool.Clear();
        }
    }
}
