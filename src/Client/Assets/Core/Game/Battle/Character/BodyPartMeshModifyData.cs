// PORTED_CLASS: Assets.Core.Game.Battle.Character.BodyPartMeshModifyData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public struct BodyPartMeshModifyData
    {
        public static readonly global::Assets.Core.Game.Battle.Character.BodyPartMeshModifyData StandardMeshData;
        public float Scale;
        public global::UnityEngine.Vector3 Pivot;

        // PORTED_RVA: 0x4b93460
        static BodyPartMeshModifyData()
        {
            StandardMeshData = new global::Assets.Core.Game.Battle.Character.BodyPartMeshModifyData
            {
                Scale = 1f,
                Pivot = global::UnityEngine.Vector3.zero
            };
        }

        // PORTED_RVA: 0x4b93370
        public bool IsTheSame(global::Assets.Core.Game.Battle.Character.BodyPartMeshModifyData other)
        {
            return global::UnityEngine.Mathf.Approximately(Scale, other.Scale) && Pivot == other.Pivot;
        }
    }
}
