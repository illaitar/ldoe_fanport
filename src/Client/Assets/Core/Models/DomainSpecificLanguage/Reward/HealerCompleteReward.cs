// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.HealerCompleteReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Healer;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class HealerCompleteReward : Reward
    {
        // PORTED_RVA: 0x46f429c
        public HealerCompleteReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46f42a0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<IPlayerHealerModel>("healer").Complete();
            return new EmptyRewardResult(Type);
        }
    }
}
