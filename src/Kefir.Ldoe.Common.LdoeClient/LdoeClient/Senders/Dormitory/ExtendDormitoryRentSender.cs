// PORTED_CLASS: LdoeClient.Senders.Dormitory.ExtendDormitoryRentSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Dormitory;

namespace LdoeClient.Senders.Dormitory
{
    public class ExtendDormitoryRentSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892e758
        public ExtendDormitoryRentSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892e788
        public void SendCompleteTask(int index, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new ExtendDormitoryRentMessage(index), callbacks);
        }
    }
}
