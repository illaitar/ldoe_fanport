// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerPlannedSpawn
using System;

namespace LocalPackages.Producer.Common.Descriptions
{
    public readonly struct ProducerPlannedSpawn
    {
        // PORTED_RVA: 0x5f212c8
        public string NodeId { get; }

        // PORTED_RVA: 0x5f212d0
        public string Group { get; }

        // PORTED_RVA: 0x5f212d8
        public bool IsGroupBound { get; }

        // PORTED_RVA: 0x5f212e0
        public string EntityId { get; }

        // PORTED_RVA: 0x5f212e8
        public int Count { get; }

        // PORTED_RVA: 0x5f212f0
        public bool IsCountBound { get; }

        // PORTED_RVA: 0x5f212f8
        public string CountPath { get; }

        // PORTED_RVA: 0x5f211d0
        public ProducerPlannedSpawn(string nodeId, string group, bool isGroupBound, string entityId, int count, bool isCountBound, string countPath)
        {
            NodeId = nodeId;
            Group = group ?? string.Empty;
            IsGroupBound = isGroupBound;
            EntityId = entityId;
            Count = Math.Max(count, 0);
            IsCountBound = isCountBound;
            CountPath = countPath;
        }
    }
}
