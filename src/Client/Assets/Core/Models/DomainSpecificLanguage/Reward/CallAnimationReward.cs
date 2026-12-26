// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CallAnimationReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CallAnimationReward : Reward
    {
        private readonly string _animation;
        private readonly int _index;
        private readonly string _sound;
        private readonly int _fx;

        // PORTED_RVA: 0x46d8214
        public CallAnimationReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _animation = descrNode.GetString("animation", "");
            _index = descrNode.GetInt("index");
            _sound = descrNode.GetString("sound", "");
            _fx = descrNode.GetInt("fx", -1);
        }

        // PORTED_RVA: 0x46d8348
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            character.CallAnimation(_animation, _index, _sound, _fx);
            return EmptyRewardResult.Instance;
        }
    }
}
