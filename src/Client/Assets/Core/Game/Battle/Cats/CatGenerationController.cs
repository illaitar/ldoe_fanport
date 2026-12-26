// PORTED_CLASS: Assets.Core.Game.Battle.Cats.CatGenerationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Pets;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.Core.Game.Battle.Cats
{
    public class CatGenerationController : BaseCoreController
    {
        private const int BodyGroupIndex = 0;
        private const int NeckGroupIndex = 1;

        // PORTED_RVA: 0x4be6cfc
        private static readonly int MaskColorG = Shader.PropertyToID("_MaskColorG");

        private BundleLoader _loader;
        private CatGenerationContainerSO _generationContainer;
        private Mesh _generatedMesh;
        private (Texture2D atlas, Texture2D emissionAtlas, Texture2D maskAtlas, Texture2D detailAtlas) _combinedTextures;
        private readonly List<string> _loadedKeys = new List<string>();
        private const string GenerationContainerKey = "CatGeneratorContainer";

        // PORTED_RVA: 0x4be4b1c
        public CatGenerationController(BundleLoader loader)
        {
            _loader = loader;
        }

        // PORTED_RVA: 0x4be6108
        protected override void OnActivate()
        {
            _generationContainer = _loader.Get<CatGenerationContainerSO>(GenerationContainerKey);
        }

        // PORTED_RVA: 0x4be5120
        public void GenerateCatBody(SkinnedMeshRenderer renderer, CatViewGenerationData data)
        {
            ReleaseLoadedParts();
            List<CharacterGenerationBodypartsGroup> groups = _generationContainer.CatBodypartsGroups;
            List<PartInfo> parts = GetMainParts(data.Body, data.Color, _generationContainer.CatsSkinMaterialProperties, groups).ToList();
            if (data.Neck >= 0)
            {
                parts.Add(GetNeckPart(data.Neck, groups));
            }
            CombineAndApply(renderer, data, parts);
        }

        // PORTED_RVA: 0x4be4fac
        public void GenerateKittenBody(SkinnedMeshRenderer renderer, CatViewGenerationData data)
        {
            ReleaseLoadedParts();
            List<CharacterGenerationBodypartsGroup> groups = _generationContainer.KittenBodypartsGroups;
            List<PartInfo> parts = GetMainParts(0, data.Color, _generationContainer.KittensSkinMaterialProperties, groups).ToList();
            parts.Add(GetNeckPart(0, groups));
            CombineAndApply(renderer, data, parts);
        }

        // PORTED_RVA: 0x4be6560
        private void CombineAndApply(SkinnedMeshRenderer renderer, CatViewGenerationData data, List<PartInfo> objectsToCombine)
        {
            renderer.sharedMesh = null;
            ReleaseCombinedResources();
            List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> partTuples =
                objectsToCombine.Select(partInfo => partInfo.GetInfoTuple()).ToList();

            (Mesh mesh, _, List<TextureCombineData> textures) =
                KMBaker.CombineSkinnedMeshes(partTuples, renderer.gameObject, null, renderer);
            _combinedTextures = KMBaker.CombineTextures(partTuples, textures, mesh, 256);
            renderer.sharedMesh = mesh;
            _generatedMesh = mesh;

            Material material = renderer.material;
            if (data.Gender >= 0 && data.Gender < _generationContainer.CatGenderColors.Count)
            {
                material.SetColor(MaskColorG, _generationContainer.CatGenderColors[data.Gender]);
            }

            KMBaker.ApplyTexturesToTargetMaterial(
                material,
                _combinedTextures.atlas,
                _combinedTextures.emissionAtlas,
                _combinedTextures.maskAtlas,
                _combinedTextures.detailAtlas);
        }

        // PORTED_RVA: 0x4be62f8
        private IEnumerable<PartInfo> GetMainParts(int body, int color, List<CatMaterialProperties> materialProperties, List<CharacterGenerationBodypartsGroup> bodypartsGroups)
        {
            CatMaterialProperties properties = materialProperties[color];
            foreach (AssetReference assetRef in bodypartsGroups[BodyGroupIndex].Bodyparts[body].Assets)
            {
                CharacterGenerationBodypartResourcesAsset asset =
                    Load<CharacterGenerationBodypartResourcesAsset>(assetRef.RuntimeKey.ToString());
                yield return new PartInfo(asset, BodyPartMeshModifyData.StandardMeshData, GetTextureData(asset, properties), false);
            }
        }

        // PORTED_RVA: 0x4be63c0
        private PartInfo GetNeckPart(int neck, List<CharacterGenerationBodypartsGroup> bodypartsGroups)
        {
            AssetReference assetRef = bodypartsGroups[NeckGroupIndex].Bodyparts[neck].Assets[0];
            CharacterGenerationBodypartResourcesAsset asset =
                Load<CharacterGenerationBodypartResourcesAsset>(assetRef.RuntimeKey.ToString());
            return new PartInfo(asset, BodyPartMeshModifyData.StandardMeshData, GetTextureData(asset), false);
        }

        // PORTED_RVA: 0x4be6acc
        private TextureCombineData GetTextureData(CharacterGenerationBodypartResourcesAsset asset, CatMaterialProperties properties = null)
        {
            TextureCombineData data = default;
            if (properties != null)
            {
                data.Main = Load<Texture2D>((string)properties.TextureAddressable.RuntimeKey);
                data.Mask = Load<Texture2D>((string)properties.MaskTextureAddressable.RuntimeKey);
            }
            else
            {
                data.Main = asset.Texture;
                data.Mask = asset.TextureMask;
            }

            data.Detail = asset.TextureDetail;
            data.EmissionTexture = asset.TextureEmission;
            data.Colors = new TextureMaskColorData[2];
            return data;
        }

        // PORTED_RVA: 0x4be687c
        private void ReleaseCombinedResources()
        {
            if (_generatedMesh != null)
            {
                UnityEngine.Object.Destroy(_generatedMesh);
                _generatedMesh = null;
            }
            if (_combinedTextures.atlas != null)
            {
                UnityEngine.Object.Destroy(_combinedTextures.atlas);
                _combinedTextures.atlas = null;
            }
            if (_combinedTextures.detailAtlas != null)
            {
                UnityEngine.Object.Destroy(_combinedTextures.detailAtlas);
                _combinedTextures.detailAtlas = null;
            }
            if (_combinedTextures.emissionAtlas != null)
            {
                UnityEngine.Object.Destroy(_combinedTextures.emissionAtlas);
                _combinedTextures.emissionAtlas = null;
            }
            if (_combinedTextures.maskAtlas != null)
            {
                UnityEngine.Object.Destroy(_combinedTextures.maskAtlas);
                _combinedTextures.maskAtlas = null;
            }
        }

        // PORTED_RVA: 0x4be6c84
        protected override void OnDeactivate()
        {
            ReleaseCombinedResources();
            ReleaseLoadedParts();
            _loader.ReleaseAsset(GenerationContainerKey);
            _generationContainer = null;
        }

        // PORTED_RVA: 0x65ca378
        private T Load<T>(string key) where T : UnityEngine.Object
        {
            _loadedKeys.Add(key);
            return _loader.Get<T>(key);
        }

        // PORTED_RVA: 0x4be6180
        private void ReleaseLoadedParts()
        {
            foreach (string key in _loadedKeys)
            {
                _loader.ReleaseAsset(key);
            }
            _loadedKeys.Clear();
        }
    }
}
