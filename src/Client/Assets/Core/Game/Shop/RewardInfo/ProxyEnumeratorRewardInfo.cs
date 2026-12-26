// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ProxyEnumeratorRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class ProxyEnumeratorRewardInfo : IRewardInfo
    {
        private readonly IEnumerable<SingleRewardInfo> _rewards;

        // PORTED_RVA: 0x48cb4e8
        public ProxyEnumeratorRewardInfo(IEnumerable<SingleRewardInfo> rewards)
        {
            _rewards = rewards;
        }

        // PORTED_RVA: 0x48cb518
        public IEnumerable<SingleRewardInfo> ExctractInfo(bool unfold = false) => _rewards;
    }
}
