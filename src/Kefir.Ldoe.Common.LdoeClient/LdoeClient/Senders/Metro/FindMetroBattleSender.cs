// PORTED_CLASS: LdoeClient.Senders.Metro.FindMetroBattleSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Metro;

namespace LdoeClient.Senders.Metro
{
    public class FindMetroBattleSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8929aec
        public FindMetroBattleSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8929b1c
        public void Send(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new GetMetroUserMessage(), callbacks);
        }
    }
}
