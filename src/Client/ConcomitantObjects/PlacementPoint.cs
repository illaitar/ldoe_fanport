// PORTED_CLASS: ConcomitantObjects.PlacementPoint
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace ConcomitantObjects
{
    public readonly struct PlacementPoint
    {
        public readonly Vector3 Placement;
        public readonly int WeightedObjectIndex;
        public readonly int GameObjectIndex;

        // PORTED_RVA: 0x5702b04
        public PlacementPoint(Vector3 placement, int weightedObjectIndex, int gameObjectIndex)
        {
            Placement = placement;
            WeightedObjectIndex = weightedObjectIndex;
            GameObjectIndex = gameObjectIndex;
        }
    }
}
