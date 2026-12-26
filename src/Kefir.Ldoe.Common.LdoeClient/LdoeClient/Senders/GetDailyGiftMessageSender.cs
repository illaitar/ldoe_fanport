// PORTED_CLASS: LdoeClient.Senders.GetDailyGiftMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders
{
    public class GetDailyGiftMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8925b80
        public GetDailyGiftMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8925bb0
        public void Send(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new GetDailyGiftMessage(), callbacks);
        }
    }
}
