// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EmptyReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EmptyReward : Reward
    {
        // PORTED_RVA: 0x46e8104
        public static readonly EmptyReward Instance = new EmptyReward(new Dictionary<string, object>());

        // PORTED_RVA: 0x46e80a4
        public EmptyReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46e80ac
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return EmptyRewardResult.Instance;
        }
    }
}
