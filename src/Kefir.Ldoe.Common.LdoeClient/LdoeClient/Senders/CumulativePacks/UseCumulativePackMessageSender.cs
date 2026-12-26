// PORTED_CLASS: LdoeClient.Senders.CumulativePacks.UseCumulativePackMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using LdoeClient.Utils;
using Models.Message;

namespace LdoeClient.Senders.CumulativePacks
{
    public class UseCumulativePackMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892ec30
        public UseCumulativePackMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892ec60
        public void Send(string packId, ICallbacks callbacks)
        {
            ClientLogger.LogFormat("UseCumulativePackMessageSender::Send id={0}", packId);
            _wrapper.SendMessage(new UseCumulativePackMessage(packId), callbacks);
        }
    }
}
