// PORTED_CLASS: Assets.Core.Models.Trader.DynamicPriceItem.DurabilityInventoryItemOrder
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.Trader.DynamicPriceItem
{
    public class DurabilityInventoryItemOrder : StackInventoryItemOrder
    {
        private readonly int _amount;
        private readonly float _durability;

        // PORTED_RVA: 0x5b99f80
        public override int Amount => _amount;

        // PORTED_RVA: 0x5b9980c
        public DurabilityInventoryItemOrder(string type, string stackId, int amount, float durability)
            : base(type, stackId)
        {
            _amount = amount;
            _durability = durability;
        }

        // PORTED_RVA: 0x5b99884
        public DurabilityInventoryItemOrder(IDictionary<string, object> descNode)
            : base(descNode)
        {
            _amount = descNode.GetInt("amount");
            _durability = descNode.GetFloat("durability");
        }

        // PORTED_RVA: 0x5b999ac
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", _type);
            writer.NextValue();
            writer.WriteKeyValue("stack_id", _stackId);
            writer.NextValue();
            writer.WriteKeyValue("amount", _amount);
            writer.NextValue();
            writer.WriteKeyValue("durability", _durability);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5b99dd8
        public override bool CheckStackQuality(IInventoryStack stack)
        {
            if (base.CheckStackQuality(stack))
            {
                return GetDurability(stack) >= _durability;
            }
            return false;
        }

        // PORTED_RVA: 0x5b99ec8
        private int GetDurability(IInventoryStack stack)
        {
            if (stack is IDurabilityInventoryStack durabilityStack)
            {
                return durabilityStack.Durability;
            }
            return 0;
        }
    }
}
