// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.WeaponGenerationContainerSO
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    [global::UnityEngine.CreateAssetMenuAttribute(fileName = "WeaponGeneratorContainer", menuName = "WeaponGeneratorContainer/Create New", order = 9998)]
    public class WeaponGenerationContainerSO : global::UnityEngine.ScriptableObject
    {
        public global::System.Collections.Generic.List<string> WeaponsCache = new global::System.Collections.Generic.List<string>();

        // PORTED_RVA: 0x4ab00e4
        [global::System.Diagnostics.ConditionalAttribute("UNITY_EDITOR")]
        public void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x4ab00e8
        public WeaponGenerationContainerSO()
        {
        }
    }
}
