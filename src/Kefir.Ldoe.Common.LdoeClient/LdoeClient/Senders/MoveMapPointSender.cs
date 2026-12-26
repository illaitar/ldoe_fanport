// PORTED_CLASS: LdoeClient.Senders.MoveMapPointSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders
{
    public class MoveMapPointSender : BaseMessageSender
    {
        // PORTED_RVA: 0x89268ec
        public MoveMapPointSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892691c
        public void Send(string point, string transport, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new MoveMapPointMessage(point, transport), callbacks);
        }
    }
}
