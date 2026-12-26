// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WorkbenchRawMaterialSlot
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public sealed class WorkbenchRawMaterialSlot
    {
        public string InstanceId;
        public global::UnityEngine.GameObject Instance;
        public global::UnityEngine.Transform InstanceTransform;
        public global::UnityEngine.Vector3 InstanceScale;
        public global::UnityEngine.Vector3 Position = global::UnityEngine.Vector3.zero;
        public global::UnityEngine.Vector3 Rotation = global::UnityEngine.Vector3.zero;

        // PORTED_RVA: 0x4c778e0
        public WorkbenchRawMaterialSlot(global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 rotation)
        {
            Position = position;
            Rotation = rotation;
        }
    }
}
