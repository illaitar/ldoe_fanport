// PORTED_CLASS: LdoeClient.Senders.BuyActionMessageSender
using LdoeClient.Network;
using LdoeClient.Senders.Base;

namespace LdoeClient.Senders
{
    public class BuyActionMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8924e34
        public BuyActionMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }
    }
}
