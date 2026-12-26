// PORTED_CLASS: LdoeClient.Senders.Inventory.InventoryTakeAllMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders.Inventory
{
    public class InventoryTakeAllMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892c894
        public InventoryTakeAllMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892c8c4
        public void Send(int entityId, string inventoryId, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new InventoryTakeAllMessage(entityId, inventoryId), callbacks);
        }
    }
}
