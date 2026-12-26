// PORTED_CLASS: Assets.Core.Models.DataItems.SbyteDataItems
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;

namespace Assets.Core.Models.DataItems
{
    public class SbyteDataItems : DataItemsBase<sbyte>
    {
        // PORTED_RVA: 0x5e238f4
        public SbyteDataItems(IDictionary<string, object> node)
        {
            foreach (string key in node.Keys)
            {
                Add(key, (sbyte)node.GetInt(key, 0));
            }
        }

        // PORTED_RVA: 0x5e23c6c
        protected override void SerializeItem(ISerializeWriter writer, string key, DataItem<sbyte> value)
        {
            writer.WriteKeyValue(key, (int)value.GetValue());
        }
    }
}
