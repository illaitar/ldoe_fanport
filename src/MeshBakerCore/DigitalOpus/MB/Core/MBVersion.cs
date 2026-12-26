#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MBVersion
    {
        public enum PipelineType
        {
            Unsupported = 0,
            Default = 1,
            URP = 2,
            HDRP = 3,
        }

        public const string MB_USING_HDRP = "MB_USING_HDRP";
        private static MBVersionInterface _MBVersion;

        // PORTED_RVA: 0x8ce0494
        public MBVersion()
        {
        }

        // PORTED_RVA: 0x8cde43c
        private static MBVersionInterface _CreateMBVersionConcrete()
        {
            Type t = typeof(MBVersionConcrete);
            return (MBVersionInterface)Activator.CreateInstance(t);
        }

        // PORTED_RVA: 0x8cde4e0
        public static string version()
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.version();
        }

        // PORTED_RVA: 0x8cde5c8
        public static int GetMajorVersion()
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.GetMajorVersion();
        }

        // PORTED_RVA: 0x8cde6b4
        public static int GetMinorVersion()
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.GetMinorVersion();
        }

        // PORTED_RVA: 0x8cde7a0
        public static bool GetActive(GameObject go)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.GetActive(go);
        }

        // PORTED_RVA: 0x8cde894
        public static void SetActive(GameObject go, bool isActive)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            _MBVersion.SetActive(go, isActive);
        }

        // PORTED_RVA: 0x8cde998
        public static void SetActiveRecursively(GameObject go, bool isActive)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            _MBVersion.SetActiveRecursively(go, isActive);
        }

        // PORTED_RVA: 0x8cdea9c
        public static UnityEngine.Object[] FindSceneObjectsOfType(Type t)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.FindSceneObjectsOfType(t);
        }

        // PORTED_RVA: 0x8cdeb90
        public static bool IsRunningAndMeshNotReadWriteable(Mesh m)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.IsRunningAndMeshNotReadWriteable(m);
        }

        // PORTED_RVA: 0x8cdec84
        public static Vector2[] GetMeshChannel(int channel, Mesh m, MB2_LogLevel LOG_LEVEL)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.GetMeshUVChannel(channel, m, LOG_LEVEL);
        }

        // PORTED_RVA: 0x8cded90
        public static float GetScaleInLightmap(MeshRenderer r)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.GetScaleInLightmap(r);
        }

        // PORTED_RVA: 0x8cdee84
        public static void MeshClear(Mesh m, bool t)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            _MBVersion.MeshClear(m, t);
        }

        // PORTED_RVA: 0x8cdef88
        public static void MeshAssignUVChannel(int channel, Mesh m, Vector2[] uvs)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            _MBVersion.MeshAssignUVChannel(channel, m, uvs);
        }

        // PORTED_RVA: 0x8cdf094
        public static Vector4 GetLightmapTilingOffset(Renderer r)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.GetLightmapTilingOffset(r);
        }

        // PORTED_RVA: 0x8cdf188
        public static Transform[] GetBones(Renderer r, bool isSkinnedMeshWithBones)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.GetBones(r, isSkinnedMeshWithBones);
        }

        // PORTED_RVA: 0x8cdf28c
        public static void OptimizeMesh(Mesh m)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            _MBVersion.OptimizeMesh(m);
        }

        // PORTED_RVA: 0x8cdf380
        public static int GetBlendShapeFrameCount(Mesh m, int shapeIndex)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.GetBlendShapeFrameCount(m, shapeIndex);
        }

        // PORTED_RVA: 0x8cdf484
        public static float GetBlendShapeFrameWeight(Mesh m, int shapeIndex, int frameIndex)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.GetBlendShapeFrameWeight(m, shapeIndex, frameIndex);
        }

        // PORTED_RVA: 0x8cdf590
        public static void GetBlendShapeFrameVertices(Mesh m, int shapeIndex, int frameIndex, Vector3[] vs, Vector3[] ns, Vector3[] ts)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            _MBVersion.GetBlendShapeFrameVertices(m, shapeIndex, frameIndex, vs, ns, ts);
        }

        // PORTED_RVA: 0x8cdf6c4
        public static void ClearBlendShapes(Mesh m)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            _MBVersion.ClearBlendShapes(m);
        }

        // PORTED_RVA: 0x8cdf7b8
        public static void AddBlendShapeFrame(Mesh m, string nm, float wt, Vector3[] vs, Vector3[] ns, Vector3[] ts)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            _MBVersion.AddBlendShapeFrame(m, nm, wt, vs, ns, ts);
        }

        // PORTED_RVA: 0x8cdf8ec
        public static int MaxMeshVertexCount()
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.MaxMeshVertexCount();
        }

        // PORTED_RVA: 0x8cdf9d8
        public static void SetMeshIndexFormatAndClearMesh(Mesh m, int numVerts, bool vertices, bool justClearTriangles)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            _MBVersion.SetMeshIndexFormatAndClearMesh(m, numVerts, vertices, justClearTriangles);
        }

        // PORTED_RVA: 0x8cdfaf4
        public static bool GraphicsUVStartsAtTop()
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.GraphicsUVStartsAtTop();
        }

        // PORTED_RVA: 0x8cdfbe0
        public static bool IsTextureReadable(Texture2D tex)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.IsTextureReadable(tex);
        }

        // PORTED_RVA: 0x8cdfcd4
        public static void CollectPropertyNames(List<ShaderTextureProperty> texPropertyNames, ShaderTextureProperty[] shaderTexPropertyNames, List<ShaderTextureProperty> _customShaderPropNames, Material resultMaterial, MB2_LogLevel LOG_LEVEL)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            _MBVersion.CollectPropertyNames(texPropertyNames, shaderTexPropertyNames, _customShaderPropNames, resultMaterial, LOG_LEVEL);
        }

        // PORTED_RVA: 0x8cdfdf8
        internal static void DoSpecialRenderPipeline_TexturePackerFastSetup(GameObject cameraGameObject)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            _MBVersion.DoSpecialRenderPipeline_TexturePackerFastSetup(cameraGameObject);
        }

        // PORTED_RVA: 0x8cdfeec
        public static ColorSpace GetProjectColorSpace()
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.GetProjectColorSpace();
        }

        // PORTED_RVA: 0x8cdffd8
        public static PipelineType DetectPipeline()
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.DetectPipeline();
        }

        // PORTED_RVA: 0x8ce00c4
        public static string UnescapeURL(string url)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.UnescapeURL(url);
        }

        // PORTED_RVA: 0x8ce01b8
        public static bool IsAssetInProject(UnityEngine.Object target)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            return _MBVersion.IsAssetInProject(target);
        }

        // PORTED_RVA: 0x8ce02ac
        public static bool IsUsingAddressables()
        {
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < assemblies.Length; i++)
            {
                if (assemblies[i].ToString().Contains("Addressables"))
                {
                    if (assemblies[i].GetType("UnityEngine.AddressableAssets.AssetReference") != null)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8ce03e4
        internal static IEnumerator FindRuntimeMaterialsFromAddresses(MB2_TextureBakeResults textureBakeResult, MB2_TextureBakeResults.CoroutineResult isComplete)
        {
            if (_MBVersion == null)
            {
                _MBVersion = _CreateMBVersionConcrete();
            }
            yield return _MBVersion.FindRuntimeMaterialsFromAddresses(textureBakeResult, isComplete);
        }
    }
}
