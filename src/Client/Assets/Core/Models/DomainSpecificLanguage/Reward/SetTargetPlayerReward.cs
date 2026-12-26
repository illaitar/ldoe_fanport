// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetTargetPlayerReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetTargetPlayerReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        // PORTED_RVA: 0x4727d14
        public SetTargetPlayerReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4727d1c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ((CharacterModel)entity).SetPlayerTarget();
            return EmptyRewardResult.Instance;
        }
    }
}
