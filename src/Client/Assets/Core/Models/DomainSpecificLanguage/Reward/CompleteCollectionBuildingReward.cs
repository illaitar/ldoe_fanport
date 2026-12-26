// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CompleteCollectionBuildingReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CompleteCollectionBuildingReward : Reward
    {
        // PORTED_RVA: 0x46db76c
        public CompleteCollectionBuildingReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46db774
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            BuildingCollection collection = arguments.GetEntity("building").Get<BuildingCollection>("collection");
            if (collection.CheckToComplete(entity))
            {
                collection.StartComplete(entity, arguments);
            }
            return new EmptyRewardResult(Type);
        }
    }
}
