using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.ResourceManagement.ResourceLocations;

public sealed class LdoeApkGuidAliasLocator : IResourceLocator
{
    private static LdoeApkGuidAliasLocator _instance;
    private readonly Dictionary<string, string> _guidToAddress;
    private bool _inLocate;

    public string LocatorId => "LdoeApkGuidAliasLocator";
    public IEnumerable<object> Keys => _guidToAddress.Keys;
#if !ENABLE_JSON_CATALOG
    public IEnumerable<IResourceLocation> AllLocations => Array.Empty<IResourceLocation>();
#endif

    private LdoeApkGuidAliasLocator(Dictionary<string, string> map)
    {
        _guidToAddress = map;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        EnsureRegistered();
        var initOp = Addressables.InitializeAsync();
        initOp.Completed += _ => EnsureRegistered();
    }

    public static void EnsureRegistered()
    {
        if (_instance == null)
        {
            TextAsset asset = Resources.Load<TextAsset>("apk_guid_aliases");
            if (asset == null)
            {
                return;
            }

            Dictionary<string, string> map = new Dictionary<string, string>(25000, StringComparer.OrdinalIgnoreCase);
            using (StringReader reader = new StringReader(asset.text))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    int tab = line.IndexOf('\t');
                    if (tab > 0 && tab + 1 < line.Length)
                    {
                        string guid = line.Substring(0, tab);
                        string addr = line.Substring(tab + 1);
                        if (!map.ContainsKey(guid))
                        {
                            map[guid] = addr;
                        }
                    }
                }
            }

            _instance = new LdoeApkGuidAliasLocator(map);
        }

        foreach (IResourceLocator loc in Addressables.ResourceLocators)
        {
            if (ReferenceEquals(loc, _instance))
            {
                return;
            }
        }

        Addressables.AddResourceLocator(_instance);
    }

    public bool Locate(object key, Type type, out IList<IResourceLocation> locations)
    {
        locations = null;
        if (_inLocate || !(key is string keyStr) || keyStr.Length < 32)
        {
            return false;
        }

        string lookupGuid = keyStr;
        string subSuffix = null;
        int bracket = keyStr.IndexOf('[');
        if (bracket == 32)
        {
            lookupGuid = keyStr.Substring(0, 32);
            subSuffix = keyStr.Substring(32);
        }
        else if (keyStr.Length != 32)
        {
            return false;
        }

        if (!_guidToAddress.TryGetValue(lookupGuid, out string targetAddress))
        {
            return false;
        }

        string mappedKey = subSuffix != null ? targetAddress + subSuffix : targetAddress;
        _inLocate = true;
        try
        {
            foreach (IResourceLocator locator in Addressables.ResourceLocators)
            {
                if (ReferenceEquals(locator, this))
                {
                    continue;
                }

                if (locator.Locate(mappedKey, type, out locations) && locations != null && locations.Count > 0)
                {
                    return true;
                }
            }
        }
        finally
        {
            _inLocate = false;
        }

        return false;
    }
}
