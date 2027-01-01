using System;
using System.IO;
using System.Linq;
using Ldoe.Runtime.Rendering;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Ldoe.Dev.Build
{
    public static class UrpMetalOptimizer
    {
        public static readonly string[] SdfAtlasPaths =
        {
            "Assets/Texture2D/DigitalDisplayRegular-ODEO SDF Atlas.png",
            "Assets/Texture2D/NotoSansCJKsc-Regular_SDF Atlas.png",
            "Assets/Texture2D/NotoSansCJKsc-Regular_SDF Atlas_0.png",
            "Assets/Texture2D/NotoSansThai_Condensed SDF Atlas.png",
            "Assets/Texture2D/NotoSansThai_Condensed SDF Atlas_0.png",
            "Assets/Texture2D/RobotoCondensed-Bold SDF Atlas.png",
            "Assets/Texture2D/RobotoCondensed-Regular SDF Atlas.png",
            "Assets/Texture2D/RobotoCondensed-Regular SDF Atlas_0.png",
            "Assets/Texture2D/SlotMachineBoard Atlas.png",
        };

        [MenuItem("LDOE/Build/Optimize URP Assets for Apple Metal")]
        public static void OptimizeUrpAssetsForMetal()
        {
            string monoDir = Path.Combine(Application.dataPath, "MonoBehaviour");
            if (!Directory.Exists(monoDir))
            {
                return;
            }
            bool anyChanged = false;
            foreach (string path in Directory.GetFiles(monoDir, "URPAsset*.asset"))
            {
                string fileName = Path.GetFileName(path);
                string text = File.ReadAllText(path);
                string updated;
                if (fileName.Contains("Renderer"))
                {
                    updated = text.Replace("m_UseNativeRenderPass: 0", "m_UseNativeRenderPass: 1");
                }
                else
                {
                    updated = text
                        .Replace("m_StoreActionsOptimization: 0", "m_StoreActionsOptimization: 1")
                        .Replace("m_SupportsLightCookies: 1", "m_SupportsLightCookies: 0")
                        .Replace("m_SupportDataDrivenLensFlare: 1", "m_SupportDataDrivenLensFlare: 0")
                        .Replace("m_SupportScreenSpaceLensFlare: 1", "m_SupportScreenSpaceLensFlare: 0")
                        .Replace("m_SupportsHDR: 1", "m_SupportsHDR: 0");

                    if (fileName.Contains("Ultra") || fileName.Contains("High"))
                    {
                        updated = System.Text.RegularExpressions.Regex.Replace(updated, @"(?m)^  m_RequireDepthTexture:\s*0\b", "  m_RequireDepthTexture: 1");
                        updated = System.Text.RegularExpressions.Regex.Replace(updated, @"(?m)^  m_SoftShadowsSupported:\s*0\b", "  m_SoftShadowsSupported: 1");
                        // Keep 1 cascade because ported GLSL shaders index _MainLightWorldToShadow[0],
                        // tighten ShadowDistance 110.34m -> 42m/38m for ~6.9x higher shadow texel density
                        updated = System.Text.RegularExpressions.Regex.Replace(updated, @"(?m)^  m_ShadowCascadeCount:\s*\d+", "  m_ShadowCascadeCount: 1");
                        updated = System.Text.RegularExpressions.Regex.Replace(updated, @"(?m)^  m_ShadowDistance:\s*[0-9.]+", fileName.Contains("Ultra") ? "  m_ShadowDistance: 42" : "  m_ShadowDistance: 38");
                        // Native 1.0x resolution + 4x hardware MSAA (fast on Apple Metal TBDR tile memory, crisp edges, zero blur!)
                        updated = System.Text.RegularExpressions.Regex.Replace(updated, @"(?m)^  m_MSAA:\s*\d+", "  m_MSAA: 4");
                        updated = System.Text.RegularExpressions.Regex.Replace(updated, @"(?m)^  m_UpscalingFilter:\s*\d+", "  m_UpscalingFilter: 0");
                        updated = System.Text.RegularExpressions.Regex.Replace(updated, @"(?m)^  m_RenderScale:\s*[0-9.]+", "  m_RenderScale: 1");
                    }
                    else if (fileName.Contains("Low"))
                    {
                        updated = System.Text.RegularExpressions.Regex.Replace(updated, @"(?m)^  m_MSAA:\s*\d+", "  m_MSAA: 2");
                        updated = System.Text.RegularExpressions.Regex.Replace(updated, @"(?m)^  m_UpscalingFilter:\s*\d+", "  m_UpscalingFilter: 0");
                        updated = System.Text.RegularExpressions.Regex.Replace(updated, @"(?m)^  m_RenderScale:\s*[0-9.]+", "  m_RenderScale: 1");
                    }
                }
                if (updated != text)
                {
                    File.WriteAllText(path, updated);
                    anyChanged = true;
                }
            }
            if (anyChanged)
            {
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }
            AttachEnhancedRendererFeature();
        }

        [MenuItem("LDOE/Build/Attach Enhanced Atmosphere & Contact Shadows Feature")]
        public static void AttachEnhancedRendererFeature()
        {
            string[] rendererPaths =
            {
                "Assets/MonoBehaviour/URPAsset_Renderer_Ultra.asset",
                "Assets/MonoBehaviour/URPAsset_Renderer_High_0.asset",
            };
            bool dirty = false;
            foreach (string rPath in rendererPaths)
            {
                UniversalRendererData rData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rPath);
                if (rData == null) continue;

                bool exists = rData.rendererFeatures != null &&
                              rData.rendererFeatures.Any(f => f is LdoeAtmosphereAndContactShadowsFeature);
                if (exists) continue;

                var feat = ScriptableObject.CreateInstance<LdoeAtmosphereAndContactShadowsFeature>();
                feat.name = "LdoeAtmosphereAndContactShadows";
                AssetDatabase.AddObjectToAsset(feat, rData);

                SerializedObject so = new SerializedObject(rData);
                SerializedProperty listProp = so.FindProperty("m_RendererFeatures");
                SerializedProperty mapProp = so.FindProperty("m_RendererFeatureMap");
                int idx = listProp.arraySize;
                listProp.InsertArrayElementAtIndex(idx);
                listProp.GetArrayElementAtIndex(idx).objectReferenceValue = feat;
                if (mapProp != null && mapProp.isArray)
                {
                    int mIdx = mapProp.arraySize;
                    mapProp.InsertArrayElementAtIndex(mIdx);
                    AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feat, out _, out long localId);
                    mapProp.GetArrayElementAtIndex(mIdx).longValue = localId;
                }
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(rData);
                dirty = true;
                Debug.Log($"[UrpMetalOptimizer] Attached LdoeAtmosphereAndContactShadowsFeature to {rPath}");
            }
            if (dirty)
            {
                AssetDatabase.SaveAssets();
            }
        }

        public static void EnsureSdfFontAtlasesAlpha8Standalone()
        {
            foreach (string path in SdfAtlasPaths)
            {
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null)
                {
                    Debug.LogWarning("[UrpMetalOptimizer] Missing SDF atlas importer: " + path);
                    continue;
                }

                importer.textureType = TextureImporterType.SingleChannel;
                TextureImporterSettings tiSettings = new TextureImporterSettings();
                importer.ReadTextureSettings(tiSettings);
                tiSettings.singleChannelComponent = TextureImporterSingleChannelComponent.Alpha;
                tiSettings.sRGBTexture = false;
                tiSettings.mipmapEnabled = false;
                tiSettings.alphaIsTransparency = false;
                tiSettings.filterMode = FilterMode.Bilinear;
                tiSettings.wrapMode = TextureWrapMode.Clamp;
                importer.SetTextureSettings(tiSettings);
                importer.textureCompression = TextureImporterCompression.Uncompressed;

                TextureImporterPlatformSettings defaultPlat = importer.GetDefaultPlatformTextureSettings();
                defaultPlat.format = TextureImporterFormat.Alpha8;
                defaultPlat.textureCompression = TextureImporterCompression.Uncompressed;
                defaultPlat.maxTextureSize = 2048;
                importer.SetPlatformTextureSettings(defaultPlat);

                TextureImporterPlatformSettings standalonePlat = importer.GetPlatformTextureSettings("Standalone");
                standalonePlat.overridden = true;
                standalonePlat.format = TextureImporterFormat.Alpha8;
                standalonePlat.textureCompression = TextureImporterCompression.Uncompressed;
                standalonePlat.maxTextureSize = 2048;
                importer.SetPlatformTextureSettings(standalonePlat);

                importer.SaveAndReimport();

                Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (tex == null || tex.format != TextureFormat.Alpha8)
                {
                    throw new Exception($"[UrpMetalOptimizer] Expected Alpha8 after reimport for {path}, got {(tex != null ? tex.format.ToString() : "null")}");
                }
            }

            AssetDatabase.SaveAssets();
        }

        public static void EnsureSdfFontAtlasesAlpha8ForIOS()
        {
            bool anyChanged = false;
            foreach (string path in SdfAtlasPaths)
            {
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null)
                {
                    continue;
                }

                TextureImporterPlatformSettings iosPlat = importer.GetPlatformTextureSettings("iPhone");
                if (!iosPlat.overridden || iosPlat.format != TextureImporterFormat.Alpha8 || iosPlat.textureCompression != TextureImporterCompression.Uncompressed)
                {
                    iosPlat.overridden = true;
                    iosPlat.format = TextureImporterFormat.Alpha8;
                    iosPlat.textureCompression = TextureImporterCompression.Uncompressed;
                    iosPlat.maxTextureSize = 2048;
                    importer.SetPlatformTextureSettings(iosPlat);
                    importer.SaveAndReimport();
                    anyChanged = true;
                    Debug.Log($"[UrpMetalOptimizer] Set iPhone Alpha8 on SDF atlas: {path}");
                }
            }
            if (anyChanged)
            {
                AssetDatabase.SaveAssets();
            }
        }
    }
}
