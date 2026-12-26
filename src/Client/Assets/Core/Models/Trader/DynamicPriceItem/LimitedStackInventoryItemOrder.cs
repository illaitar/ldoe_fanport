// PORTED_CLASS: Assets.Core.Models.Trader.DynamicPriceItem.LimitedStackInventoryItemOrder
using System.Collections.Generic;
using Assets.Core.Any;
using Extensions;

namespace Assets.Core.Models.Trader.DynamicPriceItem
{
    public class LimitedStackInventoryItemOrder : StackInventoryItemOrder
    {
        private readonly int _amount;

        // PORTED_RVA: 0x5b9a428
        public override int Amount => _amount;

        // PORTED_RVA: 0x5b9a04c
        public LimitedStackInventoryItemOrder(string type, string stackId, int amount)
            : base(type, stackId)
        {
            _amount = amount;
        }

        // PORTED_RVA: 0x5b9a070
        public LimitedStackInventoryItemOrder(IDictionary<string, object> descNode)
            : base(descNode)
        {
            _amount = descNode.GetInt("amount");
        }

        // PORTED_RVA: 0x5b9a0e0
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", _type);
            writer.NextValue();
            writer.WriteKeyValue("stack_id", _stackId);
            writer.NextValue();
            writer.WriteKeyValue("amount", _amount);
            writer.WriteDictionaryEnd();
        }
    }
}
