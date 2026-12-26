// PORTED_CLASS: LdoeClient.Senders.Stalls.SetStallSkinSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Stalls;

namespace LdoeClient.Senders.Stalls
{
    public class SetStallSkinSender : BaseMessageSender
    {
        // PORTED_RVA: 0x89276ac
        public SetStallSkinSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x89276dc
        public void Send(string id, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new SetStallSkinMessage(id), callbacks);
        }
    }
}
