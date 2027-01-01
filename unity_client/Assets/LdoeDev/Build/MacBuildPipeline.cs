using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Ldoe.Dev.Build
{
    public static class MacBuildPipeline
    {
        private const string BuildOutputPath = "../builds/LDOE_Playable.app";

        [MenuItem("LDOE/Build/macOS: Full (Addressables + Player)")]
        public static void BuildFullApp()
        {
            AddressablesCatalogSetup.SetupAddressables();
            AddressablesCatalogSetup.BuildAddressablesContent(cleanFirst: true);
            RebuildPlayerOnly();
        }

        [MenuItem("LDOE/Build/macOS: Incremental Addressables + Player")]
        public static void RebuildAddressablesAndPlayer()
        {
            AddressablesCatalogSetup.BuildAddressablesContent(cleanFirst: false);
            RebuildPlayerOnly();
        }

        [MenuItem("LDOE/Build/macOS: Fast Player Only (Reuse Addressables)")]
        public static void RebuildPlayerOnly()
        {
            UrpMetalOptimizer.OptimizeUrpAssetsForMetal();
            PlayerSettings.productName = "Last Day on Earth";
            EditorUserBuildSettings.SetPlatformSettings("OSXUniversal", "Architecture", "ARM64");

            string outPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", BuildOutputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));

            bool isDev = string.Equals(Environment.GetEnvironmentVariable("LDOE_DEV_BUILD"), "1", StringComparison.Ordinal);
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Start.unity" },
                locationPathName = outPath,
                target = BuildTarget.StandaloneOSX,
                options = isDev ? BuildOptions.Development : BuildOptions.None,
                extraScriptingDefines = isDev ? new[] { "LDOE_DEV" } : Array.Empty<string>(),
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"[MacBuildPipeline] macOS build failed: {report.summary.result}, errors={report.summary.totalErrors}");
            }

            Debug.Log($"[MacBuildPipeline] SUCCESS ({(isDev ? "DEV" : "RELEASE")}): {outPath} ({report.summary.totalSize / (1024 * 1024)} MB, {report.summary.totalTime.TotalSeconds:F1}s)");
        }

        [MenuItem("LDOE/Build/macOS: Fix SDF Atlases + Rebuild")]
        public static void FixSdfFontAtlasesAndRebuild()
        {
            UrpMetalOptimizer.EnsureSdfFontAtlasesAlpha8Standalone();
            RebuildAddressablesAndPlayer();
        }
    }
}
