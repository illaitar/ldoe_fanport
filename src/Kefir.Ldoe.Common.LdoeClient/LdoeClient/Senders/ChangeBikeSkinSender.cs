// PORTED_CLASS: LdoeClient.Senders.ChangeBikeSkinSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Bike;

namespace LdoeClient.Senders
{
    public class ChangeBikeSkinSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8924fbc
        public ChangeBikeSkinSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8924fec
        public void Send(string id, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new ChangeBikeSkinMessage(id), callbacks);
        }
    }
}
