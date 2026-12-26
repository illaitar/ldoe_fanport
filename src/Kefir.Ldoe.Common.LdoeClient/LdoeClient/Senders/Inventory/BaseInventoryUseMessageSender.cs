// PORTED_CLASS: LdoeClient.Senders.Inventory.BaseInventoryUseMessageSender
using Framework.Legacy.Core.Message;
using LdoeClient.Callbacks;
using LdoeClient.Models.Inventories;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using LdoeClient.Utils;

namespace LdoeClient.Senders.Inventory
{
    public abstract class BaseInventoryUseMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892be70
        protected BaseInventoryUseMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892bea0
        public void Send(IInventoryModel inventory, ISlotModel slot)
        {
            ClientLogger.LogFormat(LogChannel.SYNC_INVENTORIES, "InventoryUseMessageSender::Send - entity: {0}, inventory: {1}, slot: {2}", inventory.EntityId, inventory.Id, slot.Id);
            slot.PredictUseItem(1);
            IMessage message = GetMessage(inventory.EntityId, inventory.Id, slot.Id);
            _wrapper.SendMessage(message, new InventoryUseCallbacks(slot));
        }

        protected abstract IMessage GetMessage(string entity, string inventory, string slot);
    }
}
