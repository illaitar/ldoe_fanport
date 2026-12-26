// PORTED_CLASS: Framework.Legacy.Core.Value.TupleValue
using System.Collections.Generic;
using Framework.Legacy.Core.Stream;

namespace Framework.Legacy.Core.Value
{
    public class TupleValue : CollectionValue
    {
        // PORTED_RVA: 0x88e3e68
        public TupleValue(IList<IValue> items)
            : base(items)
        {
        }

        // PORTED_RVA: 0x88e3e98
        public override void Write(IStream stream)
        {
            stream.BeginTuple((uint)_items.Count);
            foreach (IValue item in _items)
            {
                item.Write(stream);
            }
            stream.EndTuple();
        }

        // PORTED_RVA: 0x88e4308
        public override string ToString()
        {
            return "(" + base.ToString() + ")";
        }
    }
}
