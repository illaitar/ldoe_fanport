// PORTED_CLASS: Assets.Core.GameCache.ObjectsCacheItem
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game;
using Assets.Core.Manager;
using Client.Models.References;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.GameCache
{
    public class ObjectsCacheItem : ControllerBase, IObjectsCacheItem
    {
        public List<ObjectPoolController> Cache = new List<ObjectPoolController>();
        [SerializeField]
        private readonly Dictionary<string, ObjectPoolController> _poolControllers = new Dictionary<string, ObjectPoolController>();
        private BundleLoader _bundleLoader;
        private List<string> _loadedAssets = new List<string>();

        // PORTED_RVA: 0x5b54cb8
        public static ObjectsCacheItem CreateCacheItem(Transform parent, string name)
        {
            GameObject gameObject = new GameObject();
            gameObject.name = name + " ObjectsCacheItem";
            ObjectsCacheItem result = gameObject.AddComponent<ObjectsCacheItem>();
            gameObject.transform.SetParent(parent, false);
            return result;
        }

        // PORTED_RVA: 0x5b54d9c
        private void CheckItem(PoolItemController template, ObjectPoolController cache)
        {
            _ = template == null;
        }

        // PORTED_RVA: 0x5b54df8
        public void FillScreenPool()
        {
            foreach (ObjectPoolController item in Cache)
            {
                item.Init(CachedTransform);
                _poolControllers[item.Key] = item;
            }
        }

        // PORTED_RVA: 0x5b54f78
        public IPoolItemObject Take(LoadManager loadManager, string key)
        {
            if (_poolControllers.TryGetValue(key, out ObjectPoolController value))
            {
                return value.Take(loadManager);
            }
            PoolKeeperItemDescription poolKeeperItemDescription = References.Instance.PoolKeeperItems[key];
            if (_bundleLoader == null)
            {
                _bundleLoader = loadManager.GetLoader(LoaderType.Pool);
            }
            GameObject original = _bundleLoader.Get<GameObject>(poolKeeperItemDescription.AddressablesPath);
            _loadedAssets.Add(poolKeeperItemDescription.AddressablesPath);
            PoolItemController component = global::UnityEngine.Object.Instantiate(original).GetComponent<PoolItemController>();
            component.Key = key;
            component.DestroyOnRelease = true;
            return component;
        }

        // PORTED_RVA: 0x5b551d4
        public async IAwaiter<IPoolItemObject> TakeAsync(LoadManager loadManager, string key)
        {
            if (_poolControllers.TryGetValue(key, out ObjectPoolController value))
            {
                return await value.TakeAsync(loadManager);
            }
            PoolKeeperItemDescription poolKeeperItemDescription = References.Instance.PoolKeeperItems[key];
            if (_bundleLoader == null)
            {
                _bundleLoader = loadManager.GetLoader(LoaderType.Pool);
            }
            GameObject original = await _bundleLoader.GetAsync<GameObject>(poolKeeperItemDescription.AddressablesPath);
            _loadedAssets.Add(poolKeeperItemDescription.AddressablesPath);
            PoolItemController component = (await global::UnityEngine.Object.InstantiateAsync(original))[0].GetComponent<PoolItemController>();
            component.Key = key;
            component.DestroyOnRelease = true;
            return component;
        }

        // PORTED_RVA: 0x5b552d4
        public bool Contains(string key)
        {
            return _poolControllers.ContainsKey(key);
        }

        // PORTED_RVA: 0x5b5532c
        public bool HasFreeItem(string key)
        {
            if (!_poolControllers.TryGetValue(key, out ObjectPoolController value))
            {
                return false;
            }
            return value.HasFreeItems();
        }

        // PORTED_RVA: 0x5b553b4
        public void Release(PoolItemController item)
        {
            if (item.DestroyOnRelease)
            {
                global::UnityEngine.Object.Destroy(item.gameObject);
            }
            else
            {
                _poolControllers[item.Key].Release(item);
            }
        }

        // PORTED_RVA: 0x5b55470
        public void RemoveFromPool(string key, int count)
        {
            _poolControllers[key].Remove(count);
        }

        // PORTED_RVA: 0x5b554e0
        public override void Dispose()
        {
            foreach (string loadedAsset in _loadedAssets)
            {
                _bundleLoader.ReleaseAsset(loadedAsset);
            }
            _loadedAssets.Clear();
            foreach (KeyValuePair<string, ObjectPoolController> poolController in _poolControllers)
            {
                poolController.Value.Dispose();
            }
            _poolControllers.Clear();
        }

        // PORTED_RVA: 0x5b5578c
        public void RemoveDestroyedItem(PoolItemController item)
        {
            if (_poolControllers.TryGetValue(item.Key, out ObjectPoolController value))
            {
                value.Remove(item);
            }
        }

        // PORTED_RVA: 0x5b55810
        public ObjectsCacheItem()
        {
        }
    }
}
