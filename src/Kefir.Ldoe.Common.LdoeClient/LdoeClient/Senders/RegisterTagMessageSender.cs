// PORTED_CLASS: LdoeClient.Senders.RegisterTagMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders
{
    public class RegisterTagMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8926a14
        public RegisterTagMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8926a44
        public void Send(string name, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new RegisterTagMessage(name), callbacks);
        }
    }
}
