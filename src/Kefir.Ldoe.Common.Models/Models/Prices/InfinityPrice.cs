// PORTED_CLASS: Models.Prices.InfinityPrice
using System;
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Prices
{
    public class InfinityPrice : SyncPriceDescription
    {
        // PORTED_RVA: 0x8b0a9a8
        public InfinityPrice(IDescriptionReader reader)
            : base(reader)
        {
        }

        // PORTED_RVA: 0x8b0a9ac
        public override bool Check(IEntityContext context)
        {
            return false;
        }

        // PORTED_RVA: 0x8b0a9b4
        public override void Pay(IEntityContext context)
        {
            throw new NotImplementedException();
        }
    }
}
