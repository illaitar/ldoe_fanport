// PORTED_CLASS: Assets.Core.Game.Dialogs.CurrencyView.ClientGachaCurrencyInfo
using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.Views.Gacha;
using Assets.Core.Manager;
using Assets.Core.Models.Shop.ShopGacha;
using Assets.Core.Models.Shop.ShopInbox;
using Assets.Core.Models.Shop.ShopInboxItem;
using Assets.Core.Models.Sync;

namespace Assets.Core.Game.Dialogs.CurrencyView
{
    public sealed class ClientGachaCurrencyInfo : CurrencyViewInfoBase
    {
        private readonly IShopDotaGacha _gachaModel;
        private IShopInboxItem _inboxItem;

        // PORTED_RVA: 0x521071c
        // PORTED_RVA: 0x52107b8
        public override event Action Changed;

        // PORTED_RVA: 0x5210854
        public ClientGachaCurrencyInfo(GameManager manager, CurrencyViewDescription currencyViewDescription)
            : base(manager, currencyViewDescription)
        {
            _gachaModel = _manager.Player.ShopDotaGachas[_currencyViewDescription.CurrencyId];
            _inboxItem = _manager.Player.ShopInbox.GetItem(_gachaModel.Description.InboxItemId);
        }

        // PORTED_RVA: 0x5210acc
        private void OnInboxItemChanged(IShopInboxItem item, int oldvalue, int newvalue)
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5210ae8
        private void OnAmountChanged(List<int> mainRewardIndexes, List<int> additionalRewardIndexes)
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5210b04
        public override string GetAmountText()
        {
            IShopInboxItem item = _manager.Player.ShopInbox.GetItem(_gachaModel.Description.InboxItemId);
            if (item != null && item.Check(_manager.Player))
            {
                return string.Format("{0}", item.Count);
            }
            return "0";
        }

        // PORTED_RVA: 0x5210e0c
        public override double GetAmount()
        {
            IShopInboxItem item = _manager.Player.ShopInbox.GetItem(_gachaModel.Description.InboxItemId);
            if (item != null && item.Check(_manager.Player))
            {
                return item.Count;
            }
            return 0.0;
        }

        // PORTED_RVA: 0x52110c0
        private void OnInboxItemAdded(IShopInbox inbox, IShopInboxItem item)
        {
            if (item.Description.Id == _gachaModel.Description.InboxItemId)
            {
                _manager.Player.ShopInbox.ItemAdded -= OnInboxItemAdded;
                _inboxItem = item;
                _inboxItem.Changed += OnInboxItemChanged;
                _inboxItem.Ended += OnGachaInboxItemEnded;
                Changed?.Invoke();
            }
        }

        // PORTED_RVA: 0x52114d8
        public override string GetIcon()
        {
            string id = _gachaModel.Description.Id;
            if (_manager.References.ShopDotaGachasViewDescriptions.TryGetValue(id, out ShopDotaGachaViewDescription dotaView))
            {
                return dotaView.InboxSprite;
            }
            if (_manager.References.SyncGachaViewDescriptions.TryGetValue(id, out SyncGachaViewDescription syncView))
            {
                return syncView.InboxSprite;
            }
            if (_manager.References.ShopGachasViewDescriptions.TryGetValue(id, out ShopGachaViewDescription gachaView))
            {
                return gachaView.InboxSprite;
            }
            if (_manager.References.ShopPoolGachasViewDescriptions.TryGetValue(id, out ShopPoolGachaViewDescription poolView))
            {
                return poolView.InboxSprite;
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x52119d4
        private void OnGachaInboxItemEnded(IShopInboxItem item)
        {
            _inboxItem.Changed -= OnInboxItemChanged;
            _inboxItem.Ended -= OnGachaInboxItemEnded;
            _inboxItem = null;
            _manager.Player.ShopInbox.ItemAdded += OnInboxItemAdded;
        }

        // PORTED_RVA: 0x5211c60
        protected override void OnAttach()
        {
            _gachaModel.OnGachaOpened += OnAmountChanged;
            if (_inboxItem != null)
            {
                _inboxItem.Changed += OnInboxItemChanged;
                _inboxItem.Ended += OnGachaInboxItemEnded;
            }
            else
            {
                _manager.Player.ShopInbox.ItemAdded += OnInboxItemAdded;
            }
        }

        // PORTED_RVA: 0x5211f7c
        protected override void OnDetach()
        {
            _gachaModel.OnGachaOpened -= OnAmountChanged;
            if (_inboxItem != null)
            {
                _inboxItem.Changed -= OnInboxItemChanged;
                _inboxItem.Ended -= OnGachaInboxItemEnded;
            }
            else
            {
                _manager.Player.ShopInbox.ItemAdded -= OnInboxItemAdded;
            }
        }
    }
}
