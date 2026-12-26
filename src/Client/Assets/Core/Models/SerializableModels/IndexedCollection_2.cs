// PORTED_CLASS: Assets.Core.Models.SerializableModels.IndexedCollection`2
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.SerializableModels
{
    public abstract class IndexedCollection<T, TContext> : IModel, ISerializableObject, IEnumerable<T>, IEnumerable
        where T : ISerializableObject, IUIdentified, IIdentified, ICacheParams
        where TContext : IIndexedCollectionContext
    {
        public delegate void IndexedCollectionHandler(IndexedCollection<T, TContext> collection, T item);

        private readonly LocationModel _locationModel;
        protected readonly ITsNow _tsNow;
        protected readonly TContext _context;
        private readonly IDictionary<string, T> _items = new Dictionary<string, T>();
        private readonly IDictionary<T, string> _indexes = new Dictionary<T, string>();

        // PORTED_RVA: 0x6cbbb98
        // PORTED_RVA: 0x6cbbc48
        public event IndexedCollectionHandler Added;

        // PORTED_RVA: 0x6cbbcf8
        // PORTED_RVA: 0x6cbbda8
        public event IndexedCollectionHandler Removed;

        // PORTED_RVA: 0x6cbbb90
        public bool IsSerializable => true;

        // PORTED_RVA: 0x6cbc8a0
        public int Count => _items.Count;

        // PORTED_RVA: 0x6cbdabc
        public IEnumerable<T> this[string key] => _items.Values.Where(item => GetItemId(item) == key);

        // PORTED_RVA: 0x6cbdc30
        public IEnumerable<T> Values => _items.Values;

        // PORTED_RVA: 0x6cbdcc0
        public IEnumerable<string> Keys => _items.Keys;

        // PORTED_RVA: 0x6cbbe58
        protected IndexedCollection(LocationModel locationModel, ITsNow tsNow, TContext context, IDictionary<string, object> initNode)
        {
            _locationModel = locationModel;
            _tsNow = tsNow;
            _context = context;
            IDictionary<string, object> itemsNode = initNode.TryGetNode("items");
            foreach (string key in itemsNode.Keys)
            {
                IDictionary<string, object> entryNode = itemsNode.GetNode(key);
                string descriptionId = entryNode.GetString("description_id", "");
                IDictionary<string, object> itemNode = entryNode.GetNode("item");
                IEither<Unit, T> result = BuildItem(key, descriptionId, itemNode);
                if (result.IsRight)
                {
                    T item = result.AsRight;
                    item.SetUId(key);
                    item.InitCacheComponent(locationModel, itemNode);
                    _items.Add(key, item);
                    _indexes.Add(item, key);
                }
            }
        }

        // PORTED_RVA: 0x6cbc674
        public string GetNewUniqueIndex()
        {
            return Guid.NewGuid().ToString();
        }

        protected abstract string GetDescriptionId(T item);

        protected abstract IEither<Unit, T> BuildItem(string uid, string descriptionId, IDictionary<string, object> rawData);

        protected abstract string GetItemId(T item);

        // PORTED_RVA: 0x6cbc6a4
        public T GetItem(string index)
        {
            return _items.TryGetValue(index, out T value) ? value : default;
        }

        // PORTED_RVA: 0x6cbc75c
        public string GetIndex(T item)
        {
            return _indexes[item];
        }

        // PORTED_RVA: 0x6cbc7f8
        public bool TryGetIndex(T item, out string value)
        {
            return _indexes.TryGetValue(item, out value);
        }

        // PORTED_RVA: 0x6cbc92c
        public bool ContainsKey(string key)
        {
            return _items.Values.Any(item => GetItemId(item) == key);
        }

        // PORTED_RVA: 0x6cbcaa0
        public bool Contains(T item)
        {
            return _indexes.ContainsKey(item);
        }

        // PORTED_RVA: 0x6cbcb40
        public string AddItem(string descriptionId)
        {
            string uid = Guid.NewGuid().ToString();
            EmptyRaw emptyNode = EmptyRaw.Default;
            IEither<Unit, T> result = BuildItem(uid, descriptionId, emptyNode);
            if (result.IsRight)
            {
                T item = result.AsRight;
                item.SetUId(uid);
                item.InitCacheComponent(_locationModel, emptyNode);
                _items.Add(uid, item);
                _indexes.Add(item, uid);
                OnItemAdded(item);
                CallAdded(item);
            }
            return uid;
        }

        protected abstract void OnItemAdded(T item);

        protected abstract void OnItemRemoved(T item);

        // PORTED_RVA: 0x6cbcf70
        public string AddItem(T item, string uid = "", IDictionary<string, object> itemNode = null)
        {
            if (string.IsNullOrEmpty(uid))
            {
                uid = Guid.NewGuid().ToString();
            }
            item.SetUId(uid);
            item.InitCacheComponent(_locationModel, itemNode ?? EmptyRaw.Default);
            _items.Add(uid, item);
            _indexes.Add(item, uid);
            OnItemAdded(item);
            CallAdded(item);
            return uid;
        }

        // PORTED_RVA: 0x6cbd29c
        public void AddItems(IEnumerable<T> items)
        {
            foreach (T item in items)
            {
                AddItem(item);
            }
        }

        // PORTED_RVA: 0x6cbd588
        public void AddItems(IEnumerable<string> descriptionIds)
        {
            foreach (string descriptionId in descriptionIds)
            {
                AddItem(descriptionId);
            }
        }

        // PORTED_RVA: 0x6cbd840
        public void RemoveItem(string index)
        {
            T item = _items[index];
            item.ClearCacheComponent(_locationModel);
            _items.Remove(index);
            _indexes.Remove(item);
            OnItemRemoved(item);
            CallRemoved(item);
        }

        // PORTED_RVA: 0x6cbdd50
        public IEnumerator<T> GetEnumerator()
        {
            return _items.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x6cbde6c
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x6cbde7c
        private void CallAdded(T item)
        {
            Added?.Invoke(this, item);
            MarkChanged();
        }

        // PORTED_RVA: 0x6cbdeac
        private void CallRemoved(T item)
        {
            Removed?.Invoke(this, item);
            MarkChanged();
        }

        // PORTED_RVA: 0x6cbdedc
        private static void MarkChanged()
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x6cbdfa4
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKey("items");
            writer.WriteDictionaryStart();
            bool hasPrevious = false;
            foreach (KeyValuePair<string, T> pair in _items)
            {
                if (pair.Value.IsSerializable)
                {
                    if (hasPrevious)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKey(pair.Key);
                    writer.WriteDictionaryStart();
                    writer.WriteKeyValue("description_id", GetDescriptionId(pair.Value));
                    writer.NextValue();
                    writer.WriteKeyValue("item", pair.Value);
                    writer.WriteDictionaryEnd();
                    hasPrevious = true;
                }
            }
            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }
    }
}
