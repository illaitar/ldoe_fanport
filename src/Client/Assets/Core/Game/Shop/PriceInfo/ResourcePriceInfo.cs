// PORTED_CLASS: Assets.Core.Game.Shop.PriceInfo.ResourcePriceInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Price;

namespace Assets.Core.Game.Shop.PriceInfo
{
    public class ResourcePriceInfo : PriceInfo<IResourcePrice>
    {
        // PORTED_RVA: 0x48f88fc
        public ResourcePriceInfo(GameManager gameManager, IResourcePrice price)
            : base(gameManager, price)
        {
        }

        // PORTED_RVA: 0x48f895c
        public override string SpriteId => _gameManager.References.ResourceViewDescriptions[_price.ResourceId].Icon;

        // PORTED_RVA: 0x48f8a48
        public override double Amount => _price.GetAmountValue(_gameManager.Player);
    }
}
