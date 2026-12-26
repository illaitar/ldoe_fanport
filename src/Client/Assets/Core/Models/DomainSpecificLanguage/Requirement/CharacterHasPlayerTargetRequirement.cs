// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CharacterHasPlayerTargetRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class CharacterHasPlayerTargetRequirement : Requirement
    {
        // PORTED_RVA: 0x4754a58
        public CharacterHasPlayerTargetRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4754ac0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity is CharacterModel characterModel)
            {
                return characterModel.TargetPlayer;
            }
            return false;
        }
    }
}
