// PORTED_CLASS: LdoeClient.Senders.Inbox.BaseTakeInboxItemSender
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Message;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using LdoeClient.Utils;

namespace LdoeClient.Senders.Inbox
{
    public abstract class BaseTakeInboxItemSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892cdcc
        protected BaseTakeInboxItemSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892cdfc
        public void Send(string item, int amount, string slot, ICallbacks callbacks)
        {
            ClientLogger.LogFormat("TakeInboxItemSender::Send - item: {0}, amount: {1}, slot: {2}", item, amount, slot);
            _wrapper.SendMessage(GetMessage(item, amount, slot), callbacks);
        }

        protected abstract IMessage GetMessage(string item, int amount, string slot);
    }
}
