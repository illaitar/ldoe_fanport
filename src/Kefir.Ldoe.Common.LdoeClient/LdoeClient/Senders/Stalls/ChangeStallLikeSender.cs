// PORTED_CLASS: LdoeClient.Senders.Stalls.ChangeStallLikeSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Stalls;

namespace LdoeClient.Senders.Stalls
{
    public class ChangeStallLikeSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892710c
        public ChangeStallLikeSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892713c
        public void Send(string stall, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new ChangeStallLikeMessage(stall), callbacks);
        }
    }
}
