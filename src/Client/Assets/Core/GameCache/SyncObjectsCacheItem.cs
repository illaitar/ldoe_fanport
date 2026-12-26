// PORTED_CLASS: Assets.Core.GameCache.SyncObjectsCacheItem
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Core.Sync.ViewDescriptions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Core.GameCache
{
    public class SyncObjectsCacheItem : IObjectsCacheItem
    {
        private readonly Transform _poolTransform;
        private readonly List<ObjectPoolController> _cache;
        private readonly SyncPoolViewDescriptions _poolViewDescriptions;
        private readonly string _sceneName;
        private readonly Dictionary<string, ObjectPoolController> _poolControllers = new Dictionary<string, ObjectPoolController>();
        private string _parentPath;

        // PORTED_RVA: 0x5b567d0
        public SyncObjectsCacheItem(Transform poolTransform, SyncPoolViewDescriptions poolViewDescriptions, string sceneName)
        {
            _poolTransform = poolTransform;
            _poolViewDescriptions = poolViewDescriptions;
            _sceneName = sceneName;
            _cache = new List<ObjectPoolController>();
        }

        // PORTED_RVA: 0x5b568f0
        public void SetParent(string parentPath)
        {
            _parentPath = parentPath;
        }

        // PORTED_RVA: 0x5b568f8
        public void FillCache(Dictionary<string, int> dictionary)
        {
            foreach (KeyValuePair<string, int> item in dictionary)
            {
                _cache.Add(CreatePoolObject(item.Key, item.Value));
            }
        }

        // PORTED_RVA: 0x5b56ac4
        private ObjectPoolController CreatePoolObject(string key, int count)
        {
            SyncPoolItemViewDescription syncPoolItemViewDescription = _poolViewDescriptions[key];
            Scene sceneByName = SceneManager.GetSceneByName(_sceneName);
            string fullName = string.IsNullOrEmpty(_parentPath) ? syncPoolItemViewDescription.ParentPath : _parentPath;
            Transform transform = FindObjectOnSceneByName(sceneByName, fullName).transform;
            ObjectPoolController objectPoolController = new ObjectPoolController();
            objectPoolController.InitDynamic(syncPoolItemViewDescription, count, transform);
            return objectPoolController;
        }

        // PORTED_RVA: 0x5b56f78
        public void FillScreenPool()
        {
            foreach (ObjectPoolController item in _cache)
            {
                AddToPool(item);
            }
        }

        // PORTED_RVA: 0x5b57110
        public bool Contains(string key)
        {
            return _poolControllers.ContainsKey(key);
        }

        // PORTED_RVA: 0x5b57168
        public IPoolItemObject Take(LoadManager loadManager, string key)
        {
            if (!_poolControllers.TryGetValue(key, out ObjectPoolController value))
            {
                value = CreatePoolObject(key, 1);
                AddToPool(value);
            }
            return value.Take(loadManager);
        }

        // PORTED_RVA: 0x5b5720c
        public async IAwaiter<IPoolItemObject> TakeAsync(LoadManager loadManager, string key)
        {
            if (!_poolControllers.TryGetValue(key, out ObjectPoolController value))
            {
                value = CreatePoolObject(key, 1);
                AddToPool(value);
                return await value.TakeAsync(loadManager);
            }
            return await value.TakeAsync(loadManager);
        }

        // PORTED_RVA: 0x5b57308
        public void Release(PoolItemController item)
        {
            if (_poolControllers.TryGetValue(item.Key, out ObjectPoolController value))
            {
                value.Release(item);
            }
        }

        // PORTED_RVA: 0x5b570a4
        private void AddToPool(ObjectPoolController item)
        {
            item.Init(_poolTransform);
            _poolControllers[item.Key] = item;
        }

        // PORTED_RVA: 0x5b5738c
        public bool HasFreeItem(string key)
        {
            if (!_poolControllers.TryGetValue(key, out ObjectPoolController value))
            {
                return false;
            }
            return value.HasFreeItems();
        }

        // PORTED_RVA: 0x5b57414
        public void RemoveFromPool(string key, int count)
        {
            if (_poolControllers.TryGetValue(key, out ObjectPoolController value))
            {
                value.Remove(count);
            }
        }

        // PORTED_RVA: 0x5b56be8
        private GameObject FindObjectOnSceneByName(Scene scene, string fullName)
        {
            try
            {
                string[] names = fullName.Split('/');
                GameObject gameObject = scene.GetRootGameObjects().FirstOrDefault((GameObject o) => o.name.Equals(names[0]));
                for (int i = 1; i < names.Length; i++)
                {
                    gameObject = gameObject.GetComponentsInChildren<Transform>(true).First((Transform o) => o.name.Equals(names[i])).gameObject;
                }
                return gameObject;
            }
            catch
            {
                throw new Exception("GameObject with name " + fullName + " does not exists on scene " + scene.name);
            }
        }

        // PORTED_RVA: 0x5b574a8
        public void Dispose()
        {
            foreach (KeyValuePair<string, ObjectPoolController> poolController in _poolControllers)
            {
                poolController.Value.Dispose();
            }
            _poolControllers.Clear();
            _cache.Clear();
            _parentPath = null;
        }

        // PORTED_RVA: 0x5b57658
        public void RemoveDestroyedItem(PoolItemController item)
        {
            if (_poolControllers.TryGetValue(item.Key, out ObjectPoolController value))
            {
                value.Remove(item);
            }
        }
    }
}
