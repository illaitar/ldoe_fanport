// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WorkbenchRawMaterialState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    [global::System.Serializable]
    public sealed class WorkbenchRawMaterialState
    {
        public bool Active;
        public global::UnityEngine.Vector3 Position = global::UnityEngine.Vector3.zero;
        public global::UnityEngine.Vector3 Rotation = global::UnityEngine.Vector3.zero;
        public global::UnityEngine.Vector3 Scale = global::UnityEngine.Vector3.one;

        // PORTED_RVA: 0x4c77994
        public WorkbenchRawMaterialState()
        {
        }
    }
}
