// PORTED_CLASS: Assets.Core.Any.IdentifiedInstanceCache`2
using System;
using System.Collections.Generic;

namespace Assets.Core.Any
{
    public class IdentifiedInstanceCache<TKey, TValue> where TValue : class
    {
        private readonly Action<TValue> _disposer;
        private Dictionary<TKey, Queue<TValue>> _items;

        // PORTED_RVA: 0x6ca2b94
        public IdentifiedInstanceCache(Action<TValue> disposer)
        {
            _disposer = disposer;
            _items = new Dictionary<TKey, Queue<TValue>>();
        }

        // PORTED_RVA: 0x6ca2c0c
        public TValue Get(TKey id)
        {
            Queue<TValue> pool = GetPool(id);
            if (pool.Count > 0)
            {
                return pool.Dequeue();
            }

            return null;
        }

        // PORTED_RVA: 0x6ca2c58
        public void Release(TKey id, TValue instance)
        {
            GetPool(id).Enqueue(instance);
        }

        // PORTED_RVA: 0x6ca2c9c
        private Queue<TValue> GetPool(TKey id)
        {
            if (!_items.TryGetValue(id, out Queue<TValue> pool))
            {
                pool = new Queue<TValue>();
                _items.Add(id, pool);
            }

            return pool;
        }

        // PORTED_RVA: 0x6ca2d58
        public void Dispose()
        {
            foreach (Queue<TValue> pool in _items.Values)
            {
                foreach (TValue item in pool)
                {
                    _disposer(item);
                }
            }

            _items.Clear();
        }
    }
}
