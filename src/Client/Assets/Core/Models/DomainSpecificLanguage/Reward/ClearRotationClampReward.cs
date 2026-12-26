// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ClearRotationClampReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ClearRotationClampReward : Reward
    {
        // PORTED_RVA: 0x46db050
        public ClearRotationClampReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46db058
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ((CharacterModel)entity).ClearRotationClamp();
            return EmptyRewardResult.Instance;
        }
    }
}
