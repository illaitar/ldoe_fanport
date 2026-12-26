// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver.InventoryAmountObserver
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Shop.ShopInbox;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver
{
    public sealed class InventoryAmountObserver : AmountObserver<InventoryAmount.InventoryAmount>
    {
        private readonly IInventories[] _inventories;
        private readonly bool _needAttachToInbox;

        // PORTED_RVA: 0x47f1a74
        public InventoryAmountObserver(IEntity entity, InventoryAmount.InventoryAmount amount)
            : base(entity, amount)
        {
            List<IInventories> inventories = new List<IInventories>();
            foreach (CommonInventoriesContext context in amount.GetInventories(entity))
            {
                if (context.Inventories != null)
                {
                    inventories.Add(context.Inventories);
                }
                if (context.InboxItems != null)
                {
                    _needAttachToInbox = true;
                }
            }
            _inventories = inventories.ToArray();
        }

        // PORTED_RVA: 0x47f1e6c
        public override void Attach()
        {
            foreach (IInventories inventories in _inventories)
            {
                inventories.InventoryChanged += OnChanged;
            }
            if (_needAttachToInbox)
            {
                _entity.Context.Player.ShopInbox.ItemChanged += OnInboxChanged;
            }
        }

        // PORTED_RVA: 0x47f210c
        private void OnInboxChanged(IShopInbox inbox)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x47f2154
        private void OnChanged(IInventories inventories)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x47f219c
        public override void Detach()
        {
            foreach (IInventories inventories in _inventories)
            {
                inventories.InventoryChanged -= OnChanged;
            }
            if (_needAttachToInbox)
            {
                _entity.Context.Player.ShopInbox.ItemChanged -= OnInboxChanged;
            }
        }
    }
}
