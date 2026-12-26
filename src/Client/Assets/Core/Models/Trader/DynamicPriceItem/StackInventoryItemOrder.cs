// PORTED_CLASS: Assets.Core.Models.Trader.DynamicPriceItem.StackInventoryItemOrder
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.Trader.DynamicPriceItem
{
    public abstract class StackInventoryItemOrder : InventoryItemOrderBase
    {
        protected readonly string _stackId;

        // PORTED_RVA: 0x5b9a88c
        public override string ItemId => _stackId;

        // PORTED_RVA: 0x5b99840
        protected StackInventoryItemOrder(string type, string stackId)
            : base(type)
        {
            _stackId = stackId;
        }

        // PORTED_RVA: 0x5b99920
        protected StackInventoryItemOrder(IDictionary<string, object> descNode)
            : base(descNode)
        {
            _stackId = descNode.GetString("stack_id");
        }

        // PORTED_RVA: 0x5b99e1c
        public override bool CheckStackQuality(IInventoryStack stack)
        {
            return stack.Id == _stackId;
        }
    }
}
