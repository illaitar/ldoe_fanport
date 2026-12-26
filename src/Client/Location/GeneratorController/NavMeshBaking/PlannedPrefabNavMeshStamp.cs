// PORTED_CLASS: Location.GeneratorController.NavMeshBaking.PlannedPrefabNavMeshStamp
using UnityEngine;

namespace Location.GeneratorController.NavMeshBaking
{
    public readonly struct PlannedPrefabNavMeshStamp
    {
        // PORTED_RVA: 0x559d444
        public PrefabNavMeshStampData StampData { get; }

        // PORTED_RVA: 0x559d44c
        public Matrix4x4 LocalToWorld { get; }

        // PORTED_RVA: 0x559d468
        public Quaternion Rotation { get; }

        // PORTED_RVA: 0x559d474
        public Vector3 Scale { get; }

        // PORTED_RVA: 0x559d480
        public PlannedPrefabNavMeshStamp(PrefabNavMeshStampData stampData, Matrix4x4 localToWorld, Quaternion rotation, Vector3 scale)
        {
            StampData = stampData;
            LocalToWorld = localToWorld;
            Rotation = rotation;
            Scale = scale;
        }
    }
}
