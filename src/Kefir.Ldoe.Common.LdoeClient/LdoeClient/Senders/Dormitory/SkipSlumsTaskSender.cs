// PORTED_CLASS: LdoeClient.Senders.Dormitory.SkipSlumsTaskSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Dormitory;

namespace LdoeClient.Senders.Dormitory
{
    public class SkipSlumsTaskSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892e870
        public SkipSlumsTaskSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892e8a0
        public void SendSkipTask(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new SkipSlumTaskMessage(), callbacks);
        }
    }
}
