// PORTED_CLASS: Assets.Core.Models.Location.GrassSettings
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public class GrassSettings
    {
        // PORTED_RVA: 0x5cf2260
        public string GrassTexPathAddressable { get; }

        // PORTED_RVA: 0x5cf2268
        public string GrassAlphaPathAddressable { get; }

        // PORTED_RVA: 0x5cf2270
        public List<int> GrassAtlasTiling { get; }

        // PORTED_RVA: 0x5cf2278
        public float GrassDensity { get; }

        // PORTED_RVA: 0x5cf2280
        public int GrassGridResolution { get; }

        // PORTED_RVA: 0x5cf2288
        public Vector2 GrassScale { get; }

        // PORTED_RVA: 0x5cf2290
        public float GrassTranslate { get; }

        // PORTED_RVA: 0x5cf2298
        public List<Vector4> GrasslessZones { get; }

        // PORTED_RVA: 0x5cf22a0
        public bool GenerateTerrainGrass { get; }

        // PORTED_RVA: 0x5cf22a8
        public string GrassShader { get; }

        // PORTED_RVA: 0x5cf22b0
        public IEnumerable<string> ShaderKeywords { get; }

        // PORTED_RVA: 0x5cf22b8
        public GrassSettings(IDictionary<string, object> descrNode)
        {
            GrassTexPathAddressable = descrNode.GetString("grass_tex_path_addressable", string.Empty);
            GrassAlphaPathAddressable = descrNode.GetString("grass_alpha_path_addressable", string.Empty);
            GrassAtlasTiling = descrNode.GetIntList("grass_atlas_tiling");
            GrassDensity = descrNode.GetFloat("grass_density", 0f);
            GrassGridResolution = descrNode.GetInt("grass_grid_resolution", 0);
            GrassScale = GetVector2(descrNode.GetFloatList("grass_scale"));
            GrassTranslate = descrNode.GetFloat("grass_translate", 0f);
            GenerateTerrainGrass = descrNode.GetBool("generate_terrain_grass", true);
            GrasslessZones = GetVector4List(descrNode.GetObjectList("grassless_zones"));
            GrassShader = descrNode.GetString("grass_shader", "shader_Foliage");
            ShaderKeywords = descrNode.GetStringList("shader_keywords");
        }

        // PORTED_RVA: 0x5cf2568
        private Vector2 GetVector2(List<float> rawData)
        {
            return new Vector2(rawData[0], rawData[1]);
        }

        // PORTED_RVA: 0x5cf25e4
        private List<Vector4> GetVector4List(IList<object> rawData)
        {
            List<Vector4> result = new List<Vector4>();
            for (int i = 0; i < rawData.Count; i++)
            {
                List<float> floatList = rawData.GetFloatList(i);
                result.Add(new Vector4(floatList[0], floatList[1], floatList[2], floatList[3]));
            }
            return result;
        }
    }
}
