// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.UnlockContainerBuildingReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Unlock;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class UnlockContainerBuildingReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        // PORTED_RVA: 0x473435c
        public UnlockContainerBuildingReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4734364
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<UnlockModel>("unlock").Unlock(entity, arguments);
            return new EmptyRewardResult(Type);
        }
    }
}
