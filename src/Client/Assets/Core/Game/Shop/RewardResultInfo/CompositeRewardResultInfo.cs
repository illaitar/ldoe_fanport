// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.CompositeRewardResultInfo
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class CompositeRewardResultInfo : RewardResultInfo<CompositeRewardResult>
    {
        // PORTED_RVA: 0x48bf514
        public CompositeRewardResultInfo(GameManager manager, CompositeRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48bf574
        protected override void BuildRewardResultInfo()
        {
            foreach (IRewardResult rewardResult in _rewardResult.RewardResults)
            {
                if (rewardResult is EmptyRewardResult)
                {
                    continue;
                }
                IRewardResultInfo info = FactoryManager.Factory.Build<IRewardResultInfo>(rewardResult.Type, _manager, rewardResult);
                _rewardResultInfo.AddRange(info.GetInfo());
            }
        }
    }
}
