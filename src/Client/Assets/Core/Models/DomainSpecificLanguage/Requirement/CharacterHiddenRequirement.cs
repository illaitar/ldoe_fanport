// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CharacterHiddenRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class CharacterHiddenRequirement : Requirement
    {
        // PORTED_RVA: 0x4754b28
        public CharacterHiddenRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4754b90
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity is CharacterModel characterModel)
            {
                return characterModel.HidingObjectsDataInstance.IsInsideHidingObject();
            }
            return false;
        }
    }
}
