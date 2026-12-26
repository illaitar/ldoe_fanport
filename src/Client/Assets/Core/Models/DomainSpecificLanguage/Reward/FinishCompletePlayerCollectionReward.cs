// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FinishCompletePlayerCollectionReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FinishCompletePlayerCollectionReward : Reward
    {
        private readonly string _collectionId;

        // PORTED_RVA: 0x46f0980
        public FinishCompletePlayerCollectionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _collectionId = descrNode.GetString("collection_id", string.Empty);
        }

        // PORTED_RVA: 0x46f0a10
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.Player.Collections.Get<IBuildingCollection>(_collectionId).FinishComplete(entity, arguments);
            return new EmptyRewardResult(Type);
        }
    }
}
