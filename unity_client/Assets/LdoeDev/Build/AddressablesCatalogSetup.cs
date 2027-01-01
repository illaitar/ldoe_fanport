using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;
using UnityEngine.AddressableAssets.ResourceLocators;

namespace Ldoe.Dev.Build
{
    public static class AddressablesCatalogSetup
    {
        private const string DefaultApkCatalogBinPath = "/tmp/apk_catalog.bin";
        private const string DefaultExtractedCatalogTxtPath = "/tmp/apk_catalog.extracted.txt";

        private static readonly (string Address, string Path)[] CoreScenes =
        {
            ("Start", "Assets/Scenes/Start.unity"),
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

        [MenuItem("LDOE/Build/1. Setup Addressables From APK Catalog")]
        public static void SetupAddressables()
        {
            string apkCatalogBinPath = Environment.GetEnvironmentVariable("LDOE_APK_CATALOG_BIN");
            if (string.IsNullOrWhiteSpace(apkCatalogBinPath))
            {
                apkCatalogBinPath = DefaultApkCatalogBinPath;
            }
            string extractedCatalogTxtPath = Environment.GetEnvironmentVariable("LDOE_APK_CATALOG_TXT");
            if (string.IsNullOrWhiteSpace(extractedCatalogTxtPath))
            {
                extractedCatalogTxtPath = DefaultExtractedCatalogTxtPath;
            }

            if (!File.Exists(apkCatalogBinPath))
            {
                throw new FileNotFoundException("Missing extracted APK catalog.bin at " + apkCatalogBinPath);
            }

            Debug.Log("[AddressablesCatalogSetup] Extracting binary catalog...");
            ContentCatalogData.ExtractBinaryCatalog(apkCatalogBinPath, extractedCatalogTxtPath);

            Dictionary<string, string> pkToInternalId = new Dictionary<string, string>(StringComparer.Ordinal);
            Dictionary<string, HashSet<string>> pkToLabels = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);

            string currentPk = null;
            foreach (string rawLine in File.ReadLines(extractedCatalogTxtPath))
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
                    if (internalId.StartsWith("Assets/", StringComparison.Ordinal) && !pkToInternalId.ContainsKey(currentPk))
                    {
                        pkToInternalId[currentPk] = internalId;
                    }
                }
            }

            Debug.Log($"[AddressablesCatalogSetup] Parsed {pkToInternalId.Count} primary keys and {pkToLabels.Count} alias groups.");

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
                BundledAssetGroupSchema schema = grp.GetSchema<BundledAssetGroupSchema>() ?? grp.AddSchema<BundledAssetGroupSchema>();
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

                string groupName = PickGroupName(assetPath);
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
                        if (string.IsNullOrEmpty(alias) || (alias.Length == 32 && Regex.IsMatch(alias, "^[0-9a-f]{32}$")))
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
            Debug.Log($"[AddressablesCatalogSetup] DONE: registered={registered}, missing={missing}, atlasSpritesTagged={spritesTagged}");
        }

        public static AddressableAssetSettings EnsureSettings()
        {
            AddressableAssetSettings settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                SetupAddressables();
                settings = AddressableAssetSettingsDefaultObject.Settings;
            }
            return settings;
        }

        public static void BuildAddressablesContent(bool cleanFirst)
        {
            AddressableAssetSettings settings = EnsureSettings();
            EnsureRippedAtlasSpritesRegistered(settings);
            settings.BuildAddressablesWithPlayerBuild = AddressableAssetSettings.PlayerBuildOption.DoNotBuildWithPlayer;
            if (cleanFirst)
            {
                AddressableAssetSettings.CleanPlayerContent(settings.ActivePlayerDataBuilder);
            }
            AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult result);
            if (!string.IsNullOrEmpty(result.Error))
            {
                throw new Exception("[AddressablesCatalogSetup] Addressables build failed: " + result.Error);
            }
            Debug.Log($"[AddressablesCatalogSetup] Addressables built in {result.Duration:F1}s -> {result.OutputPath}");
        }

        [MenuItem("LDOE/Build/Register Missing Atlas Sprites")]
        public static void RegisterMissingAtlasSpritesMenu()
        {
            AddressableAssetSettings settings = EnsureSettings();
            int added = EnsureRippedAtlasSpritesRegistered(settings);
            Debug.Log($"[AddressablesCatalogSetup] RegisterMissingAtlasSprites: added={added}");
        }

        public static int EnsureRippedAtlasSpritesRegistered(AddressableAssetSettings settings)
        {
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
                BundledAssetGroupSchema schema = grp.GetSchema<BundledAssetGroupSchema>() ?? grp.AddSchema<BundledAssetGroupSchema>();
                schema.Compression = BundledAssetGroupSchema.BundleCompressionMode.LZ4;
                schema.BundleMode = packingMode;
                schema.BuildPath.SetVariableByName(settings, AddressableAssetSettings.kLocalBuildPath);
                schema.LoadPath.SetVariableByName(settings, AddressableAssetSettings.kLocalLoadPath);
                groups[groupName] = grp;
                return grp;
            }

            HashSet<string> existingGuids = new HashSet<string>(StringComparer.Ordinal);
            foreach (AddressableAssetGroup grp in settings.groups)
            {
                if (grp == null) continue;
                foreach (AddressableAssetEntry entry in grp.entries)
                {
                    if (entry != null && !string.IsNullOrEmpty(entry.guid))
                    {
                        existingGuids.Add(entry.guid);
                    }
                }
            }

            int added = RegisterRippedAtlasSprites(settings, GetOrCreateGroup, existingGuids, onlyMissing: true);
            if (added > 0)
            {
                settings.SetDirty(AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
                AssetDatabase.SaveAssets();
                Debug.Log($"[AddressablesCatalogSetup] Registered {added} previously missing atlas sprites.");
            }
            return added;
        }

        private static string PickGroupName(string assetPath)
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
            return slash <= start ? null : assetPath.Substring(start, slash - start);
        }

        private static int RegisterRippedAtlasSprites(
            AddressableAssetSettings settings,
            Func<string, BundledAssetGroupSchema.BundlePackingMode, AddressableAssetGroup> getOrCreateGroup,
            HashSet<string> assignedGuids,
            bool onlyMissing = false)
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

            List<string> candidateFiles = new List<string>();
            string spriteDir = Path.Combine(Application.dataPath, "Sprite");
            if (Directory.Exists(spriteDir))
            {
                candidateFiles.AddRange(Directory.GetFiles(spriteDir, "*.asset"));
            }
            string contentAddrDir = Path.Combine(Application.dataPath, "ContentAddressable");
            if (Directory.Exists(contentAddrDir))
            {
                candidateFiles.AddRange(Directory.GetFiles(contentAddrDir, "*.asset", SearchOption.AllDirectories));
            }

            if (candidateFiles.Count == 0)
            {
                return 0;
            }

            string dataRoot = Application.dataPath.Replace('\\', '/').TrimEnd('/');
            Regex texRefRegex = new Regex(@"texture:\s*\{fileID:\s*\d+,\s*guid:\s*([0-9a-f]+)", RegexOptions.Compiled);
            int count = 0;
            foreach (string spriteFile in candidateFiles)
            {
                string txt = File.ReadAllText(spriteFile);
                if (txt.IndexOf("--- !u!213 ", StringComparison.Ordinal) < 0)
                {
                    continue;
                }
                Match m = texRefRegex.Match(txt);
                if (!m.Success || !texGuidToAtlas.TryGetValue(m.Groups[1].Value, out string atlasLabel))
                {
                    continue;
                }

                string normPath = spriteFile.Replace('\\', '/');
                if (!normPath.StartsWith(dataRoot + "/", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                string assetPath = "Assets/" + normPath.Substring(dataRoot.Length + 1);
                string guid = AssetDatabase.AssetPathToGUID(assetPath);
                if (string.IsNullOrEmpty(guid))
                {
                    continue;
                }

                if (onlyMissing && assignedGuids.Contains(guid))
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
            AddressableAssetGroup grp = getOrCreateGroup("LdoeScenes", BundledAssetGroupSchema.BundlePackingMode.PackSeparately);
            foreach ((string address, string path) in CoreScenes)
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
            List<EditorBuildSettingsScene> list = new List<EditorBuildSettingsScene>();
            foreach ((string _, string path) in CoreScenes)
            {
                if (File.Exists(Path.Combine(Application.dataPath, "..", path)))
                {
                    list.Add(new EditorBuildSettingsScene(path, true));
                }
            }
            EditorBuildSettings.scenes = list.ToArray();
            Debug.Log($"[AddressablesCatalogSetup] Configured {list.Count} EditorBuildSettings scenes (scene 0 = {list[0].path}).");
        }
    }
}
