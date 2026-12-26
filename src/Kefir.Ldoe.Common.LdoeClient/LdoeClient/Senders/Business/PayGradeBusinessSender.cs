// PORTED_CLASS: LdoeClient.Senders.Business.PayGradeBusinessSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Business;

namespace LdoeClient.Senders.Business
{
    public class PayGradeBusinessSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8931af8
        public PayGradeBusinessSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8931b28
        public void SendPayResource(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new PayResourceBusinessMessage(), callbacks);
        }

        // PORTED_RVA: 0x8931c08
        public void SendPayItem(string item, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new PayItemBusinessMessage(item), callbacks);
        }
    }
}
