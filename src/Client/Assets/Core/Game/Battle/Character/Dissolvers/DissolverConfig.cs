// PORTED_CLASS: Assets.Core.Game.Battle.Character.Dissolvers.DissolverConfig
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character.Dissolvers
{
    public static class DissolverConfig
    {
        public const string MaterialAddressable = "material_Single_Character_GrassMaterial";
        private const string CharacterColorMaskKeyword = "CHARACTERCOLORMASK";
        private static readonly global::System.Collections.Generic.HashSet<string> SharedKeywords;
        private static readonly global::System.Collections.Generic.HashSet<string> AppropriateShaders;
        public static readonly int ColorTintPropertyName;
        public static readonly int MainTexPropertyName;
        public static readonly int MaskTexPropertyName;
        public static readonly int MaskColorRName;
        public static readonly int MaskColorGName;

        // PORTED_RVA: 0x4bdcf10
        static DissolverConfig()
        {
            SharedKeywords = new global::System.Collections.Generic.HashSet<string>
            {
                "COLORTINTWITHMASK",
                CharacterColorMaskKeyword
            };
            AppropriateShaders = new global::System.Collections.Generic.HashSet<string>
            {
                "LDoE/Character",
                "LDoE/CharacterShadow"
            };
            ColorTintPropertyName = global::UnityEngine.Shader.PropertyToID("_ColorTint");
            MainTexPropertyName = global::UnityEngine.Shader.PropertyToID("_MainTex");
            MaskTexPropertyName = global::UnityEngine.Shader.PropertyToID("_CharacterMask");
            MaskColorRName = global::UnityEngine.Shader.PropertyToID("_MaskColorR");
            MaskColorGName = global::UnityEngine.Shader.PropertyToID("_MaskColorG");
        }

        // PORTED_RVA: 0x4bdcd1c
        public static bool ShaderIsAppropriate(global::UnityEngine.Material material)
        {
            if (material == null || material.shader == null)
            {
                return false;
            }

            return AppropriateShaders.Contains(material.shader.name);
        }

        // PORTED_RVA: 0x4bdce3c
        public static bool IsSharedKeyword(string keyword)
        {
            return SharedKeywords.Contains(keyword);
        }

        // PORTED_RVA: 0x4bdcebc
        public static bool MaskIsUsed(global::UnityEngine.Material material)
        {
            return material.IsKeywordEnabled(CharacterColorMaskKeyword);
        }
    }
}
