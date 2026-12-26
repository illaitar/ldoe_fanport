// PORTED_CLASS: LocalPackages.Producer.Common.Validation.ProducerReferenceCycle
using System;
using System.Collections.Generic;
using LocalPackages.Producer.Common.Descriptions;

namespace LocalPackages.Producer.Common.Validation
{
    public static class ProducerReferenceCycle
    {
        // PORTED_RVA: 0x5f1f014
        public static bool LeadsBackToTheValidatedProducer(IProducerNodeValidationContext context, string producerId, out string path)
        {
            path = null;
            string rootId = context?.Producer?.Id;
            if (string.IsNullOrWhiteSpace(producerId) || string.IsNullOrWhiteSpace(rootId))
            {
                return false;
            }

            if (string.Equals(producerId, rootId, StringComparison.Ordinal))
            {
                path = rootId + " -> " + rootId;
                return true;
            }

            HashSet<string> visited = new HashSet<string>(StringComparer.Ordinal) { rootId };
            Queue<List<string>> queue = new Queue<List<string>>();
            queue.Enqueue(new List<string> { rootId, producerId });

            while (queue.Count > 0)
            {
                List<string> currentPath = queue.Dequeue();
                string currentId = currentPath[currentPath.Count - 1];
                if (!visited.Add(currentId))
                {
                    continue;
                }

                if (!context.TryGetProducer(currentId, out IProducerDescription producer) || producer?.Tasks == null)
                {
                    continue;
                }

                foreach (IProducerTaskDescription task in producer.Tasks)
                {
                    if (!(task is IProducerReferencingNode referencingNode))
                    {
                        continue;
                    }

                    foreach (string nextId in referencingNode.ReferencedProducerIds)
                    {
                        if (string.IsNullOrWhiteSpace(nextId))
                        {
                            continue;
                        }

                        if (string.Equals(nextId, rootId, StringComparison.Ordinal))
                        {
                            currentPath.Add(rootId);
                            path = string.Join(" -> ", currentPath);
                            return true;
                        }

                        List<string> nextPath = new List<string>(currentPath) { nextId };
                        queue.Enqueue(nextPath);
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x5f1fd54
        public static void Report(IProducerNodeValidationContext context, string producerId, string fieldPath, string nodeLabel)
        {
            if (LeadsBackToTheValidatedProducer(context, producerId, out string path))
            {
                context.ErrorAt(
                    "producer-reference-cycle",
                    fieldPath,
                    nodeLabel + ": продюсер '" + producerId + "' снова запускает этот же продюсер: " + path);
            }
        }
    }
}
