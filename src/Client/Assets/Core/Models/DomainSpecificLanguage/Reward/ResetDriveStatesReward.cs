// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ResetDriveStatesReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ResetDriveStatesReward : Reward
    {
        // PORTED_RVA: 0x4717958
        public ResetDriveStatesReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x471795c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (entity is CharacterModel character)
            {
                character.ResetDriveStates();
            }

            return EmptyRewardResult.Instance;
        }
    }
}
