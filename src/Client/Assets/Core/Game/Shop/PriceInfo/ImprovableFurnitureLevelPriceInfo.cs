// PORTED_CLASS: Assets.Core.Game.Shop.PriceInfo.ImprovableFurnitureLevelPriceInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Price;

namespace Assets.Core.Game.Shop.PriceInfo
{
    public class ImprovableFurnitureLevelPriceInfo : PriceInfo<ImprovableFurnitureLevelPrice>
    {
        // PORTED_RVA: 0x48f84c4
        public override string SpriteId => _gameManager.References.InventoryStackViews[_price.StackId].Sprite;

        // PORTED_RVA: 0x48f8540
        public override double Amount => 1.0;

        // PORTED_RVA: 0x48f8548
        public ImprovableFurnitureLevelPriceInfo(GameManager gameManager, ImprovableFurnitureLevelPrice price)
            : base(gameManager, price)
        {
        }
    }
}
