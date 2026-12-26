// PORTED_CLASS: Models.LocationGeneratorSpacePartition.LocationGeneratorSpacePartition
using System;
using Models.LocationGeneratorSpacePartitionRules;
using Models.LocationGeneratorSpacePartitionZones;
using Models.Maths;

namespace Models.LocationGeneratorSpacePartition
{
    public class LocationGeneratorSpacePartition : ILocationGeneratorSpacePartition
    {
        private readonly ILocationGeneratorSpacePartitionZones _zones;
        private readonly ILocationGeneratorSpacePartitionRules _rules;

        // PORTED_RVA: 0x8c0df3c
        public LocationGeneratorSpacePartition(ILocationGeneratorSpacePartitionZones zones, ILocationGeneratorSpacePartitionRules rules)
        {
            if (zones == null)
            {
                throw new ArgumentException("wrong zones argument");
            }
            if (rules == null)
            {
                throw new ArgumentException("wrong rules argument");
            }
            _zones = zones;
            _rules = rules;
        }

        // PORTED_RVA: 0x8c0dff0
        public bool FindArea(int zoneIndex, Vector2D objectSize, double randomNext, out AARect2D area)
        {
            if (zoneIndex < 0 || zoneIndex >= _zones.ZonesCount)
            {
                throw new ArgumentException("wrong zoneIndex argument");
            }
            if (objectSize.x < 0f || objectSize.y < 0f)
            {
                throw new ArgumentException("wrong objectSize argument");
            }
            if (randomNext < 0.0 || randomNext >= 1.0)
            {
                throw new ArgumentException("wrong randomNext argument");
            }

            int layerIndex = _rules.GetLayerIndex(objectSize);
            if (layerIndex < 0)
            {
                area = default;
                return false;
            }

            int freeCellsCount = _zones.GetFreeCellsCount(zoneIndex, layerIndex);
            if (freeCellsCount <= 0)
            {
                area = default;
                return false;
            }

            int cellId = _zones.GetCellId(zoneIndex, layerIndex, (int)(freeCellsCount * randomNext));
            area = _rules.GetCellArea(layerIndex, cellId);
            return true;
        }

        // PORTED_RVA: 0x8c0e3a8
        public void OccupyArea(Vector2D objectCenterPosition, Vector2D objectSize)
        {
            if (objectSize.x < 0f || objectSize.y < 0f)
            {
                throw new ArgumentException("wrong objectSize argument");
            }

            Vector2D halfSize = objectSize * 0.5f;
            Vector2D min = objectCenterPosition - halfSize;
            Vector2D max = objectCenterPosition + halfSize;
            _rules.SpacePartitionTreeIterating(
                (cellId, layerIndex, start, size) =>
                {
                    Vector2D end = start + size;
                    return start.x < max.x && min.x < end.x && start.y < max.y && min.y < end.y;
                },
                (cellId, layerIndex, start, size) =>
                {
                    _zones.OccupyCell(layerIndex, cellId);
                });
        }
    }
}
