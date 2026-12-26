#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MeshBakerMaterialTexture
    {
        private Texture2D _t;
        public float texelDensity;
        internal static bool readyToBuildAtlases;
        private DRect encapsulatingSamplingRect;

        // PORTED_RVA: 0x8d27b7c
        public Texture2D t
        {
            set => _t = value;
        }

        // PORTED_RVA: 0x8d27b84
        public DRect matTilingRect { get; private set; }

        // PORTED_RVA: 0x8d27b9c
        public int isImportedAsNormalMap { get; private set; }

        // PORTED_RVA: 0x8d23464
        public bool isNull
        {
            get => _t == null;
        }

        // PORTED_RVA: 0x8d27d78
        public int width
        {
            get
            {
                if (_t != null)
                {
                    return _t.width;
                }
                return 16;
            }
        }

        // PORTED_RVA: 0x8d27e04
        public int height
        {
            get
            {
                if (_t != null)
                {
                    return _t.height;
                }
                return 16;
            }
        }

        // PORTED_RVA: 0x8d27bac
        public MeshBakerMaterialTexture(Texture tx, Vector2 matTilingOffset, Vector2 matTilingScale, float texelDens, int isImportedAsNormalMap)
        {
            if (tx is Texture2D)
            {
                _t = (Texture2D)tx;
            }
            else if (tx != null)
            {
                Debug.LogError("An error occured. Texture must be Texture2D " + tx);
            }
            matTilingRect = new DRect(matTilingOffset, matTilingScale);
            texelDensity = texelDens;
            this.isImportedAsNormalMap = isImportedAsNormalMap;
        }

        // PORTED_RVA: 0x8d27d60
        public DRect GetEncapsulatingSamplingRect()
        {
            return encapsulatingSamplingRect;
        }

        // PORTED_RVA: 0x8d27d6c
        public void SetEncapsulatingSamplingRect(MB_TexSet ts, DRect r)
        {
            encapsulatingSamplingRect = r;
        }

        // PORTED_RVA: 0x8d23e68
        public Texture2D GetTexture2D()
        {
            if (!readyToBuildAtlases)
            {
                Debug.LogError("This function should not be called before Step3. For steps 1 and 2 should always call methods like isNull, width, height");
                throw new Exception("GetTexture2D called before ready to build atlases");
            }
            return _t;
        }

        // PORTED_RVA: 0x8d27e90
        public string GetTexName()
        {
            if (_t != null)
            {
                return _t.name;
            }
            return "null";
        }

        // PORTED_RVA: 0x8d27f2c
        public bool AreTexturesEqual(MeshBakerMaterialTexture b)
        {
            return _t == b._t;
        }
    }
}
