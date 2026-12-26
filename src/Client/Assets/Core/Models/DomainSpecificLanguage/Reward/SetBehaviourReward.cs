// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetBehaviourReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetBehaviourReward : Reward
    {
        private readonly string _behaviour;

        // PORTED_RVA: 0x472272c
        public SetBehaviourReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _behaviour = descrNode.GetString("behaviour", "");
        }

        // PORTED_RVA: 0x47227bc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ((CharacterModel)entity).SetBehaviour(_behaviour);
            return EmptyRewardResult.Instance;
        }
    }
}
