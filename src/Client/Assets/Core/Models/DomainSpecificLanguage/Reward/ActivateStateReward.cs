// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ActivateStateReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.States;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ActivateStateReward : Reward
    {
        private readonly string _state;

        // PORTED_RVA: 0x46d01a8
        public ActivateStateReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _state = descrNode.GetString("state", "");
        }

        // PORTED_RVA: 0x46d0238
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<IStates>("states").Activate(_state);
            return new EmptyRewardResult(Type);
        }
    }
}
