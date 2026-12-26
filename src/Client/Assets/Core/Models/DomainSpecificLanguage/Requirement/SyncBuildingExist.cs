// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.SyncBuildingExist
using System.Linq;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class SyncBuildingExist : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.Requirement
    {
        private readonly string _building;
        private readonly string _grid;

        // PORTED_RVA: 0x477a1b0
        public SyncBuildingExist(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _building = global::Extensions.RawNodeExtension.GetString(descrNode, "building", string.Empty);
            _grid = global::Extensions.RawNodeExtension.GetString(descrNode, "grid", string.Empty);
        }

        // PORTED_RVA: 0x477a298
        protected override bool OnCheck(global::Assets.Core.Models.Entity.IEntity entity, global::Assets.Core.Models.Arguments.IArguments arguments = default)
        {
            if (!global::Models.Model.PrimitiveBuilder.Descriptions.PrimitiveBuildingDescription.Enum.TryFromId(_building, out global::Models.Model.PrimitiveBuilder.Descriptions.PrimitiveBuildingDescription buildingDescription))
            {
                return false;
            }

            global::Models.Model.PrimitiveBuilder.PrimitiveBuilderModel primitiveBuilder = entity.Context.SyncModels.UserEntities.UserEntity.PrimitiveBuilderModel;
            if (buildingDescription.Prebuilt)
            {
                return true;
            }

            (_, global::Models.Model.PrimitiveBuilder.BuilderGrid.PrimitiveBuilderGridContainer grids) = primitiveBuilder.GetProperty<global::Models.Model.PrimitiveBuilder.BuilderGrid.PrimitiveBuilderGridContainer>(_grid);
            return grids.Any(grid => grid.GetConditionedProperties<global::Models.Model.PrimitiveBuilder.IPrimitiveBuilding>(building => building.Description == buildingDescription).Any());
        }
    }
}
