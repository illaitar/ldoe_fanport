// PORTED_CLASS: LdoeClient.Senders.GradeSizeInventoryMessageSender
using System;
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders
{
    public class GradeSizeInventoryMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8925c90
        public GradeSizeInventoryMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8925cc0
        public void Send(string target, string inventory, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new GradeSizeInventoryMessage(Convert.ToInt32(target), inventory), callbacks);
        }
    }
}
