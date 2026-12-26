// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.IO.Pools.FIFOCachingPool
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Util.IO.Pools
{
    public class FIFOCachingPool : global::Com.ForbiddenByte.OSA.Util.IO.Pools.IPool
    {
        public delegate void ObjectDestroyer(object key, object value);

        private readonly global::System.Collections.Generic.Queue<object> _Keys;
        private readonly global::System.Collections.Generic.Dictionary<object, object> _Cache;
        private readonly global::Com.ForbiddenByte.OSA.Util.IO.Pools.FIFOCachingPool.ObjectDestroyer _ObjectDestroyer;
        public int Capacity { get; private set; }

        // PORTED_RVA: 0x9042fc8
        public int CurrentCount
        {
            get => _Keys.Count;
        }

        // PORTED_RVA: 0x9043010
        public FIFOCachingPool(int capacity, global::Com.ForbiddenByte.OSA.Util.IO.Pools.FIFOCachingPool.ObjectDestroyer objectDestroyer = default)
        {
            Capacity = capacity;
            _Keys = new global::System.Collections.Generic.Queue<object>(capacity);
            _Cache = new global::System.Collections.Generic.Dictionary<object, object>(capacity);
            _ObjectDestroyer = objectDestroyer;
        }

        // PORTED_RVA: 0x9043118
        public object Get(object key)
        {
            if (_Cache.TryGetValue(key, out object val))
                return val;

            return null;
        }

        // PORTED_RVA: 0x9043190
        public void Put(object key, object value)
        {
            if (CurrentCount == Capacity)
            {
                object oldKey = _Keys.Dequeue();
                object oldVal = _Cache[oldKey];
                _Cache.Remove(oldKey);
                if (_ObjectDestroyer != null)
                    _ObjectDestroyer(oldKey, oldVal);
            }

            _Keys.Enqueue(key);
            _Cache[key] = value;
        }

        // PORTED_RVA: 0x90432d8
        public void Clear()
        {
            if (_ObjectDestroyer != null)
            {
                foreach (var kv in _Cache)
                {
                    if (kv.Value != null)
                        _ObjectDestroyer(kv.Key, kv.Value);
                }
            }

            _Cache.Clear();
        }
    }
}
