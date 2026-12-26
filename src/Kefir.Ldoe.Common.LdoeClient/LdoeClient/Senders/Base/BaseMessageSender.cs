// PORTED_CLASS: LdoeClient.Senders.Base.BaseMessageSender
using System.Collections.Generic;
using LdoeClient.Network;

namespace LdoeClient.Senders.Base
{
    public abstract class BaseMessageSender
    {
        protected readonly IUdpWrapper _wrapper;

        // PORTED_RVA: 0x8924a90
        protected BaseMessageSender(IUdpWrapper wrapper)
        {
            _wrapper = wrapper;
        }

        // PORTED_RVA: 0x89361d0
        public virtual bool Check(IDictionary<string, object> param, out string status)
        {
            status = null;
            return true;
        }
    }
}
