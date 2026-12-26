#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB3_TextureCombinerNonTextureProperties
    {
        public interface MaterialProperty
        {
            string PropertyName { get; set; }
            MaterialPropertyValueAveraged GetAverageCalculator();
            object GetDefaultValue();
        }

        public class MaterialPropertyFloat : MaterialProperty
        {
            private MaterialPropertyValueAveragedFloat _averageCalc;
            private float _defaultValue;

            // PORTED_RVA: 0x8d2d620, 0x8d2d628
            public string PropertyName { get; set; }

            // PORTED_RVA: 0x8d2c61c
            public MaterialPropertyFloat(string name, float defValue)
            {
                _averageCalc = new MaterialPropertyValueAveragedFloat();
                _defaultValue = defValue;
                PropertyName = name;
            }

            // PORTED_RVA: 0x8d2d638
            public MaterialPropertyValueAveraged GetAverageCalculator()
            {
                return _averageCalc;
            }

            // PORTED_RVA: 0x8d2d640
            public object GetDefaultValue()
            {
                return _defaultValue;
            }
        }

        public class MaterialPropertyColor : MaterialProperty
        {
            private MaterialPropertyValueAveragedColor _averageCalc;
            private Color _defaultValue;

            // PORTED_RVA: 0x8d2d668, 0x8d2d670
            public string PropertyName { get; set; }

            // PORTED_RVA: 0x8d2c56c
            public MaterialPropertyColor(string name, Color defaultVal)
            {
                _averageCalc = new MaterialPropertyValueAveragedColor();
                _defaultValue = defaultVal;
                PropertyName = name;
            }

            // PORTED_RVA: 0x8d2d680
            public MaterialPropertyValueAveraged GetAverageCalculator()
            {
                return _averageCalc;
            }

            // PORTED_RVA: 0x8d2d688
            public object GetDefaultValue()
            {
                return _defaultValue;
            }
        }

        public interface MaterialPropertyValueAveraged
        {
            void TryGetPropValueFromMaterialAndBlendIntoAverage(Material mat, MaterialProperty property);
            object GetAverage();
            int NumValues();
            void SetAverageValueOrDefaultOnMaterial(Material mat, MaterialProperty property);
        }

        public class MaterialPropertyValueAveragedFloat : MaterialPropertyValueAveraged
        {
            public float averageVal;
            public int numValues;

            // PORTED_RVA: 0x8d2d630
            public MaterialPropertyValueAveragedFloat()
            {
            }

            // PORTED_RVA: 0x8d2d6e4
            public void TryGetPropValueFromMaterialAndBlendIntoAverage(Material mat, MaterialProperty property)
            {
                if (mat.HasProperty(property.PropertyName))
                {
                    float val = mat.GetFloat(property.PropertyName);
                    averageVal = (averageVal * numValues) / (numValues + 1) + val / (numValues + 1);
                    numValues++;
                }
            }

            // PORTED_RVA: 0x8d2d840
            public object GetAverage()
            {
                return averageVal;
            }

            // PORTED_RVA: 0x8d2d868
            public int NumValues()
            {
                return numValues;
            }

            // PORTED_RVA: 0x8d2d870
            public void SetAverageValueOrDefaultOnMaterial(Material mat, MaterialProperty property)
            {
                if (mat.HasProperty(property.PropertyName))
                {
                    if (numValues > 0)
                    {
                        mat.SetFloat(property.PropertyName, averageVal);
                    }
                    else
                    {
                        mat.SetFloat(property.PropertyName, (float)property.GetDefaultValue());
                    }
                }
            }
        }

        public class MaterialPropertyValueAveragedColor : MaterialPropertyValueAveraged
        {
            public Color averageVal;
            public int numValues;

            // PORTED_RVA: 0x8d2d678
            public MaterialPropertyValueAveragedColor()
            {
            }

            // PORTED_RVA: 0x8d2daa4
            public void TryGetPropValueFromMaterialAndBlendIntoAverage(Material mat, MaterialProperty property)
            {
                if (mat.HasProperty(property.PropertyName))
                {
                    Color val = mat.GetColor(property.PropertyName);
                    averageVal = (averageVal * numValues) / (numValues + 1) + val / (numValues + 1);
                    numValues++;
                }
            }

            // PORTED_RVA: 0x8d2dc10
            public object GetAverage()
            {
                return averageVal;
            }

            // PORTED_RVA: 0x8d2dc6c
            public int NumValues()
            {
                return numValues;
            }

            // PORTED_RVA: 0x8d2dc74
            public void SetAverageValueOrDefaultOnMaterial(Material mat, MaterialProperty property)
            {
                if (mat.HasProperty(property.PropertyName))
                {
                    if (numValues > 0)
                    {
                        mat.SetColor(property.PropertyName, averageVal);
                    }
                    else
                    {
                        mat.SetColor(property.PropertyName, (Color)property.GetDefaultValue());
                    }
                }
            }
        }

        public struct TexPropertyNameColorPair
        {
            public string name;
            public Color color;

            // PORTED_RVA: 0x8d2c52c
            public TexPropertyNameColorPair(string nm, Color col)
            {
                name = nm;
                color = col;
            }
        }

        private interface NonTextureProperties
        {
            bool NonTexturePropertiesAreEqual(Material a, Material b);
            Texture2D TintTextureWithTextureCombiner(Texture2D t, MB_TexSet sourceMaterial, ShaderTextureProperty shaderPropertyName);
            void AdjustNonTextureProperties(Material resultMat, List<ShaderTextureProperty> texPropertyNames, MB2_EditorMethodsInterface editorMethods);
            Color GetColorForTemporaryTexture(Material matIfBlender, ShaderTextureProperty texProperty);
            Color GetColorAsItWouldAppearInAtlasIfNoTexture(Material matIfBlender, ShaderTextureProperty texProperty);
        }

        private class NonTexturePropertiesDontBlendProps : NonTextureProperties
        {
            private MB3_TextureCombinerNonTextureProperties _textureProperties;

            // PORTED_RVA: 0x8d2c6b4
            public NonTexturePropertiesDontBlendProps(MB3_TextureCombinerNonTextureProperties textureProperties)
            {
                _textureProperties = textureProperties;
            }

            // PORTED_RVA: 0x8d2ded4
            public bool NonTexturePropertiesAreEqual(Material a, Material b)
            {
                return true;
            }

            // PORTED_RVA: 0x8d2dedc
            public Texture2D TintTextureWithTextureCombiner(Texture2D t, MB_TexSet sourceMaterial, ShaderTextureProperty shaderPropertyName)
            {
                Debug.LogError("TintTextureWithTextureCombiner should never be called if resultMaterialTextureBlender is null");
                return t;
            }

            // PORTED_RVA: 0x8d2df50
            public void AdjustNonTextureProperties(Material resultMat, List<ShaderTextureProperty> texPropertyNames, MB2_EditorMethodsInterface editorMethods)
            {
                if (resultMat == null || texPropertyNames == null)
                {
                    return;
                }
                for (int i = 0; i < _textureProperties._nonTextureProperties.Length; i++)
                {
                    MaterialProperty prop = _textureProperties._nonTextureProperties[i];
                    if (resultMat.HasProperty(prop.PropertyName))
                    {
                        prop.GetAverageCalculator().SetAverageValueOrDefaultOnMaterial(resultMat, prop);
                    }
                }
                if (editorMethods != null)
                {
                    editorMethods.CommitChangesToAssets();
                }
            }

            // PORTED_RVA: 0x8d2e208
            public Color GetColorAsItWouldAppearInAtlasIfNoTexture(Material matIfBlender, ShaderTextureProperty texProperty)
            {
                return Color.white;
            }

            // PORTED_RVA: 0x8d2e21c
            public Color GetColorForTemporaryTexture(Material matIfBlender, ShaderTextureProperty texProperty)
            {
                if (texProperty.isNormalMap)
                {
                    return NEUTRAL_NORMAL_MAP_COLOR;
                }
                if (_textureProperties.textureProperty2DefaultColorMap.ContainsKey(texProperty.name))
                {
                    return _textureProperties.textureProperty2DefaultColorMap[texProperty.name];
                }
                return new Color(1f, 1f, 1f, 0f);
            }
        }

        private class NonTexturePropertiesBlendProps : NonTextureProperties
        {
            private MB3_TextureCombinerNonTextureProperties _textureProperties;
            private TextureBlender resultMaterialTextureBlender;

            // PORTED_RVA: 0x8d2d2f0
            public NonTexturePropertiesBlendProps(MB3_TextureCombinerNonTextureProperties textureProperties, TextureBlender resultMats)
            {
                resultMaterialTextureBlender = resultMats;
                _textureProperties = textureProperties;
            }

            // PORTED_RVA: 0x8d2e30c
            public bool NonTexturePropertiesAreEqual(Material a, Material b)
            {
                return resultMaterialTextureBlender.NonTexturePropertiesAreEqual(a, b);
            }

            // PORTED_RVA: 0x8d2e3c8
            public Texture2D TintTextureWithTextureCombiner(Texture2D t, MB_TexSet sourceMaterial, ShaderTextureProperty shaderPropertyName)
            {
                resultMaterialTextureBlender.OnBeforeTintTexture(sourceMaterial.matsAndGOs.mats[0].mat, shaderPropertyName.name);
                if (_textureProperties.LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    Debug.Log(string.Format("Blending texture {0} mat {1} with non-texture properties using TextureBlender {2}", t.name, sourceMaterial.matsAndGOs.mats[0].mat, resultMaterialTextureBlender));
                }
                for (int i = 0; i < t.height; i++)
                {
                    Color[] pixels = t.GetPixels(0, i, t.width, 1);
                    for (int j = 0; j < pixels.Length; j++)
                    {
                        pixels[j] = resultMaterialTextureBlender.OnBlendTexturePixel(shaderPropertyName.name, pixels[j]);
                    }
                    t.SetPixels(0, i, t.width, 1, pixels);
                }
                t.Apply();
                return t;
            }

            // PORTED_RVA: 0x8d2e72c
            public void AdjustNonTextureProperties(Material resultMat, List<ShaderTextureProperty> texPropertyNames, MB2_EditorMethodsInterface editorMethods)
            {
                if (resultMat == null || texPropertyNames == null)
                {
                    return;
                }
                if (_textureProperties.LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    Debug.Log("Adjusting non texture properties using TextureBlender for shader: " + resultMat.shader.name);
                }
                resultMaterialTextureBlender.SetNonTexturePropertyValuesOnResultMaterial(resultMat);
                if (editorMethods != null)
                {
                    editorMethods.CommitChangesToAssets();
                }
            }

            // PORTED_RVA: 0x8d2e944
            public Color GetColorAsItWouldAppearInAtlasIfNoTexture(Material matIfBlender, ShaderTextureProperty texProperty)
            {
                resultMaterialTextureBlender.OnBeforeTintTexture(matIfBlender, texProperty.name);
                Color c = GetColorForTemporaryTexture(matIfBlender, texProperty);
                return resultMaterialTextureBlender.OnBlendTexturePixel(texProperty.name, c);
            }

            // PORTED_RVA: 0x8d2eabc
            public Color GetColorForTemporaryTexture(Material matIfBlender, ShaderTextureProperty texProperty)
            {
                return resultMaterialTextureBlender.GetColorIfNoTexture(matIfBlender, texProperty);
            }
        }

        // PORTED_RVA: 0x8d2d5d0
        public static Color NEUTRAL_NORMAL_MAP_COLOR = new Color(0.5f, 0.5f, 1f, 1f);

        private TexPropertyNameColorPair[] defaultTextureProperty2DefaultColorMap = new TexPropertyNameColorPair[]
        {
            new TexPropertyNameColorPair("_MainTex", new Color(1f, 1f, 1f, 0f)),
            new TexPropertyNameColorPair("_MetallicGlossMap", new Color(0f, 0f, 0f, 1f)),
            new TexPropertyNameColorPair("_ParallaxMap", new Color(0f, 0f, 0f, 0f)),
            new TexPropertyNameColorPair("_OcclusionMap", new Color(1f, 1f, 1f, 1f)),
            new TexPropertyNameColorPair("_EmissionMap", new Color(0f, 0f, 0f, 0f)),
            new TexPropertyNameColorPair("_DetailMask", new Color(0f, 0f, 0f, 0f)),
        };

        private MaterialProperty[] _nonTextureProperties = new MaterialProperty[]
        {
            new MaterialPropertyColor("_Color", Color.white),
            new MaterialPropertyFloat("_Glossiness", 0.5f),
            new MaterialPropertyFloat("_GlossMapScale", 1f),
            new MaterialPropertyFloat("_Metallic", 0f),
            new MaterialPropertyFloat("_BumpScale", 0.1f),
            new MaterialPropertyFloat("_Parallax", 0.02f),
            new MaterialPropertyFloat("_OcclusionStrength", 1f),
            new MaterialPropertyColor("_EmissionColor", new Color(0f, 0f, 0f, 1f)),
        };

        private MB2_LogLevel LOG_LEVEL = MB2_LogLevel.info;
        private bool _considerNonTextureProperties;
        private TextureBlender resultMaterialTextureBlender;
        private TextureBlender[] textureBlenders = new TextureBlender[0];
        private Dictionary<string, Color> textureProperty2DefaultColorMap = new Dictionary<string, Color>();
        private NonTextureProperties _nonTexturePropertiesBlender;

        // PORTED_RVA: 0x8d24bec
        public MB3_TextureCombinerNonTextureProperties(MB2_LogLevel ll, bool considerNonTextureProps)
        {
            LOG_LEVEL = ll;
            _considerNonTextureProperties = considerNonTextureProps;
            textureProperty2DefaultColorMap = new Dictionary<string, Color>();
            for (int i = 0; i < defaultTextureProperty2DefaultColorMap.Length; i++)
            {
                textureProperty2DefaultColorMap.Add(defaultTextureProperty2DefaultColorMap[i].name, defaultTextureProperty2DefaultColorMap[i].color);
            }
            _nonTexturePropertiesBlender = new NonTexturePropertiesDontBlendProps(this);
        }

        // PORTED_RVA: 0x8d2c6e4
        internal void CollectAverageValuesOfNonTextureProperties(Material resultMaterial, Material mat)
        {
            for (int i = 0; i < _nonTextureProperties.Length; i++)
            {
                MaterialProperty prop = _nonTextureProperties[i];
                if (resultMaterial.HasProperty(prop.PropertyName))
                {
                    prop.GetAverageCalculator().TryGetPropValueFromMaterialAndBlendIntoAverage(mat, prop);
                }
            }
        }

        // PORTED_RVA: 0x8d26c80
        internal void LoadTextureBlendersIfNeeded(Material resultMaterial)
        {
            if (_considerNonTextureProperties)
            {
                LoadTextureBlenders();
                FindBestTextureBlender(resultMaterial);
            }
        }

        // PORTED_RVA: 0x8d2d184
        private static bool InterfaceFilter(Type typeObj, object criteriaObj)
        {
            return typeObj.ToString() == criteriaObj.ToString();
        }

        // PORTED_RVA: 0x8d2cf50
        private void FindBestTextureBlender(Material resultMaterial)
        {
            resultMaterialTextureBlender = FindMatchingTextureBlender(resultMaterial.shader.name);
            if (resultMaterialTextureBlender != null)
            {
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    Debug.Log("Using Consider Non-Texture Properties found a TextureBlender for result material. Using: " + resultMaterialTextureBlender);
                }
            }
            else
            {
                resultMaterialTextureBlender = new TextureBlenderFallback();
            }
            if (resultMaterialTextureBlender is TextureBlenderFallback && LOG_LEVEL >= MB2_LogLevel.error)
            {
                Debug.LogWarning("Using _considerNonTextureProperties could not find a TextureBlender that matches the shader on the result material (" + resultMaterial.shader.name + "). Using the Fallback Texture Blender.");
            }
            _nonTexturePropertiesBlender = new NonTexturePropertiesBlendProps(this, resultMaterialTextureBlender);
        }

        // PORTED_RVA: 0x8d2c8c8
        private void LoadTextureBlenders()
        {
            string qualifiedInterfaceName = "DigitalOpus.MB.Core.TextureBlender";
            TypeFilter interfaceFilter = new TypeFilter(InterfaceFilter);
            List<Type> types = new List<Type>();
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < assemblies.Length; i++)
            {
                Type[] assemblyTypes = assemblies[i].GetTypes();
                if (assemblyTypes != null)
                {
                    for (int j = 0; j < assemblyTypes.Length; j++)
                    {
                        Type[] interfaces = assemblyTypes[j].FindInterfaces(interfaceFilter, qualifiedInterfaceName);
                        if (interfaces.Length > 0)
                        {
                            types.Add(assemblyTypes[j]);
                        }
                    }
                }
            }

            TextureBlender fallback = null;
            List<TextureBlender> blenders = new List<TextureBlender>();
            foreach (Type t in types)
            {
                if (!t.IsAbstract && !t.IsInterface)
                {
                    TextureBlender tb = (TextureBlender)Activator.CreateInstance(t);
                    if (tb is TextureBlenderFallback)
                    {
                        fallback = tb;
                    }
                    else
                    {
                        blenders.Add(tb);
                    }
                }
            }
            if (fallback != null)
            {
                blenders.Add(fallback);
            }
            textureBlenders = blenders.ToArray();
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log(string.Format("Loaded {0} TextureBlenders.", textureBlenders.Length));
            }
        }

        // PORTED_RVA: 0x8d28800
        internal bool NonTexturePropertiesAreEqual(Material a, Material b)
        {
            return _nonTexturePropertiesBlender.NonTexturePropertiesAreEqual(a, b);
        }

        // PORTED_RVA: 0x8d2d334
        internal Texture2D TintTextureWithTextureCombiner(Texture2D t, MB_TexSet sourceMaterial, ShaderTextureProperty shaderPropertyName)
        {
            return _nonTexturePropertiesBlender.TintTextureWithTextureCombiner(t, sourceMaterial, shaderPropertyName);
        }

        // PORTED_RVA: 0x8d2d3f8
        internal void AdjustNonTextureProperties(Material resultMat, List<ShaderTextureProperty> texPropertyNames, MB2_EditorMethodsInterface editorMethods)
        {
            if (resultMat == null || texPropertyNames == null)
            {
                return;
            }
            _nonTexturePropertiesBlender.AdjustNonTextureProperties(resultMat, texPropertyNames, editorMethods);
        }

        // PORTED_RVA: 0x8d2d514
        internal Color GetColorAsItWouldAppearInAtlasIfNoTexture(Material matIfBlender, ShaderTextureProperty texProperty)
        {
            return _nonTexturePropertiesBlender.GetColorAsItWouldAppearInAtlasIfNoTexture(matIfBlender, texProperty);
        }

        // PORTED_RVA: 0x8d234c4
        internal Color GetColorForTemporaryTexture(Material matIfBlender, ShaderTextureProperty texProperty)
        {
            return _nonTexturePropertiesBlender.GetColorForTemporaryTexture(matIfBlender, texProperty);
        }

        // PORTED_RVA: 0x8d2d1d4
        private TextureBlender FindMatchingTextureBlender(string shaderName)
        {
            for (int i = 0; i < textureBlenders.Length; i++)
            {
                if (textureBlenders[i].DoesShaderNameMatch(shaderName))
                {
                    return textureBlenders[i];
                }
            }
            return null;
        }
    }
}
