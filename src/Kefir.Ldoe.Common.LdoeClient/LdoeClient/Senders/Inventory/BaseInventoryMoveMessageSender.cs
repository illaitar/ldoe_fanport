// PORTED_CLASS: LdoeClient.Senders.Inventory.BaseInventoryMoveMessageSender
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Message;
using LdoeClient.Callbacks;
using LdoeClient.Models.Inventories;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using LdoeClient.Utils;

namespace LdoeClient.Senders.Inventory
{
    public abstract class BaseInventoryMoveMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8929e78
        protected BaseInventoryMoveMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8929ea8
        public void Send(IInventoryModel fromInventory, ISlotModel fromSlot, IInventoryModel toInventory, ISlotModel toSlot, int amount, ICallbacks callbacks)
        {
            ClientLogger.LogFormat(LogChannel.SYNC_INVENTORIES, "InventoryMoveMessageSender::Send - entityFrom: {0}, inventoryFrom: {1}, slotFrom: {2}, entityTo: {3}, inventoryTo: {4}, slotTo: {5}, amount: {6}", fromInventory.EntityId, fromInventory.Id, fromSlot.Id, toInventory.EntityId, toInventory.Id, toSlot.Id, amount);
            if (fromSlot.Amount == amount)
            {
                fromSlot.PredictUnsetItemDescription();
            }
            else
            {
                fromSlot.PredictItemAmount(fromSlot.Amount - amount);
            }
            if (toSlot.IsEmpty())
            {
                toSlot.PredictSetItemDescription(fromSlot.ItemDescription);
                toSlot.PredictItemAmount(amount);
                toSlot.PredictItemDurability(fromSlot.Durability);
            }
            else
            {
                toSlot.PredictItemAmount(toSlot.Amount + amount);
            }
            IMessage message = GetMessage(fromInventory.EntityId, fromInventory.Id, fromSlot.Id, toInventory.EntityId, toInventory.Id, toSlot.Id, amount);
            _wrapper.SendMessage(message, new InventoryMoveCallbacks(fromInventory, fromSlot.Id, toInventory, toSlot.Id, callbacks));
        }

        protected abstract IMessage GetMessage(string entityFrom, string inventoryFrom, string slotFrom, string entityTo, string inventoryTo, string slotTo, int amount);
    }
}
