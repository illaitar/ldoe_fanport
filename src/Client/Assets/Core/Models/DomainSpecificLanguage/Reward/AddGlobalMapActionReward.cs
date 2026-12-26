// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.AddGlobalMapActionReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class AddGlobalMapActionReward : Reward
    {
        private readonly string _actionId;

        // PORTED_RVA: 0x46d28b0
        public AddGlobalMapActionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _actionId = descrNode.GetString("action_id", "");
        }

        // PORTED_RVA: 0x46d2940
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.GlobalMap.AddAction(_actionId);
            return EmptyRewardResult.Instance;
        }
    }
}
