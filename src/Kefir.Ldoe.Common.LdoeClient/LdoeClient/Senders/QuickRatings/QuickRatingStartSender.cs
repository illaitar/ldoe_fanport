// PORTED_CLASS: LdoeClient.Senders.QuickRatings.QuickRatingStartSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.QuickRating;

namespace LdoeClient.Senders.QuickRatings
{
    public class QuickRatingStartSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8928e84
        public QuickRatingStartSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8928eb4
        public void SendJoin(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new ParticipateQuickRatingMessage(), callbacks);
        }
    }
}
