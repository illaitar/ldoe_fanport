// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CharacterIsAliveRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CharacterIsAliveRequirement : Requirement
    {
        // PORTED_RVA: 0x4754c04
        public CharacterIsAliveRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4754c6c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return !((CharacterModel)entity).IsDead;
        }
    }
}
