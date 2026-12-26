// PORTED_CLASS: Kefir.Unity.MeshBakerTools.Runtime.RendererSetup
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kefir.Unity.MeshBakerTools.Runtime
{
    [Serializable]
    public class RendererSetup
    {
        public int sameSetupIndex;
        public Vector2Int maxTextureSize;
        public Renderer renderer;
        public List<int> atlasIndices = new List<int>();
        public List<int> textureIndicesInAtlases = new List<int>();

        [HideInInspector]
        public bool isMissing;

        // PORTED_RVA: 0x8c5a298
        public RendererSetup()
        {
        }
    }
}
