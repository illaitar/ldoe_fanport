// PORTED_CLASS: LdoeClient.Senders.Inbox.TakeFreeInventoryItemSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using LdoeClient.Utils;
using Models.Message;

namespace LdoeClient.Senders.Inbox
{
    public class TakeFreeInventoryItemSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892d0a4
        public TakeFreeInventoryItemSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892d0d4
        public void Send(string item, int amount, string slot, ICallbacks callbacks)
        {
            ClientLogger.LogFormat("TakeFreeInventoryItemSender::Send - item: {0}, amount: {1}, slot: {2}", item, amount, slot);
            _wrapper.SendMessage(new TakeFreeInventoryItemMessage(item, slot, amount), callbacks);
        }
    }
}
