// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterGenerationBodypart
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    [global::System.Serializable]
    public class CharacterGenerationBodypart
    {
        public string BodypartId;
        public bool DisableHaircut;
        public bool DisableBeard;
        public bool NeedSingleCache = true;
        public bool NeedSyncCache;
        public global::System.Collections.Generic.List<global::UnityEngine.AddressableAssets.AssetReference> Assets = new global::System.Collections.Generic.List<global::UnityEngine.AddressableAssets.AssetReference>();
        public bool OverrideHaircut;
        public global::System.Collections.Generic.List<global::UnityEngine.AddressableAssets.AssetReference> OverrideHaircutAssets = new global::System.Collections.Generic.List<global::UnityEngine.AddressableAssets.AssetReference>();
        public bool UseAdditive;
        public global::System.Collections.Generic.List<global::UnityEngine.AddressableAssets.AssetReference> AdditiveAssets = new global::System.Collections.Generic.List<global::UnityEngine.AddressableAssets.AssetReference>();

        // PORTED_RVA: 0x4bb308c
        public CharacterGenerationBodypart(global::Assets.Core.Game.Battle.Character.CharacterGenerationBodypart part)
        {
            BodypartId = part.BodypartId;
            DisableHaircut = part.DisableHaircut;
            DisableBeard = part.DisableBeard;
            NeedSingleCache = part.NeedSingleCache;
            NeedSyncCache = part.NeedSyncCache;
            OverrideHaircut = part.OverrideHaircut;
        }

        // PORTED_RVA: 0x4bb3194
        private global::System.Collections.Generic.IEnumerable<string> GetAssetsIds(global::System.Collections.Generic.List<global::UnityEngine.AddressableAssets.AssetReference> assets)
        {
            foreach (global::UnityEngine.AddressableAssets.AssetReference asset in assets)
            {
                yield return asset.RuntimeKey.ToString();
            }
        }

        // PORTED_RVA: 0x4bb3248
        [global::System.Diagnostics.Conditional("UNITY_EDITOR")]
        public void DebugAddressables()
        {
        }
    }
}
