// PORTED_CLASS: LdoeClient.Controllers.Battle.InboxTransferItemsObserver
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Models.Inventories;
using Models.Model.InboxTransferItem;
using Models.Model.InboxTransferItems;

namespace LdoeClient.Controllers.Battle
{
    public class InboxTransferItemsObserver : IListener
    {
        private readonly IInboxTransferItems _inboxTransferItems;
        private readonly IInventoryModel _inventory;
        private readonly LongField _inboxVersion;

        // PORTED_RVA: 0x8a81940
        public InboxTransferItemsObserver(IInboxTransferItems inboxTransferItems, IInventoryModel inventory, LongField inboxVersion)
        {
            _inboxTransferItems = inboxTransferItems;
            _inventory = inventory;
            _inboxVersion = inboxVersion;
        }

        // PORTED_RVA: 0x8a819a0
        private void OnTransferItemAdded(IInboxTransferItem inboxItem)
        {
            if (inboxItem.Version <= _inboxVersion.Value)
            {
                return;
            }
            if (!_inventory.ContainsSlot(inboxItem.Slot))
            {
                return;
            }
            ISlotModel slot = _inventory.GetSlot(inboxItem.Slot);
            slot.PredictSetItemDescription(inboxItem.Item);
            slot.PredictItemAmount(inboxItem.Amount);
            slot.PredictItemDurability(inboxItem.Item.MaxDurability);
        }

        // PORTED_RVA: 0x8a81f00
        private void OnTransferItemRemoved(IInboxTransferItem inboxItem)
        {
            if (!_inventory.ContainsSlot(inboxItem.Slot))
            {
                return;
            }
            _inventory.GetSlot(inboxItem.Slot).ResetPrediction();
        }

        // PORTED_RVA: 0x8a8218c
        public void AddListener()
        {
            _inboxTransferItems.TransferItemAdded += OnTransferItemAdded;
            _inboxTransferItems.TransferItemRemoved += OnTransferItemRemoved;
        }

        // PORTED_RVA: 0x8a8231c
        public void RemoveListener()
        {
            _inboxTransferItems.TransferItemAdded -= OnTransferItemAdded;
            _inboxTransferItems.TransferItemRemoved -= OnTransferItemRemoved;
        }
    }
}
