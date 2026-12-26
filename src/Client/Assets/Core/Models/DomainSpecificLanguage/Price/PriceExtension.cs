// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.PriceExtension
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public static class PriceExtension
    {
        // PORTED_RVA: 0x450c898
        public static bool TryGetMissingStackId(this IPrice price, IEntity entity, IArguments arguments, out string stackId)
        {
            stackId = null;
            if (price is IInventoryStacksPrice price2)
            {
                return TryGetMissingStackId(price2, entity, out stackId);
            }

            if (price is CompositePrice compositePrice)
            {
                foreach (IPrice price3 in compositePrice.Prices)
                {
                    if (price3.TryGetMissingStackId(entity, arguments, out stackId))
                    {
                        return true;
                    }
                }

                return false;
            }

            if (price is EntityPrice entityPrice)
            {
                return entityPrice.Price.TryGetMissingStackId(GetPriceEntity(entityPrice, entity, arguments), arguments, out stackId);
            }

            if (price is ExternalPrice externalPrice)
            {
                return externalPrice.GetExternalPrice().TryGetMissingStackId(entity, arguments, out stackId);
            }

            if (price is ConditionPrice conditionPrice)
            {
                return conditionPrice.GetPrice(entity, arguments).TryGetMissingStackId(entity, arguments, out stackId);
            }

            return false;
        }

        // PORTED_RVA: 0x450cd10
        private static bool TryGetMissingStackId(IInventoryStacksPrice price, IEntity entity, out string stackId)
        {
            stackId = null;
            foreach (KeyValuePair<string, IntPrivate> stack in price.Stacks)
            {
                if (!price.InventoriesHasEnoughStack(price.GetInventories(entity), stack.Key, stack.Value.GetValue()))
                {
                    stackId = stack.Key;
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x450d180
        private static IEntity GetPriceEntity(EntityPrice price, IEntity entity, IArguments arguments)
        {
            return arguments?.GetObject(price.EntityId) as IEntity ?? entity;
        }
    }
}
