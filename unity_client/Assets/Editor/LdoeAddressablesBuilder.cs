using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.AddressableAssets.ResourceLocators;

public static class LdoeAddressablesBuilder
{
    private const string ApkCatalogBinPath = "/tmp/apk_catalog.bin";
    private const string ExtractedCatalogTxtPath = "/tmp/apk_catalog.extracted.txt";
    private const string BuildOutputPath = "../builds/LDOE_Playable.app";

    [MenuItem("LDOE/1. Setup Authentic Addressables From APK Catalog")]
    public static void SetupAddressables()
    {
        if (!File.Exists(ApkCatalogBinPath))
        {
            throw new FileNotFoundException("Missing extracted APK catalog.bin at " + ApkCatalogBinPath);
        }

        Debug.Log("[LdoeAddressablesBuilder] Extracting binary catalog...");
        ContentCatalogData.ExtractBinaryCatalog(ApkCatalogBinPath, ExtractedCatalogTxtPath);

        Dictionary<string, string> pkToInternalId = new Dictionary<string, string>(StringComparer.Ordinal);
        Dictionary<string, HashSet<string>> pkToLabels = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);

        string currentPk = null;
        foreach (string rawLine in File.ReadLines(ExtractedCatalogTxtPath))
        {
            if (string.IsNullOrEmpty(rawLine))
            {
                continue;
            }

            if (rawLine[0] != '\t')
            {
                int arrowIdx = rawLine.IndexOf(" -> ", StringComparison.Ordinal);
                if (arrowIdx > 0)
                {
                    string alias = rawLine.Substring(0, arrowIdx);
                    string targetPk = rawLine.Substring(arrowIdx + 4);
                    if (!pkToLabels.TryGetValue(targetPk, out HashSet<string> set))
                    {
                        set = new HashSet<string>(StringComparer.Ordinal);
                        pkToLabels[targetPk] = set;
                    }
                    set.Add(alias);
                    currentPk = null;
                }
                else
                {
                    currentPk = rawLine;
                }
            }
            else if (currentPk != null && rawLine.StartsWith("\tInternalId: ", StringComparison.Ordinal))
            {
                string internalId = rawLine.Substring("\tInternalId: ".Length).Trim();
                if (internalId.StartsWith("Assets/", StringComparison.Ordinal))
                {
                    if (!pkToInternalId.ContainsKey(currentPk))
                    {
                        pkToInternalId[currentPk] = internalId;
                    }
                }
            }
        }

        Debug.Log($"[LdoeAddressablesBuilder] Parsed {pkToInternalId.Count} primary keys and {pkToLabels.Count} alias groups from APK catalog.");

        AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            settings = AddressableAssetSettings.Create(
                AddressableAssetSettingsDefaultObject.kDefaultConfigFolder,
                AddressableAssetSettingsDefaultObject.kDefaultConfigAssetName,
                true,
                true);
            AddressableAssetSettingsDefaultObject.Settings = settings;
        }

        settings.BuildAddressablesWithPlayerBuild = AddressableAssetSettings.PlayerBuildOption.DoNotBuildWithPlayer;

        Dictionary<string, AddressableAssetGroup> groups = new Dictionary<string, AddressableAssetGroup>(StringComparer.Ordinal);
        AddressableAssetGroup GetOrCreateGroup(string groupName, BundledAssetGroupSchema.BundlePackingMode packingMode = BundledAssetGroupSchema.BundlePackingMode.PackTogether)
        {
            if (groups.TryGetValue(groupName, out AddressableAssetGroup existing))
            {
                return existing;
            }

            AddressableAssetGroup grp = settings.FindGroup(groupName);
            if (grp == null)
            {
                grp = settings.CreateGroup(groupName, false, false, true, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
            }
            BundledAssetGroupSchema schema = grp.GetSchema<BundledAssetGroupSchema>();
            if (schema == null)
            {
                schema = grp.AddSchema<BundledAssetGroupSchema>();
            }
            schema.Compression = BundledAssetGroupSchema.BundleCompressionMode.LZ4;
            schema.BundleMode = packingMode;
            schema.BuildPath.SetVariableByName(settings, AddressableAssetSettings.kLocalBuildPath);
            schema.LoadPath.SetVariableByName(settings, AddressableAssetSettings.kLocalLoadPath);
            groups[groupName] = grp;
            return grp;
        }

        int registered = 0;
        int missing = 0;
        HashSet<string> assignedGuids = new HashSet<string>(StringComparer.Ordinal);

        foreach (KeyValuePair<string, string> kv in pkToInternalId)
        {
            string pk = kv.Key;
            string assetPath = kv.Value;
            if (assetPath.EndsWith(".spriteatlasv2", StringComparison.OrdinalIgnoreCase) ||
                assetPath.EndsWith(".spriteatlas", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            string guid = AssetDatabase.AssetPathToGUID(assetPath);
            if (string.IsNullOrEmpty(guid) &&
                (assetPath.EndsWith(".uxml", StringComparison.OrdinalIgnoreCase) ||
                 assetPath.EndsWith(".uss", StringComparison.OrdinalIgnoreCase)))
            {
                string altPath = Path.ChangeExtension(assetPath, ".asset");
                guid = AssetDatabase.AssetPathToGUID(altPath);
                if (!string.IsNullOrEmpty(guid))
                {
                    assetPath = altPath;
                }
            }
            if (string.IsNullOrEmpty(guid))
            {
                missing++;
                continue;
            }
            if (!assignedGuids.Add(guid))
            {
                continue;
            }

            string groupName = PickGroupName(assetPath, pk);
            BundledAssetGroupSchema.BundlePackingMode packMode =
                groupName == "LdoeScenes"
                    ? BundledAssetGroupSchema.BundlePackingMode.PackSeparately
                    : BundledAssetGroupSchema.BundlePackingMode.PackTogether;
            AddressableAssetGroup grp = GetOrCreateGroup(groupName, packMode);
            AddressableAssetEntry entry = settings.CreateOrMoveEntry(guid, grp, false, false);
            entry.SetAddress(pk, false);

            if (pkToLabels.TryGetValue(pk, out HashSet<string> aliases))
            {
                foreach (string alias in aliases)
                {
                    if (string.IsNullOrEmpty(alias) || alias.Length == 32 && Regex.IsMatch(alias, "^[0-9a-f]{32}$"))
                    {
                        continue;
                    }
                    if (!alias.StartsWith("Assets/", StringComparison.Ordinal))
                    {
                        entry.SetLabel(alias, true, true, false);
                    }
                }
            }

            registered++;
        }

        int spritesTagged = RegisterRippedAtlasSprites(settings, GetOrCreateGroup, assignedGuids);
        EnsureCoreSceneAddresses(settings, GetOrCreateGroup);
        ConfigureBuildSettingsScenes();

        settings.SetDirty(AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
        AssetDatabase.SaveAssets();
        Debug.Log($"[LdoeAddressablesBuilder] DONE: registered={registered}, missing={missing}, atlasSpritesTagged={spritesTagged}");
    }

    private static string PickGroupName(string assetPath, string pk)
    {
        if (assetPath.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
        {
            return "LdoeScenes";
        }
        if (assetPath.IndexOf("/Locations/", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            string sub = ExtractSubfolderAfter(assetPath, "/Locations/");
            return string.IsNullOrEmpty(sub) ? "LdoeLocations" : "LdoeLocations_" + sub;
        }
        if (assetPath.IndexOf("/Content/", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            string sub = ExtractSubfolderAfter(assetPath, "/Content/");
            return string.IsNullOrEmpty(sub) ? "LdoeContent" : "LdoeContent_" + sub;
        }
        if (assetPath.IndexOf("/Ui/", StringComparison.OrdinalIgnoreCase) >= 0 ||
            assetPath.IndexOf("/Atlases/", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return "LdoeUi";
        }
        if (assetPath.IndexOf("/Audio/", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return "LdoeAudio";
        }
        if (assetPath.IndexOf("/Characters/", StringComparison.OrdinalIgnoreCase) >= 0 ||
            assetPath.IndexOf("/SurvivorGenerator/", StringComparison.OrdinalIgnoreCase) >= 0 ||
            assetPath.IndexOf("/DogGenerator/", StringComparison.OrdinalIgnoreCase) >= 0 ||
            assetPath.IndexOf("/CatGenerator/", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return "LdoeCharacters";
        }
        if (assetPath.IndexOf("/ScriptableObjects/", StringComparison.OrdinalIgnoreCase) >= 0 ||
            assetPath.IndexOf("/OtherAssets/", StringComparison.OrdinalIgnoreCase) >= 0 ||
            assetPath.IndexOf("/OtherPrefabs/", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return "LdoeCore";
        }
        return "LdoeContent";
    }

    private static string ExtractSubfolderAfter(string assetPath, string marker)
    {
        int idx = assetPath.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
        if (idx < 0)
        {
            return null;
        }
        int start = idx + marker.Length;
        int slash = assetPath.IndexOf('/', start);
        if (slash <= start)
        {
            return null;
        }
        return assetPath.Substring(start, slash - start);
    }

    private static int RegisterRippedAtlasSprites(
        AddressableAssetSettings settings,
        Func<string, BundledAssetGroupSchema.BundlePackingMode, AddressableAssetGroup> getOrCreateGroup,
        HashSet<string> assignedGuids)
    {
        Dictionary<string, string> texGuidToAtlas = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        string texDir = Path.Combine(Application.dataPath, "Texture2D");
        if (Directory.Exists(texDir))
        {
            foreach (string metaFile in Directory.GetFiles(texDir, "sactx-*.png.meta"))
            {
                string bn = Path.GetFileName(metaFile);
                Match mAtlas = Regex.Match(bn, @"ASTC \dx\d-([^-]+)-");
                if (!mAtlas.Success)
                {
                    continue;
                }
                string atlasLabel = mAtlas.Groups[1].Value;
                Match mGuid = Regex.Match(File.ReadAllText(metaFile), @"guid:\s*([0-9a-f]+)");
                if (mGuid.Success)
                {
                    texGuidToAtlas[mGuid.Groups[1].Value] = atlasLabel;
                }
            }
        }

        string spriteDir = Path.Combine(Application.dataPath, "Sprite");
        if (!Directory.Exists(spriteDir))
        {
            return 0;
        }

        Regex texRefRegex = new Regex(@"texture:\s*\{fileID:\s*\d+,\s*guid:\s*([0-9a-f]+)", RegexOptions.Compiled);
        int count = 0;
        foreach (string spriteFile in Directory.GetFiles(spriteDir, "*.asset"))
        {
            string txt = File.ReadAllText(spriteFile);
            Match m = texRefRegex.Match(txt);
            if (!m.Success || !texGuidToAtlas.TryGetValue(m.Groups[1].Value, out string atlasLabel))
            {
                continue;
            }

            string assetPath = "Assets/Sprite/" + Path.GetFileName(spriteFile);
            string guid = AssetDatabase.AssetPathToGUID(assetPath);
            if (string.IsNullOrEmpty(guid))
            {
                continue;
            }

            AddressableAssetGroup grp = getOrCreateGroup("LdoeSprites_" + atlasLabel, BundledAssetGroupSchema.BundlePackingMode.PackTogether);
            AddressableAssetEntry entry = settings.CreateOrMoveEntry(guid, grp, false, false);
            if (assignedGuids.Add(guid))
            {
                entry.SetAddress(atlasLabel + "/" + Path.GetFileNameWithoutExtension(spriteFile), false);
            }
            entry.SetLabel(atlasLabel, true, true, false);
            count++;
        }

        return count;
    }

    private static void EnsureCoreSceneAddresses(
        AddressableAssetSettings settings,
        Func<string, BundledAssetGroupSchema.BundlePackingMode, AddressableAssetGroup> getOrCreateGroup)
    {
        (string address, string path)[] coreScenes =
        {
            ("Start", "Assets/Scenes/Start.unity"),
            ("KefirLogo", "Assets/Scenes/KefirLogo.unity"),
            ("Battle", "Assets/Scenes/Battle.unity"),
            ("scene_GlobalMap", "Assets/Scenes/GlobalMap.unity"),
            ("BunkerLobby", "Assets/Scenes/BunkerLobby.unity"),
            ("BunkerLevel0", "Assets/Scenes/BunkerLevel0.unity"),
            ("BunkerLevel1", "Assets/Scenes/BunkerLevel1.unity"),
            ("BunkerLevel2", "Assets/Scenes/BunkerLevel2.unity"),
            ("BunkerBattle", "Assets/Scenes/BunkerBattle.unity"),
            ("DialogsSubScene", "Assets/Scenes/DialogsSubScene.unity"),
            ("Inventory", "Assets/Scenes/Inventory.unity"),
            ("Shop", "Assets/Scenes/Shop.unity"),
            ("Empty", "Assets/Scenes/Empty.unity"),
            ("clean_scene", "Assets/TestMemory/clean_scene.unity"),
        };

        AddressableAssetGroup grp = getOrCreateGroup("LdoeScenes", BundledAssetGroupSchema.BundlePackingMode.PackSeparately);
        foreach ((string address, string path) in coreScenes)
        {
            string guid = AssetDatabase.AssetPathToGUID(path);
            if (string.IsNullOrEmpty(guid))
            {
                continue;
            }
            AddressableAssetEntry entry = settings.CreateOrMoveEntry(guid, grp, false, false);
            entry.SetAddress(address, false);
        }
    }

    private static void ConfigureBuildSettingsScenes()
    {
        string[] scenePaths =
        {
            "Assets/Scenes/Start.unity",
            "Assets/Scenes/KefirLogo.unity",
            "Assets/Scenes/Battle.unity",
            "Assets/Scenes/GlobalMap.unity",
            "Assets/Scenes/BunkerLobby.unity",
            "Assets/Scenes/BunkerLevel0.unity",
            "Assets/Scenes/BunkerLevel1.unity",
            "Assets/Scenes/BunkerLevel2.unity",
            "Assets/Scenes/BunkerBattle.unity",
            "Assets/Scenes/DialogsSubScene.unity",
            "Assets/Scenes/Inventory.unity",
            "Assets/Scenes/Shop.unity",
            "Assets/Scenes/Empty.unity",
            "Assets/TestMemory/clean_scene.unity"
        };

        List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>();
        foreach (string path in scenePaths)
        {
            if (File.Exists(Path.Combine(Application.dataPath, "..", path)))
            {
                list.Add(new EditorBuildSettingsScene(path, true));
            }
        }
        EditorBuildSettings.scenes = list.ToArray();
        Debug.Log($"[LdoeAddressablesBuilder] Configured {list.Count} EditorBuildSettings scenes (scene 0 = {list[0].path}).");
    }

    [MenuItem("LDOE/2. Build Addressables Content (macOS)")]
    public static void BuildAddressablesContent()
    {
        AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            SetupAddressables();
            settings = AddressableAssetSettingsDefaultObject.Settings;
        }

        AddressableAssetSettings.CleanPlayerContent(settings.ActivePlayerDataBuilder);
        AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult result);
        if (!string.IsNullOrEmpty(result.Error))
        {
            throw new Exception("[LdoeAddressablesBuilder] Addressables build failed: " + result.Error);
        }
        Debug.Log($"[LdoeAddressablesBuilder] Addressables built cleanly in {result.Duration:F1}s -> {result.OutputPath}");
    }

    [MenuItem("LDOE/3. Build Playable macOS ARM64 Metal App")]
    public static void BuildMacOSPlayableApp()
    {
        SetupAddressables();
        BuildAddressablesContent();
        RebuildMacOSPlayerOnly();
    }

    [MenuItem("LDOE/4. Fast Rebuild macOS Player (Reuse Built Addressables)")]
    public static void RebuildMacOSPlayerOnly()
    {
        OptimizeUrpAssetsForMetal();
        PlayerSettings.productName = "Last Day on Earth";
        EditorUserBuildSettings.SetPlatformSettings("OSXUniversal", "Architecture", "ARM64");

        string outPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", BuildOutputPath));
        Directory.CreateDirectory(Path.GetDirectoryName(outPath));

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Start.unity" },
            locationPathName = outPath,
            target = BuildTarget.StandaloneOSX,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new Exception($"[LdoeAddressablesBuilder] macOS Player build failed: {report.summary.result}, errors={report.summary.totalErrors}");
        }

        Debug.Log($"[LdoeAddressablesBuilder] SUCCESS! Built macOS ARM64 Metal app at {outPath} ({report.summary.totalSize / (1024 * 1024)} MB, {report.summary.totalTime.TotalSeconds:F1}s)");
    }

    [MenuItem("LDOE/5. Fix SDF Font Atlases (Alpha8) + Rebuild Addressables + Player")]
    public static void FixSdfFontAtlasesAndRebuild()
    {
        string[] atlasPaths =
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

        foreach (string path in atlasPaths)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                Debug.LogWarning("[LdoeAddressablesBuilder] Missing SDF atlas importer: " + path);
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
                throw new Exception($"[LdoeAddressablesBuilder] Expected Alpha8 after reimport for {path}, got {(tex != null ? tex.format.ToString() : "null")}");
            }
            Debug.Log($"[LdoeAddressablesBuilder] Reimported SDF atlas as Alpha8: {path} ({tex.width}x{tex.height}, format={tex.format})");
        }

        AssetDatabase.SaveAssets();

        AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            SetupAddressables();
            settings = AddressableAssetSettingsDefaultObject.Settings;
        }

        AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult result);
        if (!string.IsNullOrEmpty(result.Error))
        {
            throw new Exception("[LdoeAddressablesBuilder] Addressables incremental build failed: " + result.Error);
        }
        Debug.Log($"[LdoeAddressablesBuilder] Addressables rebuilt in {result.Duration:F1}s -> {result.OutputPath}");

        RebuildMacOSPlayerOnly();
    }

    [MenuItem("LDOE/6. Incremental Rebuild Addressables + Player")]
    public static void RebuildAddressablesAndPlayer()
    {
        AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            SetupAddressables();
            settings = AddressableAssetSettingsDefaultObject.Settings;
        }

        AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult result);
        if (!string.IsNullOrEmpty(result.Error))
        {
            throw new Exception("[LdoeAddressablesBuilder] Addressables incremental build failed: " + result.Error);
        }
        Debug.Log($"[LdoeAddressablesBuilder] Addressables rebuilt in {result.Duration:F1}s -> {result.OutputPath}");

        RebuildMacOSPlayerOnly();
    }

    [MenuItem("LDOE/7. Build iOS Addressables + Export Xcode Project")]
    public static void BuildiOSXcodeProject()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS)
        {
            Debug.Log("[LdoeAddressablesBuilder] Switching active build target to iOS...");
            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS))
            {
                throw new Exception("[LdoeAddressablesBuilder] Failed to switch active build target to iOS. Is iOS Build Support installed?");
            }
        }

        EnsureSdfFontAtlasesAlpha8ForIOS();
        ConfigureiOSPlayerSettings();

        AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            SetupAddressables();
            settings = AddressableAssetSettingsDefaultObject.Settings;
        }
        settings.BuildAddressablesWithPlayerBuild = AddressableAssetSettings.PlayerBuildOption.DoNotBuildWithPlayer;

        AddressableAssetSettings.CleanPlayerContent(settings.ActivePlayerDataBuilder);
        AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult addrResult);
        if (!string.IsNullOrEmpty(addrResult.Error))
        {
            throw new Exception("[LdoeAddressablesBuilder] iOS Addressables build failed: " + addrResult.Error);
        }
        Debug.Log($"[LdoeAddressablesBuilder] iOS Addressables built in {addrResult.Duration:F1}s -> {addrResult.OutputPath}");

        ExportiOSXcodeProjectOnly();
    }

    [MenuItem("LDOE/7b. Incremental Rebuild iOS Addressables + Export Xcode Project")]
    public static void BuildiOSAddressablesIncrementalAndExport()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS)
        {
            Debug.Log("[LdoeAddressablesBuilder] Switching active build target to iOS...");
            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS))
            {
                throw new Exception("[LdoeAddressablesBuilder] Failed to switch active build target to iOS.");
            }
        }

        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        EnsureSdfFontAtlasesAlpha8ForIOS();
        ConfigureiOSPlayerSettings();

        AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            SetupAddressables();
            settings = AddressableAssetSettingsDefaultObject.Settings;
        }
        settings.BuildAddressablesWithPlayerBuild = AddressableAssetSettings.PlayerBuildOption.DoNotBuildWithPlayer;

        AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult addrResult);
        if (!string.IsNullOrEmpty(addrResult.Error))
        {
            throw new Exception("[LdoeAddressablesBuilder] iOS Addressables incremental build failed: " + addrResult.Error);
        }
        Debug.Log($"[LdoeAddressablesBuilder] iOS Addressables incrementally rebuilt in {addrResult.Duration:F1}s -> {addrResult.OutputPath}");

        ExportiOSXcodeProjectOnly();
    }

    [MenuItem("LDOE/8. Fast Export iOS Xcode Project (Reuse iOS Addressables)")]
    public static void ExportiOSXcodeProjectOnly()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.iOS)
        {
            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.iOS, BuildTarget.iOS))
            {
                throw new Exception("[LdoeAddressablesBuilder] Failed to switch active build target to iOS.");
            }
        }

        ConfigureiOSPlayerSettings();

        string outPath = Environment.GetEnvironmentVariable("LDOE_IOS_XCODE_OUT");
        if (string.IsNullOrEmpty(outPath))
        {
            outPath = "/tmp/ldoe_ios_xcode";
        }
        Directory.CreateDirectory(Path.GetDirectoryName(outPath));

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/Start.unity" },
            locationPathName = outPath,
            target = BuildTarget.iOS,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new Exception($"[LdoeAddressablesBuilder] iOS Xcode export failed: {report.summary.result}, errors={report.summary.totalErrors}");
        }

        Debug.Log($"[LdoeAddressablesBuilder] SUCCESS! Exported iOS Xcode project at {outPath} ({report.summary.totalSize / (1024 * 1024)} MB, {report.summary.totalTime.TotalSeconds:F1}s)");
    }

    private static void ConfigureiOSPlayerSettings()
    {
        OptimizeUrpAssetsForMetal();
        PlayerSettings.productName = "Last Day on Earth";
        PlayerSettings.companyName = "Illaitar";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.illaitar.ldoe");
        PlayerSettings.bundleVersion = "1.55.2";

        string buildNum = Environment.GetEnvironmentVariable("LDOE_IOS_BUILD_NUMBER");
        PlayerSettings.iOS.buildNumber = string.IsNullOrEmpty(buildNum) ? "1" : buildNum;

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

    [MenuItem("LDOE/9. Optimize URP Assets for Apple Metal")]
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

    private static void EnsureSdfFontAtlasesAlpha8ForIOS()
    {
        string[] atlasPaths =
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

        bool anyChanged = false;
        foreach (string path in atlasPaths)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;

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
                Debug.Log($"[LdoeAddressablesBuilder] Set iPhone Alpha8 on SDF atlas: {path}");
            }
        }
        if (anyChanged)
        {
            AssetDatabase.SaveAssets();
        }
    }
}
