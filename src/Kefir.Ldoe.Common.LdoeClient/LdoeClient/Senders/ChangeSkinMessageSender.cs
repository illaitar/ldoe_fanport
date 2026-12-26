// PORTED_CLASS: LdoeClient.Senders.ChangeSkinMessageSender
using System.Collections.Generic;
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders
{
    public class ChangeSkinMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x89250d4
        public ChangeSkinMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8925104
        public void Send(IDictionary<string, string> groups, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new ChangeSkinMessage(groups), callbacks);
        }
    }
}
