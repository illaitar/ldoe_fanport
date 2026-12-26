// PORTED_CLASS: LdoeClient.Senders.SkipSelfWorkbenchTimeSender
using System;
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders
{
    public class SkipSelfWorkbenchTimeSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8926d6c
        public SkipSelfWorkbenchTimeSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8926d9c
        public void Send(string entityId, int priceAmount, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new SkipSelfWorkbenchTimeMessage(Convert.ToInt32(entityId), priceAmount), callbacks);
        }
    }
}
