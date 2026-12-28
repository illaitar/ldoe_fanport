// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider.InboxItemControllerDataProvider
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Shop.View;
using Client.Models.References;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider
{
    public class InboxItemControllerDataProvider : IInboxItemControllerDataProvider
    {
        private readonly IShopInboxItem _item;
        private readonly ShopInboxItemViewDescription _itemViewDescription;

        // PORTED_RVA: 0x4967874
        // PORTED_RVA: 0x4967910
        public event InboxItemControllerDataProviderAmountHandler AmountChanged;

        // PORTED_RVA: 0x49679ac
        // PORTED_RVA: 0x4967a48
        public event InboxItemControllerDataProviderTsHandler TsChanged;

        // PORTED_RVA: 0x4967e04
        public bool IsNew => _item.IsNew;

        // PORTED_RVA: 0x4967f68
        public IShopInboxItem Item => _item;

        // PORTED_RVA: 0x4967f70
        public bool IsOnTop => _itemViewDescription.IsOnTop;

        // PORTED_RVA: 0x4967f88
        public int TopPriority => _itemViewDescription.TopPriority;

        // PORTED_RVA: 0x4967fa0
        public string CachedObjectName => _itemViewDescription.CachedObjectName;

        // PORTED_RVA: 0x4967fd0
        public double StartTs => _item.StartTs;

        // PORTED_RVA: 0x4968074
        public string ItemId => _item.Description.Id;

        // PORTED_RVA: 0x4967ae4
        public InboxItemControllerDataProvider(IShopInboxItem item, References references)
        {
            _item = item;
            _itemViewDescription = references.ShopInboxItemsViewDescriptions[_item.Description.Id];
        }

        // PORTED_RVA: 0x4967bfc
        public void Attach()
        {
            _item.Changed += OnItemChanged;
        }

        // PORTED_RVA: 0x4967cec
        private void OnItemChanged(IShopInboxItem item, int oldValue, int newValue)
        {
            AmountChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x4967d10
        public void Detach()
        {
            _item.Changed -= OnItemChanged;
        }

        // PORTED_RVA: 0x4967ea8
        public double ExpiringTs(GameManager manager)
        {
            return _item.GetExpiringTs(manager.Player);
        }

        // PORTED_RVA: 0x4967fb8
        public ICollection<string> GetItemTags(GameManager manager)
        {
            return _itemViewDescription.GetItemTags(manager);
        }

        // PORTED_RVA: 0x4968124
        public bool IsExpirable(GameManager manager)
        {
            return _item.IsExpirable(manager.Player);
        }
    }
}
