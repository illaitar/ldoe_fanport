// PORTED_CLASS: LdoeClient.Senders.Inventory.BaseInventoryUnsetMessageSender
using Framework.Legacy.Core.Message;
using LdoeClient.Callbacks;
using LdoeClient.Models.Inventories;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using LdoeClient.Utils;

namespace LdoeClient.Senders.Inventory
{
    public abstract class BaseInventoryUnsetMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892b904
        protected BaseInventoryUnsetMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892b934
        public void Send(IInventoryModel inventory, ISlotModel slot)
        {
            ClientLogger.LogFormat(LogChannel.SYNC_INVENTORIES, "InventoryUnsetMessageSender::Send - entity: {0}, inventory: {1}, slot: {2}", inventory.EntityId, inventory.Id, slot.Id);
            slot.PredictUnsetItemDescription();
            IMessage message = GetMessage(inventory.EntityId, inventory.Id, slot.Id);
            _wrapper.SendMessage(message, new InventoryUnsetCallbacks(inventory, slot.Id));
        }

        protected abstract IMessage GetMessage(string entity, string inventory, string slot);
    }
}
