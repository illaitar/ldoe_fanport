// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DeactivateStateReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.States;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DeactivateStateReward : Reward
    {
        private readonly string _state;

        // PORTED_RVA: 0x46e3964
        public DeactivateStateReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _state = descrNode.GetString("state", "");
        }

        // PORTED_RVA: 0x46e39f4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<IStates>("states").Deactivate(_state);
            return new EmptyRewardResult(Type);
        }
    }
}
