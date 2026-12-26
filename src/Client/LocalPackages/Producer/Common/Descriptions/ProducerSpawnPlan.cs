// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerSpawnPlan
using System;
using System.Collections.Generic;
using LocalPackages.Producer.Common.Validation;

namespace LocalPackages.Producer.Common.Descriptions
{
    public static class ProducerSpawnPlan
    {
        // PORTED_RVA: 0x44d37c8
        public static bool IsPlanner(string nodeType)
        {
            return ProducerNodeSchema.TryGetDescriptionType(nodeType, out Type descriptionType)
                && typeof(IProducerSpawnPlanner).IsAssignableFrom(descriptionType);
        }

        // PORTED_RVA: 0x44d389c
        public static ProducerSpawnGroupPlan ForGroup(IEnumerable<IProducerTaskDescription> tasks, string group)
        {
            string normalizedGroup = group ?? string.Empty;
            HashSet<string> spawners = new HashSet<string>(StringComparer.Ordinal);
            List<ProducerPlannedSpawn> boundCounts = new List<ProducerPlannedSpawn>();
            List<string> boundGroups = new List<string>();
            int total = 0;

            foreach (IProducerTaskDescription task in tasks ?? Array.Empty<IProducerTaskDescription>())
            {
                if (!(task is IProducerSpawnPlanner planner))
                {
                    continue;
                }

                foreach (ProducerPlannedSpawn spawn in planner.GetPlannedSpawns())
                {
                    if (spawn.IsGroupBound)
                    {
                        if (!boundGroups.Contains(spawn.NodeId))
                        {
                            boundGroups.Add(spawn.NodeId);
                        }

                        continue;
                    }

                    if (!string.Equals(spawn.Group, normalizedGroup, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    spawners.Add(spawn.NodeId ?? string.Empty);
                    if (spawn.IsCountBound)
                    {
                        boundCounts.Add(spawn);
                    }
                    else
                    {
                        total += spawn.Count;
                    }
                }
            }

            return new ProducerSpawnGroupPlan(normalizedGroup, total, spawners.Count, boundCounts, boundGroups);
        }
    }
}
