// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FillPlayerCollectionReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FillPlayerCollectionReward : Reward
    {
        private readonly string _collectionId;

        // PORTED_RVA: 0x46efb1c
        public FillPlayerCollectionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _collectionId = descrNode.GetString("collection_id", string.Empty);
        }

        // PORTED_RVA: 0x46efbac
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IBuildingCollection collection = entity.Context.Player.Collections.Get<IBuildingCollection>(_collectionId);
            collection.CompensateResourcesToInbox();
            collection.Fill(entity, arguments);
            return new EmptyRewardResult(Type);
        }
    }
}
