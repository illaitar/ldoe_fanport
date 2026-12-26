// PORTED_CLASS: LdoeClient.Senders.Stalls.ChangeStallTitleSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Stalls;

namespace LdoeClient.Senders.Stalls
{
    public class ChangeStallTitleSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8927224
        public ChangeStallTitleSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8927254
        public void Send(string title, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new ChangeStallTitleMessage(title), callbacks);
        }
    }
}
