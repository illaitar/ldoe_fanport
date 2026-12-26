// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CharacterOnLockedBuilderCellRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CharacterOnLockedBuilderCellRequirement : Requirement
    {
        // PORTED_RVA: 0x4754ce4
        public CharacterOnLockedBuilderCellRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4754d4c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (!(entity is CharacterModel characterModel))
            {
                return false;
            }
            LocationModel location = characterModel.Context.Location;
            if (location == null)
            {
                return false;
            }
            return location.BuilderModel.IsCellLocked(location.Description.RealPointToGrid(characterModel.Position));
        }
    }
}
