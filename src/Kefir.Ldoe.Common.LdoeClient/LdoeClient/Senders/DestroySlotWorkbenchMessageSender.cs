// PORTED_CLASS: LdoeClient.Senders.DestroySlotWorkbenchMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.SelfWorkbenches;

namespace LdoeClient.Senders
{
    public class DestroySlotWorkbenchMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8925a68
        public DestroySlotWorkbenchMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8925a98
        public void Send(string slotId, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new DestroySlotWorkbenchMessage(slotId), callbacks);
        }
    }
}
