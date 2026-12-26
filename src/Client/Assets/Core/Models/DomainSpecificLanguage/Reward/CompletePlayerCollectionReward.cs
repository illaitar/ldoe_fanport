// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CompletePlayerCollectionReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CompletePlayerCollectionReward : Reward
    {
        private readonly string _collectionId;

        // PORTED_RVA: 0x46dc1f4
        public CompletePlayerCollectionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _collectionId = descrNode.GetString("collection_id", "");
        }

        // PORTED_RVA: 0x46dc284
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.Player.Collections.Get<IBuildingCollection>(_collectionId).StartComplete(entity, arguments);
            return new EmptyRewardResult(Type);
        }
    }
}
