// PORTED_CLASS: Assets.Core.Models.Trader.DynamicPriceItem.StackDynamicPriceBase
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Trader.DynamicPriceItem
{
    public abstract class StackDynamicPriceBase : DynamicPriceBase
    {
        protected readonly string _stackId;
        protected readonly IAmount _amount;

        // PORTED_RVA: 0x5b9a4a0
        public StackDynamicPriceBase(IDictionary<string, object> descNode)
            : base(descNode)
        {
            _stackId = descNode.GetString("stack_id");
            _amount = BuildTypedDescription<IAmount>(descNode.GetNode("amount"));
        }
    }
}
