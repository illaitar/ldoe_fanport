// PORTED_CLASS: LdoeClient.Senders.Inventory.InventoryPutAllMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders.Inventory
{
    public class InventoryPutAllMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892c76c
        public InventoryPutAllMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892c79c
        public void Send(int entityTo, string inventoryTo, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new InventoryPutAllMessage(entityTo, inventoryTo), callbacks);
        }
    }
}
