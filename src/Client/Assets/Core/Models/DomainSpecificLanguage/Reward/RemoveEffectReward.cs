// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveEffectReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Effects;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveEffectReward : Reward
    {
        private readonly string _effect;

        // PORTED_RVA: 0x471326c
        public RemoveEffectReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _effect = descrNode.GetString("effect", "");
        }

        // PORTED_RVA: 0x47132f8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IEffects effects = entity.Get<IEffects>("effects");
            List<IEffect> toRemove = new List<IEffect>();
            foreach (IEffect effect in effects)
            {
                if (effect.Description.Id == _effect)
                {
                    toRemove.Add(effect);
                }
            }

            foreach (IEffect effect in toRemove)
            {
                effects.Remove(effect);
            }

            return EmptyRewardResult.Instance;
        }
    }
}
