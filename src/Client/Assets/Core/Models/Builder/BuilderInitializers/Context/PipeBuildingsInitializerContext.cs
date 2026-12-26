// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.Context.PipeBuildingsInitializerContext
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder.BuilderInitializers.Context
{
    public class PipeBuildingsInitializerContext : BuildingsInitializerContext, IPipeBuildingsInitializerContext, IBuildingsInitializerContext
    {
        // PORTED_RVA: 0x5f334e0
        public string SupplyId { get; }
        // PORTED_RVA: 0x5f334e8
        public LocationDescription LocationDescription { get; }

        // PORTED_RVA: 0x5f334f0
        public PipeBuildingsInitializerContext(string gridId, EntityContext context, BuildingType buildingType, IDictionary<string, object> rawBuildingsCollection, string supplyId, LocationDescription locationDescription)
            : base(gridId, context, buildingType, rawBuildingsCollection)
        {
            SupplyId = supplyId;
            LocationDescription = locationDescription;
        }
    }
}
