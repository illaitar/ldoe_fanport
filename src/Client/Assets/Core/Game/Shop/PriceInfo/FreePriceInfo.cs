// PORTED_CLASS: Assets.Core.Game.Shop.PriceInfo.FreePriceInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.Price;

namespace Assets.Core.Game.Shop.PriceInfo
{
    public class FreePriceInfo : PriceInfo<FreePrice>
    {
        // PORTED_RVA: 0x48f8454
        public override string SpriteId => string.Empty;

        // PORTED_RVA: 0x48f846c
        public override double Amount => 0.0;

        // PORTED_RVA: 0x48f8474
        public FreePriceInfo()
            : base(null, null)
        {
        }
    }
}
