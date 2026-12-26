// PORTED_CLASS: DigitalOpus.MB.Core.MB3_ShadersThatShareTiling
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB3_ShadersThatShareTiling
    {
        public struct ShaderThatSharesTiling
        {
            public string shadername;
            public bool allPropsShareTiling;
            public string tilingTexturePropName;
        }

        private static MB3_ShadersThatShareTiling _singleton;
        private Dictionary<string, ShaderThatSharesTiling> shadersThatShareTiling;

        // PORTED_RVA: 0x8d18800
        public static MB3_ShadersThatShareTiling GetShadersThatShareTiling()
        {
            if (_singleton == null)
            {
                Init();
            }
            return _singleton;
        }

        // PORTED_RVA: 0x8d18c04
        public static void GetScaleAndOffsetForTextureProp(Material m, string texturePropName, out Vector2 offset, out Vector2 scale)
        {
            MB3_ShadersThatShareTiling st = GetShadersThatShareTiling();
            ShaderThatSharesTiling info;
            if (st.shadersThatShareTiling.TryGetValue(m.shader.name, out info) && info.allPropsShareTiling && m.HasProperty(info.tilingTexturePropName))
            {
                scale = m.GetTextureScale(info.tilingTexturePropName);
                offset = m.GetTextureOffset(info.tilingTexturePropName);
            }
            else
            {
                scale = m.GetTextureScale(texturePropName);
                offset = m.GetTextureOffset(texturePropName);
            }
        }

        // PORTED_RVA: 0x8d1885c
        private static void Init()
        {
            _singleton = new MB3_ShadersThatShareTiling();
            _singleton.shadersThatShareTiling = new Dictionary<string, ShaderThatSharesTiling>();
            ShaderThatSharesTiling s1 = new ShaderThatSharesTiling
            {
                shadername = "Standard",
                allPropsShareTiling = true,
                tilingTexturePropName = "_MainTex"
            };
            ShaderThatSharesTiling s2 = new ShaderThatSharesTiling
            {
                shadername = "Standard (Specular setup)",
                allPropsShareTiling = true,
                tilingTexturePropName = "_MainTex"
            };
            ShaderThatSharesTiling s3 = new ShaderThatSharesTiling
            {
                shadername = "Universal Render Pipeline/Lit",
                allPropsShareTiling = true,
                tilingTexturePropName = "_BaseMap"
            };
            ShaderThatSharesTiling s4 = new ShaderThatSharesTiling
            {
                shadername = "Universal Render Pipeline/Simple Lit",
                allPropsShareTiling = true,
                tilingTexturePropName = "_BaseMap"
            };
            ShaderThatSharesTiling s5 = new ShaderThatSharesTiling
            {
                shadername = "Universal Render Pipeline/Complex Lit",
                allPropsShareTiling = true,
                tilingTexturePropName = "_BaseMap"
            };
            ShaderThatSharesTiling s6 = new ShaderThatSharesTiling
            {
                shadername = "Universal Render Pipeline/Baked Lit",
                allPropsShareTiling = true,
                tilingTexturePropName = "_BaseMap"
            };
            _singleton.shadersThatShareTiling.Add(s1.shadername, s1);
            _singleton.shadersThatShareTiling.Add(s2.shadername, s2);
            _singleton.shadersThatShareTiling.Add(s3.shadername, s3);
            _singleton.shadersThatShareTiling.Add(s4.shadername, s3);
            _singleton.shadersThatShareTiling.Add(s5.shadername, s3);
            _singleton.shadersThatShareTiling.Add(s6.shadername, s3);
        }

        // PORTED_RVA: 0x8d18d0c
        public MB3_ShadersThatShareTiling()
        {
        }
    }
}
