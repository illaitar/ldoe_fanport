// PORTED_CLASS: Assets.Core.Game.Battle.Builder.RawMaterialPrefab
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    [global::System.Serializable]
    public sealed class RawMaterialPrefab
    {
        public string Id;
        public global::UnityEngine.GameObject Prefab;
        public global::UnityEngine.Material Material;
        public global::UnityEngine.Material DisabledMaterial;
        public global::UnityEngine.Material DraftAvailableMaterial;
        public global::UnityEngine.Material DraftUnavailableMaterial;

        // PORTED_RVA: 0x4c5915c
        public RawMaterialPrefab()
        {
        }
    }
}
