// PORTED_CLASS: I2.Loc.ResourceManager
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace I2.Loc
{
    public class ResourceManager : MonoBehaviour
    {
        private static ResourceManager mInstance;
        public List<IResourceManager_Bundles> mBundleManagers = new List<IResourceManager_Bundles>();
        public Object[] Assets;
        private readonly Dictionary<string, Object> mResourcesCache = new Dictionary<string, Object>(StringComparer.Ordinal);

        public static ResourceManager pInstance
        {
            // PORTED_RVA: 0x8c850f0
            get
            {
                bool bCreating = mInstance == null;
                if (mInstance == null)
                {
                    mInstance = (ResourceManager)Object.FindObjectOfType(typeof(ResourceManager));
                }
                if (mInstance == null)
                {
                    GameObject go = new GameObject("I2ResourceManager", new Type[] { typeof(ResourceManager) });
                    go.hideFlags |= HideFlags.HideAndDontSave;
                    mInstance = go.GetComponent<ResourceManager>();
                    SceneManager.sceneLoaded += MyOnLevelWasLoaded;
                }
                if (bCreating && Application.isPlaying)
                {
                    Object.DontDestroyOnLoad(mInstance.gameObject);
                }
                return mInstance;
            }
        }

        // PORTED_RVA: 0x8c97024
        public static void MyOnLevelWasLoaded(Scene scene, LoadSceneMode mode)
        {
            pInstance.CleanResourceCache();
            LocalizationManager.UpdateSources();
        }

        // PORTED_RVA: 0x6818624
        public T GetAsset<T>(string Name) where T : Object
        {
            T obj = FindAsset(Name) as T;
            if (obj != null)
            {
                return obj;
            }
            return LoadFromResources<T>(Name);
        }

        // PORTED_RVA: 0x8c970e8
        private Object FindAsset(string Name)
        {
            if (Assets != null)
            {
                for (int i = 0, imax = Assets.Length; i < imax; ++i)
                {
                    if (Assets[i] != null && Assets[i].name == Name)
                    {
                        return Assets[i];
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x8c854e0
        public bool HasAsset(Object Obj)
        {
            if (Assets == null)
            {
                return false;
            }
            return Array.IndexOf(Assets, Obj) >= 0;
        }

        // PORTED_RVA: 0x68188f4
        public T LoadFromResources<T>(string Path) where T : Object
        {
            try
            {
                if (string.IsNullOrEmpty(Path))
                {
                    return null;
                }
                if (mResourcesCache.TryGetValue(Path, out Object obj) && obj != null)
                {
                    return obj as T;
                }
                T result = null;
                if (Path.EndsWith("]", StringComparison.OrdinalIgnoreCase))
                {
                    int idx = Path.LastIndexOf("[", StringComparison.OrdinalIgnoreCase);
                    int len = Path.Length - idx - 2;
                    string subName = Path.Substring(idx + 1, len);
                    Path = Path.Substring(0, idx);
                    T[] objs = Resources.LoadAll<T>(Path);
                    for (int i = 0, imax = objs.Length; i < imax; ++i)
                    {
                        if (objs[i].name.Equals(subName))
                        {
                            result = objs[i];
                            break;
                        }
                    }
                }
                else
                {
                    result = Resources.Load(Path, typeof(T)) as T;
                }
                if (result == null)
                {
                    result = LoadFromBundle<T>(Path);
                }
                if (result != null)
                {
                    mResourcesCache[Path] = result;
                }
                return result;
            }
            catch (Exception e)
            {
                Debug.LogErrorFormat("Unable to load {0} '{1}'\nERROR: {2}", typeof(T), Path, e.ToString());
                return null;
            }
        }

        // PORTED_RVA: 0x6818704
        public T LoadFromBundle<T>(string path) where T : Object
        {
            for (int i = 0, imax = mBundleManagers.Count; i < imax; ++i)
            {
                if (mBundleManagers[i] != null)
                {
                    T obj = mBundleManagers[i].LoadFromBundle(path, typeof(T)) as T;
                    if (obj != null)
                    {
                        return obj;
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x8c9707c
        public void CleanResourceCache(bool unloadResources = false)
        {
            mResourcesCache.Clear();
            if (unloadResources)
            {
                Resources.UnloadUnusedAssets();
            }
            CancelInvoke();
        }

        // PORTED_RVA: 0x8c97208
        public ResourceManager()
        {
        }
    }
}
