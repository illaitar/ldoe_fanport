// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.HealerFailReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Healer;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class HealerFailReward : Reward
    {
        // PORTED_RVA: 0x46f4438
        public HealerFailReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46f443c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<IPlayerHealerModel>("healer").Fail();
            return new EmptyRewardResult(Type);
        }
    }
}
