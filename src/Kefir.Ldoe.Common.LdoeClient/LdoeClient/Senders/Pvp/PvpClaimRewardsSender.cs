// PORTED_CLASS: LdoeClient.Senders.Pvp.PvpClaimRewardsSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders.Pvp
{
    public class PvpClaimRewardsSender : BaseMessageSender
    {
        // PORTED_RVA: 0x89298c4
        public PvpClaimRewardsSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x89298f4
        public void Send(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new GetPvpRewardsLineRewardsMessage(), callbacks);
        }
    }
}
