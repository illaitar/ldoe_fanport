// PORTED_CLASS: Assets.Core.Game.SyncRewardInfo.CompositeSyncRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Models.Rewards;

namespace Assets.Core.Game.SyncRewardInfo
{
    public class CompositeSyncRewardInfo : SyncRewardInfo<CompositeReward>
    {
        // PORTED_RVA: 0x4809ab0
        public CompositeSyncRewardInfo(global::Assets.Core.Models.Entity.EntityContext context, CompositeReward reward, IArguments innerArguments = default)
            : base(context, reward, innerArguments ?? context.Arguments)
        {
        }

        // PORTED_RVA: 0x4809b20
        public override IEnumerable<IRewardResult> GetRewardResults()
        {
            foreach (ISyncReward reward in _reward.Rewards)
            {
                foreach (IRewardResult rewardResult in FactoryManager.Factory.Build<ISyncRewardInfo>(reward.Type, _context, reward, _innerArguments).GetRewardResults())
                {
                    yield return rewardResult;
                }
            }
        }

        // PORTED_RVA: 0x4809bd4
        protected override IEnumerable<SingleRewardInfo> BuildRewardInfo()
        {
            foreach (ISyncReward reward in _reward.Rewards)
            {
                foreach (SingleRewardInfo info in FactoryManager.Factory.Build<ISyncRewardInfo>(reward.Type, _context, reward, _innerArguments).GetInfo())
                {
                    yield return info;
                }
            }
        }
    }
}
