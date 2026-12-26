// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FinishCompleteBuildingCollectionReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FinishCompleteBuildingCollectionReward : Reward
    {
        // PORTED_RVA: 0x46f07a4
        public FinishCompleteBuildingCollectionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46f07ac
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            arguments.GetEntity("building").Get<BuildingCollection>("collection").FinishComplete(entity, arguments);
            return new EmptyRewardResult(Type);
        }
    }
}
