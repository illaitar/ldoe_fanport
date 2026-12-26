// PORTED_CLASS: LdoeClient.Models.BaseUsersModel`1
using System;
using System.Collections;
using System.Collections.Generic;

namespace LdoeClient.Models
{
    public abstract class BaseUsersModel<T> : IBaseUsersModel<T>, IEnumerable<T>, IEnumerable
        where T : class, ITaggedModel
    {
        protected readonly ITaggedDictionary<T> _taggedDictionary = new TaggedDictionary<T>();
        private bool _isInited;

        // PORTED_RVA: 0x7f9e8ac
        // PORTED_RVA: 0x7f9e948
        public event Action Inited;

        // PORTED_RVA: 0x7f9e9e4
        // PORTED_RVA: 0x7f9ea80
        public event Action Cleared;

        // PORTED_RVA: 0x7f9eb1c
        // PORTED_RVA: 0x7f9ebcc
        public event Action<T> Added;

        // PORTED_RVA: 0x7f9ec7c
        // PORTED_RVA: 0x7f9ed2c
        public event Action<T> Removed;

        // PORTED_RVA: 0x7f9f7bc
        public int Count => _taggedDictionary.Count;

        // PORTED_RVA: 0x7f9eddc
        protected void Init()
        {
            if (!_isInited)
            {
                _isInited = true;
                InnerInit();
                Inited?.Invoke();
            }
        }

        // PORTED_RVA: 0x7f9ee28
        public bool IsMemberByName(string name, long index)
        {
            foreach (T item in _taggedDictionary)
            {
                if (item.TagModel.Name == name && item.TagModel.Index == index)
                {
                    return true;
                }
            }

            return false;
        }

        protected abstract void InnerInit();

        // PORTED_RVA: 0x7f9f2fc
        protected void OnAdded(T model)
        {
            _taggedDictionary.Add(model);
            Added?.Invoke(model);
        }

        // PORTED_RVA: 0x7f9f3c4
        protected void OnRemoved(T model)
        {
            _taggedDictionary.Remove(model);
            Removed?.Invoke(model);
        }

        // PORTED_RVA: 0x7f9f490
        public bool TryGetValue(string id, out T model)
        {
            return _taggedDictionary.TryGetValue(id, out model);
        }

        // PORTED_RVA: 0x7f9f538
        public bool TryGetValueByTag(string battleTag, out T model)
        {
            return _taggedDictionary.TryGetValueByTag(battleTag, out model);
        }

        // PORTED_RVA: 0x7f9f5e0
        public bool ContainsKey(string id)
        {
            return _taggedDictionary.ContainsKey(id);
        }

        // PORTED_RVA: 0x7f9f680
        public bool ContainsKeyByTag(string battleTag)
        {
            return _taggedDictionary.ContainsKeyByTag(battleTag);
        }

        // PORTED_RVA: 0x7f9f720
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x7f9f730
        public IEnumerator<T> GetEnumerator()
        {
            return _taggedDictionary.GetEnumerator();
        }

        // PORTED_RVA: 0x7f9f84c
        public virtual void Clear()
        {
            _isInited = false;
            _taggedDictionary.Clear();
            Cleared?.Invoke();
        }

        // PORTED_RVA: 0x7f9f910
        protected BaseUsersModel()
        {
        }
    }
}
