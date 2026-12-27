// PORTED_CLASS: Assets.Core.Game.SyncRewardInfo.ProbabilitySyncRewardInfo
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
    public class ProbabilitySyncRewardInfo : SyncRewardInfo<ProbabilityReward>
    {
        // PORTED_RVA: 0x480ce08
        public ProbabilitySyncRewardInfo(global::Assets.Core.Models.Entity.EntityContext context, ProbabilityReward reward, IArguments innerArguments = default)
            : base(context, reward, innerArguments ?? context.Arguments)
        {
        }

        // PORTED_RVA: 0x480ce78
        public override IEnumerable<IRewardResult> GetRewardResults()
        {
            foreach (IRewardResult rewardResult in FactoryManager.Factory.Build<ISyncRewardInfo>(_reward.Reward.Type, _context, _reward.Reward, _innerArguments).GetRewardResults())
            {
                yield return rewardResult;
            }
        }

        // PORTED_RVA: 0x480cf2c
        protected override IEnumerable<SingleRewardInfo> BuildRewardInfo()
        {
            foreach (SingleRewardInfo info in FactoryManager.Factory.Build<ISyncRewardInfo>(_reward.Reward.Type, _context, _reward.Reward, _innerArguments).GetInfo())
            {
                yield return info;
            }
        }
    }
}
