// PORTED_CLASS: Assets.Core.Game.Battle.Pets.PartInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Battle.Character;

namespace Assets.Core.Game.Battle.Pets
{
    public struct PartInfo
    {
        private readonly CharacterGenerationBodypartResourcesAsset _asset;
        private readonly BodyPartMeshModifyData _meshModifyData;
        private readonly TextureCombineData _textureData;
        private readonly bool _useAdditive;

        // PORTED_RVA: 0x4a7c800
        public PartInfo(CharacterGenerationBodypartResourcesAsset asset, BodyPartMeshModifyData meshModifyData, TextureCombineData textureData, bool useAdditive)
        {
            _asset = asset;
            _meshModifyData = meshModifyData;
            _textureData = textureData;
            _useAdditive = useAdditive;
        }

        // PORTED_RVA: 0x4a7c874
        public ValueTuple<CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool> GetInfoTuple()
        {
            return (_asset, _meshModifyData, _textureData, _useAdditive);
        }
    }
}
