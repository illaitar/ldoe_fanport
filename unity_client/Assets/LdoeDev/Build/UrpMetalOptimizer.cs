using System;
using System.IO;
using UnityEditor;
using UnityEngine;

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
                string text = File.ReadAllText(path);
                string updated = Path.GetFileName(path).Contains("Renderer")
                    ? text.Replace("m_UseNativeRenderPass: 0", "m_UseNativeRenderPass: 1")
                    : text
                        .Replace("m_StoreActionsOptimization: 0", "m_StoreActionsOptimization: 1")
                        .Replace("m_SupportsLightCookies: 1", "m_SupportsLightCookies: 0")
                        .Replace("m_SupportDataDrivenLensFlare: 1", "m_SupportDataDrivenLensFlare: 0")
                        .Replace("m_SupportScreenSpaceLensFlare: 1", "m_SupportScreenSpaceLensFlare: 0")
                        .Replace("m_SupportsHDR: 1", "m_SupportsHDR: 0");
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
