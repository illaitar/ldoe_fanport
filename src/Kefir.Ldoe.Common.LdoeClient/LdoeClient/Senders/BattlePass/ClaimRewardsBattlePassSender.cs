// PORTED_CLASS: LdoeClient.Senders.BattlePass.ClaimRewardsBattlePassSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.BattlePass;

namespace LdoeClient.Senders.BattlePass
{
    public class ClaimRewardsBattlePassSender : BaseMessageSender
    {
        // PORTED_RVA: 0x8934a08
        public ClaimRewardsBattlePassSender(IUdpWrapper wrapper)
            : base(wrapper)
        {
        }

        // PORTED_RVA: 0x8934a38
        public void Send(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new GetBattlePassRewardsMessage(), callbacks);
        }
    }
}
