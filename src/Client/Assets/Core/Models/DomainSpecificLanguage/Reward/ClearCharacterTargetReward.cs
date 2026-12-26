// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ClearCharacterTargetReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ClearCharacterTargetReward : Reward
    {
        // PORTED_RVA: 0x46d9cac
        public ClearCharacterTargetReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46d9cb4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ((CharacterModel)entity).ClearTarget();
            return EmptyRewardResult.Instance;
        }
    }
}
