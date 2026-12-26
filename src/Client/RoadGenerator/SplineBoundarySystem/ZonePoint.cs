// PORTED_CLASS: RoadGenerator.SplineBoundarySystem.ZonePoint
using System;
using UnityEngine;

namespace RoadGenerator.SplineBoundarySystem
{
    [Serializable]
    public class ZonePoint
    {
        public Vector3 Position;
        public float Radius = 1f;
        public ZoneType Type;
        public bool AffectLeft = true;
        public bool AffectRight = true;
        public bool SeparateCurve = true;

        // PORTED_RVA: 0x544b6c8
        public ZonePoint()
        {
        }

        // PORTED_RVA: 0x544b6e8
        public ZonePoint(Vector3 position, float radius = 1f, ZoneType type = ZoneType.Break, bool affectLeft = true, bool affectRight = true, bool separateCurve = true)
        {
            Position = position;
            Radius = (radius < 0f) ? position.y : radius;
            Type = type;
            AffectLeft = affectLeft;
            AffectRight = affectRight;
            SeparateCurve = separateCurve;
        }
    }
}
