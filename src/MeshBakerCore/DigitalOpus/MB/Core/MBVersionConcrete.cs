#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0618, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Rendering;

namespace DigitalOpus.MB.Core
{
    public class MBVersionConcrete : MBVersionInterface
    {
        private Vector2 _HALF_UV = new Vector2(0.5f, 0.5f);

        // PORTED_RVA: 0x8cd450c
        public MBVersionConcrete()
        {
        }

        // PORTED_RVA: 0x8cd80bc
        public string version()
        {
            return "3.37.0";
        }

        // PORTED_RVA: 0x8cd451c
        public int GetMajorVersion()
        {
            string v = Application.unityVersion;
            string[] vs = v.Split(new char[] { '.' });
            return int.Parse(vs[0]);
        }

        // PORTED_RVA: 0x8cd45dc
        public int GetMinorVersion()
        {
            string v = Application.unityVersion;
            string[] vs = v.Split(new char[] { '.' });
            return int.Parse(vs[1]);
        }

        // PORTED_RVA: 0x8cd80fc
        public bool GetActive(GameObject go)
        {
            return go.activeInHierarchy;
        }

        // PORTED_RVA: 0x8cd8114
        public void SetActive(GameObject go, bool isActive)
        {
            go.SetActive(isActive);
        }

        // PORTED_RVA: 0x8cd8130
        public void SetActiveRecursively(GameObject go, bool isActive)
        {
            go.SetActive(isActive);
        }

        // PORTED_RVA: 0x8cd814c
        public UnityEngine.Object[] FindSceneObjectsOfType(Type t)
        {
            return UnityEngine.Object.FindObjectsOfType(t);
        }

        // PORTED_RVA: 0x8cd81a4
        public void OptimizeMesh(Mesh m)
        {
        }

        // PORTED_RVA: 0x8cd81a8
        public bool IsRunningAndMeshNotReadWriteable(Mesh m)
        {
            if (Application.isPlaying)
            {
                return !m.isReadable;
            }
            return false;
        }

        // PORTED_RVA: 0x8cd8228
        public Vector2[] GetMeshUV1s(Mesh m, MB2_LogLevel LOG_LEVEL)
        {
            if (LOG_LEVEL >= MB2_LogLevel.warn)
            {
                MB2_Log.LogDebug("UV1 does not exist in Unity 5+");
            }
            Vector2[] uv = m.uv;
            if (uv.Length == 0)
            {
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug("Mesh " + m + " has no uv1s. Generating");
                }
                if (LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("Mesh " + m + " didn't have uv1s. Generating uv1s.");
                }
                uv = new Vector2[m.vertexCount];
                for (int i = 0; i < uv.Length; i++)
                {
                    uv[i] = _HALF_UV;
                }
            }
            return uv;
        }

        // PORTED_RVA: 0x8cd84d8
        public Vector2[] GetMeshUVChannel(int channel, Mesh m, MB2_LogLevel LOG_LEVEL)
        {
            Vector2[] uvs = new Vector2[0];
            switch (channel)
            {
                case 0:
                    uvs = m.uv;
                    break;
                case 2:
                    uvs = m.uv2;
                    break;
                case 3:
                    uvs = m.uv3;
                    break;
                case 4:
                    uvs = m.uv4;
                    break;
                case 5:
                    uvs = m.uv5;
                    break;
                case 6:
                    uvs = m.uv6;
                    break;
                case 7:
                    uvs = m.uv7;
                    break;
                case 8:
                    uvs = m.uv8;
                    break;
                default:
                    Debug.LogError("Mesh does not have UV channel " + channel);
                    break;
            }

            if (uvs.Length == 0)
            {
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug("Mesh " + m + " has no uv" + channel + ". Generating");
                }
                uvs = new Vector2[m.vertexCount];
                for (int i = 0; i < uvs.Length; i++)
                {
                    uvs[i] = _HALF_UV;
                }
            }

            return uvs;
        }

        // PORTED_RVA: 0x8cd88d8
        public void MeshClear(Mesh m, bool t)
        {
            m.Clear(t);
        }

        // PORTED_RVA: 0x8cd88f4
        public void MeshAssignUVChannel(int channel, Mesh m, Vector2[] uvs)
        {
            switch (channel)
            {
                case 0:
                    m.uv = uvs;
                    break;
                case 2:
                    m.uv2 = uvs;
                    break;
                case 3:
                    m.uv3 = uvs;
                    break;
                case 4:
                    m.uv4 = uvs;
                    break;
                case 5:
                    m.uv5 = uvs;
                    break;
                case 6:
                    m.uv6 = uvs;
                    break;
                case 7:
                    m.uv7 = uvs;
                    break;
                case 8:
                    m.uv8 = uvs;
                    break;
                default:
                    Debug.LogError("Mesh does not have UV channel " + channel);
                    break;
            }
        }

        // PORTED_RVA: 0x8cd8af8
        public Vector4 GetLightmapTilingOffset(Renderer r)
        {
            return r.lightmapScaleOffset;
        }

        // PORTED_RVA: 0x8cd8b10
        public Transform[] GetBones(Renderer r, bool isSkinnedMeshWithBones)
        {
            if (isSkinnedMeshWithBones)
            {
                Transform[] bone = ((SkinnedMeshRenderer)r).bones;
                return bone;
            }
            else if (r is MeshRenderer || r is SkinnedMeshRenderer)
            {
                Transform[] bone = new Transform[1];
                bone[0] = r.transform;
                return bone;
            }
            else
            {
                Debug.LogError("Could not getBones. Object does not have a renderer");
                return null;
            }
        }

        // PORTED_RVA: 0x8cd8cd8
        public int GetBlendShapeFrameCount(Mesh m, int shapeIndex)
        {
            return m.GetBlendShapeFrameCount(shapeIndex);
        }

        // PORTED_RVA: 0x8cd8cf4
        public float GetBlendShapeFrameWeight(Mesh m, int shapeIndex, int frameIndex)
        {
            return m.GetBlendShapeFrameWeight(shapeIndex, frameIndex);
        }

        // PORTED_RVA: 0x8cd8d14
        public void GetBlendShapeFrameVertices(Mesh m, int shapeIndex, int frameIndex, Vector3[] vs, Vector3[] ns, Vector3[] ts)
        {
            m.GetBlendShapeFrameVertices(shapeIndex, frameIndex, vs, ns, ts);
        }

        // PORTED_RVA: 0x8cd8d40
        public void ClearBlendShapes(Mesh m)
        {
            m.ClearBlendShapes();
        }

        // PORTED_RVA: 0x8cd8d58
        public void AddBlendShapeFrame(Mesh m, string nm, float wt, Vector3[] vs, Vector3[] ns, Vector3[] ts)
        {
            m.AddBlendShapeFrame(nm, wt, vs, ns, ts);
        }

        // PORTED_RVA: 0x8cd8d80
        public int MaxMeshVertexCount()
        {
            return 2147483646;
        }

        // PORTED_RVA: 0x8cd8d88
        public void SetMeshIndexFormatAndClearMesh(Mesh m, int numVerts, bool vertices, bool justClearTriangles)
        {
            if (vertices && numVerts > 65534 && m.indexFormat == IndexFormat.UInt16)
            {
                MBVersion.MeshClear(m, false);
                m.indexFormat = IndexFormat.UInt32;
                return;
            }
            else if (vertices && numVerts <= 65534 && m.indexFormat == IndexFormat.UInt32)
            {
                MBVersion.MeshClear(m, false);
                m.indexFormat = IndexFormat.UInt16;
                return;
            }
            else
            {
                MBVersion.MeshClear(m, justClearTriangles);
            }
        }

        // PORTED_RVA: 0x8cd8e50
        public bool GraphicsUVStartsAtTop()
        {
            return SystemInfo.graphicsUVStartsAtTop;
        }

        // PORTED_RVA: 0x8cd8e58
        public bool IsTextureReadable(Texture2D tex)
        {
            return tex.isReadable;
        }

        // PORTED_RVA: 0x8cd8e78
        public float GetScaleInLightmap(MeshRenderer r)
        {
            return 1f;
        }

        // PORTED_RVA: 0x8cd8e80
        public bool CollectPropertyNames(List<ShaderTextureProperty> texPropertyNames, ShaderTextureProperty[] shaderTexPropertyNames, List<ShaderTextureProperty> _customShaderPropNames, Material resultMaterial, MB2_LogLevel LOG_LEVEL)
        {
            Shader s = resultMaterial.shader;
            for (int i = 0; i < s.GetPropertyCount(); i++)
            {
                if (s.GetPropertyType(i) == ShaderPropertyType.Texture)
                {
                    string name = s.GetPropertyName(i);
                    if (resultMaterial.GetTextureOffset(name) != new Vector2(0f, 0f))
                    {
                        if (LOG_LEVEL >= MB2_LogLevel.warn)
                        {
                            Debug.LogWarning("Result material has non-zero offset for property " + name + ". This is probably incorrect.");
                        }
                    }
                    if (resultMaterial.GetTextureScale(name) != new Vector2(1f, 1f))
                    {
                        if (LOG_LEVEL >= MB2_LogLevel.warn)
                        {
                            Debug.LogWarning("Result material should probably have tiling of 1,1 for propert " + name);
                        }
                    }

                    ShaderTextureProperty stp = null;
                    for (int j = 0; j < shaderTexPropertyNames.Length; j++)
                    {
                        if (shaderTexPropertyNames[j].name == name)
                        {
                            stp = new ShaderTextureProperty(name, shaderTexPropertyNames[j].isNormalMap);
                        }
                    }
                    for (int j = 0; j < _customShaderPropNames.Count; j++)
                    {
                        if (_customShaderPropNames[j].name == name)
                        {
                            stp = new ShaderTextureProperty(name, _customShaderPropNames[j].isNormalMap);
                        }
                    }
                    if (stp == null)
                    {
                        stp = new ShaderTextureProperty(name, false, true);
                    }
                    texPropertyNames.Add(stp);
                }
            }

            MBVersion.PipelineType pipeline = DetectPipeline();
            int mainTexIdx = texPropertyNames.FindIndex(pn => pn.name == "_MainTex");
            if (pipeline == MBVersion.PipelineType.URP)
            {
                if (s.name.StartsWith("Universal Render Pipeline/") && mainTexIdx != -1)
                {
                    if (texPropertyNames.FindIndex(pn => pn.name == "_BaseMap") != -1)
                    {
                        texPropertyNames.RemoveAt(mainTexIdx);
                    }
                }
            }
            else if (pipeline == MBVersion.PipelineType.HDRP)
            {
                if (s.name.StartsWith("HDRP/") && mainTexIdx != -1)
                {
                    if (texPropertyNames.FindIndex(pn => pn.name == "_BaseColorMap") != -1)
                    {
                        texPropertyNames.RemoveAt(mainTexIdx);
                    }
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8cd95a0
        public MBVersion.PipelineType DetectPipeline()
        {
            if (GraphicsSettings.defaultRenderPipeline != null)
            {
                string typeStr = GraphicsSettings.defaultRenderPipeline.GetType().ToString();
                if (typeStr.Contains("HDRenderPipelineAsset"))
                {
                    return MBVersion.PipelineType.HDRP;
                }
                else if (typeStr.Contains("UniversalRenderPipelineAsset") || typeStr.Contains("LightweightRenderPipelineAsset"))
                {
                    return MBVersion.PipelineType.URP;
                }
                else
                {
                    return MBVersion.PipelineType.Unsupported;
                }
            }
            return MBVersion.PipelineType.Default;
        }

        // PORTED_RVA: 0x8cd9704
        public void DoSpecialRenderPipeline_TexturePackerFastSetup(GameObject cameraGameObject)
        {
        }

        // PORTED_RVA: 0x8cd9708
        public ColorSpace GetProjectColorSpace()
        {
            if (QualitySettings.desiredColorSpace != QualitySettings.activeColorSpace)
            {
                Debug.LogError("The active color space (" + QualitySettings.activeColorSpace + ") is not the desired color space (" + QualitySettings.desiredColorSpace + "). Baked atlases may be off.");
            }
            return QualitySettings.activeColorSpace;
        }

        // PORTED_RVA: 0x8cd9900
        public string UnescapeURL(string url)
        {
            return UnityWebRequest.UnEscapeURL(url);
        }

        // PORTED_RVA: 0x8cd990c
        public IEnumerator FindRuntimeMaterialsFromAddresses(MB2_TextureBakeResults texBakeResult, MB2_TextureBakeResults.CoroutineResult isComplete)
        {
            if (!Application.isPlaying)
            {
                Debug.LogError("FindRuntimeMaterialsFromAddresses is a coroutine. It is only necessary to use this at runtime.");
            }
            Debug.LogError("The MB_USING_ADDRESSABLES define was not set in PlayerSettings -> Script Define Symbols. If you are using addressables and you want to use this method, that must be set.");
            isComplete.isComplete = true;
            yield break;
        }

        // PORTED_RVA: 0x8cd99a0
        public bool IsAssetInProject(UnityEngine.Object target)
        {
            return false;
        }
    }
}
