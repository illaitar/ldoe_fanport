// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlantGrowthTimeRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlantGrowthTimeRequirement : Requirement
    {
        private readonly double _time;

        // PORTED_RVA: 0x476d1cc
        public PlantGrowthTimeRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _time = descrNode.GetDouble("time");
        }

        // PORTED_RVA: 0x476d260
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity is PlantFurnitureBuilding plantBuilding)
            {
                return plantBuilding.ElapsedTime >= _time;
            }
            return false;
        }
    }
}
