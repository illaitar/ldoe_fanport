// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxKittenBoxItemLogic
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Cats;
using Assets.Core.Models.Shop.ShopInboxItem;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public class InboxKittenBoxItemLogic : InboxStackableItemLogic
    {
        private readonly ShopInboxKittenBoxItem _kittenBoxItem;

        // PORTED_RVA: 0x49650a0
        public InboxKittenBoxItemLogic(GameManager gameManager, ShopInboxKittenBoxItem inboxItem, InboxItemContainer itemContainer)
            : base(gameManager, inboxItem, itemContainer)
        {
            _kittenBoxItem = inboxItem;
        }

        // PORTED_RVA: 0x496513c
        protected override void OnDraw()
        {
            base.OnDraw();
            if (_itemContainer.CatsRank != null)
            {
                _itemContainer.CatsRank.text = CatsHelper.FormatRankRange(_gameManager.References.CatsDescription, _kittenBoxItem.GenerationDataKey, _gameManager.Player);
                _itemContainer.CatsRank.gameObject.SetActive(true);
            }
        }
    }
}
