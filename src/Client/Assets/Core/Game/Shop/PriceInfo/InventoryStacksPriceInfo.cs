// PORTED_CLASS: Assets.Core.Game.Shop.PriceInfo.InventoryStacksPriceInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Extensions;

namespace Assets.Core.Game.Shop.PriceInfo
{
    public class InventoryStacksPriceInfo : PriceInfo<InventoryStacksPrice>
    {
        private readonly string _stackId;
        private readonly int _amount;

        // PORTED_RVA: 0x48f87a8
        public override string SpriteId => _gameManager.References.InventoryStackViews[_stackId].Sprite;

        // PORTED_RVA: 0x48f881c
        public override double Amount => _amount;

        // PORTED_RVA: 0x48f8828
        public InventoryStacksPriceInfo(GameManager gameManager, InventoryStacksPrice price)
            : base(gameManager, price)
        {
            KeyValuePair<string, IntPrivate> first = _price.Stacks.First();
            _stackId = first.Key;
            _amount = first.Value.GetValue();
        }
    }
}
