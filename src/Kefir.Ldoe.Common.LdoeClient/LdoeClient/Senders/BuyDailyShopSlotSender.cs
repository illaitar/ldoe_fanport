// PORTED_CLASS: LdoeClient.Senders.BuyDailyShopSlotSender
using LdoeClient.Network;
using LdoeClient.Senders.Base;

namespace LdoeClient.Senders
{
    public class BuyDailyShopSlotSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8924e64
        public BuyDailyShopSlotSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }
    }
}
