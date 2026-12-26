// PORTED_CLASS: Models.Message.Stalls.GetSoldStallItemsMessage
using System.Collections.Generic;
using Framework.Legacy.Core.Property;

namespace Models.Message.Stalls
{
    public class GetSoldStallItemsMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringSetProperty _items = new StringSetProperty("items");

        // PORTED_RVA: 0x8b255b4
        public GetSoldStallItemsMessage(IEnumerable<string> items) : base("get_sold_stall_items")
        {
            AddProperties();
            foreach (string item in items)
            {
                _items.Add(item);
            }
        }

        // PORTED_RVA: 0x8b25900
        private void AddProperties()
        {
            _data.AddProperty(_items);
        }
    }
}
