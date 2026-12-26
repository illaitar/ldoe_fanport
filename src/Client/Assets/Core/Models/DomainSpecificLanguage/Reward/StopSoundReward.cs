// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.StopSoundReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class StopSoundReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _sound;
        private readonly float _fadeTimeSeconds;

        // PORTED_RVA: 0x473135c
        public StopSoundReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _sound = descrNode.GetString("sound", string.Empty);
            _fadeTimeSeconds = descrNode.GetFloat("fade_time_seconds", 0f);
        }

        // PORTED_RVA: 0x4731424
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.ModelView.SoundModelView.StopSound(_sound, _fadeTimeSeconds);
            return EmptyRewardResult.Instance;
        }
    }
}
