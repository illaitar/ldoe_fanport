// PORTED_CLASS: LdoeClient.Senders.Stalls.GetSoldStallItemsSender
using System.Collections.Generic;
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Stalls;

namespace LdoeClient.Senders.Stalls
{
    public class GetSoldStallItemsSender : BaseMessageSender
    {
        // PORTED_RVA: 0x892733c
        public GetSoldStallItemsSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x892736c
        public void Send(IEnumerable<string> slots, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new GetSoldStallItemsMessage(slots), callbacks);
        }
    }
}
