// PORTED_CLASS: Assets.Core.Game.SyncRewardInfo.SyncRewardInfo`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Models.Rewards;

namespace Assets.Core.Game.SyncRewardInfo
{
    public abstract class SyncRewardInfo<TReward> : ISyncRewardInfo
        where TReward : ISyncReward
    {
        protected readonly global::Assets.Core.Models.Entity.EntityContext _context;
        protected readonly TReward _reward;
        protected readonly IArguments _innerArguments;

        protected SyncRewardInfo(global::Assets.Core.Models.Entity.EntityContext context, TReward reward, IArguments innerArguments = default)
        {
            _context = context;
            _reward = reward;
            _innerArguments = innerArguments;
        }

        public IEnumerable<SingleRewardInfo> GetInfo()
        {
            return BuildRewardInfo();
        }

        public abstract IEnumerable<IRewardResult> GetRewardResults();

        protected abstract IEnumerable<SingleRewardInfo> BuildRewardInfo();
    }
}
