// PORTED_CLASS: Models.LocationGeneratorSpacePartitionZones.LocationGeneratorSpacePartitionZones
using System;
using System.Collections.Generic;
using Models.LocationGeneratorSpacePartitionZone;

namespace Models.LocationGeneratorSpacePartitionZones
{
    public class LocationGeneratorSpacePartitionZones : ILocationGeneratorSpacePartitionZones
    {
        private readonly IList<ILocationGeneratorSpacePartitionZone> _zones;

        // PORTED_RVA: 0x8c0c628
        public int ZonesCount => _zones.Count;

        // PORTED_RVA: 0x8c0c5ac
        public LocationGeneratorSpacePartitionZones(IList<ILocationGeneratorSpacePartitionZone> zones)
        {
            if (zones == null)
            {
                throw new ArgumentException("wrong zones argument");
            }
            _zones = zones;
        }

        // PORTED_RVA: 0x8c0c6c8
        public int GetFreeCellsCount(int zoneIndex, int layerIndex)
        {
            return GetZone(zoneIndex).GetFreeCellsCount(layerIndex);
        }

        // PORTED_RVA: 0x8c0c830
        public int GetCellId(int zoneIndex, int layerIndex, int index)
        {
            return GetZone(zoneIndex).GetCellId(layerIndex, index);
        }

        // PORTED_RVA: 0x8c0c8fc
        public void OccupyCell(int layerIndex, int id)
        {
            for (int i = 0; i < _zones.Count; i++)
            {
                GetZone(i).OccupyCell(layerIndex, id);
            }
        }

        // PORTED_RVA: 0x8c0c788
        private ILocationGeneratorSpacePartitionZone GetZone(int zoneIndex)
        {
            return _zones[zoneIndex];
        }
    }
}
