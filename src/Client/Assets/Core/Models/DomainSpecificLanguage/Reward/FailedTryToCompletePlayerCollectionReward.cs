// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FailedTryToCompletePlayerCollectionReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FailedTryToCompletePlayerCollectionReward : Reward
    {
        private readonly string _collectionId;

        // PORTED_RVA: 0x46ed6dc
        public FailedTryToCompletePlayerCollectionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _collectionId = descrNode.GetString("collection_id", string.Empty);
        }

        // PORTED_RVA: 0x46ed76c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.Player.Collections.Get<IBuildingCollection>(_collectionId).FailedTryToComplete(entity, arguments);
            return new EmptyRewardResult(Type);
        }
    }
}
