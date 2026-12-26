// PORTED_CLASS: Assets.Core.Game.Battle.Builder.AcidBathStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class AcidBathStructureContainer : global::Assets.Core.Game.Battle.Builder.DragBoxOpenStructureContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.MeshRenderer WaterRenderer;
        public global::UnityEngine.Color WaterColorOff;
        public global::UnityEngine.Color WaterColorOn;
        public global::UnityEngine.ParticleSystem SteamSfx;

        // PORTED_RVA: 0x4bef2fc
        public AcidBathStructureContainer()
        {
        }
    }
}
