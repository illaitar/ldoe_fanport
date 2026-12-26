// PORTED_CLASS: LdoeClient.Senders.Stalls.MarkStallViewedSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Stalls;

namespace LdoeClient.Senders.Stalls
{
    public class MarkStallViewedSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8927454
        public MarkStallViewedSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8927484
        public void Send(string stall, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new MarkStallViewedMessage(stall), callbacks);
        }
    }
}
