// PORTED_CLASS: LdoeClient.Senders.AutoPassLocationSender
using Framework.Legacy.Core.Callbacks;
using LdoeClient.Models.GlobalMap.AutoPass;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders
{
    public class AutoPassLocationSender : BaseMessageSender
    {
        private readonly IAutoPassRewardModel _rewardModel;

        // PORTED_RVA: 0x8924a4c
        public AutoPassLocationSender(IUdpWrapper wrapper, IAutoPassRewardModel rewardModel)
            : base(wrapper)
        {
            _rewardModel = rewardModel;
        }

        // PORTED_RVA: 0x8924ac0
        public void SendAutoPassLocation(string locationId, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new AutopassLocationMessage(locationId), callbacks);
        }

        // PORTED_RVA: 0x8924ba8
        public void SendTakeRewards(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new TakeAutopassRewardsMessage(_rewardModel.IgnoredItems), callbacks);
        }
    }
}
