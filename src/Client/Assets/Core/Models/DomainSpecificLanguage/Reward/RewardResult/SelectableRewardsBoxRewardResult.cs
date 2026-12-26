// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.SelectableRewardsBoxRewardResult
using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class SelectableRewardsBoxRewardResult : RewardResult
    {
        // PORTED_RVA: 0x4720d9c
        public SelectableRewardsBoxRewardResult(string type, IEither<IValue, IValue> success, List<SingleRewardInfo> rewardData)
            : base(type, success, "", rewardData)
        {
        }
    }
}
