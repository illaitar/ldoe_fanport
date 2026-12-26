// PORTED_CLASS: LdoeClient.Senders.Stalls.TakeItemFromStallSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Stalls;

namespace LdoeClient.Senders.Stalls
{
    public class TakeItemFromStallSender : BaseMessageSender
    {
        // PORTED_RVA: 0x89277c4
        public TakeItemFromStallSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x89277f4
        public void Send(string fromSlot, string toSlot, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new TakeItemFromStallMessage(fromSlot, toSlot), callbacks);
        }
    }
}
