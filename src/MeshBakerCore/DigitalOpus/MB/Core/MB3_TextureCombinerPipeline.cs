#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB3_TextureCombinerPipeline
    {
        public struct CreateAtlasForProperty
        {
            public bool allTexturesAreNull;
            public bool allTexturesAreSame;
            public bool allNonTexturePropsAreSame;
            public bool allSrcMatsOmittedTextureProperty;

            // PORTED_RVA: 0x8d3cd40
            public override string ToString()
            {
                return string.Format("AllTexturesNull={0} areSame={1} nonTexPropsAreSame={2} allSrcMatsOmittedTextureProperty={3}", allTexturesAreNull, allTexturesAreSame, allNonTexturePropsAreSame, allSrcMatsOmittedTextureProperty);
            }
        }

        internal class TexturePipelineData
        {
            internal MB2_TextureBakeResults _textureBakeResults;
            internal int _atlasPadding_pix = 1;
            internal int _maxAtlasWidth = 1;
            internal int _maxAtlasHeight = 1;
            internal bool _useMaxAtlasHeightOverride;
            internal bool _useMaxAtlasWidthOverride;
            internal bool _resizePowerOfTwoTextures;
            internal bool _fixOutOfBoundsUVs;
            internal int _maxTilingBakeSize = 1024;
            internal bool _saveAtlasesAsAssets;
            internal MB2_PackingAlgorithmEnum _packingAlgorithm;
            internal int _layerTexturePackerFastV2 = -1;
            internal bool _meshBakerTexturePackerForcePowerOfTwo = true;
            internal List<ShaderTextureProperty> _customShaderPropNames = new List<ShaderTextureProperty>();
            internal bool _normalizeTexelDensity;
            internal bool _considerNonTextureProperties;
            internal bool doMergeDistinctMaterialTexturesThatWouldExceedAtlasSize;
            internal ColorSpace colorSpace;
            internal MB3_TextureCombinerNonTextureProperties nonTexturePropertyBlender;
            internal List<MB_TexSet> distinctMaterialTextures;
            internal List<GameObject> allObjsToMesh;
            internal List<Material> allowedMaterialsFilter;
            internal List<ShaderTextureProperty> texPropertyNames;
            internal List<string> texPropNamesToIgnore;
            internal CreateAtlasForProperty[] allTexturesAreNullAndSameColor;
            internal MB2_TextureBakeResults.ResultType resultType;
            internal Material resultMaterial;

            internal int numAtlases
            {
                // PORTED_RVA: 0x8d37774
                get
                {
                    if (texPropertyNames != null)
                    {
                        return texPropertyNames.Count;
                    }
                    return 0;
                }
            }

            // PORTED_RVA: 0x8d36f24
            internal bool OnlyOneTextureInAtlasReuseTextures()
            {
                if (distinctMaterialTextures != null && distinctMaterialTextures.Count == 1 && distinctMaterialTextures[0].thisIsOnlyTexSetInAtlas && !_fixOutOfBoundsUVs && !_considerNonTextureProperties)
                {
                    return true;
                }
                return false;
            }

            // PORTED_RVA: 0x8d3cf10
            public TexturePipelineData()
            {
            }
        }

        public static bool USE_EXPERIMENTAL_HOIZONTALVERTICAL = true;

        public static ShaderTextureProperty[] shaderTexPropertyNames = new ShaderTextureProperty[]
        {
            new ShaderTextureProperty("_MainTex", false),
            new ShaderTextureProperty("_BaseMap", false),
            new ShaderTextureProperty("_BaseColorMap", false),
            new ShaderTextureProperty("_BumpMap", true),
            new ShaderTextureProperty("_Normal", true),
            new ShaderTextureProperty("_BumpSpecMap", false),
            new ShaderTextureProperty("_DecalTex", false),
            new ShaderTextureProperty("_MaskMap", false),
            new ShaderTextureProperty("_BentNormalMap", false),
            new ShaderTextureProperty("_TangentMap", false),
            new ShaderTextureProperty("_AnisotropyMap", false),
            new ShaderTextureProperty("_SubsurfaceMaskMap", false),
            new ShaderTextureProperty("_ThicknessMap", false),
            new ShaderTextureProperty("_IridescenceThicknessMap", false),
            new ShaderTextureProperty("_IridescenceMaskMap", false),
            new ShaderTextureProperty("_SpecularColorMap", false),
            new ShaderTextureProperty("_EmissiveColorMap", false),
            new ShaderTextureProperty("_DistortionVectorMap", false),
            new ShaderTextureProperty("_TransmittanceColorMap", false),
            new ShaderTextureProperty("_Detail", false),
            new ShaderTextureProperty("_GlossMap", false),
            new ShaderTextureProperty("_Illum", false),
            new ShaderTextureProperty("_LightTextureB0", false),
            new ShaderTextureProperty("_ParallaxMap", false),
            new ShaderTextureProperty("_TranslucencyMap", false),
            new ShaderTextureProperty("_SpecMap", false),
            new ShaderTextureProperty("_SpecGlossMap", false),
            new ShaderTextureProperty("_TranspMap", false),
            new ShaderTextureProperty("_MetallicGlossMap", false),
            new ShaderTextureProperty("_OcclusionMap", false),
            new ShaderTextureProperty("_EmissionMap", false),
            new ShaderTextureProperty("_DetailMask", false),
        };

        // PORTED_RVA: 0x8d395dc
        internal static bool _ShouldWeCreateAtlasForThisProperty(int propertyIndex, bool considerNonTextureProperties, CreateAtlasForProperty[] allTexturesAreNullAndSameColor)
        {
            CreateAtlasForProperty v = allTexturesAreNullAndSameColor[propertyIndex];
            if (considerNonTextureProperties)
            {
                if (!v.allNonTexturePropsAreSame)
                {
                    return true;
                }
                return !v.allTexturesAreNull;
            }
            return !v.allTexturesAreNull;
        }

        // PORTED_RVA: 0x8d39668
        internal static bool _DoAnySrcMatsHaveProperty(int propertyIndex, CreateAtlasForProperty[] allTexturesAreNullAndSameColor)
        {
            return !allTexturesAreNullAndSameColor[propertyIndex].allSrcMatsOmittedTextureProperty;
        }

        // PORTED_RVA: 0x8d3969c
        internal static bool _CollectPropertyNames(TexturePipelineData data, MB2_LogLevel LOG_LEVEL)
        {
            return _CollectPropertyNames(data.texPropertyNames, data._customShaderPropNames, data.texPropNamesToIgnore, data.resultMaterial, LOG_LEVEL);
        }

        // PORTED_RVA: 0x8d39720
        internal static bool _CollectPropertyNames(List<ShaderTextureProperty> texPropertyNames, List<ShaderTextureProperty> _customShaderPropNames, List<string> texPropsToIgnore, Material resultMaterial, MB2_LogLevel LOG_LEVEL)
        {
            for (int i = 0; i < texPropertyNames.Count; i++)
            {
                ShaderTextureProperty s = _customShaderPropNames.Find((ShaderTextureProperty x) => x.name.Equals(texPropertyNames[i].name));
                if (s != null)
                {
                    _customShaderPropNames.Remove(s);
                }
            }
            if (resultMaterial == null)
            {
                UnityEngine.Debug.LogError("Please assign a result material. The combined mesh will use this material.");
                return false;
            }
            MBVersion.CollectPropertyNames(texPropertyNames, shaderTexPropertyNames, _customShaderPropNames, resultMaterial, LOG_LEVEL);
            for (int i = texPropertyNames.Count - 1; i >= 0; i--)
            {
                for (int j = 0; j < texPropsToIgnore.Count; j++)
                {
                    if (texPropsToIgnore[j].Equals(texPropertyNames[i].name))
                    {
                        texPropertyNames.RemoveAt(i);
                    }
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8d39a74
        public static Texture GetTextureConsideringStandardShaderKeywords(string shaderName, Material mat, string propertyName)
        {
            if ((shaderName.Equals("Standard") || shaderName.Equals("Standard (Specular setup)") || shaderName.Equals("Standard (Roughness setup")) && propertyName.Equals("_EmissionMap") && !mat.IsKeywordEnabled("_EMISSION"))
            {
                return null;
            }
            return mat.GetTexture(propertyName);
        }

        // PORTED_RVA: 0x8d39bac
        internal virtual IEnumerator __Step1_CollectDistinctMatTexturesAndUsedObjects(ProgressUpdateDelegate progressInfo, MB3_TextureCombiner.CombineTexturesIntoAtlasesCoroutineResult result, TexturePipelineData data, MB3_TextureCombiner combiner, MB2_EditorMethodsInterface textureEditorMethods, List<GameObject> usedObjsToMesh, MB2_LogLevel LOG_LEVEL)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            bool outOfBoundsUVs = false;
            Dictionary<int, MB_Utility.MeshAnalysisResult[]> meshAnalysisResultsCache = new Dictionary<int, MB_Utility.MeshAnalysisResult[]>();
            for (int i = 0; i < data.allObjsToMesh.Count; i++)
            {
                GameObject obj = data.allObjsToMesh[i];
                if (progressInfo != null)
                {
                    progressInfo("Collecting textures for " + obj, (float)i / (float)data.allObjsToMesh.Count * 0.5f);
                }
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    UnityEngine.Debug.Log("Collecting textures for object " + obj);
                }
                if (obj == null)
                {
                    UnityEngine.Debug.LogError("The list of objects to mesh contained nulls.");
                    result.success = false;
                    yield break;
                }
                Mesh sharedMesh = MB_Utility.GetMesh(obj);
                if (sharedMesh == null)
                {
                    UnityEngine.Debug.LogError("Object " + obj.name + " in the list of objects to mesh has no mesh.");
                    result.success = false;
                    yield break;
                }
                Material[] sharedMaterials = MB_Utility.GetGOMaterials(obj);
                if (sharedMaterials.Length == 0)
                {
                    UnityEngine.Debug.LogError("Object " + obj.name + " in the list of objects has no materials.");
                    result.success = false;
                    yield break;
                }
                if (!meshAnalysisResultsCache.TryGetValue(sharedMesh.GetInstanceID(), out MB_Utility.MeshAnalysisResult[] mar))
                {
                    mar = new MB_Utility.MeshAnalysisResult[sharedMesh.subMeshCount];
                    for (int j = 0; j < sharedMesh.subMeshCount; j++)
                    {
                        MB_Utility.hasOutOfBoundsUVs(sharedMesh, ref mar[j], j, 0);
                        if (data._normalizeTexelDensity)
                        {
                            mar[j].submeshArea = GetSubmeshArea(sharedMesh, j);
                        }
                        if (data._fixOutOfBoundsUVs && !mar[j].hasUVs)
                        {
                            mar[j].uvRect = new Rect(0f, 0f, 1f, 1f);
                            UnityEngine.Debug.LogWarning("Mesh for object " + obj + " has no UV channel but 'consider UVs' is enabled. Assuming UVs will be generated filling 0,0,1,1 rectangle.");
                        }
                    }
                    meshAnalysisResultsCache.Add(sharedMesh.GetInstanceID(), mar);
                }
                if (data._fixOutOfBoundsUVs && LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    UnityEngine.Debug.Log("Mesh Analysis for object " + obj + " numSubmesh=" + mar.Length + " HasOBUV=" + mar[0].hasOutOfBoundsUVs + " UVrectSubmesh0=" + mar[0].uvRect);
                }
                for (int matIdx = 0; matIdx < sharedMaterials.Length; matIdx++)
                {
                    if (progressInfo != null)
                    {
                        progressInfo(string.Format("Collecting textures for {0} submesh {1}", obj, matIdx), (float)i / (float)data.allObjsToMesh.Count * 0.5f);
                    }
                    Material mat = sharedMaterials[matIdx];
                    if (data.allowedMaterialsFilter != null && !data.allowedMaterialsFilter.Contains(mat))
                    {
                        continue;
                    }
                    outOfBoundsUVs = outOfBoundsUVs || mar[matIdx].hasOutOfBoundsUVs;
                    if (mat.name.Contains("(Instance)"))
                    {
                        UnityEngine.Debug.LogError("The sharedMaterial on object " + obj.name + " has been 'Instanced'. This was probably caused by a script accessing the meshRender.material property in the editor.  The material to UV Rectangle mapping will be incorrect. To fix this recreate the object from its prefab or re-assign its material from the correct asset.");
                        result.success = false;
                        yield break;
                    }
                    if (data._fixOutOfBoundsUVs && !MB_Utility.AreAllSharedMaterialsDistinct(sharedMaterials) && LOG_LEVEL >= MB2_LogLevel.warn)
                    {
                        UnityEngine.Debug.LogWarning("Object " + obj.name + " uses the same material on multiple submeshes. This may generate strange resultAtlasesAndRects especially when used with Consider Mesh UVs. Try duplicating the material.");
                    }
                    MeshBakerMaterialTexture[] mts = new MeshBakerMaterialTexture[data.texPropertyNames.Count];
                    for (int j = 0; j < data.texPropertyNames.Count; j++)
                    {
                        Texture tx = null;
                        Vector2 scale = Vector2.one;
                        Vector2 offset = Vector2.zero;
                        float texelDens = 0f;
                        int isNormalMap = 0;
                        if (mat.HasProperty(data.texPropertyNames[j].name))
                        {
                            Texture txx = GetTextureConsideringStandardShaderKeywords(data.resultMaterial.shader.name, mat, data.texPropertyNames[j].name);
                            if (txx != null)
                            {
                                if (!(txx is Texture2D))
                                {
                                    UnityEngine.Debug.LogError("Object '" + obj.name + "' in the list of objects to mesh uses a Texture that is not a Texture2D. Cannot build atlases with this object.");
                                    result.success = false;
                                    yield break;
                                }
                                tx = txx;
                                TextureFormat f = ((Texture2D)tx).format;
                                bool isNormal = false;
                                if (!Application.isPlaying && textureEditorMethods != null)
                                {
                                    isNormal = textureEditorMethods.IsNormalMap((Texture2D)tx);
                                    isNormalMap = isNormal ? -1 : 1;
                                }
                                if (isNormal || (f != TextureFormat.ARGB32 && f != TextureFormat.RGBA32 && f != TextureFormat.BGRA32 && f != TextureFormat.RGB24 && f != TextureFormat.Alpha8))
                                {
                                    if (Application.isPlaying && data.resultType == MB2_TextureBakeResults.ResultType.atlas && data._packingAlgorithm != MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Fast && data._packingAlgorithm != MB2_PackingAlgorithmEnum.MeshBakerTexturePaker_Fast_V2_Beta)
                                    {
                                        UnityEngine.Debug.LogError("Object " + obj.name + " in the list of objects to mesh uses Texture " + tx.name + " uses format " + f + " that is not in: ARGB32, RGBA32, BGRA32, RGB24, Alpha8 or DXT. These textures cannot be resized at runtime. Try changing texture format. If format says 'compressed' try changing it to 'truecolor'");
                                        result.success = false;
                                        yield break;
                                    }
                                    tx = (Texture2D)mat.GetTexture(data.texPropertyNames[j].name);
                                }
                            }
                            if (tx != null && data._normalizeTexelDensity && mar[j].submeshArea != 0f)
                            {
                                texelDens = (float)(tx.width * tx.height) / mar[j].submeshArea;
                            }
                            GetMaterialScaleAndOffset(mat, data.texPropertyNames[j].name, out offset, out scale);
                        }
                        mts[j] = new MeshBakerMaterialTexture(tx, offset, scale, texelDens, isNormalMap);
                    }
                    data.nonTexturePropertyBlender.CollectAverageValuesOfNonTextureProperties(data.resultMaterial, mat);
                    Vector2 obUVscale = new Vector2(mar[matIdx].uvRect.width, mar[matIdx].uvRect.height);
                    Vector2 obUVoffset = new Vector2(mar[matIdx].uvRect.x, mar[matIdx].uvRect.y);
                    MB_TexSet setOfTextures = new MB_TexSet(mts, obUVoffset, obUVscale, data._fixOutOfBoundsUVs ? MB_TextureTilingTreatment.considerUVs : MB_TextureTilingTreatment.none);
                    MatAndTransformToMerged matt = new MatAndTransformToMerged(new DRect(obUVoffset, obUVscale), data._fixOutOfBoundsUVs, mat);
                    setOfTextures.matsAndGOs.mats.Add(matt);
                    MB_TexSet setOfTextures2 = data.distinctMaterialTextures.Find((MB_TexSet x) => x.IsEqual(setOfTextures, data._fixOutOfBoundsUVs, data.nonTexturePropertyBlender));
                    if (setOfTextures2 != null)
                    {
                        setOfTextures = setOfTextures2;
                    }
                    else
                    {
                        data.distinctMaterialTextures.Add(setOfTextures);
                    }
                    if (!setOfTextures.matsAndGOs.mats.Contains(matt))
                    {
                        setOfTextures.matsAndGOs.mats.Add(matt);
                    }
                    if (!setOfTextures.matsAndGOs.gos.Contains(obj))
                    {
                        setOfTextures.matsAndGOs.gos.Add(obj);
                        if (!usedObjsToMesh.Contains(obj))
                        {
                            usedObjsToMesh.Add(obj);
                        }
                    }
                }
            }
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                UnityEngine.Debug.Log(string.Format("Step1_CollectDistinctTextures collected {0} sets of textures fixOutOfBoundsUV={1} considerNonTextureProperties={2}", data.distinctMaterialTextures.Count, data._fixOutOfBoundsUVs, data._considerNonTextureProperties));
            }
            if (data.distinctMaterialTextures.Count == 0)
            {
                string[] matNames = new string[data.allowedMaterialsFilter.Count];
                for (int i = 0; i < matNames.Length; i++)
                {
                    matNames[i] = data.allowedMaterialsFilter[i].name;
                }
                string allowedMatsStr = string.Join(", ", matNames);
                UnityEngine.Debug.LogError("None of the materials on the objects to combine matched any of the allowed materials for submesh with result material: " + data.resultMaterial + " allowedMaterials: " + allowedMatsStr + ". Do any of the source objects use the allowed materials?");
                result.success = false;
                yield break;
            }
            MB3_TextureCombinerMerging merger = new MB3_TextureCombinerMerging(data._considerNonTextureProperties, data.nonTexturePropertyBlender, data._fixOutOfBoundsUVs, LOG_LEVEL);
            merger.MergeOverlappingDistinctMaterialTexturesAndCalcMaterialSubrects(data.distinctMaterialTextures);
            if (data.doMergeDistinctMaterialTexturesThatWouldExceedAtlasSize)
            {
                merger.MergeDistinctMaterialTexturesThatWouldExceedMaxAtlasSizeAndCalcMaterialSubrects(data.distinctMaterialTextures, Mathf.Max(data._maxAtlasWidth, data._maxAtlasHeight));
            }
            for (int propIdx = 0; propIdx < data.texPropertyNames.Count; propIdx++)
            {
                ShaderTextureProperty prop = data.texPropertyNames[propIdx];
                if (prop.isNormalDontKnow)
                {
                    int isNormalSum = 0;
                    for (int i = 0; i < data.distinctMaterialTextures.Count; i++)
                    {
                        isNormalSum += data.distinctMaterialTextures[i].ts[propIdx].isImportedAsNormalMap;
                    }
                    prop.isNormalDontKnow = false;
                    prop.isNormalMap = isNormalSum < 0;
                }
            }
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                UnityEngine.Debug.Log("Total time Step1_CollectDistinctTextures " + sw.ElapsedMilliseconds.ToString("f5"));
            }
            yield break;
        }

        // PORTED_RVA: 0x8d39cb0
        private static CreateAtlasForProperty[] CalculateAllTexturesAreNullAndSameColor(TexturePipelineData data, MB2_LogLevel LOG_LEVEL)
        {
            CreateAtlasForProperty[] allTexturesAreNullAndSameColor = new CreateAtlasForProperty[data.texPropertyNames.Count];
            for (int j = 0; j < data.texPropertyNames.Count; j++)
            {
                MeshBakerMaterialTexture firstTexture = data.distinctMaterialTextures[0].ts[j];
                Color firstColor = Color.black;
                if (data._considerNonTextureProperties)
                {
                    firstColor = data.nonTexturePropertyBlender.GetColorAsItWouldAppearInAtlasIfNoTexture(data.distinctMaterialTextures[0].matsAndGOs.mats[0].mat, data.texPropertyNames[j]);
                }
                int numTexturesNotNull = 0;
                int numTexturesSameAsFirst = 0;
                int numNonTexturePropertiesSameAsFirst = 0;
                bool allSrcMatsOmitted = true;
                for (int i = 0; i < data.distinctMaterialTextures.Count; i++)
                {
                    MB_TexSet ts = data.distinctMaterialTextures[i];
                    if (!ts.ts[j].isNull)
                    {
                        numTexturesNotNull++;
                    }
                    if (firstTexture.AreTexturesEqual(ts.ts[j]))
                    {
                        numTexturesSameAsFirst++;
                    }
                    if (data._considerNonTextureProperties)
                    {
                        Color col = data.nonTexturePropertyBlender.GetColorAsItWouldAppearInAtlasIfNoTexture(ts.matsAndGOs.mats[0].mat, data.texPropertyNames[j]);
                        if (col == firstColor)
                        {
                            numNonTexturePropertiesSameAsFirst++;
                        }
                    }
                    for (int k = 0; k < ts.matsAndGOs.mats.Count; k++)
                    {
                        allSrcMatsOmitted = !ts.matsAndGOs.mats[k].mat.HasProperty(data.texPropertyNames[j].name);
                    }
                }
                allTexturesAreNullAndSameColor[j].allTexturesAreNull = numTexturesNotNull == 0;
                allTexturesAreNullAndSameColor[j].allTexturesAreSame = numTexturesSameAsFirst == data.distinctMaterialTextures.Count;
                allTexturesAreNullAndSameColor[j].allNonTexturePropsAreSame = numNonTexturePropertiesSameAsFirst == data.distinctMaterialTextures.Count;
                allTexturesAreNullAndSameColor[j].allSrcMatsOmittedTextureProperty |= allSrcMatsOmitted;
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    UnityEngine.Debug.Log(string.Format("AllTexturesAreNullAndSameColor prop: {0} createAtlas:{1}  val:{2}", data.texPropertyNames[j].name, _ShouldWeCreateAtlasForThisProperty(j, data._considerNonTextureProperties, allTexturesAreNullAndSameColor), allTexturesAreNullAndSameColor[j]));
                }
            }
            return allTexturesAreNullAndSameColor;
        }

        // PORTED_RVA: 0x8d3a270
        internal virtual IEnumerator CalculateIdealSizesForTexturesInAtlasAndPadding(ProgressUpdateDelegate progressInfo, MB3_TextureCombiner.CombineTexturesIntoAtlasesCoroutineResult result, TexturePipelineData data, MB3_TextureCombiner combiner, MB2_EditorMethodsInterface textureEditorMethods, MB2_LogLevel LOG_LEVEL)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            MeshBakerMaterialTexture.readyToBuildAtlases = true;
            data.allTexturesAreNullAndSameColor = CalculateAllTexturesAreNullAndSameColor(data, LOG_LEVEL);
            if (MB3_MeshCombiner.EVAL_VERSION)
            {
                List<int> allowedPropIdxs = new List<int>();
                for (int i = 0; i < data.allTexturesAreNullAndSameColor.Length; i++)
                {
                    if (_ShouldWeCreateAtlasForThisProperty(i, data._considerNonTextureProperties, data.allTexturesAreNullAndSameColor))
                    {
                        string propName = data.texPropertyNames[i].name;
                        if (propName.Equals("_Albedo") || propName.Equals("_MainTex") || propName.Equals("_BaseMap") || propName.Equals("_BaseColorMap"))
                        {
                            if (allowedPropIdxs.Count < 2)
                            {
                                allowedPropIdxs.Add(i);
                            }
                        }
                        if (propName.Equals("_BumpMap") || propName.Equals("_Normal") || propName.Equals("_NormalMap") || propName.Equals("_BentNormalMap"))
                        {
                            if (allowedPropIdxs.Count < 2)
                            {
                                allowedPropIdxs.Add(i);
                            }
                        }
                    }
                }
                List<string> ignoredPropNames = new List<string>();
                List<int> ignoredPropIdxs = new List<int>();
                for (int i = 0; i < data.allTexturesAreNullAndSameColor.Length; i++)
                {
                    if (_ShouldWeCreateAtlasForThisProperty(i, data._considerNonTextureProperties, data.allTexturesAreNullAndSameColor))
                    {
                        if (allowedPropIdxs.Count >= 2 && !allowedPropIdxs.Contains(i))
                        {
                            ignoredPropNames.Add(data.texPropertyNames[i].name);
                            ignoredPropIdxs.Add(i);
                        }
                    }
                }
                for (int i = 0; i < ignoredPropIdxs.Count; i++)
                {
                    data.allTexturesAreNullAndSameColor[ignoredPropIdxs[i]].allTexturesAreNull = true;
                    data.allTexturesAreNullAndSameColor[ignoredPropIdxs[i]].allTexturesAreSame = true;
                    data.allTexturesAreNullAndSameColor[ignoredPropIdxs[i]].allNonTexturePropsAreSame = true;
                }
                if (ignoredPropNames.Count > 0)
                {
                    UnityEngine.Debug.LogError("The free version of Mesh Baker will generate a maximum of two atlases per combined material. The source materials had more than two properties with textures. Atlases will not be generated for: " + string.Join(",", ignoredPropNames.ToArray()));
                }
            }

            int _padding = data._atlasPadding_pix;
            if (data.distinctMaterialTextures.Count == 1 && !data._fixOutOfBoundsUVs && !data._considerNonTextureProperties)
            {
                if (LOG_LEVEL >= MB2_LogLevel.info)
                {
                    UnityEngine.Debug.Log("All objects use the same textures in this set of atlases. Original textures will be reused instead of creating atlases.");
                }
                _padding = 0;
                data.distinctMaterialTextures[0].SetThisIsOnlyTexSetInAtlasTrue();
                data.distinctMaterialTextures[0].SetTilingTreatmentAndAdjustEncapsulatingSamplingRect(MB_TextureTilingTreatment.edgeToEdgeXY);
            }

            for (int i = 0; i < data.distinctMaterialTextures.Count; i++)
            {
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    UnityEngine.Debug.Log("Calculating ideal sizes for texSet TexSet " + i + " of " + data.distinctMaterialTextures.Count);
                }
                MB_TexSet txs = data.distinctMaterialTextures[i];
                txs.idealWidth_pix = 1;
                txs.idealHeight_pix = 1;
                int tWidth = 1;
                int tHeight = 1;
                for (int propIdx = 0; propIdx < data.texPropertyNames.Count; propIdx++)
                {
                    if (!_ShouldWeCreateAtlasForThisProperty(propIdx, data._considerNonTextureProperties, data.allTexturesAreNullAndSameColor))
                    {
                        continue;
                    }
                    MeshBakerMaterialTexture matTex = txs.ts[propIdx];
                    if (LOG_LEVEL >= MB2_LogLevel.trace)
                    {
                        UnityEngine.Debug.Log(string.Format("Calculating ideal size for texSet {0} property {1}", i, data.texPropertyNames[propIdx].name));
                    }
                    if (!matTex.matTilingRect.size.Equals(Vector2.one) && data.distinctMaterialTextures.Count > 1 && LOG_LEVEL >= MB2_LogLevel.warn)
                    {
                        UnityEngine.Debug.LogWarning("Texture " + matTex.GetTexName() + "is tiled by " + matTex.matTilingRect.size + " tiling will be baked into a texture with maxSize:" + data._maxTilingBakeSize);
                    }
                    if (!txs.obUVscale.Equals(Vector2.one) && data.distinctMaterialTextures.Count > 1 && data._fixOutOfBoundsUVs && LOG_LEVEL >= MB2_LogLevel.warn)
                    {
                        UnityEngine.Debug.LogWarning("Texture " + matTex.GetTexName() + " has out of bounds UVs that effectively tile by " + txs.obUVscale + " tiling will be baked into a texture with maxSize:" + data._maxTilingBakeSize);
                    }
                    if (matTex.isNull)
                    {
                        Vector2 dim = GetAdjustedForScaleAndOffset2Dimensions(matTex, txs.obUVoffset, txs.obUVscale, data, LOG_LEVEL);
                        if ((int)(dim.x * dim.y) > tWidth * tHeight)
                        {
                            if (LOG_LEVEL >= MB2_LogLevel.trace)
                            {
                                UnityEngine.Debug.Log("    matTex " + matTex.GetTexName() + " " + dim + " has a bigger size than " + tWidth + " " + tHeight);
                            }
                            tWidth = (int)dim.x;
                            tHeight = (int)dim.y;
                        }
                        if (LOG_LEVEL >= MB2_LogLevel.trace)
                        {
                            UnityEngine.Debug.Log(string.Format("No source texture creating a 16x16 texture for {0} texSet {1} srcMat {2}", data.texPropertyNames[propIdx].name, i, txs.matsAndGOs.mats[0].GetMaterialName()));
                        }
                    }
                    if (!matTex.isNull)
                    {
                        Vector2 dim = GetAdjustedForScaleAndOffset2Dimensions(matTex, txs.obUVoffset, txs.obUVscale, data, LOG_LEVEL);
                        if ((int)(dim.x * dim.y) > tWidth * tHeight)
                        {
                            if (LOG_LEVEL >= MB2_LogLevel.trace)
                            {
                                UnityEngine.Debug.Log("    matTex " + matTex.GetTexName() + " " + dim + " has a bigger size than " + tWidth + " " + tHeight);
                            }
                            tWidth = (int)dim.x;
                            tHeight = (int)dim.y;
                        }
                    }
                }
                if (data._resizePowerOfTwoTextures)
                {
                    if (tWidth <= _padding * 5)
                    {
                        UnityEngine.Debug.LogWarning(string.Format("Some of the textures have widths close to the size of the padding. It is not recommended to use _resizePowerOfTwoTextures with widths this small.", txs.ToString()));
                    }
                    if (tHeight <= _padding * 5)
                    {
                        UnityEngine.Debug.LogWarning(string.Format("Some of the textures have heights close to the size of the padding. It is not recommended to use _resizePowerOfTwoTextures with heights this small.", txs.ToString()));
                    }
                    if (IsPowerOfTwo(tWidth))
                    {
                        tWidth -= _padding * 2;
                    }
                    if (IsPowerOfTwo(tHeight))
                    {
                        tHeight -= _padding * 2;
                    }
                    if (tWidth < 1)
                    {
                        tWidth = 1;
                    }
                    if (tHeight < 1)
                    {
                        tHeight = 1;
                    }
                }
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    UnityEngine.Debug.Log("    Ideal size is " + tWidth + " " + tHeight);
                }
                txs.idealWidth_pix = tWidth;
                txs.idealHeight_pix = tHeight;
            }
            data._atlasPadding_pix = _padding;
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                UnityEngine.Debug.Log("Total time Step2 Calculate Ideal Sizes part1: " + sw.Elapsed);
            }
            yield break;
        }

        // PORTED_RVA: 0x8d3a314
        internal virtual AtlasPackingResult[] RunTexturePackerOnly(TexturePipelineData data, bool doSplitIntoMultiAtlasIfTooBig, MB_AtlasesAndRects resultAtlasesAndRects, MB_ITextureCombinerPacker texturePacker, MB2_LogLevel LOG_LEVEL)
        {
            AtlasPackingResult[] atlasPackingResults = texturePacker.CalculateAtlasRectangles(data, doSplitIntoMultiAtlasIfTooBig, LOG_LEVEL);
            FillAtlasPackingResultAuxillaryData(data, atlasPackingResults);
            Texture2D[] atlases = new Texture2D[data.texPropertyNames.Count];
            if (!doSplitIntoMultiAtlasIfTooBig)
            {
                FillResultAtlasesAndRects(data, atlasPackingResults[0], resultAtlasesAndRects, atlases);
            }
            return atlasPackingResults;
        }

        // PORTED_RVA: 0x8d3abe4
        internal virtual MB_ITextureCombinerPacker CreatePacker(bool onlyOneTextureInAtlasReuseTextures, MB2_PackingAlgorithmEnum packingAlgorithm)
        {
            if (onlyOneTextureInAtlasReuseTextures)
            {
                return new MB3_TextureCombinerPackerOneTextureInAtlas();
            }
            if (packingAlgorithm == MB2_PackingAlgorithmEnum.UnitysPackTextures)
            {
                return new MB3_TextureCombinerPackerUnity();
            }
            if (packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Horizontal)
            {
                if (USE_EXPERIMENTAL_HOIZONTALVERTICAL)
                {
                    return new MB3_TextureCombinerPackerMeshBakerHorizontalVertical(MB3_TextureCombinerPackerMeshBakerHorizontalVertical.AtlasDirection.horizontal);
                }
                return new MB3_TextureCombinerPackerMeshBaker();
            }
            if (packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Vertical)
            {
                if (USE_EXPERIMENTAL_HOIZONTALVERTICAL)
                {
                    return new MB3_TextureCombinerPackerMeshBakerHorizontalVertical(MB3_TextureCombinerPackerMeshBakerHorizontalVertical.AtlasDirection.vertical);
                }
                return new MB3_TextureCombinerPackerMeshBaker();
            }
            if (packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker)
            {
                return new MB3_TextureCombinerPackerMeshBaker();
            }
            if (packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Fast)
            {
                return new MB3_TextureCombinerPackerMeshBakerFast();
            }
            if (packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePaker_Fast_V2_Beta)
            {
                return new MB3_TextureCombinerPackerMeshBakerFastV2();
            }
            UnityEngine.Debug.LogError("Unknown texture packer type. " + packingAlgorithm + " This should never happen.");
            return null;
        }

        // PORTED_RVA: 0x8d3ae88
        internal virtual IEnumerator __Step3_BuildAndSaveAtlasesAndStoreResults(MB3_TextureCombiner.CombineTexturesIntoAtlasesCoroutineResult result, ProgressUpdateDelegate progressInfo, TexturePipelineData data, MB3_TextureCombiner combiner, MB_ITextureCombinerPacker packer, AtlasPackingResult atlasPackingResult, MB2_EditorMethodsInterface textureEditorMethods, MB_AtlasesAndRects resultAtlasesAndRects, StringBuilder report, MB2_LogLevel LOG_LEVEL)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            GC.Collect();
            Texture2D[] atlases = new Texture2D[data.numAtlases];
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                UnityEngine.Debug.Log("time Step 3 Create And Save Atlases part 1 " + sw.Elapsed);
            }
            yield return packer.CreateAtlases(progressInfo, data, combiner, atlasPackingResult, atlases, textureEditorMethods, LOG_LEVEL);
            float t3 = sw.ElapsedMilliseconds;
            data.nonTexturePropertyBlender.AdjustNonTextureProperties(data.resultMaterial, data.texPropertyNames, textureEditorMethods);
            if (data.distinctMaterialTextures.Count > 0)
            {
                data.distinctMaterialTextures[0].AdjustResultMaterialNonTextureProperties(data.resultMaterial, data.texPropertyNames);
            }
            if (progressInfo != null)
            {
                progressInfo("Building Report", 0.7f);
            }
            StringBuilder atlasMessage = new StringBuilder();
            atlasMessage.AppendLine("---- Atlases ------");
            for (int i = 0; i < data.numAtlases; i++)
            {
                if (atlases[i] != null)
                {
                    atlasMessage.AppendLine("Created Atlas For: " + data.texPropertyNames[i].name + " h=" + atlases[i].height + " w=" + atlases[i].width);
                }
                else if (!_ShouldWeCreateAtlasForThisProperty(i, data._considerNonTextureProperties, data.allTexturesAreNullAndSameColor))
                {
                    atlasMessage.AppendLine("Did not create atlas for " + data.texPropertyNames[i].name + " because all source textures were null.");
                }
            }
            report.Append(atlasMessage.ToString());
            FillResultAtlasesAndRects(data, atlasPackingResult, resultAtlasesAndRects, atlases);
            if (progressInfo != null)
            {
                progressInfo("Restoring Texture Formats & Read Flags", 0.8f);
            }
            combiner._destroyAllTemporaryTextures();
            if (textureEditorMethods != null)
            {
                textureEditorMethods.RestoreReadFlagsAndFormats(progressInfo);
            }
            if (report != null && LOG_LEVEL >= MB2_LogLevel.info)
            {
                UnityEngine.Debug.Log(report.ToString());
            }
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                UnityEngine.Debug.Log("Time Step 3 Create And Save Atlases part 3 " + ((float)sw.ElapsedMilliseconds - t3).ToString("f5"));
            }
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                UnityEngine.Debug.Log("Total time Step 3 Create And Save Atlases " + sw.Elapsed);
            }
            yield break;
        }

        // PORTED_RVA: 0x8d3a458
        private void FillAtlasPackingResultAuxillaryData(TexturePipelineData data, AtlasPackingResult[] atlasPackingResults)
        {
            for (int i = 0; i < atlasPackingResults.Length; i++)
            {
                List<MB_MaterialAndUVRect> mat2rect_map = new List<MB_MaterialAndUVRect>();
                for (int j = 0; j < atlasPackingResults[i].srcImgIdxs.Length; j++)
                {
                    MB_TexSet ts = data.distinctMaterialTextures[atlasPackingResults[i].srcImgIdxs[j]];
                    List<MatAndTransformToMerged> mats = ts.matsAndGOs.mats;
                    ts.GetRectsForTextureBakeResults(out Rect allPropsUseSameTiling_encapsulatingSamplingRect, out Rect propsUseDifferntTiling_obUVRect);
                    for (int k = 0; k < mats.Count; k++)
                    {
                        Rect matTilingRect = ts.GetMaterialTilingRectForTextureBakerResults(k);
                        MB_MaterialAndUVRect key = new MB_MaterialAndUVRect(mats[k].mat, atlasPackingResults[i].rects[j], ts.allTexturesUseSameMatTiling, matTilingRect, allPropsUseSameTiling_encapsulatingSamplingRect, propsUseDifferntTiling_obUVRect, ts.tilingTreatment, mats[k].objName);
                        key.objectsThatUse = new List<GameObject>(ts.matsAndGOs.gos);
                        mat2rect_map.Add(key);
                    }
                }
                atlasPackingResults[i].data = mat2rect_map;
            }
        }

        // PORTED_RVA: 0x8d3a83c
        private void FillResultAtlasesAndRects(TexturePipelineData data, AtlasPackingResult atlasPackingResult, MB_AtlasesAndRects resultAtlasesAndRects, Texture2D[] atlases)
        {
            List<MB_MaterialAndUVRect> mat2rect_map = new List<MB_MaterialAndUVRect>();
            for (int i = 0; i < data.distinctMaterialTextures.Count; i++)
            {
                MB_TexSet ts = data.distinctMaterialTextures[i];
                List<MatAndTransformToMerged> mats = ts.matsAndGOs.mats;
                ts.GetRectsForTextureBakeResults(out Rect allPropsUseSameTiling_encapsulatingSamplingRect, out Rect propsUseDifferntTiling_obUVRect);
                for (int j = 0; j < mats.Count; j++)
                {
                    Rect matTilingRect = ts.GetMaterialTilingRectForTextureBakerResults(j);
                    MB_MaterialAndUVRect key = new MB_MaterialAndUVRect(mats[j].mat, atlasPackingResult.rects[i], ts.allTexturesUseSameMatTiling, matTilingRect, allPropsUseSameTiling_encapsulatingSamplingRect, propsUseDifferntTiling_obUVRect, ts.tilingTreatment, mats[j].objName);
                    if (!mat2rect_map.Contains(key))
                    {
                        mat2rect_map.Add(key);
                    }
                }
            }
            resultAtlasesAndRects.atlases = atlases;
            resultAtlasesAndRects.texPropertyNames = ShaderTextureProperty.GetNames(data.texPropertyNames);
            resultAtlasesAndRects.mat2rect_map = mat2rect_map;
        }

        // PORTED_RVA: 0x8d3aff0
        internal virtual StringBuilder GenerateReport(TexturePipelineData data)
        {
            StringBuilder report = new StringBuilder();
            if (data.numAtlases > 0)
            {
                report = new StringBuilder();
                report.AppendLine("Report");
                if (data.texPropNamesToIgnore.Count > 0)
                {
                    report.Append("Ignoring texture properties: ");
                    for (int i = 0; i < data.texPropNamesToIgnore.Count; i++)
                    {
                        report.Append(data.texPropNamesToIgnore[i]);
                        report.Append(", ");
                    }
                    report.AppendLine();
                }
                for (int i = 0; i < data.distinctMaterialTextures.Count; i++)
                {
                    MB_TexSet txs = data.distinctMaterialTextures[i];
                    report.AppendLine("----------");
                    report.Append("This set of textures will be a rectangle in the atlas. It will be resized to:" + txs.idealWidth_pix + "x" + txs.idealHeight_pix + "\n");
                    for (int j = 0; j < txs.ts.Length; j++)
                    {
                        if (!txs.ts[j].isNull)
                        {
                            report.Append("   [" + data.texPropertyNames[j].name + " " + txs.ts[j].GetTexName() + " " + txs.ts[j].width + "x" + txs.ts[j].height + "]");
                            if (txs.ts[j].matTilingRect.size != Vector2.one || txs.ts[j].matTilingRect.min != Vector2.zero)
                            {
                                report.AppendFormat(" material scale {0} offset{1} ", txs.ts[j].matTilingRect.size.ToString("G4"), txs.ts[j].matTilingRect.min.ToString("G4"));
                            }
                            if (txs.obUVscale != Vector2.one || txs.obUVoffset != Vector2.zero)
                            {
                                report.AppendFormat(" obUV scale {0} offset{1} ", txs.obUVscale.ToString("G4"), txs.obUVoffset.ToString("G4"));
                            }
                            report.AppendLine("");
                        }
                        else
                        {
                            report.Append("   [" + data.texPropertyNames[j].name + " null ");
                            if (!_ShouldWeCreateAtlasForThisProperty(j, data._considerNonTextureProperties, data.allTexturesAreNullAndSameColor))
                            {
                                report.Append("no atlas will be created all textures null]\n");
                            }
                            else
                            {
                                report.AppendFormat("a 16x16 texture will be created]\n");
                            }
                        }
                    }
                    report.AppendLine("");
                    report.Append("Materials using this rectangle:");
                    for (int j = 0; j < txs.matsAndGOs.mats.Count; j++)
                    {
                        report.Append(txs.matsAndGOs.mats[j].mat.name + ", ");
                    }
                    report.AppendLine("");
                }
            }
            return report;
        }

        // PORTED_RVA: 0x8d3bb64
        internal static MB2_TexturePacker CreateTexturePacker(MB2_PackingAlgorithmEnum _packingAlgorithm)
        {
            if (_packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker)
            {
                return new MB2_TexturePackerRegular();
            }
            if (_packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Fast)
            {
                return new MB2_TexturePackerRegular();
            }
            if (_packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePaker_Fast_V2_Beta)
            {
                return new MB2_TexturePackerRegular();
            }
            if (_packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Horizontal)
            {
                MB2_TexturePackerHorizontalVert tp = new MB2_TexturePackerHorizontalVert();
                tp.packingOrientation = MB2_TexturePackerHorizontalVert.TexturePackingOrientation.horizontal;
                return tp;
            }
            if (_packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Vertical)
            {
                MB2_TexturePackerHorizontalVert tp = new MB2_TexturePackerHorizontalVert();
                tp.packingOrientation = MB2_TexturePackerHorizontalVert.TexturePackingOrientation.vertical;
                return tp;
            }
            UnityEngine.Debug.LogError("packing algorithm must be one of the MeshBaker options to create a Texture Packer");
            return null;
        }

        // PORTED_RVA: 0x8d38370
        internal static Vector2 GetAdjustedForScaleAndOffset2Dimensions(MeshBakerMaterialTexture source, Vector2 obUVoffset, Vector2 obUVscale, TexturePipelineData data, MB2_LogLevel LOG_LEVEL)
        {
            if (source.matTilingRect.x == 0.0 && source.matTilingRect.y == 0.0 && source.matTilingRect.width == 1.0 && source.matTilingRect.height == 1.0)
            {
                if (!data._fixOutOfBoundsUVs || (obUVoffset.x == 0f && obUVoffset.y == 0f && obUVscale.x == 1f && obUVscale.y == 1f))
                {
                    return new Vector2(source.width, source.height);
                }
            }
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                UnityEngine.Debug.Log("GetAdjustedForScaleAndOffset2Dimensions: " + source.GetTexName() + " " + obUVoffset + " " + obUVscale);
            }
            Rect r = source.GetEncapsulatingSamplingRect().GetRect();
            float newWidth = r.width * (float)source.width;
            float newHeight = r.height * (float)source.height;
            if (newWidth > (float)data._maxTilingBakeSize)
            {
                newWidth = data._maxTilingBakeSize;
            }
            if (newHeight > (float)data._maxTilingBakeSize)
            {
                newHeight = data._maxTilingBakeSize;
            }
            if (newWidth < 1f)
            {
                newWidth = 1f;
            }
            if (newHeight < 1f)
            {
                newHeight = 1f;
            }
            return new Vector2(newWidth, newHeight);
        }

        // PORTED_RVA: 0x8d3bca0
        internal static void GetMaterialScaleAndOffset(Material mat, string propertyName, out Vector2 offset, out Vector2 scale)
        {
            if (mat == null)
            {
                UnityEngine.Debug.LogError("Material was null. Should never happen.");
                offset = Vector2.zero;
                scale = Vector2.one;
                return;
            }
            MB3_ShadersThatShareTiling.GetScaleAndOffsetForTextureProp(mat, propertyName, out offset, out scale);
        }

        // PORTED_RVA: 0x8d3bdf4
        internal static float GetSubmeshArea(Mesh m, int submeshIdx)
        {
            if (submeshIdx >= m.subMeshCount || submeshIdx < 0)
            {
                return 0f;
            }
            Vector3[] verts = m.vertices;
            int[] indices = m.GetIndices(submeshIdx);
            float area = 0f;
            for (int i = 0; i < indices.Length; i += 3)
            {
                Vector3 a = verts[indices[i]];
                Vector3 b = verts[indices[i + 1]];
                Vector3 c = verts[indices[i + 2]];
                area += Vector3.Cross(b - a, c - a).magnitude / 2f;
            }
            return area;
        }

        // PORTED_RVA: 0x8d3bff4
        internal static bool IsPowerOfTwo(int x)
        {
            return (x & (x - 1)) == 0;
        }

        // PORTED_RVA: 0x8d3c004
        public MB3_TextureCombinerPipeline()
        {
        }
    }
}
