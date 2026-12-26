// PORTED_CLASS: LdoeClient.Senders.SpeedUpMapSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders
{
    public class SpeedUpMapSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8926ecc
        public SpeedUpMapSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8926efc
        public void Send(string transport, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new SpeedUpMapMessage(transport), callbacks);
        }
    }
}
