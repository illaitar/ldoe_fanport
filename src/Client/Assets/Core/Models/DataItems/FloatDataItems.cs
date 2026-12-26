// PORTED_CLASS: Assets.Core.Models.DataItems.FloatDataItems
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;

namespace Assets.Core.Models.DataItems
{
    public class FloatDataItems : DataItemsBase<float>
    {
        // PORTED_RVA: 0x5e23068
        public FloatDataItems(IDictionary<string, object> node)
        {
            foreach (string key in node.Keys)
            {
                Add(key, node.GetFloat(key, 0f));
            }
        }

        // PORTED_RVA: 0x5e233dc
        protected override void SerializeItem(ISerializeWriter writer, string key, DataItem<float> value)
        {
            writer.WriteKeyValue(key, value.GetValue());
        }
    }
}
