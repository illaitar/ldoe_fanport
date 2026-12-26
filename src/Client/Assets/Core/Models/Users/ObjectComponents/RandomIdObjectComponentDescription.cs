// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.RandomIdObjectComponentDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class RandomIdObjectComponentDescription : LocationObjectTriggerComponentDescription
    {
        private readonly int _totalSum;
        private readonly List<KeyValuePair<string, int>> _items = new List<KeyValuePair<string, int>>();

        // PORTED_RVA: 0x5fb6b24
        public RandomIdObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IDictionary<string, object> itemsNode = descrNode.GetNode("items");
            foreach (KeyValuePair<string, object> pair in itemsNode)
            {
                string key = pair.Key;
                int weight = itemsNode.GetInt(key, 0);
                _totalSum += weight;
                _items.Add(new KeyValuePair<string, int>(key, weight));
            }
        }

        // PORTED_RVA: 0x5fb6f60
        public string GetRandomId()
        {
            float roll = Random.Range(0f, 1f);
            float cumulative = 0f;
            for (int i = 0; i < _items.Count; i++)
            {
                KeyValuePair<string, int> item = _items[i];
                if (i == _items.Count - 1)
                {
                    return item.Key;
                }
                cumulative += item.Value;
                if (roll <= cumulative / _totalSum)
                {
                    return item.Key;
                }
            }
            return string.Empty;
        }
    }
}
