// PORTED_CLASS: LdoeClient.Senders.Friends.RemoveFriendMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Friends;

namespace LdoeClient.Senders.Friends
{
    public class RemoveFriendMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892e640
        public RemoveFriendMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892e670
        public void Send(string proxyId, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new RemoveFriendMessage(proxyId), callbacks);
        }
    }
}
