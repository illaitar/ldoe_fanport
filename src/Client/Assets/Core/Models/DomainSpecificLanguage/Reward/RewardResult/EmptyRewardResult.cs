// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.EmptyRewardResult
using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public sealed class EmptyRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b4c4
        public static readonly EmptyRewardResult Instance = new EmptyRewardResult("");

        // PORTED_RVA: 0x471d960
        public EmptyRewardResult(string type, IEither<IValue, IValue> success = null, string viewId = null, List<SingleRewardInfo> rewardData = null)
            : base(type, success, viewId, rewardData)
        {
        }
    }
}
