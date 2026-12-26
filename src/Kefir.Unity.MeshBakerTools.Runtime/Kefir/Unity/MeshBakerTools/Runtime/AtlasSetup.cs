// PORTED_CLASS: Kefir.Unity.MeshBakerTools.Runtime.AtlasSetup
using System;
using System.Collections.Generic;
using Kefir.Unity.AtlasPacker.Runtime;
using UnityEngine;

namespace Kefir.Unity.MeshBakerTools.Runtime
{
    [Serializable]
    public class AtlasSetup
    {
        public string PropertyName;
        public TextureFormat Format;
        public Kefir.Unity.AtlasPacker.Runtime.AtlasPacker.Compress compression;
        public List<Texture2D> SourceTextures;
    }
}
