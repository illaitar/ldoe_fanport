// PORTED_CLASS: LdoeClient.Senders.QuickRatings.QuickRatingEndSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.QuickRating;

namespace LdoeClient.Senders.QuickRatings
{
    public class QuickRatingEndSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8928d74
        public QuickRatingEndSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8928da4
        public void SendReceiveReward(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new QuickRatingGroupGetRewardMessage(), callbacks);
        }
    }
}
