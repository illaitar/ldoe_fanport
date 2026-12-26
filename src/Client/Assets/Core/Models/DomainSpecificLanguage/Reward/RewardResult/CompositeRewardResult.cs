// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.CompositeRewardResult
using System.Collections.Generic;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult
{
    public class CompositeRewardResult : RewardResult
    {
        // PORTED_RVA: 0x473b3a4
        public IList<IRewardResult> RewardResults { get; }

        // PORTED_RVA: 0x471c398
        public CompositeRewardResult(string type, IList<IRewardResult> rewardResults, IEither<IValue, IValue> success)
            : base(type, success)
        {
            RewardResults = rewardResults;
        }
    }
}
