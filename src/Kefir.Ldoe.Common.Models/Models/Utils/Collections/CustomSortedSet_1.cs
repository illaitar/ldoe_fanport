// PORTED_CLASS: Models.Utils.Collections.CustomSortedSet`1
using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Identified;

namespace Models.Utils.Collections
{
    public class CustomSortedSet<T> : SortedSet<T>, IEnumerable<T>, IEnumerable where T : IIdentified
    {
        private readonly Dictionary<string, T> _scoresById;
        private readonly List<T> _sortBuffer;

        // PORTED_RVA: 0x82b5328
        public CustomSortedSet(int capacity, IComparer<T> comparer)
            : base(comparer)
        {
            _scoresById = new Dictionary<string, T>(capacity);
            _sortBuffer = new List<T>(capacity);
        }

        // PORTED_RVA: 0x82b53f4
        public new bool Remove(T item)
        {
            if (_scoresById.Remove(item.Id, out T value))
            {
                if (!base.Remove(value))
                {
                    Sort();
                }
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x82b550c
        public bool SafeAddItem(T item)
        {
            if (_scoresById.TryAdd(item.Id, item))
            {
                return base.Add(item);
            }
            return false;
        }

        // PORTED_RVA: 0x82b5610
        public new bool Add(T item)
        {
            return SafeAddItem(item);
        }

        // PORTED_RVA: 0x82b5620
        public override bool Contains(T item)
        {
            return _scoresById.ContainsKey(item.Id);
        }

        // PORTED_RVA: 0x82b56ec
        public bool Contains(string id)
        {
            return _scoresById.ContainsKey(id);
        }

        // PORTED_RVA: 0x82b570c
        public override void Clear()
        {
            _scoresById.Clear();
            base.Clear();
        }

        // PORTED_RVA: 0x82b5754
        public void Sort()
        {
            _sortBuffer.Clear();
            _sortBuffer.AddRange(this);
            Clear();
            foreach (T item in _sortBuffer)
            {
                SafeAddItem(item);
            }
            _sortBuffer.Clear();
        }

        // PORTED_RVA: 0x82b58e4
        public void UpdateItem(string id, Action<T> mutateAction)
        {
            if (_scoresById.TryGetValue(id, out T value))
            {
                Remove(value);
                mutateAction(value);
                SafeAddItem(value);
            }
        }
    }
}
