// PORTED_CLASS: LdoeClient.Senders.CumulativePacks.GetCumulativePackMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using LdoeClient.Utils;
using Models.Message;

namespace LdoeClient.Senders.CumulativePacks
{
    public class GetCumulativePackMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892ea98
        public GetCumulativePackMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892eac8
        public void Send(ICallbacks callbacks)
        {
            ClientLogger.LogFormat("GetCumulativePackMessageSender::Send");
            _wrapper.SendMessage(new GetCumulativePackMessage(), callbacks);
        }
    }
}
