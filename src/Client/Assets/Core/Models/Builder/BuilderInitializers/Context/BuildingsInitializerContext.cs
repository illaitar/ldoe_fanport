// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.Context.BuildingsInitializerContext
using System.Collections.Generic;
using Assets.Core.Models.Entity;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder.BuilderInitializers.Context
{
    public class BuildingsInitializerContext : IBuildingsInitializerContext
    {
        // PORTED_RVA: 0x5f33458
        public string GridId { get; }
        // PORTED_RVA: 0x5f33460
        public EntityContext Context { get; }
        // PORTED_RVA: 0x5f33468
        public BuildingType BuildingType { get; }
        // PORTED_RVA: 0x5f33470
        public IDictionary<string, object> RawBuildingsCollection { get; }

        // PORTED_RVA: 0x5f33478
        public BuildingsInitializerContext(string gridId, EntityContext context, BuildingType buildingType, IDictionary<string, object> rawBuildingsCollection)
        {
            GridId = gridId;
            Context = context;
            BuildingType = buildingType;
            RawBuildingsCollection = rawBuildingsCollection;
        }
    }
}
