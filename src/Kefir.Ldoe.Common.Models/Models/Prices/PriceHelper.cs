// PORTED_CLASS: Models.Prices.PriceHelper
using Models.Rewards;

namespace Models.Prices
{
    public static class PriceHelper
    {
        // PORTED_RVA: 0x8b0a9ec
        public static double ExtractAmount(ISyncPrice price, IEntityContext context)
        {
            if (price is EmptyPrice)
            {
                return 0.0;
            }
            if (price is InfinityPrice)
            {
                return double.MaxValue;
            }
            if (price is ResourcePrice resourcePrice)
            {
                return resourcePrice.Amount.Get(context);
            }
            if (price is CompositePrice compositePrice)
            {
                double num = 0.0;
                foreach (ISyncPrice item in compositePrice)
                {
                    num += ExtractAmount(item, context);
                }
                return num;
            }
            return 0.0;
        }
    }
}
