// PORTED_CLASS: LdoeClient.Senders.Friends.ApproveFriendRequestMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Friends;

namespace LdoeClient.Senders.Friends
{
    public class ApproveFriendRequestMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892decc
        public ApproveFriendRequestMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892defc
        public void SendAcceptInvite(string inviteId, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new ApproveFriendRequestMessage(inviteId), callbacks);
        }
    }
}
