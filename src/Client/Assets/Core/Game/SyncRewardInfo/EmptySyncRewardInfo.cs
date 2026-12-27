// PORTED_CLASS: Assets.Core.Game.SyncRewardInfo.EmptySyncRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Models.Rewards;

namespace Assets.Core.Game.SyncRewardInfo
{
    public class EmptySyncRewardInfo : SyncRewardInfo<EmptyReward>
    {
        public EmptySyncRewardInfo()
            : base(null, null, null)
        {
        }

        public override IEnumerable<IRewardResult> GetRewardResults()
        {
            return Enumerable.Empty<IRewardResult>();
        }

        protected override IEnumerable<SingleRewardInfo> BuildRewardInfo()
        {
            return Enumerable.Empty<SingleRewardInfo>();
        }
    }
}
