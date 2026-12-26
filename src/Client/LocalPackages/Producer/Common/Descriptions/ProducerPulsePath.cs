// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerPulsePath
using System;
using System.Collections.Generic;
using LocalPackages.Producer.Common.TaskDescriptions;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Common.Descriptions
{
    public static class ProducerPulsePath
    {
        // PORTED_RVA: 0x44d1e3c
        public static HashSet<string> CollectDecisions(IProducerDescription description)
        {
            HashSet<string> decisions = new HashSet<string>();
            string onPulse = GetOnPulse(description);
            if (string.IsNullOrEmpty(onPulse) || description.Tasks == null)
            {
                return decisions;
            }

            Dictionary<string, IProducerTaskDescription> tasksById = new Dictionary<string, IProducerTaskDescription>();
            foreach (IProducerTaskDescription task in description.Tasks)
            {
                if (!string.IsNullOrEmpty(task?.Id))
                {
                    tasksById[task.Id] = task;
                }
            }

            Queue<string> queue = new Queue<string>();
            queue.Enqueue(onPulse);
            while (queue.Count > 0)
            {
                string nodeId = queue.Dequeue();
                if (!tasksById.TryGetValue(nodeId, out IProducerTaskDescription task) || !ProducerNodeSchema.IsPulseDecision(task))
                {
                    continue;
                }

                if (!decisions.Add(nodeId))
                {
                    continue;
                }

                if (description.Connections != null && description.Connections.TryGetValue(nodeId, out IDictionary<string, string> outputs) && outputs != null)
                {
                    foreach (KeyValuePair<string, string> kv in outputs)
                    {
                        if (!string.IsNullOrEmpty(kv.Value))
                        {
                            queue.Enqueue(kv.Value);
                        }
                    }
                }
            }

            return decisions;
        }

        // PORTED_RVA: 0x44d2960
        public static List<ProducerPulseChainEdge> CollectChainEdges(IProducerDescription description, HashSet<string> decisions)
        {
            List<ProducerPulseChainEdge> edges = new List<ProducerPulseChainEdge>();
            string onPulse = GetOnPulse(description);
            if (string.IsNullOrEmpty(onPulse))
            {
                return edges;
            }

            HashSet<string> pulseEnds = CollectPulseEnds(description);
            if (!decisions.Contains(onPulse) && !pulseEnds.Contains(onPulse))
            {
                edges.Add(new ProducerPulseChainEdge(null, null, onPulse));
            }

            if (description.Connections == null)
            {
                return edges;
            }

            foreach (KeyValuePair<string, IDictionary<string, string>> kv in description.Connections)
            {
                if (kv.Value == null || !decisions.Contains(kv.Key))
                {
                    continue;
                }

                foreach (KeyValuePair<string, string> edge in kv.Value)
                {
                    if (!string.IsNullOrEmpty(edge.Value) && !decisions.Contains(edge.Value) && !pulseEnds.Contains(edge.Value))
                    {
                        edges.Add(new ProducerPulseChainEdge(kv.Key, edge.Key, edge.Value));
                    }
                }
            }

            return edges;
        }

        // PORTED_RVA: 0x44d36e8
        public static bool EndsPulse(IProducerTaskDescription task)
        {
            if (task == null)
            {
                return false;
            }

            if (task is EndTaskDescription)
            {
                return true;
            }

            if (task is FinishTaskDescription finish)
            {
                return string.Equals(finish.Outcome, "end", StringComparison.Ordinal);
            }

            return false;
        }

        // PORTED_RVA: 0x44d31fc
        private static HashSet<string> CollectPulseEnds(IProducerDescription description)
        {
            HashSet<string> result = new HashSet<string>();
            if (description.Tasks == null)
            {
                return result;
            }

            foreach (IProducerTaskDescription task in description.Tasks)
            {
                if (!string.IsNullOrEmpty(task?.Id) && EndsPulse(task))
                {
                    result.Add(task.Id);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x44d28ac
        private static string GetOnPulse(IProducerDescription description)
        {
            return description is IProducerBehaviorDescription behavior ? behavior.OnPulse : null;
        }
    }
}
