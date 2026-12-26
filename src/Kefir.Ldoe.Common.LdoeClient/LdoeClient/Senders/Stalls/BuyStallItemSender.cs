// PORTED_CLASS: LdoeClient.Senders.Stalls.BuyStallItemSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Stalls;

namespace LdoeClient.Senders.Stalls
{
    public class BuyStallItemSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8926fe4
        public BuyStallItemSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8927014
        public void Send(string stall, string slot, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new BuyStallItemMessage(stall, slot), callbacks);
        }
    }
}
