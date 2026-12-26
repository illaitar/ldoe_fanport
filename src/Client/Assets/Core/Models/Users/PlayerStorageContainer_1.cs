// PORTED_CLASS: Assets.Core.Models.Users.PlayerStorageContainer`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users
{
    public abstract class PlayerStorageContainer<T> where T : class, IPlayerStorageItem
    {
        private readonly PlayerStorageModel _storage;
        private readonly Dictionary<string, T> _repository;

        // PORTED_RVA: 0x76fa42c
        protected IReadOnlyDictionary<string, T> Repository => _repository;

        // PORTED_RVA: 0x76fa434
        protected PlayerStorageContainer(PlayerStorageModel storage)
        {
            _storage = storage;
            _repository = new Dictionary<string, T>();
        }

        // PORTED_RVA: 0x76fa4ac
        public void Init()
        {
            foreach (string key in _storage.PropertiesNode.Keys)
            {
                GetOrCreateItem(key, _storage.PropertiesNode.GetNode(key));
            }
            foreach (T item in _repository.Values)
            {
                UpdateItemInStorage(item);
            }
            OnInit();
        }

        // PORTED_RVA: 0x76fa74c
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x76fa750
        protected T GetOrCreateItem(string id, IDictionary<string, object> initNode = null)
        {
            if (_repository.TryGetValue(id, out T item))
            {
                return item;
            }
            initNode ??= EmptyRaw.Default;
            item = CreateItem(id, initNode);
            item.Changed += UpdateItemInStorage;
            _repository.Add(id, item);
            return item;
        }

        protected abstract T CreateItem(string id, IDictionary<string, object> initNode);

        // PORTED_RVA: 0x76fa918
        protected bool RemoveItem(string id, out T item)
        {
            if (!_repository.Remove(id, out item))
            {
                return false;
            }
            item.Changed -= UpdateItemInStorage;
            return _storage.RemoveProperty(id);
        }

        // PORTED_RVA: 0x76faa58
        private void UpdateItemInStorage(IPlayerStorageItem item)
        {
            if (item.IsSerializable)
            {
                _storage.SetProperty(item.Id, item);
            }
            else
            {
                _storage.RemoveProperty(item.Id);
            }
        }
    }
}
