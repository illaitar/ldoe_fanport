// PORTED_CLASS: Assets.Core.Game.Shop.PriceInfo.InboxItemPriceInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.PriceInfo
{
    public class InboxItemPriceInfo : PriceInfo<InboxItemPrice>
    {
        private readonly double _priceAmount;

        // PORTED_RVA: 0x48f86a8
        public override string SpriteId
        {
            get
            {
                if (!string.IsNullOrEmpty(_price.CustomPriceSpriteId))
                {
                    return _price.CustomPriceSpriteId;
                }

                ShopInboxItemDescription item = _gameManager.References.ShopInboxItemsDescription.Items[_price.InboxItemId];
                return _gameManager.References.InventoryStackViews[item.StackId].Sprite;
            }
        }

        // PORTED_RVA: 0x48f87a0
        public override double Amount => _priceAmount;

        // PORTED_RVA: 0x48f85a8
        public InboxItemPriceInfo(GameManager gameManager, InboxItemPrice price)
            : base(gameManager, price)
        {
            _priceAmount = price.Amount.Generate(gameManager.Player);
        }
    }
}
