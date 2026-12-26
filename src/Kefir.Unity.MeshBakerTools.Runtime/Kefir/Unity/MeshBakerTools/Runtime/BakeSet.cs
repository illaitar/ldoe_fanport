// PORTED_CLASS: Kefir.Unity.MeshBakerTools.Runtime.BakeSet
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kefir.Unity.MeshBakerTools.Runtime
{
    [Serializable]
    public class BakeSet
    {
        public string combinedObjectName;
        public Vector2 cellsSize;
        public Vector2Int cellCount;
        public Vector2Int cell;

        [Multiline]
        public string description;

        public bool onlyBakeMeshes;
        public bool lightmapUv1Shift;
        public Vector3 bakedWorldPosition;
        public Shader shader;
        public int renderQueue = -1;
        public int lightmapIndex = -1;
        public ShadowCastingMode shadowCastingMode = ShadowCastingMode.On;
        public string layerName;
        public List<string> enabledKeywords = new List<string>();
        public List<FloatProperty> floatProperties = new List<FloatProperty>();
        public List<StringProperty> stringProperties = new List<StringProperty>();
        public List<AtlasSetup> atlasSetups = new List<AtlasSetup>();
        public List<RendererSetup> rendererSetups = new List<RendererSetup>();
        public Bounds setBounds;

        [HideInInspector]
        public GameObject bakedObject;

        [HideInInspector]
        public int missingCount;

        private int layer;

        // PORTED_RVA: 0x8c56e58
        public int Layer => layer = LayerMask.NameToLayer(layerName);

        // PORTED_RVA: 0x8c56e78
        public BakeSet()
        {
        }
    }
}
