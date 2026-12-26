// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.PointsGroupCapacity
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class PointsGroupCapacity
    {
        private readonly Dictionary<string, int> _reservedByGroup;

        // PORTED_RVA: 0x5e171b0
        public void Clear()
        {
            _reservedByGroup.Clear();
        }

        // PORTED_RVA: 0x5e17200
        public bool TryReserve(string groupId, int freePointsCount)
        {
            _reservedByGroup.TryGetValue(groupId, out int reserved);
            if (reserved < freePointsCount)
            {
                _reservedByGroup[groupId] = reserved + 1;
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x5e172b0
        public PointsGroupCapacity()
        {
            _reservedByGroup = new Dictionary<string, int>();
        }
    }
}
