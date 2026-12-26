// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.VoidFurnitureBuildingsInitializerDescription
using System.Collections.Generic;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public class VoidFurnitureBuildingsInitializerDescription : FurnitureBuildingsInitializerDescription
    {
        // PORTED_RVA: 0x5f327a8
        public VoidFurnitureBuildingsInitializerDescription(string id, IDictionary<string, object> descrNode, BuildingType buildType)
            : base(id, descrNode, buildType)
        {
        }

        // PORTED_RVA: 0x5f327ac
        public override IBuilderBuildingsInitializer BuildInitializer(IBuildingsInitializerContext initializerContext)
        {
            return new VoidFurnitureBuildingsInitializer(this, initializerContext);
        }
    }
}
