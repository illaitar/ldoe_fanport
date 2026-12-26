// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RefreshEffectReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Effects;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RefreshEffectReward : EffectReward
    {
        // PORTED_RVA: 0x471113c
        public RefreshEffectReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4711144
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            foreach (IEffect effect in entity.Get<IEffects>("effects"))
            {
                if (effect.Description.Id == EffectId && effect is IRestartableEffect restartableEffect)
                {
                    restartableEffect.RestartTimer();
                    effect.ResetToInitialState();
                    return new EffectRewardResult(Type, effect);
                }
            }

            return base.OnAward(entity, arguments);
        }
    }
}
