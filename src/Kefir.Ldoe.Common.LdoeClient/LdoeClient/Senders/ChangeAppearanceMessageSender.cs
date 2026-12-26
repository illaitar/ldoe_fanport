// PORTED_CLASS: LdoeClient.Senders.ChangeAppearanceMessageSender
using System.Collections.Generic;
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders
{
    public class ChangeAppearanceMessageSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8924e94
        public ChangeAppearanceMessageSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8924ec4
        public void Send(string scheme, IDictionary<string, string> groups, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new ChangeAppearanceMessage(scheme, groups), callbacks);
        }
    }
}
