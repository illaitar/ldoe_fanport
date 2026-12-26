// PORTED_CLASS: LocalPackages.Producer.Tasks.FurnitureSpotCandidate
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;

namespace LocalPackages.Producer.Tasks
{
    internal readonly struct FurnitureSpotCandidate
    {
        // PORTED_RVA: 0x4626ccc
        public object Target { get; }

        // PORTED_RVA: 0x4626cd4
        public Vector3 Center { get; }

        // PORTED_RVA: 0x4626ce0
        public Vector3 UsePoint { get; }

        // PORTED_RVA: 0x4626cec
        public Vector3 HalfExtents { get; }

        // PORTED_RVA: 0x4626cf8
        public Vector2Int Cell { get; }

        // PORTED_RVA: 0x4626d00
        public float Distance { get; }

        // PORTED_RVA: 0x4626d08
        public FurnitureSpotCandidate(
            object target,
            Vector3 center,
            Vector3 usePoint,
            Vector3 halfExtents,
            Vector2Int cell,
            float distance)
        {
            Target = target;
            Center = center;
            UsePoint = usePoint;
            HalfExtents = halfExtents;
            Cell = cell;
            Distance = distance;
        }
    }
}
