// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemovePlayerStateReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemovePlayerStateReward : Reward
    {
        private readonly string _state;

        // PORTED_RVA: 0x46cf83c
        public RemovePlayerStateReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _state = descrNode.GetString("state", "");
        }

        // PORTED_RVA: 0x46cf8cc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.Player.RemoveStateTrigger(_state);
            return new EmptyRewardResult(Type);
        }
    }
}
