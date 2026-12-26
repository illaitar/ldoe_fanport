// PORTED_CLASS: Assets.Core.Game.Battle.Builder.TurretStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class TurretStructureContainer : global::Assets.Core.Game.Battle.Builder.BuilderStructureContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject Mesh;
        public global::UnityEngine.MeshRenderer Range;

        // PORTED_RVA: 0x4c4c388
        public TurretStructureContainer()
        {
        }
    }
}
