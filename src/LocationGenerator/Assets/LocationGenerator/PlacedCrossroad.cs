// PORTED_CLASS: Assets.LocationGenerator.PlacedCrossroad
using UnityEngine;

namespace Assets.LocationGenerator
{
    public struct PlacedCrossroad
    {
        // PORTED_RVA: 0x8cb18b8
        // PORTED_RVA: 0x8cb18c4
        public Vector3 Position { get; private set; }

        // PORTED_RVA: 0x8cb18d0
        // PORTED_RVA: 0x8cb18dc
        public Quaternion Rotation { get; private set; }

        // PORTED_RVA: 0x8cb18e8
        // PORTED_RVA: 0x8cb18f0
        public Vector2 Size { get; private set; }

        // PORTED_RVA: 0x8cb18f8
        // PORTED_RVA: 0x8cb1900
        public string SurfaceMaskAddresable { get; private set; }

        // PORTED_RVA: 0x8cb1908
        public PlacedCrossroad(Vector3 position, Quaternion rotation, Vector2 size, string surfaceMaskAddresable)
        {
            Position = position;
            Rotation = rotation;
            Size = size;
            SurfaceMaskAddresable = surfaceMaskAddresable;
        }
    }
}
