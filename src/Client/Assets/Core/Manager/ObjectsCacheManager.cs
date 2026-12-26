using System.Collections.Generic;
using Assets.Core.GameCache;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Manager
{
    public class ObjectsCacheManager : MonoManagerBase, IObjectsCacheManager
    {
        private GameManager _gameManager;
        private Dictionary<CacheType, IObjectsCacheItem> _items = new Dictionary<CacheType, IObjectsCacheItem>();

        public override IAwaiter<Unit> Init(GameManager manager, IDictionary<string, object> data = null)
        {
            _gameManager = manager;
            Add(CacheType.GUI, ObjectsCacheItem.CreateCacheItem(transform, CacheType.GUI.ToString()));
            return CompletedAwaiter.Default<Unit>();
        }

        public T Take<T>(CacheType cache, string key) where T : IPoolItemObject
        {
            T item = (T)_items[cache].Take(_gameManager.LoadManager, key);
            item.Type = cache;
            return item;
        }

        public async IAwaiter<T> TakeAsync<T>(CacheType cache, string key) where T : IPoolItemObject
        {
            IObjectsCacheItem cacheItem = _items[cache];
            if (cacheItem.HasFreeItem(key))
            {
                return Take<T>(cache, key);
            }

            T item = (T)await cacheItem.TakeAsync(_gameManager.LoadManager, key);
            item.Type = cache;
            return item;
        }

        public bool Contains(CacheType cache, string key)
        {
            return _items.TryGetValue(cache, out IObjectsCacheItem cacheItem) && cacheItem.Contains(key);
        }

        public bool HasFreeItems(CacheType cache, string key)
        {
            return _items.TryGetValue(cache, out IObjectsCacheItem cacheItem) && cacheItem.HasFreeItem(key);
        }

        public void Release(PoolItemController item)
        {
            _items[item.Type].Release(item);
        }

        public void RemoveDestroyedItem(PoolItemController item)
        {
            if (_items.TryGetValue(item.Type, out IObjectsCacheItem cacheItem))
            {
                cacheItem.RemoveDestroyedItem(item);
            }
        }

        public void Add(CacheType cache, IObjectsCacheItem objectsCacheItem)
        {
            _items.Add(cache, objectsCacheItem);
        }

        public void Remove(CacheType cache)
        {
            _items[cache].Dispose();
            _items.Remove(cache);
        }

        public override void Dispose()
        {
            foreach (KeyValuePair<CacheType, IObjectsCacheItem> pair in _items)
            {
                pair.Value.Dispose();
            }

            _items.Clear();
        }
    }
}
