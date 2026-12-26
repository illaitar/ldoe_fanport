// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveStashedCorpseReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveStashedCorpseReward : Reward
    {
        // PORTED_RVA: 0x4714bf0
        public RemoveStashedCorpseReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4714bf4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            EntityContext context = entity.Context;
            context.Player.Stash.Clear(context.LocationsManager.Current.Id);
            return new EmptyRewardResult(Type);
        }
    }
}
