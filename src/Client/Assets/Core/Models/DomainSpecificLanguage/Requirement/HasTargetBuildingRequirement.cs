// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.HasTargetBuildingRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class HasTargetBuildingRequirement : Requirement
    {
        // PORTED_RVA: 0x4762c08
        public HasTargetBuildingRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4762c70
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return ((CharacterModel)entity).CurrentTargetBuilding != null;
        }
    }
}
