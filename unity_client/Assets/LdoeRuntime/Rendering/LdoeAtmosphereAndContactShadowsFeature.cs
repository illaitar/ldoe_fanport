using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Ldoe.Runtime.Rendering
{
    /// <summary>
    /// Single-pass Unity 6 URP 17 Render Graph visual upgrade feature:
    /// Screen-Space Contact Shadows + Micro Cavity AO + Height Fog + ACES Filmic + RCAS-lite Sharpening.
    /// Runs ONLY on Base Game cameras (skips Overlay UI cameras and Preview cameras).
    /// </summary>
    public sealed class LdoeAtmosphereAndContactShadowsFeature : ScriptableRendererFeature
    {
        private sealed class EnhancedAtmospherePass : ScriptableRenderPass
        {
            private static readonly int Params0Id = Shader.PropertyToID("_LdoeParams0");
            private static readonly int Params1Id = Shader.PropertyToID("_LdoeParams1");
            private static readonly int Params2Id = Shader.PropertyToID("_LdoeParams2");
            private static readonly int FogColorId = Shader.PropertyToID("_LdoeFogColor");
            private static readonly int SunDirId = Shader.PropertyToID("_LdoeSunDir");

            private readonly Material _material;

            public EnhancedAtmospherePass(Material material)
            {
                _material = material;
                renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
                requiresIntermediateTexture = true;
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                if (_material == null || !LdoeVisualProfile.Enabled)
                {
                    return;
                }

                UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
                if (cameraData.cameraType != CameraType.Game || cameraData.renderType != CameraRenderType.Base)
                {
                    return;
                }

                UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
                if (resourceData.isActiveTargetBackBuffer)
                {
                    return;
                }

                // Skip GlobalMap / UI-only scenes where depth fog/contact shadows are not appropriate
                bool isBunker = false;
                bool isGlobalMap = false;
                int scCount = SceneManager.sceneCount;
                for (int i = 0; i < scCount; i++)
                {
                    string n = SceneManager.GetSceneAt(i).name;
                    if (n.IndexOf("GlobalMap", StringComparison.OrdinalIgnoreCase) >= 0) isGlobalMap = true;
                    if (n.IndexOf("Bunker", StringComparison.OrdinalIgnoreCase) >= 0) isBunker = true;
                }

                // Resolve main directional light direction for accurate contact shadows
                Vector3 sunDir = new Vector3(0.45f, 0.78f, 0.42f).normalized;
                Light sun = RenderSettings.sun;
                if (sun != null && sun.isActiveAndEnabled)
                {
                    sunDir = -sun.transform.forward;
                }

                // Bunker interiors use custom underground lighting without directional sunlight -> disable depth contact shadows/fog there
                bool skipDepthFx = isGlobalMap || isBunker;
                float contactIntensity = skipDepthFx ? 0.0f : LdoeVisualProfile.ContactShadowIntensity;
                float cavityAo = isGlobalMap ? 0.0f : (isBunker ? LdoeVisualProfile.CavityAoIntensity * 0.7f : LdoeVisualProfile.CavityAoIntensity);
                float fogDensity = skipDepthFx ? 0.0f : LdoeVisualProfile.HeightFogDensity;
                Color fogColor = isBunker ? LdoeVisualProfile.BunkerFogColor : LdoeVisualProfile.OutdoorFogColor;

                _material.SetVector(Params0Id, new Vector4(
                    contactIntensity,
                    LdoeVisualProfile.ContactShadowLength,
                    cavityAo,
                    LdoeVisualProfile.SharpenStrength));
                _material.SetVector(Params1Id, new Vector4(
                    fogDensity,
                    isBunker ? 12.0f : LdoeVisualProfile.HeightFogStartDist,
                    LdoeVisualProfile.HeightFogHeightFalloff,
                    LdoeVisualProfile.VignetteIntensity));
                _material.SetVector(Params2Id, new Vector4(
                    LdoeVisualProfile.AcesExposure,
                    LdoeVisualProfile.ContrastBoost,
                    LdoeVisualProfile.SaturationBoost,
                    isBunker ? 1.0f : 0.0f));
                _material.SetColor(FogColorId, fogColor);
                _material.SetVector(SunDirId, new Vector4(sunDir.x, sunDir.y, sunDir.z, 0f));

                TextureHandle source = resourceData.activeColorTexture;
                TextureDesc desc = renderGraph.GetTextureDesc(source);
                desc.name = "_LdoeEnhancedTempColor";
                desc.clearBuffer = false;
                TextureHandle temp = renderGraph.CreateTexture(desc);

                RenderGraphUtils.BlitMaterialParameters blitParams =
                    new RenderGraphUtils.BlitMaterialParameters(source, temp, _material, 0);
                renderGraph.AddBlitPass(blitParams, "LdoeEnhancedAtmosphere");
                renderGraph.AddCopyPass(temp, source, "LdoeEnhancedAtmosphereCopyBack");
            }
        }

        private Material _material;
        private EnhancedAtmospherePass _pass;

        public override void Create()
        {
            Shader shader = Resources.Load<Shader>("LdoeEnhancedPost");
            if (shader == null)
            {
                shader = Shader.Find("Hidden/Ldoe/EnhancedAtmosphere");
            }
            if (shader != null)
            {
                if (_material == null || _material.shader != shader)
                {
                    if (_material != null) CoreUtils.Destroy(_material);
                    _material = CoreUtils.CreateEngineMaterial(shader);
                }
                _pass = new EnhancedAtmospherePass(_material);
            }
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            if (_pass == null || _material == null || !LdoeVisualProfile.Enabled)
            {
                return;
            }
            if (renderingData.cameraData.cameraType != CameraType.Game ||
                renderingData.cameraData.renderType != CameraRenderType.Base)
            {
                return;
            }
            _pass.ConfigureInput(ScriptableRenderPassInput.Depth);
            renderer.EnqueuePass(_pass);
        }

        protected override void Dispose(bool disposing)
        {
            if (_material != null)
            {
                CoreUtils.Destroy(_material);
                _material = null;
            }
            _pass = null;
        }
    }
}
