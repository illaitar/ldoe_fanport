// PORTED_CLASS: DigitalOpus.MB.Core.MB3_TextureCombinerPackerMeshBakerFast
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    internal class MB3_TextureCombinerPackerMeshBakerFast : MB_ITextureCombinerPacker
    {
        // PORTED_RVA: 0x8d30a84
        public bool Validate(MB3_TextureCombinerPipeline.TexturePipelineData data)
        {
            return true;
        }

        // PORTED_RVA: 0x8d30a8c
        public IEnumerator ConvertTexturesToReadableFormats(ProgressUpdateDelegate progressInfo, MB3_TextureCombiner.CombineTexturesIntoAtlasesCoroutineResult result, MB3_TextureCombinerPipeline.TexturePipelineData data, MB3_TextureCombiner combiner, MB2_EditorMethodsInterface textureEditorMethods, MB2_LogLevel LOG_LEVEL)
        {
            yield break;
        }

        // PORTED_RVA: 0x8d30b0c
        public virtual AtlasPackingResult[] CalculateAtlasRectangles(MB3_TextureCombinerPipeline.TexturePipelineData data, bool doMultiAtlas, MB2_LogLevel LOG_LEVEL)
        {
            return MB3_TextureCombinerPackerRoot.CalculateAtlasRectanglesStatic(data, doMultiAtlas, LOG_LEVEL);
        }

        // PORTED_RVA: 0x8d30b18
        public IEnumerator CreateAtlases(ProgressUpdateDelegate progressInfo, MB3_TextureCombinerPipeline.TexturePipelineData data, MB3_TextureCombiner combiner, AtlasPackingResult packedAtlasRects, Texture2D[] atlases, MB2_EditorMethodsInterface textureEditorMethods, MB2_LogLevel LOG_LEVEL)
        {
            Rect[] uvRects = packedAtlasRects.rects;
            int atlasSizeX = packedAtlasRects.atlasX;
            int atlasSizeY = packedAtlasRects.atlasY;
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log("Generated atlas will be " + atlasSizeX + "x" + atlasSizeY);
            }
            GameObject renderAtlasesGO = null;
            try
            {
                renderAtlasesGO = new GameObject("MBrenderAtlasesGO");
                MB3_AtlasPackerRenderTexture atlasRenderer = renderAtlasesGO.AddComponent<MB3_AtlasPackerRenderTexture>();
                renderAtlasesGO.AddComponent<Camera>();
                if (data._considerNonTextureProperties && LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogError("Blend Non-Texture Properties has limited functionality when used with Mesh Baker Texture Packer Fast. If no texture is pesent, then a small texture matching the non-texture property will be created and used in the atlas. But non-texture properties will not be blended into texture.");
                }
                for (int propIdx = 0; propIdx < data.numAtlases; propIdx++)
                {
                    Texture2D atlas = null;
                    if (!MB3_TextureCombinerPipeline._ShouldWeCreateAtlasForThisProperty(propIdx, data._considerNonTextureProperties, data.allTexturesAreNullAndSameColor))
                    {
                        atlas = null;
                        if (LOG_LEVEL >= MB2_LogLevel.debug)
                        {
                            Debug.Log("Not creating atlas for " + data.texPropertyNames[propIdx].name + " because textures are null and default value parameters are the same.");
                        }
                    }
                    else
                    {
                        GC.Collect();
                        MB3_TextureCombinerPackerRoot.CreateTemporaryTexturesForAtlas(data.distinctMaterialTextures, combiner, propIdx, data);
                        if (progressInfo != null)
                        {
                            progressInfo("Creating Atlas '" + data.texPropertyNames[propIdx].name + "'", 0.01f);
                        }
                        if (LOG_LEVEL >= MB2_LogLevel.debug)
                        {
                            Debug.Log("About to render " + data.texPropertyNames[propIdx].name + " isNormal=" + data.texPropertyNames[propIdx].isNormalMap);
                        }
                        atlasRenderer.LOG_LEVEL = LOG_LEVEL;
                        atlasRenderer.width = atlasSizeX;
                        atlasRenderer.height = atlasSizeY;
                        atlasRenderer.padding = data._atlasPadding_pix;
                        atlasRenderer.rects = uvRects;
                        atlasRenderer.textureSets = data.distinctMaterialTextures;
                        atlasRenderer.indexOfTexSetToRender = propIdx;
                        atlasRenderer.texPropertyName = data.texPropertyNames[propIdx];
                        atlasRenderer.isNormalMap = data.texPropertyNames[propIdx].isNormalMap;
                        atlasRenderer.fixOutOfBoundsUVs = data._fixOutOfBoundsUVs;
                        atlasRenderer.considerNonTextureProperties = data._considerNonTextureProperties;
                        atlasRenderer.resultMaterialTextureBlender = data.nonTexturePropertyBlender;
                        atlas = atlasRenderer.OnRenderAtlas(combiner);
                        if (LOG_LEVEL >= MB2_LogLevel.debug)
                        {
                            Debug.Log("Saving atlas " + data.texPropertyNames[propIdx].name + " w=" + atlas.width + " h=" + atlas.height + " id=" + atlas.GetInstanceID());
                        }
                    }
                    atlases[propIdx] = atlas;
                    if (progressInfo != null)
                    {
                        progressInfo("Saving atlas: '" + data.texPropertyNames[propIdx].name + "'", 0.04f);
                    }
                    if (data.resultType == MB2_TextureBakeResults.ResultType.atlas)
                    {
                        MB3_TextureCombinerPackerRoot.SaveAtlasAndConfigureResultMaterial(data, textureEditorMethods, atlases[propIdx], data.texPropertyNames[propIdx], propIdx);
                    }
                    combiner._destroyTemporaryTextures(data.texPropertyNames[propIdx].name);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError(ex.Message + "\n" + ex.StackTrace.ToString());
            }
            finally
            {
                if (renderAtlasesGO != null)
                {
                    MB_Utility.Destroy(renderAtlasesGO);
                }
            }
            yield break;
        }

        // PORTED_RVA: 0x8d30c30
        public MB3_TextureCombinerPackerMeshBakerFast()
        {
        }
    }
}
