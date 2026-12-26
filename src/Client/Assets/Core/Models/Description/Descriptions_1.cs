// PORTED_CLASS: Assets.Core.Models.Description.Descriptions`1
using System.Collections.Generic;

namespace Assets.Core.Models.Description
{
    public class Descriptions<TBase> : DebugDictionary<string, TBase>
    {
        // PORTED_RVA: 0x62afc64
        public T Get<T>(string key) where T : TBase
        {
            return (T)this[key];
        }

        // PORTED_RVA: 0x82c9158
        public Descriptions(int capacity) : base(capacity)
        {
        }

        // PORTED_RVA: 0x82c9168
        public Descriptions()
        {
        }

        // PORTED_RVA: 0x82c9178
        public Descriptions(IDictionary<string, TBase> dictionary) : base(dictionary)
        {
        }
    }
}
