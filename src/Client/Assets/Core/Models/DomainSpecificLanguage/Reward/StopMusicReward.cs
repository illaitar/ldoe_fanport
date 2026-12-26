// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.StopMusicReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class StopMusicReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _music;
        private readonly float _fadeTimeSeconds;

        // PORTED_RVA: 0x473119c
        public StopMusicReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _music = descrNode.GetString("music", string.Empty);
            _fadeTimeSeconds = descrNode.GetFloat("fade_time_seconds", 0f);
        }

        // PORTED_RVA: 0x4731264
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.ModelView.SoundModelView.StopMusic(_music, _fadeTimeSeconds);
            return EmptyRewardResult.Instance;
        }
    }
}
