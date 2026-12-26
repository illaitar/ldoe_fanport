// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.FunctorEnumeratorRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class FunctorEnumeratorRewardInfo : IRewardInfo
    {
        private readonly Func<bool, IEnumerable<SingleRewardInfo>> _getRewards;

        // PORTED_RVA: 0x48c8aec
        public FunctorEnumeratorRewardInfo(Func<bool, IEnumerable<SingleRewardInfo>> getRewards)
        {
            _getRewards = getRewards;
        }

        // PORTED_RVA: 0x48c8b1c
        public IEnumerable<SingleRewardInfo> ExctractInfo(bool unfold = false)
        {
            return _getRewards(unfold);
        }
    }
}
