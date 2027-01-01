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
            EnsureStandaloneOsxTarget();
            UrpMetalOptimizer.OptimizeUrpAssetsForMetal();
            AddressablesCatalogSetup.BuildAddressablesContent(cleanFirst: false);
            RebuildPlayerOnly();
        }

        private static void EnsureStandaloneOsxTarget()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneOSX)
            {
                Debug.Log("[MacBuildPipeline] Switching active build target to StandaloneOSX...");
                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneOSX))
                {
                    throw new Exception("[MacBuildPipeline] Failed to switch active build target to StandaloneOSX.");
                }
            }
        }

        [MenuItem("LDOE/Build/macOS: Fast Player Only (Reuse Addressables)")]
        public static void RebuildPlayerOnly()
        {
            EnsureStandaloneOsxTarget();
            UrpMetalOptimizer.OptimizeUrpAssetsForMetal();
            PlayerSettings.productName = "Last Day on Earth";
            EditorUserBuildSettings.SetPlatformSettings("OSXUniversal", "Architecture", "ARM64");

            string outPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", BuildOutputPath));
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));

            // Remove stale hash-named Addressables bundles inside previous .app so bundle pruning shrinks the .app cleanly
            string appAaDir = Path.Combine(outPath, "Contents", "Resources", "Data", "StreamingAssets", "aa");
            if (Directory.Exists(appAaDir))
            {
                try { Directory.Delete(appAaDir, recursive: true); } catch { }
            }

            bool isDev = string.Equals(Environment.GetEnvironmentVariable("LDOE_DEV_BUILD"), "1", StringComparison.Ordinal);
            bool scriptsOnly = string.Equals(Environment.GetEnvironmentVariable("LDOE_SCRIPTS_ONLY"), "1", StringComparison.Ordinal)
                && Directory.Exists(outPath);
            BuildOptions opts = BuildOptions.None;
            if (isDev) opts |= BuildOptions.Development;
            if (scriptsOnly) opts |= BuildOptions.BuildScriptsOnly;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Start.unity" },
                locationPathName = outPath,
                target = BuildTarget.StandaloneOSX,
                options = opts,
                extraScriptingDefines = isDev ? new[] { "LDOE_DEV" } : Array.Empty<string>(),
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"[MacBuildPipeline] macOS build failed: {report.summary.result}, errors={report.summary.totalErrors}");
            }

            // Copy optional standalone Mono Harmony DLLs post-build (bypasses BurstAotCompiler metadata hash bug)
            CopyOptionalHarmonyPlugins(outPath);

            Debug.Log($"[MacBuildPipeline] SUCCESS ({(isDev ? "DEV" : "RELEASE")}): {outPath} ({report.summary.totalSize / (1024 * 1024)} MB, {report.summary.totalTime.TotalSeconds:F1}s)");
        }

        private static void CopyOptionalHarmonyPlugins(string appPath)
        {
            string srcDir = Path.Combine(Application.dataPath, "Plugins", "Harmony");
            string dstDir = Path.Combine(appPath, "Contents", "Resources", "Data", "Managed");
            if (!Directory.Exists(srcDir) || !Directory.Exists(dstDir)) return;
            foreach (string fn in new[] { "0Harmony.dll", "LdoeHarmony.dll", "LdoeHarmony.pdb" })
            {
                string src = Path.Combine(srcDir, fn);
                if (File.Exists(src))
                {
                    File.Copy(src, Path.Combine(dstDir, fn), overwrite: true);
                }
            }
        }

        [MenuItem("LDOE/Build/macOS: Fix SDF Atlases + Rebuild")]
        public static void FixSdfFontAtlasesAndRebuild()
        {
            UrpMetalOptimizer.EnsureSdfFontAtlasesAlpha8Standalone();
            RebuildAddressablesAndPlayer();
        }
    }
}
