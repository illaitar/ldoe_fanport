// PORTED_CLASS: Framework.Legacy.Core.Value.ListValue
using System.Collections.Generic;
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class ListValue : CollectionValue
    {
        // PORTED_RVA: 0x88e2100
        public ListValue(IList<IValue> items)
            : base(items)
        {
        }

        // PORTED_RVA: 0x88e2130
        public override void Write(IStream stream)
        {
            stream.BeginList((uint)_items.Count);
            foreach (IValue item in _items)
            {
                item.Write(stream);
            }
            stream.EndList();
        }

        // PORTED_RVA: 0x88e25a0
        public override string ToString()
        {
            return "[" + base.ToString() + "]";
        }
    }
}
