// PORTED_CLASS: Assets.Core.Manager.ServerCommands.ShopInboxSyncItemController
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Users;
using Framework.Legacy.Ecs.Resource;
using UnityEngine;

namespace Assets.Core.Manager.ServerCommands
{
    public class ShopInboxSyncItemController
    {
        private readonly ShopInboxSyncObserverDescription _observerDescription;
        private readonly Player _player;
        private readonly IResource _syncResource;

        // PORTED_RVA: 0x57efa4c
        public ShopInboxSyncItemController(ShopInboxSyncObserverDescription observerDescription, Player player)
        {
            _observerDescription = observerDescription;
            _player = player;
            _syncResource = _player.Context.SyncModels.UserModel.Resources[_observerDescription.SyncResourceId];
            if (_syncResource.Amount > 0)
            {
                AddItemToInbox(_syncResource.Amount, false);
            }
        }

        // PORTED_RVA: 0x57f00d4
        public void Attach()
        {
            _syncResource.AmountChanged += OnAmountChanged;
        }

        // PORTED_RVA: 0x57f01c4
        public void Detach()
        {
            _syncResource.AmountChanged -= OnAmountChanged;
        }

        // PORTED_RVA: 0x57f02b8
        private void OnAmountChanged(IResource resource, long oldAmount, long newAmount)
        {
            long num = newAmount - oldAmount;
            if (num > 0)
            {
                AddItemToInbox(num, true);
                return;
            }
            ShopInboxItemDescription shopInboxItemDescription = _player.References.ShopInboxItemsDescription.Items[_observerDescription.InboxItemId];
            IShopInboxItem item = _player.ShopInbox.GetItem(shopInboxItemDescription.Id);
            for (int i = 0; (float)i < Mathf.Abs(num); i++)
            {
                if (item.Count <= 0)
                {
                    break;
                }
                item.Take(_player);
            }
        }

        // PORTED_RVA: 0x57efd5c
        private void AddItemToInbox(long amount, bool isNew)
        {
            ShopInboxItemDescription shopInboxItemDescription = _player.References.ShopInboxItemsDescription.Items[_observerDescription.InboxItemId];
            ShopInboxItemGroupDescription shopInboxItemGroupDescription = _player.References.ShopInboxItemsDescription.Groups[shopInboxItemDescription.GroupId];
            Dictionary<string, object> dictionary = new Dictionary<string, object>
            {
                { "count", amount },
                { "is_new", isNew }
            };
            IShopInboxItem item = FactoryManager.Factory.Build<IShopInboxItem>(shopInboxItemGroupDescription.Type, new object[] { dictionary, shopInboxItemGroupDescription, shopInboxItemDescription });
            _player.ShopInbox.Add(item, _player);
        }
    }
}
