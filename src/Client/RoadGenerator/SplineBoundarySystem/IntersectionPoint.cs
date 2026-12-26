// PORTED_CLASS: RoadGenerator.SplineBoundarySystem.IntersectionPoint
using UnityEngine;

namespace RoadGenerator.SplineBoundarySystem
{
    internal readonly struct IntersectionPoint
    {
        public readonly int SegmentIndex;
        public readonly Vector3 Point;

        // PORTED_RVA: 0x54451f8
        public IntersectionPoint(int index, Vector3 point)
        {
            SegmentIndex = index;
            Point = point;
        }
    }
}
