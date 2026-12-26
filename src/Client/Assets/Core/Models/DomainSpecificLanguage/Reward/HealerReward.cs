// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.HealerReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Healer;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class HealerReward : Reward
    {
        // PORTED_RVA: 0x46f45d4
        public HealerReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46f45d8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<IPlayerHealerModel>("healer").Generate();
            return new EmptyRewardResult(Type);
        }
    }
}
