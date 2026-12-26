// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.WeaponGenerationModule
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    [global::System.Serializable]
    public class WeaponGenerationModule
    {
        [global::UnityEngine.HeaderAttribute("Module Data:")]
        [global::UnityEngine.SpaceAttribute]
        public string ModuleId;
        public global::UnityEngine.Mesh Mesh;
        public global::UnityEngine.Texture2D TextureMask;
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfx> ModulesSfxs = new global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfx>();

        // PORTED_RVA: 0x4ab68b4
        public WeaponGenerationModule()
        {
        }
    }
}
