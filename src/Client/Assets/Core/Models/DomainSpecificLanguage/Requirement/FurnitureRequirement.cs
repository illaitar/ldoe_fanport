// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.FurnitureRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Core.Models.Builder;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class FurnitureRequirement : Requirement
    {
        private readonly IRequirement _requirement;
        private readonly string _furnitureId;

        // PORTED_RVA: 0x4760348
        public FurnitureRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
            _furnitureId = descrNode.GetString("furniture_id", "");
        }

        // PORTED_RVA: 0x4760538
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (!entity.Get<BuilderModel>("builder").Furnitures.TypedBuildings.TryGetValue(_furnitureId, out IList<IFurnitureBuilding> buildings))
            {
                return false;
            }
            for (int i = 0; i < buildings.Count; i++)
            {
                if (_requirement.Check(buildings[i]))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
