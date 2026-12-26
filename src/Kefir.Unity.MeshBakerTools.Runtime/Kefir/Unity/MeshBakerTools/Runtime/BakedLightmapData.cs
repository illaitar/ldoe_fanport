// PORTED_CLASS: Kefir.Unity.MeshBakerTools.Runtime.BakedLightmapData
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Kefir.Unity.MeshBakerTools.Runtime
{
    [ExecuteAlways]
    public class BakedLightmapData : MonoBehaviour
    {
        [Serializable]
        public struct RendererInfo
        {
            public Renderer renderer;
            public int lightmapIndex;
            public Vector4 lightmapOffsetScale;
        }

        [Serializable]
        public struct LightInfo
        {
            public Light light;
            public int lightmapBaketype;
            public int mixedLightingMode;
        }

        public bool releaseShaders;

        [SerializeField]
        public RendererInfo[] m_RendererInfo;

        [SerializeField]
        public Texture2D[] m_Lightmaps;

        [SerializeField]
        public Texture2D[] m_LightmapsDir;

        [SerializeField]
        public Texture2D[] m_ShadowMasks;

        [SerializeField]
        public LightInfo[] m_LightInfo;

        // PORTED_RVA: 0x8c57b90
        public BakedLightmapData()
        {
        }

        // PORTED_RVA: 0x8c57058
        private void Awake()
        {
            Init();
        }

        // PORTED_RVA: 0x8c5751c
        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        // PORTED_RVA: 0x8c575c0
        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        // PORTED_RVA: 0x8c57664
        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            Init();
        }

        // PORTED_RVA: 0x8c57668
        private void RestoreDefaults()
        {
            LightmapSettings.lightmaps = Array.Empty<LightmapData>();
        }

        // PORTED_RVA: 0x8c57700
        public static BakedLightmapData Create(GameObject gameObject, Renderer renderer, Texture2D[] lightmaps)
        {
            RendererInfo info = new RendererInfo
            {
                renderer = renderer,
                lightmapIndex = 0,
                lightmapOffsetScale = Vector4.one,
            };

            BakedLightmapData data = gameObject.AddComponent<BakedLightmapData>();
            data.m_RendererInfo = new RendererInfo[] { info };
            data.m_Lightmaps = lightmaps;
            data.m_LightmapsDir = new Texture2D[1];
            data.m_ShadowMasks = new Texture2D[1];
            data.m_LightInfo = Array.Empty<LightInfo>();
            return data;
        }

        // PORTED_RVA: 0x8c5705c
        public void Init()
        {
            if (m_RendererInfo == null || m_RendererInfo.Length == 0)
            {
                return;
            }

            LightmapData[] lightmaps = LightmapSettings.lightmaps;
            int[] lightmapOffsetIndex = new int[m_Lightmaps.Length];
            int totalCount = lightmaps.Length;
            List<LightmapData> newLightmaps = new List<LightmapData>();

            for (int i = 0; i < m_Lightmaps.Length; i++)
            {
                bool found = false;
                for (int j = 0; j < lightmaps.Length; j++)
                {
                    if (m_Lightmaps[i] == lightmaps[j].lightmapColor)
                    {
                        lightmapOffsetIndex[i] = j;
                        found = true;
                    }
                }

                if (!found)
                {
                    lightmapOffsetIndex[i] = totalCount;
                    LightmapData data = new LightmapData();
                    data.lightmapColor = m_Lightmaps[i];
                    data.lightmapDir = m_LightmapsDir.Length == m_Lightmaps.Length ? m_LightmapsDir[i] : null;
                    data.shadowMask = m_ShadowMasks.Length == m_Lightmaps.Length ? m_ShadowMasks[i] : null;
                    newLightmaps.Add(data);
                    totalCount++;
                }
            }

            LightmapData[] combined = new LightmapData[totalCount];
            lightmaps.CopyTo(combined, 0);
            newLightmaps.ToArray().CopyTo(combined, lightmaps.Length);

            bool directional = true;
            for (int i = 0; i < m_LightmapsDir.Length; i++)
            {
                if (m_LightmapsDir[i] == null)
                {
                    directional = false;
                    break;
                }
            }

            LightmapSettings.lightmapsMode = (directional && m_LightmapsDir.Length == m_Lightmaps.Length)
                ? LightmapsMode.CombinedDirectional
                : LightmapsMode.NonDirectional;
            ApplyRendererInfo(m_RendererInfo, lightmapOffsetIndex, m_LightInfo);
            LightmapSettings.lightmaps = combined;
        }

        // PORTED_RVA: 0x8c57904
        private void ApplyRendererInfo(RendererInfo[] infos, int[] lightmapOffsetIndex, LightInfo[] lightsInfo)
        {
            for (int i = 0; i < infos.Length; i++)
            {
                RendererInfo info = infos[i];
                info.renderer.lightmapIndex = lightmapOffsetIndex[info.lightmapIndex];
                info.renderer.lightmapScaleOffset = info.lightmapOffsetScale;
                if (releaseShaders)
                {
                    Material[] sharedMaterials = info.renderer.sharedMaterials;
                    for (int j = 0; j < sharedMaterials.Length; j++)
                    {
                        if (sharedMaterials[j] != null && Shader.Find(sharedMaterials[j].shader.name) != null)
                        {
                            sharedMaterials[j].shader = Shader.Find(sharedMaterials[j].shader.name);
                        }
                    }
                }
            }

            for (int i = 0; i < lightsInfo.Length; i++)
            {
                LightBakingOutput bakingOutput = new LightBakingOutput
                {
                    isBaked = true,
                    lightmapBakeType = (LightmapBakeType)lightsInfo[i].lightmapBaketype,
                    mixedLightingMode = (MixedLightingMode)lightsInfo[i].mixedLightingMode,
                };
                lightsInfo[i].light.bakingOutput = bakingOutput;
            }
        }
    }
}
