// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.ReplaceableRewardResultInfo
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class ReplaceableRewardResultInfo : RewardResultInfo<ReplaceableRewardResult>
    {
        // PORTED_RVA: 0x48c0290
        public ReplaceableRewardResultInfo(GameManager manager, ReplaceableRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c02f0
        protected override void BuildRewardResultInfo()
        {
            SingleRewardResultInfo info = FactoryManager.Factory
                .Build<IRewardResultInfo>(_rewardResult.RewardResult.Type, _manager, _rewardResult.RewardResult)
                .GetInfo()
                .First();
            SingleRewardInfo replaceableRewardInfo = FactoryManager.Factory
                .Build<IRewardInfo>(_rewardResult.ReplaceableReward.Type, _manager, _rewardResult.ReplaceableReward)
                .GetInfo()
                .First();
            info.SetReplaceableReward(replaceableRewardInfo);
            _rewardResultInfo.Add(info);
        }
    }
}
