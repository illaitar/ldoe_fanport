// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BuildingBrokenRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BuildingBrokenRequirement : Requirement
    {
        // PORTED_RVA: 0x475277c
        public BuildingBrokenRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47527e4
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return ((IFurnitureBuilding)entity).IsBroken;
        }
    }
}
