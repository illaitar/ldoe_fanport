// PORTED_CLASS: Models.Requirements.PrimitiveBuildingExistRequirement
using System.Linq;
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.HybridStorageModel;
using Models.Model.PrimitiveBuilder;
using Models.Model.PrimitiveBuilder.BuilderGrid;
using Models.Model.PrimitiveBuilder.Descriptions;
using Models.Rewards;

namespace Models.Requirements
{
    public class PrimitiveBuildingExistRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8af8dc4
        public string Grid { get; }

        // PORTED_RVA: 0x8af8dcc
        public string BuildingId { get; }

        // PORTED_RVA: 0x8af8dd4
        public int BuildingGrade { get; }

        // PORTED_RVA: 0x8ad4254
        public PrimitiveBuildingExistRequirement(IDescriptionReader reader)
            : base(reader)
        {
            Grid = reader.GetNode("grid").AsString();
            BuildingId = reader.GetNode("building").AsString();
            BuildingGrade = reader.TryGetNode("grade").AsInt(0);
        }

        // PORTED_RVA: 0x8af8ddc
        public override bool Check(IEntityContext context)
        {
            if (!PrimitiveBuildingDescription.Enum.TryFromId(BuildingId, out PrimitiveBuildingDescription buildingDescription))
            {
                return false;
            }
            (_, PrimitiveBuilderModel builder) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<PrimitiveBuilderModel>("primitive_builder");
            if (buildingDescription.Prebuilt)
            {
                return CheckPrebuiltBuildingExist(builder, buildingDescription);
            }
            return CheckBuildingInGrid(builder, buildingDescription);
        }

        // PORTED_RVA: 0x8af9150
        // PORTED_RVA: 0x8af926c
        private bool CheckBuildingInGrid(PrimitiveBuilderModel builder, PrimitiveBuildingDescription buildingDescription)
        {
            (bool exists, PrimitiveBuilderGridModel grid) = builder.GetGrid(Grid, buildingDescription.BuildingType);
            if (!exists)
            {
                return false;
            }
            return grid.GetProperties<IPrimitiveBuilding>().Any(primitiveBuilding => primitiveBuilding.Description.Id == BuildingId && primitiveBuilding.Grade >= BuildingGrade);
        }

        // PORTED_RVA: 0x8af9050
        private bool CheckPrebuiltBuildingExist(PrimitiveBuilderModel builder, PrimitiveBuildingDescription buildingDescription)
        {
            if (!builder.TryGetProperty(buildingDescription.Id, out IPrimitiveBuilding building))
            {
                return false;
            }
            return building.Grade >= BuildingGrade;
        }
    }
}
