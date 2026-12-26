// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.InvokeSyncPriceActionReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class InvokeSyncPriceActionReward : Reward
    {
        private readonly string _analyticsId;
        private readonly string _action;

        // PORTED_RVA: 0x46f9a8c
        public InvokeSyncPriceActionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _analyticsId = descrNode.GetString("analytics_id", string.Empty);
            _action = descrNode.GetString("action", string.Empty);
        }

        // PORTED_RVA: 0x46f9b58
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ISyncPriceAction syncPriceAction = entity.Context.References.SyncActions[_action];
            syncPriceAction.Make(_analyticsId, (Player)entity);
            return EmptyRewardResult.Instance;
        }
    }
}
