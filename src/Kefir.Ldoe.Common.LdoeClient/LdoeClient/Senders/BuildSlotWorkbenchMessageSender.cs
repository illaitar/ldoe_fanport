// PORTED_CLASS: LdoeClient.Senders.BuildSlotWorkbenchMessageSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.SelfWorkbenches;

namespace LdoeClient.Senders
{
    public class BuildSlotWorkbenchMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8924d0c
        public BuildSlotWorkbenchMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8924d3c
        public void Send(string slotId, string slotWorkbenchId, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new BuildSlotWorkbenchMessage(slotId, slotWorkbenchId), callbacks);
        }
    }
}
