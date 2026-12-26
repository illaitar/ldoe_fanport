#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using DigitalOpus.MB.Core;
using UnityEngine;

public class MB3_TextureBaker : MB3_MeshBakerRoot
{
    public delegate void OnCombinedTexturesCoroutineSuccess();

    public delegate void OnCombinedTexturesCoroutineFail();

    public MB2_LogLevel LOG_LEVEL = MB2_LogLevel.info;
    [SerializeField]
    protected MB2_TextureBakeResults _textureBakeResults;
    [SerializeField]
    protected int _atlasPadding = 1;
    [SerializeField]
    protected int _maxAtlasSize = 8192;
    [SerializeField]
    protected bool _useMaxAtlasWidthOverride;
    [SerializeField]
    protected int _maxAtlasWidthOverride = 8192;
    [SerializeField]
    protected bool _useMaxAtlasHeightOverride;
    [SerializeField]
    protected int _maxAtlasHeightOverride = 8192;
    [SerializeField]
    protected bool _resizePowerOfTwoTextures;
    [SerializeField]
    protected bool _fixOutOfBoundsUVs;
    [SerializeField]
    protected int _maxTilingBakeSize = 1024;
    [SerializeField]
    protected MB2_PackingAlgorithmEnum _packingAlgorithm = MB2_PackingAlgorithmEnum.MeshBakerTexturePacker;
    [SerializeField]
    protected int _layerTexturePackerFastMesh = -1;
    [SerializeField]
    protected bool _meshBakerTexturePackerForcePowerOfTwo = true;
    [SerializeField]
    protected List<ShaderTextureProperty> _customShaderProperties = new List<ShaderTextureProperty>();
    [SerializeField]
    protected List<string> _texturePropNamesToIgnore = new List<string>();
    [SerializeField]
    protected List<string> _customShaderPropNames_Depricated = new List<string>();
    [SerializeField]
    protected MB2_TextureBakeResults.ResultType _resultType;
    [SerializeField]
    protected bool _doMultiMaterial;
    [SerializeField]
    protected bool _doMultiMaterialSplitAtlasesIfTooBig = true;
    [SerializeField]
    protected bool _doMultiMaterialSplitAtlasesIfOBUVs = true;
    [SerializeField]
    protected Material _resultMaterial;
    [SerializeField]
    protected bool _considerNonTextureProperties;
    [SerializeField]
    protected bool _doSuggestTreatment = true;
    private MB3_TextureCombiner.CreateAtlasesCoroutineResult _coroutineResult;
    public MB_MultiMaterial[] resultMaterials = new MB_MultiMaterial[0];
    public MB_MultiMaterialTexArray[] resultMaterialsTexArray = new MB_MultiMaterialTexArray[0];
    public MB_TextureArrayFormatSet[] textureArrayOutputFormats;
    public List<GameObject> objsToMesh;
    public OnCombinedTexturesCoroutineSuccess onBuiltAtlasesSuccess;
    public OnCombinedTexturesCoroutineFail onBuiltAtlasesFail;
    public MB_AtlasesAndRects[] OnCombinedTexturesCoroutineAtlasesAndRects;

    // PORTED_RVA: 0x8cd3934
    public MB3_TextureBaker()
    {
    }

    // PORTED_RVA: 0x8cd1c6c, 0x8cd1c74
    public override MB2_TextureBakeResults textureBakeResults
    {
        get { return _textureBakeResults; }
        set { _textureBakeResults = value; }
    }

    // PORTED_RVA: 0x8cd1c7c
    public virtual int atlasPadding
    {
        set { _atlasPadding = value; }
    }

    // PORTED_RVA: 0x8cd1c84, 0x8cd1c8c
    public virtual int maxAtlasSize
    {
        get { return _maxAtlasSize; }
        set { _maxAtlasSize = value; }
    }

    // PORTED_RVA: 0x8cd1c94
    public virtual bool useMaxAtlasWidthOverride
    {
        set { _useMaxAtlasWidthOverride = value; }
    }

    // PORTED_RVA: 0x8cd1c9c
    public virtual int maxAtlasWidthOverride
    {
        set { _maxAtlasWidthOverride = value; }
    }

    // PORTED_RVA: 0x8cd1ca4
    public virtual bool useMaxAtlasHeightOverride
    {
        set { _useMaxAtlasHeightOverride = value; }
    }

    // PORTED_RVA: 0x8cd1cac
    public virtual int maxAtlasHeightOverride
    {
        set { _maxAtlasHeightOverride = value; }
    }

    // PORTED_RVA: 0x8cd1cb4
    public virtual bool resizePowerOfTwoTextures
    {
        set { _resizePowerOfTwoTextures = value; }
    }

    // PORTED_RVA: 0x8cd1cbc, 0x8cd1cc4
    public virtual bool fixOutOfBoundsUVs
    {
        get { return _fixOutOfBoundsUVs; }
        set { _fixOutOfBoundsUVs = value; }
    }

    // PORTED_RVA: 0x8cd1ccc
    public virtual int maxTilingBakeSize
    {
        set { _maxTilingBakeSize = value; }
    }

    // PORTED_RVA: 0x8cd1cd4, 0x8cd1cdc
    public virtual MB2_PackingAlgorithmEnum packingAlgorithm
    {
        get { return _packingAlgorithm; }
        set { _packingAlgorithm = value; }
    }

    // PORTED_RVA: 0x8cd1ce4
    public virtual int layerForTexturePackerFastMesh
    {
        set { _layerTexturePackerFastMesh = value; }
    }

    // PORTED_RVA: 0x8cd1cec
    public bool meshBakerTexturePackerForcePowerOfTwo
    {
        set { _meshBakerTexturePackerForcePowerOfTwo = value; }
    }

    // PORTED_RVA: 0x8cd1cf4, 0x8cd1cfc
    public virtual List<ShaderTextureProperty> customShaderProperties
    {
        get { return _customShaderProperties; }
        set { _customShaderProperties = value; }
    }

    // PORTED_RVA: 0x8cd1d04, 0x8cd1d0c
    public virtual List<string> texturePropNamesToIgnore
    {
        get { return _texturePropNamesToIgnore; }
        set { _texturePropNamesToIgnore = value; }
    }

    // PORTED_RVA: 0x8cd1d14
    public virtual List<string> customShaderPropNames
    {
        set { _customShaderPropNames_Depricated = value; }
    }

    // PORTED_RVA: 0x8cd1d1c, 0x8cd1d24
    public virtual MB2_TextureBakeResults.ResultType resultType
    {
        get { return _resultType; }
        set { _resultType = value; }
    }

    // PORTED_RVA: 0x8cd1d2c, 0x8cd1d34
    public virtual bool doMultiMaterial
    {
        get { return _doMultiMaterial; }
        set { _doMultiMaterial = value; }
    }

    // PORTED_RVA: 0x8cd1d3c, 0x8cd1d44
    public virtual bool doMultiMaterialSplitAtlasesIfTooBig
    {
        get { return _doMultiMaterialSplitAtlasesIfTooBig; }
        set { _doMultiMaterialSplitAtlasesIfTooBig = value; }
    }

    // PORTED_RVA: 0x8cd1d4c, 0x8cd1d54
    public virtual bool doMultiMaterialSplitAtlasesIfOBUVs
    {
        get { return _doMultiMaterialSplitAtlasesIfOBUVs; }
        set { _doMultiMaterialSplitAtlasesIfOBUVs = value; }
    }

    // PORTED_RVA: 0x8cd1d5c, 0x8cd1d64
    public virtual Material resultMaterial
    {
        get { return _resultMaterial; }
        set { _resultMaterial = value; }
    }

    // PORTED_RVA: 0x8cd1d6c
    public bool considerNonTextureProperties
    {
        set { _considerNonTextureProperties = value; }
    }

    // PORTED_RVA: 0x8cd1d74
    public bool doSuggestTreatment
    {
        set { _doSuggestTreatment = value; }
    }

    // PORTED_RVA: 0x8cd1d7c
    public override List<GameObject> GetObjectsToCombine()
    {
        if (objsToMesh == null)
        {
            objsToMesh = new List<GameObject>();
        }
        return objsToMesh;
    }

    // PORTED_RVA: 0x8cd1e00
    public override void PurgeNullsFromObjectsToCombine()
    {
        if (objsToMesh == null)
        {
            objsToMesh = new List<GameObject>();
        }
        int purged = objsToMesh.RemoveAll(obj => obj == null);
        Debug.Log(string.Format("Purged {0} null references from objects to combine list.", purged));
    }

    // PORTED_RVA: 0x8cd1fe0
    public IEnumerator CreateAtlasesCoroutine(ProgressUpdateDelegate progressInfo, MB3_TextureCombiner.CreateAtlasesCoroutineResult coroutineResult, bool saveAtlasesAsAssets = false, MB2_EditorMethodsInterface editorMethods = null, float maxTimePerFrame = 0.01f)
    {
        yield return _CreateAtlasesCoroutine(progressInfo, coroutineResult, saveAtlasesAsAssets, editorMethods, maxTimePerFrame);
        if (coroutineResult.success && onBuiltAtlasesSuccess != null)
        {
            onBuiltAtlasesSuccess();
        }
        if (!coroutineResult.success && onBuiltAtlasesFail != null)
        {
            onBuiltAtlasesFail();
        }
    }

    // PORTED_RVA: 0x8cd20dc
    private IEnumerator _CreateAtlasesCoroutineAtlases(MB3_TextureCombiner combiner, ProgressUpdateDelegate progressInfo, MB3_TextureCombiner.CreateAtlasesCoroutineResult coroutineResult, bool saveAtlasesAsAssets = false, MB2_EditorMethodsInterface editorMethods = null, float maxTimePerFrame = 0.01f)
    {
        int numResults = _doMultiMaterial ? resultMaterials.Length : 1;
        OnCombinedTexturesCoroutineAtlasesAndRects = new MB_AtlasesAndRects[numResults];
        for (int idx = 0; idx < OnCombinedTexturesCoroutineAtlasesAndRects.Length; idx++)
        {
            OnCombinedTexturesCoroutineAtlasesAndRects[idx] = new MB_AtlasesAndRects();
        }

        for (int idx = 0; idx < OnCombinedTexturesCoroutineAtlasesAndRects.Length; idx++)
        {
            Material resMat;
            List<Material> filterMats;
            if (_doMultiMaterial)
            {
                resMat = resultMaterials[idx].combinedMaterial;
                filterMats = resultMaterials[idx].sourceMaterials;
                combiner.fixOutOfBoundsUVs = resultMaterials[idx].considerMeshUVs;
            }
            else
            {
                resMat = _resultMaterial;
                filterMats = null;
            }

            MB3_TextureCombiner.CombineTexturesIntoAtlasesCoroutineResult stepResult = new MB3_TextureCombiner.CombineTexturesIntoAtlasesCoroutineResult();
            yield return combiner.CombineTexturesIntoAtlasesCoroutine(progressInfo, OnCombinedTexturesCoroutineAtlasesAndRects[idx], resMat, objsToMesh, filterMats, texturePropNamesToIgnore, editorMethods, stepResult, maxTimePerFrame);
            coroutineResult.success = stepResult.success;
            if (!coroutineResult.success)
            {
                coroutineResult.isFinished = true;
                yield break;
            }
        }

        unpackMat2RectMap(OnCombinedTexturesCoroutineAtlasesAndRects);
        if (coroutineResult.success && editorMethods != null)
        {
            editorMethods.GetMaterialPrimaryKeysIfAddressables(textureBakeResults);
        }

        textureBakeResults.resultType = MB2_TextureBakeResults.ResultType.atlas;
        textureBakeResults.resultMaterialsTexArray = new MB_MultiMaterialTexArray[0];
        textureBakeResults.doMultiMaterial = _doMultiMaterial;
        if (!_doMultiMaterial)
        {
            MB_MultiMaterial[] singleMat = new MB_MultiMaterial[1];
            singleMat[0] = new MB_MultiMaterial();
            singleMat[0].combinedMaterial = _resultMaterial;
            singleMat[0].considerMeshUVs = _fixOutOfBoundsUVs;
            singleMat[0].sourceMaterials = new List<Material>();
            for (int idx = 0; idx < textureBakeResults.materialsAndUVRects.Length; idx++)
            {
                singleMat[0].sourceMaterials.Add(textureBakeResults.materialsAndUVRects[idx].material);
            }
            textureBakeResults.resultMaterials = singleMat;
        }
        else
        {
            textureBakeResults.resultMaterials = resultMaterials;
        }

        if (LOG_LEVEL >= MB2_LogLevel.info)
        {
            Debug.Log("Created Atlases");
        }
    }

    // PORTED_RVA: 0x8cd21e0
    internal IEnumerator _CreateAtlasesCoroutineTextureArray(MB3_TextureCombiner combiner, ProgressUpdateDelegate progressInfo, MB3_TextureCombiner.CreateAtlasesCoroutineResult coroutineResult, bool saveAtlasesAsAssets = false, MB2_EditorMethodsInterface editorMethods = null, float maxTimePerFrame = 0.01f)
    {
        MB_TextureArrayResultMaterial[] bakedResultMats = null;
        if (textureArrayOutputFormats == null || textureArrayOutputFormats.Length == 0)
        {
            Debug.LogError("No Texture Array Output Formats. There must be at least one entry.");
            coroutineResult.isFinished = true;
            yield break;
        }

        for (int idx = 0; idx < textureArrayOutputFormats.Length; idx++)
        {
            if (!textureArrayOutputFormats[idx].ValidateTextureImporterFormatsExistsForTextureFormats(editorMethods, idx))
            {
                Debug.LogError("Could not map the selected texture format to a Texture Importer Format. Safest options are ARGB32, or RGB24.");
                coroutineResult.isFinished = true;
                yield break;
            }
        }

        for (int resMatIdx = 0; resMatIdx < resultMaterialsTexArray.Length; resMatIdx++)
        {
            MB_MultiMaterialTexArray resMatEntry = resultMaterialsTexArray[resMatIdx];
            if (resMatEntry.combinedMaterial == null)
            {
                Debug.LogError("Material is null for Texture Array Slice Configuration: " + resMatIdx + ".");
                coroutineResult.isFinished = true;
                yield break;
            }
            List<MB_TexArraySlice> slices = resMatEntry.slices;
            for (int sliceIdx = 0; sliceIdx < slices.Count; sliceIdx++)
            {
                for (int srcIdx = 0; srcIdx < slices[sliceIdx].sourceMaterials.Count; srcIdx++)
                {
                    MB_TexArraySliceRendererMatPair pair = slices[sliceIdx].sourceMaterials[srcIdx];
                    if (pair.sourceMaterial == null)
                    {
                        Debug.LogError("Source material is null for Texture Array Slice Configuration: " + resMatIdx + " slice: " + sliceIdx);
                        coroutineResult.isFinished = true;
                        yield break;
                    }
                    if (slices[sliceIdx].considerMeshUVs && pair.renderer == null)
                    {
                        Debug.LogError("Renderer is null for Texture Array Slice Configuration: " + resMatIdx + " slice: " + sliceIdx + ". If considerUVs is enabled then a renderer must be supplied for each source material. The same source material can be used multiple times.");
                        coroutineResult.isFinished = true;
                        yield break;
                    }
                }
            }
        }

        bakedResultMats = new MB_TextureArrayResultMaterial[resultMaterialsTexArray.Length];
        for (int resMatIdx = 0; resMatIdx < bakedResultMats.Length; resMatIdx++)
        {
            bakedResultMats[resMatIdx] = new MB_TextureArrayResultMaterial();
            int numSlices = resultMaterialsTexArray[resMatIdx].slices.Count;
            MB_AtlasesAndRects[] sliceResults = new MB_AtlasesAndRects[numSlices];
            bakedResultMats[resMatIdx].slices = sliceResults;
            for (int sliceIdx = 0; sliceIdx < numSlices; sliceIdx++)
            {
                sliceResults[sliceIdx] = new MB_AtlasesAndRects();
            }
        }

        for (int resMatIdx = 0; resMatIdx < bakedResultMats.Length; resMatIdx++)
        {
            yield return MB_TextureArrays._CreateAtlasesCoroutineSingleResultMaterial(resMatIdx, bakedResultMats[resMatIdx], resultMaterialsTexArray[resMatIdx], objsToMesh, combiner, textureArrayOutputFormats, resultMaterialsTexArray, customShaderProperties, texturePropNamesToIgnore, progressInfo, coroutineResult, saveAtlasesAsAssets, editorMethods, maxTimePerFrame);
            if (!coroutineResult.success)
            {
                yield break;
            }
        }

        if (coroutineResult.success)
        {
            unpackMat2RectMap(bakedResultMats);
            if (editorMethods != null)
            {
                editorMethods.GetMaterialPrimaryKeysIfAddressables(textureBakeResults);
            }
            textureBakeResults.resultType = MB2_TextureBakeResults.ResultType.textureArray;
            textureBakeResults.resultMaterials = new MB_MultiMaterial[0];
            textureBakeResults.resultMaterialsTexArray = resultMaterialsTexArray;
            if (LOG_LEVEL >= MB2_LogLevel.info)
            {
                Debug.Log("Created Texture2DArrays");
            }
        }
        else if (LOG_LEVEL >= MB2_LogLevel.info)
        {
            Debug.Log("Failed to create Texture2DArrays");
        }
    }

    // PORTED_RVA: 0x8cd22f8
    private IEnumerator _CreateAtlasesCoroutine(ProgressUpdateDelegate progressInfo, MB3_TextureCombiner.CreateAtlasesCoroutineResult coroutineResult, bool saveAtlasesAsAssets = false, MB2_EditorMethodsInterface editorMethods = null, float maxTimePerFrame = 0.01f)
    {
        MBVersionConcrete mbv = new MBVersionConcrete();
        if (!MB3_TextureCombiner._RunCorutineWithoutPauseIsRunning && (mbv.GetMajorVersion() < 5 || (mbv.GetMajorVersion() == 5 && mbv.GetMinorVersion() < 3)))
        {
            Debug.LogError("Running the texture combiner as a coroutine only works in Unity 5.3 and higher");
            coroutineResult.success = false;
            yield break;
        }

        OnCombinedTexturesCoroutineAtlasesAndRects = null;
        if (maxTimePerFrame <= 0f)
        {
            Debug.LogError("maxTimePerFrame must be a value greater than zero");
            coroutineResult.isFinished = true;
            yield break;
        }

        MB2_ValidationLevel vl = Application.isPlaying ? MB2_ValidationLevel.quick : MB2_ValidationLevel.robust;
        if (!MB3_MeshBakerRoot.DoCombinedValidate(this, MB_ObjsToCombineTypes.dontCare, null, vl))
        {
            coroutineResult.isFinished = true;
            yield break;
        }

        if (_doMultiMaterial && !_ValidateResultMaterials())
        {
            coroutineResult.isFinished = true;
            yield break;
        }

        if (resultType != MB2_TextureBakeResults.ResultType.textureArray && !_doMultiMaterial)
        {
            if (_resultMaterial == null)
            {
                Debug.LogError("Combined Material is null please create and assign a result material.");
                coroutineResult.isFinished = true;
                yield break;
            }
            Shader targetShader = _resultMaterial.shader;
            for (int idx = 0; idx < objsToMesh.Count; idx++)
            {
                Material[] mats = MB_Utility.GetGOMaterials(objsToMesh[idx]);
                for (int j = 0; j < mats.Length; j++)
                {
                    Material mat = mats[j];
                    if (mat != null && mat.shader != targetShader)
                    {
                        Debug.LogWarning("Game object " + objsToMesh[idx] + " does not use shader " + targetShader + " it may not have the required textures. If not small solid color textures will be generated.");
                    }
                }
            }
        }

        MB3_TextureCombiner combiner = CreateAndConfigureTextureCombiner();
        combiner.saveAtlasesAsAssets = saveAtlasesAsAssets;
        OnCombinedTexturesCoroutineAtlasesAndRects = null;

        if (resultType == MB2_TextureBakeResults.ResultType.textureArray)
        {
            yield return _CreateAtlasesCoroutineTextureArray(combiner, progressInfo, coroutineResult, saveAtlasesAsAssets, editorMethods, maxTimePerFrame);
        }
        else
        {
            yield return _CreateAtlasesCoroutineAtlases(combiner, progressInfo, coroutineResult, saveAtlasesAsAssets, editorMethods, maxTimePerFrame);
        }

        if (coroutineResult.success)
        {
            MB3_MeshBakerCommon[] childBakers = GetComponentsInChildren<MB3_MeshBakerCommon>();
            for (int idx = 0; idx < childBakers.Length; idx++)
            {
                childBakers[idx].textureBakeResults = textureBakeResults;
            }
        }

        coroutineResult.isFinished = true;
    }

    // PORTED_RVA: 0x8cd23f4
    public MB_AtlasesAndRects[] CreateAtlases(ProgressUpdateDelegate progressInfo, bool saveAtlasesAsAssets = false, MB2_EditorMethodsInterface editorMethods = null)
    {
        MB_AtlasesAndRects[] results = null;
        try
        {
            _coroutineResult = new MB3_TextureCombiner.CreateAtlasesCoroutineResult();
            MB3_TextureCombiner.RunCorutineWithoutPause(CreateAtlasesCoroutine(progressInfo, _coroutineResult, saveAtlasesAsAssets, editorMethods, 1000f), 0);
            if (_coroutineResult.success && textureBakeResults != null)
            {
                results = OnCombinedTexturesCoroutineAtlasesAndRects;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError(ex.Message + "\n" + ex.StackTrace.ToString());
        }
        finally
        {
            if (saveAtlasesAsAssets && editorMethods != null)
            {
                editorMethods.CommitChangesToAssets();
            }
        }
        return results;
    }

    // PORTED_RVA: 0x8cd26dc
    private void unpackMat2RectMap(MB_AtlasesAndRects[] rawResults)
    {
        List<MB_MaterialAndUVRect> allRects = new List<MB_MaterialAndUVRect>();
        for (int idx = 0; idx < rawResults.Length; idx++)
        {
            List<MB_MaterialAndUVRect> matList = rawResults[idx].mat2rect_map;
            if (matList != null)
            {
                for (int j = 0; j < matList.Count; j++)
                {
                    matList[j].textureArraySliceIdx = -1;
                    allRects.Add(matList[j]);
                }
            }
        }
        textureBakeResults.version = MB2_TextureBakeResults.VERSION;
        textureBakeResults.materialsAndUVRects = allRects.ToArray();
    }

    // PORTED_RVA: 0x8cd28e8
    internal void unpackMat2RectMap(MB_TextureArrayResultMaterial[] rawResults)
    {
        List<MB_MaterialAndUVRect> allRects = new List<MB_MaterialAndUVRect>();
        for (int resMatIdx = 0; resMatIdx < rawResults.Length; resMatIdx++)
        {
            MB_AtlasesAndRects[] slices = rawResults[resMatIdx].slices;
            for (int sliceIdx = 0; sliceIdx < slices.Length; sliceIdx++)
            {
                List<MB_MaterialAndUVRect> matList = slices[sliceIdx].mat2rect_map;
                if (matList != null)
                {
                    for (int j = 0; j < matList.Count; j++)
                    {
                        matList[j].textureArraySliceIdx = sliceIdx;
                        allRects.Add(matList[j]);
                    }
                }
            }
        }
        textureBakeResults.version = MB2_TextureBakeResults.VERSION;
        textureBakeResults.materialsAndUVRects = allRects.ToArray();
    }

    // PORTED_RVA: 0x8cd2b34
    public MB3_TextureCombiner CreateAndConfigureTextureCombiner()
    {
        MB3_TextureCombiner combiner = new MB3_TextureCombiner();
        combiner.LOG_LEVEL = LOG_LEVEL;
        combiner.atlasPadding = _atlasPadding;
        combiner.maxAtlasSize = _maxAtlasSize;
        combiner.maxAtlasHeightOverride = _maxAtlasHeightOverride;
        combiner.maxAtlasWidthOverride = _maxAtlasWidthOverride;
        combiner.useMaxAtlasHeightOverride = _useMaxAtlasHeightOverride;
        combiner.useMaxAtlasWidthOverride = _useMaxAtlasWidthOverride;
        combiner.customShaderPropNames = _customShaderProperties;
        combiner.fixOutOfBoundsUVs = _fixOutOfBoundsUVs;
        combiner.maxTilingBakeSize = _maxTilingBakeSize;
        combiner.packingAlgorithm = _packingAlgorithm;
        combiner.layerTexturePackerFastMesh = _layerTexturePackerFastMesh;
        combiner.resultType = _resultType;
        combiner.meshBakerTexturePackerForcePowerOfTwo = _meshBakerTexturePackerForcePowerOfTwo;
        combiner.resizePowerOfTwoTextures = _resizePowerOfTwoTextures;
        combiner.considerNonTextureProperties = _considerNonTextureProperties;
        return combiner;
    }

    // PORTED_RVA: 0x8cd2c34
    public static void ConfigureNewMaterialToMatchOld(Material newMat, Material original)
    {
        if (original == null)
        {
            Debug.LogWarning("Original material is null, could not copy properties to " + newMat + ". Setting shader to " + newMat.shader);
            return;
        }
        newMat.shader = original.shader;
        newMat.CopyPropertiesFromMaterial(original);
        ShaderTextureProperty[] props = MB3_TextureCombinerPipeline.shaderTexPropertyNames;
        for (int idx = 0; idx < props.Length; idx++)
        {
            Vector2 one = Vector2.one;
            Vector2 zero = Vector2.zero;
            if (newMat.HasProperty(props[idx].name))
            {
                newMat.SetTextureOffset(props[idx].name, zero);
                newMat.SetTextureScale(props[idx].name, one);
            }
        }
    }

    // PORTED_RVA: 0x8cd2f04
    private string PrintSet(HashSet<Material> s)
    {
        StringBuilder sb = new StringBuilder();
        foreach (Material m in s)
        {
            sb.Append(m + ",");
        }
        return sb.ToString();
    }

    // PORTED_RVA: 0x8cd30b8
    private bool _ValidateResultMaterials()
    {
        HashSet<Material> matsOnObjects = new HashSet<Material>();
        for (int idx = 0; idx < objsToMesh.Count; idx++)
        {
            if (objsToMesh[idx] != null)
            {
                Material[] mats = MB_Utility.GetGOMaterials(objsToMesh[idx]);
                for (int j = 0; j < mats.Length; j++)
                {
                    if (mats[j] != null)
                    {
                        matsOnObjects.Add(mats[j]);
                    }
                }
            }
        }

        if (resultMaterials.Length < 1)
        {
            Debug.LogError("Using multiple materials but there are no 'Source Material To Combined Mappings'. You need at least one.");
        }

        HashSet<Material> matsInMapping = new HashSet<Material>();
        for (int idx = 0; idx < resultMaterials.Length; idx++)
        {
            for (int other = idx + 1; other < resultMaterials.Length; other++)
            {
                if (resultMaterials[idx].combinedMaterial == resultMaterials[other].combinedMaterial)
                {
                    Debug.LogError(string.Format("Source To Combined Mapping: Submesh {0} and Submesh {1} use the same combined material. These should be different", idx, other));
                    return false;
                }
            }

            MB_MultiMaterial entry = resultMaterials[idx];
            if (entry.combinedMaterial == null)
            {
                Debug.LogError("Combined Material is null please create and assign a result material.");
                return false;
            }

            Shader targetShader = entry.combinedMaterial.shader;
            for (int j = 0; j < entry.sourceMaterials.Count; j++)
            {
                if (entry.sourceMaterials[j] == null)
                {
                    Debug.LogError("There are null entries in the list of Source Materials");
                    return false;
                }
                if (targetShader != entry.sourceMaterials[j].shader)
                {
                    Debug.LogWarning("Source material " + entry.sourceMaterials[j] + " does not use shader " + targetShader + " it may not have the required textures. If not empty textures will be generated.");
                }
                if (matsInMapping.Contains(entry.sourceMaterials[j]))
                {
                    Debug.LogError("A Material " + entry.sourceMaterials[j] + " appears more than once in the list of source materials in the source material to combined mapping. Each source material must be unique.");
                    return false;
                }
                matsInMapping.Add(entry.sourceMaterials[j]);
            }
        }

        if (matsOnObjects.IsProperSubsetOf(matsInMapping))
        {
            matsInMapping.ExceptWith(matsOnObjects);
            Debug.LogWarning("There are materials in the mapping that are not used on your source objects: " + PrintSet(matsInMapping));
        }

        if (resultMaterials != null && resultMaterials.Length > 0 && matsInMapping.IsProperSubsetOf(matsOnObjects))
        {
            matsOnObjects.ExceptWith(matsInMapping);
            Debug.LogError("There are materials on the objects to combine that are not in the mapping: " + PrintSet(matsOnObjects));
            return false;
        }

        return true;
    }
}
