// PORTED_CLASS: Assets.Core.Game.Shop.PriceInfo.PriceInfo`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Price;

namespace Assets.Core.Game.Shop.PriceInfo
{
    public abstract class PriceInfo<TPrice> : IPriceInfo
        where TPrice : IPrice
    {
        protected readonly GameManager _gameManager;
        protected readonly TPrice _price;

        public abstract string SpriteId { get; }
        public abstract double Amount { get; }

        // PORTED_RVA: 0x771f94c
        protected PriceInfo(GameManager gameManager, TPrice price)
        {
            _gameManager = gameManager;
            _price = price;
        }
    }
}
