#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB_TextureArrays
    {
        internal class TexturePropertyData
        {
            public bool[] doMips;
            public int[] numMipMaps;
            public TextureFormat[] formats;
            public MB_TextureCompressionQuality[] compressionQualities;
            public Vector2[] sizes;

            // PORTED_RVA: 0x8d42c4c
            public TexturePropertyData()
            {
            }
        }

        // PORTED_RVA: 0x8d410e8
        internal static bool[] DetermineWhichPropertiesHaveTextures(MB_AtlasesAndRects[] resultAtlasesAndRectSlices)
        {
            bool[] hasTex = new bool[resultAtlasesAndRectSlices[0].texPropertyNames.Length];
            for (int i = 0; i < hasTex.Length; i++)
            {
                hasTex[i] = false;
            }
            for (int slice = 0; slice < resultAtlasesAndRectSlices.Length; slice++)
            {
                for (int prop = 0; prop < hasTex.Length; prop++)
                {
                    if (resultAtlasesAndRectSlices[slice].atlases[prop] != null)
                    {
                        hasTex[prop] = true;
                    }
                }
            }
            return hasTex;
        }

        // PORTED_RVA: 0x8d41270
        private static bool IsLinearProperty(List<ShaderTextureProperty> shaderPropertyNames, string shaderProperty)
        {
            for (int i = 0; i < shaderPropertyNames.Count; i++)
            {
                if (shaderPropertyNames[i].name == shaderProperty && shaderPropertyNames[i].isNormalMap)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8d41344
        internal static Texture2DArray[] CreateTextureArraysForResultMaterial(TexturePropertyData texPropertyData, List<ShaderTextureProperty> masterListOfTexProperties, MB_AtlasesAndRects[] resultAtlasesAndRectSlices, bool[] hasTexForProperty, MB3_TextureCombiner combiner, MB2_LogLevel LOG_LEVEL)
        {
            string[] propNames = resultAtlasesAndRectSlices[0].texPropertyNames;
            Texture2DArray[] arrays = new Texture2DArray[propNames.Length];
            for (int prop = 0; prop < propNames.Length; prop++)
            {
                if (!hasTexForProperty[prop])
                {
                    continue;
                }
                int w = (int)texPropertyData.sizes[prop].x;
                int h = (int)texPropertyData.sizes[prop].y;
                int depth = resultAtlasesAndRectSlices.Length;
                string propName = propNames[prop];
                int mipCount = texPropertyData.numMipMaps[prop];
                TextureFormat format = texPropertyData.formats[prop];
                bool doMips = texPropertyData.doMips[prop];
                MBVersion.GetProjectColorSpace();
                bool isLinear = IsLinearProperty(masterListOfTexProperties, propName);
                Texture2DArray texArray = new Texture2DArray(w, h, depth, format, doMips, isLinear);
                if (LOG_LEVEL >= MB2_LogLevel.info)
                {
                    Debug.LogFormat("Creating Texture2DArray for property: {0} w: {1} h: {2} format: {3} doMips: {4} isLinear: {5}", propName, w, h, format, doMips, isLinear);
                }
                for (int slice = 0; slice < depth; slice++)
                {
                    Texture2D tex = resultAtlasesAndRectSlices[slice].atlases[prop];
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        Debug.LogFormat("Slice: {0}  texture: {1}", slice, tex);
                    }
                    if (tex == null)
                    {
                        if (LOG_LEVEL >= MB2_LogLevel.trace)
                        {
                            Debug.LogFormat("Texture is null for slice: {0} creating temporary texture", slice);
                        }
                        tex = combiner._createTemporaryTexture(propName, w, h, format, doMips, isLinear);
                    }
                    for (int mip = 0; mip < mipCount; mip++)
                    {
                        Graphics.CopyTexture(tex, 0, mip, texArray, slice, mip);
                    }
                }
                arrays[prop] = texArray;
            }
            return arrays;
        }

        // PORTED_RVA: 0x8d41acc
        internal static bool ConvertTexturesToReadableFormat(TexturePropertyData texturePropertyData, MB_AtlasesAndRects[] resultAtlasesAndRectSlices, bool[] hasTexForProperty, List<ShaderTextureProperty> textureShaderProperties, MB3_TextureCombiner combiner, MB2_LogLevel logLevel, List<Texture2D> createdTemporaryTextureAssets, MB2_EditorMethodsInterface textureEditorMethods)
        {
            for (int prop = 0; prop < hasTexForProperty.Length; prop++)
            {
                if (!hasTexForProperty[prop])
                {
                    continue;
                }
                TextureFormat targetFormat = texturePropertyData.formats[prop];
                MB_TextureCompressionQuality targetQuality = texturePropertyData.compressionQualities[prop];
                if (textureEditorMethods != null && !textureEditorMethods.TextureImporterFormatExistsForTextureFormat(targetFormat))
                {
                    Debug.LogError("Could not find target importer format matching " + targetFormat);
                    return false;
                }
                int targetW = (int)texturePropertyData.sizes[prop].x;
                int targetH = (int)texturePropertyData.sizes[prop].y;
                for (int slice = 0; slice < resultAtlasesAndRectSlices.Length; slice++)
                {
                    Texture2D tex = resultAtlasesAndRectSlices[slice].atlases[prop];
                    if (tex != null)
                    {
                        if (!MBVersion.IsTextureReadable(tex))
                        {
                            if (textureEditorMethods == null)
                            {
                                Debug.LogError("Source texture must be readable: " + tex);
                                return false;
                            }
                            textureEditorMethods.SetReadWriteFlag(tex, true, true);
                        }
                        bool isAsset = textureEditorMethods == null || textureEditorMethods.IsAnAsset(tex);
                        if (logLevel >= MB2_LogLevel.trace)
                        {
                            Debug.Log("Considering format of texture: " + tex + " format:" + tex.format);
                        }
                        if (Application.isPlaying)
                        {
                            if (tex.width != targetW || tex.height != targetH || tex.format != targetFormat)
                            {
                                Debug.LogError("If creating Texture Arrays at runtime then source textures must be the same size as the texture array and in the same format as the texture array.Texture " + tex.name + " is not in the correct format or does not have the correct size. (" + tex.width + ", " + tex.height + ", " + tex.format);
                                return false;
                            }
                        }
                        else if (tex.width != targetW || tex.height != targetH || (!isAsset && tex.format != targetFormat))
                        {
                            resultAtlasesAndRectSlices[slice].atlases[prop] = textureEditorMethods.CreateTemporaryAssetCopy(textureShaderProperties[prop], tex, targetW, targetH, targetFormat, logLevel);
                            createdTemporaryTextureAssets.Add(resultAtlasesAndRectSlices[slice].atlases[prop]);
                        }
                        else if (tex.format != targetFormat)
                        {
                            textureEditorMethods.ConvertTextureFormat_PlatformOverride(tex, targetFormat, targetQuality, textureShaderProperties[prop].isNormalMap);
                        }
                    }
                    if (resultAtlasesAndRectSlices[slice].atlases[prop].format != targetFormat)
                    {
                        Debug.LogError("Could not convert texture to format " + targetFormat + ". This can happen if the target build platform in build settings does not support textures in this format. It may be necessary to switch the build platform in order to build texture arrays in this format.");
                        return false;
                    }
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8d425ac
        internal static void FindBestSizeAndMipCountAndFormatForTextureArrays(List<ShaderTextureProperty> texPropertyNames, int maxAtlasSize, MB_TextureArrayFormatSet targetFormatSet, MB_AtlasesAndRects[] resultAtlasesAndRectSlices, TexturePropertyData texturePropertyData)
        {
            texturePropertyData.sizes = new Vector2[texPropertyNames.Count];
            texturePropertyData.doMips = new bool[texPropertyNames.Count];
            texturePropertyData.numMipMaps = new int[texPropertyNames.Count];
            texturePropertyData.formats = new TextureFormat[texPropertyNames.Count];
            texturePropertyData.compressionQualities = new MB_TextureCompressionQuality[texPropertyNames.Count];
            for (int prop = 0; prop < texPropertyNames.Count; prop++)
            {
                texturePropertyData.sizes[prop] = new Vector2(16f, 16f);
                bool hasMips = false;
                int maxMips = 1;
                for (int slice = 0; slice < resultAtlasesAndRectSlices.Length; slice++)
                {
                    Texture2D tex = resultAtlasesAndRectSlices[slice].atlases[prop];
                    if (tex != null)
                    {
                        if (tex.mipmapCount > 1)
                        {
                            hasMips = true;
                        }
                        maxMips = Mathf.Max(maxMips, tex.mipmapCount);
                        texturePropertyData.sizes[prop].x = Mathf.Min(Mathf.Max(texturePropertyData.sizes[prop].x, tex.width), maxAtlasSize);
                        texturePropertyData.sizes[prop].y = Mathf.Min(Mathf.Max(texturePropertyData.sizes[prop].y, tex.height), maxAtlasSize);
                        texturePropertyData.formats[prop] = targetFormatSet.GetFormatForProperty(texPropertyNames[prop].name, out texturePropertyData.compressionQualities[prop]);
                    }
                }
                int maxAllowedMips = Mathf.CeilToInt((float)Math.Log(maxAtlasSize, 2.0)) + 1;
                texturePropertyData.numMipMaps[prop] = Mathf.Min(maxAllowedMips, maxMips);
                texturePropertyData.doMips[prop] = hasMips;
            }
        }

        // PORTED_RVA: 0x8d42aa4
        public static IEnumerator _CreateAtlasesCoroutineSingleResultMaterial(int resMatIdx, MB_TextureArrayResultMaterial bakedMatsAndSlicesResMat, MB_MultiMaterialTexArray resMatConfig, List<GameObject> objsToMesh, MB3_TextureCombiner combiner, MB_TextureArrayFormatSet[] textureArrayOutputFormats, MB_MultiMaterialTexArray[] resultMaterialsTexArray, List<ShaderTextureProperty> customShaderProperties, List<string> texPropNamesToIgnore, ProgressUpdateDelegate progressInfo, MB3_TextureCombiner.CreateAtlasesCoroutineResult coroutineResult, bool saveAtlasesAsAssets = false, MB2_EditorMethodsInterface editorMethods = default, float maxTimePerFrame = 0.01f)
        {
            MB2_LogLevel LOG_LEVEL = combiner.LOG_LEVEL;
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log("Baking atlases for result material " + resMatIdx + " num slices:" + resMatConfig.slices.Count);
            }
            List<MB3_TextureCombiner.TemporaryTexture> tempTextures = new List<MB3_TextureCombiner.TemporaryTexture>();
            combiner.saveAtlasesAsAssets = false;
            List<MB_TexArraySlice> slices = resMatConfig.slices;
            for (int sliceIdx = 0; sliceIdx < slices.Count; sliceIdx++)
            {
                List<MB_TexArraySliceRendererMatPair> slicePairs = slices[sliceIdx].sourceMaterials;
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    Debug.Log(" Baking atlases for result material:" + resMatIdx + " slice:" + sliceIdx);
                }
                Material resMat = resMatConfig.combinedMaterial;
                combiner.fixOutOfBoundsUVs = slices[sliceIdx].considerMeshUVs;
                MB3_TextureCombiner.CombineTexturesIntoAtlasesCoroutineResult sliceResult = new MB3_TextureCombiner.CombineTexturesIntoAtlasesCoroutineResult();
                MB_AtlasesAndRects sliceAtlasesAndRects = bakedMatsAndSlicesResMat.slices[sliceIdx];
                List<Material> allowedMats = new List<Material>();
                slices[sliceIdx].GetAllUsedMaterials(allowedMats);
                List<GameObject> sliceObjs = slices[sliceIdx].GetAllUsedRenderers(objsToMesh);
                yield return combiner.CombineTexturesIntoAtlasesCoroutine(progressInfo, sliceAtlasesAndRects, resMat, sliceObjs, allowedMats, texPropNamesToIgnore, editorMethods, sliceResult, maxTimePerFrame, null, false, false);
                coroutineResult.success = sliceResult.success;
                if (!coroutineResult.success)
                {
                    coroutineResult.isFinished = true;
                    yield break;
                }
                for (int propIdx = 0; propIdx < sliceAtlasesAndRects.atlases.Length; propIdx++)
                {
                    Texture2D atlas = sliceAtlasesAndRects.atlases[propIdx];
                    if (atlas != null)
                    {
                        bool isSourceTex = false;
                        for (int j = 0; j < slicePairs.Count; j++)
                        {
                            Material srcMat = slicePairs[j].sourceMaterial;
                            if (srcMat.HasProperty(sliceAtlasesAndRects.texPropertyNames[propIdx]) && srcMat.GetTexture(sliceAtlasesAndRects.texPropertyNames[propIdx]) == atlas)
                            {
                                isSourceTex = true;
                                break;
                            }
                        }
                        if (!isSourceTex)
                        {
                            tempTextures.Add(new MB3_TextureCombiner.TemporaryTexture(sliceAtlasesAndRects.texPropertyNames[propIdx], atlas));
                        }
                    }
                }
            }

            combiner.saveAtlasesAsAssets = saveAtlasesAsAssets;
            for (int i = 0; i < tempTextures.Count; i++)
            {
                combiner.AddTemporaryTexture(tempTextures[i]);
            }

            List<ShaderTextureProperty> masterListOfTexProperties = new List<ShaderTextureProperty>();
            MB3_TextureCombinerPipeline._CollectPropertyNames(masterListOfTexProperties, customShaderProperties, texPropNamesToIgnore, resMatConfig.combinedMaterial, LOG_LEVEL);
            bool[] hasTexForProperty = DetermineWhichPropertiesHaveTextures(bakedMatsAndSlicesResMat.slices);
            List<Texture2D> createdTemporaryTextureAssets = new List<Texture2D>();
            try
            {
                Dictionary<string, MB_TexArrayForProperty> prop2TexArray = new Dictionary<string, MB_TexArrayForProperty>();
                for (int i = 0; i < masterListOfTexProperties.Count; i++)
                {
                    if (hasTexForProperty[i])
                    {
                        prop2TexArray.Add(masterListOfTexProperties[i].name, new MB_TexArrayForProperty(masterListOfTexProperties[i].name, new MB_TextureArrayReference[textureArrayOutputFormats.Length]));
                    }
                }
                MB3_TextureCombinerNonTextureProperties nonTexProps = new MB3_TextureCombinerNonTextureProperties(LOG_LEVEL, combiner.considerNonTextureProperties);
                nonTexProps.LoadTextureBlendersIfNeeded(resMatConfig.combinedMaterial);
                nonTexProps.AdjustNonTextureProperties(resMatConfig.combinedMaterial, masterListOfTexProperties, editorMethods);

                for (int fmtIdx = 0; fmtIdx < textureArrayOutputFormats.Length; fmtIdx++)
                {
                    MB_TextureArrayFormatSet formatSet = textureArrayOutputFormats[fmtIdx];
                    if (editorMethods != null)
                    {
                        editorMethods.Clear();
                    }
                    TexturePropertyData propData = new TexturePropertyData();
                    FindBestSizeAndMipCountAndFormatForTextureArrays(masterListOfTexProperties, combiner.maxAtlasSize, formatSet, bakedMatsAndSlicesResMat.slices, propData);

                    for (int propIdx = 0; propIdx < hasTexForProperty.Length; propIdx++)
                    {
                        if (!hasTexForProperty[propIdx])
                        {
                            continue;
                        }
                        TextureFormat fmt = propData.formats[propIdx];
                        int w = (int)propData.sizes[propIdx].x;
                        int h = (int)propData.sizes[propIdx].y;
                        for (int sliceIdx = 0; sliceIdx < bakedMatsAndSlicesResMat.slices.Length; sliceIdx++)
                        {
                            if (bakedMatsAndSlicesResMat.slices[sliceIdx].atlases[propIdx] == null)
                            {
                                Texture2D solid = new Texture2D(w, h, TextureFormat.ARGB32, propData.doMips[propIdx]);
                                Color c = nonTexProps.GetColorForTemporaryTexture(resMatConfig.slices[sliceIdx].sourceMaterials[0].sourceMaterial, masterListOfTexProperties[propIdx]);
                                MB_Utility.setSolidColor(solid, c);
                                bakedMatsAndSlicesResMat.slices[sliceIdx].atlases[propIdx] = editorMethods.CreateTemporaryAssetCopy(masterListOfTexProperties[propIdx], solid, w, h, fmt, LOG_LEVEL);
                                createdTemporaryTextureAssets.Add(bakedMatsAndSlicesResMat.slices[sliceIdx].atlases[propIdx]);
                                MB_Utility.Destroy(solid);
                            }
                        }
                    }

                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        Debug.Log("Converting source textures to readable formats.");
                    }
                    if (!ConvertTexturesToReadableFormat(propData, bakedMatsAndSlicesResMat.slices, hasTexForProperty, masterListOfTexProperties, combiner, LOG_LEVEL, createdTemporaryTextureAssets, editorMethods))
                    {
                        continue;
                    }
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        Debug.Log("Creating texture array");
                    }
                    Texture2DArray[] createdArrays = CreateTextureArraysForResultMaterial(propData, masterListOfTexProperties, bakedMatsAndSlicesResMat.slices, hasTexForProperty, combiner, LOG_LEVEL);
                    for (int propIdx = 0; propIdx < createdArrays.Length; propIdx++)
                    {
                        if (!hasTexForProperty[propIdx])
                        {
                            continue;
                        }
                        MB_TextureArrayReference arrRef = new MB_TextureArrayReference(formatSet.name, createdArrays[propIdx]);
                        prop2TexArray[masterListOfTexProperties[propIdx].name].formats[fmtIdx] = arrRef;
                        if (saveAtlasesAsAssets)
                        {
                            TextureFormat fmt = formatSet.GetFormatForProperty(masterListOfTexProperties[propIdx].name, out MB_TextureCompressionQuality _);
                            editorMethods.SaveTextureArrayToAssetDatabase(createdArrays[propIdx], fmt, bakedMatsAndSlicesResMat.slices[0].texPropertyNames[propIdx], propIdx, resMatConfig.combinedMaterial);
                        }
                    }
                }

                resMatConfig.textureProperties = new List<MB_TexArrayForProperty>();
                foreach (MB_TexArrayForProperty item in prop2TexArray.Values)
                {
                    resMatConfig.textureProperties.Add(item);
                }
            }
            finally
            {
                if (editorMethods != null)
                {
                    editorMethods.RestoreReadFlagsAndFormats(progressInfo);
                }
                combiner._destroyAllTemporaryTextures();
                for (int i = 0; i < createdTemporaryTextureAssets.Count; i++)
                {
                    if (editorMethods != null)
                    {
                        editorMethods.DestroyAsset(createdTemporaryTextureAssets[i]);
                    }
                }
                createdTemporaryTextureAssets.Clear();
            }
        }

        // PORTED_RVA: 0x8d42c44
        public MB_TextureArrays()
        {
        }
    }
}
