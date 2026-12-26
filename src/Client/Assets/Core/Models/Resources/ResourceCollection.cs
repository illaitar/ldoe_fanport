// PORTED_CLASS: Assets.Core.Models.Resources.ResourceCollection
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.Resources
{
    public class ResourceCollection : IResourceCollection, IDictionary<string, IResource>, ICollection<KeyValuePair<string, IResource>>, IEnumerable<KeyValuePair<string, IResource>>, IEnumerable, IModel, ISerializableObject
    {
        private readonly Dictionary<string, IResource> _data;

        // PORTED_RVA: 0x5c332a0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c332a8
        public ICollection<string> Keys => _data.Keys;

        // PORTED_RVA: 0x5c332f8
        public ICollection<IResource> Values => _data.Values;

        // PORTED_RVA: 0x5c33348
        public int Count => _data.Count;

        // PORTED_RVA: 0x5c33398
        public bool IsReadOnly => false;

        public IResource this[string key]
        {
            // PORTED_RVA: 0x5c33974
            get => _data[key];
            // PORTED_RVA: 0x5c339cc
            set => _data[key] = value;
        }

        // PORTED_RVA: 0x5c333a0
        public ResourceCollection(IEnumerable<IResource> resources)
        {
            _data = resources.ToDictionary(resource => resource.Id, resource => resource);
        }

        // PORTED_RVA: 0x5c3355c
        public ResourceCollection(ResourceCollection collection)
        {
            _data = new Dictionary<string, IResource>(collection._data.Count);
            foreach (KeyValuePair<string, IResource> pair in collection._data)
            {
                _data.Add(pair.Key, pair.Value.Clone());
            }
        }

        // PORTED_RVA: 0x68180bc
        public T Get<T>(string key) where T : IResource
        {
            return (T)_data[key];
        }

        // PORTED_RVA: 0x5c337f4
        public virtual void Add(string key, IResource value)
        {
            _data.Add(key, value);
        }

        // PORTED_RVA: 0x5c3385c
        public bool ContainsKey(string key)
        {
            return _data.ContainsKey(key);
        }

        // PORTED_RVA: 0x5c338b4
        public bool Remove(string key)
        {
            return _data.Remove(key);
        }

        // PORTED_RVA: 0x5c3390c
        public bool TryGetValue(string key, out IResource value)
        {
            return _data.TryGetValue(key, out value);
        }

        // PORTED_RVA: 0x5c33a34
        public IEnumerator<KeyValuePair<string, IResource>> GetEnumerator()
        {
            return _data.GetEnumerator();
        }

        // PORTED_RVA: 0x5c33ac8
        IEnumerator IEnumerable.GetEnumerator()
        {
            return _data.GetEnumerator();
        }

        // PORTED_RVA: 0x5c33acc
        public void Add(KeyValuePair<string, IResource> item)
        {
            Add(item.Key, item.Value);
        }

        // PORTED_RVA: 0x5c33b38
        public void Clear()
        {
            _data.Clear();
        }

        // PORTED_RVA: 0x5c33b88
        public bool Contains(KeyValuePair<string, IResource> item)
        {
            return _data.TryGetValue(item.Key, out IResource value) && value == item.Value;
        }

        // PORTED_RVA: 0x5c33c20
        public void CopyTo(KeyValuePair<string, IResource>[] array, int arrayIndex)
        {
            throw new NotImplementedException();
        }

        // PORTED_RVA: 0x5c33c58
        public bool Remove(KeyValuePair<string, IResource> item)
        {
            return Contains(item) && _data.Remove(item.Key);
        }

        // PORTED_RVA: 0x5c33cd0
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool hasPrev = false;
            foreach (KeyValuePair<string, IResource> pair in _data)
            {
                if (pair.Value.IsSerializable && !pair.Value.IsDefault)
                {
                    if (hasPrev)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKeyValue(pair.Key, pair.Value);
                    hasPrev = true;
                }
            }
            writer.WriteDictionaryEnd();
        }
    }
}
