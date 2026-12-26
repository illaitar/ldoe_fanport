// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EffectReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Effects;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EffectReward : Reward
    {
        private readonly string _effect;

        // PORTED_RVA: 0x46e7d64
        public string EffectId => _effect;

        // PORTED_RVA: 0x46e7d6c
        public EffectReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _effect = descrNode.GetString("effect", "");
        }

        // PORTED_RVA: 0x46e7dfc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return new EffectRewardResult(Type, entity.Get<IEffects>("effects").Add(_effect));
        }

        // PORTED_RVA: 0x46e7fa0
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(_effect))
            {
                logFunc(this, "effect field is empty");
                return false;
            }
            if (!references.Effects.ContainsKey(_effect))
            {
                logFunc(this, "Effect " + _effect + " doesn't exist");
                return false;
            }
            return true;
        }
    }
}
