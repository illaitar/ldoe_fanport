// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.AddPlayerStateReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class AddPlayerStateReward : Reward
    {
        private readonly string _state;

        // PORTED_RVA: 0x46cf520
        public AddPlayerStateReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _state = descrNode.GetString("state", "");
        }

        // PORTED_RVA: 0x46cf5b0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.Player.AddStateTrigger(_state);
            return new EmptyRewardResult(Type);
        }
    }
}
