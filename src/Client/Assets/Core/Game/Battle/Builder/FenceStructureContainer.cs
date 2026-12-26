// PORTED_CLASS: Assets.Core.Game.Battle.Builder.FenceStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class FenceStructureContainer : global::Assets.Core.Game.Battle.Builder.BushStructureContainer
    {
        // PORTED_RVA: 0x4c3618c
        [field: global::UnityEngine.SerializeField]
        public global::System.Collections.Generic.List<global::UnityEngine.BoxCollider> PipeColliders { get; private set; }
        // PORTED_RVA: 0x4c361a4
        [field: global::UnityEngine.SerializeField]
        public global::System.Collections.Generic.List<global::UnityEngine.BoxCollider> AttackColliders { get; private set; } = new global::System.Collections.Generic.List<global::UnityEngine.BoxCollider>();
        // PORTED_RVA: 0x4c361bc
        [field: global::UnityEngine.SerializeField]
        public global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshObstacle> PipeObstacles { get; private set; } = new global::System.Collections.Generic.List<global::UnityEngine.AI.NavMeshObstacle>();
        // PORTED_RVA: 0x4c361d4
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.MeshFilter MinimapMeshFilter { get; private set; }
        // PORTED_RVA: 0x4c361ec
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.MeshRenderer MinimapMeshRenderer { get; private set; }

        // PORTED_RVA: 0x4c36204
        public FenceStructureContainer()
        {
        }
    }
}
