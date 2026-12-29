// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorTerrain
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using Assets.Core.Models.Location;
using Common.ReactCore;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public sealed class LocationControllerGeneratorTerrain : global::System.IDisposable
    {
        // PORTED_RVA: 0x4b55e10
        private static readonly int Layer0 = Shader.PropertyToID("_Layer0");
        private static readonly int Layer1 = Shader.PropertyToID("_Layer1");
        private static readonly int Layer2 = Shader.PropertyToID("_Layer2");
        private static readonly int LayerWet = Shader.PropertyToID("_LayerWet");
        private static readonly int LayerMix = Shader.PropertyToID("_LayerMix");
        private static readonly int MainTex = Shader.PropertyToID("_MainTex");
        private static readonly int AlphaR = Shader.PropertyToID("_AlphaR");
        private static readonly int Coverage0 = Shader.PropertyToID("_Coverage0");
        private static readonly int Coverage1 = Shader.PropertyToID("_Coverage1");
        private static readonly int Coverage2 = Shader.PropertyToID("_Coverage2");
        private readonly global::Assets.Core.Models.Location.GroundMaterialSettings _groundMaterialSettings;
        private readonly global::Assets.Core.Models.Location.GrassSettings _grassSettings;
        private readonly global::Assets.Core.Manager.LoadManager _loadManager;
        private global::UnityEngine.Material _groundMaterial;
        private global::UnityEngine.Material _grassMaterial;
        private global::Common.ReactCore.IController _waterController = BaseEmptyController.Instance;

        public global::UnityEngine.Material GroundMaterial => _groundMaterial;
        public global::UnityEngine.Material GrassMaterial => _grassMaterial;

        // PORTED_RVA: 0x4b4c044
        public LocationControllerGeneratorTerrain(
            global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk[,] chunks,
            global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationContainer locationContainer,
            global::Assets.Core.Models.Location.ILocationNoiseData noiseData,
            global::Assets.Core.Models.Location.ILocationGroundData groundData,
            global::Assets.Core.Models.Location.ILocationSizeData sizeData,
            global::Assets.Core.Game.Battle.Location.Generation.ILocationGenerator generator,
            global::Assets.Core.Models.Location.GroundMaterialSettings groundMaterialSettings,
            global::Assets.Core.Models.Location.GrassSettings grassSettings,
            global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.GroundDisplacementObjectDescription> displacements,
            global::Assets.Core.Manager.LoadManager loadManager)
        {
            _groundMaterialSettings = groundMaterialSettings;
            _grassSettings = grassSettings;
            _loadManager = loadManager;
            CreateMaterials();
            locationContainer.LocationCollider.SetActive(
                groundData.GroundType == LocationGroundType.Plane ||
                groundData.GroundType == LocationGroundType.Snow);
            if (groundData.GenerateTerrain)
            {
                GenerateTerrain(chunks, locationContainer, noiseData, groundData, sizeData, generator, displacements, grassSettings);
            }
        }

        // PORTED_RVA: 0x4b4cd80
        public void Dispose()
        {
            BundleLoader loader = _loadManager.GetLoader(LoaderType.Other);
            UnityEngine.Object.Destroy(_groundMaterial);
            if (_groundMaterialSettings.GenerateGroundMaterial)
            {
                loader.ReleaseAsset(_groundMaterialSettings.GroundShader);
                loader.ReleaseAsset(_groundMaterialSettings.Layer0TexPathAddressable);
                loader.ReleaseAsset(_groundMaterialSettings.Layer1TexPathAddressable);
                loader.ReleaseAsset(_groundMaterialSettings.Layer2TexPathAddressable);
            }
            else
            {
                loader.ReleaseAsset(_groundMaterialSettings.GroundMaterial);
            }

            if (_groundMaterialSettings.UseCoverageSystemLayers)
            {
                if (!string.IsNullOrEmpty(_groundMaterialSettings.GreenChannelCoverageTexPathAddressable))
                {
                    loader.ReleaseAsset(_groundMaterialSettings.GreenChannelCoverageTexPathAddressable);
                }
                if (!string.IsNullOrEmpty(_groundMaterialSettings.BlueChannelCoverageTexPathAddressable))
                {
                    loader.ReleaseAsset(_groundMaterialSettings.BlueChannelCoverageTexPathAddressable);
                }
                if (!string.IsNullOrEmpty(_groundMaterialSettings.AlphaChannelCoverageTexPathAddressable))
                {
                    loader.ReleaseAsset(_groundMaterialSettings.AlphaChannelCoverageTexPathAddressable);
                }
            }

            loader.ReleaseAsset(_groundMaterialSettings.LayerMixTexPathAddressable);
            if (!string.IsNullOrEmpty(_groundMaterialSettings.LayerWetTexPathAddressable))
            {
                loader.ReleaseAsset(_groundMaterialSettings.LayerWetTexPathAddressable);
            }

            UnityEngine.Object.Destroy(_grassMaterial);
            loader.ReleaseAsset(_grassSettings.GrassShader);
            if (!string.IsNullOrEmpty(_grassSettings.GrassTexPathAddressable))
            {
                loader.ReleaseAsset(_grassSettings.GrassTexPathAddressable);
            }
            if (!string.IsNullOrEmpty(_grassSettings.GrassAlphaPathAddressable))
            {
                loader.ReleaseAsset(_grassSettings.GrassAlphaPathAddressable);
            }

            _waterController.Deactivate();
        }

        // PORTED_RVA: 0x4b54c68
        private void GenerateTerrain(
            global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerChunk[,] chunks,
            global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationContainer locationContainer,
            global::Assets.Core.Models.Location.ILocationNoiseData noiseData,
            global::Assets.Core.Models.Location.ILocationGroundData groundData,
            global::Assets.Core.Models.Location.ILocationSizeData sizeData,
            global::Assets.Core.Game.Battle.Location.Generation.ILocationGenerator generator,
            global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.GroundDisplacementObjectDescription> displacements,
            global::Assets.Core.Models.Location.GrassSettings grassSettings)
        {
            if (groundData.GroundType == LocationGroundType.LegacySwamp)
            {
                _waterController.Deactivate();
                _waterController = new LocationWaterGeneratorController(chunks, locationContainer, noiseData, groundData, sizeData);
            }
            _waterController.Activate();

            foreach (LocationControllerChunk chunk in chunks)
            {
                chunk.CreateChunkTerrain(
                    locationContainer,
                    noiseData,
                    groundData,
                    sizeData,
                    generator,
                    _groundMaterial,
                    _grassMaterial,
                    displacements,
                    grassSettings);
            }
        }

        // PORTED_RVA: 0x4b54c48
        private void CreateMaterials()
        {
            CreateGroundMaterial(_groundMaterialSettings);
            CreateGrassMaterial(_grassSettings);
        }

        // PORTED_RVA: 0x4b54f5c
        private void CreateGroundMaterial(global::Assets.Core.Models.Location.GroundMaterialSettings groundMaterialSettings)
        {
            if (groundMaterialSettings.GenerateGroundMaterial)
            {
                _groundMaterial = GenerateGroundMaterial(groundMaterialSettings);
            }
            else
            {
                Material sourceMaterial = _loadManager.GetLoader(LoaderType.Other).Get<Material>(groundMaterialSettings.GroundMaterial);
                _groundMaterial = new Material(sourceMaterial);
            }

            LoadCoverageTextures(groundMaterialSettings);

            if (!string.IsNullOrEmpty(groundMaterialSettings.LayerWetTexPathAddressable))
            {
                _groundMaterial.SetTexture(LayerWet, _loadManager.GetLoader(LoaderType.Other).Get<Texture2D>(groundMaterialSettings.LayerWetTexPathAddressable));
                _groundMaterial.SetTextureScale(LayerWet, groundMaterialSettings.LayerWetScale);
            }

            _groundMaterial.SetTexture(LayerMix, _loadManager.GetLoader(LoaderType.Other).Get<Texture2D>(groundMaterialSettings.LayerMixTexPathAddressable));
            _groundMaterial.SetTextureScale(LayerMix, groundMaterialSettings.LayerMixScale);

            foreach (string keyword in groundMaterialSettings.GroundShaderKeyWords)
            {
                _groundMaterial.EnableKeyword(keyword);
            }

            if (_groundMaterial.IsKeywordEnabled("WINTER") || _groundMaterial.shader.name == "LDoE/TerrainSnow")
            {
                _groundMaterial.DisableKeyword("REFLECTIONS");
            }
        }

        // PORTED_RVA: 0x4b559ac
        private global::UnityEngine.Material GenerateGroundMaterial(global::Assets.Core.Models.Location.GroundMaterialSettings groundMaterialSettings)
        {
            Material material = new Material(_loadManager.GetLoader(LoaderType.Other).Get<Shader>(groundMaterialSettings.GroundShader));
            material.SetTexture(Layer0, _loadManager.GetLoader(LoaderType.Other).Get<Texture2D>(groundMaterialSettings.Layer0TexPathAddressable));
            material.SetTextureScale(Layer0, groundMaterialSettings.Layer0Scale);
            material.SetTexture(Layer1, _loadManager.GetLoader(LoaderType.Other).Get<Texture2D>(groundMaterialSettings.Layer1TexPathAddressable));
            material.SetTextureScale(Layer1, groundMaterialSettings.Layer1Scale);
            material.SetTexture(Layer2, _loadManager.GetLoader(LoaderType.Other).Get<Texture2D>(groundMaterialSettings.Layer2TexPathAddressable));
            material.SetTextureScale(Layer2, groundMaterialSettings.Layer2Scale);
            return material;
        }

        // PORTED_RVA: 0x4b55bc4
        private void LoadCoverageTextures(global::Assets.Core.Models.Location.GroundMaterialSettings groundMaterialSettings)
        {
            if (!groundMaterialSettings.UseCoverageSystemLayers)
            {
                return;
            }

            if (!string.IsNullOrEmpty(groundMaterialSettings.GreenChannelCoverageTexPathAddressable))
            {
                _groundMaterial.SetTexture(Coverage0, _loadManager.GetLoader(LoaderType.Other).Get<Texture2D>(groundMaterialSettings.GreenChannelCoverageTexPathAddressable));
                _groundMaterial.SetTextureScale(Coverage0, groundMaterialSettings.GreenChannelCoverageScale);
            }

            if (!string.IsNullOrEmpty(groundMaterialSettings.BlueChannelCoverageTexPathAddressable))
            {
                _groundMaterial.SetTexture(Coverage1, _loadManager.GetLoader(LoaderType.Other).Get<Texture2D>(groundMaterialSettings.BlueChannelCoverageTexPathAddressable));
                _groundMaterial.SetTextureScale(Coverage1, groundMaterialSettings.BlueChannelCoverageScale);
            }

            if (!string.IsNullOrEmpty(groundMaterialSettings.AlphaChannelCoverageTexPathAddressable))
            {
                _groundMaterial.SetTexture(Coverage2, _loadManager.GetLoader(LoaderType.Other).Get<Texture2D>(groundMaterialSettings.AlphaChannelCoverageTexPathAddressable));
                _groundMaterial.SetTextureScale(Coverage2, groundMaterialSettings.AlphaChannelCoverageScale);
            }
        }

        // PORTED_RVA: 0x4b554a8
        private void CreateGrassMaterial(global::Assets.Core.Models.Location.GrassSettings grassSettings)
        {
            _grassMaterial = new Material(_loadManager.GetLoader(LoaderType.Other).Get<Shader>(grassSettings.GrassShader));
            _grassMaterial.SetTexture(MainTex, _loadManager.GetLoader(LoaderType.Other).Get<Texture2D>(grassSettings.GrassTexPathAddressable));
            _grassMaterial.SetTexture(AlphaR, _loadManager.GetLoader(LoaderType.Other).Get<Texture2D>(grassSettings.GrassAlphaPathAddressable));
            _grassMaterial.SetColor("_Color", Color.white);
            _grassMaterial.EnableKeyword("ANIMATION");
            _grassMaterial.EnableKeyword("FOLIAGE_GRASS");
            _grassMaterial.EnableKeyword("BORDER");
            foreach (string keyword in grassSettings.ShaderKeywords)
            {
                _grassMaterial.EnableKeyword(keyword);
            }
            _grassMaterial.SetOverrideTag("CustomShadow", "Grass");
        }
    }
}
