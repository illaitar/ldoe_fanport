// PORTED_CLASS: LdoeClient.Senders.Dormitory.SlumsTaskSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Dormitory;

namespace LdoeClient.Senders.Dormitory
{
    public class SlumsTaskSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892e980
        public SlumsTaskSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892e9b0
        public void SendCompleteTask(string id, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new CompleteSlumTaskBattleMessage(id), callbacks);
        }
    }
}
