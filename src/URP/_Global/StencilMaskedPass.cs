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
    private RenderStateBlock m_RenderStateBlock;
    private ProfilingSampler m_ProfilingSampler;

    // PORTED_RVA: 0x9e6a6a4
    public StencilMaskedPass(StencilMaskedRendererFeature.StencilSettings settings)
    {
        this.settings = settings;
        m_FilteringSettings = new FilteringSettings(RenderQueueRange.all, settings.layerMask);
        m_ShaderTagId = new ShaderTagId(settings.lightModeTag);
        m_PassName = string.IsNullOrEmpty(settings.profilerTag) ? settings.lightModeTag : settings.profilerTag;
        m_ProfilingSampler = new ProfilingSampler(m_PassName);

        RenderStateMask mask = settings.overrideStencil
            ? (RenderStateMask.Depth | RenderStateMask.Stencil)
            : RenderStateMask.Nothing;
        m_RenderStateBlock = new RenderStateBlock(mask);
        if (settings.overrideStencil)
        {
            m_RenderStateBlock.stencilReference = settings.stencilReference;
            m_RenderStateBlock.stencilState = new StencilState(
                true,
                255,
                255,
                settings.stencilCompare,
                settings.passOperation,
                settings.failOperation,
                settings.zFailOperation);
            m_RenderStateBlock.depthState = new DepthState(settings.writeDepth, settings.depthCompare);
        }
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

        using (IRasterRenderGraphBuilder builder = renderGraph.AddRasterRenderPass<PassData>(m_PassName, out PassData passData))
        {
            UniversalResourceData resourceData = frameData.Get<UniversalResourceData>();
            builder.SetRenderAttachment(resourceData.activeColorTexture, 0, AccessFlags.Write);
            builder.SetRenderAttachmentDepth(resourceData.activeDepthTexture, AccessFlags.Write);

            NativeArray<ShaderTagId> tagValues = new NativeArray<ShaderTagId>(1, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            NativeArray<RenderStateBlock> stateBlocks = new NativeArray<RenderStateBlock>(1, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
            try
            {
                tagValues[0] = m_ShaderTagId;
                stateBlocks[0] = m_RenderStateBlock;
                RendererListParams rendererListParams = new RendererListParams(
                    renderingData.cullResults,
                    drawingSettings,
                    m_FilteringSettings);
                rendererListParams.isPassTagName = true;
                rendererListParams.tagValues = tagValues;
                rendererListParams.stateBlocks = stateBlocks;
                passData.rendererListHandle = renderGraph.CreateRendererList(rendererListParams);
            }
            finally
            {
                tagValues.Dispose();
                stateBlocks.Dispose();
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
        using (new ProfilingScope(cmd, m_ProfilingSampler))
        {
            DrawingSettings drawingSettings = CreateDrawingSettings(
                m_ShaderTagId,
                ref renderingData,
                renderingData.cameraData.defaultOpaqueSortFlags);

            RenderStateBlock renderStateBlock = m_RenderStateBlock;
            context.ExecuteCommandBuffer(cmd);
            cmd.Clear();
            context.DrawRenderers(renderingData.cullResults, ref drawingSettings, ref m_FilteringSettings, ref renderStateBlock);
        }

        context.ExecuteCommandBuffer(cmd);
        CommandBufferPool.Release(cmd);
    }
}
