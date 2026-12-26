// PORTED_CLASS: Assets.Core.Manager.ServerCommands.ShopInboxSyncItemsController
using System.Collections.Generic;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Users;

namespace Assets.Core.Manager.ServerCommands
{
    public class ShopInboxSyncItemsController : IShopInboxSyncItemsController
    {
        private Player _player;
        private List<ShopInboxSyncItemController> _items;

        // PORTED_RVA: 0x57f0514
        public void Init(Player player)
        {
            _player = player;
            _items = new List<ShopInboxSyncItemController>();
            Attach();
        }

        // PORTED_RVA: 0x57f05ac
        private void Attach()
        {
            List<ShopInboxSyncObserverDescription> syncObserversDescriptions = _player.ShopInbox.Description.SyncObserversDescriptions;
            for (int i = 0; i < syncObserversDescriptions.Count; i++)
            {
                ShopInboxSyncItemController shopInboxSyncItemController = new ShopInboxSyncItemController(syncObserversDescriptions[i], _player);
                _items.Add(shopInboxSyncItemController);
                shopInboxSyncItemController.Attach();
            }
        }

        // PORTED_RVA: 0x57f078c
        public void Dispose()
        {
            for (int i = 0; i < _items.Count; i++)
            {
                _items[i].Detach();
            }
        }

        // PORTED_RVA: 0x57f0814
        public ShopInboxSyncItemsController()
        {
        }
    }
}
