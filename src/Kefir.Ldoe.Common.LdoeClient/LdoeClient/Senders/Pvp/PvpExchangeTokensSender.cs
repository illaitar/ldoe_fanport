// PORTED_CLASS: LdoeClient.Senders.Pvp.PvpExchangeTokensSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders.Pvp
{
    public class PvpExchangeTokensSender : BaseMessageSender
    {
        // PORTED_RVA: 0x89299d4
        public PvpExchangeTokensSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8929a04
        public void Send(int amount, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new PvpRewardsLineExchangeTokensMessage(amount), callbacks);
        }
    }
}
