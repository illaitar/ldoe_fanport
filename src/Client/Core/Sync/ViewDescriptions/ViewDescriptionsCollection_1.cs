// PORTED_CLASS: Core.Sync.ViewDescriptions.ViewDescriptionsCollection`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Identified;
using UnityEngine;

namespace Core.Sync.ViewDescriptions
{
    public class ViewDescriptionsCollection<T> : ScriptableObject, ISerializationCallbackReceiver, IEnumerable<T>, IEnumerable
        where T : IIdentified
    {
        [SerializeField]
        private List<T> _itemsList;

        private readonly IDictionary<string, T> _items;

        public T this[string key]
        {
            get
            {
                CheckCollection(key);
                return _items[key];
            }
        }

        public void OnBeforeSerialize()
        {
        }

        public void OnAfterDeserialize()
        {
            _items.Clear();
            if (_itemsList != null)
            {
                foreach (T item in _itemsList)
                {
                    if (item != null && item.Id != null)
                    {
                        _items[item.Id] = item;
                    }
                }
            }

            DoAfterSerialize();
        }

        protected virtual void DoAfterSerialize()
        {
        }

        private void CheckCollection(string key)
        {
        }

        public IEnumerator<T> GetEnumerator()
        {
            return _items.Values.GetEnumerator();
        }

        public bool TryGet(string key, out T value)
        {
            if (key == null)
            {
                value = default;
                return false;
            }

            return _items.TryGetValue(key, out value);
        }

        public bool ContainsKey(string key)
        {
            return key != null && _items.ContainsKey(key);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public ViewDescriptionsCollection()
        {
            _items = new Dictionary<string, T>();
        }
    }
}
