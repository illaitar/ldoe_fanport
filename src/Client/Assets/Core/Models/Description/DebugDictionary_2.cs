// PORTED_CLASS: Assets.Core.Models.Description.DebugDictionary`2
using System.Collections.Generic;

namespace Assets.Core.Models.Description
{
    public class DebugDictionary<TKey, TValue> : Dictionary<TKey, TValue>
    {
        // PORTED_RVA: 0x82bcb38
        public DebugDictionary()
        {
        }

        // PORTED_RVA: 0x82bcb48
        public DebugDictionary(IDictionary<TKey, TValue> dictionary) : base(dictionary)
        {
        }

        // PORTED_RVA: 0x82bcb58
        protected DebugDictionary(int capacity) : base(capacity)
        {
        }
    }
}
