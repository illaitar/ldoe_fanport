// PORTED_CLASS: LdoeClient.Senders.QuickRatings.QuickRatingCheatSender
using LdoeClient.Network;
using LdoeClient.Senders.Base;

namespace LdoeClient.Senders.QuickRatings
{
    public class QuickRatingCheatSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8928d44
        public QuickRatingCheatSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }
    }
}
