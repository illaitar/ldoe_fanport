using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.Util;
using Debug = UnityEngine.Debug;

namespace Ldoe.Dev.Build
{
    /// <summary>
    /// Level 1 + Level 3 Fast Addressables Builder:
    ///   - Suppresses warning stacktrace spam during SBP builds (huge speedup on 1k+ warnings).
    ///   - Tracks per-group asset/dependency fingerprints independently of global Client.dll TypeDB.
    ///   - Case 0 (0 dirty groups): restores/verifies cached baseline in <0.5s, skips SBP entirely.
    ///   - Case 1 (1..20 dirty groups): builds ONLY dirty groups via isolated ContentPipeline,
    ///     preserves untouched baseline bundles (with unique patch prefix for builtin/monoscripts),
    ///     and merges ContentCatalogData via Unity's native BinaryStorageBuffer serializer.
    ///   - Case 2 (no baseline / forceFull / >20 dirty groups): runs full SBP build and snapshots baseline.
    ///   - Supports Uncompressed SBP output when LDOE_PACK_HEIC=1 to eliminate double LZ4 compression.
    /// </summary>
    public static class LdoeFastAddressablesBuilder
    {
        private const int MaxPartialDirtyGroups = 20;
        private const int ManifestVersion = 2;

        [Serializable]
        private class GroupSnapshot
        {
            public string groupName;
            public string fingerprint;
            public List<string> bundleFileNames = new List<string>();
        }

        [Serializable]
        private class FastBuildManifest
        {
            public int version = ManifestVersion;
            public string platform;
            public bool uncompressedForHeic;
            public List<GroupSnapshot> groups = new List<GroupSnapshot>();
        }

        [MenuItem("LDOE/Build/Fast Addressables: Incremental (Per-Group)")]
        public static void BuildIncrementalMenu()
        {
            BuildFast(forceFull: false);
        }

        [MenuItem("LDOE/Build/Fast Addressables: Seed Baseline From Existing Build")]
        public static void SeedBaselineMenu()
        {
            AddressableAssetSettings settings = AddressablesCatalogSetup.EnsureSettings();
            AddressablesCatalogSetup.EnsureRippedAtlasSpritesRegistered(settings);
            SeedBaselineFromExistingBuild(settings);
        }

        public static void BuildFast(bool forceFull)
        {
            Stopwatch totalSw = Stopwatch.StartNew();
            AddressableAssetSettings settings = AddressablesCatalogSetup.EnsureSettings();
            AddressablesCatalogSetup.EnsureRippedAtlasSpritesRegistered(settings);
            settings.BuildAddressablesWithPlayerBuild = AddressableAssetSettings.PlayerBuildOption.DoNotBuildWithPlayer;

            string platform = PlatformMappingService.GetPlatformPathSubFolder();
            string aaBuildPath = Addressables.BuildPath; // e.g. Library/com.unity.addressables/aa/iOS
            string baselineDir = GetBaselineDir(platform);
            string manifestPath = Path.Combine(baselineDir, "fast_manifest.json");
            string baseCatalogPath = Path.Combine(baselineDir, "catalog.bin");

            bool packHeic = string.Equals(Environment.GetEnvironmentVariable("LDOE_PACK_HEIC"), "1", StringComparison.Ordinal);
            bool skipUncompressed = string.Equals(Environment.GetEnvironmentVariable("LDOE_NO_UNCOMPRESSED_SBP"), "1", StringComparison.Ordinal);
            bool useUncompressed = packHeic && !skipUncompressed;
            if (string.Equals(Environment.GetEnvironmentVariable("LDOE_FORCE_FULL_AA"), "1", StringComparison.Ordinal))
            {
                forceFull = true;
            }

            // If no baseline exists yet, check if aaBuildPath already has a valid catalog.bin we can seed from!
            if (!forceFull && !File.Exists(manifestPath) && File.Exists(Path.Combine(aaBuildPath, "catalog.bin")))
            {
                Debug.Log("[LdoeFastAA] No baseline manifest found, checking if existing build output can seed baseline...");
                // Only seed if forced explicitly; otherwise first build establishes a clean verified baseline.
            }

            Dictionary<string, string> currentFingerprints = ComputeAllGroupFingerprints(settings);
            FastBuildManifest prevManifest = (!forceFull && File.Exists(manifestPath) && File.Exists(baseCatalogPath))
                ? LoadManifest(manifestPath)
                : null;

            List<AddressableAssetGroup> dirtyGroups = null;
            HashSet<string> removedGroupNames = new HashSet<string>(StringComparer.Ordinal);
            bool canIncremental = prevManifest != null && prevManifest.version == ManifestVersion;

            if (canIncremental)
            {
                Dictionary<string, GroupSnapshot> prevByName = prevManifest.groups
                    .Where(g => g != null && !string.IsNullOrEmpty(g.groupName))
                    .ToDictionary(g => g.groupName, g => g, StringComparer.Ordinal);

                // Verify all baseline bundles referenced by unchanged groups actually exist on disk.
                dirtyGroups = new List<AddressableAssetGroup>();
                foreach (AddressableAssetGroup grp in settings.groups)
                {
                    if (!IsBuildableGroup(grp)) continue;
                    string curFp = currentFingerprints[grp.Name];
                    if (!prevByName.TryGetValue(grp.Name, out GroupSnapshot prev) ||
                        !string.Equals(prev.fingerprint, curFp, StringComparison.Ordinal) ||
                        !AllBaselineBundlesExist(baselineDir, platform, prev.bundleFileNames))
                    {
                        dirtyGroups.Add(grp);
                    }
                }

                // Detect deleted groups.
                foreach (string prevName in prevByName.Keys)
                {
                    if (!currentFingerprints.ContainsKey(prevName))
                    {
                        removedGroupNames.Add(prevName);
                    }
                }

                // If explicit dirty group override is passed via env, honor union.
                string envDirty = Environment.GetEnvironmentVariable("LDOE_DIRTY_AA_GROUPS");
                if (!string.IsNullOrWhiteSpace(envDirty))
                {
                    HashSet<string> forcedNames = new HashSet<string>(
                        envDirty.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries).Select(s => s.Trim()),
                        StringComparer.OrdinalIgnoreCase);
                    foreach (AddressableAssetGroup grp in settings.groups)
                    {
                        if (IsBuildableGroup(grp) && forcedNames.Contains(grp.Name) && !dirtyGroups.Contains(grp))
                        {
                            dirtyGroups.Add(grp);
                        }
                    }
                }

                if (dirtyGroups.Count == 0 && removedGroupNames.Count == 0)
                {
                    Debug.Log($"[LdoeFastAA] CASE 0 (0 dirty groups out of {currentFingerprints.Count}): syncing baseline -> {aaBuildPath}...");
                    SyncDirectoryContents(baselineDir, aaBuildPath, excludeFile: "fast_manifest.json");
                    Debug.Log($"[LdoeFastAA] DONE (0-group cache hit) in {totalSw.Elapsed.TotalSeconds:F2}s!");
                    return;
                }

                if (dirtyGroups.Count <= MaxPartialDirtyGroups && removedGroupNames.Count == 0)
                {
                    Debug.Log($"[LdoeFastAA] CASE 1 (Per-group partial build: {dirtyGroups.Count}/{currentFingerprints.Count} dirty groups: " +
                              $"{string.Join(", ", dirtyGroups.Select(g => g.Name))})...");
                    if (RunPartialBuildAndMerge(settings, platform, aaBuildPath, baselineDir, prevManifest, dirtyGroups, currentFingerprints, useUncompressed))
                    {
                        Debug.Log($"[LdoeFastAA] DONE (partial build + catalog merge) in {totalSw.Elapsed.TotalSeconds:F2}s!");
                        return;
                    }
                    Debug.LogWarning("[LdoeFastAA] Partial build fell back to full build.");
                }
                else
                {
                    Debug.Log($"[LdoeFastAA] CASE 2 (too many dirty groups: {dirtyGroups.Count}, removed: {removedGroupNames.Count}) -> full build.");
                }
            }
            else
            {
                Debug.Log($"[LdoeFastAA] CASE 2 (full build: forceFull={forceFull}, hasBaseline={prevManifest != null})...");
            }

            // Full build path (with warning stacktrace suppression & optional Uncompressed for HEIC).
            RunFullBuildAndSnapshot(settings, platform, aaBuildPath, baselineDir, currentFingerprints, forceFull, useUncompressed);
            Debug.Log($"[LdoeFastAA] DONE (full build + baseline snapshot) in {totalSw.Elapsed.TotalSeconds:F2}s!");
        }

        public static void SeedBaselineFromExistingBuild(AddressableAssetSettings settings)
        {
            string platform = PlatformMappingService.GetPlatformPathSubFolder();
            string aaBuildPath = Addressables.BuildPath;
            string catalogPath = Path.Combine(aaBuildPath, "catalog.bin");
            if (!File.Exists(catalogPath))
            {
                Debug.LogWarning($"[LdoeFastAA] Cannot seed baseline: missing {catalogPath}");
                return;
            }
            string baselineDir = GetBaselineDir(platform);
            Dictionary<string, string> fps = ComputeAllGroupFingerprints(settings);
            SnapshotBaseline(settings, platform, aaBuildPath, baselineDir, fps, uncompressedForHeic: false);
            Debug.Log($"[LdoeFastAA] Seeded baseline from existing build ({fps.Count} groups) -> {baselineDir}");
        }

        private static void RunFullBuildAndSnapshot(
            AddressableAssetSettings settings,
            string platform,
            string aaBuildPath,
            string baselineDir,
            Dictionary<string, string> currentFingerprints,
            bool cleanFirst,
            bool useUncompressed)
        {
            StackTraceLogType prevWarnStack = Application.GetStackTraceLogType(LogType.Warning);
            Dictionary<BundledAssetGroupSchema, BundledAssetGroupSchema.BundleCompressionMode> savedComp = null;
            try
            {
                Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
                if (useUncompressed)
                {
                    savedComp = TemporarilySetUncompressed(settings);
                }

                if (cleanFirst)
                {
                    AddressableAssetSettings.CleanPlayerContent(settings.ActivePlayerDataBuilder);
                }
                AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult result);
                if (!string.IsNullOrEmpty(result.Error))
                {
                    throw new Exception("[LdoeFastAA] Full Addressables build failed: " + result.Error);
                }
                Debug.Log($"[LdoeFastAA] Full SBP build finished in {result.Duration:F1}s -> {result.OutputPath}");
            }
            finally
            {
                RestoreCompression(savedComp);
                if (savedComp != null && savedComp.Count > 0)
                {
                    AssetDatabase.SaveAssets();
                }
                Application.SetStackTraceLogType(LogType.Warning, prevWarnStack);
            }

            SnapshotBaseline(settings, platform, aaBuildPath, baselineDir, currentFingerprints, useUncompressed);
        }

        private static bool RunPartialBuildAndMerge(
            AddressableAssetSettings settings,
            string platform,
            string aaBuildPath,
            string baselineDir,
            FastBuildManifest prevManifest,
            List<AddressableAssetGroup> dirtyGroups,
            Dictionary<string, string> currentFingerprints,
            bool useUncompressed)
        {
            HashSet<string> dirtyNames = new HashSet<string>(dirtyGroups.Select(g => g.Name), StringComparer.Ordinal);
            string patchTag = "patch_" + ComputeShortHash(string.Join("|", dirtyNames.OrderBy(x => x)) + "|" + DateTime.UtcNow.Ticks);

            Dictionary<BundledAssetGroupSchema, bool> savedInclude = new Dictionary<BundledAssetGroupSchema, bool>();
            Dictionary<BundledAssetGroupSchema, BundledAssetGroupSchema.BundleCompressionMode> savedComp =
                new Dictionary<BundledAssetGroupSchema, BundledAssetGroupSchema.BundleCompressionMode>();

            BuiltInBundleNaming prevBuiltInNaming = settings.BuiltInBundleNaming;
            string prevBuiltInCustom = settings.BuiltInBundleCustomNaming;
            MonoScriptBundleNaming prevMonoNaming = settings.MonoScriptBundleNaming;
            string prevMonoCustom = settings.MonoScriptBundleCustomNaming;
            StackTraceLogType prevWarnStack = Application.GetStackTraceLogType(LogType.Warning);

            string partialCatalogPath = Path.Combine(aaBuildPath, "catalog.bin");
            string partialLinkPath = Path.Combine(aaBuildPath, "AddressablesLink", "link.xml");
            byte[] partialCatalogBytes;
            string partialLinkXml = null;
            List<string> newPartialBundles = new List<string>();

            try
            {
                Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);

                // Isolate ONLY dirty groups in memory (never call AssetDatabase.SaveAssets while modified!).
                foreach (AddressableAssetGroup grp in settings.groups)
                {
                    if (grp == null) continue;
                    BundledAssetGroupSchema schema = grp.GetSchema<BundledAssetGroupSchema>();
                    if (schema == null) continue;
                    savedInclude[schema] = schema.IncludeInBuild;
                    bool isDirty = dirtyNames.Contains(grp.Name);
                    schema.IncludeInBuild = isDirty;
                    if (isDirty && useUncompressed)
                    {
                        savedComp[schema] = schema.Compression;
                        schema.Compression = BundledAssetGroupSchema.BundleCompressionMode.Uncompressed;
                    }
                }

                // Prevent partial build from overwriting global baseline builtin/monoscript bundles.
                settings.BuiltInBundleNaming = BuiltInBundleNaming.Custom;
                settings.BuiltInBundleCustomNaming = patchTag;
                settings.MonoScriptBundleNaming = MonoScriptBundleNaming.Custom;
                settings.MonoScriptBundleCustomNaming = patchTag;

                // Clean platform subdir of aaBuildPath so we capture ONLY bundles produced by this partial build.
                string aaBundlesDir = Path.Combine(aaBuildPath, platform);
                if (Directory.Exists(aaBundlesDir))
                {
                    foreach (string f in Directory.GetFiles(aaBundlesDir, "*.bundle"))
                    {
                        File.Delete(f);
                    }
                }

                Stopwatch sw = Stopwatch.StartNew();
                AddressableAssetSettings.BuildPlayerContent(out AddressablesPlayerBuildResult result);
                if (!string.IsNullOrEmpty(result.Error))
                {
                    Debug.LogError("[LdoeFastAA] Partial SBP build failed: " + result.Error);
                    return false;
                }
                Debug.Log($"[LdoeFastAA] Partial SBP build ({dirtyGroups.Count} groups) finished in {sw.Elapsed.TotalSeconds:F1}s!");

                if (!File.Exists(partialCatalogPath))
                {
                    Debug.LogError("[LdoeFastAA] Partial build did not produce catalog.bin");
                    return false;
                }
                partialCatalogBytes = File.ReadAllBytes(partialCatalogPath);
                if (File.Exists(partialLinkPath))
                {
                    partialLinkXml = File.ReadAllText(partialLinkPath);
                }
                if (Directory.Exists(aaBundlesDir))
                {
                    foreach (string f in Directory.GetFiles(aaBundlesDir, "*.bundle"))
                    {
                        newPartialBundles.Add(Path.GetFileName(f));
                    }
                }
            }
            finally
            {
                // Restore every group flag & setting AND persist to disk (BuildPlayerContent calls SaveAssets internally!).
                foreach (KeyValuePair<BundledAssetGroupSchema, bool> kv in savedInclude)
                {
                    kv.Key.IncludeInBuild = kv.Value;
                    EditorUtility.SetDirty(kv.Key);
                }
                RestoreCompression(savedComp);
                settings.BuiltInBundleNaming = prevBuiltInNaming;
                settings.BuiltInBundleCustomNaming = prevBuiltInCustom;
                settings.MonoScriptBundleNaming = prevMonoNaming;
                settings.MonoScriptBundleCustomNaming = prevMonoCustom;
                EditorUtility.SetDirty(settings);
                AssetDatabase.SaveAssets();
                Application.SetStackTraceLogType(LogType.Warning, prevWarnStack);
            }

            // Collect stale bundle filenames belonging to dirty groups so they are retired
            // (NEVER retire shared global monoscripts / unitybuiltinassets / unitybuiltinshaders bundles!).
            HashSet<string> retiredBundleFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (GroupSnapshot gs in prevManifest.groups)
            {
                if (dirtyNames.Contains(gs.groupName) && gs.bundleFileNames != null)
                {
                    foreach (string bn in gs.bundleFileNames)
                    {
                        if (!IsSharedSystemBundle(bn) && !newPartialBundles.Contains(bn, StringComparer.OrdinalIgnoreCase))
                        {
                            retiredBundleFiles.Add(bn);
                        }
                    }
                }
            }

            // Merge ContentCatalogData natively using Unity's BinaryStorageBuffer serializer.
            Stopwatch mergeSw = Stopwatch.StartNew();
            byte[] baseCatalogBytes = File.ReadAllBytes(Path.Combine(baselineDir, "catalog.bin"));
            byte[] mergedCatalogBytes = MergeBinaryCatalogs(baseCatalogBytes, partialCatalogBytes, retiredBundleFiles);

            // Copy all untouched bundles from baseline into aaBuildPath/<platform>/ (new partial bundles already there).
            string baseBundlesDir = Path.Combine(baselineDir, platform);
            string dstBundlesDir = Path.Combine(aaBuildPath, platform);
            Directory.CreateDirectory(dstBundlesDir);
            HashSet<string> newPartialSet = new HashSet<string>(newPartialBundles, StringComparer.OrdinalIgnoreCase);
            int copiedUntouched = 0;
            if (Directory.Exists(baseBundlesDir))
            {
                foreach (string srcFile in Directory.GetFiles(baseBundlesDir, "*.bundle"))
                {
                    string fn = Path.GetFileName(srcFile);
                    if (retiredBundleFiles.Contains(fn) || newPartialSet.Contains(fn))
                    {
                        continue;
                    }
                    CopyFast(srcFile, Path.Combine(dstBundlesDir, fn));
                    copiedUntouched++;
                }
            }

            // Write merged catalog.bin + catalog.hash + merged link.xml.
            File.WriteAllBytes(partialCatalogPath, mergedCatalogBytes);
            string mergedHash = ComputeMd5Hex(mergedCatalogBytes);
            string hashPath = Path.Combine(aaBuildPath, "catalog.hash");
            if (File.Exists(hashPath))
            {
                File.WriteAllText(hashPath, mergedHash);
            }

            string baseLinkPath = Path.Combine(baselineDir, "AddressablesLink", "link.xml");
            if (File.Exists(baseLinkPath))
            {
                string mergedLink = MergeLinkXml(File.ReadAllText(baseLinkPath), partialLinkXml);
                Directory.CreateDirectory(Path.GetDirectoryName(partialLinkPath));
                File.WriteAllText(partialLinkPath, mergedLink);
            }

            // Update baseline with merged catalog, merged link.xml, new partial bundles, and retired cleanup.
            File.WriteAllBytes(Path.Combine(baselineDir, "catalog.bin"), mergedCatalogBytes);
            if (File.Exists(hashPath))
            {
                File.WriteAllText(Path.Combine(baselineDir, "catalog.hash"), mergedHash);
            }
            string settingsJson = Path.Combine(aaBuildPath, "settings.json");
            if (File.Exists(settingsJson))
            {
                File.Copy(settingsJson, Path.Combine(baselineDir, "settings.json"), true);
            }
            if (File.Exists(partialLinkPath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(baseLinkPath));
                File.Copy(partialLinkPath, baseLinkPath, true);
            }
            foreach (string bn in retiredBundleFiles)
            {
                string oldFile = Path.Combine(baseBundlesDir, bn);
                if (File.Exists(oldFile)) File.Delete(oldFile);
            }
            foreach (string bn in newPartialBundles)
            {
                CopyFast(Path.Combine(dstBundlesDir, bn), Path.Combine(baseBundlesDir, bn));
            }

            // Refresh fast_manifest.json from merged catalog.
            WriteManifestFromCatalog(settings, platform, baselineDir, mergedCatalogBytes, currentFingerprints, useUncompressed);
            Debug.Log($"[LdoeFastAA] Merged catalog + {copiedUntouched} cached bundles + {newPartialBundles.Count} rebuilt bundles " +
                      $"(retired {retiredBundleFiles.Count}) in {mergeSw.Elapsed.TotalSeconds:F2}s!");
            return true;
        }

        private static byte[] MergeBinaryCatalogs(
            byte[] baseCatalogBytes,
            byte[] partialCatalogBytes,
            HashSet<string> retiredBundleFiles)
        {
            ContentCatalogData baseCatalog = ReadBinaryCatalog(baseCatalogBytes);
            ContentCatalogData partialCatalog = ReadBinaryCatalog(partialCatalogBytes);

            List<ContentCatalogDataEntry> baseEntries = ExtractEntries(baseCatalog);
            List<ContentCatalogDataEntry> partialEntries = ExtractEntries(partialCatalog);

            // Identify every bundle InternalId being replaced or retired, plus every PrimaryKey provided by partial build.
            HashSet<string> replacedBundleIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> partialPrimaryKeys = new HashSet<string>(StringComparer.Ordinal);
            foreach (ContentCatalogDataEntry e in partialEntries)
            {
                string pk = GetPrimaryKey(e);
                if (!string.IsNullOrEmpty(pk))
                {
                    partialPrimaryKeys.Add(pk);
                }
                if (IsBundleEntry(e) && !string.IsNullOrEmpty(e.InternalId))
                {
                    replacedBundleIds.Add(e.InternalId);
                }
            }

            // Build prefix -> (newInternalId, newPrimaryKey) map so untouched cross-group dependents can remap
            // retired bundle hashes (Dependencies store bundle PrimaryKey, e.g. "ldoecontent_models_assets_all_<hash>.bundle").
            Dictionary<string, string> partialBundleIdByPrefix = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, string> partialBundlePkByPrefix = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (ContentCatalogDataEntry e in partialEntries)
            {
                if (IsBundleEntry(e) && !string.IsNullOrEmpty(e.InternalId))
                {
                    string fn = Path.GetFileName(e.InternalId);
                    string prefix = StripBundleHash(fn);
                    if (!string.IsNullOrEmpty(prefix))
                    {
                        partialBundleIdByPrefix[prefix] = e.InternalId;
                        string pk = GetPrimaryKey(e);
                        partialBundlePkByPrefix[prefix] = !string.IsNullOrEmpty(pk) ? pk : fn;
                    }
                }
            }

            // Also mark any base bundle entry whose filename is in retiredBundleFiles and build old->new remap
            // keyed by BOTH InternalId and PrimaryKey/filename!
            Dictionary<string, string> retiredToNewBundleKey = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (ContentCatalogDataEntry e in baseEntries)
            {
                if (IsBundleEntry(e) && !string.IsNullOrEmpty(e.InternalId))
                {
                    string fn = Path.GetFileName(e.InternalId);
                    if (retiredBundleFiles.Contains(fn))
                    {
                        replacedBundleIds.Add(e.InternalId);
                        string pk = GetPrimaryKey(e);
                        if (!string.IsNullOrEmpty(pk)) replacedBundleIds.Add(pk);
                        replacedBundleIds.Add(fn);

                        string prefix = StripBundleHash(fn);
                        if (!string.IsNullOrEmpty(prefix) && partialBundlePkByPrefix.TryGetValue(prefix, out string newPk))
                        {
                            if (!string.IsNullOrEmpty(pk)) retiredToNewBundleKey[pk] = newPk;
                            retiredToNewBundleKey[fn] = newPk;
                            if (partialBundleIdByPrefix.TryGetValue(prefix, out string newId))
                            {
                                retiredToNewBundleKey[e.InternalId] = newId;
                            }
                        }
                    }
                }
            }

            List<ContentCatalogDataEntry> merged = new List<ContentCatalogDataEntry>(baseEntries.Count + partialEntries.Count);
            foreach (ContentCatalogDataEntry e in baseEntries)
            {
                if (IsBundleEntry(e) && replacedBundleIds.Contains(e.InternalId))
                {
                    continue;
                }
                string pk = GetPrimaryKey(e);
                if (!string.IsNullOrEmpty(pk) && partialPrimaryKeys.Contains(pk))
                {
                    continue;
                }
                if (e.Dependencies != null && e.Dependencies.Count > 0)
                {
                    // If the asset's OWN primary bundle (Dependencies[0]) was retired, drop it (partial build owns it).
                    string primaryDep = e.Dependencies[0]?.ToString();
                    if (!string.IsNullOrEmpty(primaryDep) && replacedBundleIds.Contains(primaryDep))
                    {
                        continue;
                    }
                    // Otherwise rewrite any cross-group dependency pointing at a retired bundle to its new bundle key.
                    for (int i = 0; i < e.Dependencies.Count; i++)
                    {
                        string depKey = e.Dependencies[i]?.ToString();
                        if (!string.IsNullOrEmpty(depKey) && retiredToNewBundleKey.TryGetValue(depKey, out string remappedKey))
                        {
                            e.Dependencies[i] = remappedKey;
                        }
                    }
                }
                merged.Add(e);
            }
            merged.AddRange(partialEntries);
            merged.Sort((a, b) => string.CompareOrdinal(a.InternalId, b.InternalId));

            ContentCatalogData mergedCatalog = new ContentCatalogData(merged, baseCatalog.ProviderId);
            mergedCatalog.InstanceProviderData = baseCatalog.InstanceProviderData;
            mergedCatalog.SceneProviderData = baseCatalog.SceneProviderData;
            mergedCatalog.ResourceProviderData = MergeProviders(baseCatalog.ResourceProviderData, partialCatalog.ResourceProviderData);
            mergedCatalog.BuildResultHash = ComputeShortHash(baseCatalog.BuildResultHash + "|" + partialCatalog.BuildResultHash);
            mergedCatalog.SetData(merged);
            return mergedCatalog.SerializeToByteArray();
        }

        private static ContentCatalogData ReadBinaryCatalog(byte[] bytes)
        {
            Type serializerType = typeof(ContentCatalogData).GetNestedType("Serializer", BindingFlags.NonPublic | BindingFlags.Public);
            if (serializerType == null)
            {
                throw new InvalidOperationException("ContentCatalogData.Serializer nested type not found");
            }
            object serializer = Activator.CreateInstance(serializerType);
            MethodInfo disableResolve = serializerType.GetMethod("WithInternalIdResolvingDisabled", BindingFlags.Public | BindingFlags.Instance);
            disableResolve?.Invoke(serializer, null);

            Type bsbType =
                typeof(ContentCatalogData).Assembly.GetType("UnityEngine.ResourceManagement.Util.BinaryStorageBuffer")
                ?? typeof(ObjectInitializationData).Assembly.GetType("UnityEngine.ResourceManagement.Util.BinaryStorageBuffer");
            if (bsbType == null)
            {
                throw new InvalidOperationException("BinaryStorageBuffer type not found");
            }
            Type adapterInterface = bsbType.GetNestedType("ISerializationAdapter", BindingFlags.Public | BindingFlags.NonPublic);
            Type readerType = bsbType.GetNestedType("Reader", BindingFlags.Public | BindingFlags.NonPublic);
            Array adapters = Array.CreateInstance(adapterInterface, 1);
            adapters.SetValue(serializer, 0);
            object reader = Activator.CreateInstance(
                readerType,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                null,
                new object[] { bytes, 1024, 1024u, adapters },
                null);

            MethodInfo readObjectGeneric = readerType
                .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                .First(m => m.Name == "ReadObject" && m.IsGenericMethodDefinition && m.GetParameters().Length == 3);
            MethodInfo readCatalog = readObjectGeneric.MakeGenericMethod(typeof(ContentCatalogData));
            object[] readArgs = new object[] { 0u, 0u, false };
            return (ContentCatalogData)readCatalog.Invoke(reader, readArgs);
        }

        private static List<ContentCatalogDataEntry> ExtractEntries(ContentCatalogData catalog)
        {
            MethodInfo createCustom = typeof(ContentCatalogData).GetMethod("CreateCustomLocator", BindingFlags.NonPublic | BindingFlags.Instance);
            IResourceLocator locator = (IResourceLocator)createCustom.Invoke(catalog, new object[] { "", null });

            // Group all keys pointing to the same (PrimaryKey, InternalId, ResourceType) location.
            var map = new Dictionary<(string pk, string id, Type type), (IResourceLocation loc, List<object> keys, HashSet<object> keySet)>();
            foreach (object key in locator.Keys)
            {
                if (!locator.Locate(key, typeof(object), out IList<IResourceLocation> locs) || locs == null)
                {
                    continue;
                }
                foreach (IResourceLocation loc in locs)
                {
                    var tup = (loc.PrimaryKey ?? "", loc.InternalId ?? "", loc.ResourceType);
                    if (!map.TryGetValue(tup, out var bucket))
                    {
                        bucket = (loc, new List<object>(), new HashSet<object>());
                        // Ensure PrimaryKey is always first in keys list (matching Unity's convention).
                        if (!string.IsNullOrEmpty(loc.PrimaryKey) && bucket.keySet.Add(loc.PrimaryKey))
                        {
                            bucket.keys.Add(loc.PrimaryKey);
                        }
                        map[tup] = bucket;
                    }
                    if (bucket.keySet.Add(key))
                    {
                        bucket.keys.Add(key);
                    }
                }
            }

            List<ContentCatalogDataEntry> entries = new List<ContentCatalogDataEntry>(map.Count);
            foreach (var kv in map.Values)
            {
                List<object> deps = null;
                if (kv.loc.HasDependencies && kv.loc.Dependencies != null)
                {
                    deps = new List<object>(kv.loc.Dependencies.Count);
                    foreach (IResourceLocation dep in kv.loc.Dependencies)
                    {
                        deps.Add(dep.PrimaryKey);
                    }
                }
                entries.Add(new ContentCatalogDataEntry(
                    kv.loc.ResourceType,
                    kv.loc.InternalId,
                    kv.loc.ProviderId,
                    kv.keys,
                    deps,
                    kv.loc.Data));
            }
            return entries;
        }

        private static List<ObjectInitializationData> MergeProviders(
            List<ObjectInitializationData> baseList,
            List<ObjectInitializationData> partialList)
        {
            List<ObjectInitializationData> result = new List<ObjectInitializationData>();
            HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
            if (baseList != null)
            {
                foreach (ObjectInitializationData p in baseList)
                {
                    if (seen.Add(p.Id)) result.Add(p);
                }
            }
            if (partialList != null)
            {
                foreach (ObjectInitializationData p in partialList)
                {
                    if (seen.Add(p.Id)) result.Add(p);
                }
            }
            return result;
        }

        private static bool IsSharedSystemBundle(string bundleFileName)
        {
            if (string.IsNullOrEmpty(bundleFileName)) return false;
            return bundleFileName.IndexOf("_monoscripts_", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   bundleFileName.IndexOf("_unitybuiltinassets_", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   bundleFileName.IndexOf("_unitybuiltinshaders_", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsBundleEntry(ContentCatalogDataEntry e)
        {
            return e != null &&
                   e.Provider != null &&
                   e.Provider.IndexOf("AssetBundleProvider", StringComparison.Ordinal) >= 0;
        }

        private static string GetPrimaryKey(ContentCatalogDataEntry e)
        {
            if (e == null || e.Keys == null || e.Keys.Count == 0) return null;
            return e.Keys[0]?.ToString();
        }

        private static void SnapshotBaseline(
            AddressableAssetSettings settings,
            string platform,
            string aaBuildPath,
            string baselineDir,
            Dictionary<string, string> fingerprints,
            bool uncompressedForHeic)
        {
            if (Directory.Exists(baselineDir))
            {
                Directory.Delete(baselineDir, true);
            }
            Directory.CreateDirectory(baselineDir);
            SyncDirectoryContents(aaBuildPath, baselineDir, excludeFile: null);
            byte[] catalogBytes = File.ReadAllBytes(Path.Combine(baselineDir, "catalog.bin"));
            WriteManifestFromCatalog(settings, platform, baselineDir, catalogBytes, fingerprints, uncompressedForHeic);
        }

        private static void WriteManifestFromCatalog(
            AddressableAssetSettings settings,
            string platform,
            string baselineDir,
            byte[] catalogBytes,
            Dictionary<string, string> fingerprints,
            bool uncompressedForHeic)
        {
            // Map asset path -> group name from AddressableAssetSettings.
            Dictionary<string, string> assetPathToGroup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (AddressableAssetGroup grp in settings.groups)
            {
                if (!IsBuildableGroup(grp)) continue;
                foreach (AddressableAssetEntry entry in grp.entries)
                {
                    if (entry != null && !string.IsNullOrEmpty(entry.AssetPath))
                    {
                        assetPathToGroup[entry.AssetPath] = grp.Name;
                    }
                }
            }

            // Extract group -> bundle filenames from the serialized catalog.
            Dictionary<string, HashSet<string>> groupToBundles = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
            ContentCatalogData catalog = ReadBinaryCatalog(catalogBytes);
            List<ContentCatalogDataEntry> entries = ExtractEntries(catalog);
            foreach (ContentCatalogDataEntry e in entries)
            {
                if (IsBundleEntry(e) || string.IsNullOrEmpty(e.InternalId) || e.Dependencies == null)
                {
                    continue;
                }
                if (assetPathToGroup.TryGetValue(e.InternalId, out string groupName))
                {
                    if (!groupToBundles.TryGetValue(groupName, out HashSet<string> set))
                    {
                        set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        groupToBundles[groupName] = set;
                    }
                    // Dependencies[0] is always the asset's OWN primary bundle; Dependencies[1..N] are cross-group deps!
                    if (e.Dependencies.Count > 0)
                    {
                        string depStr = e.Dependencies[0]?.ToString();
                        if (!string.IsNullOrEmpty(depStr) && depStr.EndsWith(".bundle", StringComparison.OrdinalIgnoreCase))
                        {
                            string bn = Path.GetFileName(depStr);
                            if (!IsSharedSystemBundle(bn))
                            {
                                set.Add(bn);
                            }
                        }
                    }
                }
            }

            FastBuildManifest manifest = new FastBuildManifest
            {
                version = ManifestVersion,
                platform = platform,
                uncompressedForHeic = uncompressedForHeic,
            };
            foreach (KeyValuePair<string, string> kv in fingerprints.OrderBy(k => k.Key, StringComparer.Ordinal))
            {
                GroupSnapshot gs = new GroupSnapshot
                {
                    groupName = kv.Key,
                    fingerprint = kv.Value,
                };
                if (groupToBundles.TryGetValue(kv.Key, out HashSet<string> bset))
                {
                    gs.bundleFileNames = bset.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
                }
                manifest.groups.Add(gs);
            }

            string json = JsonUtility.ToJson(manifest, true);
            File.WriteAllText(Path.Combine(baselineDir, "fast_manifest.json"), json);
        }

        private static Dictionary<string, string> ComputeAllGroupFingerprints(AddressableAssetSettings settings)
        {
            Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (AddressableAssetGroup grp in settings.groups)
            {
                if (!IsBuildableGroup(grp)) continue;
                BundledAssetGroupSchema schema = grp.GetSchema<BundledAssetGroupSchema>();
                StringBuilder sb = new StringBuilder(1024);
                sb.Append(grp.Name).Append('|')
                  .Append((int)schema.BundleMode).Append('|')
                  .Append((int)schema.Compression).Append('\n');

                foreach (AddressableAssetEntry entry in grp.entries.OrderBy(e => e.guid, StringComparer.Ordinal))
                {
                    string assetPath = entry.AssetPath;
                    Hash128 depHash = string.IsNullOrEmpty(assetPath)
                        ? default
                        : AssetDatabase.GetAssetDependencyHash(assetPath);
                    sb.Append(entry.guid).Append('|')
                      .Append(entry.address).Append('|')
                      .Append(depHash.ToString()).Append('|');
                    if (entry.labels != null && entry.labels.Count > 0)
                    {
                        foreach (string lbl in entry.labels.OrderBy(x => x, StringComparer.Ordinal))
                        {
                            sb.Append(lbl).Append(',');
                        }
                    }
                    sb.Append('\n');
                }
                result[grp.Name] = ComputeSha256Hex(sb.ToString());
            }
            return result;
        }

        private static bool IsBuildableGroup(AddressableAssetGroup grp)
        {
            if (grp == null || grp.entries == null || grp.entries.Count == 0) return false;
            BundledAssetGroupSchema schema = grp.GetSchema<BundledAssetGroupSchema>();
            return schema != null && schema.IncludeInBuild;
        }

        private static bool AllBaselineBundlesExist(string baselineDir, string platform, List<string> bundleFileNames)
        {
            if (bundleFileNames == null || bundleFileNames.Count == 0) return false;
            string dir = Path.Combine(baselineDir, platform);
            foreach (string bn in bundleFileNames)
            {
                if (!File.Exists(Path.Combine(dir, bn))) return false;
            }
            return true;
        }

        private static Dictionary<BundledAssetGroupSchema, BundledAssetGroupSchema.BundleCompressionMode> TemporarilySetUncompressed(
            AddressableAssetSettings settings)
        {
            var saved = new Dictionary<BundledAssetGroupSchema, BundledAssetGroupSchema.BundleCompressionMode>();
            foreach (AddressableAssetGroup grp in settings.groups)
            {
                if (grp == null) continue;
                BundledAssetGroupSchema schema = grp.GetSchema<BundledAssetGroupSchema>();
                if (schema == null) continue;
                saved[schema] = schema.Compression;
                schema.Compression = BundledAssetGroupSchema.BundleCompressionMode.Uncompressed;
            }
            return saved;
        }

        private static void RestoreCompression(Dictionary<BundledAssetGroupSchema, BundledAssetGroupSchema.BundleCompressionMode> saved)
        {
            if (saved == null) return;
            foreach (KeyValuePair<BundledAssetGroupSchema, BundledAssetGroupSchema.BundleCompressionMode> kv in saved)
            {
                kv.Key.Compression = kv.Value;
                EditorUtility.SetDirty(kv.Key);
            }
        }

        private static FastBuildManifest LoadManifest(string path)
        {
            try
            {
                return JsonUtility.FromJson<FastBuildManifest>(File.ReadAllText(path));
            }
            catch
            {
                return null;
            }
        }

        private static string GetBaselineDir(string platform)
        {
            string projectRoot = Path.GetDirectoryName(Application.dataPath);
            return Path.Combine(projectRoot, "Library", "ldoe_fast_aa", platform, "baseline");
        }

        private static void SyncDirectoryContents(string srcDir, string dstDir, string excludeFile)
        {
            Directory.CreateDirectory(dstDir);
            foreach (string dir in Directory.GetDirectories(srcDir, "*", SearchOption.AllDirectories))
            {
                string rel = dir.Substring(srcDir.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                Directory.CreateDirectory(Path.Combine(dstDir, rel));
            }
            foreach (string file in Directory.GetFiles(srcDir, "*", SearchOption.AllDirectories))
            {
                if (!string.IsNullOrEmpty(excludeFile) &&
                    string.Equals(Path.GetFileName(file), excludeFile, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                string rel = file.Substring(srcDir.Length).TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                CopyFast(file, Path.Combine(dstDir, rel));
            }
        }

        [DllImport("/usr/lib/libSystem.B.dylib", SetLastError = true)]
        private static extern int clonefile(string src, string dst, uint flags);

        private static void CopyFast(string src, string dst)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(dst));
            if (File.Exists(dst))
            {
                FileInfo si = new FileInfo(src);
                FileInfo di = new FileInfo(dst);
                if (si.Length == di.Length && si.LastWriteTimeUtc == di.LastWriteTimeUtc)
                {
                    return;
                }
                File.Delete(dst);
            }
            // APFS copy-on-write clone on macOS (<0.1ms per bundle, 0 extra disk bytes!)
            try
            {
                if (clonefile(src, dst, 0u) == 0)
                {
                    return;
                }
            }
            catch
            {
                // Non-macOS or cross-volume fallback below
            }
            File.Copy(src, dst, true);
        }

        private static string MergeLinkXml(string baseXml, string partialXml)
        {
            if (string.IsNullOrWhiteSpace(partialXml)) return baseXml;
            if (string.IsNullOrWhiteSpace(baseXml)) return partialXml;
            try
            {
                var baseDoc = System.Xml.Linq.XDocument.Parse(baseXml);
                var partialDoc = System.Xml.Linq.XDocument.Parse(partialXml);
                var baseRoot = baseDoc.Root;
                var partialRoot = partialDoc.Root;
                if (baseRoot == null || partialRoot == null) return baseXml;

                var existing = new HashSet<string>(baseRoot.Elements().Select(e => e.ToString()), StringComparer.Ordinal);
                foreach (var elem in partialRoot.Elements())
                {
                    string s = elem.ToString();
                    if (existing.Add(s))
                    {
                        baseRoot.Add(elem);
                    }
                }
                return baseDoc.ToString();
            }
            catch
            {
                return baseXml;
            }
        }

        private static string StripBundleHash(string bundleFileName)
        {
            if (string.IsNullOrEmpty(bundleFileName)) return string.Empty;
            string stem = bundleFileName.EndsWith(".bundle", StringComparison.OrdinalIgnoreCase)
                ? bundleFileName.Substring(0, bundleFileName.Length - 7)
                : bundleFileName;
            int idx = stem.LastIndexOf('_');
            if (idx > 0 && stem.Length - idx - 1 == 32)
            {
                return stem.Substring(0, idx);
            }
            return stem;
        }

        private static string ComputeSha256Hex(string input)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private static string ComputeShortHash(string input)
        {
            return ComputeSha256Hex(input).Substring(0, 10);
        }

        private static string ComputeMd5Hex(byte[] bytes)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] hash = md5.ComputeHash(bytes);
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
