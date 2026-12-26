// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.FurnitureTypeFromArgumentsRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class FurnitureTypeFromArgumentsRequirement : Requirement
    {
        private readonly StructureType _structureType;

        // PORTED_RVA: 0x47608c4
        public FurnitureTypeFromArgumentsRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _structureType = ConvertStringToStructureType(descrNode.GetString("structure_type", ""));
        }

        // PORTED_RVA: 0x4760a64
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            string buildingId = arguments?.GetString("building_id", "");
            if (string.IsNullOrEmpty(buildingId))
            {
                return false;
            }
            return entity.Context.References.FurnitureViews[buildingId].StructureType == _structureType;
        }

        // PORTED_RVA: 0x4760978
        private StructureType ConvertStringToStructureType(string structureType)
        {
            return structureType switch
            {
                "foundation" => StructureType.Foundation,
                "wall" => StructureType.Wall,
                "furniture" => StructureType.Furniture,
                "wall_decor" => StructureType.WallDecor,
                _ => StructureType.None
            };
        }
    }
}
