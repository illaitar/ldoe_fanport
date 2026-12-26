#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    [Serializable]
    public class MB3_TextureCombiner
    {
        public class CreateAtlasesCoroutineResult
        {
            public bool success = true;
            public bool isFinished;

            // PORTED_RVA: 0x8d261a0
            public CreateAtlasesCoroutineResult()
            {
            }
        }

        internal class TemporaryTexture
        {
            internal string property;
            internal Texture2D texture;

            // PORTED_RVA: 0x8d257fc
            public TemporaryTexture(string prop, Texture2D tex)
            {
                property = prop;
                texture = tex;
            }
        }

        public class CombineTexturesIntoAtlasesCoroutineResult
        {
            public bool success = true;
            public bool isFinished;

            // PORTED_RVA: 0x8d246a0
            public CombineTexturesIntoAtlasesCoroutineResult()
            {
            }
        }

        public const int TEMP_SOLID_COLOR_TEXTURE_SIZE = 16;
        public MB2_LogLevel LOG_LEVEL = MB2_LogLevel.info;
        [SerializeField]
        protected MB2_TextureBakeResults _textureBakeResults;
        [SerializeField]
        protected int _atlasPadding = 1;
        [SerializeField]
        protected int _maxAtlasSize = 1;
        [SerializeField]
        protected int _maxAtlasWidthOverride = 8192;
        [SerializeField]
        protected int _maxAtlasHeightOverride = 8192;
        [SerializeField]
        protected bool _useMaxAtlasWidthOverride;
        [SerializeField]
        protected bool _useMaxAtlasHeightOverride;
        [SerializeField]
        protected bool _resizePowerOfTwoTextures;
        [SerializeField]
        protected bool _fixOutOfBoundsUVs;
        [SerializeField]
        protected int _layerTexturePackerFastMesh = -1;
        [SerializeField]
        protected int _maxTilingBakeSize = 1024;
        [SerializeField]
        protected bool _saveAtlasesAsAssets;
        [SerializeField]
        protected MB2_TextureBakeResults.ResultType _resultType;
        [SerializeField]
        protected MB2_PackingAlgorithmEnum _packingAlgorithm;
        [SerializeField]
        protected bool _meshBakerTexturePackerForcePowerOfTwo = true;
        [SerializeField]
        protected List<ShaderTextureProperty> _customShaderPropNames = new List<ShaderTextureProperty>();
        [SerializeField]
        protected bool _normalizeTexelDensity;
        [SerializeField]
        protected bool _considerNonTextureProperties;
        protected bool _doMergeDistinctMaterialTexturesThatWouldExceedAtlasSize;
        private List<TemporaryTexture> _temporaryTextures = new List<TemporaryTexture>();
        public static bool _RunCorutineWithoutPauseIsRunning;

        // PORTED_RVA: 0x8d2609c
        public MB3_TextureCombiner()
        {
        }

        // PORTED_RVA: 0x8d2419c, 0x8d241a4
        public MB2_TextureBakeResults textureBakeResults
        {
            get { return _textureBakeResults; }
            set { _textureBakeResults = value; }
        }

        // PORTED_RVA: 0x8d241ac, 0x8d241b4
        public int atlasPadding
        {
            get { return _atlasPadding; }
            set { _atlasPadding = value; }
        }

        // PORTED_RVA: 0x8d241bc, 0x8d241c4
        public int maxAtlasSize
        {
            get { return _maxAtlasSize; }
            set { _maxAtlasSize = value; }
        }

        // PORTED_RVA: 0x8d241cc, 0x8d241d4
        public virtual int maxAtlasWidthOverride
        {
            get { return _maxAtlasWidthOverride; }
            set { _maxAtlasWidthOverride = value; }
        }

        // PORTED_RVA: 0x8d241dc, 0x8d241e4
        public virtual int maxAtlasHeightOverride
        {
            get { return _maxAtlasHeightOverride; }
            set { _maxAtlasHeightOverride = value; }
        }

        // PORTED_RVA: 0x8d241ec, 0x8d241f4
        public virtual bool useMaxAtlasWidthOverride
        {
            get { return _useMaxAtlasWidthOverride; }
            set { _useMaxAtlasWidthOverride = value; }
        }

        // PORTED_RVA: 0x8d241fc, 0x8d24204
        public virtual bool useMaxAtlasHeightOverride
        {
            get { return _useMaxAtlasHeightOverride; }
            set { _useMaxAtlasHeightOverride = value; }
        }

        // PORTED_RVA: 0x8d2420c, 0x8d24214
        public bool resizePowerOfTwoTextures
        {
            get { return _resizePowerOfTwoTextures; }
            set { _resizePowerOfTwoTextures = value; }
        }

        // PORTED_RVA: 0x8d2421c, 0x8d24224
        public bool fixOutOfBoundsUVs
        {
            get { return _fixOutOfBoundsUVs; }
            set { _fixOutOfBoundsUVs = value; }
        }

        // PORTED_RVA: 0x8d2422c, 0x8d24234
        public int layerTexturePackerFastMesh
        {
            get { return _layerTexturePackerFastMesh; }
            set { _layerTexturePackerFastMesh = value; }
        }

        // PORTED_RVA: 0x8d2423c, 0x8d24244
        public int maxTilingBakeSize
        {
            get { return _maxTilingBakeSize; }
            set { _maxTilingBakeSize = value; }
        }

        // PORTED_RVA: 0x8d2424c, 0x8d24254
        public bool saveAtlasesAsAssets
        {
            get { return _saveAtlasesAsAssets; }
            set { _saveAtlasesAsAssets = value; }
        }

        // PORTED_RVA: 0x8d2425c, 0x8d24264
        public MB2_TextureBakeResults.ResultType resultType
        {
            get { return _resultType; }
            set { _resultType = value; }
        }

        // PORTED_RVA: 0x8d2426c, 0x8d24274
        public MB2_PackingAlgorithmEnum packingAlgorithm
        {
            get { return _packingAlgorithm; }
            set { _packingAlgorithm = value; }
        }

        // PORTED_RVA: 0x8d2427c, 0x8d24284
        public bool meshBakerTexturePackerForcePowerOfTwo
        {
            get { return _meshBakerTexturePackerForcePowerOfTwo; }
            set { _meshBakerTexturePackerForcePowerOfTwo = value; }
        }

        // PORTED_RVA: 0x8d2428c, 0x8d24294
        public List<ShaderTextureProperty> customShaderPropNames
        {
            get { return _customShaderPropNames; }
            set { _customShaderPropNames = value; }
        }

        // PORTED_RVA: 0x8d2429c, 0x8d242a4
        public bool considerNonTextureProperties
        {
            get { return _considerNonTextureProperties; }
            set { _considerNonTextureProperties = value; }
        }

        // PORTED_RVA: 0x8d242ac, 0x8d242b4
        public bool doMergeDistinctMaterialTexturesThatWouldExceedAtlasSize
        {
            get { return _doMergeDistinctMaterialTexturesThatWouldExceedAtlasSize; }
            set { _doMergeDistinctMaterialTexturesThatWouldExceedAtlasSize = value; }
        }

        // PORTED_RVA: 0x8d242bc
        public static void RunCorutineWithoutPause(IEnumerator cor, int recursionDepth)
        {
            if (recursionDepth == 0)
            {
                _RunCorutineWithoutPauseIsRunning = true;
            }
            if (recursionDepth > 20)
            {
                UnityEngine.Debug.LogError("Recursion Depth Exceeded.");
                return;
            }
            while (cor.MoveNext())
            {
                object retObj = cor.Current;
                if (retObj is YieldInstruction)
                {
                }
                else if (retObj != null && retObj is IEnumerator)
                {
                    RunCorutineWithoutPause((IEnumerator)cor.Current, recursionDepth + 1);
                }
            }
            if (recursionDepth == 0)
            {
                _RunCorutineWithoutPauseIsRunning = false;
            }
        }

        // PORTED_RVA: 0x8d2455c
        public bool CombineTexturesIntoAtlases(ProgressUpdateDelegate progressInfo, MB_AtlasesAndRects resultAtlasesAndRects, Material resultMaterial, List<GameObject> objsToMesh, List<Material> allowedMaterialsFilter, List<string> texPropsToIgnore, MB2_EditorMethodsInterface textureEditorMethods = null, List<AtlasPackingResult> packingResults = null, bool onlyPackRects = false, bool splitAtlasWhenPackingIfTooBig = false)
        {
            CombineTexturesIntoAtlasesCoroutineResult result = new CombineTexturesIntoAtlasesCoroutineResult();
            RunCorutineWithoutPause(_CombineTexturesIntoAtlases(progressInfo, result, resultAtlasesAndRects, resultMaterial, objsToMesh, allowedMaterialsFilter, texPropsToIgnore, textureEditorMethods, packingResults, onlyPackRects, splitAtlasWhenPackingIfTooBig), 0);
            if (!result.success)
            {
                UnityEngine.Debug.LogError("Failed to generate atlases.");
            }
            return result.success;
        }

        // PORTED_RVA: 0x8d24814
        public IEnumerator CombineTexturesIntoAtlasesCoroutine(ProgressUpdateDelegate progressInfo, MB_AtlasesAndRects resultAtlasesAndRects, Material resultMaterial, List<GameObject> objsToMesh, List<Material> allowedMaterialsFilter, List<string> texPropsToIgnore, MB2_EditorMethodsInterface textureEditorMethods = null, CombineTexturesIntoAtlasesCoroutineResult coroutineResult = null, float maxTimePerFrame = 0.01f, List<AtlasPackingResult> packingResults = null, bool onlyPackRects = false, bool splitAtlasWhenPackingIfTooBig = false)
        {
            if (!_RunCorutineWithoutPauseIsRunning && (MBVersion.GetMajorVersion() < 5 || (MBVersion.GetMajorVersion() == 5 && MBVersion.GetMinorVersion() < 3)))
            {
                UnityEngine.Debug.LogError("Running the texture combiner as a coroutine only works in Unity 5.3 and higher");
                yield return null;
            }
            coroutineResult.success = true;
            coroutineResult.isFinished = false;
            if (maxTimePerFrame <= 0f)
            {
                UnityEngine.Debug.LogError("maxTimePerFrame must be a value greater than zero");
                coroutineResult.isFinished = true;
                yield break;
            }
            yield return _CombineTexturesIntoAtlases(progressInfo, coroutineResult, resultAtlasesAndRects, resultMaterial, objsToMesh, allowedMaterialsFilter, texPropsToIgnore, textureEditorMethods, packingResults, onlyPackRects, splitAtlasWhenPackingIfTooBig);
            coroutineResult.isFinished = true;
        }

        // PORTED_RVA: 0x8d246b0
        private IEnumerator _CombineTexturesIntoAtlases(ProgressUpdateDelegate progressInfo, CombineTexturesIntoAtlasesCoroutineResult result, MB_AtlasesAndRects resultAtlasesAndRects, Material resultMaterial, List<GameObject> objsToMesh, List<Material> allowedMaterialsFilter, List<string> texPropsToIgnore, MB2_EditorMethodsInterface textureEditorMethods, List<AtlasPackingResult> atlasPackingResult, bool onlyPackRects, bool splitAtlasWhenPackingIfTooBig)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            try
            {
                _temporaryTextures.Clear();
                MeshBakerMaterialTexture.readyToBuildAtlases = false;
                if (textureEditorMethods != null)
                {
                    textureEditorMethods.Clear();
                    textureEditorMethods.OnPreTextureBake();
                }

                if (splitAtlasWhenPackingIfTooBig && !onlyPackRects)
                {
                    UnityEngine.Debug.LogError("Can only use 'splitAtlasWhenPackingIfTooLarge' with 'onlyPackRects'");
                    result.success = false;
                    yield break;
                }

                if (objsToMesh == null || objsToMesh.Count == 0)
                {
                    UnityEngine.Debug.LogError("No meshes to combine. Please assign some meshes to combine.");
                    result.success = false;
                    yield break;
                }

                if (_atlasPadding < 0)
                {
                    UnityEngine.Debug.LogError("Atlas padding must be zero or greater.");
                    result.success = false;
                    yield break;
                }

                if (_maxTilingBakeSize < 2 || _maxTilingBakeSize > 8192)
                {
                    UnityEngine.Debug.LogError("Invalid value for max tiling bake size.");
                    result.success = false;
                    yield break;
                }

                for (int i = 0; i < objsToMesh.Count; i++)
                {
                    Material[] ms = MB_Utility.GetGOMaterials(objsToMesh[i]);
                    for (int j = 0; j < ms.Length; j++)
                    {
                        if (ms[j] == null)
                        {
                            UnityEngine.Debug.LogError("Game object " + objsToMesh[i] + " has a null material");
                            result.success = false;
                            yield break;
                        }
                    }
                }

                if (progressInfo != null)
                {
                    progressInfo("Collecting textures for " + objsToMesh.Count + " meshes.", 0.01f);
                }

                MB3_TextureCombinerPipeline.TexturePipelineData data = LoadPipelineData(resultMaterial, new List<ShaderTextureProperty>(), objsToMesh, allowedMaterialsFilter, texPropsToIgnore, new List<MB_TexSet>());
                if (!MB3_TextureCombinerPipeline._CollectPropertyNames(data, LOG_LEVEL))
                {
                    result.success = false;
                    yield break;
                }

                if (_fixOutOfBoundsUVs && (_packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Horizontal || _packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Vertical))
                {
                    if (LOG_LEVEL >= MB2_LogLevel.info)
                    {
                        UnityEngine.Debug.LogWarning("'Consider Mesh UVs' is enabled but packing algorithm is MeshBakerTexturePacker_Horizontal or MeshBakerTexturePacker_Vertical. It is recommended to use these packers without using 'Consider Mesh UVs'");
                    }
                }

                data.nonTexturePropertyBlender.LoadTextureBlendersIfNeeded(data.resultMaterial);

                if (onlyPackRects)
                {
                    yield return __RunTexturePackerOnly(result, resultAtlasesAndRects, data, splitAtlasWhenPackingIfTooBig, textureEditorMethods, atlasPackingResult);
                }
                else
                {
                    yield return __CombineTexturesIntoAtlases(progressInfo, result, resultAtlasesAndRects, data, textureEditorMethods);
                }
            }
            finally
            {
                _destroyAllTemporaryTextures();
                if (textureEditorMethods != null)
                {
                    textureEditorMethods.RestoreReadFlagsAndFormats(progressInfo);
                    textureEditorMethods.OnPostTextureBake();
                }
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    UnityEngine.Debug.Log("===== Done creating atlases for " + resultMaterial + " Total time to create atlases " + sw.Elapsed.ToString());
                }
            }
        }

        // PORTED_RVA: 0x8d249dc
        private MB3_TextureCombinerPipeline.TexturePipelineData LoadPipelineData(Material resultMaterial, List<ShaderTextureProperty> texPropertyNames, List<GameObject> objsToMesh, List<Material> allowedMaterialsFilter, List<string> texPropsToIgnore, List<MB_TexSet> distinctMaterialTextures)
        {
            MB3_TextureCombinerPipeline.TexturePipelineData data = new MB3_TextureCombinerPipeline.TexturePipelineData();
            data._textureBakeResults = _textureBakeResults;
            data._atlasPadding_pix = _atlasPadding;
            if (_packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Vertical && _useMaxAtlasHeightOverride)
            {
                data._maxAtlasHeight = _maxAtlasHeightOverride;
                data._useMaxAtlasHeightOverride = true;
            }
            else
            {
                data._maxAtlasHeight = _maxAtlasSize;
            }
            if (_packingAlgorithm == MB2_PackingAlgorithmEnum.MeshBakerTexturePacker_Horizontal && _useMaxAtlasWidthOverride)
            {
                data._maxAtlasWidth = _maxAtlasWidthOverride;
                data._useMaxAtlasWidthOverride = true;
            }
            else
            {
                data._maxAtlasWidth = _maxAtlasSize;
            }
            data._saveAtlasesAsAssets = _saveAtlasesAsAssets;
            data.resultType = _resultType;
            data._resizePowerOfTwoTextures = _resizePowerOfTwoTextures;
            data._fixOutOfBoundsUVs = _fixOutOfBoundsUVs;
            data._maxTilingBakeSize = _maxTilingBakeSize;
            data._packingAlgorithm = _packingAlgorithm;
            data._layerTexturePackerFastV2 = _layerTexturePackerFastMesh;
            data._meshBakerTexturePackerForcePowerOfTwo = _meshBakerTexturePackerForcePowerOfTwo;
            data._customShaderPropNames = _customShaderPropNames;
            data._normalizeTexelDensity = _normalizeTexelDensity;
            data._considerNonTextureProperties = _considerNonTextureProperties;
            data.doMergeDistinctMaterialTexturesThatWouldExceedAtlasSize = _doMergeDistinctMaterialTexturesThatWouldExceedAtlasSize;
            data.nonTexturePropertyBlender = new MB3_TextureCombinerNonTextureProperties(LOG_LEVEL, _considerNonTextureProperties);
            data.resultMaterial = resultMaterial;
            data.distinctMaterialTextures = distinctMaterialTextures;
            data.allObjsToMesh = objsToMesh;
            data.allowedMaterialsFilter = allowedMaterialsFilter;
            data.texPropertyNames = texPropertyNames;
            data.texPropNamesToIgnore = texPropsToIgnore;
            data.colorSpace = MBVersion.GetProjectColorSpace();
            return data;
        }

        // PORTED_RVA: 0x8d25384
        private IEnumerator __CombineTexturesIntoAtlases(ProgressUpdateDelegate progressInfo, CombineTexturesIntoAtlasesCoroutineResult result, MB_AtlasesAndRects resultAtlasesAndRects, MB3_TextureCombinerPipeline.TexturePipelineData data, MB2_EditorMethodsInterface textureEditorMethods)
        {
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                UnityEngine.Debug.Log("__CombineTexturesIntoAtlases texture properties in shader:" + data.texPropertyNames.Count + " objsToMesh:" + data.allObjsToMesh.Count + " _fixOutOfBoundsUVs:" + data._fixOutOfBoundsUVs);
            }
            if (progressInfo != null)
            {
                progressInfo("Collecting textures ", 0.01f);
            }

            MB3_TextureCombinerPipeline pipeline = new MB3_TextureCombinerPipeline();
            List<GameObject> usedObjsToMesh = new List<GameObject>();
            yield return pipeline.__Step1_CollectDistinctMatTexturesAndUsedObjects(progressInfo, result, data, this, textureEditorMethods, usedObjsToMesh, LOG_LEVEL);
            if (!result.success)
            {
                yield break;
            }

            yield return pipeline.CalculateIdealSizesForTexturesInAtlasAndPadding(progressInfo, result, data, this, textureEditorMethods, LOG_LEVEL);
            if (!result.success)
            {
                yield break;
            }

            StringBuilder report = pipeline.GenerateReport(data);
            MB_ITextureCombinerPacker texturePaker = pipeline.CreatePacker(data.OnlyOneTextureInAtlasReuseTextures(), data._packingAlgorithm);
            if (!texturePaker.Validate(data))
            {
                result.success = false;
                yield break;
            }

            yield return texturePaker.ConvertTexturesToReadableFormats(progressInfo, result, data, this, textureEditorMethods, LOG_LEVEL);
            if (!result.success)
            {
                yield break;
            }

            AtlasPackingResult[] packedAtlasRects = texturePaker.CalculateAtlasRectangles(data, false, LOG_LEVEL);
            yield return pipeline.__Step3_BuildAndSaveAtlasesAndStoreResults(result, progressInfo, data, this, texturePaker, packedAtlasRects[0], textureEditorMethods, resultAtlasesAndRects, report, LOG_LEVEL);
        }

        // PORTED_RVA: 0x8d25494
        private IEnumerator __RunTexturePackerOnly(CombineTexturesIntoAtlasesCoroutineResult result, MB_AtlasesAndRects resultAtlasesAndRects, MB3_TextureCombinerPipeline.TexturePipelineData data, bool splitAtlasWhenPackingIfTooBig, MB2_EditorMethodsInterface textureEditorMethods, List<AtlasPackingResult> packingResult)
        {
            MB3_TextureCombinerPipeline pipeline = new MB3_TextureCombinerPipeline();
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                UnityEngine.Debug.Log("__RunTexturePacker texture properties in shader:" + data.texPropertyNames.Count + " objsToMesh:" + data.allObjsToMesh.Count + " _fixOutOfBoundsUVs:" + data._fixOutOfBoundsUVs);
            }

            List<GameObject> usedObjsToMesh = new List<GameObject>();
            yield return pipeline.__Step1_CollectDistinctMatTexturesAndUsedObjects(null, result, data, this, textureEditorMethods, usedObjsToMesh, LOG_LEVEL);
            if (!result.success)
            {
                yield break;
            }

            data.allTexturesAreNullAndSameColor = new MB3_TextureCombinerPipeline.CreateAtlasForProperty[data.texPropertyNames.Count];
            yield return pipeline.CalculateIdealSizesForTexturesInAtlasAndPadding(null, result, data, this, textureEditorMethods, LOG_LEVEL);
            if (!result.success)
            {
                yield break;
            }

            MB_ITextureCombinerPacker texturePaker = pipeline.CreatePacker(data.OnlyOneTextureInAtlasReuseTextures(), data._packingAlgorithm);
            AtlasPackingResult[] apr = pipeline.RunTexturePackerOnly(data, splitAtlasWhenPackingIfTooBig, resultAtlasesAndRects, texturePaker, LOG_LEVEL);
            for (int i = 0; i < apr.Length; i++)
            {
                packingResult.Add(apr[i]);
            }
        }

        // PORTED_RVA: 0x8d255b0
        internal int _getNumTemporaryTextures()
        {
            return _temporaryTextures.Count;
        }

        // PORTED_RVA: 0x8d255f8
        public Texture2D _createTemporaryTexture(string propertyName, int w, int h, TextureFormat texFormat, bool mipMaps, bool linear)
        {
            Texture2D t = new Texture2D(w, h, texFormat, mipMaps, linear);
            t.name = string.Format("tmp{0}_{1}x{2}", _temporaryTextures.Count, w, h);
            MB_Utility.setSolidColor(t, Color.clear);
            TemporaryTexture tt = new TemporaryTexture(propertyName, t);
            _temporaryTextures.Add(tt);
            return t;
        }

        // PORTED_RVA: 0x8d25840
        internal void AddTemporaryTexture(TemporaryTexture tt)
        {
            _temporaryTextures.Add(tt);
        }

        // PORTED_RVA: 0x8d258ec
        internal Texture2D _createTextureCopy(string propertyName, Texture2D t)
        {
            Texture2D tx = MB_Utility.createTextureCopy(t);
            tx.name = string.Format("tmpCopy{0}_{1}x{2}", _temporaryTextures.Count, tx.width, tx.height);
            TemporaryTexture tt = new TemporaryTexture(propertyName, tx);
            _temporaryTextures.Add(tt);
            return tx;
        }

        // PORTED_RVA: 0x8d25ac0
        internal Texture2D _resizeTexture(string propertyName, Texture2D t, int w, int h)
        {
            if (LOG_LEVEL >= MB2_LogLevel.trace)
            {
                // no log in binary
            }
            Texture2D tx = MB_Utility.resampleTexture(t, w, h);
            tx.name = string.Format("tmpResampled{0}_{1}x{2}", _temporaryTextures.Count, w, h);
            TemporaryTexture tt = new TemporaryTexture(propertyName, tx);
            _temporaryTextures.Add(tt);
            return tx;
        }

        // PORTED_RVA: 0x8d25c7c
        internal void _destroyAllTemporaryTextures()
        {
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                UnityEngine.Debug.Log("Destroying " + _temporaryTextures.Count + " temporary textures");
            }
            for (int i = 0; i < _temporaryTextures.Count; i++)
            {
                MB_Utility.Destroy(_temporaryTextures[i].texture);
            }
            _temporaryTextures.Clear();
        }

        // PORTED_RVA: 0x8d25de8
        internal void _destroyTemporaryTextures(string propertyName)
        {
            int numDestroyed = 0;
            for (int i = _temporaryTextures.Count - 1; i >= 0; i--)
            {
                if (_temporaryTextures[i].property.Equals(propertyName))
                {
                    numDestroyed++;
                    MB_Utility.Destroy(_temporaryTextures[i].texture);
                    _temporaryTextures.RemoveAt(i);
                }
            }
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                UnityEngine.Debug.Log("Destroying " + numDestroyed + " temporary textures " + propertyName + " num remaining " + _temporaryTextures.Count);
            }
        }

        // PORTED_RVA: 0x8d23580
        public static bool ShouldTextureBeLinear(ShaderTextureProperty shaderTextureProperty)
        {
            return shaderTextureProperty.isNormalMap;
        }
    }
}
