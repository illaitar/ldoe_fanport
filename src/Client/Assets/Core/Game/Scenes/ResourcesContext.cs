// PORTED_CLASS: Assets.Core.Game.Scenes.ResourcesContext
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Core.Game.Scenes
{
    public class ResourcesContext : IResourcesContext
    {
        private Dictionary<string, Type> _resourcesToLoad = new Dictionary<string, Type>();
        private Dictionary<string, Object> _loadedResources = new Dictionary<string, Object>();

        // PORTED_RVA: 0x681dd48
        public void AddResourceToLoad<T>(string path) where T : Object
        {
            _resourcesToLoad[path] = typeof(T);
        }

        // PORTED_RVA: 0x4828090
        public IEnumerator LoadAllResourcesAsync()
        {
            foreach (KeyValuePair<string, Type> pair in _resourcesToLoad)
            {
                if (!_loadedResources.ContainsKey(pair.Key))
                {
                    _loadedResources.Add(pair.Key, Resources.Load(pair.Key, pair.Value));
                }
            }

            yield return null;
        }

        // PORTED_RVA: 0x681dddc
        public T GetLoadedResource<T>(string path) where T : Object
        {
            return (T)_loadedResources[path];
        }

        // PORTED_RVA: 0x4828124
        public void Dispose()
        {
            _resourcesToLoad = null;
            _loadedResources = null;
        }

        // PORTED_RVA: 0x482814c
        public ResourcesContext()
        {
        }
    }
}
