// PORTED_CLASS: Assets.Core.Models.Trader.DynamicPriceItem.LimitedStackDynamicPrice
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.Trader.DynamicPriceItem
{
    public class LimitedStackDynamicPrice : StackDynamicPriceBase
    {
        // PORTED_RVA: 0x5b9a754
        public LimitedStackDynamicPrice(IDictionary<string, object> descNode)
            : base(descNode)
        {
        }

        // PORTED_RVA: 0x5b9a758
        public override IInventoryItemOrder GenerateItem(IEntity entity, IArguments arguments)
        {
            int amount = (int)_amount.Generate(entity, arguments);
            return new LimitedStackInventoryItemOrder("limited", _stackId, amount);
        }
    }
}
