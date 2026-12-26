// PORTED_CLASS: Models.Prices.CompositePrice
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.DescriptionReader;
using Models.Rewards;

namespace Models.Prices
{
    public class CompositePrice : SyncPriceDescription, IEnumerable<ISyncPrice>, IEnumerable
    {
        private readonly ISyncPrice[] _prices;

        // PORTED_RVA: 0x8b0a2b4
        public CompositePrice(IDescriptionReader reader)
            : base(reader)
        {
            _prices = reader.GetNode("prices").BuildArray<ISyncPrice>().ToArray();
        }

        // PORTED_RVA: 0x8b0a4f0
        public CompositePrice(ISyncPrice[] prices)
        {
            _prices = prices;
        }

        // PORTED_RVA: 0x8b0a550
        // PORTED_RVA: 0x8b0a638
        // PORTED_RVA: 0x8b0a7c8
        public override bool Check(IEntityContext context)
        {
            return _prices.All(price => price.Check(context));
        }

        // PORTED_RVA: 0x8b0a640
        public override void Pay(IEntityContext context)
        {
            foreach (ISyncPrice price in _prices)
            {
                price.Pay(context);
            }
        }

        // PORTED_RVA: 0x8b0a730
        // PORTED_RVA: 0x8b0a79c
        // PORTED_RVA: 0x8b0a870
        // PORTED_RVA: 0x8b0a874
        // PORTED_RVA: 0x8b0a934
        // PORTED_RVA: 0x8b0a93c
        // PORTED_RVA: 0x8b0a974
        public IEnumerator<ISyncPrice> GetEnumerator()
        {
            foreach (ISyncPrice price in _prices)
            {
                yield return price;
            }
        }

        // PORTED_RVA: 0x8b0a7c4
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
