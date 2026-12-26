// PORTED_CLASS: DigitalOpus.MB.Core.MB3_TextureCombinerPackerMeshBakerFastV2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace DigitalOpus.MB.Core
{
    internal class MB3_TextureCombinerPackerMeshBakerFastV2 : MB_ITextureCombinerPacker
    {
        private Mesh mesh;
        private GameObject renderAtlasesGO;
        private GameObject cameraGameObject;

        // PORTED_RVA: 0x8d31a00
        public bool Validate(MB3_TextureCombinerPipeline.TexturePipelineData data)
        {
            string layerName = LayerMask.LayerToName(data._layerTexturePackerFastV2);
            if (string.IsNullOrEmpty(layerName))
            {
                Debug.LogError("The MB3_MeshBaker -> 'Atlas Render Layer' has not been set. This should be set to a layer that has no other renderers on it.");
                return false;
            }
            if (Application.isEditor)
            {
                Renderer[] rs = UnityEngine.Object.FindObjectsOfType<Renderer>();
                bool anyOnLayer = false;
                for (int i = 0; i < rs.Length; i++)
                {
                    if (rs[i].gameObject.layer == data._layerTexturePackerFastV2)
                    {
                        anyOnLayer = true;
                    }
                }
                if (anyOnLayer)
                {
                    Debug.LogError("There are Renderers in the scene that are on layer '" + layerName + "'. 'Atlas Render Layer' layer should have no renderers that use it.");
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8d31be8
        public IEnumerator ConvertTexturesToReadableFormats(ProgressUpdateDelegate progressInfo, MB3_TextureCombiner.CombineTexturesIntoAtlasesCoroutineResult result, MB3_TextureCombinerPipeline.TexturePipelineData data, MB3_TextureCombiner combiner, MB2_EditorMethodsInterface textureEditorMethods, MB2_LogLevel LOG_LEVEL)
        {
            yield break;
        }

        // PORTED_RVA: 0x8d31c68
        public virtual AtlasPackingResult[] CalculateAtlasRectangles(MB3_TextureCombinerPipeline.TexturePipelineData data, bool doMultiAtlas, MB2_LogLevel LOG_LEVEL)
        {
            return MB3_TextureCombinerPackerRoot.CalculateAtlasRectanglesStatic(data, doMultiAtlas, LOG_LEVEL);
        }

        // PORTED_RVA: 0x8d31c74
        public IEnumerator CreateAtlases(ProgressUpdateDelegate progressInfo, MB3_TextureCombinerPipeline.TexturePipelineData data, MB3_TextureCombiner combiner, AtlasPackingResult packedAtlasRects, Texture2D[] atlases, MB2_EditorMethodsInterface textureEditorMethods, MB2_LogLevel LOG_LEVEL)
        {
            int atlasSizeX = packedAtlasRects.atlasX;
            int atlasSizeY = packedAtlasRects.atlasY;
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log("Generated atlas will be " + atlasSizeX + "x" + atlasSizeY);
            }
            int layer = data._layerTexturePackerFastV2;
            mesh = new Mesh();
            renderAtlasesGO = null;
            cameraGameObject = null;
            try
            {
                Stopwatch sw = new Stopwatch();
                sw.Start();
                renderAtlasesGO = new GameObject("MBrenderAtlasesGO");
                cameraGameObject = new GameObject("MBCameraGameObject");
                MB3_AtlasPackerRenderTextureUsingMesh atlasRenderer = new MB3_AtlasPackerRenderTextureUsingMesh();
                OneTimeSetup(atlasRenderer, renderAtlasesGO, cameraGameObject, atlasSizeX, atlasSizeY, data._atlasPadding_pix, layer, LOG_LEVEL);
                if (data._considerNonTextureProperties && LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("Blend Non-Texture Properties has limited functionality when used with Mesh Baker Texture Packer Fast.");
                }
                List<Material> generatedMats = new List<Material>();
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
                        if (progressInfo != null)
                        {
                            progressInfo("Creating Atlas '" + data.texPropertyNames[propIdx].name + "'", 0.01f);
                        }
                        if (LOG_LEVEL >= MB2_LogLevel.debug)
                        {
                            Debug.Log("About to render " + data.texPropertyNames[propIdx].name + " isNormal=" + data.texPropertyNames[propIdx].isNormalMap);
                        }
                        generatedMats.Clear();
                        MB3_AtlasPackerRenderTextureUsingMesh.MeshAtlas.BuildAtlas(packedAtlasRects, data.distinctMaterialTextures, propIdx, packedAtlasRects.atlasX, packedAtlasRects.atlasY, mesh, generatedMats, data.texPropertyNames[propIdx], data, combiner, textureEditorMethods, LOG_LEVEL);
                        renderAtlasesGO.GetComponent<MeshFilter>().sharedMesh = mesh;
                        renderAtlasesGO.GetComponent<MeshRenderer>().sharedMaterials = generatedMats.ToArray();
                        atlas = atlasRenderer.DoRenderAtlas(cameraGameObject, packedAtlasRects.atlasX, packedAtlasRects.atlasY, data.texPropertyNames[propIdx].isNormalMap, data.texPropertyNames[propIdx]);
                        for (int i = 0; i < generatedMats.Count; i++)
                        {
                            MB_Utility.Destroy(generatedMats[i]);
                        }
                        generatedMats.Clear();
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
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    Debug.LogFormat("Timing MB3_TextureCombinerPackerMeshBakerFastV2.CreateAtlases={0}", sw.ElapsedMilliseconds * 0.001f);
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
                if (cameraGameObject != null)
                {
                    MB_Utility.Destroy(cameraGameObject);
                }
                if (mesh != null)
                {
                    MB_Utility.Destroy(mesh);
                }
            }
            yield break;
        }

        // PORTED_RVA: 0x8d31da8
        private void OneTimeSetup(MB3_AtlasPackerRenderTextureUsingMesh atlasRenderer, GameObject atlasMesh, GameObject cameraGameObject, int atlasWidth, int atlasHeight, int padding, int layer, MB2_LogLevel logLevel)
        {
            atlasMesh.AddComponent<MeshFilter>();
            atlasMesh.AddComponent<MeshRenderer>();
            atlasMesh.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            atlasMesh.transform.position = new Vector3(0f, 0f, 0.5f);
            atlasMesh.gameObject.layer = layer;
            atlasRenderer.Initialize(layer, atlasWidth, atlasHeight, padding, logLevel);
            atlasRenderer.SetupCameraGameObject(cameraGameObject);
        }

        // PORTED_RVA: 0x8d320b0
        public MB3_TextureCombinerPackerMeshBakerFastV2()
        {
        }
    }
}
