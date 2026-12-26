// PORTED_CLASS: Models.Prices.SyncPriceDescription
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Models.Rewards;

namespace Models.Prices
{
    public abstract class SyncPriceDescription : Identified, ISyncPrice, IIdentified
    {
        // PORTED_RVA: 0x8b0a440
        protected SyncPriceDescription(IDescriptionReader reader)
            : base(reader.Id)
        {
        }

        // PORTED_RVA: 0x8b0a534
        protected SyncPriceDescription()
            : base(string.Empty)
        {
        }

        public abstract bool Check(IEntityContext context);
        public abstract void Pay(IEntityContext context);
    }
}
