// PORTED_CLASS: LdoeClient.Senders.Stalls.SellItemInStallSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Stalls;

namespace LdoeClient.Senders.Stalls
{
    public class SellItemInStallSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892756c
        public SellItemInStallSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892759c
        public void Send(string fromSlot, int toSlot, int amount, int pricePerItem, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new SellItemInStallMessage(fromSlot, toSlot, amount, pricePerItem), callbacks);
        }
    }
}
