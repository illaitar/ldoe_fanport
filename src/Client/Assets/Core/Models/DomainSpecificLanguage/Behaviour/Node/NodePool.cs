// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node.NodePool
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.Node
{
    public static class NodePool
    {
        private static readonly Dictionary<Type, Queue<IBehaviourNode>> Pool = new Dictionary<Type, Queue<IBehaviourNode>>();

        // PORTED_RVA: 0x6751ad8
        public static T GetNode<T>(ICreateBehaviourNode description) where T : IBehaviourNode
        {
            if (!Pool.TryGetValue(typeof(T), out Queue<IBehaviourNode> queue))
            {
                queue = new Queue<IBehaviourNode>();
                Pool.Add(typeof(T), queue);
            }

            IBehaviourNode node = queue.Count > 0 ? queue.Dequeue() : description.CreateNode();
            return (T)node;
        }

        // PORTED_RVA: 0x46cd2d0
        public static void ReleaseNode(IBehaviourNode node)
        {
            Pool[node.GetType()].Enqueue(node);
        }

        // PORTED_RVA: 0x46cd7a8
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Pool.Clear();
        }
    }
}
