// PORTED_CLASS: Assets.Core.Models.Trader.DynamicPriceItem.DynamicPriceBase
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.Trader.DynamicPriceItem
{
    public abstract class DynamicPriceBase : IDynamicPrice
    {
        protected readonly string _type;

        // PORTED_RVA: 0x5b9a6c8
        protected DynamicPriceBase(IDictionary<string, object> descNode)
        {
            _type = descNode.GetString("type");
        }

        public abstract IInventoryItemOrder GenerateItem(IEntity entity, IArguments arguments);

        // PORTED_RVA: 0x661c160
        protected T BuildTypedDescription<T>(IDictionary<string, object> node)
        {
            return FactoryManager.Factory.Build<T>(node.GetString("type"), node);
        }
    }
}
