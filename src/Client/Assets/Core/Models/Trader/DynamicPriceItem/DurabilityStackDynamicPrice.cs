// PORTED_CLASS: Assets.Core.Models.Trader.DynamicPriceItem.DurabilityStackDynamicPrice
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.Trader.DynamicPriceItem
{
    public class DurabilityStackDynamicPrice : StackDynamicPriceBase
    {
        private readonly float _durability;

        // PORTED_RVA: 0x5b9a430
        public DurabilityStackDynamicPrice(IDictionary<string, object> descNode)
            : base(descNode)
        {
            _durability = descNode.GetFloat("durability");
        }

        // PORTED_RVA: 0x5b9a58c
        public override IInventoryItemOrder GenerateItem(IEntity entity, IArguments arguments)
        {
            int amount = (int)_amount.Generate(entity, arguments);
            return new DurabilityInventoryItemOrder("durability", _stackId, amount, _durability);
        }
    }
}
