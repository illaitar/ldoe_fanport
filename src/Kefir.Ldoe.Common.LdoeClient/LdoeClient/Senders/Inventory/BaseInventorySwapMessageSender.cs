// PORTED_CLASS: LdoeClient.Senders.Inventory.BaseInventorySwapMessageSender
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Message;
using LdoeClient.Callbacks;
using LdoeClient.Models.Inventories;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using LdoeClient.Utils;
using Models.Model.InventoryItem;

namespace LdoeClient.Senders.Inventory
{
    public abstract class BaseInventorySwapMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892abf4
        protected BaseInventorySwapMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892ac24
        public void Send(IInventoryModel fromInventory, ISlotModel fromSlot, IInventoryModel toInventory, ISlotModel toSlot, ICallbacks callbacks)
        {
            ClientLogger.LogFormat(LogChannel.SYNC_INVENTORIES, "InventorySwapMessageSender::Send - entityFrom: {0}, inventoryFrom: {1}, slotFrom: {2}, entityTo: {3}, inventoryTo: {4}, slotTo: {5}", fromInventory.EntityId, fromInventory.Id, fromSlot.Id, toInventory.EntityId, toInventory.Id, toSlot.Id);
            IInventoryItemDescription fromItem = fromSlot.ItemDescription;
            int fromAmount = fromSlot.Amount;
            int fromDurability = fromSlot.Durability;
            fromSlot.PredictSetItemDescription(toSlot.ItemDescription);
            fromSlot.PredictItemAmount(toSlot.Amount);
            fromSlot.PredictItemDurability(toSlot.Durability);
            toSlot.PredictSetItemDescription(fromItem);
            toSlot.PredictItemAmount(fromAmount);
            toSlot.PredictItemDurability(fromDurability);
            IMessage message = GetMessage(fromInventory.EntityId, fromInventory.Id, fromSlot.Id, toInventory.EntityId, toInventory.Id, toSlot.Id);
            _wrapper.SendMessage(message, new InventorySwapCallbacks(fromInventory, fromSlot.Id, toInventory, toSlot.Id, callbacks));
        }

        protected abstract IMessage GetMessage(string entityFrom, string inventoryFrom, string slotFrom, string entityTo, string inventoryTo, string slotTo);
    }
}
