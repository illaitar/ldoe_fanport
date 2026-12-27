// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.NodeConditionPool
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public static class NodeConditionPool
    {
        private static readonly Dictionary<Type, Queue<IBehaviourNodeCondition>> Pool;

        // PORTED_RVA: 0x6751568
        public static T GetNode<T>(ICreateBehaviourNodeCondition description) where T : IBehaviourNodeCondition
        {
            if (!Pool.TryGetValue(typeof(T), out Queue<IBehaviourNodeCondition> queue))
            {
                queue = new Queue<IBehaviourNodeCondition>();
                Pool.Add(typeof(T), queue);
            }

            IBehaviourNodeCondition node = queue.Count > 0 ? queue.Dequeue() : description.CreateNodeCondition();
            return (T)node;
        }

        // PORTED_RVA: 0x46c48f8
        public static void ReleaseNode(IBehaviourNodeCondition node)
        {
            Type type = node.GetType();
            if (!Pool.TryGetValue(type, out Queue<IBehaviourNodeCondition> queue))
            {
                queue = new Queue<IBehaviourNodeCondition>();
                Pool.Add(type, queue);
            }

            queue.Enqueue(node);
        }

        // PORTED_RVA: 0x46c49b0
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Pool.Clear();
        }

        // PORTED_RVA: 0x46c4a28
        static NodeConditionPool()
        {
            Pool = new Dictionary<Type, Queue<IBehaviourNodeCondition>>();
        }
    }
}
