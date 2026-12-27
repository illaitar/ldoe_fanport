// PORTED_CLASS: StencilMaskedPass
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

public class StencilMaskedPass : ScriptableRenderPass
{
    private class PassData
    {
        public RendererListHandle rendererListHandle;

        // PORTED_RVA: 0x9e6b6c8
        public PassData()
        {
        }
    }

    private StencilMaskedRendererFeature.StencilSettings settings;
    private FilteringSettings m_FilteringSettings;
    private ShaderTagId m_ShaderTagId;
    private string m_PassName;

    // PORTED_RVA: 0x9e6a6a4
    public StencilMaskedPass(StencilMaskedRendererFeature.StencilSettings settings)
    {
        this.settings = settings;
        m_FilteringSettings = new FilteringSettings(RenderQueueRange.all, settings.layerMask);
        m_ShaderTagId = new ShaderTagId(settings.lightModeTag);
        m_PassName = string.IsNullOrEmpty(settings.profilerTag) ? settings.lightModeTag : settings.profilerTag;
    }

    // PORTED_RVA: 0x9e6a7e8
    public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
    {
        UniversalRenderingData renderingData = frameData.Get<UniversalRenderingData>();
        UniversalCameraData cameraData = frameData.Get<UniversalCameraData>();
        UniversalLightData lightData = frameData.Get<UniversalLightData>();

        DrawingSettings drawingSettings = CreateDrawingSettings(
            m_ShaderTagId,
            renderingData,
            cameraData,
            lightData,
            cameraData.defaultOpaqueSortFlags);

        RenderStateMask mask = settings.overrideStencil
            ? (RenderStateMask.Depth | RenderStateMask.Stencil)
            : RenderStateMask.Nothing;
        RenderStateBlock renderStateBlock = new RenderStateBlock(mask);
        if (settings.overrideStencil)
        {
            renderStateBlock.stencilReference = settings.stencilReference;
            renderStateBlock.stencilState = new StencilState(
                true,
                255,
                255,
                settings.stencilCompare,
                settings.passOperation,
                settings.failOperation,
                settings.zFailOperation);
            renderStateBlock.depthState = new DepthState(settings.writeDepth, settings.depthCompare);
        }

        using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>(m_PassName, out PassData passData))
        {
            UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
            builder.SetRenderAttachment(resourceData.activeColorTexture, 0, AccessFlags.Write);
            builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture, AccessFlags.Write);

            using (NativeArray<ShaderTagId> tagValues = new NativeArray<ShaderTagId>(new ShaderTagId[] { m_ShaderTagId }, Allocator.Temp))
            using (NativeArray<RenderStateBlock> stateBlocks = new NativeArray<RenderStateBlock>(new RenderStateBlock[] { renderStateBlock }, Allocator.Temp))
            {
                RendererListParams rendererListParams = new RendererListParams(
                    renderingData.cullResults,
                    drawingSettings,
                    m_FilteringSettings);
                rendererListParams.isPassTagName = true;
                rendererListParams.tagValues = tagValues;
                rendererListParams.stateBlocks = stateBlocks;
                passData.rendererListHandle = renderGraph.CreateRendererList(rendererListParams);
            }

            builder.UseRendererList(passData.rendererListHandle);
            builder.SetRenderFunc<PassData>((PassData data, RasterGraphContext context) =>
            {
                context.cmd.DrawRendererList(data.rendererListHandle);
            });
        }
    }

    // PORTED_RVA: 0x9e6b2f4
    public override void Execute(ScriptableRenderContext context, ref RenderingData renderingData)
    {
        CommandBuffer cmd = CommandBufferPool.Get();
        using (new ProfilingScope(cmd, new ProfilingSampler(m_PassName)))
        {
            DrawingSettings drawingSettings = CreateDrawingSettings(
                m_ShaderTagId,
                ref renderingData,
                renderingData.cameraData.defaultOpaqueSortFlags);

            RenderStateMask mask = settings.overrideStencil
                ? (RenderStateMask.Depth | RenderStateMask.Stencil)
                : RenderStateMask.Nothing;
            RenderStateBlock renderStateBlock = new RenderStateBlock(mask);
            if (settings.overrideStencil)
            {
                renderStateBlock.stencilReference = settings.stencilReference;
                renderStateBlock.stencilState = new StencilState(
                    true,
                    255,
                    255,
                    settings.stencilCompare,
                    settings.passOperation,
                    settings.failOperation,
                    settings.zFailOperation);
                renderStateBlock.depthState = new DepthState(settings.writeDepth, settings.depthCompare);
            }

            context.ExecuteCommandBuffer(cmd);
            cmd.Clear();
            context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings, ref renderStateBlock);
        }

        context.ExecuteCommandBuffer(cmd);
        CommandBufferPool.Release(cmd);
    }
}
