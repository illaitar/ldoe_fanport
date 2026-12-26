// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.IO.Pools.LRUCachingPool
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Util.IO.Pools
{
    public class LRUCachingPool : global::Com.ForbiddenByte.OSA.Util.IO.Pools.IPool
    {
        public delegate void ObjectDestroyer(object key, object value);

        private class CacheItem
        {
            public object Key { get; set; }
            public object Value { get; set; }

            // PORTED_RVA: 0x9043a74
            public CacheItem()
            {
            }
        }

        private readonly global::System.Collections.Generic.Dictionary<object, global::System.Collections.Generic.LinkedListNode<global::Com.ForbiddenByte.OSA.Util.IO.Pools.LRUCachingPool.CacheItem>> _Cache;
        private readonly global::System.Collections.Generic.LinkedList<global::Com.ForbiddenByte.OSA.Util.IO.Pools.LRUCachingPool.CacheItem> _LruOrderList;
        private readonly global::Com.ForbiddenByte.OSA.Util.IO.Pools.LRUCachingPool.ObjectDestroyer _ObjectDestroyer;
        public int Capacity { get; private set; }

        // PORTED_RVA: 0x90435d0
        public int CurrentCount
        {
            get => _Cache.Count;
        }

        // PORTED_RVA: 0x9043620
        public LRUCachingPool(int capacity, global::Com.ForbiddenByte.OSA.Util.IO.Pools.LRUCachingPool.ObjectDestroyer objectDestroyer = default)
        {
            Capacity = capacity;
            _Cache = new global::System.Collections.Generic.Dictionary<object, global::System.Collections.Generic.LinkedListNode<global::Com.ForbiddenByte.OSA.Util.IO.Pools.LRUCachingPool.CacheItem>>(capacity);
            _LruOrderList = new global::System.Collections.Generic.LinkedList<global::Com.ForbiddenByte.OSA.Util.IO.Pools.LRUCachingPool.CacheItem>();
            _ObjectDestroyer = objectDestroyer;
        }

        // PORTED_RVA: 0x9043724
        public object Get(object key)
        {
            if (!_Cache.TryGetValue(key, out var node))
                return null;

            _LruOrderList.Remove(node);
            _LruOrderList.AddLast(node);
            return node.Value.Value;
        }

        // PORTED_RVA: 0x904380c
        public void Put(object key, object value)
        {
            if (_Cache.TryGetValue(key, out var existing))
            {
                _LruOrderList.Remove(existing);
                _Cache.Remove(key);
            }

            if (_Cache.Count == Capacity)
            {
                var first = _LruOrderList.First;
                _LruOrderList.RemoveFirst();
                _Cache.Remove(first.Value.Key);
                if (_ObjectDestroyer != null)
                    _ObjectDestroyer(first.Value.Key, first.Value.Value);
            }

            var item = new global::Com.ForbiddenByte.OSA.Util.IO.Pools.LRUCachingPool.CacheItem
            {
                Key = key,
                Value = value
            };
            var node = new global::System.Collections.Generic.LinkedListNode<global::Com.ForbiddenByte.OSA.Util.IO.Pools.LRUCachingPool.CacheItem>(item);
            _LruOrderList.AddLast(node);
            _Cache.Add(key, node);
        }

        // PORTED_RVA: 0x9043a7c
        public void Clear()
        {
            if (_ObjectDestroyer != null)
            {
                foreach (var item in _LruOrderList)
                {
                    if (item.Value != null)
                        _ObjectDestroyer(item.Key, item.Value);
                }
            }

            _Cache.Clear();
            _LruOrderList.Clear();
        }
    }
}
