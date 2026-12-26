// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfx
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    [global::System.Serializable]
    public class WeaponGenerationModuleSfx
    {
        [global::UnityEngine.HeaderAttribute("Module Sfx Data:")]
        [global::UnityEngine.SpaceAttribute]
        public string SfxId;
        public global::UnityEngine.GameObject Object;
        public global::UnityEngine.Vector3 Position;
        public global::UnityEngine.Vector3 Rotation;
        public global::Assets.Core.Game.Battle.Equipment.WeaponGenerationModuleSfxType Type;

        // PORTED_RVA: 0x4ab693c
        public WeaponGenerationModuleSfx()
        {
        }
    }
}
