// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.RewardResultInfo`1
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public abstract class RewardResultInfo<TRewardResult> : IRewardResultInfo where TRewardResult : IRewardResult
    {
        protected readonly GameManager _manager;
        protected readonly TRewardResult _rewardResult;
        protected readonly List<SingleRewardResultInfo> _rewardResultInfo;

        // PORTED_RVA: 0x7a6f6ac
        public string ViewId => _rewardResult.ViewId;

        // PORTED_RVA: 0x7a6f750
        protected RewardResultInfo(GameManager manager, TRewardResult rewardResult)
        {
            _manager = manager;
            _rewardResult = rewardResult;
            _rewardResultInfo = new List<SingleRewardResultInfo>();
            BuildRewardResultInfo();
        }

        protected abstract void BuildRewardResultInfo();

        // PORTED_RVA: 0x7a6f818
        public List<SingleRewardResultInfo> GetInfo()
        {
            foreach (SingleRewardResultInfo info in _rewardResultInfo)
            {
                info.SetViewId(ViewId);
            }
            return _rewardResultInfo;
        }
    }
}
