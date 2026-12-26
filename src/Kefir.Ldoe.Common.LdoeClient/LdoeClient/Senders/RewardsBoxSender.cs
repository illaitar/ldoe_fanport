// PORTED_CLASS: LdoeClient.Senders.RewardsBoxSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders
{
    public class RewardsBoxSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8926b2c
        public RewardsBoxSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8926b5c
        public void SendOpenRewardsBox(string rewardsBoxId, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new OpenRewardsBoxMessage(rewardsBoxId), callbacks);
        }
    }
}
