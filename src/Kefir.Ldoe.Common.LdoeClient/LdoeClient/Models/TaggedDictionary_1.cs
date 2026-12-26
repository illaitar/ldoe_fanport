// PORTED_CLASS: LdoeClient.Models.TaggedDictionary`1
using System.Collections;
using System.Collections.Generic;

namespace LdoeClient.Models
{
    public class TaggedDictionary<T> : ITaggedDictionary<T>, IEnumerable<T>, IEnumerable where T : class, ITaggedModel
    {
        private readonly Dictionary<string, T> _modelsByIndex = new Dictionary<string, T>();

        // PORTED_RVA: 0x7baba84
        public int Count => _modelsByIndex.Count;

        // PORTED_RVA: 0x7babac4
        public T this[string itemId] => _modelsByIndex[itemId];

        // PORTED_RVA: 0x7bab3a4
        public void Add(T model)
        {
            _modelsByIndex.Add(model.Id, model);
        }

        // PORTED_RVA: 0x7bab474
        public void Remove(T model)
        {
            _modelsByIndex.Remove(model.Id);
        }

        // PORTED_RVA: 0x7bab540
        public bool TryGetValue(string id, out T memberModel)
        {
            return _modelsByIndex.TryGetValue(id, out memberModel);
        }

        // PORTED_RVA: 0x7bab560
        public bool TryGetValueByTag(string battleTag, out T memberModel)
        {
            foreach (T value in _modelsByIndex.Values)
            {
                if (battleTag == value.TagModel.BattleTag)
                {
                    memberModel = value;
                    return true;
                }
            }

            memberModel = null;
            return false;
        }

        // PORTED_RVA: 0x7bab800
        public bool ContainsKey(string id)
        {
            return _modelsByIndex.ContainsKey(id);
        }

        // PORTED_RVA: 0x7bab820
        public bool ContainsKeyByTag(string battleTag)
        {
            foreach (T value in _modelsByIndex.Values)
            {
                if (battleTag == value.TagModel.BattleTag)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x7babaa4
        public void Clear()
        {
            _modelsByIndex.Clear();
        }

        // PORTED_RVA: 0x7babae4
        public IEnumerator<T> GetEnumerator()
        {
            return _modelsByIndex.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x7babb54
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x7babb64
        public TaggedDictionary()
        {
        }
    }
}
