// PORTED_CLASS: Client.Game.Visual.MaterialVariantStorage
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.Rendering;

namespace Client.Game.Visual
{
    public static class MaterialVariantStorage
    {
        private static readonly HashSet<StateMaterialVariant> _materialStates = new HashSet<StateMaterialVariant>();
        private static readonly Dictionary<(Material baseMaterial, Material addonMaterial), Material> _baseMaterialToResult = new Dictionary<(Material baseMaterial, Material addonMaterial), Material>();
        private static readonly Dictionary<Material, (Material baseMaterial, Material addonMaterial)> _resultMaterialToBase = new Dictionary<Material, (Material baseMaterial, Material addonMaterial)>();
        private static readonly Dictionary<Material, int> _referenceCounts = new Dictionary<Material, int>();
        private static readonly string _xRayKeyword = "FORCEXRAY";
        private static readonly int _xRayProperty = Shader.PropertyToID("_Stencil");

        // PORTED_RVA: 0x4ebe684
        public static void Register(StateMaterialVariant stateMaterial)
        {
            _materialStates.Add(stateMaterial);
        }

        // PORTED_RVA: 0x4ebe704
        public static void UnRegister(StateMaterialVariant stateMaterial)
        {
            _materialStates.Remove(stateMaterial);
        }

        // PORTED_RVA: 0x4ebe784
        public static bool TryGetOriginalMaterialFromModifiedMaterial(Material modifiedMaterial, out Material originalMaterial)
        {
            if (_resultMaterialToBase.TryGetValue(modifiedMaterial, out (Material baseMaterial, Material addonMaterial) pair))
            {
                originalMaterial = pair.baseMaterial;
                return true;
            }
            originalMaterial = null;
            return false;
        }

        // PORTED_RVA: 0x4ebe840
        public static Material GetOrCreateVariantMaterial(Material baseMaterial, Material addonMaterial, bool overrideTintColor)
        {
            (Material baseMaterial, Material addonMaterial) key = (baseMaterial, addonMaterial);
            if (_baseMaterialToResult.TryGetValue(key, out Material existing))
            {
                _referenceCounts[existing]++;
                return existing;
            }
            Material variant = ApplyAddonToBaseMaterial(baseMaterial, addonMaterial, overrideTintColor);
            _baseMaterialToResult[key] = variant;
            _resultMaterialToBase[variant] = key;
            _referenceCounts[variant] = 1;
            return variant;
        }

        // PORTED_RVA: 0x4ebefb0
        public static void ReleaseMaterial(Material generatedMaterial)
        {
            if (generatedMaterial == null || !_referenceCounts.ContainsKey(generatedMaterial))
            {
                return;
            }
            _referenceCounts[generatedMaterial]--;
            if (_referenceCounts[generatedMaterial] <= 0)
            {
                DestroyVariant(generatedMaterial);
            }
        }

        // PORTED_RVA: 0x4ebf12c
        private static void DestroyVariant(Material generatedMaterial)
        {
            if (_resultMaterialToBase.TryGetValue(generatedMaterial, out (Material baseMaterial, Material addonMaterial) key))
            {
                _baseMaterialToResult.Remove(key);
                _resultMaterialToBase.Remove(generatedMaterial);
            }
            _referenceCounts.Remove(generatedMaterial);
            if (Application.isPlaying)
            {
                Object.Destroy(generatedMaterial);
            }
            else
            {
                Object.DestroyImmediate(generatedMaterial);
            }
        }

        // PORTED_RVA: 0x4ebf2f0
        public static void ReleaseAllMaterials()
        {
            foreach (StateMaterialVariant state in _materialStates)
            {
                state.SetToDefaultState();
            }
            foreach (Material material in _referenceCounts.Keys)
            {
                if (Application.isPlaying)
                {
                    Object.Destroy(material);
                }
                else
                {
                    Object.DestroyImmediate(material);
                }
            }
            _baseMaterialToResult.Clear();
            _resultMaterialToBase.Clear();
            _referenceCounts.Clear();
        }

        // PORTED_RVA: 0x4ebea58
        private static Material ApplyAddonToBaseMaterial(Material baseMaterial, Material addonMaterial, bool overrideTintColor)
        {
            Material result = new Material(baseMaterial)
            {
                name = baseMaterial.name + "_" + addonMaterial.name
            };
            string[] keywords = addonMaterial.shaderKeywords;
            for (int i = 0; i < keywords.Length; i++)
            {
                string keyword = keywords[i];
                if (!result.IsKeywordEnabled(keyword))
                {
                    result.EnableKeyword(keyword);
                }
            }
            Shader shader = addonMaterial.shader;
            int propertyCount = shader.GetPropertyCount();
            for (int i = 0; i < propertyCount; i++)
            {
                int propertyNameId = shader.GetPropertyNameId(i);
                if (!result.HasProperty(propertyNameId))
                {
                    continue;
                }
                if (!overrideTintColor && shader.GetPropertyName(i) == "_Color")
                {
                    continue;
                }
                ShaderPropertyType propertyType = shader.GetPropertyType(i);
                switch (propertyType)
                {
                    case ShaderPropertyType.Color:
                    {
                        Color addonColor = addonMaterial.GetColor(propertyNameId);
                        if (addonColor != result.GetColor(propertyNameId))
                        {
                            result.SetColor(propertyNameId, addonColor);
                        }
                        break;
                    }
                    case ShaderPropertyType.Vector:
                    {
                        Vector4 addonVector = addonMaterial.GetVector(propertyNameId);
                        if (addonVector != result.GetVector(propertyNameId))
                        {
                            result.SetVector(propertyNameId, addonVector);
                        }
                        break;
                    }
                    case ShaderPropertyType.Float:
                    case ShaderPropertyType.Range:
                    {
                        float addonFloat = addonMaterial.GetFloat(propertyNameId);
                        if (!Mathf.Approximately(addonFloat, result.GetFloat(propertyNameId)))
                        {
                            result.SetFloat(propertyNameId, addonFloat);
                        }
                        break;
                    }
                    case ShaderPropertyType.Texture:
                    {
                        Texture addonTexture = addonMaterial.GetTexture(propertyNameId);
                        if (addonTexture != null)
                        {
                            result.SetTexture(propertyNameId, addonTexture);
                            result.SetTextureOffset(propertyNameId, addonMaterial.GetTextureOffset(propertyNameId));
                            result.SetTextureScale(propertyNameId, addonMaterial.GetTextureScale(propertyNameId));
                        }
                        break;
                    }
                    case ShaderPropertyType.Int:
                    {
                        int addonInt = addonMaterial.GetInt(propertyNameId);
                        if (addonInt != result.GetInt(propertyNameId))
                        {
                            result.SetInteger(propertyNameId, addonInt);
                        }
                        break;
                    }
                }
            }
            result.SetFloat(_xRayProperty, result.IsKeywordEnabled(_xRayKeyword) ? 1f : 0f);
            return result;
        }

        // PORTED_RVA: 0x4ebf6b8
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _materialStates.Clear();
            _baseMaterialToResult.Clear();
            _resultMaterialToBase.Clear();
            _referenceCounts.Clear();
        }
    }
}
