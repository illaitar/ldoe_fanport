// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerSpawnGroupPlan
using System.Collections.Generic;

namespace LocalPackages.Producer.Common.Descriptions
{
    public sealed class ProducerSpawnGroupPlan
    {
        // PORTED_RVA: 0x44d445c
        public string Group { get; }

        // PORTED_RVA: 0x44d4464
        public int Total { get; }

        // PORTED_RVA: 0x44d446c
        public int Spawners { get; }

        // PORTED_RVA: 0x44d4474
        public IReadOnlyList<ProducerPlannedSpawn> BoundCounts { get; }

        // PORTED_RVA: 0x44d447c
        public IReadOnlyList<string> BoundGroups { get; }

        // PORTED_RVA: 0x44d43e8
        public ProducerSpawnGroupPlan(string group, int total, int spawners, IReadOnlyList<ProducerPlannedSpawn> boundCounts, IReadOnlyList<string> boundGroups)
        {
            Group = group;
            Total = total;
            Spawners = spawners;
            BoundCounts = boundCounts;
            BoundGroups = boundGroups;
        }
    }
}
