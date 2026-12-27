// PORTED_CLASS: Assets.Core.Game.Shop.PriceInfo.EntityPriceInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Price;

namespace Assets.Core.Game.Shop.PriceInfo
{
    public class EntityPriceInfo : PriceInfo<EntityPrice>
    {
        private readonly IPriceInfo _priceInfo;

        // PORTED_RVA: 0x48f8310
        public override string SpriteId => _priceInfo.SpriteId;

        // PORTED_RVA: 0x48f83b0
        public override double Amount => _priceInfo.Amount;

        // PORTED_RVA: 0x48f8114
        public EntityPriceInfo(GameManager gameManager, EntityPrice price)
            : base(gameManager, price)
        {
            _priceInfo = FactoryManager.Factory.Build<IPriceInfo>(price.Price.Type, new object[] { gameManager, price.Price });
        }
    }
}
