// PORTED_CLASS: LdoeClient.Senders.Business.FinishGradeBusinessSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Business;

namespace LdoeClient.Senders.Business
{
    public class FinishGradeBusinessSender : BaseMessageSender
    {
        // PORTED_RVA: 0x89319e8
        public FinishGradeBusinessSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8931a18
        public void Send(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new FinishGradeBusinessMessage(), callbacks);
        }
    }
}
