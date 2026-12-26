// PORTED_CLASS: Assets.Core.Models.DataItems.IntDataItems
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;

namespace Assets.Core.Models.DataItems
{
    public class IntDataItems : DataItemsBase<int>
    {
        // PORTED_RVA: 0x5e234b0
        public IntDataItems(IDictionary<string, object> node)
        {
            foreach (string key in node.Keys)
            {
                Add(key, node.GetInt(key, 0));
            }
        }

        // PORTED_RVA: 0x5e23828
        protected override void SerializeItem(ISerializeWriter writer, string key, DataItem<int> value)
        {
            writer.WriteKeyValue(key, value.GetValue());
        }
    }
}
