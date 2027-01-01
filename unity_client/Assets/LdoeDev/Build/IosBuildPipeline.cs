using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Ldoe.Dev.Build
{
    public static class IosBuildPipeline
    {
        [MenuItem("LDOE/Build/iOS: Clean Addressables + Export Xcode")]
        public static void BuildAddressablesAndExportXcode()
        {
            SwitchToIosTarget();
            UrpMetalOptimizer.EnsureSdfFontAtlasesAlpha8ForIOS();
            ConfigureIosPlayerSettings();
            AddressablesCatalogSetup.BuildAddressablesContent(cleanFirst: true);
            ExportXcodeProjectOnly();
        }

        [MenuItem("LDOE/Build/iOS: Incremental Addressables + Export Xcode")]
        public static void BuildAddressablesIncrementalAndExportXcode()
        {
            SwitchToIosTarget();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            UrpMetalOptimizer.EnsureSdfFontAtlasesAlpha8ForIOS();
            ConfigureIosPlayerSettings();
            AddressablesCatalogSetup.BuildAddressablesContent(cleanFirst: false);
            ExportXcodeProjectOnly();
        }

        [MenuItem("LDOE/Build/iOS: Fast Export Xcode Only (Reuse Addressables)")]
        public static void ExportXcodeProjectOnly()
        {
            SwitchToIosTarget();
            ConfigureIosPlayerSettings();

            string outPath = Environment.GetEnvironmentVariable("LDOE_IOS_XCODE_OUT");
            if (string.IsNullOrWhiteSpace(outPath))
            {
                outPath = "/tmp/ldoe_ios_xcode";
            }
            Directory.CreateDirectory(Path.GetDirectoryName(outPath));

            bool isDev = string.Equals(Environment.GetEnvironmentVariable("LDOE_DEV_BUILD"), "1", StringComparison.Ordinal);
            bool cleanExport = string.Equals(Environment.GetEnvironmentVariable("LDOE_IOS_CLEAN"), "1", StringComparison.Ordinal);
            bool scriptsOnly = string.Equals(Environment.GetEnvironmentVariable("LDOE_SCRIPTS_ONLY"), "1", StringComparison.Ordinal);
            bool canAppend = !cleanExport && Directory.Exists(Path.Combine(outPath, "Unity-iPhone.xcodeproj"));

            PlayerSettings.SetIl2CppCompilerConfiguration(
                NamedBuildTarget.iOS,
                isDev ? Il2CppCompilerConfiguration.Debug : Il2CppCompilerConfiguration.Release);

            BuildOptions opts = BuildOptions.None;
            if (isDev) opts |= BuildOptions.Development;
            if (canAppend) opts |= BuildOptions.AcceptExternalModificationsToPlayer;
            if (scriptsOnly && canAppend) opts |= BuildOptions.BuildScriptsOnly;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Start.unity" },
                locationPathName = outPath,
                target = BuildTarget.iOS,
                options = opts,
                extraScriptingDefines = isDev ? new[] { "LDOE_DEV" } : Array.Empty<string>(),
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"[IosBuildPipeline] iOS Xcode export failed: {report.summary.result}, errors={report.summary.totalErrors}");
            }

            Debug.Log($"[IosBuildPipeline] SUCCESS ({(isDev ? "DEV" : "RELEASE")}): {outPath} ({report.summary.totalSize / (1024 * 1024)} MB, {report.summary.totalTime.TotalSeconds:F1}s)");
        }

        private static void SwitchToIosTarget()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS)
            {
                Debug.Log("[IosBuildPipeline] Switching active build target to iOS...");
                if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS))
                {
                    throw new Exception("[IosBuildPipeline] Failed to switch active build target to iOS. Is iOS Build Support installed?");
                }
            }
        }

        private static void ConfigureIosPlayerSettings()
        {
            UrpMetalOptimizer.OptimizeUrpAssetsForMetal();
            PlayerSettings.productName = "Last Day on Earth";
            PlayerSettings.companyName = "Illaitar";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.illaitar.ldoe");
            PlayerSettings.bundleVersion = "1.55.2";

            // Keep ProjectSettings.asset clean; phone-install-ios.sh patches CFBundleVersion in exported Info.plist.
            if (string.IsNullOrEmpty(PlayerSettings.iOS.buildNumber))
            {
                PlayerSettings.iOS.buildNumber = "1";
            }

            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.iOS, ManagedStrippingLevel.Minimal);
            PlayerSettings.SetArchitecture(NamedBuildTarget.iOS, 1);
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.iOS, true);

            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;
            PlayerSettings.iOS.appleDeveloperTeamID = "736N9CRYS5";
            PlayerSettings.iOS.deferSystemGesturesMode = UnityEngine.iOS.SystemGestureDeferMode.All;
            PlayerSettings.iOS.hideHomeButton = false;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;

            Texture2D iconTex = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Texture2D/AppIcon_LDOE.png");
            if (iconTex != null)
            {
                PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { iconTex }, IconKind.Any);
            }
        }
    }
}
