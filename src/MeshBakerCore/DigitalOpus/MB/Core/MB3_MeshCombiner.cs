#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    [Serializable]
    public abstract class MB3_MeshCombiner : MB_IMeshBakerSettings, IDisposable
    {
        public enum MeshCombiningStatus
        {
            preAddDeleteOrUpdate = 0,
            readyForApply = 1,
        }

        public delegate void GenerateUV2Delegate(Mesh m, float hardAngle, float packMargin);

        public class MBBlendShapeKey
        {
            public GameObject gameObject;
            public int blendShapeIndexInSrc;

            // PORTED_RVA: 0x8ce4078
            public MBBlendShapeKey(GameObject srcSkinnedMeshRenderGameObject, int blendShapeIndexInSource)
            {
                gameObject = srcSkinnedMeshRenderGameObject;
                blendShapeIndexInSrc = blendShapeIndexInSource;
            }

            // PORTED_RVA: 0x8ce40b4
            public override bool Equals(object obj)
            {
                if (!(obj is MBBlendShapeKey) || obj == null)
                {
                    return false;
                }
                MBBlendShapeKey other = (MBBlendShapeKey)obj;
                return gameObject == other.gameObject && blendShapeIndexInSrc == other.blendShapeIndexInSrc;
            }

            // PORTED_RVA: 0x8ce4188
            public override int GetHashCode()
            {
                int hash = 23;
                hash = hash * 31 + gameObject.GetInstanceID();
                hash = hash * 31 + blendShapeIndexInSrc;
                return hash;
            }
        }

        [SerializeField]
        protected MeshCombiningStatus _bakeStatus;
        [SerializeField]
        protected MB2_ValidationLevel _validationLevel = MB2_ValidationLevel.robust;
        [SerializeField]
        protected string _name;
        [SerializeField]
        protected MB2_TextureBakeResults _textureBakeResults;
        [SerializeField]
        protected GameObject _resultSceneObject;
        [SerializeField]
        protected Renderer _targetRenderer;
        [SerializeField]
        protected MB2_LogLevel _LOG_LEVEL = MB2_LogLevel.info;
        [SerializeField]
        protected UnityEngine.Object _settingsHolder;
        [SerializeField]
        protected MB2_OutputOptions _outputOption;
        [SerializeField]
        protected MB_RenderType _renderType;
        [SerializeField]
        protected MB2_LightmapOptions _lightmapOption = MB2_LightmapOptions.ignore_UV2;
        [SerializeField]
        protected bool _doNorm = true;
        [SerializeField]
        protected bool _doTan = true;
        [SerializeField]
        protected bool _doCol;
        [SerializeField]
        protected bool _doUV = true;
        [SerializeField]
        protected bool _doUV3;
        [SerializeField]
        protected bool _doUV4;
        [SerializeField]
        protected bool _doUV5;
        [SerializeField]
        protected bool _doUV6;
        [SerializeField]
        protected bool _doUV7;
        [SerializeField]
        protected bool _doUV8;
        [SerializeField]
        protected bool _doBlendShapes;
        [SerializeField]
        protected MB_MeshPivotLocation _pivotLocationType;
        [SerializeField]
        protected Vector3 _pivotLocation;
        [SerializeField]
        protected bool _clearBuffersAfterBake;
        [SerializeField]
        public bool _optimizeAfterBake = true;
        [SerializeField]
        protected float _uv2UnwrappingParamsHardAngle = 60f;
        [SerializeField]
        protected float _uv2UnwrappingParamsPackMargin = 0.005f;
        [SerializeField]
        protected bool _smrNoExtraBonesWhenCombiningMeshRenderers;
        [SerializeField]
        protected bool _smrMergeBlendShapesWithSameNames;
        [SerializeField]
        protected UnityEngine.Object _assignToMeshCustomizer;
        [SerializeField]
        protected MB_MeshCombineAPIType _meshAPItoUse = MB_MeshCombineAPIType.betaNativeArrayAPI;
        protected bool _usingTemporaryTextureBakeResult;
        private bool _disposed;

        // PORTED_RVA: 0x8ce3ee0
        protected MB3_MeshCombiner()
        {
        }

        // PORTED_RVA: 0x8ce3330
        public static bool EVAL_VERSION
        {
            get { return false; }
        }

        // PORTED_RVA: 0x8ce3338, 0x8ce3340
        public virtual MB2_ValidationLevel validationLevel
        {
            get { return _validationLevel; }
            set { _validationLevel = value; }
        }

        // PORTED_RVA: 0x8ce3348, 0x8ce3350
        public string name
        {
            get { return _name; }
            set { _name = value; }
        }

        // PORTED_RVA: 0x8ce3358, 0x8ce3360
        public virtual MB2_TextureBakeResults textureBakeResults
        {
            get { return _textureBakeResults; }
            set { _textureBakeResults = value; }
        }

        // PORTED_RVA: 0x8ce3368, 0x8ce3370
        public virtual GameObject resultSceneObject
        {
            get { return _resultSceneObject; }
            set { _resultSceneObject = value; }
        }

        // PORTED_RVA: 0x8ce3378
        public virtual Renderer targetRenderer
        {
            get { return _targetRenderer; }
        }

        // PORTED_RVA: 0x8ce3380, 0x8ce3388
        public virtual MB2_LogLevel LOG_LEVEL
        {
            get { return _LOG_LEVEL; }
            set { _LOG_LEVEL = value; }
        }

        // PORTED_RVA: 0x8ce3390
        public MB_IMeshBakerSettings settings
        {
            get
            {
                if (_settingsHolder != null)
                {
                    return settingsHolder.GetMeshBakerSettings();
                }
                return this;
            }
        }

        // PORTED_RVA: 0x8ce3490, 0x8ce3560
        public virtual MB_IMeshBakerSettingsHolder settingsHolder
        {
            get
            {
                if (_settingsHolder != null)
                {
                    if (_settingsHolder is MB_IMeshBakerSettingsHolder)
                    {
                        return (MB_IMeshBakerSettingsHolder)_settingsHolder;
                    }
                    _settingsHolder = null;
                }
                return null;
            }
            set
            {
                if (value is UnityEngine.Object)
                {
                    _settingsHolder = (UnityEngine.Object)value;
                }
                else
                {
                    Debug.LogError("The settings holder must be a UnityEngine.Object");
                }
            }
        }

        // PORTED_RVA: 0x8ce3658, 0x8ce3660
        public virtual MB2_OutputOptions outputOption
        {
            get { return _outputOption; }
            set { _outputOption = value; }
        }

        // PORTED_RVA: 0x8ce3668, 0x8ce3670
        public virtual MB_RenderType renderType
        {
            get { return _renderType; }
            set { _renderType = value; }
        }

        // PORTED_RVA: 0x8ce3678, 0x8ce3680
        public virtual MB2_LightmapOptions lightmapOption
        {
            get { return _lightmapOption; }
            set { _lightmapOption = value; }
        }

        // PORTED_RVA: 0x8ce3688, 0x8ce3690
        public virtual bool doNorm
        {
            get { return _doNorm; }
            set { _doNorm = value; }
        }

        // PORTED_RVA: 0x8ce3698, 0x8ce36a0
        public virtual bool doTan
        {
            get { return _doTan; }
            set { _doTan = value; }
        }

        // PORTED_RVA: 0x8ce36a8, 0x8ce36b0
        public virtual bool doCol
        {
            get { return _doCol; }
            set { _doCol = value; }
        }

        // PORTED_RVA: 0x8ce36b8, 0x8ce36c0
        public virtual bool doUV
        {
            get { return _doUV; }
            set { _doUV = value; }
        }

        // PORTED_RVA: 0x8ce36c8, 0x8ce36d0
        public virtual bool doUV3
        {
            get { return _doUV3; }
            set { _doUV3 = value; }
        }

        // PORTED_RVA: 0x8ce36d8, 0x8ce36e0
        public virtual bool doUV4
        {
            get { return _doUV4; }
            set { _doUV4 = value; }
        }

        // PORTED_RVA: 0x8ce36e8, 0x8ce36f0
        public virtual bool doUV5
        {
            get { return _doUV5; }
            set { _doUV5 = value; }
        }

        // PORTED_RVA: 0x8ce36f8, 0x8ce3700
        public virtual bool doUV6
        {
            get { return _doUV6; }
            set { _doUV6 = value; }
        }

        // PORTED_RVA: 0x8ce3708, 0x8ce3710
        public virtual bool doUV7
        {
            get { return _doUV7; }
            set { _doUV7 = value; }
        }

        // PORTED_RVA: 0x8ce3718, 0x8ce3720
        public virtual bool doUV8
        {
            get { return _doUV8; }
            set { _doUV8 = value; }
        }

        // PORTED_RVA: 0x8ce3728, 0x8ce3730
        public virtual bool doBlendShapes
        {
            get { return _doBlendShapes; }
            set { _doBlendShapes = value; }
        }

        // PORTED_RVA: 0x8ce3738, 0x8ce3740
        public virtual MB_MeshPivotLocation pivotLocationType
        {
            get { return _pivotLocationType; }
            set { _pivotLocationType = value; }
        }

        // PORTED_RVA: 0x8ce3748, 0x8ce3754
        public virtual Vector3 pivotLocation
        {
            get { return _pivotLocation; }
            set { _pivotLocation = value; }
        }

        // PORTED_RVA: 0x8ce3760, 0x8ce3768
        public virtual bool clearBuffersAfterBake
        {
            get { return _clearBuffersAfterBake; }
            set { _clearBuffersAfterBake = value; }
        }

        // PORTED_RVA: 0x8ce3770, 0x8ce3778
        public bool optimizeAfterBake
        {
            get { return _optimizeAfterBake; }
            set { _optimizeAfterBake = value; }
        }

        // PORTED_RVA: 0x8ce3780, 0x8ce3788
        public float uv2UnwrappingParamsHardAngle
        {
            get { return _uv2UnwrappingParamsHardAngle; }
            set { _uv2UnwrappingParamsHardAngle = value; }
        }

        // PORTED_RVA: 0x8ce3790, 0x8ce3798
        public float uv2UnwrappingParamsPackMargin
        {
            get { return _uv2UnwrappingParamsPackMargin; }
            set { _uv2UnwrappingParamsPackMargin = value; }
        }

        // PORTED_RVA: 0x8ce37a0, 0x8ce37a8
        public bool smrNoExtraBonesWhenCombiningMeshRenderers
        {
            get { return _smrNoExtraBonesWhenCombiningMeshRenderers; }
            set { _smrNoExtraBonesWhenCombiningMeshRenderers = value; }
        }

        // PORTED_RVA: 0x8ce37b0, 0x8ce37b8
        public bool smrMergeBlendShapesWithSameNames
        {
            get { return _smrMergeBlendShapesWithSameNames; }
            set { _smrMergeBlendShapesWithSameNames = value; }
        }

        // PORTED_RVA: 0x8ce37c0, 0x8ce384c
        public IAssignToMeshCustomizer assignToMeshCustomizer
        {
            get
            {
                if (_assignToMeshCustomizer is IAssignToMeshCustomizer)
                {
                    return (IAssignToMeshCustomizer)_assignToMeshCustomizer;
                }
                _assignToMeshCustomizer = null;
                return null;
            }
            set
            {
                if (value == null || value is UnityEngine.Object)
                {
                    _assignToMeshCustomizer = (UnityEngine.Object)value;
                }
                else
                {
                    throw new InvalidCastException();
                }
            }
        }

        // PORTED_RVA: 0x8ce38fc, 0x8ce3904
        public MB_MeshCombineAPIType meshAPI
        {
            get { return _meshAPItoUse; }
            set { _meshAPItoUse = value; }
        }

        // PORTED_RVA: 0x8ce390c
        public virtual void DisposeRuntimeCreated()
        {
            Dispose(true);
        }

        // PORTED_RVA: 0x8ce3920
        public void Dispose()
        {
            Dispose(true);
        }

        // PORTED_RVA: 0x8ce3934
        public bool IsDisposed()
        {
            return _disposed;
        }

        // PORTED_RVA: 0x8ce393c
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                _DisposeRuntimeCreated();
                _disposed = true;
            }
        }

        public abstract int GetLightmapIndex();
        public abstract void ClearBuffers();
        public abstract void ClearMesh();
        public abstract void ClearMesh(MB2_EditorMethodsInterface editorMethods);
        internal abstract void _DisposeRuntimeCreated();
        public abstract void DestroyMesh();
        public abstract void DestroyMeshEditor(MB2_EditorMethodsInterface editorMethods);
        public abstract List<GameObject> GetObjectsInCombined();
        public abstract int GetNumObjectsInCombined();
        public abstract int GetNumVerticesFor(GameObject go);
        public abstract int GetNumVerticesFor(int instanceID);
        public abstract bool Apply(GenerateUV2Delegate uv2GenerationMethod);
        public abstract bool Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool uv5, bool uv6, bool uv7, bool uv8, bool colors, bool bones = false, bool blendShapeFlag = false, GenerateUV2Delegate uv2GenerationMethod = null);
        public abstract bool Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool colors, bool bones = false, bool blendShapeFlag = false, GenerateUV2Delegate uv2GenerationMethod = null);
        public abstract bool UpdateGameObjects(GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateColors, bool updateSkinningInfo);
        public abstract bool UpdateGameObjects(GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateUV5, bool updateUV6, bool updateUV7, bool updateUV8, bool updateColors, bool updateSkinningInfo);
        public abstract bool AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource = true);
        public abstract bool AddDeleteGameObjectsByID(GameObject[] gos, int[] deleteGOinstanceIDs, bool disableRendererInSource);
        public abstract bool CombinedMeshContains(GameObject go);
        public abstract void UpdateSkinnedMeshApproximateBounds();
        public abstract void UpdateSkinnedMeshApproximateBoundsFromBones();
        public abstract void CheckIntegrity();
        public abstract void UpdateSkinnedMeshApproximateBoundsFromBounds();

        // PORTED_RVA: 0x8ce3970
        public static void UpdateSkinnedMeshApproximateBoundsFromBonesStatic(Transform[] bs, SkinnedMeshRenderer smr)
        {
            Vector3 max = bs[0].position;
            Vector3 min = bs[0].position;
            for (int i = 1; i < bs.Length; i++)
            {
                Vector3 v = bs[i].position;
                if (v.x < min.x) min.x = v.x;
                if (v.y < min.y) min.y = v.y;
                if (v.z < min.z) min.z = v.z;
                if (v.x > max.x) max.x = v.x;
                if (v.y > max.y) max.y = v.y;
                if (v.z > max.z) max.z = v.z;
            }
            Vector3 center = (max + min) / 2f;
            Vector3 size = max - min;
            Matrix4x4 w2l = smr.worldToLocalMatrix;
            Bounds b = new Bounds(w2l * center, w2l * size);
            smr.localBounds = b;
        }

        // PORTED_RVA: 0x8ce3be4
        public static void UpdateSkinnedMeshApproximateBoundsFromBoundsStatic(List<GameObject> objectsInCombined, SkinnedMeshRenderer smr)
        {
            Bounds b = new Bounds();
            Bounds bigB = new Bounds();
            if (MB_Utility.GetBounds(objectsInCombined[0], out b))
            {
                bigB = b;
            }
            else
            {
                Debug.LogError("Could not get bounds. Not updating skinned mesh bounds");
                return;
            }
            for (int i = 1; i < objectsInCombined.Count; i++)
            {
                if (MB_Utility.GetBounds(objectsInCombined[i], out b))
                {
                    bigB.Encapsulate(b);
                }
                else
                {
                    Debug.LogError("Could not get bounds. Not updating skinned mesh bounds");
                    return;
                }
            }
            smr.localBounds = bigB;
        }

        // PORTED_RVA: 0x8ce3e0c
        protected virtual bool _CreateTemporaryTextrueBakeResult(GameObject[] gos, List<Material> matsOnTargetRenderer)
        {
            if (GetNumObjectsInCombined() > 0)
            {
                Debug.LogError("Can't add objects if there are already objects in combined mesh when 'Texture Bake Result' is not set. Perhaps enable 'Clear Buffers After Bake'");
                return false;
            }
            _usingTemporaryTextureBakeResult = true;
            _textureBakeResults = MB2_TextureBakeResults.CreateForMaterialsOnRenderer(gos, matsOnTargetRenderer);
            return true;
        }

        public abstract List<Material> GetMaterialsOnTargetRenderer();
    }
}
