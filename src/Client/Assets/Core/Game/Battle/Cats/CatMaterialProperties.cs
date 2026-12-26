// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatMaterialProperties
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine.AddressableAssets;

namespace Assets.Core.Game.Battle.Cats
{
    [Serializable]
    public class CatMaterialProperties
    {
        public AssetReference TextureAddressable;
        public AssetReference MaskTextureAddressable;

        // PORTED_RVA: 0x4be7384
        public CatMaterialProperties()
        {
        }
    }
}
