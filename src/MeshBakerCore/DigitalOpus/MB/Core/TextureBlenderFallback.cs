#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class TextureBlenderFallback : TextureBlender
    {
        private bool m_doTintColor;
        private Color m_tintColor;
        private Color m_defaultColor = Color.white;

        // PORTED_RVA: 0x8cdd4c8
        public bool DoesShaderNameMatch(string shaderName)
        {
            return true;
        }

        // PORTED_RVA: 0x8cdd4d0
        public void OnBeforeTintTexture(Material sourceMat, string shaderTexturePropertyName)
        {
            if (shaderTexturePropertyName.Equals("_MainTex"))
            {
                m_doTintColor = true;
                m_tintColor = Color.white;
                if (sourceMat.HasProperty("_Color"))
                {
                    m_tintColor = sourceMat.GetColor("_Color");
                }
                else if (sourceMat.HasProperty("_TintColor"))
                {
                    m_tintColor = sourceMat.GetColor("_TintColor");
                }
            }
            else
            {
                m_doTintColor = false;
            }
        }

        // PORTED_RVA: 0x8cdd5c0
        public Color OnBlendTexturePixel(string shaderPropertyName, Color pixelColor)
        {
            if (m_doTintColor)
            {
                return new Color(pixelColor.r * m_tintColor.r, pixelColor.g * m_tintColor.g, pixelColor.b * m_tintColor.b, pixelColor.a * m_tintColor.a);
            }
            return pixelColor;
        }

        // PORTED_RVA: 0x8cdd5e4
        public bool NonTexturePropertiesAreEqual(Material a, Material b)
        {
            if (a.HasProperty("_Color"))
            {
                if (_compareColor(a, b, m_defaultColor, "_Color"))
                {
                    return true;
                }
            }
            else if (a.HasProperty("_TintColor") && _compareColor(a, b, m_defaultColor, "_TintColor"))
            {
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x8cdd7ac
        public void SetNonTexturePropertyValuesOnResultMaterial(Material resultMaterial)
        {
            if (resultMaterial.HasProperty("_Color"))
            {
                resultMaterial.SetColor("_Color", m_defaultColor);
            }
            else if (resultMaterial.HasProperty("_TintColor"))
            {
                resultMaterial.SetColor("_TintColor", m_defaultColor);
            }
        }

        // PORTED_RVA: 0x8cdd854
        public Color GetColorIfNoTexture(Material mat, ShaderTextureProperty texProperty)
        {
            if (texProperty.isNormalMap)
            {
                return new Color(0.5f, 0.5f, 1f);
            }
            if (texProperty.name.Equals("_MainTex"))
            {
                if (mat != null && mat.HasProperty("_Color"))
                {
                    return Color.white;
                }
                if (mat != null && mat.HasProperty("_TintColor"))
                {
                    return Color.white;
                }
            }
            else if (texProperty.name.Equals("_SpecGlossMap"))
            {
                if (mat != null && mat.HasProperty("_SpecColor"))
                {
                    Color c = mat.GetColor("_SpecColor");
                    if (mat.HasProperty("_Glossiness"))
                    {
                        c.a = mat.GetFloat("_Glossiness");
                    }
                    return c;
                }
            }
            else if (texProperty.name.Equals("_MetallicGlossMap"))
            {
                if (mat != null && mat.HasProperty("_Metallic"))
                {
                    float m = mat.GetFloat("_Metallic");
                    Color c = new Color(m, m, m);
                    if (mat.HasProperty("_Glossiness"))
                    {
                        c.a = mat.GetFloat("_Glossiness");
                    }
                    return c;
                }
            }
            else
            {
                if (texProperty.name.Equals("_ParallaxMap"))
                {
                    return new Color(0f, 0f, 0f, 0f);
                }
                if (texProperty.name.Equals("_OcclusionMap"))
                {
                    return new Color(1f, 1f, 1f, 1f);
                }
                if (texProperty.name.Equals("_EmissionMap"))
                {
                    if (mat != null && mat.HasProperty("_EmissionScaleUI"))
                    {
                        if (mat.HasProperty("_EmissionColor") && mat.HasProperty("_EmissionColorUI"))
                        {
                            Color ec = mat.GetColor("_EmissionColor");
                            Color ecUI = mat.GetColor("_EmissionColorUI");
                            float esUI = mat.GetFloat("_EmissionScaleUI");
                            if (ec == new Color(0f, 0f, 0f, 0f) && ecUI == new Color(1f, 1f, 1f, 1f))
                            {
                                return new Color(esUI, esUI, esUI, esUI);
                            }
                            return ecUI;
                        }
                        float es = mat.GetFloat("_EmissionScaleUI");
                        return new Color(es, es, es, es);
                    }
                }
                else if (texProperty.name.Equals("_DetailMask"))
                {
                    return new Color(0f, 0f, 0f, 0f);
                }
            }
            return new Color(1f, 1f, 1f, 0f);
        }

        // PORTED_RVA: 0x8cdd6a0
        public static bool _compareColor(Material a, Material b, Color defaultVal, string propertyName)
        {
            Color ca = defaultVal;
            Color cb = defaultVal;
            if (a.HasProperty(propertyName))
            {
                ca = a.GetColor(propertyName);
            }
            if (b.HasProperty(propertyName))
            {
                cb = b.GetColor(propertyName);
            }
            return ca == cb;
        }

        // PORTED_RVA: 0x8cde0c0
        public TextureBlenderFallback()
        {
        }
    }
}
