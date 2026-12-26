// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.EffectRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Effects;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class EffectRequirement : Requirement
    {
        private readonly string _effect;

        // PORTED_RVA: 0x4759dc4
        public EffectRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _effect = descrNode.GetString("effect", "");
        }

        // PORTED_RVA: 0x4759e78
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            foreach (IEffect effect in entity.Get<IEffects>("effects"))
            {
                if (effect.Description.Id == _effect)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
