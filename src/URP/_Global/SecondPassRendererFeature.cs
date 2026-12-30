// PORTED_CLASS: SecondPassRendererFeature
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public sealed class SecondPassRendererFeature : ScriptableRendererFeature
{
    [Serializable]
    public class Settings
    {
        public RenderPassEvent renderPassEvent = RenderPassEvent.AfterRenderingOpaques;
        public string shaderTagId = "SecondPass";
        public LayerMask layerMask = -1;

        // PORTED_RVA: 0x9e69f94
        public Settings()
        {
        }
    }

    private class SecondPassRenderPass : ScriptableRenderPass
    {
        private class PassData
        {
            public RendererListHandle rendererList;

            // PORTED_RVA: 0x9e6a5d4
            public PassData()
            {
            }
        }

        private readonly Settings m_Settings;
        private readonly List<ShaderTagId> m_ShaderTagIdList = new List<ShaderTagId>();

        // PORTED_RVA: 0x9e69d7c
        public SecondPassRenderPass(Settings settings)
        {
            m_Settings = settings;
            m_ShaderTagIdList.Add(new ShaderTagId(settings.shaderTagId));
            renderPassEvent = settings.renderPassEvent;
        }

        // PORTED_RVA: 0x9e6a008
        public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
        {
            UniversalRenderingData renderingData = frameData.Get<UniversalRenderingData>();
            UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
            UniversalLightData lightData = frameData.Get<UniversalLightData>();
            UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();

            if (renderingData == null || cameraData == null || lightData == null || resourceData == null)
            {
                return;
            }

            DrawingSettings drawingSettings = RenderingUtils.CreateDrawingSettings(
                m_ShaderTagIdList,
                renderingData,
                cameraData,
                lightData,
                cameraData.defaultOpaqueSortFlags);

            FilteringSettings filteringSettings = new FilteringSettings(RenderQueueRange.all, m_Settings.layerMask);
            RendererListParams rendererListParams = new RendererListParams(
                renderingData.cullResults,
                drawingSettings,
                filteringSettings);

            RendererListHandle rendererList = renderGraph.CreateRendererList(rendererListParams);
            if (!rendererList.IsValid())
            {
                return;
            }

            using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>("Universal Second Pass", out PassData passData))
            {
                passData.rendererList = rendererList;
                builder.UseRendererList(rendererList);
                builder.SetRenderAttachment(resourceData.activeColorTexture, 0, AccessFlags.Write);
                builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture, AccessFlags.Write);
                builder.SetRenderFunc<PassData>((PassData data, RasterGraphContext context) =>
                {
                    context.cmd.DrawRendererList(data.rendererList);
                });
            }
        }
    }

    [SerializeField]
    private Settings settings = new Settings();
    private SecondPassRenderPass m_SecondPassRenderPass;

    // PORTED_RVA: 0x9e69d18
    public override void Create()
    {
        m_SecondPassRenderPass = new SecondPassRenderPass(settings);
    }

    // PORTED_RVA: 0x9e69ebc
    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        CameraType cameraType = renderingData.cameraData.cameraType;
        if (cameraType != CameraType.Game && cameraType != CameraType.SceneView)
        {
            return;
        }
        Camera cam = renderingData.cameraData.camera;
        if (cam == null || (cam.cullingMask & settings.layerMask.value) == 0)
        {
            return;
        }
        renderer.EnqueuePass(m_SecondPassRenderPass);
    }

    // PORTED_RVA: 0x9e69f2c
    public SecondPassRendererFeature()
    {
    }
}
