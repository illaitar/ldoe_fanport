// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.RewardInfo`1
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public abstract class RewardInfo<TReward> : IRewardInfo where TReward : IReward
    {
        protected readonly GameManager _manager;
        protected readonly TReward _reward;
        protected List<SingleRewardInfo> _rewardInfo;
        private readonly IArguments _arguments;

        // PORTED_RVA: 0x7a6ef44
        protected RewardInfo(GameManager manager, TReward reward, IArguments arguments = default)
        {
            _manager = manager;
            _reward = reward;
            _arguments = arguments;
        }

        protected abstract void BuildRewardInfo(IArguments innerArguments, bool unfold);

        // PORTED_RVA: 0x7a6efa4
        IEnumerable<SingleRewardInfo> IRewardInfo.ExctractInfo(bool unfold = false)
        {
            if (_rewardInfo == null)
            {
                _rewardInfo = new List<SingleRewardInfo>();
                if (!_reward.AdditionalData.GetBool("hide_reward"))
                {
                    Arguments innerArguments = Arguments.GetFromPoolAndPrepare(_arguments);
                    if (_manager != null)
                    {
                        innerArguments.Set("player", _manager.Player);
                    }
                    BuildRewardInfo(innerArguments, unfold);
                    innerArguments.Release();
                }
            }
            return _rewardInfo;
        }
    }
}
