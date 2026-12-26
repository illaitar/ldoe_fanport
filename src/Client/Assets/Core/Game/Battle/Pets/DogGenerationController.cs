// PORTED_CLASS: Assets.Core.Game.Battle.Pets.DogGenerationController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle.Character;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.Core.Game.Battle.Pets
{
    public class DogGenerationController : BaseCoreController
    {
        // PORTED_RVA: 0x4a7d4a0
        private static readonly int MaskColorG = Shader.PropertyToID("_MaskColorG");

        private readonly BundleLoader _loader;
        private readonly Dictionary<string, UnityEngine.Object> _sourceAssets = new Dictionary<string, UnityEngine.Object>();
        private CharacterGenerationContainerSO _generationContainer;
        private Mesh _generatedMesh;
        private (Texture2D atlas, Texture2D emissionAtlas, Texture2D maskAtlas, Texture2D detailAtlas) _combinedTextures;

        // PORTED_RVA: 0x4a7be9c
        public DogGenerationController(BundleLoader loader)
        {
            _loader = loader;
        }

        // PORTED_RVA: 0x4a7c90c
        protected override void OnActivate()
        {
            _generationContainer = _loader.Get<CharacterGenerationContainerSO>("SurvivorGeneratorContainer");
        }

        // PORTED_RVA: 0x4a7c0b4
        public void GenerateBody(SkinnedMeshRenderer renderer, DogGenerationData data, bool undefinedGenderColor = false)
        {
            renderer.sharedMesh = null;
            ReleaseCombinedResources();
            try
            {
                List<PartInfo> parts = GetMainParts(data.Body, data.Color).ToList();
                parts.AddRange(GetAdditiveParts(data.Body).ToList());
                if (data.Chest >= 0)
                {
                    parts.Add(GetChestPart(data.Chest));
                }
                if (data.Neck >= 0)
                {
                    parts.Add(GetNeckPart(data.Neck));
                }

                List<(CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool)> partTuples =
                    parts.Select(partInfo => partInfo.GetInfoTuple()).ToList();

                (Mesh mesh, _, List<TextureCombineData> textures) =
                    KMBaker.CombineSkinnedMeshes(partTuples, renderer.gameObject, null, renderer);
                _generatedMesh = mesh;
                _combinedTextures = KMBaker.CombineTextures(partTuples, textures, mesh, 256);
                renderer.sharedMesh = mesh;

                Material material = renderer.material;
                Color color = undefinedGenderColor
                    ? _generationContainer.UndefinedGenderColor
                    : _generationContainer.DogGenderColors[data.Gender];
                material.SetColor(MaskColorG, color);
                KMBaker.ApplyTexturesToTargetMaterial(
                    material,
                    _combinedTextures.atlas,
                    _combinedTextures.emissionAtlas,
                    _combinedTextures.maskAtlas,
                    _combinedTextures.emissionAtlas);
            }
            catch (Exception)
            {
                renderer.sharedMesh = null;
                ReleaseCombinedResources();
                throw;
            }
            finally
            {
                ReleaseSourceAssets();
            }
        }

        // PORTED_RVA: 0x6618eb8
        private T LoadSourceAsset<T>(string key) where T : UnityEngine.Object
        {
            if (_sourceAssets.TryGetValue(key, out UnityEngine.Object existing))
            {
                return (T)existing;
            }

            T asset = _loader.Get<T>(key);
            if (asset != null)
            {
                _sourceAssets.Add(key, asset);
            }
            return asset;
        }

        // PORTED_RVA: 0x4a7d038
        private void ReleaseSourceAssets()
        {
            foreach (string key in _sourceAssets.Keys)
            {
                _loader.ReleaseAsset(key);
            }
            _sourceAssets.Clear();
        }

        // PORTED_RVA: 0x4a7cba0
        private IEnumerable<PartInfo> GetMainParts(int body, int color)
        {
            DogMaterialProperties properties = _generationContainer.DogsSkinMaterialProperties[color];
            foreach (AssetReference assetRef in _generationContainer.DogBodypartsGroups[0].Bodyparts[body].Assets)
            {
                CharacterGenerationBodypartResourcesAsset asset =
                    LoadSourceAsset<CharacterGenerationBodypartResourcesAsset>(assetRef.RuntimeKey.ToString());
                yield return new PartInfo(asset, BodyPartMeshModifyData.StandardMeshData, GetTextureData(asset, properties), false);
            }
        }

        // PORTED_RVA: 0x4a7cc38
        private IEnumerable<PartInfo> GetAdditiveParts(int body)
        {
            foreach (AssetReference assetRef in _generationContainer.DogBodypartsGroups[0].Bodyparts[body].AdditiveAssets)
            {
                CharacterGenerationBodypartResourcesAsset asset =
                    LoadSourceAsset<CharacterGenerationBodypartResourcesAsset>(assetRef.RuntimeKey.ToString());
                yield return new PartInfo(asset, BodyPartMeshModifyData.StandardMeshData, GetTextureData(asset), false);
            }
        }

        // PORTED_RVA: 0x4a7ccc8
        private PartInfo GetChestPart(int chest)
        {
            AssetReference assetRef = _generationContainer.DogBodypartsGroups[1].Bodyparts[chest].Assets[0];
            CharacterGenerationBodypartResourcesAsset asset =
                LoadSourceAsset<CharacterGenerationBodypartResourcesAsset>(assetRef.RuntimeKey.ToString());
            return new PartInfo(asset, BodyPartMeshModifyData.StandardMeshData, GetTextureData(asset), false);
        }

        // PORTED_RVA: 0x4a7ce80
        private PartInfo GetNeckPart(int neck)
        {
            AssetReference assetRef = _generationContainer.DogBodypartsGroups[2].Bodyparts[neck].Assets[0];
            CharacterGenerationBodypartResourcesAsset asset =
                LoadSourceAsset<CharacterGenerationBodypartResourcesAsset>(assetRef.RuntimeKey.ToString());
            return new PartInfo(asset, BodyPartMeshModifyData.StandardMeshData, GetTextureData(asset), false);
        }

        // PORTED_RVA: 0x4a7d224
        private TextureCombineData GetTextureData(CharacterGenerationBodypartResourcesAsset asset, DogMaterialProperties properties = null)
        {
            TextureCombineData data = default;
            if (properties != null)
            {
                data.Main = LoadSourceAsset<Texture2D>((string)properties.DogTextureAddressable.RuntimeKey);
                data.Mask = LoadSourceAsset<Texture2D>((string)properties.MaskTextureAddressable.RuntimeKey);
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

        // PORTED_RVA: 0x4a7c984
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

        // PORTED_RVA: 0x4a7d3dc
        protected override void OnDeactivate()
        {
            ReleaseCombinedResources();
            ReleaseSourceAssets();
            if (_generationContainer != null)
            {
                _generationContainer = null;
                _loader.ReleaseAsset("SurvivorGeneratorContainer");
            }
        }
    }
}
