// PORTED_CLASS: Assets.Core.Models.Extensions.PricesExtensions
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Price;

namespace Assets.Core.Models.Extensions
{
    public static class PricesExtensions
    {
        // PORTED_RVA: 0x679e718
        public static IEnumerable<TPrice> ExtractPrice<TPrice>(this IPrice price) where TPrice : IPrice
        {
            if (price is TPrice typedPrice)
            {
                yield return typedPrice;
                yield break;
            }

            if (price is CompositePrice compositePrice)
            {
                foreach (TPrice item in compositePrice.Prices.ExtractMultiPrices<TPrice>())
                {
                    yield return item;
                }
            }
            else if (price is ConditionPrice conditionPrice)
            {
                foreach (TPrice item in new IPrice[] { conditionPrice.TruePrice, conditionPrice.FalsePrice }.ExtractMultiPrices<TPrice>())
                {
                    yield return item;
                }
            }
            else if (price is ExternalPrice externalPrice)
            {
                foreach (TPrice item in externalPrice.GetExternalPrice().ExtractPrice<TPrice>())
                {
                    yield return item;
                }
            }
            else if (price is EntityPrice entityPrice)
            {
                foreach (TPrice item in entityPrice.Price.ExtractPrice<TPrice>())
                {
                    yield return item;
                }
            }
        }

        // PORTED_RVA: 0x679e618
        private static IEnumerable<TPrice> ExtractMultiPrices<TPrice>(this IEnumerable<IPrice> prices) where TPrice : IPrice
        {
            foreach (IPrice price in prices)
            {
                foreach (TPrice item in price.ExtractPrice<TPrice>())
                {
                    yield return item;
                }
            }
        }
    }
}
