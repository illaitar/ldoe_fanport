// PORTED_CLASS: DigitalOpus.MB.Core.MeshBakerSettingsUtility
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace DigitalOpus.MB.Core
{
    public static class MeshBakerSettingsUtility
    {
        // PORTED_RVA: 0x8d19af8
        public static MB_MeshVertexChannelFlags GetMeshChannelsAsFlags(MB_IMeshBakerSettings settings, bool doVerts, bool uvsSliceIdx_w)
        {
            MB_MeshVertexChannelFlags flags = MB_MeshVertexChannelFlags.none;
            if (doVerts) flags |= MB_MeshVertexChannelFlags.vertex;
            if (settings.doNorm) flags |= MB_MeshVertexChannelFlags.normal;
            if (settings.doTan) flags |= MB_MeshVertexChannelFlags.tangent;
            if (settings.doCol) flags |= MB_MeshVertexChannelFlags.colors;
            if (settings.doUV) flags |= MB_MeshVertexChannelFlags.uv0;
            if (uvsSliceIdx_w) flags |= MB_MeshVertexChannelFlags.nuvsSliceIdx;
            if (DoUV2getDataFromSourceMeshes(ref settings)) flags |= MB_MeshVertexChannelFlags.uv2;
            if (settings.doUV3) flags |= MB_MeshVertexChannelFlags.uv3;
            if (settings.doUV4) flags |= MB_MeshVertexChannelFlags.uv4;
            if (settings.doUV5) flags |= MB_MeshVertexChannelFlags.uv5;
            if (settings.doUV6) flags |= MB_MeshVertexChannelFlags.uv6;
            if (settings.doUV7) flags |= MB_MeshVertexChannelFlags.uv7;
            if (settings.doUV8) flags |= MB_MeshVertexChannelFlags.uv8;
            if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
            {
                flags |= MB_MeshVertexChannelFlags.blendWeight;
                flags |= MB_MeshVertexChannelFlags.blendIndices;
            }
            return flags;
        }

        // PORTED_RVA: 0x8d1a104
        public static bool DoUV2getDataFromSourceMeshes(ref MB_IMeshBakerSettings settings)
        {
            return settings.lightmapOption == MB2_LightmapOptions.copy_UV2_unchanged
                || settings.lightmapOption == MB2_LightmapOptions.preserve_current_lightmapping
                || settings.lightmapOption == MB2_LightmapOptions.copy_UV2_unchanged_to_separate_rects;
        }
    }
}
