// PORTED_CLASS: LdoeClient.Senders.SetAppearanceMessageSender
using System.Collections.Generic;
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders
{
    public class SetAppearanceMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8926c44
        public SetAppearanceMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8926c74
        public void Send(string scheme, IDictionary<string, string> groups, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new SetAppearanceMessage(scheme, groups), callbacks);
        }
    }
}
