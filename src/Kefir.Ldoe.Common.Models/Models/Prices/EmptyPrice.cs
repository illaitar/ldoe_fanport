// PORTED_CLASS: Models.Prices.EmptyPrice
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Prices
{
    public class EmptyPrice : SyncPriceDescription
    {
        // PORTED_RVA: 0x8b0a97c
        public EmptyPrice(IDescriptionReader reader)
            : base(reader)
        {
        }

        // PORTED_RVA: 0x8b0a980
        public EmptyPrice()
        {
        }

        // PORTED_RVA: 0x8b0a99c
        public override bool Check(IEntityContext context)
        {
            return true;
        }

        // PORTED_RVA: 0x8b0a9a4
        public override void Pay(IEntityContext context)
        {
        }
    }
}
